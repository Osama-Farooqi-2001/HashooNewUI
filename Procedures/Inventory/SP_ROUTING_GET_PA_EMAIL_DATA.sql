IF OBJECTPROPERTY(OBJECT_ID('SP_ROUTING_GET_PA_EMAIL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_ROUTING_GET_PA_EMAIL_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get IR email Routing Data.

Hussain Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   00       26-12-2023       HA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_ROUTING_GET_PA_EMAIL_DATA] 
@TransactionID varchar(20)
AS
BEGIN

select 
	  STIM.Transaction_ID as 'PA_ID',
	  SSM.Supplier_Name as Supplier,
	  RM.Transaction_ID As RNTransactionId,
	  STISD1.Source_Ref_ID As POTransactionID,
	  STIM.Total_Sale_Amount as NetPayableValue,
	  STIM.Prepared_Date as 'PA_DATE',
	  CONVERT(VARCHAR(50),SEPM2.Employee_ID) AS Prepared_By,
	  sepm.First_Name + '' + ISNULL(sepm.Middle_Name,'') + '' + sepm.Last_Name AS Sent_To , 
	  psam.Sent_To AS LastSentTo
from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PA psam
INNER JOIN SALES_TAX_INVOICE_MASTER  STIM on STIM.Sales_Tax_Invoice_ID = psam.Transaction_ID
INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = PSAM.Sent_To
INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.User_ID = STIM.Prepared_By_ID
INNER JOIN SALES_TAX_INVOICE_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = STIM.Customer_ID AND SSM.Sales_Tax_Invoice_Id = STIM.Sales_Tax_Invoice_ID
INNER JOIN SALES_TAX_INVOICE_SOURCE_DETAIL STISD1 on STISD1.Sales_Tax_Invoice_ID = STIM.Sales_Tax_Invoice_ID
INNER JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = STISD1.Receipt_ID
where 

STIM.Transaction_ID = @TransactionID
       
AND psam.System_Activity_ID = (
                                                       SELECT Max(System_Activity_ID) 
                                                       FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PA                                                               
                                                       where STIM.Sales_Tax_Invoice_ID = Transaction_ID                                           
                                                              AND Form_ID=116
                                                              And ActivityType_ID <> 18
                                                       GROUP BY Transaction_ID
                                                )
and STIM.Status_ID = 1
and STIM.Transaction_ID not in (
                                        select POSD.Source_Transaction_ID from PURCHASE_ORDER_SOURCE_DETAIL POSD
                                         inner join PURCHASE_ORDER_MASTER POM
                                         on POM.Purchase_Order_ID = POSD.Purchase_Order_ID
										 AND POM.Status_ID <> 3
)

order by STIM.Transaction_ID


END