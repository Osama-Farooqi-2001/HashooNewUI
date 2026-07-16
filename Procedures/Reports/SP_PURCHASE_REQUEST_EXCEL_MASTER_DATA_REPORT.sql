IF OBJECTPROPERTY(OBJECT_ID('SP_PURCHASE_REQUEST_EXCEL_MASTER_DATA_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_PURCHASE_REQUEST_EXCEL_MASTER_DATA_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Purchase Request Master Report Data.

MO = Muhammad Owais
HA = Hussain Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       30-08-2019       MO			  Created.
   002		 12-08-2022       HA              Updated  (for CER Type changes)


</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_PURCHASE_REQUEST_EXCEL_MASTER_DATA_REPORT]

	@Prepared_By			NVARCHAR(100)
,	@From_Date				DATETIME = NULL
,	@To_Date				DATETIME = NULL
,	@Department_ID			NVARCHAR(25)
,	@Branch_ID				NVARCHAR(25)
,	@Budgeted				NVARCHAR(25)
,	@Catalogue				NVARCHAR(25)
,	@ExpenditureType_ID		NVARCHAR(25)
,	@AMR_Type_ID			NVARCHAR(25)
,	@LastApproval			NVARCHAR(25)
,	@Item_ID				NVARCHAR(MAX)
,	@Last_Sent_To			NVARCHAR(25)
,	@Pending_Action			NVARCHAR(25)
,	@Category_ID			NVARCHAR(25)
,	@Is_Closed				NVARCHAR(10)
,	@Status_ID				NVARCHAR(5)
,	@PR_ID					NVARCHAR(55)
,	@PO_GENERATED			NVARCHAR(10)
,	@Show_Articles			BIT
,	@OverGroup				NVARCHAR(50)
,	@ItemGroup				NVARCHAR(50)
,	@CerTypeId			    INT=0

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

	DECLARE @ItemsList Table
			(
						iSNo               INT IDENTITY(1,1)
				,    iItemID            NVARCHAR(250)
			)

	BEGIN

	INSERT INTO @ItemsList
    (
        iItemID
    )
    SELECT string 
    FROM Value_Split(@Item_ID, ',')
    WHERE LEN (STRING) > 0
    OPTION (MAXRECURSION 0)    
		
	END

	IF	@Show_Articles = 1
	BEGIN
	WITH DATA AS(

		SELECT DISTINCT
		AMR.Transaction_ID AS [PR ID]
	,	CONVERT(VARCHAR(MAX),AMR.Comment) AS [Subject]
	,	AMTM.AMR_Type_Name AS [PR Type]
	,	PSAM.System_Activity_ID
	,	SBM.Branch_Name AS [Property]
	,	SDM.Name AS Department
	,	CASE WHEN AMR.Is_Catalog = 1 THEN 'Catalogue' ELSE 'Non-Catalogue' END AS Catalogue
	,	SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name AS [Prepared By]
	,	FORMAT(AMR.Prepared_Date, 'dd/MM/yyyy') AS [Prepared Date]
	,	OG.Category_Name AS [Over Group]
	,	SCM.Category_Name AS [Major Group]
	,	IG.Category_Name AS [Item Group]
	,	INV.Item_ID AS [Article ID]
	,	INV.Name AS [Item / Article Name]
	,	FORMAT(AMRID.Quantity, 'N') AS [Quantity]
	,	INV.Measurement_Type AS [Uom]
	,	FORMAT(AMRID.Estimated_Unit_Price, 'N') AS [Unit Price]
	,	FORMAT((AMRID.Quantity * AMRID.Estimated_Unit_Price), 'N2') AS [Total Price]
	,	CASE WHEN AMR.Is_Budgeted = 1 THEN 'Budgeted' ELSE 'Non-Budgeted' END AS [Budgeted Status]
	,	SETY.Expenditure_Type_Name AS [Expenditure Type] 
	,	(SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS [Last Sent To]
	,	FORMAT( PSAM.Send_Date, 'dd/MM/yyyy') as [Sent To Date]
	,	AMRR.Reason_Name AS [Pending Action]
	,	CASE WHEN AMR.Is_last_Approval = 1 THEN 'Approved' ELSE 'Not Approved' END AS [Final Approval]
	,   stuff((
								SELECT  ' | ' + scm.Transaction_ID
								FROM  PURCHASE_ORDER_SOURCE_DETAIL dd
								LEFT JOIN PURCHASE_ORDER_MASTER scm ON scm.Purchase_Order_ID = dd.Purchase_Order_ID
								left join PURCHASE_ORDER_ITEM_DETAIL poidd on poidd.Purchase_Order_ID= scm.Purchase_Order_ID
								WHERE 1=1
								and poidd.AMR_Item_Detail_ID = AMRID.AMR_Item_Detail_ID
								AND dd.Source_Transaction_ID = AMR.Transaction_ID
								AND Status_ID <> 3
								Order BY scm.Transaction_ID
								for xml path('')
									),1,1,'')  
		as [PO ID]
	,	CASE WHEN AMR.Is_Closed = 1 THEN 'Closed' ELSE 'Not Closed' END AS Closed
	,	(SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = AMR.Is_Closed_By) AS [Closed By]
	,	FORMAT(AMR.Is_Closed_Date, 'dd/MM/yyyy')  AS [Closed Date]
	,	FORMAT(AMR.Is_Closed_Date, 'HH:mm')  AS [Closed Time]
	,	CASE WHEN AMR.Status_ID = 1 THEN 'Active' WHEN AMR.Status_ID = 3 THEN 'Cancelled' END AS Status
	
	,   isNull(AMR.CER_Type_Id,0) CER_Type_Id
	,   isnull(SASTM.AMR_SUB_Type_Name,'')CER_Type_Name

		FROM 

		ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER (nolock) AMR
		

		INNER JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL (nolock) AMRID ON AMR.Administrative_Material_Requisition_ID = AMRID.Administrative_Material_Requisition_ID
		INNER JOIN	SETUP_EXPENDITURE_TYPE (nolock) SETY ON AMR.Expenditure_Type_ID = SETY.Expenditure_Type_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER SCM ON AMR.Category_Id = SCM.Category_Id
		INNER JOIN	INVENTORY_setup_item_master (nolock) INV ON INV.Item_ID = AMRID.Item_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER (nolock) IG ON IG.Category_ID = INV.Category_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER (nolock) OG ON OG.Category_ID = SCM.Root_Category_ID
		INNER JOIN	SETUP_DEPARTMENT_MASTER (nolock) SDM ON AMR.Request_For_Department_ID = SDM.Department_ID
		INNER JOIN	SETUP_AMR_TYPE_MASTER (nolock) AMTM ON AMR.AMR_TYPE_ID = AMTM.AMR_Type_ID
		INNER JOIN	SETUP_BRANCH_MASTER (nolock) SBM ON AMR.BranchID = SBM.Branch_ID
		INNER JOIN	SETUP_EMPLOYEE_PERSONAL_MASTER (nolock) SEPM ON AMR.Prepared_By_ID = SEPM.User_ID
		INNER JOIN	PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR (nolock) PSAM ON AMR.Administrative_Material_Requisition_ID = PSAM.Transaction_ID AND Form_ID = 102
		LEFT JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS (nolock) AMRR ON PSAM.Reason_ID = AMRR.Reason_ID 
		LEFT JOIN	SETUP_AMR_SUB_TYPE_MASTER (nolock) SASTM ON SASTM.AMR_SUB_Type_ID = AMR.CER_Type_Id 

		WHERE 1=1
		
		AND (AMR.Prepared_By_ID = @Prepared_By OR @Prepared_By = '' OR @Prepared_By IS NULL)
		AND (CONVERT(DATE,AMR.Prepared_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
		AND (AMR.Request_For_Department_ID = @Department_ID OR @Department_ID = '-1')
		AND (AMR.BranchID = @Branch_ID OR @Branch_ID = '-1')
		AND (CONVERT(NVARCHAR, AMR.Is_Budgeted) = @Budgeted OR @Budgeted = '-1')
		AND (CONVERT(NVARCHAR, AMR.Is_Catalog) = @Catalogue OR @Catalogue = '-1')
		AND (AMR.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
		AND (AMR.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
		AND (CONVERT(NVARCHAR,AMR.Is_last_Approval) = @LastApproval OR @LastApproval = '-1')
		AND (AMRID.Item_ID IN (SELECT iItemID FROM @ItemsList) OR @Item_ID = '' OR @Item_ID IS NULL)
		AND (PSAM.Sent_To = @Last_Sent_To OR @Last_Sent_To = '' OR @Last_Sent_To IS NULL)
		AND (CONVERT(NVARCHAR, AMR.Category_Id) = @Category_ID OR @Category_ID = '' OR @Category_ID IS NULL)
		AND (CONVERT(NVARCHAR, OG.Category_ID) = @OverGroup OR @OverGroup = '' OR @OverGroup IS NULL)
		AND (CONVERT(NVARCHAR, IG.Category_ID) = @ItemGroup OR @ItemGroup = '' OR @ItemGroup IS NULL)
		AND (PSAM.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
		AND (CONVERT(NVARCHAR, AMR.Is_Closed) = @Is_Closed OR @Is_Closed = '-1')
		AND (AMR.Status_ID = @Status_ID OR @Status_ID = '-1')
		AND (AMR.Transaction_ID LIKE '%'+@PR_ID+'%' OR @PR_ID = '' OR @PR_ID IS NULL)
		AND (AMR.CER_Type_Id = @CerTypeId OR @CerTypeId = 0 OR @CerTypeId is null)
		--AND (isnull(AMR.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(AMR.CER_Type_Id,0) else @CerTypeId end)
		)

	,	PRANDPO AS (	SELECT Max(so.System_Activity_ID) AS System_Activity_ID 
						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR so (nolock)
						INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER d (nolock) ON so.Transaction_ID = d.Administrative_Material_Requisition_ID 
						AND Form_ID = 102 
					--	and Reason_ID not in (29,30)
															
						AND (d.Prepared_By_ID = @Prepared_By OR @Prepared_By = '' OR @Prepared_By IS NULL)
						AND (d.Request_For_Department_ID = @Department_ID OR @Department_ID = '-1')
						AND (d.BranchID = @Branch_ID OR @Branch_ID = '-1')
						AND (d.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
						AND (d.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
						AND (d.Status_ID = @Status_ID OR @Status_ID = '-1')
						AND (d.Transaction_ID LIKE '%'+@PR_ID+'%' OR @PR_ID = '' OR @PR_ID IS NULL)
						AND (isnull(d.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(d.CER_Type_Id,0) else @CerTypeId end)
						GROUP BY Administrative_Material_Requisition_ID)

			SELECT 
			[PR ID] 
		,	[Subject]
		,	[PR Type]
		,   [CER_Type_Name] as [CER Type]
		,	Property
		,	Department
		,	Catalogue
		,	[Prepared By]
		,	[Prepared Date]
		,	[Over Group]
		,	[Major Group]
		,	[Item Group]
		,	[Article ID]
		,	[Item / Article Name]
		,	Quantity
		,	Uom
		,	[Unit Price]
		,	[Total Price]
		,	[Budgeted Status]
		,	[Expenditure Type]
		,	[Last Sent To]
		,	[Sent To Date]
		,	[Pending Action]
		,	[Final Approval]
		,	[PO ID]
		,	Closed
		,	[Closed By]
		,	[Closed Date]
		,   [Closed Time]
		,	Status

			FROM DATA DD
			INNER JOIN PRANDPO d ON DD.System_Activity_ID = d.System_Activity_ID
			ORDER BY [Prepared Date] DESC OPTION (RECOMPILE);

	END

	ELSE
	BEGIN
	WITH DATA AS
			(SELECT DISTINCT
		AMR.Transaction_ID AS [PR ID]
	,	CONVERT(VARCHAR(MAX),AMR.Comment) AS [Subject]
	,	AMTM.AMR_Type_Name AS [PR Type]
	,	SBM.Branch_Name AS [Property]
	,	SDM.Name AS Department
	,	CASE WHEN AMR.Is_Catalog = 1 THEN 'Catalogue' ELSE 'Non-Catalogue' END AS Catalogue
	,	SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name AS [Prepared By]
	,	FORMAT(AMR.Prepared_Date, 'dd/MM/yyyy') AS [Prepared Date]
	,	'' AS [Over Group]
	,	SCM.Category_Name AS [Major Group]
	,	'' AS [Item Group]
	,	(
			SELECT TOP 1 ISIM.Name FROM ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID2
			INNER JOIN INVENTORY_setup_item_master ISIM ON ISIM.Item_ID = AMRID2.Item_ID
			WHERE 1 = 1
				  AND AMRID2.Administrative_Material_Requisition_ID = AMR.Administrative_Material_Requisition_ID
		) AS [Item / Article Name]
	,	FORMAT(AMR.Total_Price, 'N2') AS [Total Price]
	,	CASE WHEN AMR.Is_Budgeted = 1 THEN 'Budgeted' ELSE 'Non-Budgeted' END AS [Budgeted Status]
	,	SETY.Expenditure_Type_Name AS [Expenditure Type]			
	,	(SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS [Last Sent To]
	,	FORMAT( PSAM.Send_Date, 'dd/MM/yyyy') as [Sent To Date]
	,	AMRR.Reason_Name AS [Pending Action]
	,	CASE WHEN AMR.Is_last_Approval = 1 THEN 'Approved' ELSE 'Not Approved' END AS [Final Approval]
	,             stuff((
															SELECT  ' | ' + scm.Transaction_ID
															FROM  PURCHASE_ORDER_SOURCE_DETAIL dd
															LEFT JOIN PURCHASE_ORDER_MASTER scm ON scm.Purchase_Order_ID = dd.Purchase_Order_ID
															WHERE 1=1
															AND dd.Source_Transaction_ID = AMR.Transaction_ID
															
															AND Status_ID <> 3
															Order BY scm.Transaction_ID
															for xml path('')
															  ),1,1,'')   as [PO ID]
	,	CASE WHEN AMR.Is_Closed = 1 THEN 'Closed' ELSE 'Not Closed' END AS Closed
	,	(SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = AMR.Is_Closed_By) AS [Closed By]
	,	FORMAT(AMR.Is_Closed_Date, 'dd/MM/yyyy')  AS [Closed Date]
	,	FORMAT(AMR.Is_Closed_Date, 'HH:mm')  AS [Closed Time]
	,	CASE WHEN AMR.Status_ID = 1 THEN 'Active' WHEN AMR.Status_ID = 3 THEN 'Cancelled' END AS Status
	,	PSAM.System_Activity_ID
	,   isNull(AMR.CER_Type_Id,0) CER_Type_Id
	,   isnull(SASTM.AMR_SUB_Type_Name,'')CER_Type_Name -- CER_Type_Name=dbo.GetCERTypeText(isNull(AMR.CER_Type_Id,0))
	
		FROM 

		ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER (nolock) AMR
		

		INNER JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL (nolock) AMRID ON AMR.Administrative_Material_Requisition_ID = AMRID.Administrative_Material_Requisition_ID
		INNER JOIN	SETUP_EXPENDITURE_TYPE (nolock) SETY ON AMR.Expenditure_Type_ID = SETY.Expenditure_Type_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER SCM (nolock) ON AMR.Category_Id = SCM.Category_Id
		INNER JOIN	INVENTORY_setup_item_master (nolock) INV ON INV.Item_ID = AMRID.Item_ID
		INNER JOIN	SETUP_DEPARTMENT_MASTER (nolock) SDM ON AMR.Request_For_Department_ID = SDM.Department_ID
		INNER JOIN	SETUP_AMR_TYPE_MASTER (nolock) AMTM ON AMR.AMR_TYPE_ID = AMTM.AMR_Type_ID
		INNER JOIN	SETUP_BRANCH_MASTER (nolock) SBM ON AMR.BranchID = SBM.Branch_ID
		INNER JOIN	SETUP_EMPLOYEE_PERSONAL_MASTER (nolock) SEPM ON AMR.Prepared_By_ID = SEPM.User_ID
		INNER JOIN	PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR (nolock) PSAM ON AMR.Administrative_Material_Requisition_ID = PSAM.Transaction_ID AND Form_ID = 102
		LEFT JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS (nolock) AMRR ON PSAM.Reason_ID = AMRR.Reason_ID 
		LEFT JOIN	SETUP_AMR_SUB_TYPE_MASTER (nolock) SASTM ON SASTM.AMR_SUB_Type_ID = AMR.CER_Type_Id 
		WHERE 1=1

		AND (AMR.Prepared_By_ID = @Prepared_By OR @Prepared_By = '' OR @Prepared_By IS NULL)
		AND (CONVERT(DATE,AMR.Prepared_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
		AND (AMR.Request_For_Department_ID = @Department_ID OR @Department_ID = '-1')
		AND (AMR.BranchID = @Branch_ID OR @Branch_ID = '-1')
		AND (CONVERT(NVARCHAR, AMR.Is_Budgeted) = @Budgeted OR @Budgeted = '-1')
		AND (CONVERT(NVARCHAR, AMR.Is_Catalog) = @Catalogue OR @Catalogue = '-1')
		AND (AMR.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
		AND (AMR.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
		AND (CONVERT(NVARCHAR, AMR.Is_last_Approval) = @LastApproval OR @LastApproval = '-1')
		AND (AMRID.Item_ID IN (SELECT iItemID FROM @ItemsList) OR @Item_ID = '' OR @Item_ID IS NULL)
		AND (PSAM.Sent_To = @Last_Sent_To OR @Last_Sent_To = '' OR @Last_Sent_To IS NULL)
		AND (CONVERT(NVARCHAR, AMR.Category_Id) = @Category_ID OR @Category_ID = '' OR @Category_ID IS NULL)
		AND (PSAM.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
		AND (CONVERT(NVARCHAR, AMR.Is_Closed) = @Is_Closed OR @Is_Closed = '-1')
		AND (AMR.Status_ID = @Status_ID OR @Status_ID = '-1')
		AND (AMR.Transaction_ID LIKE '%'+@PR_ID+'%' OR @PR_ID = '' OR @PR_ID IS NULL)
		AND (AMR.CER_Type_Id = @CerTypeId OR @CerTypeId = 0 OR @CerTypeId is null)
		--AND (isnull(AMR.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(AMR.CER_Type_Id,0) else @CerTypeId end)
		)
	,	PRANDPO AS (	SELECT Max(so.System_Activity_ID) AS System_Activity_ID 
						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR so (nolock)
						INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER d (nolock) ON so.Transaction_ID = d.Administrative_Material_Requisition_ID 
						AND Form_ID = 102 
						--and Reason_ID not in (29,30)
						AND (d.Prepared_By_ID = @Prepared_By OR @Prepared_By = '' OR @Prepared_By IS NULL)
						AND (d.Request_For_Department_ID = @Department_ID OR @Department_ID = '-1')
						AND (d.BranchID = @Branch_ID OR @Branch_ID = '-1')
						AND (d.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
						AND (d.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
						AND (d.Status_ID = @Status_ID OR @Status_ID = '-1')
						AND (d.Transaction_ID LIKE '%'+@PR_ID+'%' OR @PR_ID = '' OR @PR_ID IS NULL)
						AND (isnull(d.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(d.CER_Type_Id,0) else @CerTypeId end)
						GROUP BY Administrative_Material_Requisition_ID)

			SELECT 
			[PR ID] 
		,	[Subject]
		,	[PR Type]
		,   [CER_Type_Name] as [CER Type]
		,	Property
		,	Department
		,	Catalogue
		,	[Prepared By]
		,	[Prepared Date]
		,	[Major Group]
		,	[Item / Article Name]
		,	[Total Price]
		,	[Budgeted Status]
		,	[Expenditure Type]
		,	[Last Sent To]
		,	[Sent To Date]
		,	[Pending Action]
		,	[Final Approval]
		,	[PO ID]
		,	Closed
		,	[Closed By]
		,	[Closed Date]
		,   [Closed Time]
		,	Status

		FROM DATA DD
		INNER JOIN PRANDPO d ON DD.System_Activity_ID = d.System_Activity_ID
		ORDER BY [Prepared Date] DESC OPTION (RECOMPILE);

	END
END