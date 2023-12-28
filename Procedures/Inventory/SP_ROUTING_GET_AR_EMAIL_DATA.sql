IF OBJECTPROPERTY(OBJECT_ID('SP_ROUTING_GET_AR_EMAIL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_ROUTING_GET_AR_EMAIL_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get AR email Routing Data.

Hussain Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   00       26-12-2023       HA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_ROUTING_GET_AR_EMAIL_DATA] 
@TransactionID varchar(20)
AS
BEGIN

select 
	  AOM.Transaction_ID as 'AR_ID',
	  isnull(SCM.Category_Name,'') AS OverGroup,
	  AOM.Prepared_Date as 'AR_DATE',
	  CONVERT(VARCHAR(50),SEPM2.Employee_ID) AS Prepared_By,
	  sepm.First_Name + '' + ISNULL(sepm.Middle_Name,'') + '' + sepm.Last_Name AS Sent_To , 
	  psam.Sent_To AS LastSentTo
from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER psam
INNER JOIN Article_Opening_Master  AOM on AOM.Article_Request_ID = psam.Transaction_ID and psam.Form_ID=335
INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = PSAM.Sent_To
INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.Employee_ID = AOM.Prepared_By
Left JOIN ARTICLE_OPENING_DETAIL AOD ON AOD.Article_Request_ID = AOM.Article_Request_ID
Left JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = AOD.Over_Group_ID	
where 

AOM.Transaction_ID = @TransactionID
       
AND psam.System_Activity_ID = (
                                                       SELECT Max(System_Activity_ID) 
                                                       FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER
                                                       where AOM.Article_Request_ID = Transaction_ID                                           
                                                              AND Form_ID=335
                                                              And ActivityType_ID <> 18
                                                       GROUP BY Transaction_ID
                                                )
and AOM.IsActive = 1
and AOM.Transaction_ID not in (
                                        select POSD.Source_Transaction_ID from PURCHASE_ORDER_SOURCE_DETAIL POSD
                                         inner join PURCHASE_ORDER_MASTER POM
                                         on POM.Purchase_Order_ID = POSD.Purchase_Order_ID
										 AND POM.Status_ID <> 3
)

order by AOM.Transaction_ID


END