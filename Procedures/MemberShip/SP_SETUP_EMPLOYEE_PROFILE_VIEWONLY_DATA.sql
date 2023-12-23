IF OBJECTPROPERTY(object_id('SP_SETUP_EMPLOYEE_PROFILE_VIEWONLY_DATA'), N'IsProcedure') = 1
DROP PROCEDURE [SP_SETUP_EMPLOYEE_PROFILE_VIEWONLY_DATA]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Fill Employee Profile View Data.
ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       24-01-2018      ZA			  Created.                  

</ChangeLog>
*******************************************************************************
*/


CREATE PROCEDURE [dbo].[SP_SETUP_EMPLOYEE_PROFILE_VIEWONLY_DATA]
   
	@EmployeeId				BIGINT NULL

AS

BEGIN

SELECT 			 ROW_NUMBER() OVER (ORDER BY pm.First_Name ASC) SNO
				,pm.Employee_ID
				,pm.First_Name
				,pm.Middle_Name
				,pm.Last_Name
				,pm.Father_Name
				,(SELECT DISTINCT pm.First_Name + ' ' + ISNULL(NULLIF(pm.Middle_Name, '') + ' ', '') + '' + pm.Last_Name) As Employee_Name
				,pm.Address1
				,pm.Address2
				,pm.Phone_No
				,pm.Mobile_No
				,pm.Created_By_ID
				,pm.Created_Date
				,(select distinct First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name from SETUP_EMPLOYEE_PERSONAL_MASTER EMP where EMP.Employee_ID = CM.Root_Employee_ID ) As Supervisor
				,(select distinct First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name from SETUP_EMPLOYEE_PERSONAL_MASTER EMP where EMP.Employee_ID = CM.Second_Root_Employee_Id ) As SecondSupervisor
				,pm.Email
				,CASE WHEN pm.IsActive = 0 THEN 'No' ELSE 'Yes' END AS IsActive				
				,pm.City
				,pm.CRC_Code
				,pm.Branch_Id
				,cm.Designation,cm.Root_Employee_ID,cm.Second_Root_Employee_Id,ISNULL(cm.Group_Level,'01') as Group_Level ,ISNULL(cm.Grade,'0') as Grade  --select * from SETUP_EMPLOYEE_COMPANY_MASTER
				,CASE WHEN (AM.IsLockedOut = 0 OR AM.IsLockedOut IS NULL) THEN 'No' ELSE 'Yes' END AS IsLockedOut				
				,pm.User_ID
				,cm.Department_Id
				,dm.Name AS Department_Name
				,bm.Branch_Name
				,pm.Modified_By_ID
				,pm.Modified_Date
				,F_Code
				,pm.IsActive as Active
				FROM SETUP_EMPLOYEE_PERSONAL_MASTER pm 
				
				inner join SETUP_EMPLOYEE_COMPANY_MASTER cm 
				on pm.Employee_ID = cm.Employee_ID 

				INNER JOIN SETUP_BRANCH_MASTER bm
				ON bm.Branch_ID = pm.Branch_Id

				LEFT JOIN SETUP_DEPARTMENT_MASTER dm
				ON dm.Department_Id = cm.Department_Id
				
				left outer join [ERPMembership].dbo.aspnet_CustomProfile CP
				on CP.UserName = pm.User_ID
				
				left outer join [ERPMembership].dbo.aspnet_Membership AM
				on AM.UserId = CP.UserID
				
				WHERE pm.Employee_ID = @EmployeeId
END
