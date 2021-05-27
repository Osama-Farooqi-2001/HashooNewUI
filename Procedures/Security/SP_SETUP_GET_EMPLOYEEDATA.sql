IF OBJECTPROPERTY(object_id('SP_SETUP_GET_EMPLOYEEDATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_GET_EMPLOYEEDATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create Procedure to Get Employee Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       30-01-2018      ZA			  Created.
               
</ChangeLog>
*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_SETUP_GET_EMPLOYEEDATA]
	
AS
BEGIN						

	SELECT 
	pm.User_ID
,	First_Name + ' ' + Middle_Name +Last_Name AS UserName
	FROM SETUP_EMPLOYEE_PERSONAL_MASTER pm 			
	INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER cm ON pm.Employee_ID = cm.Employee_ID 			
	INNER JOIN [ERPMembership].dbo.aspnet_CustomProfile CP ON CP.UserName = pm.User_ID
	INNER JOIN [ERPMembership].dbo.aspnet_Membership AM ON AM.UserId = CP.UserID			
	WHERE 1=1
	AND pm.User_ID is not null
	AND pm.IsActive = 1
	ORDER BY First_Name

END
