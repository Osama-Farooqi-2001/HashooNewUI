IF OBJECTPROPERTY(OBJECT_ID('SP_ROUTING_GET_GP_EMAIL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_ROUTING_GET_GP_EMAIL_DATA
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

CREATE PROCEDURE [dbo].[SP_ROUTING_GET_GP_EMAIL_DATA] 
@TransactionID varchar(20)
AS
BEGIN

select 
	  GPM.Transaction_ID as 'GP_ID',
	  SBM.Branch_Name as Property,
	  SDM.Name AS Department,
	  CASE 
		WHEN GPM.Issue_Type = 'S' THEN (SSM.Supplier_Name)														 
		WHEN GPM.Issue_Type = 'B'  THEN (SBM2.Branch_Name)
		WHEN GPM.Issue_Type = 'O'  THEN (sgodm.Gatepass_Other_Detail)
	  END AS IssueTo,
	  AMRR.Reason_Name as Reason,
	  GPM.Expected_Return_Date as ExpectedReturndate,
	  GPM.Actual_Return_Date as ActualReturnDate,
	  GPM.Created_Date as 'GP_DATE',
	  CONVERT(VARCHAR(50),SEPM2.Employee_ID) AS Prepared_By,
	  sepm.First_Name + '' + ISNULL(sepm.Middle_Name,'') + '' + sepm.Last_Name AS Sent_To , 
	  psam.Sent_To AS LastSentTo
from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER psam
INNER JOIN Gatepass_Master  GPM on GPM.Gatepass_ID = psam.Transaction_ID and psam.Form_ID=322
INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = PSAM.Sent_To
INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.Employee_ID = GPM.Created_By_ID
LEFT JOIN SETUP_BRANCH_MASTER SBM	ON	SBM.Branch_ID= GPM.Property_ID	
LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM	ON	SDM.Department_ID= GPM.Department_ID
LEFT OUTER JOIN setup_supplier_master SSM	ON	SSM.Supplier_ID	= GPM.Issue_To_ID AND GPM.Issue_Type = 'S'
LEFT OUTER JOIN SETUP_BRANCH_MASTER SBM2	ON	SBM2.Branch_ID = GPM.Issue_To_ID AND GPM.Issue_Type = 'B'
LEFT OUTER JOIN SETUP_GATEPASS_OTHER_DETAIL_MASTER  sgodm ON sgodm.Gatepass_Other_Detail_ID=GPM.Issue_To_ID AND GPM.Issue_Type = 'O'
LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON PSAM.Reason_ID = AMRR.Reason_ID 
where 

GPM.Transaction_ID = @TransactionID
       
AND psam.System_Activity_ID = (
                                                       SELECT Max(System_Activity_ID) 
                                                       FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER                                                               
                                                       where GPM.Gatepass_ID = Transaction_ID                                           
                                                              AND Form_ID=322
                                                              And ActivityType_ID <> 18
                                                       GROUP BY Transaction_ID
                                                )
and GPM.Is_Active = 1
and GPM.Transaction_ID not in (
                                        select POSD.Source_Transaction_ID from PURCHASE_ORDER_SOURCE_DETAIL POSD
                                         inner join PURCHASE_ORDER_MASTER POM
                                         on POM.Purchase_Order_ID = POSD.Purchase_Order_ID
										 AND POM.Status_ID <> 3
)

order by GPM.Transaction_ID


END