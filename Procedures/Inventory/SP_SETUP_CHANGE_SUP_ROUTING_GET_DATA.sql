IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_CHANGE_SUP_ROUTING_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_CHANGE_SUP_ROUTING_GET_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get SUP Routing Data.

ZA = Hussain Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-12-2023       HA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SETUP_CHANGE_SUP_ROUTING_GET_DATA] 

@Last_Sent_To varchar(50) = null,
@SUP_ID varchar(50) = null

AS
BEGIN
;WITH POIDS AS 
(

	SELECT 
	SSM.Transaction_ID AS 'SUP_ID'
,	SSM.Supplier_Request_Master_ID AS 'SUPID',
SBM.Branch_Name as Property,
	  SSM.Supplier_Name AS SupplierName,
	  psam.Sent_Comments AS SendingReason,
	  SSM.Make_Date as 'SUP_DATE',
	  CONVERT(VARCHAR(50),SEPM2.Employee_ID) AS Prepared_By
,	CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) AS Sent_To
,	psam.Sent_To AS LastSentTo
,	AMRR.Reason_Name
,	AMRR.Reason_ID
,	PSAM.System_Activity_ID

	FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST PSAM
	INNER JOIN Supplier_Request_Master SSM ON SSM.Supplier_Request_Master_ID = PSAM.Transaction_ID AND PSAM.Form_ID = 25
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON PSAM.Sent_To = SEPM.Employee_ID
	LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = PSAM.Reason_ID
INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.User_ID = SSM.Make_ID
LEFT JOIN SETUP_BRANCH_MASTER SBM	ON	SBM.Branch_ID= SSM.Property_ID	
	WHERE 1=1
	AND SSM.Transaction_ID = CASE WHEN ISNULL(@SUP_ID, '') = '' THEN SSM.Transaction_ID ELSE @SUP_ID END
       
	AND PSAM.Sent_To = CASE WHEN ISNULL(@Last_Sent_To, '') = '' THEN PSAM.Sent_To ELSE @Last_Sent_To END
	AND PSAM.Sent_To_Type = 'E'
	AND SSM.IsActive = 1
	AND (ISNULL(SSM.Is_Last_Approval,0)=0)
	and isnull(SSM.IsSupplierApproved,0)=0

)


, SystemActivityIDS AS  (

														SELECT MAX(System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST PSAM 
														INNER JOIN setup_supplier_master SSM ON SSM.Supplier_Request_Master_ID = PSAM.Transaction_ID
														WHERE SSM.Supplier_Request_Master_ID = PSAM.Transaction_ID                                           
                                                              AND Form_ID=25
                                                              AND ActivityType_ID <> 18
														GROUP BY PSAM.Transaction_ID
                                               
						)

	SELECT 
	PO.*
	FROM POIDS PO
	INNER JOIN SystemActivityIDS  SI ON SI.System_Activity_ID = PO.System_Activity_ID
	ORDER BY PO.SUP_ID

END




