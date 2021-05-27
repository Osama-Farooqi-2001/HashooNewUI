IF OBJECTPROPERTY(object_id('SP_GET_ROLEASSESSMENT_SEARCH_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ROLEASSESSMENT_SEARCH_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create Procedure to Get Role Assessment Search Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       24-01-2018      ZA			  Created.
               

</ChangeLog>
*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_GET_ROLEASSESSMENT_SEARCH_DATA]
	@UserID				varchar(50)
,	@DepartmentId		int
,	@PropertyId			int
,	@RoleId				int
AS

BEGIN
		DECLARE @UserList nvarchar(Max)
		SELECT DISTINCT   @UserList = stuff((
											SELECT ',' + ser1.User_ID
											FROM Security_Employee_Roles ser1
											LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON ser.User_ID = ser1.User_ID
											LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER ECM ON EPM.Employee_ID = ECM.Employee_ID
											WHERE 1=1
											-- AND Role_ID = @RoleId
											 AND (EPM.User_ID LIKE '%'+@UserID+'%')
											 AND (EPM.Branch_ID = @PropertyId OR @PropertyId = -1)
		                                     AND (ECM.Department_ID = @DepartmentId OR @DepartmentId = -1)
											Order BY ser1.User_ID
											 for xml path('')
										   ),1,1,'')    
	    FROM Security_Employee_Roles  ser
		LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON ser.User_ID = EPM.User_ID
		LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER ECM ON EPM.Employee_ID = ECM.Employee_ID
		--WHERE 1=1
		--AND EPM.Branch_Id = @PropertyId
		--AND ECM.Department_Id = @DepartmentId
		WHERE 1=1
		--AND Role_ID = @RoleId
		AND (EPM.User_ID LIKE '%'+@UserID+'%')
		AND (EPM.Branch_ID = @PropertyId OR @PropertyId = -1)
		AND (ECM.Department_ID = @DepartmentId OR @DepartmentId = -1)

		SELECT 
				  (CASE WHEN SER.Role_ID IS NULL THEN 'False' Else 'True' End) 'Role',
				  EPM.User_ID,
				  EPM.First_Name + ' ' + ISNULL(EPM.MIDDLE_NAME,'') +EPM.Last_NAME AS EMP_NAME,
				  EPM.Father_Name,
				  ECM.Designation,	
				  SDM.Name as Dep_Name,
				  EPM.Employee_ID as Employee_ID,
				  SBM.Branch_Name,
				  @UserList as UserList
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER EPM
				LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER ECM ON EPM.Employee_ID = ECM.Employee_ID
				--INNER JOIN SETUP_DEPARTMENT_DETAIL SDD       ON ECM.Department_Detail_ID = SDD.Department_Detail_ID
				LEFT JOIN setup_department_master SDM       ON ECM.Department_ID = SDM.Department_ID
				LEFT JOIN SETUP_BRANCH_MASTER SBM			 ON SBM.Branch_ID = EPM.Branch_Id
				LEFT OUTER JOIN Security_Employee_Roles SER  ON SER.User_ID = EPM.User_ID AND SER.Role_ID = @RoleId
			WHERE 1=1
			AND EPM.IsActive=1
			And (EPM.User_ID Is Not NULL And EPM.User_ID <> '')
			And ECM.Effective_Date = (SELECT Max(Effective_Date) 
									   FROM SETUP_EMPLOYEE_COMPANY_MASTER SECM
									  WHERE SECM.Employee_ID = EPM.Employee_ID)
			
			AND (EPM.User_ID LIKE '%'+@UserID+'%')
				AND (EPM.Branch_ID = @PropertyId OR @PropertyId = -1)
		AND (ECM.Department_ID = @DepartmentId OR @DepartmentId = -1)
			ORDER BY EPM.First_Name + ' ' + ISNULL(EPM.MIDDLE_NAME,'') +EPM.Last_NAME

END
