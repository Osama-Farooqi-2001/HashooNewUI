IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_CHANGE_GP_ROUTING_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_CHANGE_GP_ROUTING_GET_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get GP Routing Data.

ZA = Hussain Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-12-2023       HA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SETUP_CHANGE_GP_ROUTING_GET_DATA] 

@Last_Sent_To varchar(50) = null,
@GP_ID varchar(50) = null

AS
BEGIN
;WITH POIDS AS 
(

	SELECT 
	GPM.Transaction_ID AS 'GP_ID'
,	GPM.Gatepass_ID AS 'GPID',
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
	  CONVERT(VARCHAR(50),SEPM2.Employee_ID) AS Prepared_By
,	CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) AS Sent_To
,	psam.Sent_To AS LastSentTo
,	AMRR.Reason_Name
,	AMRR.Reason_ID
,	PSAM.System_Activity_ID

	FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER PSAM
	INNER JOIN Gatepass_Master GPM ON GPM.Gatepass_ID = PSAM.Transaction_ID AND PSAM.Form_ID = 322
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON PSAM.Sent_To = SEPM.Employee_ID
	LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = PSAM.Reason_ID
INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.Employee_ID = GPM.Created_By_ID
LEFT JOIN SETUP_BRANCH_MASTER SBM	ON	SBM.Branch_ID= GPM.Property_ID	
LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM	ON	SDM.Department_ID= GPM.Department_ID
LEFT OUTER JOIN setup_supplier_master SSM	ON	SSM.Supplier_ID	= GPM.Issue_To_ID AND GPM.Issue_Type = 'S'
LEFT OUTER JOIN SETUP_BRANCH_MASTER SBM2	ON	SBM2.Branch_ID = GPM.Issue_To_ID AND GPM.Issue_Type = 'B'
LEFT OUTER JOIN SETUP_GATEPASS_OTHER_DETAIL_MASTER  sgodm ON sgodm.Gatepass_Other_Detail_ID=GPM.Issue_To_ID AND GPM.Issue_Type = 'O'
	WHERE 1=1
	AND GPM.Transaction_ID = CASE WHEN ISNULL(@GP_ID, '') = '' THEN GPM.Transaction_ID ELSE @GP_ID END
       
	AND PSAM.Sent_To = CASE WHEN ISNULL(@Last_Sent_To, '') = '' THEN PSAM.Sent_To ELSE @Last_Sent_To END
	AND PSAM.Sent_To_Type = 'E'
	AND GPM.Is_Active = 1
	AND (GPM.Closed_By_ID is null or GPM.Closed_By_ID='')
	and isnull(GPM.Last_Approved,0)=0
)


, SystemActivityIDS AS  (

														SELECT MAX(System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PA PSAM 
														INNER JOIN SALES_TAX_INVOICE_MASTER GPM ON GPM.Sales_Tax_Invoice_ID = PSAM.Transaction_ID
														WHERE GPM.Sales_Tax_Invoice_ID = PSAM.Transaction_ID                                           
                                                              AND Form_ID=322
                                                              AND ActivityType_ID <> 18
														GROUP BY PSAM.Transaction_ID
                                               
						)

	SELECT 
	PO.*
	FROM POIDS PO
	INNER JOIN SystemActivityIDS  SI ON SI.System_Activity_ID = PO.System_Activity_ID
	ORDER BY PO.GP_ID

END




