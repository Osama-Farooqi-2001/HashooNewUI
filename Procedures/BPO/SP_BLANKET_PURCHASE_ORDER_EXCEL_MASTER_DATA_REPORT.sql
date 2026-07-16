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
,	@Branch_List			NVARCHAR(1000)

AS
BEGIN

	DECLARE @BranchName TABLE
				(
						 iSNo               INT IDENTITY(1,1)
					,    iBranchesName		NVARCHAR(MAX)
				)
	DECLARE @BranchesList TABLE
				(
						 iSNo               INT IDENTITY(1,1)
					,    iBranchID			INT
				)

	BEGIN

			INSERT INTO @BranchName
				(
				iBranchesName
				)
			SELECT string 
			FROM Value_Split(@Branch_List, ',')
			WHERE LEN (STRING) > 0
			OPTION (MAXRECURSION 0)    

	END


	BEGIN

			INSERT INTO @BranchesList
			(
				iBranchID
			)
			SELECT 
			sbm.Branch_ID				 
			FROM @BranchName bl
			INNER JOIN SETUP_BRANCH_MASTER sbm ON bl.iBranchesName = sbm.Branch_Name
	END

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

	IF @Show_Articles = 1
	BEGIN
	
	;WITH DATA AS
	(
		SELECT
		SBM.Branch_Name AS [Property]
	,	BPO.Transaction_ID AS [Master Catalogue ID]
	,	ISNULL(BPO.Parent_BPO_Ref,'') AS [Parent Ref No.]	
	,	BPO.[Version] AS [Version Details]
	,	SBMAP.Branch_Name AS [Prepared For]
	,	BPO.Effective_Date AS [Effective Date]
	,	BPO.Validity_Date AS [Expiry Date]
	,	SSM.Supplier_Name AS [Supplier]
	,	ISNULL(SMDIST.Supplier_Name,'') AS Distributor
	,	SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name AS [Prepared By]
	,FORMAT(BPO.Created_Date, 'dd/MM/yyyy') AS [Prepared Date]
	,	FORMAT(BPO.Created_Date, 'HH:mm') AS [Prepared Time]
	,	SCM.Category_Name AS [Over Group]
	,	INV.Item_ID AS [Article ID]
	,	INV.Name AS [Item / Article Name]
	,	BPOID.Description
	,	BPOID.Quantity
	,	BPOID.Unit_Price AS [Unit Price]
	,	BPOID.Total_Price AS [Total Price]
	,	INV.Measurement_Type AS [UoM]
	,	BPOID.TAT_Days AS [Delivery Lead Time (Days)]
	,	ISNULL((
	
		SELECT sepm.First_Name + CASE WHEN sepm.Middle_Name IS NULL OR sepm.Middle_Name = '' THEN ' ' ELSE sepm.Middle_Name END + sepm.Last_Name as UserId 
	
		FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] sepm
		INNER JOIN ERPMembership.dbo.aspnet_CustomProfile ss ON ss.UserName = sepm.User_ID AND ss.User_Type = 'E'
		WHERE [Employee_ID] =PSAM.[Sent_To] AND ISNULL(BPO.Is_Last_Approved,0) <> 1) ,
		
		ISNULL(SSM.Supplier_Name,(SELECT First_Name + CASE WHEN Middle_Name IS NULL OR Middle_Name = '' THEN ' ' ELSE Middle_Name END + Last_Name as UserId  FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE [Employee_ID] = PSAM.[Sent_To]) )) AS [Last Sent To]	
	,	PSAM.Sent_Comments AS [Comments/Justification]
	,	FORMAT(PSAM.Send_Date, 'dd/MM/yyyy') AS [Sent To Date]
	,	FORMAT(PSAM.Send_Date, 'HH:mm') AS [Sent To Time]
	,	AMRR.Reason_Name AS [Pending Action]
	,	CASE WHEN BPO.Is_Last_Approved = 1 THEN 'Approved' ELSE 'Not Approved' END AS [Final Approval]
	,	CASE WHEN BPO.Is_Active = 1 THEN 'Active' WHEN BPO.Is_Active = 0 THEN 'Cancelled' END AS [Status]
	,	PSAM.System_Activity_ID	
	--Reshma
	--,	(BPOPT.Payment_Code + ' - ' + BPOPT.Payment_Terms ) AS Payment_Terms
	,   BPO.Payment_Terms_Description AS [Payment Terms]
	,	(BPODT.Delivery_Code + ' - ' + BPODT.Delivery_Terms )	AS [Delivery Terms]
	,	(BPOCB.Bidding_Code + ' - ' + BPOCB.Bidding_Process ) AS [Bidding Type]
	,    BPORT.RFQType_Name AS [RFQ Type]
	,    BPO.RFQ_No [RFQ No]
	,    BPO.RFQ_Date [RFQ Date]
	--reshma
	,BPO.Subject
		FROM 

		BLANKET_PURCHASE_ORDER_MASTER BPO
		
		INNER JOIN	BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOID ON BPO.BPO_ID = BPOID.BPO_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER SCM ON SCM.Category_Id = BPO.OverGroup_Category_ID
		INNER JOIN	INVENTORY_setup_item_master INV ON INV.Item_ID = BPOID.Item_ID
		INNER JOIN	SETUP_BRANCH_MASTER SBM ON BPO.Branch_ID = SBM.Branch_ID
		INNER JOIN	BLANKET_PURCHASE_ORDER_BRANCH_MAPPING BBM ON BBM.BPO_ID = BPO.BPO_ID
		INNER JOIN	SETUP_BRANCH_MASTER SBMAP ON SBMAP.Branch_ID = BBM.Property_ID
		INNER JOIN	SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON BPO.Created_By = SEPM.User_ID
		LEFT JOIN	PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO PSAM ON BPO.BPO_ID = PSAM.Transaction_ID AND Form_ID = 390
		LEFT JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON PSAM.Reason_ID = AMRR.Reason_ID 
		INNER JOIN	BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = BPO.Supplier_ID AND SSM.BPO_ID = BPO.BPO_ID
		--INNER JOIN	setup_supplier_master SSM ON SSM.Supplier_ID = BPO.Supplier_ID
		LEFT JOIN	SUPPLIER_DISTRIBUTOR_MAPPING SMM ON SMM.Supplier_ID = SSM.Supplier_ID
		LEFT JOIN	setup_supplier_master SMDIST ON SMDIST.Supplier_ID = SMM.Distributor_ID
		--New changes Reshma
		--LEFT JOIN BLANKET_PURCHASE_ORDER_PAYMENT_TERMS BPOPT                    ON BPO.Payment_Terms_ID=BPOPT.Payment_Terms_ID AND BPOPT.Is_Active = 1
		LEFT JOIN BLANKET_PURCHASE_ORDER_DELIVERY_TERMS BPODT                   ON BPO.Delivery_Terms_ID=BPODT.Delivery_Terms_ID AND BPODT.Is_Active = 1
		LEFT JOIN BLANKET_PURCHASE_ORDER_COMPETITIVE_BIDDING BPOCB              ON BPO.Competitive_Bidding_ID=BPOCB.Competitive_Bidding_ID AND BPOCB.Is_Active = 1
		LEFT JOIN BLANKET_PURCHASE_ORDER_RFQ_TYPE BPORT                         ON BPO.RFQType_ID=BPORT.RFQType_ID AND BPORT.Is_Active = 1


		WHERE 1=1

		AND (BPO.Created_By = @Prepared_By OR @Prepared_By = '' OR @Prepared_By IS NULL)
		AND (CONVERT(DATE,BPO.Created_Date) BETWEEN CONVERT(VARCHAR,@From_Date) AND CONVERT(VARCHAR,@To_Date))
		AND (BPO.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
		AND (CAST(ISNULL(BPO.Is_Last_Approved,0) AS NVARCHAR) = @LastApproval OR @LastApproval = '-1')
		AND (BPOID.Item_ID = @Item_ID OR @Item_ID = '' OR @Item_ID IS NULL)
		AND (PSAM.Sent_To = @Last_Sent_To OR @Last_Sent_To = '' OR @Last_Sent_To IS NULL)
		AND (CAST(BPO.OverGroup_Category_ID AS NVARCHAR) = @Category_ID OR @Category_ID = '' OR @Category_ID IS NULL)
		AND (PSAM.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
		AND (CAST(BPO.Is_Active AS NVARCHAR) = @Status_ID OR @Status_ID = '-1')
		AND (BPO.Supplier_ID = @Supplier_ID OR @Supplier_ID = '-1')
		AND (BPO.Transaction_ID LIKE '%'+@BPO_ID+'%' OR @BPO_ID = '' OR @BPO_ID IS NULL)
		AND (CONVERT(DATE,BPO.Effective_Date) BETWEEN CONVERT(DATE,@Effective_From) AND CONVERT(DATE,@Effective_To))
		AND (CONVERT(DATE,BPO.Validity_Date) BETWEEN CONVERT(DATE,@Validity_From) AND CONVERT(DATE,@Validity_To))
		AND (BBM.Property_ID IN (SELECT iBranchID FROM @BranchesList) OR @Branch_List = '' OR @Branch_List IS NULL)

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
						ORDER BY dd.[Master Catalogue ID] ASC 

	END

	ELSE 
	BEGIN

	;WITH DATA AS
	(
		SELECT DISTINCT
		SBM.Branch_Name AS [Property]
	,	BPO.Transaction_ID AS [Master Catalogue ID]
	,	ISNULL(BPO.Parent_BPO_Ref,'') AS [Parent Ref No.]
	,	BPO.[Version] AS [Version Details]
	,	STUFF((
				SELECT  ' | ' + BM.Branch_Name
				FROM  BLANKET_PURCHASE_ORDER_BRANCH_MAPPING dd
				LEFT JOIN BLANKET_PURCHASE_ORDER_MASTER scm ON scm.BPO_ID = dd.BPO_ID
				INNER JOIN SETUP_BRANCH_MASTER BM ON BM.Branch_ID = dd.Property_ID
				WHERE 1=1
				AND scm.BPO_ID = BPO.BPO_ID
				AND BPO.Is_Active = 1
				ORDER BY scm.Transaction_ID
				FOR XML PATH('')
					),1,1,'') AS [Prepared For]
	,	BPO.Effective_Date AS [Effective Date]
	,	BPO.Validity_Date AS [Expiry Date]
	,	SSM.Supplier_Name AS [Supplier]
	,	STUFF((
				SELECT  ' | ' + SSM.Supplier_Name
				FROM  BLANKET_PURCHASE_ORDER_MASTER dd
				LEFT JOIN SUPPLIER_DISTRIBUTOR_MAPPING scm ON scm.Supplier_ID = dd.Supplier_ID
				INNER JOIN BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = scm.Distributor_ID
				WHERE 1=1
				AND dd.BPO_ID = BPO.BPO_ID
				AND BPO.Is_Active = 1
				ORDER BY SSM.Supplier_Name
				FOR XML PATH('')
					),1,1,'') AS Distributor
	,	SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name AS [Prepared By]
	,FORMAT(BPO.Created_Date, 'dd/MM/yyyy') AS [Prepared Date]
	,	FORMAT(BPO.Created_Date, 'HH:mm') AS [Prepared Time]
	,	SCM.Category_Name AS [Over Group]
	,	'' AS [Article ID]
	,	'' AS [Item / Article Name]
	,	'' AS Description
	,	0.00 AS Quantity
	,	0.00 AS [Unit Price]
	,	0.00 AS [Total Price]
	,	'' AS [UoM]
	,	0 AS [Delivery Lead Time (Days)]
	,	ISNULL((
	
		SELECT sepm.First_Name + CASE WHEN sepm.Middle_Name IS NULL OR sepm.Middle_Name = '' THEN ' ' ELSE sepm.Middle_Name END + sepm.Last_Name as UserId 
	
		FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] sepm
		INNER JOIN ERPMembership.dbo.aspnet_CustomProfile ss ON ss.UserName = sepm.User_ID AND ss.User_Type = 'E'
		WHERE [Employee_ID] =PSAM.[Sent_To] AND ISNULL(BPO.Is_Last_Approved,0) <> 1) ,		
		ISNULL(SSM.Supplier_Name,(SELECT First_Name + CASE WHEN Middle_Name IS NULL OR Middle_Name = '' THEN ' ' ELSE Middle_Name END + Last_Name as UserId  FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE [Employee_ID] = PSAM.[Sent_To]) )) AS [Last Sent To]
	,	CAST(PSAM.Sent_Comments AS NVARCHAR) AS [Comments/Justification]	
	,	FORMAT(PSAM.Send_Date, 'dd/MM/yyyy') AS [Sent To Date]
	,	FORMAT(PSAM.Send_Date, 'HH:mm') AS [Sent To Time]
	,	AMRR.Reason_Name AS [Pending Action]
	,	CASE WHEN BPO.Is_Last_Approved = 1 THEN 'Approved' ELSE 'Not Approved' END AS [Final Approval]
	,	CASE WHEN BPO.Is_Active = 1 THEN 'Active' WHEN BPO.Is_Active = 0 THEN 'Cancelled' END AS [Status]
	,	PSAM.System_Activity_ID	
	--Reshma
	--,	(BPOPT.Payment_Code + ' - ' + BPOPT.Payment_Terms ) AS Payment_Terms
	,   BPO.Payment_Terms_Description AS [Payment Terms]
	,	(BPODT.Delivery_Code + ' - ' + BPODT.Delivery_Terms )	AS [Delivery Terms]
	,	(BPOCB.Bidding_Code + ' - ' + BPOCB.Bidding_Process ) AS [Bidding Type]
	,    BPORT.RFQType_Name AS [RFQ Type]
	,    BPO.RFQ_No [RFQ No]
	,    BPO.RFQ_Date [RFQ Date]
	--reshma
		,BPO.Subject
		FROM 

		BLANKET_PURCHASE_ORDER_MASTER BPO
		
		INNER JOIN	BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOID ON BPO.BPO_ID = BPOID.BPO_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER SCM ON SCM.Category_Id = BPO.OverGroup_Category_ID
		INNER JOIN	SETUP_BRANCH_MASTER SBM ON BPO.Branch_ID = SBM.Branch_ID
		INNER JOIN	BLANKET_PURCHASE_ORDER_BRANCH_MAPPING BBM ON BBM.BPO_ID = BPO.BPO_ID 
		INNER JOIN	SETUP_BRANCH_MASTER SBMAP ON SBMAP.Branch_ID = BBM.Property_ID
		INNER JOIN	SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON BPO.Created_By = SEPM.User_ID
		LEFT JOIN	PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO PSAM ON BPO.BPO_ID = PSAM.Transaction_ID AND Form_ID = 390
		LEFT JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON PSAM.Reason_ID = AMRR.Reason_ID 
		INNER JOIN	BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = BPO.Supplier_ID  AND SSM.BPO_ID = BPO.BPO_ID
		--INNER JOIN	setup_supplier_master SSM ON SSM.Supplier_ID = BPO.Supplier_ID
		LEFT JOIN	SUPPLIER_DISTRIBUTOR_MAPPING SMM ON SMM.Supplier_ID = SSM.Supplier_ID AND SMM.Supplier_ID = BPO.Supplier_ID
		LEFT JOIN	setup_supplier_master SMDIST ON SMDIST.Supplier_ID = SMM.Distributor_ID
		--New changes Reshma
		--LEFT JOIN BLANKET_PURCHASE_ORDER_PAYMENT_TERMS BPOPT                    ON BPO.Payment_Terms_ID=BPOPT.Payment_Terms_ID AND BPOPT.Is_Active = 1
		LEFT JOIN BLANKET_PURCHASE_ORDER_DELIVERY_TERMS BPODT                   ON BPO.Delivery_Terms_ID=BPODT.Delivery_Terms_ID AND BPODT.Is_Active = 1
		LEFT JOIN BLANKET_PURCHASE_ORDER_COMPETITIVE_BIDDING BPOCB              ON BPO.Competitive_Bidding_ID=BPOCB.Competitive_Bidding_ID AND BPOCB.Is_Active = 1
		LEFT JOIN BLANKET_PURCHASE_ORDER_RFQ_TYPE BPORT                         ON BPO.RFQType_ID=BPORT.RFQType_ID AND BPORT.Is_Active = 1


		WHERE 1=1

		AND (BPO.Created_By = @Prepared_By OR @Prepared_By = '' OR @Prepared_By IS NULL)
		AND (CONVERT(DATE,BPO.Created_Date) BETWEEN CONVERT(VARCHAR,@From_Date) AND CONVERT(VARCHAR,@To_Date))
		AND (BPO.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
		AND (CAST(ISNULL(BPO.Is_Last_Approved,0) AS NVARCHAR) = @LastApproval OR @LastApproval = '-1')
		AND (BPOID.Item_ID = @Item_ID OR @Item_ID = '' OR @Item_ID IS NULL)
		AND (PSAM.Sent_To = @Last_Sent_To OR @Last_Sent_To = '' OR @Last_Sent_To IS NULL)
		AND (CAST(BPO.OverGroup_Category_ID AS NVARCHAR) = @Category_ID OR @Category_ID = '' OR @Category_ID IS NULL)
		AND (PSAM.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
		AND (CAST(BPO.Is_Active AS NVARCHAR) = @Status_ID OR @Status_ID = '-1')
		AND (BPO.Supplier_ID = @Supplier_ID OR @Supplier_ID = '-1')
		AND (BPO.Transaction_ID LIKE '%'+@BPO_ID+'%' OR @BPO_ID = '' OR @BPO_ID IS NULL)
		AND (CONVERT(DATE,BPO.Effective_Date) BETWEEN CONVERT(DATE,@Effective_From) AND CONVERT(DATE,@Effective_To))
		AND (CONVERT(DATE,BPO.Validity_Date) BETWEEN CONVERT(DATE,@Validity_From) AND CONVERT(DATE,@Validity_To))
		AND (BBM.Property_ID IN (SELECT iBranchID FROM @BranchesList) OR @Branch_List = '' OR @Branch_List IS NULL)

		)

		,	BPO AS		(			
								SELECT MAX(so.System_Activity_ID) AS System_Activity_ID 
								FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO so 
								INNER JOIN BLANKET_PURCHASE_ORDER_MASTER d ON so.Transaction_ID = d.BPO_ID 
								AND Form_ID = 390 
								GROUP BY BPO_ID 
						)

						SELECT * 
						FROM DATA dd 
						INNER JOIN BPO d ON dd.System_Activity_ID = d.System_Activity_ID
						ORDER BY dd.[Master Catalogue ID] ASC 

	END
END