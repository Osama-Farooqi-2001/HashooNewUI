IF OBJECTPROPERTY(OBJECT_ID('SP_PURCHASE_ORDER_EXCEL_MASTER_DATA_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_PURCHASE_ORDER_EXCEL_MASTER_DATA_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Purchase Order Master Report Data.

MO = Muhammad Owais
HA = Hussain Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       31-08-2019       MO			  Created.  
   002		 12-08-2022       HA              Updated  (for CER Type changes)
   003		 22-08-2022       HA              Updated  (task 476)
   004		 31-08-2022       HA              Updated  filter values for terms
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_PURCHASE_ORDER_EXCEL_MASTER_DATA_REPORT]

	@Prepared_By			varchar(100)
,	@From_Date				DATETIME = NULL
,	@To_Date				DATETIME = NULL
,	@Branch_ID				varchar(25)
,	@Budgeted				varchar(25)
,	@Catalogue				varchar(25)
,	@ExpenditureType_ID		varchar(25)
,	@AMR_Type_ID			varchar(25)
,	@LastApproval			varchar(25)
,	@Item_ID				varchar(25)
,	@Last_Sent_To			VARCHAR(25)
,	@Pending_Action			VARCHAR(25)
,	@Supplier_ID			VARCHAR(25)
,	@Is_Closed				VARCHAR(10)
,	@POID					VARCHAR(50)
,	@Status					VARCHAR(10)
,	@Show_Articles			BIT
,	@OverGroup				NVARCHAR(50)
,	@MajorGroup				NVARCHAR(50)
,	@ItemGroup				NVARCHAR(50)
,   @CerTypeId              INT
--HA term filter values
,	@RfqNo			        NVARCHAR(50)
,	@RfqDate			    DATETIME=null
,	@DeliveryTerm			NVARCHAR(50)
,	@DeliveryDate			DATETIME=null
,	@RfqType			    NVARCHAR(50)
,	@CompetitiveBidding		NVARCHAR(50)
,	@PaymentTerms			NVARCHAR(50)
,	@POPreparedFor			NVARCHAR(10)
,	@SelectedEmployeeBranchId	INT
,	@IsMCPO					INT = -1		-- by osama - MC PO All=-1 Yes=1 No=0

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
				,   iItemID            NVARCHAR(MAX)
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

	DECLARE @PreparedByRecord Table
	(
			iSNo               INT IDENTITY(1,1)
		,   iPreparedById      NVARCHAR(MAX)
	)

	BEGIN

	INSERT INTO @PreparedByRecord
    (
        iPreparedById
    )
    SELECT string 
    FROM Value_Split(@Prepared_By, ',')
    WHERE LEN (STRING) > 0
    OPTION (MAXRECURSION 0) 

	END
	
	--Prepared For Joins Start
	IF @Show_Articles = 1 AND @SelectedEmployeeBranchId = 1
	BEGIN
	;WITH DATA AS
		(
		SELECT DISTINCT
		POM.Transaction_ID AS [PO ID]
	,	CONVERT(NVARCHAR(MAX),POM.Comment) AS [Subject]
	,   stuff((
				SELECT  ' | ' + dd.Source_Transaction_ID
				FROM  PURCHASE_ORDER_SOURCE_DETAIL dd
				LEFT JOIN PURCHASE_ORDER_MASTER scm ON scm.Purchase_Order_ID = dd.Purchase_Order_ID
				WHERE 1=1
				AND scm.Purchase_Order_ID = POM.Purchase_Order_ID
				AND Status_ID <> 3
				AND (SCM.Prepared_By_ID IN (SELECT iPreparedById FROM @PreparedByRecord) OR @Prepared_By = '' OR @Prepared_By IS NULL)
				AND (CONVERT(DATE,SCM.Prepared_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
				AND (SCM.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
				AND (CONVERT(VARCHAR,SCM.Is_Budgeted) = @Budgeted OR @Budgeted = '-1')
				AND (CONVERT(VARCHAR,SCM.Is_Catalogue) = @Catalogue OR @Catalogue = '-1')
				AND (ISNULL(SCM.IsMCPO,0) = @IsMCPO OR @IsMCPO = -1)		-- by osama
				AND (SCM.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
				AND (SCM.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
				AND (CONVERT(VARCHAR,SCM.Is_last_Approval) = @LastApproval OR @LastApproval = '-1')
				AND (SCM.Supplier_ID = @Supplier_ID OR @Supplier_ID = '' OR @Supplier_ID IS NULL)
				AND (CONVERT(VARCHAR,SCM.Is_Closed) = @Is_Closed OR @Is_Closed = '-1')
				AND (SCM.Status_ID = @Status OR @Status = '-1')
				AND (SCM.Transaction_ID LIKE '%'+@POID+'%' OR @POID = '' OR @POID IS NULL)
				AND (isnull(SCM.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(SCM.CER_Type_Id,0) else @CerTypeId end)
				AND (SCM.Import_Ref_No = @RfqNo OR @RfqNo = '')
				AND (CONVERT(DATE,SCM.RFQ_Date) = CONVERT(DATE,@RfqDate) OR @RfqDate = '' OR @RfqDate IS NULL)
				AND (SCM.Delivery_Terms_ID = @DeliveryTerm OR @DeliveryTerm ='-1')
				AND (CONVERT(DATE,SCM.Delivery_Date) = CONVERT(DATE,@DeliveryDate) OR @DeliveryDate = '' OR @DeliveryDate IS NULL)
				AND (SCM.RFQType_ID = @RfqType OR @RfqType ='-1')
				AND (SCM.Competitive_Bidding_ID = @CompetitiveBidding OR @CompetitiveBidding ='-1')
				AND (SCM.Payment_Terms_ID = @PaymentTerms OR  @PaymentTerms ='-1')
				Order BY scm.Transaction_ID
				for xml path('')
					),1,1,'') AS [PR ID]
	,	SBM.Branch_Name AS [Property]
	,	BMS.Branch_Name AS [PO Prepared For]
	,	SETY.Expenditure_Type_Name AS [Exp Type]
	,	AMTM.AMR_Type_Name AS [PO Type]
	,	POM.Import_Ref_No AS [RFQ No.]
	,	SSM.Supplier_Name AS [Supplier]
	,	OG.Category_Name AS [Over Group]
	,	MG.Category_Name AS [Major Group]
	,	IG.Category_Name AS [Item Group]
	,	INV.Item_ID AS [Article ID]
	,	INV.Name AS [Item / Article Name]
	,	FORMAT(POID.Quantity, 'N') AS [Quantity]
	,   pom.import_Ref_no as 'RFQ No'
	-- fields added bu HA 22-8-22
	,	FORMAT(POM.RFQ_Date, 'dd/MM/yyyy') AS RFQ_Date
	,	FORMAT(POM.Delivery_Date, 'dd/MM/yyyy') AS Delivery_Date
	,	(BPORT.RFQType_Name) AS RFQType_Name
	,	(BPODT.Delivery_Code + ' - ' + BPODT.Delivery_Terms )	AS Delivery_Terms
	,	(BPOCB.Bidding_Code + ' - ' + BPOCB.Bidding_Process ) AS Bidding_Process
	,	(BPOPT.Payment_Code + ' - ' + BPOPT.Payment_Terms ) AS Payment_Terms
    -------------------------------
	,	INV.Measurement_Type [UoM]
	,	FORMAT(POID.Unit_Price, 'N') AS [Unit Price]
	,	FORMAT(CONVERT(DECIMAL(18,2),((POID.Quantity * POID.Unit_Price) * POID.Tax_Rate /100)) +  (Quantity * POID.Unit_Price), 'N2') AS [Total Price]
	,	CONVERT(DECIMAL(18,2),ISNULL(POID.Tax_Rate,0.00)) AS [GST %]
	,	CONVERT(DECIMAL(18,2),((POID.Quantity * POID.Unit_Price) * POID.Tax_Rate /100)) AS [GST Amount]
	,	CONCAT_WS(' ',SEPM.First_Name,SEPM.Middle_Name,SEPM.Last_Name) AS [Prepared By]
	,	FORMAT(POM.Prepared_Date, 'dd/MM/yyyy') AS [Prepared Date]
	,	CASE WHEN POM.Is_Budgeted = 1 THEN 'Budgeted' ELSE 'Non-Budgeted' END AS [Budget Status]
	,	CASE WHEN POM.Is_Catalogue = 1 THEN 'Catalogue' ELSE 'Non-Catalogue' END AS Catalogue
	,	CASE WHEN ISNULL(POM.IsMCPO,0) = 1 THEN 'Yes' ELSE 'No' END AS [MC Purchase Order]		-- by osama

	,	[Sent To] = ISNULL((SELECT CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) AS UserId 	
		FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] sepm
		INNER JOIN ERPMembership.dbo.aspnet_CustomProfile ss ON ss.UserName = sepm.User_ID AND ss.User_Type = 'E'
		WHERE [Employee_ID] =PSAM.[Sent_To] AND POM.Is_last_Approval <> 1) ,
		
		ISNULL(SSM.Supplier_Name,(SELECT CONCAT_WS(' ', First_Name, Middle_Name, Last_Name) as UserId FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE [Employee_ID] = PSAM.[Sent_To]) ))
	
	,	FORMAT( PSAM.Send_Date, 'dd/MM/yyyy') AS [Sent To Date]
	,	AMRR.Reason_Name AS [Pending Action]
	,	CASE WHEN POM.Is_last_Approval = 1 THEN 'Approved' ELSE 'Not Approved' END AS [Final Approval] 
	,	CASE WHEN POM.Is_Closed = 1 THEN 'Closed' ELSE 'Not Closed' END AS Closed
	,	CASE WHEN POM.Status_ID = 1 THEN 'Active' ELSE 'Cancelled' END AS 'Status'
		 ,CASE WHEN POM.CostAvoidance  IS NULL OR POM.CostAvoidance  = '' THEN ' ' ELSE POM.CostAvoidance END AS [Cost Avoidance]  
	    ,CASE WHEN POM.CostReduction  IS NULL OR POM.CostReduction  = '' THEN ' ' ELSE POM.CostReduction END AS [Cost Reduction] 

	,	PSAM.System_Activity_ID
	,   ISNULL(POM.CER_Type_Id,0) AS CER_Type_Id
	,   ISNULL(SASTM.AMR_SUB_Type_Name,'') AS CER_Type_Name

	
		FROM 

		PURCHASE_ORDER_MASTER POM
		LEFT JOIN	SETUP_CATEGORY_MASTER OG									ON OG.Category_ID = POM.over_Group_Category_ID
		INNER JOIN	PURCHASE_ORDER_ITEM_DETAIL POID								ON POM.Purchase_Order_ID = POID.Purchase_Order_ID
		INNER JOIN  SETUP_EXPENDITURE_TYPE SETY									ON POM.Expenditure_Type_ID = SETY.Expenditure_Type_ID
		INNER JOIN  SETUP_AMR_TYPE_MASTER AMTM									ON POM.AMR_TYPE_ID = AMTM.AMR_Type_ID
		INNER JOIN	INVENTORY_setup_item_master INV								ON INV.Item_ID = POID.Item_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER IG									ON IG.Category_ID = INV.Category_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER MG									ON MG.Category_ID = IG.Root_Category_ID
		INNER JOIN  SETUP_BRANCH_MASTER SBM										ON POM.Branch_ID = SBM.Branch_ID
		INNER JOIN  SETUP_EMPLOYEE_PERSONAL_MASTER SEPM							ON POM.Prepared_By_ID = SEPM.User_ID		
		INNER JOIN  PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO PSAM				ON POM.Purchase_Order_ID = PSAM.Transaction_ID
		LEFT JOIN   ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR	ON PSAM.Reason_ID = AMRR.Reason_ID 
		LEFT JOIN  PURCHASE_ORDER_SUPPLIER_DETAILS SSM							ON POM.Supplier_ID = SSM.Supplier_ID and POM.Purchase_Order_ID=SSM.Purchase_Order_ID
		 -- HA sub query to joins
		LEFT JOIN BLANKET_PURCHASE_ORDER_RFQ_TYPE BPORT                         ON POM.RFQType_ID=BPORT.RFQType_ID AND BPORT.Is_Active = 1
		LEFT JOIN BLANKET_PURCHASE_ORDER_DELIVERY_TERMS BPODT                   ON POM.Delivery_Terms_ID=BPODT.Delivery_Terms_ID AND BPODT.Is_Active = 1
		LEFT JOIN BLANKET_PURCHASE_ORDER_COMPETITIVE_BIDDING BPOCB              ON POM.Competitive_Bidding_ID=BPOCB.Competitive_Bidding_ID AND BPOCB.Is_Active = 1
		LEFT JOIN BLANKET_PURCHASE_ORDER_PAYMENT_TERMS BPOPT                    ON POM.Payment_Terms_ID=BPOPT.Payment_Terms_ID AND BPOPT.Is_Active = 1
		LEFT JOIN SETUP_AMR_SUB_TYPE_MASTER SASTM                               ON (isNull(POM.CER_Type_Id,0))=SASTM.AMR_SUB_Type_ID
		-- ZU PO Prepared For Joins
		LEFT JOIN	PURCHASE_ORDER_SOURCE_DETAIL POSD							ON POSD.Purchase_Order_ID = POM.Purchase_Order_ID
		LEFT JOIN   ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM				ON AMRM.Transaction_ID = POSD.Source_Transaction_ID  AND (AMRM.BranchID = @POPreparedFor OR @POPreparedFor = '-1')
		INNER JOIN	SETUP_BRANCH_MASTER BMS										ON BMS.Branch_ID = AMRM.BranchID
		WHERE 1=1
		AND PSAM.Form_ID = 82
		AND (POM.Prepared_By_ID IN (SELECT iPreparedById FROM @PreparedByRecord) OR @Prepared_By = '' OR @Prepared_By IS NULL)
		AND (CONVERT(DATE,POM.Prepared_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
		AND (POM.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
		AND (CONVERT(VARCHAR,(POM.Is_Budgeted)) = @Budgeted OR @Budgeted = '-1')
		AND (CONVERT(VARCHAR,POM.Is_Catalogue) = @Catalogue OR @Catalogue = '-1')
		AND (ISNULL(POM.IsMCPO,0) = @IsMCPO OR @IsMCPO = -1)		-- by osama
		AND (POM.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
		AND (POM.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
		AND (CONVERT(VARCHAR,POM.Is_last_Approval) = @LastApproval OR @LastApproval = '-1')
		AND (POID.Item_ID IN (SELECT iItemID FROM @ItemsList) OR @Item_ID = '' OR @Item_ID IS NULL)
		AND (PSAM.Sent_To = @Last_Sent_To OR @Last_Sent_To = '' OR @Last_Sent_To IS NULL)
		AND (PSAM.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
		AND (POM.Supplier_ID = @Supplier_ID OR @Supplier_ID = '' OR @Supplier_ID IS NULL)
		AND (CONVERT(VARCHAR,POM.Is_Closed) = @Is_Closed OR @Is_Closed = '-1')
		AND (CONVERT(VARCHAR,POM.over_Group_Category_ID) = @OverGroup OR @OverGroup = '-1' OR @OverGroup = '')
		AND (CONVERT(VARCHAR,MG.Category_ID) = @MajorGroup OR @MajorGroup = '-1' OR @MajorGroup = '')
		AND (CONVERT(VARCHAR,IG.Category_ID) = @ItemGroup OR @ItemGroup = '-1' OR @ItemGroup = '')
		AND (POM.Status_ID = @Status OR @Status = '-1')
		AND (POM.Transaction_ID LIKE '%'+@POID+'%' OR @POID = '' OR @POID IS NULL)
		AND (isnull(POM.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(POM.CER_Type_Id,0) else @CerTypeId end)
		--HA term filter values
		AND (POM.Import_Ref_No = @RfqNo OR @RfqNo = '')
		AND (CONVERT(DATE,POM.RFQ_Date) = CONVERT(DATE,@RfqDate) OR @RfqDate = '' OR @RfqDate IS NULL)
		AND (POM.Delivery_Terms_ID = @DeliveryTerm OR @DeliveryTerm ='-1')
		AND (CONVERT(DATE,POM.Delivery_Date) = CONVERT(DATE,@DeliveryDate) OR @DeliveryDate = '' OR @DeliveryDate IS NULL)
		AND (POM.RFQType_ID = @RfqType OR @RfqType ='-1')
		AND (POM.Competitive_Bidding_ID = @CompetitiveBidding OR @CompetitiveBidding ='-1')
		AND (POM.Payment_Terms_ID = @PaymentTerms OR  @PaymentTerms ='-1')

		)

	,	PRANDPO AS (	
						SELECT Max(so.System_Activity_ID) AS System_Activity_ID 
						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO so 
						INNER JOIN PURCHASE_ORDER_MASTER d ON so.Transaction_ID = d.Purchase_Order_ID 
						AND Form_ID = 82
						AND (d.Import_Ref_No = @RfqNo OR @RfqNo = '')
						AND (CONVERT(DATE,d.RFQ_Date) = CONVERT(DATE,@RfqDate) OR @RfqDate = '' OR @RfqDate IS NULL)
						AND (d.Delivery_Terms_ID = @DeliveryTerm OR @DeliveryTerm ='-1')
						AND (CONVERT(DATE,d.Delivery_Date) = CONVERT(DATE,@DeliveryDate) OR @DeliveryDate = '' OR @DeliveryDate IS NULL)
						AND (d.RFQType_ID = @RfqType OR @RfqType ='-1')
						AND (d.Competitive_Bidding_ID = @CompetitiveBidding OR @CompetitiveBidding ='-1')
						AND (d.Payment_Terms_ID = @PaymentTerms OR  @PaymentTerms ='-1')
						AND (d.Prepared_By_ID IN (SELECT iPreparedById FROM @PreparedByRecord) OR @Prepared_By = '' OR @Prepared_By IS NULL)
						AND (CONVERT(DATE,d.Prepared_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
						AND (d.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
						AND (CONVERT(VARCHAR,d.Is_Budgeted) = @Budgeted OR @Budgeted = '-1')
						AND (CONVERT(VARCHAR,d.Is_Catalogue) = @Catalogue OR @Catalogue = '-1')
						AND (ISNULL(d.IsMCPO,0) = @IsMCPO OR @IsMCPO = -1)		-- by osama
						AND (d.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
						AND (d.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
						AND (CONVERT(VARCHAR,d.Is_last_Approval) = @LastApproval OR @LastApproval = '-1')
						AND (d.Supplier_ID = @Supplier_ID OR @Supplier_ID = '' OR @Supplier_ID IS NULL)
						AND (CONVERT(VARCHAR,d.Is_Closed) = @Is_Closed OR @Is_Closed = '-1')
						AND (d.Status_ID = @Status OR @Status = '-1')
						AND (d.Transaction_ID LIKE '%'+@POID+'%' OR @POID = '' OR @POID IS NULL)
						AND (isnull(d.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(d.CER_Type_Id,0) else @CerTypeId end)
						GROUP BY Purchase_Order_ID 
					)
		
			SELECT 
			[PO ID] 
		,	[Subject]
		,	[PR ID]
		,	[Property]
		,	[PO Prepared For]
		,	[Exp Type]
		,	[PO Type]
		,   [CER_Type_Name] as [CER Type]
		,	[RFQ No.]
		,	RFQ_Date AS [RFQ Date]
		,	RFQType_Name AS [RFQ Type]
		,	Delivery_Terms AS [Delivery Terms]
		,	Delivery_Date AS [Delivery Date]
		,	Bidding_Process AS [Bidding Type]
		,	Payment_Terms AS [Payment Terms]
		,	[Supplier]
		,	[Over Group]
		,	[Major Group]
		,	[Item Group]
		,	[Article ID]
		,	[Item / Article Name]
		,	[Quantity]
		,	UoM
		,	[Unit Price]
		,	[Total Price]
		,	[GST %]
		,	[GST Amount]
		,	[Prepared By]
		,	[Prepared Date]
		,	[Budget Status]
		,   [RFQ No]
		,	Catalogue
		,	[MC Purchase Order]
		,	[Sent To]
		,	[Sent To Date]
		,	[Pending Action]
		,	[Final Approval]
		,	Closed
		,	Status
		,[Cost Avoidance]
		,[Cost Reduction]
			FROM DATA dd 
			INNER JOIN PRANDPO d ON dd.System_Activity_ID = d.System_Activity_ID
			ORDER BY [Prepared Date] DESC OPTION (RECOMPILE);

		END

	ELSE IF @Show_Articles = 0 AND @SelectedEmployeeBranchId = 1
	BEGIN
	;with DATA AS
	(SELECT DISTINCT 
	POM.Transaction_ID AS [PO ID]
	,	CONVERT(NVARCHAR(MAX),POM.Comment) AS [Subject]
	,             stuff((
														SELECT  ' | ' + dd.Source_Transaction_ID
														FROM  PURCHASE_ORDER_SOURCE_DETAIL dd
														LEFT JOIN PURCHASE_ORDER_MASTER scm ON scm.Purchase_Order_ID = dd.Purchase_Order_ID
														WHERE 1=1
														AND scm.Purchase_Order_ID = POM.Purchase_Order_ID
														AND Status_ID <> 3
														AND (SCM.Prepared_By_ID IN (SELECT iPreparedById FROM @PreparedByRecord) OR @Prepared_By = '' OR @Prepared_By IS NULL)
														AND (CONVERT(DATE,SCM.Prepared_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
														AND (SCM.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
														AND (CONVERT(VARCHAR,SCM.Is_Budgeted) = @Budgeted OR @Budgeted = '-1')
														AND (CONVERT(VARCHAR,SCM.Is_Catalogue) = @Catalogue OR @Catalogue = '-1')
														AND (ISNULL(SCM.IsMCPO,0) = @IsMCPO OR @IsMCPO = -1)		-- by osama
														AND (SCM.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
														AND (SCM.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
														AND (CONVERT(VARCHAR,SCM.Is_last_Approval) = @LastApproval OR @LastApproval = '-1')
														AND (SCM.Supplier_ID = @Supplier_ID OR @Supplier_ID = '' OR @Supplier_ID IS NULL)
														AND (CONVERT(VARCHAR,SCM.Is_Closed) = @Is_Closed OR @Is_Closed = '-1')
														AND (SCM.Status_ID = @Status OR @Status = '-1')
														AND (SCM.Transaction_ID LIKE '%'+@POID+'%' OR @POID = '' OR @POID IS NULL)
														AND (isnull(SCM.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(SCM.CER_Type_Id,0) else @CerTypeId end)
														AND (SCM.Import_Ref_No = @RfqNo OR @RfqNo = '')
														AND (CONVERT(DATE,SCM.RFQ_Date) = CONVERT(DATE,@RfqDate) OR @RfqDate = '' OR @RfqDate IS NULL)
														AND (SCM.Delivery_Terms_ID = @DeliveryTerm OR @DeliveryTerm ='-1')
														AND (CONVERT(DATE,SCM.Delivery_Date) = CONVERT(DATE,@DeliveryDate) OR @DeliveryDate = '' OR @DeliveryDate IS NULL)
														AND (SCM.RFQType_ID = @RfqType OR @RfqType ='-1')
														AND (SCM.Competitive_Bidding_ID = @CompetitiveBidding OR @CompetitiveBidding ='-1')
														AND (SCM.Payment_Terms_ID = @PaymentTerms OR  @PaymentTerms ='-1')
														Order BY scm.Transaction_ID
														for xml path('')
															),1,1,'')   as [PR ID]
	,	SBM.Branch_Name AS [Property]
	,	BMS.Branch_Name AS [PO Prepared For]
	,	SETY.Expenditure_Type_Name AS [Exp Type]
	,	AMTM.AMR_Type_Name AS [PO Type]
	,	POM.Import_Ref_No AS [RFQ No.]
	-- fields added bu HA 22-8-22
	,	FORMAT(POM.RFQ_Date, 'dd/MM/yyyy') AS RFQ_Date
	,	FORMAT(POM.Delivery_Date, 'dd/MM/yyyy') AS Delivery_Date
	,	(BPORT.RFQType_Name) as RFQType_Name
	,	(BPODT.Delivery_Code + ' - ' + BPODT.Delivery_Terms )	AS Delivery_Terms
	,	(BPOCB.Bidding_Code + ' - ' + BPOCB.Bidding_Process ) AS Bidding_Process
	,	(BPOPT.Payment_Code + ' - ' + BPOPT.Payment_Terms ) AS Payment_Terms
	-------------------------------
	,	SSM.Supplier_Name AS [Supplier]
	,	'' AS [Over Group]
	,	'' AS [Major Group]
	,	'' AS [Item Group]
	,	(
			SELECT TOP 1 ISIM.Name FROM PURCHASE_ORDER_ITEM_DETAIL POID2
			INNER JOIN INVENTORY_setup_item_master ISIM ON ISIM.Item_ID = POID2.Item_ID
			WHERE 1 = 1
			AND POID2.Purchase_Order_ID = POID.Purchase_Order_ID
		)	AS [Item / Article Name]	
	,   FORMAT(POM.Total_Amount, 'N0') AS [Total Price]
	,	CONCAT_WS(' ',SEPM.First_Name,SEPM.Middle_Name,SEPM.Last_Name) AS [Prepared By]
	,	FORMAT(POM.Prepared_Date, 'dd/MM/yyyy') AS [Prepared Date]
	,	CASE WHEN POM.Is_Budgeted = 1 THEN 'Budgeted' ELSE 'Non-Budgeted' END AS [Budget Status]
	,	CASE WHEN POM.Is_Catalogue = 1 THEN 'Catalogue' ELSE 'Non-Catalogue' END AS Catalogue
	,	CASE WHEN ISNULL(POM.IsMCPO,0) = 1 THEN 'Yes' ELSE 'No' END AS [MC Purchase Order]		-- by osama
	,	[Sent To] = ISNULL((Select CONCAT_WS(' ',SEPM.First_Name,SEPM.Middle_Name,SEPM.Last_Name) as UserId 	
		FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] sepm
		INNER JOIN ERPMembership.dbo.aspnet_CustomProfile ss ON ss.UserName = sepm.User_ID AND ss.User_Type = 'E'
		WHERE [Employee_ID] =PSAM.[Sent_To] AND POM.Is_last_Approval <> 1) ,ISNULL(SSM.Supplier_Name,(SELECT CONCAT_WS(' ',First_Name,Middle_Name,Last_Name) as UserId FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE [Employee_ID] = PSAM.[Sent_To]) ))
	,	FORMAT( PSAM.Send_Date, 'dd/MM/yyyy') as [Sent To Date]
	,	AMRR.Reason_Name AS [Pending Action]
	,	CASE WHEN POM.Is_last_Approval = 1 THEN 'Approved' ELSE 'Not Approved' END AS [Final Approval] 
	,	CASE WHEN POM.Is_Closed = 1 THEN 'Closed' ELSE 'Not Closed' END AS Closed
	,	CASE WHEN POM.Status_ID = 1 THEN 'Active' ELSE 'Cancelled' END AS 'Status'
	,CASE WHEN POM.CostAvoidance  IS NULL OR POM.CostAvoidance  = '' THEN ' ' ELSE POM.CostAvoidance END AS [Cost Avoidance]  
	    ,CASE WHEN POM.CostReduction  IS NULL OR POM.CostReduction  = '' THEN ' ' ELSE POM.CostReduction END AS [Cost Reduction] 
	,	PSAM.System_Activity_ID
	,   POM.Import_Ref_No AS 'RFQ No'
	,   ISNULL(POM.CER_Type_Id,0) AS CER_Type_Id
	,   ISNULL(SASTM.AMR_SUB_Type_Name,'') AS CER_Type_Name -- CER_Type_Name=dbo.GetCERTypeText(isNull(POM.CER_Type_Id,0)) 
		

	
		FROM 

		PURCHASE_ORDER_MASTER POM (NOLOCK)
	
		INNER JOIN	PURCHASE_ORDER_ITEM_DETAIL POID	(NOLOCK)							ON POM.Purchase_Order_ID = POID.Purchase_Order_ID
		INNER JOIN  SETUP_EXPENDITURE_TYPE SETY	(NOLOCK)								ON POM.Expenditure_Type_ID = SETY.Expenditure_Type_ID
		INNER JOIN  SETUP_AMR_TYPE_MASTER AMTM	(NOLOCK)								ON POM.AMR_TYPE_ID = AMTM.AMR_Type_ID
		INNER JOIN	INVENTORY_setup_item_master INV	(NOLOCK)							ON INV.Item_ID = POID.Item_ID
		INNER JOIN  SETUP_BRANCH_MASTER SBM	(NOLOCK)									ON POM.Branch_ID = SBM.Branch_ID
		INNER JOIN  SETUP_EMPLOYEE_PERSONAL_MASTER SEPM	(NOLOCK)						ON POM.Prepared_By_ID = SEPM.User_ID		
		INNER JOIN  PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO PSAM	(NOLOCK)			ON POM.Purchase_Order_ID = PSAM.Transaction_ID
		LEFT JOIN   ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR (NOLOCK)	ON PSAM.Reason_ID = AMRR.Reason_ID 
		LEFT JOIN  PURCHASE_ORDER_SUPPLIER_DETAILS SSM	(NOLOCK)						ON POM.Supplier_ID = SSM.Supplier_ID and POM.Purchase_Order_ID=SSM.Purchase_Order_ID
		-- HA sub query to joins
		LEFT JOIN BLANKET_PURCHASE_ORDER_RFQ_TYPE BPORT    (NOLOCK)                     ON POM.RFQType_ID=BPORT.RFQType_ID AND BPORT.Is_Active = 1
		LEFT JOIN BLANKET_PURCHASE_ORDER_DELIVERY_TERMS BPODT  (NOLOCK)                 ON POM.Delivery_Terms_ID=BPODT.Delivery_Terms_ID AND BPODT.Is_Active = 1
		LEFT JOIN BLANKET_PURCHASE_ORDER_COMPETITIVE_BIDDING BPOCB  (NOLOCK)            ON POM.Competitive_Bidding_ID=BPOCB.Competitive_Bidding_ID AND BPOCB.Is_Active = 1
		LEFT JOIN BLANKET_PURCHASE_ORDER_PAYMENT_TERMS BPOPT  (NOLOCK)                  ON POM.Payment_Terms_ID=BPOPT.Payment_Terms_ID AND BPOPT.Is_Active = 1
		LEFT JOIN SETUP_AMR_SUB_TYPE_MASTER SASTM         (NOLOCK)                      ON (isNull(POM.CER_Type_Id,0))=SASTM.AMR_SUB_Type_ID
		-- ZU PO Prepared For Joins
		LEFT JOIN	PURCHASE_ORDER_SOURCE_DETAIL POSD	(NOLOCK)						ON POSD.Purchase_Order_ID = POM.Purchase_Order_ID
		LEFT JOIN   ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM	(NOLOCK)			ON AMRM.Transaction_ID = POSD.Source_Transaction_ID AND (AMRM.BranchID = @POPreparedFor OR @POPreparedFor = '-1')
		INNER JOIN	SETUP_BRANCH_MASTER BMS	(NOLOCK)									ON BMS.Branch_ID = AMRM.BranchID

		WHERE 1=1
		AND PSAM.Form_ID = 82
		AND (POM.Prepared_By_ID IN (SELECT iPreparedById FROM @PreparedByRecord) OR @Prepared_By = '' OR @Prepared_By IS NULL)
		AND (CONVERT(DATE,POM.Prepared_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
		AND (POM.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
		AND (CONVERT(VARCHAR,POM.Is_Budgeted) = @Budgeted OR @Budgeted = '-1')
		AND (CONVERT(VARCHAR,POM.Is_Catalogue) = @Catalogue OR @Catalogue = '-1')
		AND (ISNULL(POM.IsMCPO,0) = @IsMCPO OR @IsMCPO = -1)		-- by osama
		AND (POM.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
		AND (POM.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
		AND (CONVERT(VARCHAR,POM.Is_last_Approval) = @LastApproval OR @LastApproval = '-1')
		AND (POID.Item_ID IN (SELECT iItemID FROM @ItemsList) OR @Item_ID = '' OR @Item_ID IS NULL)
		AND (PSAM.Sent_To = @Last_Sent_To OR @Last_Sent_To = '' OR @Last_Sent_To IS NULL)
		AND (PSAM.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
		AND (POM.Supplier_ID = @Supplier_ID OR @Supplier_ID = '' OR @Supplier_ID IS NULL)
		AND (CONVERT(VARCHAR,POM.Is_Closed) = @Is_Closed OR @Is_Closed = '-1')
		AND (POM.Status_ID = @Status OR @Status = '-1')
		AND (POM.Transaction_ID LIKE '%'+@POID+'%' OR @POID = '' OR @POID IS NULL)
		AND (isnull(POM.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(POM.CER_Type_Id,0) else @CerTypeId end)
		--HA term filter values
		AND (POM.Import_Ref_No = @RfqNo OR @RfqNo = '')
		AND (CONVERT(DATE,POM.RFQ_Date) = CONVERT(DATE,@RfqDate) OR @RfqDate = '' OR @RfqDate IS NULL)
		AND (POM.Delivery_Terms_ID = @DeliveryTerm OR @DeliveryTerm ='-1')
		AND (CONVERT(DATE,POM.Delivery_Date) = CONVERT(DATE,@DeliveryDate) OR @DeliveryDate = '' OR @DeliveryDate IS NULL)
		AND (POM.RFQType_ID = @RfqType OR @RfqType ='-1')
		AND (POM.Competitive_Bidding_ID = @CompetitiveBidding OR @CompetitiveBidding ='-1')
		AND (POM.Payment_Terms_ID = @PaymentTerms OR  @PaymentTerms ='-1')

	GROUP BY		POM.Transaction_ID
	,				CONVERT(NVARCHAR(MAX),POM.Comment)
	,				POM.Purchase_Order_ID
	,				SEPM.First_Name
	,				SEPM.Middle_Name
	,				SEPM.Last_Name
	,				POM.Prepared_Date
	,				SBM.Branch_Name
	,				POM.Is_Budgeted
	,				POM.Is_Catalogue
	,				POM.IsMCPO
	,				SETY.Expenditure_Type_Name
	,				AMTM.AMR_Type_Name
	,				POM.Is_last_Approval
	,				Sent_To
	,				SSM.user_id
	,				SSM.Supplier_Name
	,				AMRR.Reason_Name
	,				POID.Purchase_Order_ID
	,				POM.Is_Closed
	,				POM.Status_ID
	,				PSAM.Send_Date
	,				PSAM.System_Activity_ID
	,				POM.Import_Ref_No
	,				POM.Total_Amount
	,				POM.CER_Type_Id
	,				POM.RFQ_Date
	,				POM.Delivery_Date
	,				POM.RFQType_ID
	,				POM.Delivery_Terms_ID
	,				POM.Competitive_Bidding_ID
	,				POM.Payment_Terms_ID
	,				BPORT.RFQType_Name
	,				BPODT.Delivery_Code
	,				BPODT.Delivery_Terms
	,				BPOCB.Bidding_Code
	,				BPOCB.Bidding_Process
	,				BPOPT.Payment_Code
	,				BPOPT.Payment_Terms
	,				SASTM.AMR_SUB_Type_Name
	,				BMS.Branch_Name
	,               POM.CostAvoidance
	,               POM.CostReduction
	)
	,	PRANDPO AS (	SELECT MAX(so.System_Activity_ID) AS System_Activity_ID 
						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO so 
						INNER JOIN PURCHASE_ORDER_MASTER d ON so.Transaction_ID = d.Purchase_Order_ID 
						AND Form_ID = 82						
						AND (d.Import_Ref_No = @RfqNo OR @RfqNo = '')
						AND (CONVERT(DATE,d.RFQ_Date) = CONVERT(DATE,@RfqDate) OR @RfqDate = '' OR @RfqDate IS NULL)
						AND (d.Delivery_Terms_ID = @DeliveryTerm OR @DeliveryTerm ='-1')
						AND (CONVERT(DATE,d.Delivery_Date) = CONVERT(DATE,@DeliveryDate) OR @DeliveryDate = '' OR @DeliveryDate IS NULL)
						AND (d.RFQType_ID = @RfqType OR @RfqType ='-1')
						AND (d.Competitive_Bidding_ID = @CompetitiveBidding OR @CompetitiveBidding ='-1')
						AND (d.Payment_Terms_ID = @PaymentTerms OR  @PaymentTerms ='-1')
						AND (d.Prepared_By_ID IN (SELECT iPreparedById FROM @PreparedByRecord) OR @Prepared_By = '' OR @Prepared_By IS NULL)
						AND (CONVERT(DATE,d.Prepared_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
						AND (d.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
						AND (CONVERT(VARCHAR,d.Is_Budgeted) = @Budgeted OR @Budgeted = '-1')
						AND (CONVERT(VARCHAR,d.Is_Catalogue) = @Catalogue OR @Catalogue = '-1')
						AND (ISNULL(d.IsMCPO,0) = @IsMCPO OR @IsMCPO = -1)		-- by osama
						AND (d.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
						AND (d.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
						AND (CONVERT(VARCHAR,d.Is_last_Approval) = @LastApproval OR @LastApproval = '-1')
						AND (d.Supplier_ID = @Supplier_ID OR @Supplier_ID = '' OR @Supplier_ID IS NULL)
						AND (CONVERT(VARCHAR,d.Is_Closed) = @Is_Closed OR @Is_Closed = '-1')
						AND (d.Status_ID = @Status OR @Status = '-1')
						AND (d.Transaction_ID LIKE '%'+@POID+'%' OR @POID = '' OR @POID IS NULL)
						AND (isnull(d.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(d.CER_Type_Id,0) else @CerTypeId end)
						GROUP BY Purchase_Order_ID 
					)

		SELECT 
		[PO ID] 
	,	[Subject]
	,	[PR ID]
	,	[Property]
	,	[PO Prepared For]
	,	[Exp Type]
	,	[PO Type]
	,   [CER_Type_Name] AS [CER Type]
	,   [RFQ No]
	,   [RFQ_Date] AS [RFQ Date]
	,   [RFQType_Name] AS [RFQ Type]
	,   [Delivery_Terms] AS [Delivery Terms]
	,   [Delivery_Date] AS [Delivery Date]
	,   [Bidding_Process] AS [Bidding Type]
	,   [Payment_Terms] AS [Payment Terms]
	,	[Supplier]		
	,	[Item / Article Name]		
	,	[Total Price]		
	,	[Prepared By]
	,	[Prepared Date]
	,	[Budget Status]
	,	Catalogue
	,	[MC Purchase Order]
	,	[Sent To]
	,	[Sent To Date]
	,	[Pending Action]
	,	[Final Approval]
	,	Closed
	,	Status 
	,[Cost Avoidance]
		,[Cost Reduction]
		FROM DATA dd 
		INNER JOIN PRANDPO d ON dd.System_Activity_ID = d.System_Activity_ID
		ORDER BY [Prepared Date] DESC OPTION (RECOMPILE);

	END
	--Prepared For Joins End

	--Without Prepared By Joins Start
	IF @Show_Articles = 1 AND @SelectedEmployeeBranchId <> 1
	BEGIN
	;WITH DATA AS
		(
		SELECT DISTINCT
		POM.Transaction_ID AS [PO ID]
	,	CONVERT(NVARCHAR(MAX),POM.Comment) AS [Subject]
	,             stuff((
															SELECT  ' | ' + dd.Source_Transaction_ID
															FROM  PURCHASE_ORDER_SOURCE_DETAIL dd
															LEFT JOIN PURCHASE_ORDER_MASTER scm ON scm.Purchase_Order_ID = dd.Purchase_Order_ID
															WHERE 1=1
															AND scm.Purchase_Order_ID = POM.Purchase_Order_ID
															AND Status_ID <> 3
															AND (SCM.Prepared_By_ID IN (SELECT iPreparedById FROM @PreparedByRecord) OR @Prepared_By = '' OR @Prepared_By IS NULL)
															AND (CONVERT(DATE,SCM.Prepared_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
															AND (SCM.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
															AND (CONVERT(VARCHAR,SCM.Is_Budgeted) = @Budgeted OR @Budgeted = '-1')
															AND (CONVERT(VARCHAR,SCM.Is_Catalogue) = @Catalogue OR @Catalogue = '-1')
															AND (ISNULL(SCM.IsMCPO,0) = @IsMCPO OR @IsMCPO = -1)		-- by osama
															AND (SCM.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
															AND (SCM.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
															AND (CONVERT(VARCHAR,SCM.Is_last_Approval) = @LastApproval OR @LastApproval = '-1')
															AND (SCM.Supplier_ID = @Supplier_ID OR @Supplier_ID = '' OR @Supplier_ID IS NULL)
															AND (CONVERT(VARCHAR,SCM.Is_Closed) = @Is_Closed OR @Is_Closed = '-1')
															AND (SCM.Status_ID = @Status OR @Status = '-1')
															AND (SCM.Transaction_ID LIKE '%'+@POID+'%' OR @POID = '' OR @POID IS NULL)
															AND (isnull(SCM.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(SCM.CER_Type_Id,0) else @CerTypeId end)
															AND (SCM.Import_Ref_No = @RfqNo OR @RfqNo = '')
															AND (CONVERT(DATE,SCM.RFQ_Date) = CONVERT(DATE,@RfqDate) OR @RfqDate = '' OR @RfqDate IS NULL)
															AND (SCM.Delivery_Terms_ID = @DeliveryTerm OR @DeliveryTerm ='-1')
															AND (CONVERT(DATE,SCM.Delivery_Date) = CONVERT(DATE,@DeliveryDate) OR @DeliveryDate = '' OR @DeliveryDate IS NULL)
															AND (SCM.RFQType_ID = @RfqType OR @RfqType ='-1')
															AND (SCM.Competitive_Bidding_ID = @CompetitiveBidding OR @CompetitiveBidding ='-1')
															AND (SCM.Payment_Terms_ID = @PaymentTerms OR  @PaymentTerms ='-1')
															Order BY scm.Transaction_ID
															for xml path('')
															  ),1,1,'')   as [PR ID]
	,	SBM.Branch_Name AS [Property]
	,	'' AS [PO Prepared For]
	,	SETY.Expenditure_Type_Name AS [Exp Type]
	,	AMTM.AMR_Type_Name AS [PO Type]
	,	POM.Import_Ref_No AS [RFQ No.]
	,	SSM.Supplier_Name AS [Supplier]
	,	OG.Category_Name AS [Over Group]
	,	MG.Category_Name AS [Major Group]
	,	IG.Category_Name AS [Item Group]
	,	INV.Item_ID AS [Article ID]
	,	INV.Name AS [Item / Article Name]
	,	FORMAT(POID.Quantity, 'N') AS [Quantity]
	,   pom.import_Ref_no as 'RFQ No'
	-- fields added bu HA 22-8-22
	,	FORMAT(POM.RFQ_Date, 'dd/MM/yyyy') AS RFQ_Date
	,	FORMAT(POM.Delivery_Date, 'dd/MM/yyyy') AS Delivery_Date
	,	(BPORT.RFQType_Name) AS RFQType_Name
	,	(BPODT.Delivery_Code + ' - ' + BPODT.Delivery_Terms )	AS Delivery_Terms
	,	(BPOCB.Bidding_Code + ' - ' + BPOCB.Bidding_Process ) AS Bidding_Process
	,	(BPOPT.Payment_Code + ' - ' + BPOPT.Payment_Terms ) AS Payment_Terms
    -------------------------------
	,	INV.Measurement_Type [UoM]
	,	FORMAT(POID.Unit_Price, 'N') AS [Unit Price]
	,	FORMAT(CONVERT(DECIMAL(18,2),((POID.Quantity * POID.Unit_Price) * POID.Tax_Rate /100)) +  (Quantity * POID.Unit_Price), 'N2') AS [Total Price]
	,	CONVERT(DECIMAL(18,2),ISNULL(POID.Tax_Rate,0.00)) AS [GST %]
	,	CONVERT(DECIMAL(18,2),((POID.Quantity * POID.Unit_Price) * POID.Tax_Rate /100)) AS [GST Amount]
	,	CONCAT_WS(' ',SEPM.First_Name,SEPM.Middle_Name,SEPM.Last_Name) AS [Prepared By]
	,	FORMAT(POM.Prepared_Date, 'dd/MM/yyyy') AS [Prepared Date]
	,	CASE WHEN POM.Is_Budgeted = 1 THEN 'Budgeted' ELSE 'Non-Budgeted' END AS [Budget Status]
	,	CASE WHEN POM.Is_Catalogue = 1 THEN 'Catalogue' ELSE 'Non-Catalogue' END AS Catalogue
	,	CASE WHEN ISNULL(POM.IsMCPO,0) = 1 THEN 'Yes' ELSE 'No' END AS [MC Purchase Order]		-- by osama
	,	[Sent To] = ISNULL((Select CONCAT_WS(' ',SEPM.First_Name,SEPM.Middle_Name,SEPM.Last_Name) as UserId 
	
		FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] sepm
		INNER JOIN ERPMembership.dbo.aspnet_CustomProfile ss ON ss.UserName = sepm.User_ID AND ss.User_Type = 'E'
		WHERE [Employee_ID] =PSAM.[Sent_To] AND POM.Is_last_Approval <> 1) ,
		
		ISNULL(SSM.Supplier_Name,(SELECT CONCAT_WS(' ', First_Name, Middle_Name, Last_Name) AS UserId  FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE [Employee_ID] = PSAM.[Sent_To]) ))
	,	FORMAT( PSAM.Send_Date, 'dd/MM/yyyy') as [Sent To Date]
	,	AMRR.Reason_Name AS [Pending Action]
	,	CASE WHEN POM.Is_last_Approval = 1 THEN 'Approved' ELSE 'Not Approved' END AS [Final Approval] 
	,	CASE WHEN POM.Is_Closed = 1 THEN 'Closed' ELSE 'Not Closed' END AS Closed
	,	CASE WHEN POM.Status_ID = 1 THEN 'Active' ELSE 'Cancelled' END AS 'Status'
		,CASE WHEN POM.CostAvoidance  IS NULL OR POM.CostAvoidance  = '' THEN ' ' ELSE POM.CostAvoidance END AS [Cost Avoidance]  
	    ,CASE WHEN POM.CostReduction  IS NULL OR POM.CostReduction  = '' THEN ' ' ELSE POM.CostReduction END AS [Cost Reduction] 

	,	PSAM.System_Activity_ID
	,   ISNULL(POM.CER_Type_Id,0) as CER_Type_Id
	,   ISNULL(SASTM.AMR_SUB_Type_Name,'') as CER_Type_Name

	
	
		FROM 

		PURCHASE_ORDER_MASTER POM (NOLOCK)
		LEFT JOIN	SETUP_CATEGORY_MASTER OG (NOLOCK)									ON OG.Category_ID = POM.over_Group_Category_ID
		INNER JOIN	PURCHASE_ORDER_ITEM_DETAIL POID	(NOLOCK)							ON POM.Purchase_Order_ID = POID.Purchase_Order_ID
		INNER JOIN  SETUP_EXPENDITURE_TYPE SETY	(NOLOCK)								ON POM.Expenditure_Type_ID = SETY.Expenditure_Type_ID
		INNER JOIN  SETUP_AMR_TYPE_MASTER AMTM	(NOLOCK)								ON POM.AMR_TYPE_ID = AMTM.AMR_Type_ID
		INNER JOIN	INVENTORY_setup_item_master INV	(NOLOCK)							ON INV.Item_ID = POID.Item_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER IG (NOLOCK)									ON IG.Category_ID = INV.Category_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER MG (NOLOCK)									ON MG.Category_ID = IG.Root_Category_ID
		INNER JOIN  SETUP_BRANCH_MASTER SBM	(NOLOCK)									ON POM.Branch_ID = SBM.Branch_ID
		INNER JOIN  SETUP_EMPLOYEE_PERSONAL_MASTER SEPM	(NOLOCK)						ON POM.Prepared_By_ID = SEPM.User_ID		
		INNER JOIN  PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO PSAM (NOLOCK)				ON POM.Purchase_Order_ID = PSAM.Transaction_ID
		LEFT JOIN   ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR (NOLOCK)	ON PSAM.Reason_ID = AMRR.Reason_ID 
		LEFT JOIN  PURCHASE_ORDER_SUPPLIER_DETAILS SSM	(NOLOCK)						ON POM.Supplier_ID = SSM.Supplier_ID and POM.Purchase_Order_ID=SSM.Purchase_Order_ID
		 -- HA sub query to joins
		LEFT JOIN BLANKET_PURCHASE_ORDER_RFQ_TYPE BPORT	(NOLOCK)						ON POM.RFQType_ID=BPORT.RFQType_ID AND BPORT.Is_Active = 1
		LEFT JOIN BLANKET_PURCHASE_ORDER_DELIVERY_TERMS BPODT (NOLOCK)					ON POM.Delivery_Terms_ID=BPODT.Delivery_Terms_ID AND BPODT.Is_Active = 1
		LEFT JOIN BLANKET_PURCHASE_ORDER_COMPETITIVE_BIDDING BPOCB (NOLOCK)				ON POM.Competitive_Bidding_ID=BPOCB.Competitive_Bidding_ID AND BPOCB.Is_Active = 1
		LEFT JOIN BLANKET_PURCHASE_ORDER_PAYMENT_TERMS BPOPT (NOLOCK)					ON POM.Payment_Terms_ID=BPOPT.Payment_Terms_ID AND BPOPT.Is_Active = 1
		LEFT JOIN SETUP_AMR_SUB_TYPE_MASTER SASTM (NOLOCK)								ON (isNull(POM.CER_Type_Id,0))=SASTM.AMR_SUB_Type_ID

		WHERE 1=1
		AND PSAM.Form_ID = 82
		AND (POM.Prepared_By_ID IN (SELECT iPreparedById FROM @PreparedByRecord) OR @Prepared_By = '' OR @Prepared_By IS NULL)
		AND (CONVERT(DATE,POM.Prepared_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
		AND (POM.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
		AND (CONVERT(VARCHAR,POM.Is_Budgeted) = @Budgeted OR @Budgeted = '-1')
		AND (CONVERT(VARCHAR,POM.Is_Catalogue) = @Catalogue OR @Catalogue = '-1')
		AND (ISNULL(POM.IsMCPO,0) = @IsMCPO OR @IsMCPO = -1)		-- by osama
		AND (POM.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
		AND (POM.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
		AND (CONVERT(VARCHAR,POM.Is_last_Approval) = @LastApproval OR @LastApproval = '-1')
		AND (POID.Item_ID IN (SELECT iItemID FROM @ItemsList) OR @Item_ID = '' OR @Item_ID IS NULL)
		AND (PSAM.Sent_To = @Last_Sent_To OR @Last_Sent_To = '' OR @Last_Sent_To IS NULL)
		AND (PSAM.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
		AND (POM.Supplier_ID = @Supplier_ID OR @Supplier_ID = '' OR @Supplier_ID IS NULL)
		AND (CONVERT(VARCHAR,POM.Is_Closed) = @Is_Closed OR @Is_Closed = '-1')
		AND (CONVERT(VARCHAR,POM.over_Group_Category_ID) = @OverGroup OR @OverGroup = '-1' OR @OverGroup = '')
		AND (CONVERT(VARCHAR,MG.Category_ID) = @MajorGroup OR @MajorGroup = '-1' OR @MajorGroup = '')
		AND (CONVERT(VARCHAR,IG.Category_ID) = @ItemGroup OR @ItemGroup = '-1' OR @ItemGroup = '')
		AND (POM.Status_ID = @Status OR @Status = '-1')
		AND (POM.Transaction_ID LIKE '%'+@POID+'%' OR @POID = '' OR @POID IS NULL)
		AND (isnull(POM.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(POM.CER_Type_Id,0) else @CerTypeId end)
		--HA term filter values
		AND (POM.Import_Ref_No = @RfqNo OR @RfqNo = '')
		AND (CONVERT(DATE,POM.RFQ_Date) = CONVERT(DATE,@RfqDate) OR @RfqDate = '' OR @RfqDate IS NULL)
		AND (POM.Delivery_Terms_ID = @DeliveryTerm OR @DeliveryTerm ='-1')
		AND (CONVERT(DATE,POM.Delivery_Date) = CONVERT(DATE,@DeliveryDate) OR @DeliveryDate = '' OR @DeliveryDate IS NULL)
		AND (POM.RFQType_ID = @RfqType OR @RfqType ='-1')
		AND (POM.Competitive_Bidding_ID = @CompetitiveBidding OR @CompetitiveBidding ='-1')
		AND (POM.Payment_Terms_ID = @PaymentTerms OR  @PaymentTerms ='-1')

		)

	,	PRANDPO AS (	SELECT Max(so.System_Activity_ID) AS System_Activity_ID 
						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO so 
						INNER JOIN PURCHASE_ORDER_MASTER d ON so.Transaction_ID = d.Purchase_Order_ID 
						AND Form_ID = 82
						AND (d.Import_Ref_No = @RfqNo OR @RfqNo = '')
						AND (CONVERT(DATE,d.RFQ_Date) = CONVERT(DATE,@RfqDate) OR @RfqDate = '' OR @RfqDate IS NULL)
						AND (d.Delivery_Terms_ID = @DeliveryTerm OR @DeliveryTerm ='-1')
						AND (CONVERT(DATE,d.Delivery_Date) = CONVERT(DATE,@DeliveryDate) OR @DeliveryDate = '' OR @DeliveryDate IS NULL)
						AND (d.RFQType_ID = @RfqType OR @RfqType ='-1')
						AND (d.Competitive_Bidding_ID = @CompetitiveBidding OR @CompetitiveBidding ='-1')
						AND (d.Payment_Terms_ID = @PaymentTerms OR  @PaymentTerms ='-1')
						AND (d.Prepared_By_ID IN (SELECT iPreparedById FROM @PreparedByRecord) OR @Prepared_By = '' OR @Prepared_By IS NULL)
						AND (CONVERT(DATE,d.Prepared_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
						AND (d.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
						AND (CONVERT(VARCHAR,d.Is_Budgeted) = @Budgeted OR @Budgeted = '-1')
						AND (CONVERT(VARCHAR,d.Is_Catalogue) = @Catalogue OR @Catalogue = '-1')
						AND (ISNULL(d.IsMCPO,0) = @IsMCPO OR @IsMCPO = -1)		-- by osama
						AND (d.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
						AND (d.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
						AND (CONVERT(VARCHAR,d.Is_last_Approval) = @LastApproval OR @LastApproval = '-1')
						AND (d.Supplier_ID = @Supplier_ID OR @Supplier_ID = '' OR @Supplier_ID IS NULL)
						AND (CONVERT(VARCHAR,d.Is_Closed) = @Is_Closed OR @Is_Closed = '-1')
						AND (d.Status_ID = @Status OR @Status = '-1')
						AND (d.Transaction_ID LIKE '%'+@POID+'%' OR @POID = '' OR @POID IS NULL)
						AND (isnull(d.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(d.CER_Type_Id,0) else @CerTypeId end)
						GROUP BY Purchase_Order_ID )
		
			SELECT 
			[PO ID]
		,	[Subject]
		,	[PR ID]
		,	[Property]
		,	[PO Prepared For]
		,	[Exp Type]
		,	[PO Type]
		,   [CER_Type_Name] as [CER Type]
		,	[RFQ No.]
		,	RFQ_Date AS [RFQ Date]
		,	RFQType_Name AS [RFQ Type]
		,	Delivery_Terms AS [Delivery Terms]
		,	Delivery_Date AS [Delivery Date]
		,	Bidding_Process AS [Bidding Type]
		,	Payment_Terms AS [Payment Terms]
		,	[Supplier]
		,	[Over Group]
		,	[Major Group]
		,	[Item Group]
		,	[Article ID]
		,	[Item / Article Name]
		,	[Quantity]
		,	UoM
		,	[Unit Price]
		,	[Total Price]
		,	[GST %]
		,	[GST Amount]
		,	[Prepared By]
		,	[Prepared Date]
		,	[Budget Status]
		,   [RFQ No]
		,	Catalogue
		,	[MC Purchase Order]
		,	[Sent To]
		,	[Sent To Date]
		,	[Pending Action]
		,	[Final Approval]
		,	Closed
		,	Status
		,[Cost Avoidance]
		,[Cost Reduction]
			FROM DATA dd 
			INNER JOIN PRANDPO d ON dd.System_Activity_ID = d.System_Activity_ID
			ORDER BY [Prepared Date] DESC OPTION (RECOMPILE);

		END

	ELSE IF @Show_Articles = 0 AND @SelectedEmployeeBranchId <> 1
	BEGIN
	;with DATA AS
	(
		SELECT DISTINCT 
		POM.Transaction_ID AS [PO ID]
	,	CONVERT(NVARCHAR(MAX),POM.Comment) AS [Subject]
	,	Stuff((
		SELECT  ' | ' + dd.Source_Transaction_ID
		FROM  PURCHASE_ORDER_SOURCE_DETAIL dd
		LEFT JOIN PURCHASE_ORDER_MASTER scm ON scm.Purchase_Order_ID = dd.Purchase_Order_ID
		WHERE 1=1
		AND scm.Purchase_Order_ID = POM.Purchase_Order_ID
		AND (SCM.Prepared_By_ID IN (SELECT iPreparedById FROM @PreparedByRecord) OR @Prepared_By = '' OR @Prepared_By IS NULL)
		AND (CONVERT(DATE,SCM.Prepared_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
		AND (SCM.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
		AND (CONVERT(VARCHAR,SCM.Is_Budgeted) = @Budgeted OR @Budgeted = '-1')
		AND (CONVERT(VARCHAR,SCM.Is_Catalogue) = @Catalogue OR @Catalogue = '-1')
		AND (ISNULL(SCM.IsMCPO,0) = @IsMCPO OR @IsMCPO = -1)		-- by osama
		AND (SCM.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
		AND (SCM.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
		AND (CONVERT(VARCHAR,SCM.Is_last_Approval) = @LastApproval OR @LastApproval = '-1')
		AND (SCM.Supplier_ID = @Supplier_ID OR @Supplier_ID = '' OR @Supplier_ID IS NULL)
		AND (CONVERT(VARCHAR,SCM.Is_Closed) = @Is_Closed OR @Is_Closed = '-1')
		AND (SCM.Status_ID = @Status OR @Status = '-1')
		AND (SCM.Transaction_ID LIKE '%'+@POID+'%' OR @POID = '' OR @POID IS NULL)
		AND (isnull(SCM.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(SCM.CER_Type_Id,0) else @CerTypeId end)
		AND (SCM.Import_Ref_No = @RfqNo OR @RfqNo = '')
		AND (CONVERT(DATE,SCM.RFQ_Date) = CONVERT(DATE,@RfqDate) OR @RfqDate = '' OR @RfqDate IS NULL)
		AND (SCM.Delivery_Terms_ID = @DeliveryTerm OR @DeliveryTerm ='-1')
		AND (CONVERT(DATE,SCM.Delivery_Date) = CONVERT(DATE,@DeliveryDate) OR @DeliveryDate = '' OR @DeliveryDate IS NULL)
		AND (SCM.RFQType_ID = @RfqType OR @RfqType ='-1')
		AND (SCM.Competitive_Bidding_ID = @CompetitiveBidding OR @CompetitiveBidding ='-1')
		AND (SCM.Payment_Terms_ID = @PaymentTerms OR  @PaymentTerms ='-1')

		AND Status_ID <> 3
		Order BY scm.Transaction_ID
		for xml path('')
			),1,1,'')   as [PR ID]
	,	SBM.Branch_Name AS [Property]
	,	'' AS [PO Prepared For]
	,	SETY.Expenditure_Type_Name AS [Exp Type]
	,	AMTM.AMR_Type_Name AS [PO Type]
	,	POM.Import_Ref_No AS [RFQ No.]
	-- fields added bu HA 22-8-22
	,	FORMAT(POM.RFQ_Date, 'dd/MM/yyyy') AS RFQ_Date
	,	FORMAT(POM.Delivery_Date, 'dd/MM/yyyy') AS Delivery_Date
	,	(BPORT.RFQType_Name) as RFQType_Name
	,	(BPODT.Delivery_Code + ' - ' + BPODT.Delivery_Terms )	AS Delivery_Terms
	,	(BPOCB.Bidding_Code + ' - ' + BPOCB.Bidding_Process ) AS Bidding_Process
	,	(BPOPT.Payment_Code + ' - ' + BPOPT.Payment_Terms ) AS Payment_Terms
	-------------------------------
	,	SSM.Supplier_Name AS [Supplier]
	,	'' AS [Over Group]
	,	'' AS [Major Group]
	,	'' AS [Item Group]
	,	(
		SELECT TOP 1 ISIM.Name FROM PURCHASE_ORDER_ITEM_DETAIL POID2
		INNER JOIN INVENTORY_setup_item_master ISIM ON ISIM.Item_ID = POID2.Item_ID
		WHERE 1 = 1
				AND POID2.Purchase_Order_ID = POID.Purchase_Order_ID
	)	AS [Item / Article Name]	
	,   FORMAT(POM.Total_Amount, 'N0') AS [Total Price]
	,	CONCAT_WS(' ',SEPM.First_Name,SEPM.Middle_Name,SEPM.Last_Name) AS [Prepared By]
	,	FORMAT(POM.Prepared_Date, 'dd/MM/yyyy') AS [Prepared Date]
	,	CASE WHEN POM.Is_Budgeted = 1 THEN 'Budgeted' ELSE 'Non-Budgeted' END AS [Budget Status]
	,	CASE WHEN POM.Is_Catalogue = 1 THEN 'Catalogue' ELSE 'Non-Catalogue' END AS Catalogue
	,	CASE WHEN ISNULL(POM.IsMCPO,0) = 1 THEN 'Yes' ELSE 'No' END AS [MC Purchase Order]		-- by osama
	,	[Sent To] = ISNULL((Select CONCAT_WS(' ',SEPM.First_Name,SEPM.Middle_Name,SEPM.Last_Name) as UserId 
	
		FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] sepm
		INNER JOIN ERPMembership.dbo.aspnet_CustomProfile ss ON ss.UserName = sepm.User_ID AND ss.User_Type = 'E'
		WHERE [Employee_ID] =PSAM.[Sent_To] AND POM.Is_last_Approval <> 1) ,ISNULL(SSM.Supplier_Name,(SELECT CONCAT_WS(' ', First_Name, Middle_Name, Last_Name) as UserId  FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE [Employee_ID] = PSAM.[Sent_To]) ))
	,	FORMAT( PSAM.Send_Date, 'dd/MM/yyyy') as [Sent To Date]
	,	AMRR.Reason_Name AS [Pending Action]
	,	CASE WHEN POM.Is_last_Approval = 1 THEN 'Approved' ELSE 'Not Approved' END AS [Final Approval] 
	,	CASE WHEN POM.Is_Closed = 1 THEN 'Closed' ELSE 'Not Closed' END AS Closed
	,	CASE WHEN POM.Status_ID = 1 THEN 'Active' ELSE 'Cancelled' END AS 'Status'
	,CASE WHEN POM.CostAvoidance  IS NULL OR POM.CostAvoidance  = '' THEN ' ' ELSE POM.CostAvoidance END AS [Cost Avoidance]  
	    ,CASE WHEN POM.CostReduction  IS NULL OR POM.CostReduction  = '' THEN ' ' ELSE POM.CostReduction END AS [Cost Reduction]
	,	PSAM.System_Activity_ID
	,   pom.import_Ref_no as 'RFQ No'
	,   isNull(POM.CER_Type_Id,0) as CER_Type_Id
	,   isNull(SASTM.AMR_SUB_Type_Name,'') as CER_Type_Name -- CER_Type_Name=dbo.GetCERTypeText(isNull(POM.CER_Type_Id,0)) 
		 

	

		FROM PURCHASE_ORDER_MASTER POM (NOLOCK)
	
		INNER JOIN	PURCHASE_ORDER_ITEM_DETAIL POID	(NOLOCK)							ON POM.Purchase_Order_ID = POID.Purchase_Order_ID
		INNER JOIN  SETUP_EXPENDITURE_TYPE SETY	(NOLOCK)								ON POM.Expenditure_Type_ID = SETY.Expenditure_Type_ID
		INNER JOIN  SETUP_AMR_TYPE_MASTER AMTM	(NOLOCK)								ON POM.AMR_TYPE_ID = AMTM.AMR_Type_ID
		INNER JOIN	INVENTORY_setup_item_master INV	(NOLOCK)							ON INV.Item_ID = POID.Item_ID
		INNER JOIN  SETUP_BRANCH_MASTER SBM	(NOLOCK)									ON POM.Branch_ID = SBM.Branch_ID
		INNER JOIN  SETUP_EMPLOYEE_PERSONAL_MASTER SEPM	(NOLOCK)						ON POM.Prepared_By_ID = SEPM.User_ID		
		INNER JOIN  PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO PSAM	(NOLOCK)			ON POM.Purchase_Order_ID = PSAM.Transaction_ID
		LEFT JOIN   ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR (NOLOCK)	ON PSAM.Reason_ID = AMRR.Reason_ID 
		LEFT JOIN  PURCHASE_ORDER_SUPPLIER_DETAILS SSM	(NOLOCK)						ON POM.Supplier_ID = SSM.Supplier_ID and POM.Purchase_Order_ID=SSM.Purchase_Order_ID
		-- HA sub query to joins
		LEFT JOIN BLANKET_PURCHASE_ORDER_RFQ_TYPE BPORT  (NOLOCK)                       ON POM.RFQType_ID=BPORT.RFQType_ID AND BPORT.Is_Active = 1
		LEFT JOIN BLANKET_PURCHASE_ORDER_DELIVERY_TERMS BPODT  (NOLOCK)                 ON POM.Delivery_Terms_ID=BPODT.Delivery_Terms_ID AND BPODT.Is_Active = 1
		LEFT JOIN BLANKET_PURCHASE_ORDER_COMPETITIVE_BIDDING BPOCB  (NOLOCK)            ON POM.Competitive_Bidding_ID=BPOCB.Competitive_Bidding_ID AND BPOCB.Is_Active = 1
		LEFT JOIN BLANKET_PURCHASE_ORDER_PAYMENT_TERMS BPOPT  (NOLOCK)                  ON POM.Payment_Terms_ID=BPOPT.Payment_Terms_ID AND BPOPT.Is_Active = 1
		LEFT JOIN SETUP_AMR_SUB_TYPE_MASTER SASTM  (NOLOCK)                             ON (isNull(POM.CER_Type_Id,0))=SASTM.AMR_SUB_Type_ID

		WHERE 1=1
		AND PSAM.Form_ID = 82	
		AND (POM.Prepared_By_ID IN (SELECT iPreparedById FROM @PreparedByRecord) OR @Prepared_By = '' OR @Prepared_By IS NULL)
		AND (CONVERT(DATE,POM.Prepared_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
		AND (POM.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
		AND (CONVERT(VARCHAR,POM.Is_Budgeted) = @Budgeted OR @Budgeted = '-1')
		AND (CONVERT(VARCHAR,POM.Is_Catalogue) = @Catalogue OR @Catalogue = '-1')
		AND (ISNULL(POM.IsMCPO,0) = @IsMCPO OR @IsMCPO = -1)		-- by osama
		AND (POM.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
		AND (POM.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
		AND (CONVERT(VARCHAR,POM.Is_last_Approval) = @LastApproval OR @LastApproval = '-1')
		AND (POID.Item_ID IN (SELECT iItemID FROM @ItemsList) OR @Item_ID = '' OR @Item_ID IS NULL)
		AND (PSAM.Sent_To = @Last_Sent_To OR @Last_Sent_To = '' OR @Last_Sent_To IS NULL)
		AND (PSAM.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
		AND (POM.Supplier_ID = @Supplier_ID OR @Supplier_ID = '' OR @Supplier_ID IS NULL)
		AND (CONVERT(VARCHAR,POM.Is_Closed) = @Is_Closed OR @Is_Closed = '-1')
		AND (POM.Status_ID = @Status OR @Status = '-1')
		AND (POM.Transaction_ID LIKE '%'+@POID+'%' OR @POID = '' OR @POID IS NULL)
		AND (isnull(POM.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(POM.CER_Type_Id,0) else @CerTypeId end)
		--HA term filter values
		AND (POM.Import_Ref_No = @RfqNo OR @RfqNo = '')
		AND (CONVERT(DATE,POM.RFQ_Date) = CONVERT(DATE,@RfqDate) OR @RfqDate = '' OR @RfqDate IS NULL)
		AND (POM.Delivery_Terms_ID = @DeliveryTerm OR @DeliveryTerm ='-1')
		AND (CONVERT(DATE,POM.Delivery_Date) = CONVERT(DATE,@DeliveryDate) OR @DeliveryDate = '' OR @DeliveryDate IS NULL)
		AND (POM.RFQType_ID = @RfqType OR @RfqType ='-1')
		AND (POM.Competitive_Bidding_ID = @CompetitiveBidding OR @CompetitiveBidding ='-1')
		AND (POM.Payment_Terms_ID = @PaymentTerms OR  @PaymentTerms ='-1')

		GROUP BY		POM.Transaction_ID
		,				CONVERT(NVARCHAR(MAX),POM.Comment)
		,				POM.Purchase_Order_ID
		,				SEPM.First_Name
		,				SEPM.Middle_Name
		,				SEPM.Last_Name
		,				POM.Prepared_Date
		,				SBM.Branch_Name
		,				POM.Is_Budgeted
		,				POM.Is_Catalogue
		,				POM.IsMCPO
		,				SETY.Expenditure_Type_Name
		,				AMTM.AMR_Type_Name
		,				POM.Is_last_Approval
		,				Sent_To
		,				SSM.user_id
		,				SSM.Supplier_Name
		,				AMRR.Reason_Name
		,				POID.Purchase_Order_ID
		,				POM.Is_Closed
		,				POM.Status_ID
		,				PSAM.Send_Date
		,				PSAM.System_Activity_ID
		,				POM.Import_Ref_No
		,				POM.Total_Amount
		,				POM.CER_Type_Id
		,				POM.RFQ_Date
		,				POM.Delivery_Date,POM.RFQType_ID,POM.Delivery_Terms_ID,POM.Competitive_Bidding_ID,POM.Payment_Terms_ID
		,   BPORT.RFQType_Name,BPODT.Delivery_Code,BPODT.Delivery_Terms,BPOCB.Bidding_Code,BPOCB.Bidding_Process,BPOPT.Payment_Code
		,   BPOPT.Payment_Terms,SASTM.AMR_SUB_Type_Name
		,   POM.CostAvoidance
		,   POM.CostReduction
		)
		,	PRANDPO AS (	SELECT Max(so.System_Activity_ID) AS System_Activity_ID 
							FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO so 
							INNER JOIN PURCHASE_ORDER_MASTER d ON so.Transaction_ID = d.Purchase_Order_ID 
							AND Form_ID = 82
							AND (d.Import_Ref_No = @RfqNo OR @RfqNo = '')
							AND (CONVERT(DATE,d.RFQ_Date) = CONVERT(DATE,@RfqDate) OR @RfqDate = '' OR @RfqDate IS NULL)
							AND (d.Delivery_Terms_ID = @DeliveryTerm OR @DeliveryTerm ='-1')
							AND (CONVERT(DATE,d.Delivery_Date) = CONVERT(DATE,@DeliveryDate) OR @DeliveryDate = '' OR @DeliveryDate IS NULL)
							AND (d.RFQType_ID = @RfqType OR @RfqType ='-1')
							AND (d.Competitive_Bidding_ID = @CompetitiveBidding OR @CompetitiveBidding ='-1')
							AND (d.Payment_Terms_ID = @PaymentTerms OR  @PaymentTerms ='-1')
							AND (d.Prepared_By_ID IN (SELECT iPreparedById FROM @PreparedByRecord) OR @Prepared_By = '' OR @Prepared_By IS NULL)
							AND (CONVERT(DATE,d.Prepared_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
							AND (d.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
							AND (CONVERT(VARCHAR,d.Is_Budgeted) = @Budgeted OR @Budgeted = '-1')
							AND (CONVERT(VARCHAR,d.Is_Catalogue) = @Catalogue OR @Catalogue = '-1')
							AND (ISNULL(d.IsMCPO,0) = @IsMCPO OR @IsMCPO = -1)		-- by osama
							AND (d.Expenditure_Type_ID = @ExpenditureType_ID OR @ExpenditureType_ID = '-1')
							AND (d.AMR_TYPE_ID = @AMR_Type_ID OR @AMR_Type_ID = '-1')
							AND (CONVERT(VARCHAR,d.Is_last_Approval) = @LastApproval OR @LastApproval = '-1')
							AND (d.Supplier_ID = @Supplier_ID OR @Supplier_ID = '' OR @Supplier_ID IS NULL)
							AND (CONVERT(VARCHAR,d.Is_Closed) = @Is_Closed OR @Is_Closed = '-1')
							AND (d.Status_ID = @Status OR @Status = '-1')
							AND (d.Transaction_ID LIKE '%'+@POID+'%' OR @POID = '' OR @POID IS NULL)
							AND (isnull(d.CER_Type_Id,0)= case when @CerTypeId=0 then isnull(d.CER_Type_Id,0) else @CerTypeId end)

							GROUP BY Purchase_Order_ID 
						)

			SELECT 
			[PO ID] 
		,	[Subject]
		,	[PR ID]
		,	[Property]
		,	[PO Prepared For]
		,	[Exp Type]
		,	[PO Type]
		,   [CER_Type_Name] AS [CER Type]
		,   [RFQ No]
		,   [RFQ_Date] AS [RFQ Date]
		,   [RFQType_Name] AS [RFQ Type]
		,   [Delivery_Terms] AS [Delivery Terms]
		,   [Delivery_Date] AS [Delivery Date]
		,   [Bidding_Process] AS [Bidding Type]
		,   [Payment_Terms] AS [Payment Terms]
		,	[Supplier]		
		,	[Item / Article Name]		
		,	[Total Price]		
		,	[Prepared By]
		,	[Prepared Date]
		,	[Budget Status]
		,	Catalogue
		,	[MC Purchase Order]
		,	[Sent To]
		,	[Sent To Date]
		,	[Pending Action]
		,	[Final Approval]
		,	Closed		
		,	Status 
		,[Cost Avoidance]
		, [Cost Reduction] 
		
			FROM DATA dd 
			INNER JOIN PRANDPO d ON dd.System_Activity_ID = d.System_Activity_ID
			ORDER BY [Prepared Date] DESC OPTION (RECOMPILE);

	END
	--Without Prepared By Joins End

END
