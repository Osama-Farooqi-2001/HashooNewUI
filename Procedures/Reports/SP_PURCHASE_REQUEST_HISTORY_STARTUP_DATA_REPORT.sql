IF OBJECTPROPERTY(OBJECT_ID('SP_PURCHASE_REQUEST_HISTORY_STARTUP_DATA_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_PURCHASE_REQUEST_HISTORY_STARTUP_DATA_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Purchase Request History Startup Data.

ZA = Zuhair Ali
NJ = Nadman Jadi

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       02-10-2018       NJ			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_PURCHASE_REQUEST_HISTORY_STARTUP_DATA_REPORT]
	--@Employee_ID	INT
AS
BEGIN
		--SELECT DISTINCT SEPM.Employee_ID, SEPM.First_Name + '' + CASE WHEN SEPM.Middle_Name IS NULL OR SEPM.Middle_Name = '' THEN ' ' ELSE SEPM.Middle_Name END + '' + SEPM.Last_Name AS Employee_Name, SEPM.User_ID
		--FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
		--INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR ON AMR.Prepared_By_ID = SEPM.User_ID
		--ORDER BY Employee_Name

		SELECT SEPM.Employee_ID, SEPM.First_Name + '' + CASE WHEN SEPM.Middle_Name IS NULL OR SEPM.Middle_Name = '' THEN ' ' ELSE + ' ' + SEPM.Middle_Name END + ' ' + SEPM.Last_Name AS Employee_Name ,SER.User_ID 
		FROM SECURITY_EMPLOYEE_ROLES SER
		INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.User_ID = SER.User_ID
		WHERE 1=1
		AND SER.Role_ID = 22
		AND SEPM.IsActive = 1
		ORDER BY User_ID
		
		SELECT Branch_ID, Branch_Name 
		FROM SETUP_BRANCH_MASTER
		WHERE IsActive = 1
		ORDER BY Branch_Name

		--SELECT Branch_Id FROM 
		--SETUP_EMPLOYEE_PERSONAL_MASTER
		--WHERE Employee_ID = @Employee_ID
		
END

GO