IF OBJECTPROPERTY(OBJECT_ID('SP_PURCHASE_REQUEST_HISTORY_DATA_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_PURCHASE_REQUEST_HISTORY_DATA_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Purchase Request Master Report Data.

ZA = Zuhair Ali
NJ = Nadman Jadi


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       02-10-2018       NJ			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_PURCHASE_REQUEST_HISTORY_DATA_REPORT]

	@Prepared_By			NVARCHAR(100)
,	@From_Date				DATETIME = NULL
,	@To_Date				DATETIME = NULL
--,	@Branch_ID				int

AS
BEGIN

	IF @From_Date IS NULL OR @From_Date = ''
	BEGIN
		SELECT @From_Date = '1/1/1990'
	END

	IF @To_Date IS NULL OR @To_Date =''
	BEGIN
		SELECT @To_Date = '1/1/2999'
	END 

	SELECT 
	AMRM.Administrative_Material_Requisition_ID,
	AMRM.TRANSACTION_ID,
	BM.Branch_Name AS Branch_Name,
	SDM.Name AS Request_For_Department,
	AMRM.TOTAL_PRICE AS Amount,
	(CASE WHEN AMRM.STATUS_ID = 1 THEN 'Approved' ELSE 'Disapproved' END) AS Status_ID,
	PSAM.SEND_DATE AS Approval_Date,
	EPM.First_Name + CASE WHEN EPM.Middle_Name = '' OR EPM.Middle_Name IS NULL THEN ' ' ELSE + EPM.Middle_Name END + EPM.Last_Name AS Approval_Name
		
	FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM

	LEFT OUTER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR PSAM ON PSAM.TRANSACTION_ID = AMRM.ADMINISTRATIVE_MATERIAL_REQUISITION_ID

	LEFT OUTER JOIN SETUP_BRANCH_MASTER BM ON AMRM.BranchID = BM.Branch_ID

	LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM ON AMRM.Request_For_Department_ID = SDM.Department_ID

	LEFT OUTER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.User_ID = PSAM.User_ID

WHERE ( 1=1
AND		(PSAM.Send_Date BETWEEN CONVERT(VARCHAR,@From_Date) AND DATEADD(DAY,1,CONVERT(VARCHAR,@To_Date))) 
--AND		(BM.Branch_ID = @Branch_ID OR @Branch_ID = -1)

AND		PSAM.User_ID = @Prepared_By

AND
		(AMRM.Approved1_By_ID = @Prepared_By
		OR AMRM.Approved2_By_ID = @Prepared_By 
		OR AMRM.Approved3_By_ID = @Prepared_By
		OR AMRM.Approved4_By_ID = @Prepared_By
		OR AMRM.Approved5_By_ID = @Prepared_By
		OR AMRM.Approved6_By_ID = @Prepared_By
		OR AMRM.Approved7_By_ID = @Prepared_By
		OR AMRM.Approved8_By_ID = @Prepared_By
		OR AMRM.Approved9_By_ID = @Prepared_By
		OR AMRM.Approved10_By_ID = @Prepared_By)
	  )
AND PSAM.ActivityType_ID IN		(
									SELECT  ActivityType_ID
									FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR 
									WHERE 1=1 
									AND AMRM.ADMINISTRATIVE_MATERIAL_REQUISITION_ID  = Transaction_ID									
									AND Form_ID = 102 

									)

ORDER BY PSAM.SEND_DATE DESC

END
GO