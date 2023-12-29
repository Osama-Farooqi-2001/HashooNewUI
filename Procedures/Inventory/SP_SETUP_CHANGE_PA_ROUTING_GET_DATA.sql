IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_CHANGE_PA_ROUTING_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_CHANGE_PA_ROUTING_GET_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get PA Routing Data.

ZA = Hussain Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-12-2023       HA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SETUP_CHANGE_PA_ROUTING_GET_DATA] 

@Last_Sent_To varchar(50) = null,
@PA_ID varchar(50) = null

AS
BEGIN
;WITH POIDS AS 
(

	SELECT 
	STIM.Transaction_ID AS 'PA_ID'
,	STIM.Sales_Tax_Invoice_ID AS 'PAID'
,	SSM.Supplier_Name as Supplier,
	  RM.Transaction_ID As RNTransactionId,
	  STISD1.Source_Ref_ID As POTransactionID,
	  STIM.Total_Sale_Amount as NetPayableValue,
	  STIM.Prepared_Date as 'PA_DATE',
	  CONVERT(VARCHAR(50),SEPM2.Employee_ID) AS Prepared_By
,	CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) AS Sent_To
,	psam.Sent_To AS LastSentTo
,	AMRR.Reason_Name
,	AMRR.Reason_ID
,	PSAM.System_Activity_ID

	FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PA PSAM
	INNER JOIN SALES_TAX_INVOICE_MASTER STIM ON STIM.Sales_Tax_Invoice_ID = PSAM.Transaction_ID AND PSAM.Form_ID = 116
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON PSAM.Sent_To = SEPM.Employee_ID
	LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = PSAM.Reason_ID
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.User_ID = STIM.Prepared_By_ID
	INNER JOIN SALES_TAX_INVOICE_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = STIM.Customer_ID AND SSM.Sales_Tax_Invoice_Id = STIM.Sales_Tax_Invoice_ID
	INNER JOIN SALES_TAX_INVOICE_SOURCE_DETAIL STISD1 on STISD1.Sales_Tax_Invoice_ID = STIM.Sales_Tax_Invoice_ID
	INNER JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = STISD1.Receipt_ID
	WHERE 1=1
	AND STIM.Transaction_ID = CASE WHEN ISNULL(@PA_ID, '') = '' THEN STIM.Transaction_ID ELSE @PA_ID END
       
	AND PSAM.Sent_To = CASE WHEN ISNULL(@Last_Sent_To, '') = '' THEN PSAM.Sent_To ELSE @Last_Sent_To END
	AND PSAM.Sent_To_Type = 'E'
	AND STIM.Status_ID = 1
	AND (STIM.Closed_By_ID is null or STIM.Closed_By_ID='')

)


, SystemActivityIDS AS  (

														SELECT MAX(System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PA PSAM 
														INNER JOIN SALES_TAX_INVOICE_MASTER STIM ON STIM.Sales_Tax_Invoice_ID = PSAM.Transaction_ID
														WHERE STIM.Sales_Tax_Invoice_ID = PSAM.Transaction_ID                                           
                                                              AND Form_ID=116
                                                              AND ActivityType_ID <> 18
														GROUP BY PSAM.Transaction_ID
                                               
						)

	SELECT 
	PO.*
	FROM POIDS PO
	INNER JOIN SystemActivityIDS  SI ON SI.System_Activity_ID = PO.System_Activity_ID
	ORDER BY PO.PA_ID

END




