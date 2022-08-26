IF OBJECTPROPERTY(OBJECT_ID('SP_GET_REPORT_PURCHASE_RETURN_LIST_EXCEL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_REPORT_PURCHASE_RETURN_LIST_EXCEL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_REPORT_PURCHASE_RETURN_LIST_EXCEL]
		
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
,		@ByMajorGroup		BIT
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

							 
							  ;WITH DATA AS(
													SELECT  
													IM.Transaction_ID AS [Purchase Return ID]
											 
											 ,      SBM.Branch_Name AS [Property]
											 ,		IM.Issue_Type AS [Issue Type]
											 ,		CASE WHEN IM.Issue_Type		=		'D'		THEN (SDM2.Name)
														 WHEN IM.Issue_Type		=		'S'		THEN (SSM.Supplier_Name)
														 WHEN IM.Issue_Type		=		'B'		THEN (ISNULL(PSL.Branch_Name,HHL.Branch_Name))
														 WHEN IM.Issue_Type		=		'E'		THEN (SEPM2.First_Name + ' ' + SEPM2.Last_Name) END AS [Issue To]
										 
											 
											 ,      FORMAT(IM.Issue_Date, 'dd/MM/yyyy') AS [Return Date]
											 ,		IM.Make_ID AS [Prepared By]
											 ,      FORMAT(IM.Make_Date, 'dd/MM/yyyy') AS [Prepared Date]
											 ,		SWM.Warehouse_Name AS [Store]
											 ,		SCMM.Category_Name AS [Major Group]
											 ,		SCM.Category_Name AS [Item Group]
											 ,      INV.Item_ID AS [Article ID]
											 ,      INV.Name AS [Item / Article Name]
											
											 ,		ID.Quantity AS [Return Qty]
											 ,		CAST((ID.Quantity) AS DECIMAL(18,2)) AS [Total Return Qty]
											 ,		INV.Measurement_Type AS UoM
											 ,		FORMAT(ID.UnitPrice, 'N2') AS [Unit Price]
											 ,		ID.UnitPrice AS [UP]
											 ,		FORMAT((ISNULL(ID.UnitPrice,0) * ID.Quantity), 'N2') AS [Total Price]
											 ,		(ISNULL(ID.UnitPrice,0) * ID.Quantity) AS [TP]
											 ,		CASE WHEN inv.Is_Store_Item = 1 THEN 'Stock' ELSE 'Non-Stock' END AS Stock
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
											 ,		CASE WHEN IM.Is_Active = 1 THEN 'Active' ELSE 'Cancelled' END AS Is_Active
													FROM ISSUE_MASTER IM
													LEFT JOIN ISSUE_DETAIL ID            ON ID.Transaction_ID = IM.Transaction_ID
													INNER JOIN SETUP_BRANCH_MASTER SBM    ON SBM.Branch_ID = IM.Branch_ID
													INNER JOIN setup_warehouse_master SWM ON SWM.Warehouse_ID = IM.Warehouse_ID
													LEFT OUTER JOIN INVENTORY_setup_item_master INV ON INV.item_id= ID.item_id
													LEFT JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = INV.Category_ID
													LEFT JOIN SETUP_CATEGORY_MASTER SCMM ON	SCMM.Category_ID =	SCM.Root_Category_ID
													LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
													INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON IM.Make_ID = SEPM.User_ID
													INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM2 ON SECM2.Employee_ID = SEPM.Employee_ID
													LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.Employee_ID = IM.Issue_ID AND IM.Issue_Type = 'E'
													LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM2 ON SDM2.Department_ID = IM.Issue_ID AND IM.Issue_Type = 'D'
													LEFT OUTER JOIN ISSUE_MASTER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = IM.Issue_ID AND IM.Issue_Type = 'S'
													LEFT OUTER JOIN [PSL].dbo.SETUP_BRANCH_MASTER PSL ON PSL.Branch_ID = IM.Issue_ID AND IM.Issue_Type = 'B'
													LEFT OUTER JOIN [HHL].dbo.SETUP_BRANCH_MASTER HHL ON HHL.Branch_ID = IM.Issue_ID AND IM.Issue_Type = 'B'
													
													INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN PSAM ON PSAM.Transaction_ID = IM.Transaction_ID AND Form_ID = 161
													LEFT JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = IM.Receipt_Master_ID													
													
													WHERE 1=1
													AND (CAST(ISNULL(IM.posted_in_gl, 0) AS NVARCHAR) = @Post OR @Post = '-1')
													AND (CAST(ISNULL(IM.Is_IDs_Posted, 0) AS NVARCHAR) = @IDsPost OR @IDsPost = '-1')
													AND (CAST(ISNULL(IM.Is_Active, 0) AS NVARCHAR) = @Status OR @Status = '-1')													
													AND (IM.Transaction_ID LIKE '%' + @Issue_Note_ID + '%' OR @Issue_Note_ID = '-1')
													AND (IM.Issue_Type = @Issue_Type OR @Issue_Type = '-1')
													AND (CONVERT(DATE, IM.Issue_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
													AND ((IM.Issue_ID = 
																		CASE 
													
																		WHEN @Issue_Type = 'D' THEN (SELECT Department_ID FROM SETUP_DEPARTMENT_MASTER 
																									 WHERE Department_ID = @Issue_To)
																		WHEN @Issue_Type = 'S' THEN (SELECT Supplier_ID FROM ISSUE_MASTER_SUPPLIER_DETAILS
																									WHERE Supplier_ID = @Issue_To)
																		WHEN @Issue_Type = 'B' THEN (ISNULL(PSL.Branch_ID,HHL.Branch_ID))
																		WHEN @Issue_Type = 'E' THEN (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																									WHERE Employee_ID = @Issue_To)END) OR @Issue_To = -1)

													AND (IM.Branch_ID = @Property_ID OR @Property_ID = '-1')
													AND (IM.Warehouse_ID = @Store OR @Store = '-1')
													
													AND (ID.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID IN (SELECT CATEGORY_ID FROM dbo.GET_ITEM_CATEGORY_ALL(CAST(@Category_ID AS BIGINT)))) OR @Category_ID = '-1')
													AND (ID.Item_ID = @Item OR @Item = '-1')
													 
													 
													AND (CAST(ISNULL(inv.Is_Store_Item, 0) AS NVARCHAR) = @Stock OR @Stock = '-1')
													AND (SETT.Expenditure_Type_ID = @ExpType OR @ExpType = '-1')
													AND (SCMM.Category_ID = @MajorGroupCategory OR @MajorGroupCategory = '-1'))

									,	ISS_NOTE AS (	SELECT Max(so.System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN so 
														INNER JOIN ISSUE_MASTER d
														ON so.Transaction_ID = d.Transaction_ID 
														AND Form_ID = 161 
														GROUP BY d.Transaction_ID
													)

													SELECT * FROM DATA dd
													INNER JOIN ISS_NOTE d ON dd.System_Activity_ID = d.System_Activity_ID
													ORDER BY [Purchase Return ID], [Item / Article Name]
						END
						ELSE
						BEGIN


						 
							;WITH	DATA AS(
											 SELECT DISTINCT 
													IM.Transaction_ID AS [Purchase Return ID]
											  
											 ,      SBM.Branch_Name AS [Property]
											 ,		IM.Issue_Type AS [Issue Type]
											 ,		CASE WHEN IM.Issue_Type		=		'D'		THEN (SDM2.Name)
														 WHEN IM.Issue_Type		=		'S'		THEN (SSM.Supplier_Name)
														 WHEN IM.Issue_Type		=		'B'		THEN (ISNULL(PSL.Branch_Name,HHL.Branch_Name))
														 WHEN IM.Issue_Type		=		'E'		THEN (SEPM2.First_Name + ' ' + SEPM2.Last_Name) END AS [Issue To]
											 
											 
											 ,      FORMAT(IM.Issue_Date, 'dd/MM/yyyy') AS [Return Date]
											 ,		IM.Make_ID AS [Prepared By]
											 ,      FORMAT(IM.Make_Date, 'dd/MM/yyyy') AS [Prepared Date]
											 ,		SWM.Warehouse_Name AS [Store]
											 ,		'' AS [Major Group]
											 ,		'' AS [Item Group]
											 ,      '' AS [Article ID]
											 ,      '' AS [Item / Article Name]
											 
											 ,		0 AS [Return Qty]
											
											 ,		CAST(0 AS DECIMAL(18,2)) AS [Unit Price]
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
													ELSE 'Un-Posted' END AS Post
											 ,      CASE WHEN (IM.Is_IDs_Posted)=1
													THEN 'Posted'
													ELSE 'Un-Posted' END AS [IDs Post]
											 ,		CASE WHEN IM.Is_Active = 1 THEN 'Active' ELSE 'Cancelled' END AS Is_Active
													FROM ISSUE_MASTER IM
													LEFT JOIN ISSUE_DETAIL ID            ON ID.Transaction_ID = IM.Transaction_ID
													INNER JOIN SETUP_BRANCH_MASTER SBM    ON SBM.Branch_ID = IM.Branch_ID
													INNER JOIN setup_warehouse_master SWM ON SWM.Warehouse_ID = IM.Warehouse_ID													
													INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON IM.Make_ID = SEPM.User_ID
													INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM2 ON SECM2.Employee_ID = SEPM.Employee_ID
													LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.Employee_ID = IM.Issue_ID AND IM.Issue_Type = 'E'
													LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM2 ON SDM2.Department_ID = IM.Issue_ID AND IM.Issue_Type = 'D'
													LEFT OUTER JOIN ISSUE_MASTER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = IM.Issue_ID AND IM.Issue_Type = 'S'
													LEFT OUTER JOIN [PSL].dbo.SETUP_BRANCH_MASTER PSL					ON		PSL.Branch_ID			=		IM.Issue_ID		AND		IM.Issue_Type = 'B'
													LEFT OUTER JOIN [HHL].dbo.SETUP_BRANCH_MASTER HHL					ON		HHL.Branch_ID			=		IM.Issue_ID		AND		IM.Issue_Type = 'B'
													
													INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN PSAM ON PSAM.Transaction_ID = IM.Transaction_ID AND Form_ID = 161
													LEFT JOIN receipt_Master rm ON rm.receipt_master_id = IM.receipt_master_id
													
													WHERE 1=1
													AND (CAST(ISNULL(IM.posted_in_gl, 0) AS NVARCHAR) = @Post OR @Post = '-1')
													AND (CAST(ISNULL(IM.Is_IDs_Posted, 0) AS NVARCHAR) = @IDsPost OR @IDsPost = '-1')
													AND (CAST(ISNULL(IM.Is_Active, 0) AS NVARCHAR) = @Status OR @Status = '-1')																																
													AND (IM.Transaction_ID LIKE '%' + @Issue_Note_ID + '%' OR @Issue_Note_ID = '-1')
													AND (CONVERT(DATE, IM.Issue_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
													AND (IM.Issue_Type = @Issue_Type OR @Issue_Type = '-1')
													AND ((IM.Issue_ID = 
																		CASE 
													
																		WHEN @Issue_Type = 'D' THEN (SELECT Department_ID FROM SETUP_DEPARTMENT_MASTER 
																									 WHERE Department_ID = @Issue_To)
																		WHEN @Issue_Type = 'S' THEN (SELECT Supplier_ID FROM ISSUE_MASTER_SUPPLIER_DETAILS
																									WHERE Supplier_ID = @Issue_To)
																		WHEN @Issue_Type = 'B' THEN (ISNULL(PSL.Branch_ID,HHL.Branch_ID))
																		WHEN @Issue_Type = 'E' THEN (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																									WHERE Employee_ID = @Issue_To)END) OR @Issue_To = -1)

													AND (IM.Branch_ID = @Property_ID OR @Property_ID = '-1')
													AND (IM.Warehouse_ID = @Store OR @Store = '-1')
													
												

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
												 
												,	IM.posted_in_gl
												,	PSL.Branch_Name
												,	HHL.Branch_Name
												,	IM.Is_Active
												 
													)
													
									,	ISS_NOTE AS (	SELECT MAX(so.System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN so 
														INNER JOIN ISSUE_MASTER d
														ON so.Transaction_ID = d.Transaction_ID 
														AND Form_ID = 161 
														GROUP BY d.Transaction_ID
													)

													SELECT * FROM DATA dd
													INNER JOIN ISS_NOTE d ON dd.System_Activity_ID = d.System_Activity_ID													
													ORDER BY [Purchase Return ID]
						END												
END