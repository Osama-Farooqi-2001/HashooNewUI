IF OBJECTPROPERTY(OBJECT_ID('SP_ROUTING_GET_SUP_EMAIL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_ROUTING_GET_SUP_EMAIL_DATA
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

CREATE PROCEDURE [dbo].[SP_ROUTING_GET_SUP_EMAIL_DATA] 
@TransactionID varchar(20)
AS
BEGIN

select 
	  SSM.Transaction_ID as 'SUP_ID',
	  SBM.Branch_Name as Property,
	  SSM.Supplier_Name AS SupplierName,
	  psam.Sent_Comments AS SendingReason,
	  SSM.Make_Date as 'SUP_DATE',
	  CONVERT(VARCHAR(50),SEPM2.Employee_ID) AS Prepared_By,
	  sepm.First_Name + '' + ISNULL(sepm.Middle_Name,'') + '' + sepm.Last_Name AS Sent_To , 
	  psam.Sent_To AS LastSentTo
from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST psam
INNER JOIN Supplier_Request_Master  SSM on SSM.Supplier_Request_Master_ID = psam.Transaction_ID and psam.Form_ID=25
INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = PSAM.Sent_To
INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.User_ID = SSM.Make_ID
LEFT JOIN SETUP_BRANCH_MASTER SBM	ON	SBM.Branch_ID= SSM.Property_ID	
where 

SSM.Transaction_ID = @TransactionID
       
AND psam.System_Activity_ID = (
                                                       SELECT Max(System_Activity_ID) 
                                                       FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST                                                            
                                                       where SSM.Supplier_Request_Master_ID = Transaction_ID                                           
                                                              AND Form_ID=25
                                                              And ActivityType_ID <> 18
                                                       GROUP BY Transaction_ID
                                                )
and SSM.IsActive = 1
and isnull(SSM.Is_Last_Approval,0)=0
and isnull(SSM.IsSupplierApproved,0)=0

order by SSM.Transaction_ID


END