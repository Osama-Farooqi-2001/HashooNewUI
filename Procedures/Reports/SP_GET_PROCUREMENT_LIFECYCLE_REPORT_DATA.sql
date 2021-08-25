IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PROCUREMENT_LIFECYCLE_REPORT_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PROCUREMENT_LIFECYCLE_REPORT_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Getting Procurement Lifecycle Report Data.

ZA = ZUHAIR ALI


<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        11-08-2021       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_PROCUREMENT_LIFECYCLE_REPORT_DATA]
		@Property			BIGINT
,		@FromDate			DATETIME = NULL
,		@ToDate				DATETIME = NULL
,		@StartRecord		INT
,		@CatNonCat			INT
,		@IsExcelDownload	INT
,		@Form_ID			INT
,		@MajorGroupCategory INT
,		@ShowArticles		INT
,		@PRID				NVARCHAR(30)
,		@PR_Type			NVARCHAR(30)
,		@Expense_Type		NVARCHAR(30)
,		@Item_ID			NVARCHAR(30)

AS 

BEGIN

DECLARE @PageSize INT

SELECT @PageSize = Page_Size
FROM SETUP_PAGING_MASTER
WHERE 
1 = 1
AND Form_Id = @Form_ID

			IF @FromDate IS NULL OR @FromDate = ''
			BEGIN
				SELECT @FromDate = '1/1/1990'
			END

			IF @ToDate IS NULL OR @ToDate =''
			BEGIN
				SELECT @ToDate = '1/1/2999'
			END 

			IF @IsExcelDownload = 0 AND @ShowArticles = 1

			BEGIN

			;WITH PRLastApprovedDate AS (

					SELECT AMR.Administrative_Material_Requisition_ID,ISNULL(Approved10_Date,ISNULL(Approved9_Date,ISNULL(Approved8_Date,ISNULL(Approved7_Date,ISNULL(Approved6_Date,ISNULL(Approved5_Date,ISNULL(Approved6_Date,ISNULL(Approved5_Date,ISNULL(Approved4_Date,Approved3_Date))))))))) AS LastApprovedDate
					FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR
					WHERE 1=1
					AND (Status_ID <> 3)
					AND (AMR.Is_last_Approval = 1)
					AND (AMR.BranchID = @Property OR @Property = -1)
					AND (AMR.Category_Id = @MajorGroupCategory OR @MajorGroupCategory = -1)
					AND (AMR.Transaction_ID = @PRID OR @PRID = '-1')
					AND (AMR.AMR_Type_ID = @PR_Type OR @PR_Type = '-1')
					AND (AMR.Expenditure_Type_ID = @Expense_Type OR @Expense_Type = '-1')
					AND (CONVERT(DATE, AMR.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
					AND (AMR.Is_Catalog = @CatNonCat OR @CatNonCat = -1)

					)

			,POLastApprovedDate AS (

					SELECT PO.Purchase_Order_ID, ISNULL(Approved5_Date,ISNULL(Approved4_Date,ISNULL(Approved3_Date,Approved2_Date))) AS LastApprovedDate
					FROM PURCHASE_ORDER_MASTER PO
					WHERE 1=1
					AND (Status_ID <> 3)
					AND (PO.Is_last_Approval = 1)
					AND (PO.Branch_ID = @Property OR @Property = -1)
					AND (CONVERT(DATE, PO.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
					AND (PO.Is_Catalogue = @CatNonCat OR @CatNonCat = -1)

					)



			,	DATA AS (
			
					 SELECT DISTINCT

					 CM.Company_Name AS [Company]
					,SBM.Branch_Name AS [Property]
					,DM.Name AS [Department]
					,SD.Administrative_Material_Requisition_ID 
					,SD.Transaction_ID AS [PR ID]
					,SD.Prepared_By_ID AS [Prepared By]
					,SD.Prepared_Date AS [Prepared Date]
					,SM.AMR_Type_Name AS [PR Type]
					,CASE WHEN SD.Is_Catalog = 1 THEN 'Yes' ELSE 'No' END [Catalogue/NonCatalogue]
					,SETT.Expenditure_Type_Name AS [Expenditure Type]
					,CMM.Category_Name AS [Major Group]
					,ISM.Name AS [Item/Article Name]
					,CAST(ISNULL(AMRID.Quantity,0.00) AS DECIMAL(18,2)) AS [PR Qty]
					,ISM.Measurement_Type AS [UoM]
					,AMRID.Estimated_Unit_Price AS [Unit Price]
					,ISNULL(DATEDIFF(DAY,SD.Prepared_Date, LAPP.LastApprovedDate),0) AS [PR Approval Aging]
					,ISNULL(DATEDIFF(DAY,LAPP.LastApprovedDate, POM.Prepared_Date),0) AS [PR to PO Conversion Aging]
					,CASE WHEN SD.Is_Closed = 1 THEN 'Yes' ELSE 'No' END AS [PR Close Status]
					,POM.Transaction_ID AS [PO ID]
					,CAST(POID.Quantity AS DECIMAL(18,2)) AS [PO Qty]
					,POM.Prepared_By_ID AS [PO Created By]
					,POM.Prepared_Date AS [PO Creation Date]
					,ISNULL(DATEDIFF(DAY,POM.Prepared_Date, POLAD.LastApprovedDate),0) AS [PO Approval Aging]
					,CASE WHEN POM.IsSupplierApproved = 1 THEN 'PO Accepted' WHEN POM.IsSupplierApproved = 0 THEN 'Disapproved' WHEN POM.IsSupplierApproved IS NULL THEN 'Pending' END AS [Supplier Acceptance]
					,POM.IsSupplierApprovedDate AS [Supplier Approval Date]
					,CASE WHEN POM.Is_Closed = 1 THEN 'Yes' ELSE 'No' END AS [PO Close Status]
					,RM.Transaction_ID AS [Receipt ID]
					,RM.Receipt_Date AS [Receipt Date]
					,RECC.User_ID AS [Receipt Created By]
					,CAST(ISNULL(RD.Quantity,0) - ISNULL(RD.Rejected_Qty,0) AS DECIMAL(18,2)) AS [Received Qty]
					,ISNULL(DATEDIFF(DAY,POLAD.LastApprovedDate, RM.Receipt_Date),0) AS [PO to Receiving Conversion]
					,SEPM.User_ID AS [PR Sent To]
					,CASE WHEN POM.Status_ID = 3 THEN 'Cancelled' ELSE 'Active' END AS [PO Status]					
					,PSAM.System_Activity_ID AS System_Activity_ID
					FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER SD
					INNER JOIN SETUP_AMR_TYPE_MASTER SM ON SD.AMR_Type_ID = SM.AMR_Type_ID
					INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID ON AMRID.Administrative_Material_Requisition_ID = SD.Administrative_Material_Requisition_ID
					INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR PSAM ON SD.Administrative_Material_Requisition_ID = PSAM.Transaction_ID AND Form_ID = 102
					INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = PSAM.Sent_To
					INNER JOIN SETUP_BRANCH_MASTER sbm ON sbm.branch_id = sd.branchid
					INNER JOIN SETUP_COMPANY_MASTER CM ON CM.Company_ID = SBM.Company_ID
					INNER JOIN SETUP_DEPARTMENT_MASTER DM ON DM.Department_ID = SD.Request_For_Department_ID
					LEFT JOIN PRLastApprovedDate LAPP ON LAPP.Administrative_Material_Requisition_ID = SD.Administrative_Material_Requisition_ID
					LEFT JOIN PURCHASE_ORDER_SOURCE_DETAIL POSD ON POSD.Source_Transaction_ID = SD.Transaction_ID
					LEFT JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = POSD.Purchase_Order_ID
					LEFT JOIN POLastApprovedDate POLAD ON POLAD.Purchase_Order_ID = POM.Purchase_Order_ID
					LEFT JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.Purchase_Order_ID = POM.Purchase_Order_ID
					INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = AMRID.Item_ID
					INNER JOIN SETUP_EXPENDITURE_TYPE SETT ON SETT.Expenditure_Type_ID = SD.Expenditure_Type_ID
					INNER JOIN SETUP_CATEGORY_MASTER CMM ON CMM.Category_ID = SD.Category_Id
					LEFT JOIN RECEIPT_SOURCE_DETAIL RSD ON RSD.PO_ID = POM.Purchase_Order_ID
					LEFT JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RSD.Receipt_Master_ID
					LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER RECC ON RECC.Employee_ID = RM.Make_ID
					LEFT JOIN RECEIPT_DETAIL RD ON RD.Receipt_Master_ID = RM.Receipt_Master_ID AND RD.PO_Item_Detail_ID = POID.PO_Item_Detail_ID 
					WHERE 1=1
						  AND (SD.Status_ID <> 3)
						  AND (POM.Status_ID <> 3)
						  AND (RM.Is_Active = 1)						  
						  AND (SD.BranchID = @Property OR @Property = -1)
						  AND (CONVERT(DATE, SD.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
						  AND (SD.Category_Id = @MajorGroupCategory OR @MajorGroupCategory = -1)
						  AND (SD.AMR_Type_ID = @PR_Type OR @PR_Type = '-1')
						  AND (SD.Expenditure_Type_ID = @Expense_Type OR @Expense_Type = '-1')
						  AND (AMRID.Item_ID = @Item_ID  OR @Item_ID = '-1')
						  AND (SD.Transaction_ID = @PRID OR @PRID = '-1')
						  AND (SD.Is_Catalog = @CatNonCat OR @CatNonCat = -1)
					)

					,	PRANDPO AS (SELECT MAX(SO.System_Activity_ID) AS System_Activity_ID 
						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR SO 
						INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER d ON SO.Transaction_ID = d.Administrative_Material_Requisition_ID AND Form_ID = 102
						WHERE 1=1
						GROUP BY Administrative_Material_Requisition_ID
						)

					,GetData AS (
									SELECT COUNT(*) AS Count
								,	(SELECT CONVERT(VARCHAR(MAX),@pageSize)) AS PageSize 
									FROM DATA dt 
									INNER JOIN PRANDPO d ON dt.System_Activity_ID = d.System_Activity_ID
								)
					
					SELECT DISTINCT
					Company
				,	Property
				,	Department
				,	[PR ID]
				,	[Prepared By]
				,	[Prepared Date]
				,	[PR Type]
				,	[Catalogue/NonCatalogue]
				,	[Expenditure Type]
				,	[Major Group]
				,	[Item/Article Name]
				,	[PR Qty]
				,	[UoM]
				,	[Unit Price]
				,	[PR Approval Aging]
				,	[PR to PO Conversion Aging]
				,	[PR Close Status]
				,	[PO ID]
				,	[PO Qty]
				,	[PO Created By]
				,	[PO Creation Date]
				,	[PO Approval Aging]
				,	[PR Approval Aging] + [PO Approval Aging] AS [PR/PO Accumilative Aging]
				,	[Supplier Acceptance]
				,	[Supplier Approval Date]
				,	[PO Close Status]
				,	[Receipt ID]
				,	[Receipt Date]
				,	[Receipt Created By]
				,	[Received Qty]
				,	[PO to Receiving Conversion]
				,	[PR Sent To]
				,	[PO Status]
				,	Administrative_Material_Requisition_ID
				,	[Count]
				,	PageSize
					FROM DATA dd
					INNER JOIN PRANDPO d ON dd.System_Activity_ID = d.System_Activity_ID
					CROSS JOIN GetData 
					ORDER BY dd.[PR ID] OFFSET @StartRecord ROWS FETCH NEXT @PageSize ROWS ONLY OPTION (RECOMPILE);

			END

			ELSE IF @IsExcelDownload = 1 AND @ShowArticles = 1

			BEGIN

			;WITH PRLastApprovedDate AS (

					SELECT AMR.Administrative_Material_Requisition_ID,ISNULL(Approved10_Date,ISNULL(Approved9_Date,ISNULL(Approved8_Date,ISNULL(Approved7_Date,ISNULL(Approved6_Date,ISNULL(Approved5_Date,ISNULL(Approved6_Date,ISNULL(Approved5_Date,ISNULL(Approved4_Date,Approved3_Date))))))))) AS LastApprovedDate
					FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR
					WHERE 1=1
					AND (Status_ID <> 3)
					AND (AMR.Is_last_Approval = 1)
					AND (AMR.BranchID = @Property OR @Property = -1)
					AND (AMR.Category_Id = @MajorGroupCategory OR @MajorGroupCategory = -1)
					AND (AMR.Transaction_ID = @PRID OR @PRID = '-1')
					AND (AMR.AMR_Type_ID = @PR_Type OR @PR_Type = '-1')
					AND (AMR.Expenditure_Type_ID = @Expense_Type OR @Expense_Type = '-1')
					AND (CONVERT(DATE, AMR.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
					AND (AMR.Is_Catalog = @CatNonCat OR @CatNonCat = -1)

					)

			,POLastApprovedDate AS (

					SELECT PO.Purchase_Order_ID, ISNULL(Approved5_Date,ISNULL(Approved4_Date,ISNULL(Approved3_Date,Approved2_Date))) AS LastApprovedDate
					FROM PURCHASE_ORDER_MASTER PO
					WHERE 1=1
					AND (Status_ID <> 3)
					AND (PO.Is_last_Approval = 1)
					AND (PO.Branch_ID = @Property OR @Property = -1)
					AND (CONVERT(DATE, PO.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
					AND (PO.Is_Catalogue = @CatNonCat OR @CatNonCat = -1)

					)

			,	DATA AS (
			
					SELECT DISTINCT

					 CM.Company_Name AS [Company]
					,SBM.Branch_Name AS [Property]
					,DM.Name AS [Department]
					,SD.Administrative_Material_Requisition_ID 
					,SD.Transaction_ID AS [PR ID]
					,SD.Prepared_By_ID AS [Prepared By]
					,SD.Prepared_Date AS [Prepared Date]
					,SM.AMR_Type_Name AS [PR Type]
					,CASE WHEN SD.Is_Catalog = 1 THEN 'Yes' ELSE 'No' END [Catalogue/NonCatalogue]
					,SETT.Expenditure_Type_Name AS [Expenditure Type]
					,CMM.Category_Name AS [Major Group]
					,ISM.Name AS [Item/Article Name]
					,CAST(ISNULL(AMRID.Quantity,0.00) AS DECIMAL(18,2)) AS [PR Qty]
					,ISM.Measurement_Type AS [UoM]
					,AMRID.Estimated_Unit_Price AS [Unit Price]
					,ISNULL(DATEDIFF(DAY,SD.Prepared_Date, LAPP.LastApprovedDate),0) AS [PR Approval Aging]
					,ISNULL(DATEDIFF(DAY,LAPP.LastApprovedDate, POM.Prepared_Date),0) AS [PR to PO Conversion Aging]
					,CASE WHEN SD.Is_Closed = 1 THEN 'Yes' ELSE 'No' END AS [PR Close Status]
					,POM.Transaction_ID AS [PO ID]
					,CAST(POID.Quantity AS DECIMAL(18,2)) AS [PO Qty]
					,POM.Prepared_By_ID AS [PO Created By]
					,POM.Prepared_Date AS [PO Creation Date]
					,ISNULL(DATEDIFF(DAY,POM.Prepared_Date, POLAD.LastApprovedDate),0) AS [PO Approval Aging]
					,CASE WHEN POM.IsSupplierApproved = 1 THEN 'PO Accepted' WHEN POM.IsSupplierApproved = 0 THEN 'Disapproved' WHEN POM.IsSupplierApproved IS NULL THEN 'Pending' END AS [Supplier Acceptance]
					,POM.IsSupplierApprovedDate AS [Supplier Approval Date]
					,CASE WHEN POM.Is_Closed = 1 THEN 'Yes' ELSE 'No' END AS [PO Close Status]
					,RM.Transaction_ID AS [Receipt ID]
					,RM.Receipt_Date AS [Receipt Date]
					,RECC.User_ID AS [Receipt Created By]
					,CAST(ISNULL(RD.Quantity,0) - ISNULL(RD.Rejected_Qty,0) AS DECIMAL(18,2)) AS [Received Qty]
					,ISNULL(DATEDIFF(DAY,POLAD.LastApprovedDate, RM.Receipt_Date),0) AS [PO to Receiving Conversion]
					,SEPM.User_ID AS [PR Sent To]
					,CASE WHEN POM.Status_ID = 3 THEN 'Cancelled' ELSE 'Active' END AS [PO Status]					
					,PSAM.System_Activity_ID AS System_Activity_ID
					
					FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER SD
					INNER JOIN SETUP_AMR_TYPE_MASTER SM ON SD.AMR_Type_ID = SM.AMR_Type_ID
					INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID ON AMRID.Administrative_Material_Requisition_ID = SD.Administrative_Material_Requisition_ID
					INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR PSAM ON SD.Administrative_Material_Requisition_ID = PSAM.Transaction_ID AND Form_ID = 102
					INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = PSAM.Sent_To
					INNER JOIN SETUP_BRANCH_MASTER sbm ON sbm.branch_id = sd.branchid
					INNER JOIN SETUP_COMPANY_MASTER CM ON CM.Company_ID = SBM.Company_ID
					INNER JOIN SETUP_DEPARTMENT_MASTER DM ON DM.Department_ID = SD.Request_For_Department_ID
					LEFT JOIN PRLastApprovedDate LAPP ON LAPP.Administrative_Material_Requisition_ID = SD.Administrative_Material_Requisition_ID
					LEFT JOIN PURCHASE_ORDER_SOURCE_DETAIL POSD ON POSD.Source_Transaction_ID = SD.Transaction_ID
					LEFT JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = POSD.Purchase_Order_ID
					LEFT JOIN POLastApprovedDate POLAD ON POLAD.Purchase_Order_ID = POM.Purchase_Order_ID
					LEFT JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.Purchase_Order_ID = POM.Purchase_Order_ID
					INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = AMRID.Item_ID
					INNER JOIN SETUP_EXPENDITURE_TYPE SETT ON SETT.Expenditure_Type_ID = SD.Expenditure_Type_ID
					INNER JOIN SETUP_CATEGORY_MASTER CMM ON CMM.Category_ID = SD.Category_Id
					LEFT JOIN RECEIPT_SOURCE_DETAIL RSD ON RSD.PO_ID = POM.Purchase_Order_ID
					LEFT JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RSD.Receipt_Master_ID
					LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER RECC ON RECC.Employee_ID = RM.Make_ID
					LEFT JOIN RECEIPT_DETAIL RD ON RD.Receipt_Master_ID = RM.Receipt_Master_ID
					
					WHERE 1=1

					AND (SD.Status_ID <> 3)
					AND (POM.Status_ID <> 3)
					AND (RM.Is_Active = 1)						  
					AND (SD.BranchID = @Property OR @Property = -1)
					AND (SD.Transaction_ID = @PRID OR @PRID = '-1')
					AND (SD.AMR_Type_ID = @PR_Type OR @PR_Type = '-1')
					AND (SD.Expenditure_Type_ID = @Expense_Type OR @Expense_Type = '-1')
					AND (AMRID.Item_ID = @Item_ID  OR @Item_ID = '-1')
					AND (SD.Category_Id = @MajorGroupCategory OR @MajorGroupCategory = -1)
					AND (CONVERT(DATE, SD.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
					AND (SD.Is_Catalog = @CatNonCat OR @CatNonCat = -1)

					)

					,	PRANDPO AS (SELECT MAX(SO.System_Activity_ID) AS System_Activity_ID 
						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR SO 
						INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER d ON SO.Transaction_ID = d.Administrative_Material_Requisition_ID AND Form_ID = 102
						WHERE 1=1
						GROUP BY Administrative_Material_Requisition_ID
						)
					
					
					SELECT DISTINCT
					Company
				,	Property
				,	Department
				,	[PR ID]
				,	[Prepared By]
				,	[Prepared Date]
				,	[PR Type]
				,	[Catalogue/NonCatalogue]
				,	[Expenditure Type]
				,	[Major Group]
				,	[Item/Article Name]
				,	[PR Qty]
				,	[UoM]
				,	[Unit Price]
				,	[PR Approval Aging]
				,	[PR to PO Conversion Aging]
				,	[PR Close Status]
				,	[PO ID]
				,	[PO Qty]
				,	[PO Created By]
				,	[PO Creation Date]
				,	[PO Approval Aging]
				,	[PR Approval Aging] + [PO Approval Aging] AS [PR/PO Accumilative Aging]
				,	[Supplier Acceptance]
				,	[Supplier Approval Date]
				,	[PO Close Status]
				,	[Receipt ID]
				,	[Receipt Date]
				,	[Receipt Created By]
				,	[Received Qty]
				,	[PO to Receiving Conversion]
				,	[PR Sent To]
				,	[PO Status] 
					
					FROM DATA dd
					INNER JOIN PRANDPO d ON dd.System_Activity_ID = d.System_Activity_ID
					ORDER BY dd.[PR ID]

			END

			--Don't Show Articles Start

			ELSE IF @IsExcelDownload = 0 AND @ShowArticles = 0

			BEGIN

			;WITH PRLastApprovedDate AS (

					SELECT AMR.Administrative_Material_Requisition_ID,ISNULL(Approved10_Date,ISNULL(Approved9_Date,ISNULL(Approved8_Date,ISNULL(Approved7_Date,ISNULL(Approved6_Date,ISNULL(Approved5_Date,ISNULL(Approved6_Date,ISNULL(Approved5_Date,ISNULL(Approved4_Date,Approved3_Date))))))))) AS LastApprovedDate
					FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR
					WHERE 1=1
					AND (Status_ID <> 3)
					AND (AMR.Is_last_Approval = 1)
					AND (AMR.BranchID = @Property OR @Property = -1)
					AND (AMR.Category_Id = @MajorGroupCategory OR @MajorGroupCategory = -1)
					AND (AMR.Transaction_ID = @PRID OR @PRID = '-1')
					AND (AMR.AMR_Type_ID = @PR_Type OR @PR_Type = '-1')
					AND (AMR.Expenditure_Type_ID = @Expense_Type OR @Expense_Type = '-1')
					AND (CONVERT(DATE, AMR.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
					AND (AMR.Is_Catalog = @CatNonCat OR @CatNonCat = -1)

					)

			,POLastApprovedDate AS (

					SELECT PO.Purchase_Order_ID, ISNULL(Approved5_Date,ISNULL(Approved4_Date,ISNULL(Approved3_Date,Approved2_Date))) AS LastApprovedDate
					FROM PURCHASE_ORDER_MASTER PO
					WHERE 1=1
					AND (Status_ID <> 3)
					AND (PO.Is_last_Approval = 1)
					AND (PO.Branch_ID = @Property OR @Property = -1)
					AND (CONVERT(DATE, PO.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
					AND (PO.Is_Catalogue = @CatNonCat OR @CatNonCat = -1)

					)

			,	DATA AS (
			
					 SELECT DISTINCT

					 CM.Company_Name AS [Company]
					,SBM.Branch_Name AS [Property]
					,DM.Name AS [Department]
					,SD.Administrative_Material_Requisition_ID 
					,SD.Transaction_ID AS [PR ID]
					,SD.Prepared_By_ID AS [Prepared By]
					,SD.Prepared_Date AS [Prepared Date]
					,SM.AMR_Type_Name AS [PR Type]
					,CASE WHEN SD.Is_Catalog = 1 THEN 'Yes' ELSE 'No' END [Catalogue/NonCatalogue]
					,'' AS [Expenditure Type]
					,CMM.Category_Name AS [Major Group]
					,'' AS [Item/Article Name]
					,0.00 AS [PR Qty]
					,'' AS [UoM]
					,0.00 AS [Unit Price]
					,ISNULL(DATEDIFF(DAY,SD.Prepared_Date, LAPP.LastApprovedDate),0) AS [PR Approval Aging]
					,ISNULL(DATEDIFF(DAY,LAPP.LastApprovedDate, POM.Prepared_Date),0) AS [PR to PO Conversion Aging]
					,CASE WHEN SD.Is_Closed = 1 THEN 'Yes' ELSE 'No' END AS [PR Close Status]
					,POM.Transaction_ID AS [PO ID]
					,0.00 AS [PO Qty]
					,POM.Prepared_By_ID AS [PO Created By]
					,POM.Prepared_Date AS [PO Creation Date]
					,ISNULL(DATEDIFF(DAY,POM.Prepared_Date, POLAD.LastApprovedDate),0) AS [PO Approval Aging]
					,CASE WHEN POM.IsSupplierApproved = 1 THEN 'PO Accepted' WHEN POM.IsSupplierApproved = 0 THEN 'Disapproved' WHEN POM.IsSupplierApproved IS NULL THEN 'Pending' END AS [Supplier Acceptance]
					,POM.IsSupplierApprovedDate AS [Supplier Approval Date]
					,CASE WHEN POM.Is_Closed = 1 THEN 'Yes' ELSE 'No' END AS [PO Close Status]
					,RM.Transaction_ID AS [Receipt ID]
					,RM.Receipt_Date AS [Receipt Date]
					,RECC.User_ID AS [Receipt Created By]
					,0.00 AS [Received Qty]
					,ISNULL(DATEDIFF(DAY,POLAD.LastApprovedDate, RM.Make_Date),0) AS [PO to Receiving Conversion]
					,SEPM.User_ID AS [PR Sent To]
					,CASE WHEN POM.Status_ID = 3 THEN 'Cancelled' ELSE 'Active' END AS [PO Status]
					,PSAM.System_Activity_ID AS System_Activity_ID
					FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER SD
					INNER JOIN SETUP_AMR_TYPE_MASTER SM ON SD.AMR_Type_ID = SM.AMR_Type_ID					
					INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR PSAM ON SD.Administrative_Material_Requisition_ID = PSAM.Transaction_ID AND Form_ID = 102
					INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = PSAM.Sent_To
					INNER JOIN SETUP_BRANCH_MASTER sbm ON sbm.branch_id = sd.branchid
					INNER JOIN SETUP_COMPANY_MASTER CM ON CM.Company_ID = SBM.Company_ID
					INNER JOIN SETUP_DEPARTMENT_MASTER DM ON DM.Department_ID = SD.Request_For_Department_ID
					LEFT JOIN PRLastApprovedDate LAPP ON LAPP.Administrative_Material_Requisition_ID = SD.Administrative_Material_Requisition_ID
					LEFT JOIN PURCHASE_ORDER_SOURCE_DETAIL POSD ON POSD.Source_Transaction_ID = SD.Transaction_ID
					LEFT JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = POSD.Purchase_Order_ID
					LEFT JOIN POLastApprovedDate POLAD ON POLAD.Purchase_Order_ID = POM.Purchase_Order_ID					
					INNER JOIN SETUP_CATEGORY_MASTER CMM ON CMM.Category_ID = SD.Category_Id
					LEFT JOIN RECEIPT_SOURCE_DETAIL RSD ON RSD.PO_ID = POM.Purchase_Order_ID
					LEFT JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RSD.Receipt_Master_ID
					LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER RECC ON RECC.Employee_ID = RM.Make_ID
					WHERE 1=1
						  AND (SD.Status_ID <> 3)
						  AND (POM.Status_ID <> 3)
						  AND (RM.Is_Active = 1)						  
						  AND (SD.BranchID = @Property OR @Property = -1)
						  AND (SD.Transaction_ID = @PRID OR @PRID = '-1')
						  AND (SD.AMR_Type_ID = @PR_Type OR @PR_Type = '-1')
						  AND (SD.Expenditure_Type_ID = @Expense_Type OR @Expense_Type = '-1')						  
						  AND (SD.Category_Id = @MajorGroupCategory OR @MajorGroupCategory = -1)
						  AND (CONVERT(DATE, SD.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
						  AND (SD.Is_Catalog = @CatNonCat OR @CatNonCat = -1)
					)

					,	PRANDPO AS (SELECT MAX(SO.System_Activity_ID) AS System_Activity_ID 
						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR SO 
						INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER d ON SO.Transaction_ID = d.Administrative_Material_Requisition_ID AND Form_ID = 102
						WHERE 1=1
						GROUP BY Administrative_Material_Requisition_ID
						)

					,GetData AS (
									SELECT COUNT(*) AS Count
								,	(SELECT CONVERT(VARCHAR(MAX),@pageSize)) AS PageSize 
									FROM DATA dt 
									INNER JOIN PRANDPO d ON dt.System_Activity_ID = d.System_Activity_ID
								)
					
					SELECT DISTINCT
					Company
				,	Property
				,	Department
				,	[PR ID]
				,	[Prepared By]
				,	[Prepared Date]
				,	[PR Type]
				,	[Catalogue/NonCatalogue]
				,	[Expenditure Type]
				,	[Major Group]
				,	[Item/Article Name]
				,	[PR Qty]
				,	[UoM]
				,	[Unit Price]
				,	[PR Approval Aging]
				,	[PR to PO Conversion Aging]
				,	[PR Close Status]
				,	[PO ID]
				,	[PO Qty]
				,	[PO Created By]
				,	[PO Creation Date]
				,	[PO Approval Aging]
				,	[PR Approval Aging] + [PO Approval Aging] AS [PR/PO Accumilative Aging]
				,	[Supplier Acceptance]
				,	[Supplier Approval Date]
				,	[PO Close Status]
				,	[Receipt ID]
				,	[Receipt Date]
				,	[Receipt Created By]
				,	[Received Qty]
				,	[PO to Receiving Conversion]
				,	[PR Sent To]
				,	[PO Status]
				,	Administrative_Material_Requisition_ID
				,	[Count]
				,	PageSize
					FROM DATA dd
					INNER JOIN PRANDPO d ON dd.System_Activity_ID = d.System_Activity_ID
					CROSS JOIN GetData 
					ORDER BY dd.[PR ID] OFFSET @StartRecord ROWS FETCH NEXT @PageSize ROWS ONLY OPTION (RECOMPILE);

			END

			ELSE IF @IsExcelDownload = 1 AND @ShowArticles = 0

			BEGIN

			;WITH PRLastApprovedDate AS (

					SELECT AMR.Administrative_Material_Requisition_ID,ISNULL(Approved10_Date,ISNULL(Approved9_Date,ISNULL(Approved8_Date,ISNULL(Approved7_Date,ISNULL(Approved6_Date,ISNULL(Approved5_Date,ISNULL(Approved6_Date,ISNULL(Approved5_Date,ISNULL(Approved4_Date,Approved3_Date))))))))) AS LastApprovedDate
					FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR
					WHERE 1=1
					AND (Status_ID <> 3)
					AND (AMR.Is_last_Approval = 1)
					AND (AMR.AMR_Type_ID = @PR_Type OR @PR_Type = '-1')
					AND (AMR.Expenditure_Type_ID = @Expense_Type OR @Expense_Type = '-1')
					AND (AMR.BranchID = @Property OR @Property = -1)
					AND (AMR.Category_Id = @MajorGroupCategory OR @MajorGroupCategory = -1)
					AND (AMR.Transaction_ID = @PRID OR @PRID = '-1')
					AND (CONVERT(DATE, AMR.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
					AND (AMR.Is_Catalog = @CatNonCat OR @CatNonCat = -1)

					)

			,POLastApprovedDate AS (

					SELECT PO.Purchase_Order_ID, ISNULL(Approved5_Date,ISNULL(Approved4_Date,ISNULL(Approved3_Date,Approved2_Date))) AS LastApprovedDate
					FROM PURCHASE_ORDER_MASTER PO
					WHERE 1=1
					AND (Status_ID <> 3)
					AND (PO.Is_last_Approval = 1)
					AND (PO.Branch_ID = @Property OR @Property = -1)
					AND (CONVERT(DATE, PO.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
					AND (PO.Is_Catalogue = @CatNonCat OR @CatNonCat = -1)

					)

			,	DATA AS (SELECT DISTINCT

					 CM.Company_Name AS [Company]
					,SBM.Branch_Name AS [Property]
					,DM.Name AS [Department]
					,SD.Administrative_Material_Requisition_ID 
					,SD.Transaction_ID AS [PR ID]
					,SD.Prepared_By_ID AS [Prepared By]
					,SD.Prepared_Date AS [Prepared Date]
					,SM.AMR_Type_Name AS [PR Type]
					,CASE WHEN SD.Is_Catalog = 1 THEN 'Yes' ELSE 'No' END [Catalogue/NonCatalogue]
					,CMM.Category_Name AS [Major Group]
					,ISNULL(DATEDIFF(DAY,SD.Prepared_Date, LAPP.LastApprovedDate),0) AS [PR Approval Aging]
					,ISNULL(DATEDIFF(DAY,LAPP.LastApprovedDate, POM.Prepared_Date),0) AS [PR to PO Conversion Aging]
					,CASE WHEN SD.Is_Closed = 1 THEN 'Yes' ELSE 'No' END AS [PR Close Status]
					,POM.Transaction_ID AS [PO ID]				
					,POM.Prepared_By_ID AS [PO Created By]
					,POM.Prepared_Date AS [PO Creation Date]
					,ISNULL(DATEDIFF(DAY,POM.Prepared_Date, POLAD.LastApprovedDate),0) AS [PO Approval Aging]
					,CASE WHEN POM.IsSupplierApproved = 1 THEN 'PO Accepted' WHEN POM.IsSupplierApproved = 0 THEN 'Disapproved' WHEN POM.IsSupplierApproved IS NULL THEN 'Pending' END AS [Supplier Acceptance]
					,POM.IsSupplierApprovedDate AS [Supplier Approval Date]
					,CASE WHEN POM.Is_Closed = 1 THEN 'Yes' ELSE 'No' END AS [PO Close Status]
					,RM.Transaction_ID AS [Receipt ID]
					,RM.Receipt_Date AS [Receipt Date]
					,RECC.User_ID AS [Receipt Created By]					
					,ISNULL(DATEDIFF(DAY,POLAD.LastApprovedDate, RM.Receipt_Date),0) AS [PO to Receiving Conversion]
					,SEPM.User_ID AS [PR Sent To]
					,CASE WHEN POM.Status_ID = 3 THEN 'Cancelled' ELSE 'Active' END AS [PO Status]					
					,PSAM.System_Activity_ID AS System_Activity_ID
					
					FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER SD
					INNER JOIN SETUP_AMR_TYPE_MASTER SM ON SD.AMR_Type_ID = SM.AMR_Type_ID					
					INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR PSAM ON SD.Administrative_Material_Requisition_ID = PSAM.Transaction_ID AND Form_ID = 102
					INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = PSAM.Sent_To
					INNER JOIN SETUP_BRANCH_MASTER sbm ON sbm.branch_id = sd.branchid
					INNER JOIN SETUP_COMPANY_MASTER CM ON CM.Company_ID = SBM.Company_ID
					INNER JOIN SETUP_DEPARTMENT_MASTER DM ON DM.Department_ID = SD.Request_For_Department_ID
					LEFT JOIN PRLastApprovedDate LAPP ON LAPP.Administrative_Material_Requisition_ID = SD.Administrative_Material_Requisition_ID
					LEFT JOIN PURCHASE_ORDER_SOURCE_DETAIL POSD ON POSD.Source_Transaction_ID = SD.Transaction_ID
					LEFT JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = POSD.Purchase_Order_ID
					LEFT JOIN POLastApprovedDate POLAD ON POLAD.Purchase_Order_ID = POM.Purchase_Order_ID
					INNER JOIN SETUP_CATEGORY_MASTER CMM ON CMM.Category_ID = SD.Category_Id
					LEFT JOIN RECEIPT_SOURCE_DETAIL RSD ON RSD.PO_ID = POM.Purchase_Order_ID
					LEFT JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RSD.Receipt_Master_ID
					LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER RECC ON RECC.Employee_ID = RM.Make_ID
					
					
					WHERE 1=1

					AND (SD.Status_ID <> 3)
					AND (POM.Status_ID <> 3)
					AND (RM.Is_Active = 1)						  
					AND (SD.BranchID = @Property OR @Property = -1)
					AND (SD.Transaction_ID = @PRID OR @PRID = '-1')
					AND (SD.AMR_Type_ID = @PR_Type OR @PR_Type = '-1')
					AND (SD.Expenditure_Type_ID = @Expense_Type OR @Expense_Type = '-1')					
					AND (SD.Category_Id = @MajorGroupCategory OR @MajorGroupCategory = -1)
					AND (CONVERT(DATE, SD.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
					AND (SD.Is_Catalog = @CatNonCat OR @CatNonCat = -1)

					)

					,	PRANDPO AS (SELECT MAX(SO.System_Activity_ID) AS System_Activity_ID 
						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR SO 
						INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER d ON SO.Transaction_ID = d.Administrative_Material_Requisition_ID AND Form_ID = 102
						WHERE 1=1
						GROUP BY Administrative_Material_Requisition_ID
						)
					
					
					SELECT DISTINCT
					Company
				,	Property
				,	Department
				,	[PR ID]
				,	[Prepared By]
				,	[Prepared Date]
				,	[PR Type]
				,	[Catalogue/NonCatalogue]
				,	[Major Group]
				,	[PR Approval Aging]
				,	[PR to PO Conversion Aging]
				,	[PR Close Status]
				,	[PO ID]
				,	[PO Created By]
				,	[PO Creation Date]
				,	[PO Approval Aging]
				,	[PR Approval Aging] + [PO Approval Aging] AS [PR/PO Accumilative Aging]
				,	[Supplier Acceptance]
				,	[Supplier Approval Date]
				,	[PO Close Status]
				,	[Receipt ID]
				,	[Receipt Date]
				,	[Receipt Created By]
				,	[PO to Receiving Conversion]
				,	[PR Sent To]
				,	[PO Status] 
					
					FROM DATA dd
					INNER JOIN PRANDPO d ON dd.System_Activity_ID = d.System_Activity_ID
					ORDER BY dd.[PR ID]

			END

			--Don't Show Articles End

END