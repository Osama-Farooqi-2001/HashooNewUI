IF OBJECTPROPERTY(object_id('SP_GET_USER_BY_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_USER_BY_ID
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_GET_USER_BY_ID]
(
	@CompanyID BIGINT	
,	@UserID nvarchar(100)
,	@PropertyId  INT
,	@DepartmentId INT
)
As
   BEGIN
   DECLARE @UserList nvarchar(max)
		SELECT DISTINCT   @UserList = stuff((
													SELECT  ',' + u.UserName
													FROM ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER u
													WHERE 1=1
													 AND CompanyID = @CompanyID
													Order BY u.UserName
													 for xml path('')
												   ),1,1,'')    
				FROM ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER
				 WHERE 1=1
				AND CompanyID = @CompanyID

IF @CompanyID = 2
BEGIN
		SELECT 
			CP.UserName, 
			CASE WHEN mcu.UserName IS NOT NULL THEN 1 ELSE 0 END Status ,
			ISNULL(@UserList,'') as UserList ,
			EPM.User_ID,
			EPM.First_Name + ' ' + ISNULL(EPM.MIDDLE_NAME,'') + EPM.Last_NAME AS EMP_NAME,
			EPM.Father_Name,
			ECM.Designation,	
			SDM.Name as Dep_Name,
			EPM.Employee_ID as Employee_ID,
			sbm.Branch_name,
			EPM.Branch_ID
		FROM ERPMembership.dbo.aspnet_CustomProfile CP
		 LEFT OUTER JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU               ON CP.UserName              = MCU.UserName AND MCU.CompanyID =  @CompanyID
		 LEFT OUTER JOIN HHL.dbo.SETUP_EMPLOYEE_PERSONAL_MASTER EPM  ON EPM.User_ID              = CP.UserName
		 LEFT OUTER JOIN HHL.dbo.SETUP_EMPLOYEE_COMPANY_MASTER ECM   ON EPM.Employee_ID          = ECM.Employee_ID
		 --LEFT OUTER JOIN psl.dbo.SETUP_DEPARTMENT_DETAIL SDD         ON ECM.Department_Detail_ID = SDD.Department_Detail_ID
		 LEFT OUTER JOIN HHL.dbo.setup_department_master SDM         ON ECM.Department_ID        = SDM.Department_ID
		 LEFT OUTER JOIN HHL.dbo.setup_branch_master sbm             ON sbm.Branch_ID            = EPM.Branch_ID
		 WHERE 1=1
		 AND EPM.IsActive = 1 
		 AND (EPM.User_ID Is Not NULL And EPM.User_ID <> '')
		 AND ECM.Effective_Date = (SELECT Max(Effective_Date) 
									   FROM HHL.dbo.SETUP_EMPLOYEE_COMPANY_MASTER SECM
									  WHERE SECM.Employee_ID = EPM.Employee_ID)
		AND (EPM.User_ID LIKE '%'+@UserID+'%')
		AND (EPM.Branch_ID = @PropertyId OR @PropertyId = -1)
		AND (ECM.Department_ID = @DepartmentId OR @DepartmentId = -1)
		ORDER BY CP.UserName
   END

IF @CompanyID = 1

BEGIN
SELECT 
			CP.UserName, 
			CASE WHEN mcu.UserName IS NOT NULL THEN 1 ELSE 0 END Status ,
			ISNULL(@UserList,'') as UserList ,
			EPM.User_ID,
			EPM.First_Name + ' ' + ISNULL(EPM.MIDDLE_NAME,'') + EPM.Last_NAME AS EMP_NAME,
			EPM.Father_Name,
			ECM.Designation,	
			SDM.Name as Dep_Name,
			EPM.Employee_ID as Employee_ID,
			sbm.Branch_name,
			EPM.Branch_ID
		FROM ERPMembership.dbo.aspnet_CustomProfile CP
		 LEFT OUTER JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU               ON CP.UserName              = MCU.UserName AND MCU.CompanyID =  @CompanyID
		 LEFT OUTER JOIN PSL.dbo.SETUP_EMPLOYEE_PERSONAL_MASTER EPM  ON EPM.User_ID              = CP.UserName
		 LEFT OUTER JOIN PSL.dbo.SETUP_EMPLOYEE_COMPANY_MASTER ECM   ON EPM.Employee_ID          = ECM.Employee_ID
		 --LEFT OUTER JOIN psl.dbo.SETUP_DEPARTMENT_DETAIL SDD         ON ECM.Department_Detail_ID = SDD.Department_Detail_ID
		 LEFT OUTER JOIN PSL.dbo.setup_department_master SDM         ON ECM.Department_ID        = SDM.Department_ID
		 LEFT OUTER JOIN PSL.dbo.setup_branch_master sbm             ON sbm.Branch_ID            = EPM.Branch_ID
		 WHERE 1=1
		 AND EPM.IsActive = 1 
		 AND (EPM.User_ID Is Not NULL And EPM.User_ID <> '')
		 AND ECM.Effective_Date = (SELECT Max(Effective_Date) 
									   FROM PSL.dbo.SETUP_EMPLOYEE_COMPANY_MASTER SECM
									  WHERE SECM.Employee_ID = EPM.Employee_ID)
		AND (EPM.User_ID LIKE '%'+@UserID+'%')
		AND (EPM.Branch_ID = @PropertyId OR @PropertyId = -1)
		AND (ECM.Department_ID = @DepartmentId OR @DepartmentId = -1)
		ORDER BY CP.UserName

END

END