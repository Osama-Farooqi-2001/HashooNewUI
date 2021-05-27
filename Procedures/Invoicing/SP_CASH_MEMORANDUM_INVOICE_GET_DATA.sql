IF OBJECTPROPERTY(object_id('SP_CASH_MEMORANDUM_INVOICE_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE [SP_CASH_MEMORANDUM_INVOICE_GET_DATA]
GO
/****** Object:  StoredProcedure [dbo].[SP_CASH_MEMORANDUM_INVOICE_GET_DATA]    Script Date: 7/18/2018 11:17:06 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to for getting invoice data.

MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   002       03-07-2018       MO			  Updated.      
               
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_CASH_MEMORANDUM_INVOICE_GET_DATA]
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
	   CMIM.Ref_No,
	   CMIM.Created_By_ID AS Prepared_By_ID,
	   SEPM.First_Name + '' + ISNULL(NULLIF(SEPM.Middle_Name, '') + ' ', '') + '' + SEPM.Last_Name AS Prepared_EMP_Name,
	   CMIM.Created_Date AS Prepared_Date,
	   CMIM.Modified_By_ID,
	   SEPM2.First_Name + '' + ISNULL(NULLIF(SEPM2.Middle_Name, '') + ' ', '') + '' + SEPM2.Last_Name AS Modified_Emp_Name,
	   CMIM.Modified_Date AS Modified_Date,
	   CMIM.Is_Ative

FROM [Cash_Memorandum_Invoice_Master] CMIM
INNER JOIN setup_supplier_master CP
ON CP.Supplier_ID = CMIM.Supplier_ID
INNER JOIN SETUP_DEPARTMENT_MASTER SDM
ON SDM.Department_ID = CMIM.Deparment_ID
INNER JOIN SETUP_BRANCH_MASTER SBM
ON SBM.Branch_ID = CMIM.Property_ID
INNER JOIN PURCHASE_ORDER_MASTER POM
ON POM.Purchase_Order_ID = CMIM.PO_ID
INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
ON SEPM.User_ID = CMIM.Created_By_ID
INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2
ON SEPM2.User_ID = CMIM.Modified_By_ID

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
INNER JOIN INVENTORY_setup_item_master ISIM
ON ISIM.Item_ID = CMIID.Item_ID

WHERE Cash_Memo_ID = @Cash_Memo_Incoice_ID

SELECT
	   PSAM.User_ID,
	   SEPM.First_Name + '' + ISNULL(NULLIF(SEPM.Middle_Name, '') + ' ', '') + '' + SEPM.Last_Name AS Sent_To,
	   CONVERT(datetime,[Send_Date],103) AS Sent_Date,
	   Sent_Comments

FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER PSAM
INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
ON SEPM.Employee_ID = PSAM.Sent_To

WHERE
	 [Transaction_ID] = @Cash_Memo_Incoice_ID
	 AND [Form_ID] = 321
	 AND ActivityType_ID <> 18
	ORDER By Send_Date