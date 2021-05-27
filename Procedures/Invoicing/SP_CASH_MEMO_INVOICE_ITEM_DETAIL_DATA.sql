IF OBJECTPROPERTY(object_id('SP_CASH_MEMO_INVOICE_ITEM_DETAIL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE [SP_CASH_MEMO_INVOICE_ITEM_DETAIL_DATA]
GO
/****** Object:  StoredProcedure [dbo].[SP_CASH_MEMO_INVOICE_ITEM_DETAIL_DATA]    Script Date: 7/27/2018 4:54:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for getting item detail data for Cash Memo Invoice.

ZA = Zuhair Ali
MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   002       31-07-2018       MO			  Updated.      
               
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_CASH_MEMO_INVOICE_ITEM_DETAIL_DATA] 

@PO_ID int
AS

SELECT
	  POID.Item_ID,
	  ISIM.Name AS Item_Name,
	  Item_Description AS Description,
	  ISNULL(CMIID.Quantity,0.00) AS Quantity,
	  CASE WHEN ISNULL(CMIID.Quantity,0.00) = 0.00 THEN POID.Quantity
	  ELSE POID.Quantity - CMIID.Quantity END AS PO_Qty, 
	  ISIM.Measurement_Type,
	  POID.Unit_Price AS Unit_Amount,
	  (POID.Quantity * POID.Unit_Price) AS Total_Amount
FROM PURCHASE_ORDER_MASTER POM
INNER JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.Purchase_Order_ID = POM.Purchase_Order_ID
INNER JOIN INVENTORY_setup_item_master ISIM ON ISIM.Item_ID = POID.Item_ID
LEFT OUTER JOIN Cash_Memorandum_Invoice_Master CMIM ON CMIM.PO_ID = POM.Purchase_Order_ID
LEFT OUTER JOIN Cash_Memorandum_Invoice_Item_Detail CMIID ON CMIID.Cash_Memo_ID = CMIM.Cash_Memo_ID AND CMIID.Item_ID = POID.Item_ID
where 1 = 1
	  AND POM.Purchase_Order_ID = @PO_ID
	  AND POM.Status_ID = 1
	  AND ISNULL(CMIID.Quantity,0.00) < POID.Quantity