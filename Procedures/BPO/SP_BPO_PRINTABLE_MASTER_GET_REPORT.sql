IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_PRINTABLE_MASTER_GET_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_PRINTABLE_MASTER_GET_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_BPO_PRINTABLE_MASTER_GET_REPORT]
(	
	@Transaction_ID NVARCHAR(30)
)
AS	

DECLARE @BPO_ID INT
,		@CompanyID INT
,       @prefix NVARCHAR(3)
,		@dv_Branches NVARCHAR(1000)


SELECT @prefix = SUBSTRING(Transaction_ID,1,3)  
FROM BLANKET_PURCHASE_ORDER_MASTER
WHERE Transaction_ID = @Transaction_ID

IF @prefix = 'HHL'
BEGIN
SET @CompanyID = 2
END 
ELSE
BEGIN
SET @CompanyID = 1
END 

SELECT @BPO_ID = BPO_ID 
FROM BLANKET_PURCHASE_ORDER_MASTER
WHERE Transaction_ID	=	@Transaction_ID


SELECT @dv_Branches = STRING_AGG(SBM.Branch_Name, ', ') 
FROM BLANKET_PURCHASE_ORDER_BRANCH_MAPPING BPOMM 
INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = BPOMM.Property_ID 
WHERE 1=1
AND BPO_ID = @BPO_ID

		SELECT 
		BPO.[BPO_ID]
      ,	BPO.[Transaction_ID]      
      ,	SSM.[Supplier_Name]
	  ,	BM.Branch_Name AS PreparedFromProperty
	  ,	CB.Bidding_Code + ' - ' + CB.Bidding_Process AS CompetitiveBidding
	  ,	DT.Delivery_Code + ' - ' + DT.Delivery_Terms AS DeliveryTerms
	  ,	PT.Payment_Code + ' - ' + PT.Payment_Terms AS PaymentTerms
	  ,	RFT.RFQType_Name
	  , BPO.Payment_Terms_Description
	  ,	BPO.Delivery_Terms_Description
      ,	FORMAT(BPO.[Effective_Date],'dd/MM/yyyy') AS Effective_Date
      ,	FORMAT(BPO.[Validity_Date],'dd/MM/yyyy') AS Validity_Date
	  ,	FORMAT(BPO.[RFQ_Date],'dd/MM/yyy') AS RFQ_Date
	  ,	BPO.[RFQ_No]
	  ,	BPO.[Subject]
	  ,	BPO.Expiry_Alert
	  ,	BPO.[Created_By]
	  ,	CASE WHEN ISNULL(BPO.[BPO_One_Time],0) = 1 THEN 'Yes' ELSE 'No' END AS BPO_One_Time
      ,	BPO.[Parent_BPO_Ref]
      ,	BPO.[Reason_BPO_One_Time]
      ,	CASE WHEN ISNULL(BPO.[Is_Distributor_Allowed],0) = 1 THEN 'Yes' ELSE 'No' END AS Is_Distributor_Allowed
	  ,	SCM.[Category_Name]
	  ,	SSM.Contact_Person
	  ,	SSM.Address1
	  ,	SSM.Phone_No 
	  ,	SSM.Email
	  ,	SSM.Sales_Tax_No
	  ,	SSM.NTR_No
	  ,	SSM.User_ID
	  ,	(SELECT Email from SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = BPO.Created_By) AS Prepared_By_Email
	  ,	(SELECT Phone_No from SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = BPO.Created_By) AS Prepared_By_Phone
	  ,	CompanySalesTax = CM.Sales_Tax_No
	  ,	CompanyNTNO = CM.NT_No
	  ,	@dv_Branches AS Properties
	  ,	CASE WHEN  BPO.Is_Active = 0
	         THEN 'CANCELLED'
			 WHEN ISNULL(BPO.Is_Last_Approved,0) = 0 THEN 'APPROVAL IN PROCESS'
			 WHEN ISNULL(BPO.Is_Last_Approved,0) = 1 THEN 'APPROVED' END 
		AS MCSTATUS

		FROM [BLANKET_PURCHASE_ORDER_MASTER] BPO
		
		--INNER JOIN setup_supplier_master SSM ON SSM.Supplier_ID = BPO.Supplier_ID

		INNER JOIN BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = BPO.Supplier_ID

		INNER JOIN SETUP_BRANCH_MASTER BM ON BM.Branch_ID = BPO.Branch_ID

		INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = BPO.OverGroup_Category_ID

		INNER JOIN [SETUP_EMPLOYEE_PERSONAL_MASTER] SEPM ON SEPM.USER_ID =	BPO.Created_By

		INNER JOIN BLANKET_PURCHASE_ORDER_COMPETITIVE_BIDDING CB ON CB.Competitive_Bidding_ID = BPO.Competitive_Bidding_ID

		INNER JOIN BLANKET_PURCHASE_ORDER_DELIVERY_TERMS DT ON DT.Delivery_Terms_ID = BPO.Delivery_Terms_ID

		INNER JOIN BLANKET_PURCHASE_ORDER_PAYMENT_TERMS PT ON PT.Payment_Terms_ID = BPO.CreditTermID

		LEFT JOIN BLANKET_PURCHASE_ORDER_RFQ_TYPE RFT ON RFT.RFQType_ID  = BPO.RFQType_ID

		LEFT JOIN SETUP_COMPANY_MASTER CM ON  CM.Company_ID = @CompanyID

		WHERE 1=1
		AND	BPO.BPO_ID	=	@BPO_ID
	
		SELECT
			ROW_NUMBER() OVER (ORDER BY ISM.Name ASC) AS SNo				
		,	BPOID.[Item_ID]
		,	ISM.Name
		,	BPOID.Quantity
		,	BPOID.Unit_Price
		,	BPOID.Description
		,	BPOID.Total_Price
		,	BPOID.TAT_Days
		,	BPOID.BPO_ID
		FROM [BLANKET_PURCHASE_ORDER_ITEM_DETAIL] BPOID
		INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = BPOID.Item_ID
		WHERE 1=1
		AND BPOID.[BPO_ID] = @BPO_ID
						
		ORDER BY ISM.Name 

		SELECT 
		BPO_ID
	,	Special_Payment_Terms
		FROM BLANKET_PURCHASE_ORDER_SPECIAL_TERMS BPOST
		WHERE 1=1
		AND BPOST.BPO_ID = @BPO_ID	

		SELECT 
		@BPO_ID AS BPO_ID
	,	Terms AS [General_Payment_Terms]
		FROM SETUP_GENERAL_TERMS
		WHERE 1=1
		AND Isactive = 1
		AND Is_Default = 1