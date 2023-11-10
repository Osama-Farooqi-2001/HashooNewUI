IF OBJECTPROPERTY(OBJECT_ID('SP_GET_REPORT_PURCHASE_RETURN_LIST'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_REPORT_PURCHASE_RETURN_LIST
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_REPORT_PURCHASE_RETURN_LIST]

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
--,		@Checked			NVARCHAR(5)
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
													IM.Transaction_ID AS Issue_ID
											 ,      SBM.Branch_Name
											 ,		'' StoreReturnIDs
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
											 ,		''AS Segment
											 ,		'' AS Meal_Type
											 ,		SWM.Warehouse_Name AS Store
											 ,		SWM.Warehouse_ID
											 ,		CASE WHEN rm.Transaction_ID IS NULL THEN IM.External_Ref_No1 ELSE RM.Transaction_ID END AS IR_ID
											 ,		SCMM.Category_Name AS MajorGroup
											 ,		SCM.Category_Name AS Category
											 ,      INV.Item_ID
											 ,      INV.Name AS Item
											 ,		ID.Serial_No	
											 ,		0 AS StoreReturnQty
											 ,		ID.Quantity AS Issue_Qty
											 ,		CAST((ID.Quantity) AS DECIMAL(18,2)) AS TotalIssuedQty
											 ,		INV.Measurement_Type AS UoM
											 ,		ID.UnitPrice
											 ,		(ISNULL(ID.UnitPrice,0) * ID.Quantity) AS TotalPrice
											 ,		IM.Make_ID AS Prepared_By
											 ,		(SELECT SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To_UserName
											 ,		CASE WHEN ISNULL(inv.Is_Store_Item,0) = 1 THEN 'Stock' ELSE 'Non-Stock' END AS Stock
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
											 ,		CASE WHEN IM.Is_Active = 1 THEN 'Active' ELSE 'Cancelled' END AS Is_Active
													FROM	ISSUE_MASTER IM
													LEFT	JOIN ISSUE_DETAIL ID            ON ID.Transaction_ID = IM.Transaction_ID
													INNER	JOIN SETUP_BRANCH_MASTER SBM    ON SBM.Branch_ID = IM.Branch_ID
													INNER	JOIN setup_warehouse_master SWM ON SWM.Warehouse_ID = IM.Warehouse_ID
													LEFT	OUTER JOIN INVENTORY_setup_item_master INV ON INV.item_id= ID.item_id
													INNER	JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = INV.Category_ID
													INNER	JOIN SETUP_CATEGORY_MASTER SCMM	ON SCMM.Category_ID	=	SCM.Root_Category_ID
													LEFT	OUTER JOIN SETUP_EXPENDITURE_TYPE SETT ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
													INNER	JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON IM.Make_ID = SEPM.User_ID
													INNER	JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM2 ON SECM2.Employee_ID = SEPM.Employee_ID
													LEFT	JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.Employee_ID = IM.Issue_ID AND IM.Issue_Type = 'E'
													LEFT	JOIN SETUP_DEPARTMENT_MASTER SDM2 ON SDM2.Department_ID = IM.Issue_ID AND IM.Issue_Type = 'D'
													LEFT	JOIN ISSUE_MASTER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = IM.Issue_ID AND IM.Issue_Type = 'S'
													LEFT	OUTER JOIN [PSL].dbo.SETUP_BRANCH_MASTER PSL ON PSL.Branch_ID = IM.Issue_ID AND IM.Issue_Type = 'B'
													LEFT	OUTER JOIN [HHL].dbo.SETUP_BRANCH_MASTER HHL ON HHL.Branch_ID = IM.Issue_ID AND IM.Issue_Type = 'B'													 
													INNER	JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN PSAM ON PSAM.Transaction_ID = IM.Transaction_ID AND Form_ID = 161
													LEFT	JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = IM.Receipt_Master_ID
												 
													WHERE 1=1
													AND IM.Document_ID = 7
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
													
													AND (ID.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID = @Category_ID) OR @Category_ID = -1)
													AND (ID.Item_ID = @Item OR @Item = '-1')
													AND (ID.Serial_No = @Serial_No OR @Serial_No = '' OR @Serial_No IS NULL)
													 
													AND (CAST(ISNULL(inv.Is_Store_Item, 0) AS NVARCHAR) = @Stock OR @Stock = '-1')
													AND (SETT.Expenditure_Type_ID = @ExpType OR @ExpType = '-1')
													AND (SCMM.Category_ID = @MajorGroupCategory OR @MajorGroupCategory = '-1'))

												,	ISS_NOTE AS (
																	SELECT Max(so.System_Activity_ID) AS System_Activity_ID
																	FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN so 
																	INNER JOIN ISSUE_MASTER d ON so.Transaction_ID = d.Transaction_ID
																	AND Form_ID = 161 
																	GROUP BY d.Transaction_ID
																)
														
													SELECT *
													FROM DATA dd 
													INNER JOIN ISS_NOTE d ON dd.System_Activity_ID = d.System_Activity_ID
													ORDER BY dd.Issue_ID, dd.Item 
					END
				
					ELSE
					BEGIN


					 
						  ;WITH DATA AS(
											 SELECT DISTINCT 
													IM.Transaction_ID AS Issue_ID
											 ,		'' StoreReturnIDs 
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
											 ,		'' AS Segment
											 ,		'' AS Meal_Type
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
											 ,		CASE WHEN IM.Is_Active = 1 THEN 'Active' ELSE 'Cancelled' END AS Is_Active
													FROM	ISSUE_MASTER IM
													LEFT	JOIN ISSUE_DETAIL ID            ON ID.Transaction_ID = IM.Transaction_ID
													INNER	JOIN SETUP_BRANCH_MASTER SBM    ON SBM.Branch_ID = IM.Branch_ID
													INNER	JOIN setup_warehouse_master SWM ON SWM.Warehouse_ID = IM.Warehouse_ID													
													INNER	JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON IM.Make_ID = SEPM.User_ID
													INNER	JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM2 ON SECM2.Employee_ID = SEPM.Employee_ID
													LEFT	JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.Employee_ID = IM.Issue_ID AND IM.Issue_Type = 'E'
													LEFT	JOIN SETUP_DEPARTMENT_MASTER SDM2 ON SDM2.Department_ID = IM.Issue_ID AND IM.Issue_Type = 'D'
													LEFT	JOIN ISSUE_MASTER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = IM.Issue_ID AND IM.Issue_Type = 'S'
													LEFT	OUTER JOIN [PSL].dbo.SETUP_BRANCH_MASTER PSL ON PSL.Branch_ID = IM.Issue_ID AND IM.Issue_Type = 'B'
													LEFT	OUTER JOIN [HHL].dbo.SETUP_BRANCH_MASTER HHL ON HHL.Branch_ID = IM.Issue_ID AND IM.Issue_Type = 'B'
													 
													INNER	JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN PSAM ON PSAM.Transaction_ID = IM.Transaction_ID AND Form_ID = 161
													LEFT	JOIN receipt_Master rm ON rm.receipt_master_id = IM.receipt_master_id
													
													WHERE 1=1
													AND IM.Document_ID = 7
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
																		WHEN @Issue_Type = 'S' THEN (SELECT Supplier_ID FROM ISSUE_MASTER_SUPPLIER_DETAILS
																									WHERE Supplier_ID = @Issue_To)
																		WHEN @Issue_Type = 'B' THEN (ISNULL(PSL.Branch_ID,HHL.Branch_ID))
																		WHEN @Issue_Type = 'E' THEN (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																									WHERE Employee_ID = @Issue_To)END) OR @Issue_To = -1)

													AND (IM.Branch_ID = @Property_ID OR @Property_ID = '-1') 
													AND (IM.Warehouse_ID = @Store OR @Store = '-1')
													
													AND (ID.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID = @Category_ID) OR @Category_ID = -1)													
												 									
													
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
												,	IM.Document_ID
												 
													
													)

												,	ISS_NOTE AS (SELECT MAX(so.System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN so 
														INNER JOIN ISSUE_MASTER d
														ON so.Transaction_ID = d.Transaction_ID 
														AND Form_ID = 161 
														GROUP BY d.Transaction_ID)
 
														
														SELECT * 
														FROM DATA dd 
														
														INNER JOIN ISS_NOTE d ON dd.System_Activity_ID = d.System_Activity_ID
														ORDER BY dd.Issue_ID 
														
					END		
END