IF OBJECTPROPERTY(OBJECT_ID('SP_GET_SUPPLIERWORKLOWAPPROVALFCODE_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SUPPLIERWORKLOWAPPROVALFCODE_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Supplier Functional Code Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        14-07-2022       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_SUPPLIERWORKLOWAPPROVALFCODE_DATA]

	@Branch_Id			INT
,	@IsHOAuthority		BIT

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
			ORDER BY CM.Designation

		END
END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1