IF OBJECTPROPERTY(OBJECT_ID('SP_ROUTING_GET_MC_EMAIL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_ROUTING_GET_MC_EMAIL_DATA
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

CREATE PROCEDURE [dbo].[SP_ROUTING_GET_MC_EMAIL_DATA] 
@TransactionID varchar(20)
AS
BEGIN

select 
	  BPO.Transaction_ID as 'MC_ID',
	  SBM.Branch_Name as Property,
	  SSM.Supplier_Name AS SupplierName,
	  BPO.Subject AS Subject,
	  BPO.Created_Date as 'MC_DATE',
	  CONVERT(VARCHAR(50),SEPM2.Employee_ID) AS Prepared_By,
	  sepm.First_Name + '' + ISNULL(sepm.Middle_Name,'') + '' + sepm.Last_Name AS Sent_To , 
	  psam.Sent_To AS LastSentTo
from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO psam
INNER JOIN BLANKET_PURCHASE_ORDER_MASTER  BPO on BPO.BPO_ID = psam.Transaction_ID and psam.Form_ID=390
INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = PSAM.Sent_To
INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.User_ID = BPO.Created_By
LEFT JOIN SETUP_BRANCH_MASTER SBM	ON	SBM.Branch_ID= BPO.Branch_ID
LEFT JOIN setup_supplier_master SSM	ON	SSM.Supplier_ID= BPO.Supplier_ID		
where 

BPO.Transaction_ID = @TransactionID
       
AND psam.System_Activity_ID = (
                                                       SELECT Max(System_Activity_ID) 
                                                       FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO                                                            
                                                       where BPO.BPO_ID = Transaction_ID                                           
                                                              AND Form_ID=390
                                                              And ActivityType_ID <> 18
                                                       GROUP BY Transaction_ID
                                                )
and BPO.Is_Active = 1
and BPO.Transaction_ID not in (
                                        select POSD.Source_Transaction_ID from PURCHASE_ORDER_SOURCE_DETAIL POSD
                                         inner join PURCHASE_ORDER_MASTER POM
                                         on POM.Purchase_Order_ID = POSD.Purchase_Order_ID
										 AND POM.Status_ID <> 3
)

order by BPO.Transaction_ID


END