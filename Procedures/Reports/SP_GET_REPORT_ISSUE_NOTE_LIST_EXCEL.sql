IF OBJECTPROPERTY(OBJECT_ID('SP_GET_REPORT_ISSUE_NOTE_LIST_EXCEL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_REPORT_ISSUE_NOTE_LIST_EXCEL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_REPORT_ISSUE_NOTE_LIST_EXCEL]
		
		@Property_ID		NVARCHAR(25) 
,		@Issue_Note_ID		NVARCHAR(25)
,		@Issue_Type			NVARCHAR(25)
,		@Issue_To			BIGINT 
,		@Issue_To_Depart	NVARCHAR(25) 
,		@Issue_Request_ID	NVARCHAR(25)
,		@Store				NVARCHAR(25)
,		@Category_ID		BIGINT
,		@Item				NVARCHAR(25)
,		@From_Date			DATETIME = NULL
,		@To_Date			DATETIME = NULL
,		@Serial_No			NVARCHAR(25)
,		@Meal_Period		NVARCHAR(25)
,		@ShowItems			BIT
,		@Stock				NVARCHAR(5)
,		@ExpType			NVARCHAR(5)
,		@Post				NVARCHAR(5)
,		@Status				NVARCHAR(5)
,		@MajorGroupCategory	NVARCHAR(5)
,		@IDsPost			NVARCHAR(5)
,		@Checked			INT

WITH RECOMPILE

AS 
BEGIN

					IF @From_Date IS NULL OR @From_Date = ''
					BEGIN
						SELECT @From_Date = '1/1/1990'
					END

					IF @To_Date IS NULL OR @To_Date =''
					BEGIN
						SELECT @To_Date = '1/1/2999'
					END
					
					IF @ShowItems = 1
						BEGIN

							 ;WITH SR AS
							  (
									SELECT
									SUM(Quantity) AS StoreReturnQty
								,	RD.Item_ID
								,	ISNULL(RM.Issue_Note_Transaction_ID,0) AS Issue_Note_Transaction_ID
								,	SUM(Quantity * Unit_Price) AS TotalStoreReturn
								,	STRING_AGG(RM.Transaction_ID,' | ') AS StoreReturnIDs
									FROM RECEIPT_DETAIL RD
									LEFT JOIN RECEIPT_MASTER (NOLOCK) RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
									WHERE 1=1
									AND (RM.DocumentTR_ID = 'Store Return')									
									AND (RM.Origin_Type = 'D')
									AND (RM.Is_Active = 1)
									AND (RM.Checked_By <> '' OR RM.Checked_By IS NOT NULL)
									AND (RM.Branch_ID = @Property_ID OR @Property_ID = '-1')
									AND (RM.Warehouse_ID = @Store OR @Store = '-1')
									AND (CONVERT(NVARCHAR, ISNULL(RM.Is_Active, 0)) = @Status OR @Status = '-1')						
									AND (CONVERT(DATE, RM.Receipt_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))									
									AND (RD.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID = @Category_ID) OR @Category_ID = -1)
									AND (RD.Item_ID = @Item OR @Item = '-1')
									GROUP BY RD.Item_ID, RM.Issue_Note_Transaction_ID

							  )
							 
							  
							  ,DATA AS(
													SELECT  
													IM.Transaction_ID AS [Issue ID]
											 ,		S.StoreReturnIDs AS [Store Return ID]
											 ,      SBM.Branch_Name AS [Property]
											 ,		IM.Issue_Type AS [Issue Type]
											 ,		CASE WHEN IM.Issue_Type		=		'D'		THEN (SDM2.Name)
														 WHEN IM.Issue_Type		=		'S'		THEN (SSM.Supplier_Name)
														 WHEN IM.Issue_Type		=		'B'		THEN (ISNULL(PSL.Branch_Name,HHL.Branch_Name))
														 WHEN IM.Issue_Type		=		'E'		THEN (SEPM2.First_Name + ' ' + SEPM2.Last_Name) END AS [Issue To]
											 ,		MPM.Meal_Period AS Segment	
											 ,		MT.Meal_Type AS [Meal Type]
											 ,		CASE WHEN rm.Transaction_ID IS NULL THEN IM.External_Ref_No1 ELSE RM.Transaction_ID END AS [IR ID / Receipt ID]
											 ,      FORMAT(IM.Issue_Date, 'dd/MM/yyyy') AS [Issue Date]
											 ,		IM.Make_ID AS [Prepared By]
											 ,      FORMAT(IM.Make_Date, 'dd/MM/yyyy') AS [Prepared Date]
											 ,		SWM.Warehouse_Name AS [Store]
											 ,		SCMM.Category_Name AS [Major Group]
											 ,		SCM.Category_Name AS [Item Group]
											 ,      INV.Item_ID AS [Article ID]
											 ,      INV.Name AS [Item / Article Name]
											 ,		ISNULL(S.StoreReturnQty,0.00) AS [Store Return Qty]
											 ,		SUM(ID.Quantity) AS [Issued Qty]											 
											 ,		CONVERT(DECIMAL(18,2), (SUM(ID.Quantity) - ISNULL(S.StoreReturnQty,0.00))) AS [Total Issued Qty]											 
											 ,		INV.Measurement_Type AS UoM
											 ,		FORMAT(ID.UnitPrice, 'N2') AS [Unit Price]
											 ,		ID.UnitPrice AS [UP]
											 ,		FORMAT((ISNULL(ID.UnitPrice,0) * SUM(ID.Quantity)) - (ISNULL(S.TotalStoreReturn,0.00)), 'N2') AS [Total Price]											 
											 ,		(ISNULL(ID.UnitPrice,0) * SUM(ID.Quantity)) - (ISNULL(S.TotalStoreReturn,0.00)) AS [TP]											 
											 ,		CASE WHEN INV.Is_Store_Item = 1 THEN 'Stock' ELSE 'Non-Stock' END AS Stock
											 ,		SETT.Expenditure_Type_Name AS [Exp Type]
											 ,		(SELECT SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS [Sent To]
											 ,		IM.Checked_By AS [Checked By]
											 ,		FORMAT(IM.Checked_Date, 'dd/MM/yyyy') AS [Checked Date]
											 ,		PSAM.System_Activity_ID
											 ,      CASE WHEN (IM.posted_in_gl)=1
													THEN 'Posted'
													ELSE 'Un-Posted' END AS [MFF Post]
											 ,      CASE WHEN (IM.Is_IDs_Posted)=1
													THEN 'Posted'
													ELSE 'Un-Posted' END AS [IDs Post]
											 ,		FORMAT(IM.IDs_Posted_Date,'dd/MM/yyy hh:mm tt') AS [IDs Posted Date]
											 ,		CASE WHEN IM.Is_Active = 1 THEN 'Active' ELSE 'Cancelled' END AS [Status]
											 ,		CASE WHEN (IM.Checked_Date IS NOT NULL OR IM.Checked_Date <> '') THEN 1 ELSE 0 END AS CheckedByStatus
													FROM ISSUE_MASTER IM													
													LEFT JOIN ISSUE_DETAIL ID  (NOLOCK)          ON ID.Transaction_ID = IM.Transaction_ID
													INNER JOIN SETUP_BRANCH_MASTER SBM (NOLOCK)    ON SBM.Branch_ID = IM.Branch_ID
													INNER JOIN setup_warehouse_master SWM (NOLOCK) ON SWM.Warehouse_ID = IM.Warehouse_ID
													LEFT OUTER JOIN INVENTORY_setup_item_master INV (NOLOCK) ON INV.item_id= ID.Item_ID
													INNER JOIN SETUP_CATEGORY_MASTER SCM (NOLOCK) ON SCM.Category_ID = INV.Category_ID
													INNER JOIN SETUP_CATEGORY_MASTER SCMM										ON			SCMM.Category_ID				=			SCM.Root_Category_ID
													LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT (NOLOCK) ON SETT.Expenditure_Type_ID = INV.Expenditure_Type_ID
													INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM (NOLOCK) ON IM.Make_ID = SEPM.User_ID
													INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM2 (NOLOCK) ON SECM2.Employee_ID = SEPM.Employee_ID
													LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 (NOLOCK) ON SEPM2.Employee_ID = IM.Issue_ID AND IM.Issue_Type = 'E'
													LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM2 (NOLOCK) ON SDM2.Department_ID = IM.Issue_ID AND IM.Issue_Type = 'D'
													LEFT OUTER JOIN setup_supplier_master SSM (NOLOCK) ON SSM.Supplier_ID = IM.Issue_ID AND IM.Issue_Type = 'S'
													LEFT OUTER JOIN [PSL].dbo.SETUP_BRANCH_MASTER (NOLOCK) PSL ON PSL.Branch_ID = IM.Issue_ID AND IM.Issue_Type = 'B'
													LEFT OUTER JOIN [HHL].dbo.SETUP_BRANCH_MASTER (NOLOCK) HHL ON HHL.Branch_ID = IM.Issue_ID AND IM.Issue_Type = 'B'
													LEFT OUTER JOIN mrr_master (NOLOCK) MRR ON MRR.Transaction_ID = IM.External_Ref_No1
													LEFT OUTER JOIN Meal_Period_Master (NOLOCK) MPM ON MPM.Meal_Period_ID = MRR.Meal_Period_ID
													LEFT OUTER JOIN Meal_Type (NOLOCK) MT ON MT.Meal_Type_ID = MRR.Meal_Type_ID
													INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN (NOLOCK) PSAM ON PSAM.Transaction_ID = IM.Transaction_ID AND Form_ID = 161
													LEFT JOIN RECEIPT_MASTER (NOLOCK) RM ON RM.Receipt_Master_ID = IM.Receipt_Master_ID													
													LEFT JOIN SR S ON S.Item_ID = ID.Item_ID AND S.Issue_Note_Transaction_ID = IM.Transaction_ID
													WHERE 1=1
													AND (CONVERT(NVARCHAR, ISNULL(IM.posted_in_gl, 0)) = @Post OR @Post = '-1')
													AND (CONVERT(NVARCHAR, ISNULL(IM.Is_IDs_Posted, 0)) = @IDsPost OR @IDsPost = '-1')
													AND (CONVERT(NVARCHAR, ISNULL(IM.Is_Active, 0)) = @Status OR @Status = '-1')													
													AND (IM.Transaction_ID LIKE '%' + @Issue_Note_ID + '%' OR @Issue_Note_ID = '-1')
													AND (IM.Issue_Type = @Issue_Type OR @Issue_Type = '-1')
													AND (CONVERT(DATE, IM.Issue_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
													AND ((IM.Issue_ID = 
																		CASE 
													
																		WHEN @Issue_Type = 'D' THEN (SELECT Department_ID FROM SETUP_DEPARTMENT_MASTER 
																									 WHERE Department_ID = @Issue_To)
																		WHEN @Issue_Type = 'S' THEN (SELECT Supplier_ID FROM setup_supplier_master
																									WHERE Supplier_ID = @Issue_To)
																		WHEN @Issue_Type = 'B' THEN (ISNULL(PSL.Branch_ID,HHL.Branch_ID))
																		WHEN @Issue_Type = 'E' THEN (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																									WHERE Employee_ID = @Issue_To)END) OR @Issue_To = -1)

													AND (IM.Branch_ID = @Property_ID OR @Property_ID = '-1')
													AND (IM.Warehouse_ID = @Store OR @Store = '-1')
													AND (IM.External_Ref_No1 LIKE '%' + @Issue_Request_ID + '%' OR @Issue_Request_ID = '-1')
													AND (ID.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID IN (SELECT CATEGORY_ID FROM dbo.GET_ITEM_CATEGORY_ALL(CONVERT(BIGINT, @Category_ID)))) OR @Category_ID = '-1')
													AND (INV.Item_ID = @Item OR @Item = '-1')
													AND (ID.Serial_No = @Serial_No OR @Serial_No = '' OR @Serial_No IS NULL)
													AND (MPM.Meal_Period_ID = @Meal_Period OR @Meal_Period = '-1')
													AND (CONVERT(NVARCHAR, ISNULL(INV.Is_Store_Item, 0)) = @Stock OR @Stock = '-1')
													AND (SETT.Expenditure_Type_ID = @ExpType OR @ExpType = '-1')
													AND (SCMM.Category_ID = @MajorGroupCategory OR @MajorGroupCategory = '-1')
													
													GROUP BY IM.Transaction_ID
													,		SBM.Branch_Name
													,		S.StoreReturnIDs
													,		IM.Document_ID
													,		IM.Issue_Date
													,		IM.Make_Date
													,		IM.Issue_Type
													,		SDM2.Name
													,		SSM.Supplier_Name
													,		PSL.Branch_Name
													,		HHL.Branch_Name
													,		SEPM.First_Name
													,		SEPM.Last_Name
													,		SEPM2.First_Name
													,		SEPM2.Last_Name
													,		MPM.Meal_Period
													,		MT.Meal_Type
													,		SWM.Warehouse_Name
													,		SWM.Warehouse_ID
													,		RM.Transaction_ID
													,		IM.External_Ref_No1
													,		RM.Transaction_ID
													,		SCM.Category_Name
													,		SCMM.Category_Name
													,		INV.Item_ID
													,		INV.Name
													,		ID.Serial_No
													,		S.StoreReturnQty
													,		INV.Measurement_Type
													,		ID.UnitPrice
													,		S.TotalStoreReturn
													,		IM.Make_ID
													,		PSAM.Sent_To
													,		INV.Is_Store_Item
													,		SETT.Expenditure_Type_Name
													,		PSAM.System_Activity_ID
													,		IM.Checked_By
													,		IM.Checked_Date
													,		IM.posted_in_gl
													,		IM.Is_IDs_Posted
													,		IM.IDs_Posted_Date
													,		IM.Is_Active

													)

									,	ISS_NOTE AS (	SELECT Max(so.System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN so 
														INNER JOIN ISSUE_MASTER d ON so.Transaction_ID = d.Transaction_ID 
														AND Form_ID = 161 
														AND (CONVERT(NVARCHAR, ISNULL(d.posted_in_gl, 0)) = @Post OR @Post = '-1')
														AND (CONVERT(NVARCHAR, ISNULL(d.Is_IDs_Posted, 0)) = @IDsPost OR @IDsPost = '-1')
														AND (CONVERT(NVARCHAR, ISNULL(d.Is_Active, 0)) = @Status OR @Status = '-1')													
														AND (d.Transaction_ID LIKE '%' + @Issue_Note_ID + '%' OR @Issue_Note_ID = '-1')
														AND (d.Issue_Type = @Issue_Type OR @Issue_Type = '-1')
														AND (CONVERT(DATE, d.Issue_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
														AND ((d.Issue_ID = 
																		CASE 
													
																		WHEN @Issue_Type = 'D' THEN (SELECT Department_ID FROM SETUP_DEPARTMENT_MASTER 
																									 WHERE Department_ID = @Issue_To)
																		WHEN @Issue_Type = 'S' THEN (SELECT Supplier_ID FROM setup_supplier_master
																									WHERE Supplier_ID = @Issue_To)
																		WHEN @Issue_Type = 'E' THEN (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																									WHERE Employee_ID = @Issue_To)END) OR @Issue_To = -1)

														AND (d.Branch_ID = @Property_ID OR @Property_ID = '-1')
														AND (d.Warehouse_ID = @Store OR @Store = '-1')
														AND (d.External_Ref_No1 LIKE '%' + @Issue_Request_ID + '%' OR @Issue_Request_ID = '-1')
														GROUP BY d.Transaction_ID
													)
 
													SELECT 
													[Issue ID]
												,	[Store Return ID]
												,	Property
												,	[Issue Type]
												,	[Issue To]
												,	Segment
												,	[Meal Type]
												,	[IR ID / Receipt ID]
												,	[Issue Date]
												,	[Prepared By]
												,	[Prepared Date]
												,	Store
												,	[Major Group]
												,	[Item Group]
												,	[Article ID]
												,	[Item / Article Name]
												,	[Store Return Qty]
												,	[Issued Qty]
												,	[Total Issued Qty]
												,	[Unit Price]
												,	[UP]
												,	[TP]
												,	[Total Price]
												,	UoM
												,	Stock
												,	[Exp Type]
												,	[Sent To]
												,	[Checked By]
												,	[Checked Date]
												,	dd.System_Activity_ID
												,	dd.System_Activity_ID AS System_Activity_ID1
												,	[MFF Post]
												,	[IDs Post]
												,	[IDs Posted Date]
												,	[Status]
													FROM DATA dd
													INNER JOIN ISS_NOTE d ON dd.System_Activity_ID = d.System_Activity_ID
													WHERE 1=1
													AND (dd.CheckedByStatus = @Checked OR @Checked = -1)
													ORDER BY [Issue ID], [Item / Article Name] OPTION (RECOMPILE);
						END
						ELSE
						BEGIN


						 ;WITH SR AS
							  (
									SELECT									
									RD.Item_ID
								,	ISNULL(RM.Issue_Note_Transaction_ID,0) AS Issue_Note_Transaction_ID
								,	STRING_AGG(RM.Transaction_ID,' | ') AS StoreReturnIDs
									FROM RECEIPT_DETAIL RD
									LEFT JOIN RECEIPT_MASTER (NOLOCK) RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
									INNER JOIN INVENTORY_setup_item_master (NOLOCK) inv ON inv.Item_ID = RD.Item_ID
									LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE (NOLOCK) SETT ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
									WHERE 1=1
									AND (RM.DocumentTR_ID = 'Store Return')									
									AND (RM.Origin_Type = 'D')
									AND (RM.Is_Active = 1)
									AND (RM.Checked_By <> '' OR RM.Checked_By IS NOT NULL)
									AND (RM.Branch_ID = @Property_ID OR @Property_ID = '-1')
									AND (RM.Warehouse_ID = @Store OR @Store = '-1')
									AND (CONVERT(NVARCHAR, ISNULL(RM.Is_Active, 0)) = @Status OR @Status = '-1')
									AND (CONVERT(NVARCHAR, ISNULL(inv.Is_Store_Item, 0)) = @Stock OR @Stock = '-1')
									AND (SETT.Expenditure_Type_ID = @ExpType OR @ExpType = '-1')									
									AND (CONVERT(DATE, RM.Receipt_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))									
									AND (RD.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID = @Category_ID) OR @Category_ID = -1)
									AND (RD.Item_ID = @Item OR @Item = '-1')
									GROUP BY RD.Item_ID, RM.Issue_Note_Transaction_ID

							  )
							,	DATA AS(
											 SELECT DISTINCT 
													IM.Transaction_ID AS [Issue ID]
											 ,		S.StoreReturnIDs AS [Store Return ID]
											 ,      SBM.Branch_Name AS [Property]
											 ,		IM.Issue_Type AS [Issue Type]
											 ,		CASE WHEN IM.Issue_Type		=		'D'		THEN (SDM2.Name)
														 WHEN IM.Issue_Type		=		'S'		THEN (SSM.Supplier_Name)
														 WHEN IM.Issue_Type		=		'B'		THEN (ISNULL(PSL.Branch_Name,HHL.Branch_Name))
														 WHEN IM.Issue_Type		=		'E'		THEN (SEPM2.First_Name + ' ' + SEPM2.Last_Name) END AS [Issue To]
											 ,		MPM.Meal_Period AS Segment	
											 ,		MT.Meal_Type AS [Meal Type]
											 ,		CASE WHEN rm.Transaction_ID IS NULL THEN IM.External_Ref_No1 ELSE RM.Transaction_ID END AS [IR ID / Receipt ID]
											 ,      FORMAT(IM.Issue_Date, 'dd/MM/yyyy') AS [Issue Date]
											 ,		IM.Make_ID AS [Prepared By]
											 ,      FORMAT(IM.Make_Date, 'dd/MM/yyyy') AS [Prepared Date]
											 ,		SWM.Warehouse_Name AS [Store]
											 ,		'' AS [Major Group]
											 ,		'' AS [Item Group]
											 ,      '' AS [Article ID]
											 ,      '' AS [Item / Article Name]
											 ,		0 AS [Store Return Qty]
											 ,		0 AS [Issued Qty]
											 ,		0 AS [Total Issued Qty]
											 ,		CONVERT(DECIMAL(18,2), 0) AS [Unit Price]
											 ,		0 AS [Total Price]
											 ,		'' AS UoM
											 ,		'' AS Stock
											 ,		'' AS [Exp Type]
											 ,		(SELECT SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS [Sent To]
											 ,		IM.Checked_By AS [Checked By]
											 ,		FORMAT(IM.Checked_Date, 'dd/MM/yyyy') AS [Checked Date]
											 ,		PSAM.System_Activity_ID
											 ,      CASE WHEN (IM.posted_in_gl)=1
													THEN 'Posted'
													ELSE 'Un-Posted' END AS [MFF Post]
											 ,      CASE WHEN (IM.Is_IDs_Posted)=1
													THEN 'Posted'
													ELSE 'Un-Posted' END AS [IDs Post]
											 ,		FORMAT(IM.IDs_Posted_Date,'dd/MM/yyy hh:mm tt') AS [IDs Posted Date]
											 ,		CASE WHEN IM.Is_Active = 1 THEN 'Active' ELSE 'Cancelled' END AS [Status]
											 ,		CASE WHEN (IM.Checked_Date IS NOT NULL OR IM.Checked_Date <> '') THEN 1 ELSE 0 END AS CheckedByStatus
													FROM ISSUE_MASTER IM
													LEFT JOIN ISSUE_DETAIL ID  (NOLOCK)          ON ID.Transaction_ID = IM.Transaction_ID
													INNER JOIN SETUP_BRANCH_MASTER SBM (NOLOCK)   ON SBM.Branch_ID = IM.Branch_ID
													INNER JOIN setup_warehouse_master (NOLOCK) SWM ON SWM.Warehouse_ID = IM.Warehouse_ID													
													INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER (NOLOCK) SEPM ON IM.Make_ID = SEPM.User_ID
													INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER (NOLOCK) SECM2 ON SECM2.Employee_ID = SEPM.Employee_ID
													LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER (NOLOCK) SEPM2 ON SEPM2.Employee_ID = IM.Issue_ID AND IM.Issue_Type = 'E'
													LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER (NOLOCK) SDM2 ON SDM2.Department_ID = IM.Issue_ID AND IM.Issue_Type = 'D'
													LEFT OUTER JOIN setup_supplier_master (NOLOCK) SSM ON SSM.Supplier_ID = IM.Issue_ID AND IM.Issue_Type = 'S'
													LEFT OUTER JOIN [PSL].dbo.SETUP_BRANCH_MASTER (NOLOCK) PSL					ON		PSL.Branch_ID			=		IM.Issue_ID		AND		IM.Issue_Type = 'B'
													LEFT OUTER JOIN [HHL].dbo.SETUP_BRANCH_MASTER (NOLOCK) HHL					ON		HHL.Branch_ID			=		IM.Issue_ID		AND		IM.Issue_Type = 'B'
													LEFT OUTER JOIN mrr_master (NOLOCK) MRR ON MRR.Transaction_ID = IM.External_Ref_No1
													LEFT OUTER JOIN Meal_Period_Master (NOLOCK) MPM ON MPM.Meal_Period_ID = MRR.Meal_Period_ID
													LEFT OUTER JOIN Meal_Type (NOLOCK) MT ON MT.Meal_Type_ID = MRR.Meal_Type_ID
													INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN (NOLOCK) PSAM ON PSAM.Transaction_ID = IM.Transaction_ID AND Form_ID = 161
													LEFT JOIN receipt_Master (NOLOCK) rm ON rm.receipt_master_id = IM.receipt_master_id
													LEFT JOIN SR S ON S.Issue_Note_Transaction_ID = IM.Transaction_ID AND ID.Item_ID = S.Item_ID
													WHERE 1=1
													AND (CONVERT(NVARCHAR, ISNULL(IM.posted_in_gl, 0)) = @Post OR @Post = '-1')
													AND (CONVERT(NVARCHAR, ISNULL(IM.Is_IDs_Posted, 0)) = @IDsPost OR @IDsPost = '-1')
													AND (CONVERT(NVARCHAR, ISNULL(IM.Is_Active, 0)) = @Status OR @Status = '-1')		
													AND (IM.Transaction_ID LIKE '%' + @Issue_Note_ID + '%' OR @Issue_Note_ID = '-1')
													AND (CONVERT(DATE, IM.Issue_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
													AND (IM.Issue_Type = @Issue_Type OR @Issue_Type = '-1')
													AND ((IM.Issue_ID = 
																		CASE 
													
																		WHEN @Issue_Type = 'D' THEN (SELECT Department_ID FROM SETUP_DEPARTMENT_MASTER 
																									 WHERE Department_ID = @Issue_To)
																		WHEN @Issue_Type = 'S' THEN (SELECT Supplier_ID FROM setup_supplier_master
																									WHERE Supplier_ID = @Issue_To)
																		WHEN @Issue_Type = 'B' THEN (ISNULL(PSL.Branch_ID,HHL.Branch_ID))
																		WHEN @Issue_Type = 'E' THEN (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																									WHERE Employee_ID = @Issue_To)END) OR @Issue_To = -1)

													AND (IM.Branch_ID = @Property_ID OR @Property_ID = '-1')
													AND (IM.Warehouse_ID = @Store OR @Store = '-1')
													AND (IM.External_Ref_No1 LIKE '%' + @Issue_Request_ID + '%' OR @Issue_Request_ID = '-1')													
													AND (MPM.Meal_Period_ID = @Meal_Period OR @Meal_Period = '-1')																										

													GROUP BY 
													IM.Transaction_ID
												,	SBM.Branch_Name
												,	IM.Issue_Date
												,	IM.Make_Date
												,	IM.Issue_Type
												,	rm.Transaction_ID
												,	SWM.Warehouse_Name
												,	SWM.Warehouse_ID
												,	IM.External_Ref_No1
												,	IM.Make_ID
												,	SDM2.Name
												,	SSM.Supplier_Name
												,	SEPM2.First_Name
												,	SEPM2.Last_Name
												,	SEPM.User_ID
												,	PSAM.Sent_To
												,	IM.Issue_ID
												,	IM.Is_IDs_Posted
												,	PSAM.System_Activity_ID
												,	IM.Checked_By
												,	IM.Checked_Date
												,	MPM.Meal_Period
												,	MT.Meal_Type
												,	IM.posted_in_gl
												,	PSL.Branch_Name
												,	HHL.Branch_Name
												,	IM.Is_Active
												,	S.StoreReturnIDs
												,	IM.IDs_Posted_Date

													)
													
									,	ISS_NOTE AS (	SELECT MAX(so.System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN  so 
														INNER JOIN ISSUE_MASTER d ON so.Transaction_ID = d.Transaction_ID 
														AND Form_ID = 161 			
														AND (CONVERT(NVARCHAR, ISNULL(d.posted_in_gl, 0)) = @Post OR @Post = '-1')
														AND (CONVERT(NVARCHAR, ISNULL(d.Is_IDs_Posted, 0)) = @IDsPost OR @IDsPost = '-1')
														AND (CONVERT(NVARCHAR, ISNULL(d.Is_Active, 0)) = @Status OR @Status = '-1')													
														AND (d.Transaction_ID LIKE '%' + @Issue_Note_ID + '%' OR @Issue_Note_ID = '-1')
														AND (d.Issue_Type = @Issue_Type OR @Issue_Type = '-1')
														AND (CONVERT(DATE, d.Issue_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
														AND ((d.Issue_ID = 
																		CASE 
													
																		WHEN @Issue_Type = 'D' THEN (SELECT Department_ID FROM SETUP_DEPARTMENT_MASTER 
																									 WHERE Department_ID = @Issue_To)
																		WHEN @Issue_Type = 'S' THEN (SELECT Supplier_ID FROM setup_supplier_master
																									WHERE Supplier_ID = @Issue_To)
																		WHEN @Issue_Type = 'E' THEN (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																									WHERE Employee_ID = @Issue_To)END) OR @Issue_To = -1)

														AND (d.Branch_ID = @Property_ID OR @Property_ID = '-1')
														AND (d.Warehouse_ID = @Store OR @Store = '-1')
														AND (d.External_Ref_No1 LIKE '%' + @Issue_Request_ID + '%' OR @Issue_Request_ID = '-1')
														GROUP BY d.Transaction_ID
													)

													SELECT 
													[Issue ID]
												,	[Store Return ID]
												,	Property
												,	[Issue Type]
												,	[Issue To]
												,	Segment
												,	[Meal Type]
												,	[IR ID / Receipt ID]
												,	[Issue Date]
												,	[Prepared By]
												,	[Prepared Date]
												,	Store
												,	[Major Group]
												,	[Item Group]
												,	[Article ID]
												,	[Item / Article Name]
												,	[Store Return Qty]
												,	[Issued Qty]
												,	[Total Issued Qty]
												,	[Unit Price]
												,	[Total Price]
												,	UoM
												,	Stock
												,	[Exp Type]
												,	[Sent To]
												,	[Checked By]
												,	[Checked Date]
												,	dd.System_Activity_ID
												,	dd.System_Activity_ID AS System_Activity_ID1
												,	[MFF Post]
												,	[IDs Post]
												,	[IDs Posted Date]
												,	[Status]
													FROM DATA dd
													INNER JOIN ISS_NOTE d ON dd.System_Activity_ID = d.System_Activity_ID	
													WHERE 1=1
													AND (dd.CheckedByStatus = @Checked OR @Checked = -1)
													ORDER BY [Issue ID] OPTION (RECOMPILE);
						END												
END