IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_CHANGE_GP_ROUTING_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_CHANGE_GP_ROUTING_GET_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get GP Routing Data.

ZA = Hussain Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-12-2023       HA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SETUP_CHANGE_GP_ROUTING_GET_DATA] 

@Last_Sent_To varchar(50) = null,
@GP_ID varchar(50) = null

AS
BEGIN
;WITH POIDS AS 
(

	SELECT 
	GPM.Transaction_ID AS 'GP_ID'
,	GPM.Gatepass_ID AS 'GPID'
,	GPM.Created_Date AS 'GP_DATE'
,	CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) AS Sent_To
,	psam.Sent_To AS LastSentTo
,	AMRR.Reason_Name
,	AMRR.Reason_ID
,	PSAM.System_Activity_ID

	FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER PSAM
	INNER JOIN Gatepass_Master GPM ON GPM.Gatepass_ID = PSAM.Transaction_ID AND PSAM.Form_ID = 322
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON PSAM.Sent_To = SEPM.Employee_ID
	LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = PSAM.Reason_ID
	WHERE 1=1
	AND GPM.Transaction_ID = CASE WHEN ISNULL(@GP_ID, '') = '' THEN GPM.Transaction_ID ELSE @GP_ID END
       
	AND PSAM.Sent_To = CASE WHEN ISNULL(@Last_Sent_To, '') = '' THEN PSAM.Sent_To ELSE @Last_Sent_To END
	AND PSAM.Sent_To_Type = 'E'
	AND GPM.Is_Active = 1
	AND (GPM.Closed_By_ID is null or GPM.Closed_By_ID='')

)


, SystemActivityIDS AS  (

														SELECT MAX(System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PA PSAM 
														INNER JOIN SALES_TAX_INVOICE_MASTER GPM ON GPM.Sales_Tax_Invoice_ID = PSAM.Transaction_ID
														WHERE GPM.Sales_Tax_Invoice_ID = PSAM.Transaction_ID                                           
                                                              AND Form_ID=322
                                                              AND ActivityType_ID <> 18
														GROUP BY PSAM.Transaction_ID
                                               
						)

	SELECT 
	GP_ID
,	GPID
,	GP_DATE
,	Sent_To
,	LastSentTo
,	Reason_Name
,	Reason_ID
	FROM POIDS PO
	INNER JOIN SystemActivityIDS  SI ON SI.System_Activity_ID = PO.System_Activity_ID
	ORDER BY PO.GP_ID

END




