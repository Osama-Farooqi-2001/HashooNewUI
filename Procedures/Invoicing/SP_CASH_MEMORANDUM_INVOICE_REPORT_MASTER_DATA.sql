IF OBJECTPROPERTY(object_id('SP_CASH_MEMORANDUM_INVOICE_REPORT_MASTER_DATA'), N'IsProcedure') = 1
DROP PROCEDURE [SP_CASH_MEMORANDUM_INVOICE_REPORT_MASTER_DATA]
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
CREATE PROCEDURE [dbo].[SP_CASH_MEMORANDUM_INVOICE_REPORT_MASTER_DATA]
(	
	@Cash_Memo_Incoice_ID bigint
)
AS	

SELECT 
	   Cash_Memo_ID,
	   Cash_Memo_Date,
	   CMIM.Transaction_ID,
	   CP.Supplier_ID,
	   CP.Supplier_Name,
	   SDM.Department_ID,
	   SDM.Name AS Department_Name,
	   SBM.Branch_ID AS Property_ID,
	   SBM.Branch_Name AS Property,
	   POM.Transaction_ID AS Purchase_Order_ID,
	   CMIM.PO_ID,
	   CMIM.Ref_No

FROM [Cash_Memorandum_Invoice_Master] CMIM
INNER JOIN setup_supplier_master CP
ON CP.Supplier_ID = CMIM.Supplier_ID
INNER JOIN SETUP_DEPARTMENT_MASTER SDM
ON SDM.Department_ID = CMIM.Deparment_ID
INNER JOIN SETUP_BRANCH_MASTER SBM
ON SBM.Branch_ID = CMIM.Property_ID
INNER JOIN PURCHASE_ORDER_MASTER POM
ON POM.Purchase_Order_ID = CMIM.PO_ID

WHERE
	 1 = 1
	 AND Cash_Memo_ID = @Cash_Memo_Incoice_ID
	 AND Is_Ative = 1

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