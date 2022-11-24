IF OBJECTPROPERTY(OBJECT_ID('SP_SUPPLIER_REQUEST_MASTER_STARTUP_DATA_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_SUPPLIER_REQUEST_MASTER_STARTUP_DATA_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Supplier Request Master Startup Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       17-08-2022       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SUPPLIER_REQUEST_MASTER_STARTUP_DATA_REPORT]

AS
BEGIN

		SELECT DISTINCT SEPM.Employee_ID, SEPM.First_Name + '' + CASE WHEN SEPM.Middle_Name IS NULL OR SEPM.Middle_Name = '' THEN ' ' ELSE SEPM.Middle_Name END + '' + SEPM.Last_Name AS Employee_Name, SEPM.User_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
		INNER JOIN setup_supplier_master AMR ON AMR.Make_ID = SEPM.User_ID
		ORDER BY Employee_Name
		
		SELECT Reason_ID, Reason_Name 
		FROM ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS
		WHERE Supplier_Routing = 1
		ORDER BY Reason_Name

		SELECT DISTINCT SEPM.Employee_ID, SEPM.First_Name + '' + CASE WHEN SEPM.Middle_Name IS NULL OR SEPM.Middle_Name = '' THEN ' ' ELSE SEPM.Middle_Name END + '' + SEPM.Last_Name AS Employee_Name, SEPM.User_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
		INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP PSAM ON PSAM.Sent_To = SEPM.Employee_ID
		WHERE PSAM.Form_ID = 25
		ORDER BY Employee_Name
		--table at index 3
		SELECT Branch_ID, Branch_Name 
		FROM SETUP_BRANCH_MASTER
		WHERE IsActive = 1
		ORDER BY Branch_Name
		
END