IF OBJECTPROPERTY(OBJECT_ID('SETUP_VALIDATE_OVER_RECEIVING'), N'IsProcedure') = 1
DROP PROCEDURE SETUP_VALIDATE_OVER_RECEIVING
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- For created category master data
Nj = Muhammad Nadman

<ChangeLog>
Change No:   Date:          Author: Description:                          
_________    ___________    _______ _____________________________________
  001       12-02-2020       NJ  Created.
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SETUP_VALIDATE_OVER_RECEIVING]--1,1 
(	@PO_Transaction_ID AS Varchar(255)

	,@Branchid AS BIGINT
	,@ReceiptDetail RECEIPT_DETAIL readonly
) 
AS 
  BEGIN 
  Declare @POID nvarchar(255)

  Select @POID=  Transaction_ID
  from PURCHASE_ORDER_MASTER
  where Purchase_Order_ID = @PO_Transaction_ID
     ;WITH GetPreRecQuantity as (SELECT   SUM(ISNULL((RD.Quantity),0))  as Quantity,POid.Quantity POQty,rd.Item_ID,POM.Transaction_ID,POID.PO_Item_Detail_ID
	 ,(POID.Quantity + SUM(ISNULL(id.Quantity,0))) - (SUM(ISNULL((RD.Quantity),0)) + ISNULL(d.iReceived_Qty,0)) diff
	-- ,POid.Quantity + SUM(ISNULL((id.Quantity),0))) - SUM(ISNULL((RD.Quantity),0)) -  SUM(ISNULL((d.iReceived_Qty),0)  diff
									FROM  dbo.RECEIPT_DETAIL RD
									 INNER JOIN RECEIPT_MASTER rm ON rm.Receipt_Master_ID = rd.Receipt_Master_ID and rm.Is_Active = 1
									INNER JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.PO_Item_Detail_ID = Rd.PO_Item_Detail_ID
									INNER JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = poid.Purchase_Order_ID
									INNER JOIN @ReceiptDetail d on d.PO_item_Detail_ID= poid.PO_Item_Detail_ID 
									LEFT Join issue_master im on im.receipt_transaction_id = rm.transaction_id
									LEFT JOIN issue_detail id on id.transaction_id = im.transaction_id and id.item_id = rd.item_id
									
									WHERE  1=1
									AND POM.Purchase_Order_ID = @PO_Transaction_ID
									and rm.is_active= 1
									and rm.Branch_ID= @Branchid

									group by rd.Item_ID,POM.Transaction_ID,POID.PO_Item_Detail_ID,POid.Quantity,d.iReceived_Qty)

									select Quantity ReceivingQty,POQty PurchaseOrderQuantity,Item_ID , Transaction_ID,POQty - Quantity as Diff
									from GetPreRecQuantity
								where diff < 0
									GROUP BY Quantity,POQty,Item_ID,Transaction_ID
									 
  END 