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
select pom.Transaction_ID as 'PO_ID', pom.Purchase_Order_ID 'POID', pom.Transaction_Date as 'PO_DATE',sepm.First_Name + '' + ISNULL(sepm.Middle_Name,'') + '' + sepm.Last_Name AS Sent_To, psam.Sent_To AS LastSentTo, AMRR.Reason_Name
from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO psam
inner join PURCHASE_ORDER_MASTER pom on pom.Purchase_Order_ID = psam.Transaction_ID AND psam.Form_ID = 82
inner join SETUP_EMPLOYEE_PERSONAL_MASTER sepm on psam.Sent_To = sepm.Employee_ID
LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = psam.Reason_ID
where 1=1
AND pom.Transaction_ID = CASE WHEN ISNULL(@PR_ID, '') = '' then pom.Transaction_ID else @PR_ID end
       
AND psam.Sent_To = CASE WHEN ISNULL(@Last_Sent_To, '') = '' then psam.Sent_To else @Last_Sent_To end

--pom.Transaction_ID = @PR_ID
       
--AND psam.Sent_To = @Last_Sent_To

AND psam.System_Activity_ID = (
                                                       SELECT Max(System_Activity_ID) 
                                                       FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO                                                               
                                                       where pom.Purchase_Order_ID = Transaction_ID                                           
                                                              AND Form_ID=82
                                                              And ActivityType_ID <> 18
                                                       GROUP BY Transaction_ID
                                                )
and pom.Status_ID = 1
AND ISNULL(POM.Is_Closed,0) = 0
--and pom.Transaction_ID not in (
--                                         select POSD.Source_Transaction_ID from PURCHASE_ORDER_SOURCE_DETAIL POSD
--                                         inner join PURCHASE_ORDER_MASTER POM
--                                         on POM.Purchase_Order_ID = POSD.Purchase_Order_ID
--)

order by pom.Transaction_ID
END