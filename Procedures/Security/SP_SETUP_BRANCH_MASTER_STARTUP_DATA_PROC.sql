IF OBJECTPROPERTY(object_id('SP_SETUP_BRANCH_MASTER_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE [SP_SETUP_BRANCH_MASTER_STARTUP_DATA]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Startup Data of Branch Master.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:		Date:				Author:			Description:                          
_________		___________			_______			_____________________________________
   001			10-19-2017			AA				Created.          
   002			17-01-2018			ZA			    Add Company Id Filter

</ChangeLog>


*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_SETUP_BRANCH_MASTER_STARTUP_DATA]
	@CompanyId int
AS	
	 BEGIN
	  
	  SELECT Company_ID,Company_Name
	  FROM SETUP_COMPANY_MASTER
	  WHERE 1=1
	  AND IsActive = 1
	  --AND Company_ID = @CompanyId
	  ORDER BY Company_Name


	  SELECT Branch_ID,Branch_Name
	  FROM SETUP_BRANCH_MASTER
	  WHERE 1=1
	  AND IsActive = 1
	  AND Company_ID = @CompanyId
	  Order by Branch_Name

	  SELECT City_ID,City_Name
	  FROM SETUP_CITY_MASTER
	  WHERE 1=1
	  AND IsActive = 1
	  ORDER BY City_Name

	  SELECT Employee_ID,User_ID AS User_Name
	  FROM SETUP_EMPLOYEE_PERSONAL_MASTER
	  WHERE 1=1
	  AND IsActive = 1
	  AND User_ID IS NOT NULL
 
	  ORDER BY User_Name

	 END