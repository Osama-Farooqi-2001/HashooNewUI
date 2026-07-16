IF OBJECTPROPERTY(OBJECT_ID('SP_PURCHASE_REQUEST_MASTER_DATA_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_PURCHASE_REQUEST_MASTER_DATA_REPORT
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
   001       30-08-2018       MO			  Created.                  
   002		 12-08-2022       HA              Updated  (for CER Type changes)
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_PURCHASE_REQUEST_MASTER_DATA_REPORT]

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
,	@StartRecord			INT
,	@Show_Articles			BIT
,	@OverGroup				NVARCHAR(50)
,	@ItemGroup				NVARCHAR(50)
,	@CerTypeId			    INT=0

WITH RECOMPILE

AS
BEGIN

DECLARE @PageSize   int

SELECT 
	@PageSize = Page_Size
FROM SETUP_PAGING_MASTER
WHERE 
1 = 1
AND Form_Id = 330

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
					,    iItemID            NVARCHAR(MAX)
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

		Declare @ProcurmentSytemActivity Table (System_Activity_ID int)

	IF	@Show_Articles = 1
	BEGIN

	insert into @ProcurmentSytemActivity

	SELECT Max(so.System_Activity_ID) AS System_Activity_ID 
						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR so (nolock)
						INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER d (nolock) ON so.Transaction_ID = d.Administrative_Material_Requisition_ID 
						AND Form_ID = 102 
						AND (d.Prepared_By_ID = @Prepared_By OR @Prepared_By = '' OR @Prepared_By IS NULL)
						AND (d.Request_For_Department_ID = @Department_ID OR @Department_ID = '-1')
						AND (d.BranchID = @Branch_ID OR @Branch_ID = '-1')
						AND (d.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
						AND (d.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
						AND (d.Status_ID = @Status_ID OR @Status_ID = '-1')
						AND (d.Transaction_ID LIKE '%'+@PR_ID+'%' OR @PR_ID = '' OR @PR_ID IS NULL)
						AND (isnull(d.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(d.CER_Type_Id,0) else @CerTypeId end)

						GROUP BY Administrative_Material_Requisition_ID 
	
	;WITH DATA AS
	(
		SELECT DISTINCT
		AMR.Transaction_ID
	,	CONVERT(VARCHAR(MAX),AMR.Comment) AS [Subject]
	,	AMR.Administrative_Material_Requisition_ID
	,	SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name AS Prepared_By
	,	AMR.Prepared_Date
	,	SBM.Branch_Name
	,	CASE WHEN AMR.Is_Budgeted = 1 THEN 'Budgeted' ELSE 'Non-Budgeted' END AS Is_Budgeted
	,	CASE WHEN AMR.Is_Catalog = 1 THEN 'Catalogue' ELSE 'Non-Catalogue' END AS Is_Catalogue
	,	SETY.Expenditure_Type_Name
	,	AMTM.AMR_Type_Name
	,	CASE WHEN AMR.Is_last_Approval = 1 THEN 'Approved' ELSE 'Not Approved' END AS Is_last_Approval 
	,	(SELECT CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name ) FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To
	,	(SELECT User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To_UserName
	,	AMRR.Reason_Name
	,	CASE WHEN AMR.Is_Closed = 1 THEN 'Closed' ELSE 'Not Closed' END AS Is_Closed
	,	OG.Category_Name AS OverGroup
	,	SCM.Category_Name AS MajorGroup
	,	IG.Category_Name AS ItemGroup
	,	INV.Item_ID AS Article_ID
	,	INV.Name AS Item
	,	INV.Measurement_Type
	,	AMRID.Quantity
	,	AMRID.Estimated_Unit_Price AS Unit_Price
	,	FORMAT((AMRID.Quantity * AMRID.Estimated_Unit_Price), 'N2') AS [Total_Price]
	--,	AMR.Total_Price
	,	SDM.Name AS Department_Name
	,	PSAM.System_Activity_ID
	,	(SELECT CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = AMR.Is_Closed_By) AS Is_Closed_By
	,	AMR.Is_Closed_Date
	,   isNull(AMR.CER_Type_Id,0) CER_Type_Id
	,   isnull(SASTM.AMR_SUB_Type_Name,'')CER_Type_Name --CER_Type_Name=dbo.GetCERTypeText(isNull(AMR.CER_Type_Id,0)) 
	,	CASE WHEN AMR.Status_ID = 1 THEN 'Active' WHEN AMR.Status_ID = 3 THEN 'Cancelled' END AS Status_ID
	,	STUFF((
				SELECT  ' | ' + scm.Transaction_ID
				FROM  PURCHASE_ORDER_SOURCE_DETAIL dd
				LEFT JOIN PURCHASE_ORDER_MASTER scm ON scm.Purchase_Order_ID = dd.Purchase_Order_ID
				left join PURCHASE_ORDER_ITEM_DETAIL poidd on poidd.Purchase_Order_ID= scm.Purchase_Order_ID
				WHERE 1=1
				and poidd.AMR_Item_Detail_ID = AMRID.AMR_Item_Detail_ID
				AND dd.Source_Transaction_ID = AMR.Transaction_ID
				AND Status_ID <> 3
				ORDER BY scm.Transaction_ID
				FOR XML PATH('')
				),1,1,'')   as PO_ID
	,  PSAM.Send_Date as Sent_To_Date
		FROM 

		ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR (nolock)
		

		INNER JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID (nolock) ON AMR.Administrative_Material_Requisition_ID = AMRID.Administrative_Material_Requisition_ID
		INNER JOIN	SETUP_EXPENDITURE_TYPE SETY (nolock) ON AMR.Expenditure_Type_ID = SETY.Expenditure_Type_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER SCM (nolock) ON AMR.Category_Id = SCM.Category_Id
		INNER JOIN	INVENTORY_setup_item_master INV (nolock) ON INV.Item_ID = AMRID.Item_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER IG (nolock) ON IG.Category_ID = INV.Category_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER OG (nolock) ON OG.Category_ID = SCM.Root_Category_ID
		INNER JOIN	SETUP_DEPARTMENT_MASTER SDM (nolock) ON AMR.Request_For_Department_ID = SDM.Department_ID
		INNER JOIN	SETUP_AMR_TYPE_MASTER AMTM (nolock) ON AMR.AMR_TYPE_ID = AMTM.AMR_Type_ID
		INNER JOIN	SETUP_BRANCH_MASTER SBM (nolock) ON AMR.BranchID = SBM.Branch_ID
		INNER JOIN	SETUP_EMPLOYEE_PERSONAL_MASTER SEPM (nolock) ON AMR.Prepared_By_ID = SEPM.User_ID
		INNER JOIN	PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR PSAM (nolock) ON AMR.Administrative_Material_Requisition_ID = PSAM.Transaction_ID AND Form_ID = 102
		LEFT JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR (nolock) ON PSAM.Reason_ID = AMRR.Reason_ID 
		LEFT JOIN	SETUP_AMR_SUB_TYPE_MASTER SASTM (nolock) ON SASTM.AMR_SUB_Type_ID = AMR.CER_Type_Id 

		WHERE 1=1

		AND (AMR.Prepared_By_ID = @Prepared_By OR @Prepared_By = '' OR @Prepared_By IS NULL)
		AND (CONVERT(DATE,AMR.Prepared_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
		AND (AMR.Request_For_Department_ID = @Department_ID OR @Department_ID = '-1')
		AND (AMR.BranchID = @Branch_ID OR @Branch_ID = '-1')
		AND (CONVERT(NVARCHAR,AMR.Is_Budgeted) = @Budgeted OR @Budgeted = '-1')
		AND (CONVERT(NVARCHAR,AMR.Is_Catalog) = @Catalogue OR @Catalogue = '-1')
		AND (AMR.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
		AND (AMR.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
		AND (CONVERT(NVARCHAR,AMR.Is_last_Approval) = @LastApproval OR @LastApproval = '-1')
		AND (AMRID.Item_ID IN (SELECT iItemID FROM @ItemsList) OR @Item_ID = '' OR @Item_ID IS NULL)
		AND (PSAM.Sent_To = @Last_Sent_To OR @Last_Sent_To = '' OR @Last_Sent_To IS NULL)
		AND (CONVERT(NVARCHAR,AMR.Category_Id) = @Category_ID OR @Category_ID = '' OR @Category_ID IS NULL)
		AND (CONVERT(NVARCHAR,OG.Category_ID) = @OverGroup OR @OverGroup = '' OR @OverGroup IS NULL)
		AND (CONVERT(NVARCHAR,IG.Category_ID) = @ItemGroup OR @ItemGroup = '' OR @ItemGroup IS NULL)
		AND (PSAM.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
		AND (CONVERT(NVARCHAR,AMR.Is_Closed) = @Is_Closed OR @Is_Closed = '-1')
		AND (AMR.Status_ID = @Status_ID OR @Status_ID = '-1')
		AND (AMR.Transaction_ID LIKE '%'+@PR_ID+'%' OR @PR_ID = '' OR @PR_ID IS NULL)
		AND (ISNULL(AMR.CER_Type_Id,0)= CASE WHEN @CerTypeId=0 THEN ISNULL(AMR.CER_Type_Id,0) ELSE @CerTypeId END)
		)
		,	PRANDPO AS (SELECT Max(so.System_Activity_ID) AS System_Activity_ID 
						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR so (nolock)
						INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER d (nolock) ON so.Transaction_ID = d.Administrative_Material_Requisition_ID 
						AND Form_ID = 102 
						AND (d.Prepared_By_ID = @Prepared_By OR @Prepared_By = '' OR @Prepared_By IS NULL)
						AND (d.Request_For_Department_ID = @Department_ID OR @Department_ID = '-1')
						AND (d.BranchID = @Branch_ID OR @Branch_ID = '-1')
						AND (d.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
						AND (d.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
						AND (d.Status_ID = @Status_ID OR @Status_ID = '-1')
						AND (d.Transaction_ID LIKE '%'+@PR_ID+'%' OR @PR_ID = '' OR @PR_ID IS NULL)
						AND (isnull(d.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(d.CER_Type_Id,0) else @CerTypeId end)
						--and Reason_ID not in (29,30)
						GROUP BY Administrative_Material_Requisition_ID )

		,	GetData as(
		
						select COUNT(*) AS Count
					,	(						
							SELECT CONVERT(VARCHAR(MAX),@pageSize)) AS PageSize 
							FROM data dt 
							INNER JOIN @ProcurmentSytemActivity d ON dt.System_Activity_ID = d.System_Activity_ID
						)
					
						SELECT * 
						FROM DATA dd 
						INNER JOIN @ProcurmentSytemActivity d ON dd.System_Activity_ID = d.System_Activity_ID
						CROSS JOIN GetData 
						ORDER BY dd.Prepared_Date DESC OFFSET @StartRecord ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE);

	END

	ELSE
	BEGIN

	insert into @ProcurmentSytemActivity

	SELECT Max(so.System_Activity_ID) AS System_Activity_ID 
						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR so (nolock)
						INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER d (nolock) ON so.Transaction_ID = d.Administrative_Material_Requisition_ID 
						AND Form_ID = 102 
						AND (d.Prepared_By_ID = @Prepared_By OR @Prepared_By = '' OR @Prepared_By IS NULL)
						AND (d.Request_For_Department_ID = @Department_ID OR @Department_ID = '-1')
						AND (d.BranchID = @Branch_ID OR @Branch_ID = '-1')
						AND (d.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
						AND (d.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
						AND (d.Status_ID = @Status_ID OR @Status_ID = '-1')
						AND (d.Transaction_ID LIKE '%'+@PR_ID+'%' OR @PR_ID = '' OR @PR_ID IS NULL)
						AND (isnull(d.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(d.CER_Type_Id,0) else @CerTypeId end)

						GROUP BY Administrative_Material_Requisition_ID 

	;WITH DATA AS
	(
		SELECT DISTINCT
		AMR.Transaction_ID
	,	CONVERT(VARCHAR(MAX),AMR.Comment) AS [Subject]
	,	AMR.Administrative_Material_Requisition_ID
	,	SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name AS Prepared_By
	,	AMR.Prepared_Date
	,	SBM.Branch_Name
	,	CASE WHEN AMR.Is_Budgeted = 1 THEN 'Budgeted' ELSE 'Non-Budgeted' END AS Is_Budgeted
	,	CASE WHEN AMR.Is_Catalog = 1 THEN 'Catalogue' ELSE 'Non-Catalogue' END AS Is_Catalogue
	,	SETY.Expenditure_Type_Name
	,	AMTM.AMR_Type_Name
	,	CASE WHEN AMR.Is_last_Approval = 1 THEN 'Approved' ELSE 'Not Approved' END AS Is_last_Approval 
	,	(SELECT CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name ) FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To
	,	(SELECT User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To_UserName
	,	AMRR.Reason_Name
	,	CASE WHEN AMR.Is_Closed = 1 THEN 'Closed' ELSE 'Not Closed' END AS Is_Closed
	,	'' AS OverGroup
	,	SCM.Category_Name AS MajorGroup	
	,	'' AS ItemGroup
	,	'' AS Article_ID
	,	(
			SELECT TOP 1 ISIM.Name FROM ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID2
			INNER JOIN INVENTORY_setup_item_master ISIM ON ISIM.Item_ID = AMRID2.Item_ID
			WHERE 1 = 1
				  AND AMRID2.Administrative_Material_Requisition_ID = AMR.Administrative_Material_Requisition_ID
		) AS Item
	,	0 AS Quantity
	,	'' AS Measurement_Type
	,	0 AS Unit_Price
	,	AMR.Total_Price
	,	SDM.Name AS Department_Name
	,	(SELECT CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name ) FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = AMR.Is_Closed_By) AS Is_Closed_By
	,	AMR.Is_Closed_Date
	,	PSAM.System_Activity_ID
	,   isNull(AMR.CER_Type_Id,0) CER_Type_Id
	,   isnull(SASTM.AMR_SUB_Type_Name,'')CER_Type_Name --CER_Type_Name=dbo.GetCERTypeText(isNull(AMR.CER_Type_Id,0)) 
	,	CASE WHEN AMR.Status_ID = 1 THEN 'Active' WHEN AMR.Status_ID = 3 THEN 'Cancelled' END AS Status_ID
	,             stuff((
															SELECT  ' | ' + scm.Transaction_ID
															FROM  PURCHASE_ORDER_SOURCE_DETAIL dd
															LEFT JOIN PURCHASE_ORDER_MASTER scm ON scm.Purchase_Order_ID = dd.Purchase_Order_ID
															WHERE 1=1
															AND dd.Source_Transaction_ID = AMR.Transaction_ID
															AND Status_ID <> 3
															Order BY scm.Transaction_ID
															for xml path('')
															  ),1,1,'')   as PO_ID
	,  PSAM.Send_Date as Sent_To_Date
		FROM 

		ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR (nolock)
		
		INNER JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID (nolock) ON AMR.Administrative_Material_Requisition_ID = AMRID.Administrative_Material_Requisition_ID
		INNER JOIN	SETUP_EXPENDITURE_TYPE SETY (nolock) ON AMR.Expenditure_Type_ID = SETY.Expenditure_Type_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER SCM (nolock) ON AMR.Category_Id = SCM.Category_Id
		INNER JOIN	INVENTORY_setup_item_master INV (nolock) ON INV.Item_ID = AMRID.Item_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER IG (nolock) ON IG.Category_ID = INV.Category_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER OG (nolock) ON OG.Category_ID = SCM.Root_Category_ID
		INNER JOIN	SETUP_DEPARTMENT_MASTER (nolock) SDM ON AMR.Request_For_Department_ID = SDM.Department_ID
		INNER JOIN	SETUP_AMR_TYPE_MASTER (nolock) AMTM ON AMR.AMR_TYPE_ID = AMTM.AMR_Type_ID
		INNER JOIN	SETUP_BRANCH_MASTER SBM (nolock) ON AMR.BranchID = SBM.Branch_ID
		INNER JOIN	SETUP_EMPLOYEE_PERSONAL_MASTER (nolock) SEPM ON AMR.Prepared_By_ID = SEPM.User_ID
		INNER JOIN	PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR (nolock) PSAM ON AMR.Administrative_Material_Requisition_ID = PSAM.Transaction_ID AND Form_ID = 102
		LEFT JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS (nolock) AMRR ON PSAM.Reason_ID = AMRR.Reason_ID 
		LEFT JOIN	SETUP_AMR_SUB_TYPE_MASTER SASTM (nolock) ON SASTM.AMR_SUB_Type_ID = AMR.CER_Type_Id 

		WHERE 1=1

		AND (AMR.Prepared_By_ID = @Prepared_By OR @Prepared_By = '' OR @Prepared_By IS NULL)
		AND (CONVERT(DATE,AMR.Prepared_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
		AND (AMR.Request_For_Department_ID = @Department_ID OR @Department_ID = '-1')
		AND (AMR.BranchID = @Branch_ID OR @Branch_ID = '-1')
		AND (CONVERT(NVARCHAR,AMR.Is_Budgeted) = @Budgeted OR @Budgeted = '-1')
		AND (CONVERT(NVARCHAR,AMR.Is_Catalog) = @Catalogue OR @Catalogue = '-1')
		AND (AMR.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
		AND (AMR.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
		AND (CONVERT(NVARCHAR,AMR.Is_last_Approval) = @LastApproval OR @LastApproval = '-1')
		AND (AMRID.Item_ID IN (SELECT iItemID FROM @ItemsList) OR @Item_ID = '' OR @Item_ID IS NULL)
		AND (PSAM.Sent_To = @Last_Sent_To OR @Last_Sent_To = '' OR @Last_Sent_To IS NULL)
		AND (CONVERT(NVARCHAR,AMR.Category_Id) = @Category_ID OR @Category_ID = '' OR @Category_ID IS NULL)
		AND (CONVERT(NVARCHAR,OG.Category_ID) = @OverGroup OR @OverGroup = '' OR @OverGroup IS NULL)
		AND (CONVERT(NVARCHAR,IG.Category_ID) = @ItemGroup OR @ItemGroup = '' OR @ItemGroup IS NULL)
		AND (PSAM.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
		AND (CONVERT(NVARCHAR,AMR.Is_Closed) = @Is_Closed OR @Is_Closed = '-1')
		AND (AMR.Status_ID = @Status_ID OR @Status_ID = '-1')
		AND (AMR.Transaction_ID LIKE '%'+@PR_ID+'%' OR @PR_ID = '' OR @PR_ID IS NULL)
		AND (isnull(AMR.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(AMR.CER_Type_Id,0) else @CerTypeId end)
		)

		--,	PRANDPO AS (		SELECT Max(so.System_Activity_ID) AS System_Activity_ID 
		--						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR so (nolock)
		--						INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER d (nolock) ON so.Transaction_ID = d.Administrative_Material_Requisition_ID 
		--						AND Form_ID = 102 
		--					--	and Reason_ID not in (29,30)
		--						AND (d.Prepared_By_ID = @Prepared_By OR @Prepared_By = '' OR @Prepared_By IS NULL)
		--						AND (d.Request_For_Department_ID = @Department_ID OR @Department_ID = '-1')
		--						AND (d.BranchID = @Branch_ID OR @Branch_ID = '-1')
		--						AND (d.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
		--						AND (d.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
		--						AND (d.Status_ID = @Status_ID OR @Status_ID = '-1')
		--						AND (d.Transaction_ID LIKE '%'+@PR_ID+'%' OR @PR_ID = '' OR @PR_ID IS NULL)
		--						AND (isnull(d.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(d.CER_Type_Id,0) else @CerTypeId end)
		--						GROUP BY Administrative_Material_Requisition_ID 
		--				)

		,	GetData as(	
							SELECT COUNT(*) AS Count
					,	(						
							SELECT CONVERT(VARCHAR(MAX),@pageSize)) AS PageSize 
							FROM data dt 
							INNER JOIN @ProcurmentSytemActivity d ON dt.System_Activity_ID = d.System_Activity_ID
						)
						SELECT * 
						FROM DATA dd 
						INNER JOIN @ProcurmentSytemActivity d ON dd.System_Activity_ID = d.System_Activity_ID
						CROSS JOIN GetData 
						ORDER BY dd.Prepared_Date DESC 
						OFFSET @StartRecord ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE);

	END
END