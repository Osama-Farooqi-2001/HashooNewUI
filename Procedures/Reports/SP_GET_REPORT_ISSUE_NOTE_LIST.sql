IF OBJECTPROPERTY(OBJECT_ID('SP_GET_REPORT_ISSUE_NOTE_LIST'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_REPORT_ISSUE_NOTE_LIST
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_REPORT_ISSUE_NOTE_LIST]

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
,		@StartRecord		INT
,		@ShowItems			BIT
,		@Stock				NVARCHAR(5)
,		@ExpType			NVARCHAR(5)
,		@Post				NVARCHAR(5)
,		@Status				NVARCHAR(5)
,		@Checked			INT
,		@MajorGroupCategory	NVARCHAR(5)
,		@IDsPost			NVARCHAR(5)

WITH RECOMPILE

AS 
BEGIN

--DECLARE @PageSize   int,


--SELECT 
--	@PageSize = Page_Size
--FROM SETUP_PAGING_MASTER
--WHERE 
--1 = 1
--AND Form_Id = 331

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
									LEFT JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
									INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = RD.Item_ID									
									LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
									WHERE 1=1
									AND (RM.DocumentTR_ID = 'Store Return')									
									AND (RM.Origin_Type = 'D')
									AND (RM.Is_Active = 1)
									AND (RM.Checked_By <> '' OR RM.Checked_By IS NOT NULL)
									AND (RM.Branch_ID = @Property_ID OR @Property_ID = '-1')
									AND (RM.Warehouse_ID = @Store OR @Store = '-1')
									AND (CAST(ISNULL(RM.Is_Active, 0) AS NVARCHAR) = @Status OR @Status = '-1')
									AND (CAST(ISNULL(inv.Is_Store_Item, 0) AS NVARCHAR) = @Stock OR @Stock = '-1')
									AND (SETT.Expenditure_Type_ID = @ExpType OR @ExpType = '-1')									
									AND (CONVERT(DATE, RM.Receipt_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))									
									AND (RD.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID = @Category_ID) OR @Category_ID = -1)
									AND (RD.Item_ID = @Item OR @Item = '-1')
									GROUP BY RD.Item_ID, RM.Issue_Note_Transaction_ID

							  )
							  
							  
							  ,DATA AS(													
													SELECT  
													IM.Transaction_ID AS Issue_ID
											 ,      SBM.Branch_Name
											 ,		S.StoreReturnIDs
											 ,		CASE WHEN IM.Document_ID = 3 OR IM.Document_ID = 55 THEN 'Inventory/Transactions/Issue.aspx?OperationMode=Edit&SentTo='
														 WHEN IM.Document_ID = 7 THEN 'Inventory/Transactions/PurchaseReturn.aspx?OperationMode=Edit&SentTo='
													END AS Link
											 ,		IM.Issue_Date
											 ,      IM.Make_Date AS Prepared_Date
											 ,		IM.Issue_Type
											 ,		CASE	
															WHEN IM.Issue_Type		=	'D' THEN (SDM2.Name)
															WHEN IM.Issue_Type		=	'S' THEN (SSM.Supplier_Name)
															WHEN IM.Issue_Type		=	'B' THEN (ISNULL(PSL.Branch_Name,HHL.Branch_Name))
															WHEN IM.Issue_Type		=	'E' THEN (SEPM2.First_Name + ' ' + SEPM2.Last_Name) 
													END AS [Issue_To]
											 ,		MPM.Meal_Period AS Segment
											 ,		MT.Meal_Type AS Meal_Type
											 ,		SWM.Warehouse_Name AS Store
											 ,		SWM.Warehouse_ID
											 ,		CASE WHEN rm.Transaction_ID IS NULL THEN IM.External_Ref_No1 ELSE RM.Transaction_ID END AS IR_ID
											 ,		SCMM.Category_Name AS MajorGroup
											 ,		SCM.Category_Name AS Category
											 ,      ID.Item_ID
											 ,      INV.Name AS Item
											 ,		ID.Serial_No	
											 ,		ISNULL(S.StoreReturnQty,0.00) AS StoreReturnQty
											 ,		SUM(ID.Quantity) AS Issue_Qty
											 ,		CAST((SUM(ID.Quantity) - ISNULL(S.StoreReturnQty,0.00)) AS DECIMAL(18,2)) AS TotalIssuedQty
											 ,		INV.Measurement_Type AS UoM
											 ,		ID.UnitPrice
											 ,		(ISNULL(ID.UnitPrice,0) * SUM(ID.Quantity)) - (ISNULL(S.TotalStoreReturn,0.00)) AS TotalPrice
											 --,		(ISNULL(IT.UnitPrice,0) * (IT.Quantity)) - (ISNULL(S.TotalStoreReturn,0.00)) AS TotalPrice
											 ,		IM.Make_ID AS Prepared_By
											 ,		(SELECT SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To_UserName
											 ,		CASE WHEN ISNULL(INV.Is_Store_Item,0) = 1 THEN 'Stock' ELSE 'Non-Stock' END AS Stock
											 ,		SETT.Expenditure_Type_Name
											 ,		PSAM.System_Activity_ID
											 ,		ISNULL(IM.Checked_By,'') AS Checked_By
											 ,		IM.Checked_Date
											 ,      CASE WHEN (IM.posted_in_gl)=1
													THEN 'Posted'
													ELSE 'Un-Posted' END AS posted_in_gl
											 ,      CASE WHEN (IM.Is_IDs_Posted)=1
													THEN 'Posted'
													ELSE 'Un-Posted' END AS IDsPost
											 ,		IM.IDs_Posted_Date AS [IDs Posted Date]
											 ,		CASE WHEN IM.Is_Active = 1 THEN 'Active' ELSE 'Cancelled' END AS Is_Active
											 ,		CASE WHEN (IM.Checked_Date IS NOT NULL OR IM.Checked_Date <> '') THEN 1 ELSE 0 END AS CheckedByStatus
													FROM	ISSUE_MASTER IM
													LEFT	JOIN ISSUE_DETAIL ID            ON ID.Transaction_ID = IM.Transaction_ID
													INNER	JOIN SETUP_BRANCH_MASTER SBM    ON SBM.Branch_ID = IM.Branch_ID
													INNER	JOIN setup_warehouse_master SWM ON SWM.Warehouse_ID = IM.Warehouse_ID
													LEFT	OUTER JOIN INVENTORY_setup_item_master INV ON INV.item_id= ID.Item_ID
													INNER	JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = INV.Category_ID
													INNER	JOIN SETUP_CATEGORY_MASTER SCMM	ON SCMM.Category_ID	=	SCM.Root_Category_ID
													LEFT	OUTER JOIN SETUP_EXPENDITURE_TYPE SETT ON SETT.Expenditure_Type_ID = INV.Expenditure_Type_ID
													INNER	JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON IM.Make_ID = SEPM.User_ID
													INNER	JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM2 ON SECM2.Employee_ID = SEPM.Employee_ID
													LEFT	JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.Employee_ID = IM.Issue_ID AND IM.Issue_Type = 'E'
													LEFT	JOIN SETUP_DEPARTMENT_MASTER SDM2 ON SDM2.Department_ID = IM.Issue_ID AND IM.Issue_Type = 'D'
													LEFT	JOIN setup_supplier_master SSM ON SSM.Supplier_ID = IM.Issue_ID AND IM.Issue_Type = 'S'
													LEFT	OUTER JOIN [PSL].dbo.SETUP_BRANCH_MASTER PSL ON PSL.Branch_ID = IM.Issue_ID AND IM.Issue_Type = 'B'
													LEFT	OUTER JOIN [HHL].dbo.SETUP_BRANCH_MASTER HHL ON HHL.Branch_ID = IM.Issue_ID AND IM.Issue_Type = 'B'
													LEFT	JOIN mrr_master MRR ON MRR.Transaction_ID = IM.External_Ref_No1
													LEFT	JOIN Meal_Period_Master MPM ON MPM.Meal_Period_ID = MRR.Meal_Period_ID
													LEFT	JOIN Meal_Type MT ON MT.Meal_Type_ID = MRR.Meal_Type_ID
													INNER	JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN PSAM ON PSAM.Transaction_ID = IM.Transaction_ID AND Form_ID = 161
													LEFT	JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = IM.Receipt_Master_ID
													LEFT	JOIN SR S ON S.Item_ID = ID.Item_ID AND S.Issue_Note_Transaction_ID = IM.Transaction_ID
													WHERE 1=1
													AND (IM.Document_ID <> 7)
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
																		WHEN @Issue_Type = 'S' THEN (SELECT Supplier_ID FROM setup_supplier_master
																									WHERE Supplier_ID = @Issue_To)
																		WHEN @Issue_Type = 'B' THEN (ISNULL(PSL.Branch_ID,HHL.Branch_ID))
																		WHEN @Issue_Type = 'E' THEN (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																									WHERE Employee_ID = @Issue_To)END) OR @Issue_To = -1)

													AND (IM.Branch_ID = @Property_ID OR @Property_ID = '-1') 
													AND (IM.Warehouse_ID = @Store OR @Store = '-1')
													AND (IM.External_Ref_No1 LIKE '%' + @Issue_Request_ID + '%' OR @Issue_Request_ID = '-1') 
													AND (INV.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID = @Category_ID) OR @Category_ID = -1)
													AND (ID.Item_ID = @Item OR @Item = '-1')
													AND (ID.Serial_No = @Serial_No OR @Serial_No = '' OR @Serial_No IS NULL)
													AND (MPM.Meal_Period_ID = @Meal_Period OR @Meal_Period = '-1')
													AND (CAST(ISNULL(INV.Is_Store_Item, 0) AS NVARCHAR) = @Stock OR @Stock = '-1')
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
													,		ID.Item_ID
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

												,	ISS_NOTE AS (SELECT Max(so.System_Activity_ID) AS System_Activity_ID
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN so 
														INNER JOIN ISSUE_MASTER d ON so.Transaction_ID = d.Transaction_ID
														AND Form_ID = 161 
														GROUP BY d.Transaction_ID)
														
													SELECT *
													FROM DATA dd 
													INNER JOIN ISS_NOTE d ON dd.System_Activity_ID = d.System_Activity_ID
													WHERE 1=1
													AND (dd.CheckedByStatus = @Checked OR @Checked = -1)
													ORDER BY dd.Issue_ID, dd.Item OPTION (RECOMPILE);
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
									LEFT JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
									INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = RD.Item_ID
									LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
									WHERE 1=1
									AND (RM.DocumentTR_ID = 'Store Return')									
									AND (RM.Origin_Type = 'D')
									AND (RM.Is_Active = 1)
									AND (RM.Checked_By <> '' OR RM.Checked_By IS NOT NULL)
									AND (RM.Branch_ID = @Property_ID OR @Property_ID = '-1')
									AND (RM.Warehouse_ID = @Store OR @Store = '-1')
									AND (CAST(ISNULL(RM.Is_Active, 0) AS NVARCHAR) = @Status OR @Status = '-1')
									AND (CAST(ISNULL(inv.Is_Store_Item, 0) AS NVARCHAR) = @Stock OR @Stock = '-1')
									AND (SETT.Expenditure_Type_ID = @ExpType OR @ExpType = '-1')									
									AND (CONVERT(DATE, RM.Receipt_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))									
									AND (RD.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID = @Category_ID) OR @Category_ID = -1)
									AND (RD.Item_ID = @Item OR @Item = '-1')
									GROUP BY RD.Item_ID, RM.Issue_Note_Transaction_ID

							  )
						  , DATA AS(
											 SELECT DISTINCT 
													IM.Transaction_ID AS Issue_ID
											 ,		S.StoreReturnIDs 
											 ,      SBM.Branch_Name
											 ,		IM.Issue_Date
											 ,		CASE WHEN IM.Document_ID = 3 OR IM.Document_ID = 55 THEN 'Inventory/Transactions/Issue.aspx?OperationMode=Edit&SentTo='
														 WHEN IM.Document_ID = 7 THEN 'Inventory/Transactions/PurchaseReturn.aspx?OperationMode=Edit&SentTo='
													END AS Link
											 ,      IM.Make_Date AS Prepared_Date
											 ,		IM.Issue_Type
											 ,		CASE	
															WHEN IM.Issue_Type		=	'D' THEN (SDM2.Name)
															WHEN IM.Issue_Type		=	'S' THEN (SSM.Supplier_Name)
															WHEN IM.Issue_Type		=	'B' THEN (ISNULL(PSL.Branch_Name,HHL.Branch_Name))
															WHEN IM.Issue_Type		=	'E' THEN (SEPM2.First_Name + ' ' + SEPM2.Last_Name) 
													END AS [Issue_To]
											 ,		MPM.Meal_Period AS Segment
											 ,		MT.Meal_Type AS Meal_Type
											 ,		SWM.Warehouse_Name AS Store
											 ,		SWM.Warehouse_ID
											 ,		CASE WHEN rm.Transaction_ID IS NULL THEN IM.External_Ref_No1 ELSE RM.Transaction_ID END AS IR_ID
											 ,		'' AS MajorGroup
											 ,		'' AS Category
											 ,      '' AS Item_ID
											 ,      '' AS Item
											 ,		'' AS Serial_No
											 ,		CAST(0 AS DECIMAL(18,2)) AS StoreReturnQty
											 ,		CAST(0 AS DECIMAL(18,2)) AS Issue_Qty
											 ,		CAST(0 AS DECIMAL(18,2)) AS TotalIssuedQty
											 ,		'' AS UoM
											 ,		CAST(0 AS DECIMAL(18,2)) AS UnitPrice
											 ,		0 AS TotalPrice
											 ,		IM.Make_ID AS Prepared_By
											 ,		(SELECT SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To_UserName
											 ,		'' AS Stock
											 ,		'' AS Expenditure_Type_Names
											 ,		PSAM.System_Activity_ID
											 ,		ISNULL(IM.Checked_By,'') AS Checked_By
											 ,		IM.Checked_Date
											 ,      CASE WHEN (IM.posted_in_gl) = 1
													THEN 'Posted'
													ELSE 'Un-Posted' END AS posted_in_gl
											 ,      CASE WHEN (IM.Is_IDs_Posted) = 1
													THEN 'Posted'
													ELSE 'Un-Posted' END AS IDsPost
											 ,		IM.IDs_Posted_Date AS [IDs Posted Date]
											 ,		CASE WHEN IM.Is_Active = 1 THEN 'Active' ELSE 'Cancelled' END AS Is_Active
											 ,		CASE WHEN (IM.Checked_Date IS NOT NULL OR IM.Checked_Date <> '') THEN 1 ELSE 0 END AS CheckedByStatus
													FROM	ISSUE_MASTER IM
													LEFT	JOIN ISSUE_DETAIL ID            ON ID.Transaction_ID = IM.Transaction_ID
													INNER	JOIN SETUP_BRANCH_MASTER SBM    ON SBM.Branch_ID = IM.Branch_ID
													INNER	JOIN setup_warehouse_master SWM ON SWM.Warehouse_ID = IM.Warehouse_ID													
													INNER	JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON IM.Make_ID = SEPM.User_ID
													INNER	JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM2 ON SECM2.Employee_ID = SEPM.Employee_ID
													LEFT	JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.Employee_ID = IM.Issue_ID AND IM.Issue_Type = 'E'
													LEFT	JOIN SETUP_DEPARTMENT_MASTER SDM2 ON SDM2.Department_ID = IM.Issue_ID AND IM.Issue_Type = 'D'
													LEFT	JOIN setup_supplier_master SSM ON SSM.Supplier_ID = IM.Issue_ID AND IM.Issue_Type = 'S'
													LEFT	OUTER JOIN [PSL].dbo.SETUP_BRANCH_MASTER PSL ON PSL.Branch_ID = IM.Issue_ID AND IM.Issue_Type = 'B'
													LEFT	OUTER JOIN [HHL].dbo.SETUP_BRANCH_MASTER HHL ON HHL.Branch_ID = IM.Issue_ID AND IM.Issue_Type = 'B'
													LEFT	JOIN mrr_master MRR ON MRR.Transaction_ID = IM.External_Ref_No1
													LEFT	JOIN Meal_Period_Master MPM ON MPM.Meal_Period_ID = MRR.Meal_Period_ID
													LEFT	JOIN Meal_Type MT ON MT.Meal_Type_ID = MRR.Meal_Type_ID
													INNER	JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN PSAM ON PSAM.Transaction_ID = IM.Transaction_ID AND Form_ID = 161
													LEFT	JOIN receipt_Master rm ON rm.receipt_master_id = IM.receipt_master_id
													LEFT	JOIN SR S ON S.Issue_Note_Transaction_ID = IM.Transaction_ID AND ID.Item_ID = S.Item_ID
													WHERE 1=1
													AND (IM.Document_ID <> 7)
													AND (CAST(ISNULL(IM.posted_in_gl, 0) AS NVARCHAR) = @Post OR @Post = '-1')
													AND (CAST(ISNULL(IM.Is_IDs_Posted, 0) AS NVARCHAR) = @IDsPost OR @IDsPost = '-1')
													AND (CAST(ISNULL(IM.Is_Active, 0) AS NVARCHAR) = @Status OR @Status = '-1')
													AND (IM.Transaction_ID LIKE '%' + @Issue_Note_ID + '%' OR @Issue_Note_ID = '-1')
									
													AND (CONVERT(DATE, IM.Issue_Date) BETWEEN CONVERT(VARCHAR,@From_Date) AND CONVERT(VARCHAR,@To_Date))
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
													AND (ID.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID = @Category_ID) OR @Category_ID = -1)													
													AND (MPM.Meal_Period_ID = @Meal_Period OR @Meal_Period = '-1')													
													
												--	GROUP BY 
												--	IM.Transaction_ID
												--,	SBM.Branch_Name
												--,	IM.Issue_Date
												--,	IM.Make_Date
												--,	IM.Issue_Type
												--,	rm.Transaction_ID
												--,	SWM.Warehouse_Name
												--,	SWM.Warehouse_ID
												--,	IM.External_Ref_No1
												--,	IM.Make_ID
												--,	SDM2.Name
												--,	SSM.Supplier_Name
												--,	SEPM2.First_Name
												--,	SEPM2.Last_Name
												--,	SEPM.User_ID
												--,	PSAM.Sent_To
												--,	IM.Issue_ID
												--,	IM.Is_IDs_Posted
												--,	PSAM.System_Activity_ID
												--,	IM.Checked_By
												--,	IM.Checked_Date
												--,	MPM.Meal_Period
												--,	MT.Meal_Type
												--,	IM.posted_in_gl
												--,	PSL.Branch_Name
												--,	HHL.Branch_Name
												--,	IM.Is_Active
												--,	IM.Document_ID
												--,	S.StoreReturnIDs
													
													)

												,	ISS_NOTE AS (SELECT MAX(so.System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN so 
														INNER JOIN ISSUE_MASTER d
														ON so.Transaction_ID = d.Transaction_ID 
														AND Form_ID = 161 
														GROUP BY d.Transaction_ID)

												--,	GetData as(
												--			select COUNT(*) AS Count
												--		,(	SELECT CONVERT(VARCHAR(MAX), @PageSize)) AS PageSize 
														
												--			FROM data dt 
												--			INNER JOIN	ISS_NOTE d ON dt.System_Activity_ID = d.System_Activity_ID
														
												--		)  
														
														SELECT * 
														FROM DATA dd 
														--CROSS JOIN GetData 
														INNER JOIN ISS_NOTE d ON dd.System_Activity_ID = d.System_Activity_ID
														WHERE 1=1
														AND (dd.CheckedByStatus = @Checked OR @Checked = -1)
														ORDER BY dd.Issue_ID OPTION (RECOMPILE);
														--OFFSET @StartRecord ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE);
					END		
END