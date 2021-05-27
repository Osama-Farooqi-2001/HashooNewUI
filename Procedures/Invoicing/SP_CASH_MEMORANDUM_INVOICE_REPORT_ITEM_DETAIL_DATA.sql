IF OBJECTPROPERTY(object_id('SP_CASH_MEMORANDUM_INVOICE_REPORT_ITEM_DETAIL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE [SP_CASH_MEMORANDUM_INVOICE_REPORT_ITEM_DETAIL_DATA]
GO
/****** Object:  StoredProcedure [dbo].[SP_CASH_MEMORANDUM_INVOICE_REPORT_MASTER_DATA]    Script Date: 7/18/2018 11:17:06 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to for getting cash meorandum report master data.

MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       07-07-2018       MO			  Created.      
               
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_CASH_MEMORANDUM_INVOICE_REPORT_ITEM_DETAIL_DATA]
(	
	@Cash_Memo_Incoice_ID bigint
)
AS	

BEGIN
SELECT
	   CMIID.Cash_Memo_Item_Detail_ID,
	   CMIID.Item_ID,
	   ISIM.Name AS Item_Name,
	   CMIID.Description,
	   CMIID.Quantity,
	   ISIM.Measurement_Type,
	   CMIID.Unit_Price AS Unit_Amount,
	   (CMIID.Quantity * CMIID.Unit_Price) AS Total_Amount

FROM Cash_Memorandum_Invoice_Item_Detail CMIID
INNER JOIN INVENTORY_setup_item_master ISIM ON ISIM.Item_ID = CMIID.Item_ID

WHERE Cash_Memo_ID = @Cash_Memo_Incoice_ID

END