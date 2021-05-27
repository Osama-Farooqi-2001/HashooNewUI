IF OBJECTPROPERTY(object_id('SP_PURCHASE_ORDER_PAYMENT_TERMS_GET_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_PURCHASE_ORDER_PAYMENT_TERMS_GET_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE  SP_PURCHASE_ORDER_PAYMENT_TERMS_GET_REPORT
	@Transaction_ID Varchar(20)
AS
DECLARE @Purchase_Order_ID as bigint
SELECT @Purchase_Order_ID = Purchase_Order_ID FROM Purchase_Order_MasterWhere Transaction_ID=@Transaction_ID
BEGIN
	SELECT
	
		@Transaction_ID as Transaction_ID,
		CAST(ROW_NUMBER() OVER (ORDER BY POPTD.Po_Term_Detail_ID ASC) AS VARCHAR) + '. ' + POPTD.[Description] AS Description,
		POPTD.[Purchase_Order_ID],
		POPTD.[Po_Term_Detail_ID]
	   
FROM SETUP_MAPPING_PO_TERMS_DETAIL POPTD
    	 
WHERE
 	  POPTD.Purchase_Order_ID= @Purchase_Order_ID
ORDER By POPTD.Po_Term_Detail_ID
END
GO
