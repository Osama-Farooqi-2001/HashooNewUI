IF OBJECTPROPERTY(OBJECT_ID('SP_GET_HOAUTHORITY_ARTICLE_OPENING_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_HOAUTHORITY_ARTICLE_OPENING_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Article Employee Data on HO Authority Based.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        22-12-2017       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_HOAUTHORITY_ARTICLE_OPENING_DATA]

	@Property_ID			bigint
,	@IsHOAuthority			bit

AS
BEGIN
DECLARE @tState nvarchar(Max)

BEGIN TRY
		
		IF @IsHOAuthority = 0
		
		BEGIN

			SELECT DISTINCT  Sepm.Employee_ID, Sepm.First_Name + ' ' + Sepm.Middle_Name + ' ' + Sepm.Last_Name AS UserName, Sepm.User_ID
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER Sepm 
			WHERE 1=1
			AND Sepm.IsActive = 1
			AND Sepm.User_ID IS NOT NULL
			AND Sepm.Branch_Id = @Property_ID
			ORDER BY Sepm.User_ID

		END

		ELSE IF @IsHOAuthority = 1

		BEGIN
			SELECT DISTINCT  Sepm.Employee_ID, Sepm.First_Name + ' ' + Sepm.Middle_Name + ' ' + Sepm.Last_Name AS UserName, Sepm.User_ID
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER Sepm 
			WHERE 1=1
			AND Sepm.IsActive = 1
			AND Sepm.User_ID IS NOT NULL
			AND Sepm.Branch_Id = 1
			ORDER BY Sepm.User_ID
		END

			SELECT DISTINCT  Sepm.Employee_ID, Sepm.First_Name + ' ' + Sepm.Middle_Name + ' ' + Sepm.Last_Name AS UserName, Sepm.User_ID
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER Sepm 
			WHERE 1=1
			AND Sepm.IsActive = 1
			AND Sepm.User_ID IS NOT NULL
			ORDER BY Sepm.User_ID

END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1