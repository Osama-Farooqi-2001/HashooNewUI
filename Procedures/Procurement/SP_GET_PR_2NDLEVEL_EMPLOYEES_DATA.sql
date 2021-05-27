IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PR_2NDLEVEL_EMPLOYEES_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PR_2NDLEVEL_EMPLOYEES_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get 2ND Level Employees Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        22-12-2017       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_PR_2NDLEVEL_EMPLOYEES_DATA]

	@Branch_Id			bigint
,	@IsHOAuthority		bit

AS
BEGIN
DECLARE @tState nvarchar(Max)

BEGIN TRY
		
		IF @IsHOAuthority = 0
		
		BEGIN

			SELECT 
			
				EPM.Employee_ID
			,	Cast(EPM.Employee_ID As Varchar) + ' '+'|'  + ' '+ EPM.First_Name + ' ' + EPM.Middle_Name + ' ' + EPM.Last_Name AS UserName
		
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER EPM 			
			INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER cm ON EPM.Employee_ID = cm.Employee_ID 			
			INNER JOIN [ERPMembership].dbo.aspnet_CustomProfile CP ON CP.UserName = EPM.User_ID
			INNER JOIN [ERPMembership].dbo.aspnet_Membership AM ON AM.UserId = CP.UserID
			INNER JOIN SETUP_BRANCH_MASTER BM ON EPM.Branch_Id = BM.Branch_ID			
			WHERE 1=1
			AND EPM.User_ID IS NOT NULL
			AND EPM.IsActive = 1
			AND cm.IsActive = 1
			AND EPM.Branch_Id = @Branch_Id
			ORDER BY EPM.First_Name

		END

		ELSE IF @IsHOAuthority = 1

		BEGIN

			SELECT 
			
				EPM.Employee_ID
			,	Cast(EPM.Employee_ID As Varchar) + ' '+'|'  + ' '+ EPM.First_Name + ' ' + EPM.Middle_Name + ' ' + EPM.Last_Name AS UserName
		
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER EPM 			
			INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER cm ON EPM.Employee_ID = cm.Employee_ID 			
			INNER JOIN [ERPMembership].dbo.aspnet_CustomProfile CP ON CP.UserName = EPM.User_ID
			INNER JOIN [ERPMembership].dbo.aspnet_Membership AM ON AM.UserId = CP.UserID
			INNER JOIN SETUP_BRANCH_MASTER BM ON EPM.Branch_Id = BM.Branch_ID			
			WHERE 1=1
			AND EPM.User_ID IS NOT NULL
			AND EPM.IsActive = 1
			AND cm.IsActive = 1
			AND BM.Branch_Type = 'Head Office'
			ORDER BY EPM.First_Name

		END

			SELECT Branch_Type
			FROM SETUP_BRANCH_MASTER
			WHERE 1=1
			AND Branch_ID = @Branch_Id
END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1