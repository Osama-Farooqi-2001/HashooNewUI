IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_CHANGE_PO_ROUTING_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_CHANGE_PO_ROUTING_GET_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get PO Routing Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-03-2018       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SETUP_CHANGE_PO_ROUTING_GET_DATA] 

@Last_Sent_To varchar(50) = null,
@PR_ID varchar(50) = null

AS
BEGIN
;WITH POIDS AS 
(

	SELECT 
	pom.Transaction_ID AS 'PO_ID'
,	pom.Purchase_Order_ID AS 'POID'
,	pom.Transaction_Date AS 'PO_DATE'
,	CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) AS Sent_To
,	psam.Sent_To AS LastSentTo
,	AMRR.Reason_Name
,	AMRR.Reason_ID
,	PSAM.System_Activity_ID

	FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO PSAM
	INNER JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = PSAM.Transaction_ID AND PSAM.Form_ID = 82
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON PSAM.Sent_To = SEPM.Employee_ID
	LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = PSAM.Reason_ID
	WHERE 1=1
	AND POM.Transaction_ID = CASE WHEN ISNULL(@PR_ID, '') = '' THEN POM.Transaction_ID ELSE @PR_ID END
       
	AND PSAM.Sent_To = CASE WHEN ISNULL(@Last_Sent_To, '') = '' THEN PSAM.Sent_To ELSE @Last_Sent_To END
	AND PSAM.Sent_To_Type = 'E'
	AND POM.Status_ID = 1
	AND ISNULL(POM.Is_Closed,0) = 0

)


, SystemActivityIDS AS  (

														SELECT MAX(System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO PSAM 
														INNER JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = PSAM.Transaction_ID
														WHERE POM.Purchase_Order_ID = PSAM.Transaction_ID                                           
                                                              AND Form_ID=82
                                                              AND ActivityType_ID <> 18
														GROUP BY PSAM.Transaction_ID
                                               
						)

--and pom.Transaction_ID not in (
--                                         select POSD.Source_Transaction_ID from PURCHASE_ORDER_SOURCE_DETAIL POSD
--                                         inner join PURCHASE_ORDER_MASTER POM
--                                         on POM.Purchase_Order_ID = POSD.Purchase_Order_ID
--)

	SELECT 
	PO_ID
,	POID
,	PO_DATE
,	Sent_To
,	LastSentTo
,	Reason_Name
,	Reason_ID
	FROM POIDS PO
	INNER JOIN SystemActivityIDS  SI ON SI.System_Activity_ID = PO.System_Activity_ID
	ORDER BY PO.PO_ID

END