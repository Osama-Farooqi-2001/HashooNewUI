IF OBJECTPROPERTY(OBJECT_ID('SP_BLANKET_PURCHASE_ORDER_EXCEL_MASTER_DATA_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_BLANKET_PURCHASE_ORDER_EXCEL_MASTER_DATA_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Purchase Request Master Report Data.

MO = Muhammad Owais


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       30-08-2019       MO			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BLANKET_PURCHASE_ORDER_EXCEL_MASTER_DATA_REPORT]

	@Prepared_By			NVARCHAR(100)
,	@From_Date				DATETIME = NULL
,	@To_Date				DATETIME = NULL
,	@Effective_From			DATETIME = NULL
,	@Effective_To			DATETIME = NULL
,	@Validity_From			DATETIME = NULL
,	@Validity_To			DATETIME = NULL
,	@Branch_ID				NVARCHAR(25)
,	@LastApproval			NVARCHAR(25)
,	@Item_ID				NVARCHAR(25)
,	@Last_Sent_To			NVARCHAR(25)
,	@Pending_Action			NVARCHAR(25)
,	@Supplier_ID			NVARCHAR(25)
,	@Category_ID			NVARCHAR(25)
,	@Status_ID				NVARCHAR(5)
,	@BPO_ID					NVARCHAR(55)
,	@Show_Articles			BIT
,	@Form_ID				INT

AS
BEGIN

	IF @From_Date IS NULL OR @From_Date = ''
	BEGIN
		SELECT @From_Date = '1/1/1990'
	END

	IF @Effective_From IS NULL OR @Effective_From = ''
	BEGIN
		SELECT @Effective_From = '1/1/1990'
	END

	IF @Validity_From IS NULL OR @Validity_From = ''
	BEGIN
		SELECT @Validity_From = '1/1/1990'
	END

	IF @To_Date IS NULL OR @To_Date =''
	BEGIN
		SELECT @To_Date = '1/1/2999'
	END 

	IF @Effective_To IS NULL OR @Effective_To =''
	BEGIN
		SELECT @Effective_To = '1/1/2999'
	END

	IF @Validity_To IS NULL OR @Validity_To =''
	BEGIN
		SELECT @Validity_To = '1/1/2999'
	END

	IF	@Show_Articles = 1
	BEGIN
	
	;WITH DATA AS
	(
		SELECT
		BPO.Transaction_ID AS [BPO ID]
	,	SBM.Branch_Name AS [Property]
	,	BPO.Effective_Date AS [Effective Date]
	,	BPO.Validity_Date AS [Validity Date]
	,	SSM.Supplier_Name AS [Supplier]
	,	'' AS Distributor
	,	SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name AS [Prepared By]
	,	BPO.Created_Date AS [Prepared Date]
	,	SCM.Category_Name AS [Over Group]
	,	INV.Item_ID AS [Article ID]
	,	INV.Name AS [Item / Article Name]
	,	BPOID.Description
	,	BPOID.Unit_Price AS [Unit Price]
	,	INV.Measurement_Type AS [UoM]
	,	BPOID.TAT_Days AS [Delivery Lead Time (Days)]
	,	(SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS [Last Sent To]
	,	PSAM.Send_Date AS [Sent To Date]
	,	AMRR.Reason_Name AS [Pending Action]
	,	CASE WHEN BPO.Is_Last_Approved = 1 THEN 'Approved' ELSE 'Not Approved' END AS [Final Approval]
	,	CASE WHEN BPO.Is_Active = 1 THEN 'Active' WHEN BPO.Is_Active = 0 THEN 'Cancelled' END AS [Status]
	,	PSAM.System_Activity_ID	
	
		FROM 

		BLANKET_PURCHASE_ORDER_MASTER BPO
		
		INNER JOIN	BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOID ON BPO.BPO_ID = BPOID.BPO_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER SCM ON SCM.Category_Id = BPO.OverGroup_Category_ID
		INNER JOIN	INVENTORY_setup_item_master INV ON INV.Item_ID = BPOID.Item_ID
		INNER JOIN	SETUP_BRANCH_MASTER SBM ON BPO.Branch_ID = SBM.Branch_ID
		INNER JOIN	SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON BPO.Created_By = SEPM.User_ID
		INNER JOIN	PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO PSAM ON BPO.BPO_ID = PSAM.Transaction_ID AND Form_ID = 390
		LEFT JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON PSAM.Reason_ID = AMRR.Reason_ID 
		INNER JOIN	setup_supplier_master SSM ON SSM.Supplier_ID = BPO.Supplier_ID

		WHERE 1=1

		AND (BPO.Created_By = @Prepared_By OR @Prepared_By = '' OR @Prepared_By IS NULL)
		AND (CONVERT(DATE,BPO.Created_Date) BETWEEN CONVERT(VARCHAR,@From_Date) AND CONVERT(VARCHAR,@To_Date))
		AND (BPO.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
		AND (CAST(ISNULL(BPO.Is_Last_Approved,0) AS NVARCHAR) = @LastApproval OR @LastApproval = '-1')
		AND (BPOID.Item_ID = @Item_ID OR @Item_ID = '' OR @Item_ID IS NULL)
		AND (PSAM.Sent_To = @Last_Sent_To OR @Last_Sent_To = '' OR @Last_Sent_To IS NULL)
		AND (CAST(BPO.OverGroup_Category_ID AS NVARCHAR) = @Category_ID OR @Category_ID = '' OR @Category_ID IS NULL)
		AND (PSAM.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
		AND (BPO.Is_Active = @Status_ID OR @Status_ID = '-1')
		AND (BPO.Supplier_ID = @Supplier_ID OR @Supplier_ID = '-1')
		AND (BPO.Transaction_ID LIKE '%'+@BPO_ID+'%' OR @BPO_ID = '' OR @BPO_ID IS NULL)
		AND (CONVERT(DATE,BPO.Effective_Date) BETWEEN CONVERT(DATE,@Effective_From) AND CONVERT(DATE,@Effective_To))
		AND (CONVERT(DATE,BPO.Validity_Date) BETWEEN CONVERT(DATE,@Validity_From) AND CONVERT(DATE,@Validity_To))

		)
		,	BPO AS (							
						SELECT MAX(so.System_Activity_ID) AS System_Activity_ID 
						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO so 
						INNER JOIN BLANKET_PURCHASE_ORDER_MASTER d ON so.Transaction_ID = d.BPO_ID 
						AND Form_ID = 390 
						GROUP BY BPO_ID 
					)
					
						SELECT * 
						FROM DATA dd 
						INNER JOIN BPO d ON dd.System_Activity_ID = d.System_Activity_ID
						ORDER BY dd.[BPO ID] ASC 

	END

	ELSE
	BEGIN

	;WITH DATA AS
	(
		SELECT DISTINCT
		BPO.Transaction_ID AS [BPO ID]
	,	SBM.Branch_Name AS [Property]
	,	BPO.Effective_Date AS [Effective Date]
	,	BPO.Validity_Date AS [Validity Date]
	,	SSM.Supplier_Name AS [Supplier]
	,	'' AS Distributor
	,	SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name AS [Prepared By]
	,	BPO.Created_Date AS [Prepared Date]
	,	SCM.Category_Name AS [Over Group]
	,	'' AS [Article ID]
	,	'' AS [Item / Article Name]
	,	'' AS Description
	,	0.00 AS [Unit Price]
	,	'' AS [UoM]
	,	0 AS [Delivery Lead Time (Days)]
	,	(SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS [Last Sent To]
	,	PSAM.Send_Date AS [Sent To Date]
	,	AMRR.Reason_Name AS [Pending Action]
	,	CASE WHEN BPO.Is_Last_Approved = 1 THEN 'Approved' ELSE 'Not Approved' END AS [Final Approval]
	,	CASE WHEN BPO.Is_Active = 1 THEN 'Active' WHEN BPO.Is_Active = 0 THEN 'Cancelled' END AS [Status]
	,	PSAM.System_Activity_ID	
		
		FROM 

		BLANKET_PURCHASE_ORDER_MASTER BPO
		
		INNER JOIN	BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOID ON BPO.BPO_ID = BPOID.BPO_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER SCM ON SCM.Category_Id = BPO.OverGroup_Category_ID
		INNER JOIN	SETUP_BRANCH_MASTER SBM ON BPO.Branch_ID = SBM.Branch_ID
		INNER JOIN	SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON BPO.Created_By = SEPM.User_ID
		INNER JOIN	PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO PSAM ON BPO.BPO_ID = PSAM.Transaction_ID AND Form_ID = 390
		LEFT JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON PSAM.Reason_ID = AMRR.Reason_ID 
		INNER JOIN	setup_supplier_master SSM ON SSM.Supplier_ID = BPO.Supplier_ID

		WHERE 1=1

		AND (BPO.Created_By = @Prepared_By OR @Prepared_By = '' OR @Prepared_By IS NULL)
		AND (CONVERT(DATE,BPO.Created_Date) BETWEEN CONVERT(VARCHAR,@From_Date) AND CONVERT(VARCHAR,@To_Date))
		AND (BPO.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
		AND (CAST(ISNULL(BPO.Is_Last_Approved,0) AS NVARCHAR) = @LastApproval OR @LastApproval = '-1')
		AND (BPOID.Item_ID = @Item_ID OR @Item_ID = '' OR @Item_ID IS NULL)
		AND (PSAM.Sent_To = @Last_Sent_To OR @Last_Sent_To = '' OR @Last_Sent_To IS NULL)
		AND (CAST(BPO.OverGroup_Category_ID AS NVARCHAR) = @Category_ID OR @Category_ID = '' OR @Category_ID IS NULL)
		AND (PSAM.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
		AND (BPO.Is_Active = @Status_ID OR @Status_ID = '-1')
		AND (BPO.Supplier_ID = @Supplier_ID OR @Supplier_ID = '-1')
		AND (BPO.Transaction_ID LIKE '%'+@BPO_ID+'%' OR @BPO_ID = '' OR @BPO_ID IS NULL)
		AND (CONVERT(DATE,BPO.Effective_Date) BETWEEN CONVERT(DATE,@Effective_From) AND CONVERT(DATE,@Effective_To))
		AND (CONVERT(DATE,BPO.Validity_Date) BETWEEN CONVERT(DATE,@Validity_From) AND CONVERT(DATE,@Validity_To))

		)

		,	BPO AS (			SELECT Max(so.System_Activity_ID) AS System_Activity_ID 
								FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO so 
								INNER JOIN BLANKET_PURCHASE_ORDER_MASTER d ON so.Transaction_ID = d.BPO_ID 
								AND Form_ID = 390 
								GROUP BY BPO_ID 
						)

						SELECT * 
						FROM DATA dd 
						INNER JOIN BPO d ON dd.System_Activity_ID = d.System_Activity_ID
						ORDER BY dd.[BPO ID] ASC

	END
END