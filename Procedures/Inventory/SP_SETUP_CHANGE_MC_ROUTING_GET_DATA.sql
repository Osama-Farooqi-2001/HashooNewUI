IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_CHANGE_MC_ROUTING_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_CHANGE_MC_ROUTING_GET_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get MC Routing Data.

ZA = Hussain Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-12-2023       HA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SETUP_CHANGE_MC_ROUTING_GET_DATA] 

@Last_Sent_To varchar(50) = null,
@MC_ID varchar(50) = null

AS
BEGIN
;WITH POIDS AS 
(

	SELECT 
	BPO.Transaction_ID AS 'MC_ID'
,	BPO.BPO_ID AS 'MCID',
SBM.Branch_Name as Property,
	  SSM.Supplier_Name AS SupplierName,
	  BPO.Subject AS Subject,
	  BPO.Created_Date as 'MC_DATE',
	  CONVERT(VARCHAR(50),SEPM2.Employee_ID) AS Prepared_By
,	CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) AS Sent_To
,	psam.Sent_To AS LastSentTo
,	AMRR.Reason_Name
,	AMRR.Reason_ID
,	PSAM.System_Activity_ID

	FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO PSAM
	INNER JOIN BLANKET_PURCHASE_ORDER_MASTER BPO ON BPO.BPO_ID = PSAM.Transaction_ID AND PSAM.Form_ID = 390
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON PSAM.Sent_To = SEPM.Employee_ID
	LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = PSAM.Reason_ID
INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.User_ID = BPO.Created_By
LEFT JOIN SETUP_BRANCH_MASTER SBM	ON	SBM.Branch_ID= BPO.Branch_ID
LEFT JOIN setup_supplier_master SSM	ON	SSM.Supplier_ID= BPO.Supplier_ID	
	WHERE 1=1
	AND BPO.Transaction_ID = CASE WHEN ISNULL(@MC_ID, '') = '' THEN BPO.Transaction_ID ELSE @MC_ID END
       
	AND PSAM.Sent_To = CASE WHEN ISNULL(@Last_Sent_To, '') = '' THEN PSAM.Sent_To ELSE @Last_Sent_To END
	AND PSAM.Sent_To_Type = 'E'
	AND BPO.Is_Active = 1
	AND (ISNULL(BPO.Is_Last_Approved,0)=0)

)


, SystemActivityIDS AS  (

														SELECT MAX(System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO PSAM 
														INNER JOIN BLANKET_PURCHASE_ORDER_MASTER BPO ON BPO.BPO_ID = PSAM.Transaction_ID
														WHERE BPO.BPO_ID = PSAM.Transaction_ID                                           
                                                              AND Form_ID=390
                                                              AND ActivityType_ID <> 18
														GROUP BY PSAM.Transaction_ID
                                               
						)

	SELECT 
	PO.*
	FROM POIDS PO
	INNER JOIN SystemActivityIDS  SI ON SI.System_Activity_ID = PO.System_Activity_ID
	ORDER BY PO.MC_ID

END




