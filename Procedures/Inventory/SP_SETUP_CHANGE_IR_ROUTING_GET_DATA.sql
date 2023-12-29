IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_CHANGE_IR_ROUTING_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_CHANGE_IR_ROUTING_GET_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get IR Routing Data.

ZA = Hussain Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-12-2023       HA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SETUP_CHANGE_IR_ROUTING_GET_DATA] 

@Last_Sent_To varchar(50) = null,
@IR_ID varchar(50) = null

AS
BEGIN
;WITH POIDS AS 
(

	SELECT 
	MRR.Transaction_ID AS 'IR_ID'
,	MRR.Issue_Request_ID AS 'IRID',
		MRR.Comments As Subject,
	  (SELECT Branch_Name FROM SETUP_BRANCH_MASTER SBM WHERE MRR.Property_ID = Branch_ID AND SBM.IsActive = 1) AS Branch,
	  MRR.Property_ID AS Branch_ID,
	  (SELECT Name FROM SETUP_DEPARTMENT_MASTER SDM WHERE MRR.Requested_By_Department = Department_ID AND SDM.IsActive = 1) AS Department,
	  MRR.Requested_By_Department AS Department_ID,
	  MRR.Make_Date AS Request_Date,
	  MRR.Material_Required_Date as Required_Date,
	  MRR.Required_For_Type as Required_Type,
	  CASE WHEN MRR.Required_For_Type = 'D' THEN (SDM.Name)
		WHEN MRR.Required_For_Type = 'S' THEN (Supplier_Name)
		WHEN MRR.Required_For_Type = 'E'  THEN (SEPM2.First_Name + ' ' + SEPM2.Last_Name) END  as Required_For,
	  SWM.Warehouse_Name AS Store,
	  MRR.MRR_Date as 'IR_DATE',
	  CONVERT(VARCHAR(50),SEPM3.Employee_ID) AS Prepared_By
,	CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) AS Sent_To
,	psam.Sent_To AS LastSentTo
,	AMRR.Reason_Name
,	AMRR.Reason_ID
,	PSAM.System_Activity_ID

	FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR PSAM
	INNER JOIN mrr_master MRR ON MRR.Issue_Request_ID = PSAM.Transaction_ID AND PSAM.Form_ID = 159
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON PSAM.Sent_To = SEPM.Employee_ID
	LEFT OUTER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.Employee_ID = MRR.Required_For_ID
	INNER JOIN setup_warehouse_master SWM ON SWM.Warehouse_ID = MRR.Store_ID
	LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = PSAM.Reason_ID
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM3 ON SEPM3.User_ID = MRR.Make_ID
	LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = MRR.Required_For_ID
	LEFT OUTER JOIN	setup_supplier_master SSM ON SSM.Supplier_ID = MRR.Required_For_ID
	WHERE 1=1
	AND MRR.Transaction_ID = CASE WHEN ISNULL(@IR_ID, '') = '' THEN MRR.Transaction_ID ELSE @IR_ID END
       
	AND PSAM.Sent_To = CASE WHEN ISNULL(@Last_Sent_To, '') = '' THEN PSAM.Sent_To ELSE @Last_Sent_To END
	AND PSAM.Sent_To_Type = 'E'
	AND MRR.IsActive = 1
	AND ISNULL(MRR.Is_Closed,0) = 0
	AND MRR.Transaction_ID not in (select External_Ref_No1 from ISSUE_MASTER where Branch_Id=MRR.Property_ID and (Checked_By is null or Checked_By='') and External_Ref_No1=MRR.Transaction_ID)

)


, SystemActivityIDS AS  (

														SELECT MAX(System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR PSAM 
														INNER JOIN PURCHASE_ORDER_MASTER MRR ON MRR.Purchase_Order_ID = PSAM.Transaction_ID
														WHERE MRR.Purchase_Order_ID = PSAM.Transaction_ID                                           
                                                              AND Form_ID=159
                                                              AND ActivityType_ID <> 18
														GROUP BY PSAM.Transaction_ID
                                               
						)

	SELECT 
	PO.*
	FROM POIDS PO
	INNER JOIN SystemActivityIDS  SI ON SI.System_Activity_ID = PO.System_Activity_ID
	ORDER BY PO.IR_ID

END