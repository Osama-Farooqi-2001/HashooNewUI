IF OBJECTPROPERTY(OBJECT_ID('SP_GET_DDL_FUNCTIONAL_CODE_BY_PROPERTY_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_DDL_FUNCTIONAL_CODE_BY_PROPERTY_ID
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Functional Code Data By Property ID.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        15-04-2020       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_DDL_FUNCTIONAL_CODE_BY_PROPERTY_ID]

	@Property_ID		BIGINT

AS
BEGIN
DECLARE @tState nvarchar(Max)

BEGIN TRY
		
			SELECT DISTINCT  CM.F_Code, CM.Designation 
			FROM SETUP_FUNCTIONAL_TITLE_MASTER CM 
			INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER TM ON TM.F_Code = CM.F_Code
			INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER Sepm oN Sepm.Employee_ID = TM.Employee_ID
			WHERE 1=1
			AND CM.IsActive = 1
			AND TM.IsActive = 1
			AND TM.IsActive = 1
			AND Sepm.User_ID IS NOT NULL
			AND Sepm.Branch_Id = @Property_ID
			ORDER BY CM.Designation

END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1