IF OBJECTPROPERTY(OBJECT_ID('SP_BLANKET_PURCHASE_ORDER_PARENT_REF_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_BLANKET_PURCHASE_ORDER_PARENT_REF_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create Procedure to Blanket Purchase Order BPO Parent Reference Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       13-07-2021       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BLANKET_PURCHASE_ORDER_PARENT_REF_DATA]

	@BPORefID				NVARCHAR(30)
,	@UserEmployee_ID		INT

AS

	DECLARE @Supplier_ID INT = (SELECT Supplier_ID FROM BLANKET_PURCHASE_ORDER_MASTER WHERE 1=1 AND BPO_ID = @BPORefID)
	,			@SumGrandTotal DECIMAL(18,2) = (SELECT SUM(Quantity * Unit_Price) FROM BLANKET_PURCHASE_ORDER_ITEM_DETAIL WHERE BPO_ID = @BPORefID)
	,			@CountItems INT = (SELECT COUNT(Item_ID) FROM BLANKET_PURCHASE_ORDER_ITEM_DETAIL WHERE BPO_ID = @BPORefID)
	--,		@Distributor_Allowed INT = (SELECT ISNULL(Is_Distributor_Allowed,0) FROM BLANKET_PURCHASE_ORDER_MASTER WHERE 1=1 AND BPO_ID = @BPORefID)	

BEGIN

		SELECT 
		ROW_NUMBER() OVER(ORDER BY ISM.Name ASC) AS SNO
	,	0 AS BPO_Detail_ID
	,	ISM.Item_ID
	,	ISM.Name AS [Item_Name]
	,	ISM.Measurement_Type AS [Measurement_Type]
	,	ISM.[Description] AS [Description]
	,	ET.Expenditure_Type_Name AS [Expenditure_Type]
	,	CASE WHEN ISM.Is_Store_Item = 1 THEN 'Stock' ELSE 'Non-Stock' END AS [Stock_Item]
	,	CASE WHEN ISM.IsPerishable = 1 THEN 'Yes' ELSE 'No' END AS [Is_Perishable]
	,	CASE WHEN ISM.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END AS [Is_Serialized]
	,	ISNULL(BPOID.Quantity,0.00) AS Quantity
	,	ISNULL(BPOID.Unit_Price,0.00) AS Unit_Price
	,	CAST(ISNULL(BPOID.Quantity,0.00) * ISNULL(BPOID.Unit_Price,0.00) AS DECIMAL(18,2)) AS Total_Price
	,	ISNULL(BPOID.TAT_Days,0.00) AS TAT_Days
	,	CASE WHEN BPOID.Is_Active = 1 THEN 'Yes' ELSE 'No' END Is_Active
	,	@SumGrandTotal AS GrandTotal
	,	'' AS Flag
	,	@CountItems AS ItemsCount
		
		FROM BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOID
		INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = BPOID.Item_ID
		INNER JOIN SETUP_EXPENDITURE_TYPE ET ON ET.Expenditure_Type_ID = ISM.Expenditure_Type_ID
		WHERE 1=1
		AND BPOID.BPO_ID = @BPORefID
	--	GROUP BY
	--	ISM.Item_ID
	--,	ISM.Name
	--,	ISM.Description
	--,	ISM.Measurement_Type
	--,	ET.Expenditure_Type_Name
	--,	ISM.Is_Store_Item
	--,	ISM.IsPerishable
	--,	ISM.Is_Serialized
	--,	BPOID.Quantity
	--,	BPOID.Unit_Price
	--,	BPOID.Quantity
	--,	BPOID.TAT_Days
	--,	BPOID.Is_Active
		
		SELECT 
		OverGroup_Category_ID
	,	ISNULL(Is_Distributor_Allowed,0) AS Is_Distributor_Allowed
		FROM BLANKET_PURCHASE_ORDER_MASTER
		WHERE 1=1
		AND BPO_ID = @BPORefID

		SELECT 
		SSM.Supplier_ID
	,	SSM.Supplier_Name
		FROM setup_supplier_master SSM		
		WHERE 1=1
		AND SSM.Supplier_ID NOT IN (SELECT Supplier_ID FROM BLANKET_PURCHASE_ORDER_MASTER WHERE BPO_ID = @BPORefID)
		ORDER BY SSM.Supplier_Name

		SELECT 
		Supplier_ID
		FROM BLANKET_PURCHASE_ORDER_MASTER
		WHERE 1=1
		AND BPO_ID = @BPORefID

		SELECT 
		SDM.Distributor_ID
	,	SSM.Supplier_Name
		FROM setup_supplier_master SSM
		INNER JOIN SUPPLIER_DISTRIBUTOR_MAPPING SDM ON SSM.Supplier_ID = SDM.Distributor_ID
		WHERE 1=1
		AND SDM.Supplier_ID = @Supplier_ID

		SELECT 
		CONVERT(DATE,Validity_Date) AS Validity_Date
	,	CONVERT(DATE,Effective_Date) AS Effective_Date
	,	CreditTermID
	,	Competitive_Bidding_ID
	,	Delivery_Terms_ID
	,	Delivery_Terms_Description
	,	Payment_Terms_Description
	,	Expiry_Alert
	,	RFQ_No		
	,	CONVERT(DATE,RFQ_Date) AS RFQ_Date
	,	CASE WHEN RFQType_ID = 0 THEN -1 ELSE RFQType_ID END AS RFQType_ID
		FROM BLANKET_PURCHASE_ORDER_MASTER
		WHERE 1=1
		AND BPO_ID = @BPORefID

		SELECT
		1 AS BPO_Special_Terms_Detail_ID
	,	Special_Payment_Terms
	,	1 AS Checked
	,	1 AS tEnabled
		FROM BLANKET_PURCHASE_ORDER_SPECIAL_TERMS
		WHERE 1=1
		AND BPO_ID = @BPORefID		

		SELECT 
		BPO_ID				=		SCM.BPO_ID,
		Property_ID			=		SBM.Branch_ID,
		IsActive			=		(CASE WHEN SCM.Is_Active = 1 THEN 'Yes' ELSE 'No' END),
		Branch_Name			=		sbm.Branch_Name,
		Flag				=		1
		FROM BLANKET_PURCHASE_ORDER_BRANCH_MAPPING SCM
		INNER JOIN SETUP_BRANCH_MASTER SBM ON sbm.Branch_ID = SCM.Property_ID
		WHERE 1=1		
		AND SBM.IsActive = 1
		AND SBM.Branch_ID = @UserEmployee_ID
		AND SCM.BPO_ID = @BPORefID
		ORDER BY Branch_Name

		SELECT 
		Payment_Terms_ID
	,	Payment_Code + ' - ' + Payment_Terms AS Payment_Terms
		FROM BLANKET_PURCHASE_ORDER_PAYMENT_TERMS
		WHERE 1=1
		AND Is_Active = 1
		AND Payment_Terms_ID <> 4
		ORDER BY Payment_Terms

END