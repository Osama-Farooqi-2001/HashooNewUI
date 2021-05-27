IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PRAPPROVALHIERARCHYFCODE_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PRAPPROVALHIERARCHYFCODE_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get PR Approval Functional Code Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        22-12-2017       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_PRAPPROVALHIERARCHYFCODE_DATA]

	@Branch_Id			bigint
,	@IsHOAuthority		bit

AS
BEGIN
DECLARE @tState nvarchar(Max)

BEGIN TRY
		
		IF @IsHOAuthority = 0
		
		BEGIN

			SELECT DISTINCT  CM.F_Code, CM.Designation 
			FROM SETUP_FUNCTIONAL_TITLE_MASTER CM 
			INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER TM ON TM.F_Code = CM.F_Code
			INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER Sepm oN Sepm.Employee_ID = TM.Employee_ID
			WHERE 1=1
			AND CM.IsActive = 1
			AND TM.IsActive = 1
			AND Sepm.User_ID IS NOT NULL
			AND Sepm.Branch_Id = @Branch_Id
			ORDER BY CM.Designation

		END

		ELSE IF @IsHOAuthority = 1

		BEGIN
			SELECT DISTINCT  CM.F_Code, CM.Designation 
			FROM SETUP_FUNCTIONAL_TITLE_MASTER CM 
			INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER TM ON TM.F_Code = CM.F_Code
			INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER Sepm oN Sepm.Employee_ID = TM.Employee_ID
			INNER JOIN SETUP_BRANCH_MASTER BM ON Sepm.Branch_Id = BM.Branch_ID
			WHERE 1=1
			AND CM.IsActive = 1
			AND TM.IsActive = 1
			AND Sepm.User_ID IS NOT NULL
			AND BM.Branch_Type = 'Head Office'
			ORDER BY CM.Designation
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