IF OBJECTPROPERTY(object_id('SP_CASH_MEMO_INVOICE_PO_DATA'), N'IsProcedure') = 1
DROP PROCEDURE [SP_CASH_MEMO_INVOICE_PO_DATA]
GO
/****** Object:  StoredProcedure [dbo].[SP_CASH_MEMO_INVOICE_MASTER_STARTUP_DATA]    Script Date: 7/27/2018 4:54:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for getting PO webmethod data for Cash Memo Invoice.

ZA = Zuhair Ali
MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   002       27-07-2018       MO			  Updated.      
               
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_CASH_MEMO_INVOICE_PO_DATA] 

@Supplier_ID int
AS

WITH AllRetriveQuantity AS (
							SELECT POI.Item_ID,poi.Purchase_Order_ID,SUM(CMIID.Quantity) as Cash_Memo_Qty,POI.Quantity as POQty
							FROM Cash_Memorandum_Invoice_Master smim
							INNER JOIN  Cash_Memorandum_Invoice_Item_Detail CMIID on smim.Cash_Memo_ID = CMIID.Cash_Memo_ID
							INNER JOIN PURCHASE_ORDER_ITEM_DETAIL POI ON CMIID.Item_ID = POI.Item_ID and smim.PO_ID = POI.Purchase_Order_ID
							WHERE 1=1
						
							GROUP BY POI.Item_ID, poi.Purchase_Order_ID,POI.Quantity
							HAVING SUM(CMIID.Quantity) = POI.Quantity
						   )
						    
SELECT POM.Purchase_Order_ID,POM.Transaction_ID FROM PURCHASE_ORDER_MASTER POM
LEFT OUTER JOIN Cash_Memorandum_Invoice_Master CMIM
ON CMIM.PO_ID = POM.Purchase_Order_ID
LEFT OUTER JOIN Cash_Memorandum_Invoice_Item_Detail CMIID
ON CMIID.Cash_Memo_ID = CMIM.Cash_Memo_ID
INNER JOIN PURCHASE_ORDER_ITEM_DETAIL POID
ON POID.Purchase_Order_ID = POM.Purchase_Order_ID
WHERE 1 = 1
	  AND POM.Supplier_ID = @Supplier_ID
	  AND Status_ID = 1
	  AND Total_Amount <= 5000
	  AND POID.Purchase_Order_ID not in (select Purchase_Order_ID from AllRetriveQuantity)