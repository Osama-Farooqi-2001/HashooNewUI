IF OBJECTPROPERTY(OBJECT_ID('SP_ROUTING_GET_IR_EMAIL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_ROUTING_GET_IR_EMAIL_DATA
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

CREATE PROCEDURE [dbo].[SP_ROUTING_GET_IR_EMAIL_DATA] 
@TransactionID varchar(20)
AS
BEGIN

select 
	  mrrm.Transaction_ID as 'IR_ID',
	  mrrm.Comments As Subject,
	  (SELECT Branch_Name FROM SETUP_BRANCH_MASTER SBM WHERE mrrm.Property_ID = Branch_ID AND SBM.IsActive = 1) AS Branch,
	  mrrm.Property_ID AS Branch_ID,
	  (SELECT Name FROM SETUP_DEPARTMENT_MASTER SDM WHERE mrrm.Requested_By_Department = Department_ID AND SDM.IsActive = 1) AS Department,
	  mrrm.Requested_By_Department AS Department_ID,
	  mrrm.Make_Date AS Request_Date,
	  mrrm.Material_Required_Date as Required_Date,
	  mrrm.Required_For_Type as Required_Type,
	  CASE WHEN mrrm.Required_For_Type = 'D' THEN (SDM.Name)
		WHEN mrrm.Required_For_Type = 'S' THEN (Supplier_Name)
		WHEN mrrm.Required_For_Type = 'E'  THEN (SEPM2.First_Name + ' ' + SEPM2.Last_Name) END  as Required_For,
	  SWM.Warehouse_Name AS Store,
	  mrrm.MRR_Date as 'IR_DATE',
	  CONVERT(VARCHAR(50),SEPM3.Employee_ID) AS Prepared_By,
	  sepm.First_Name + '' + ISNULL(sepm.Middle_Name,'') + '' + sepm.Last_Name AS Sent_To , 
	  psam.Sent_To AS LastSentTo
from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR psam
inner join mrr_master mrrm on mrrm.Issue_Request_ID = psam.Transaction_ID
INNER JOIN setup_warehouse_master SWM ON SWM.Warehouse_ID = mrrm.Store_ID
INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = PSAM.Sent_To
LEFT OUTER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.Employee_ID = mrrm.Required_For_ID
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM3 ON SEPM3.User_ID = mrrm.Make_ID
LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = mrrm.Required_For_ID
LEFT OUTER JOIN	setup_supplier_master SSM ON SSM.Supplier_ID = mrrm.Required_For_ID
where 

mrrm.Transaction_ID = @TransactionID
       
AND psam.System_Activity_ID = (
                                                       SELECT Max(System_Activity_ID) 
                                                       FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR                                                               
                                                       where mrrm.Issue_Request_ID = Transaction_ID                                           
                                                              AND Form_ID=159
                                                              And ActivityType_ID <> 18
                                                       GROUP BY Transaction_ID
                                                )
and mrrm.IsActive = 1
and mrrm.Transaction_ID not in (
                                        select POSD.Source_Transaction_ID from PURCHASE_ORDER_SOURCE_DETAIL POSD
                                         inner join PURCHASE_ORDER_MASTER POM
                                         on POM.Purchase_Order_ID = POSD.Purchase_Order_ID
										 AND POM.Status_ID <> 3
)

order by mrrm.Transaction_ID


END