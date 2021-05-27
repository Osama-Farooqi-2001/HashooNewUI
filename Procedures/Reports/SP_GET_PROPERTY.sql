IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PROPERTY'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PROPERTY
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Exp Type for Stock Report Data.

MO = Muhammad Owais

<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        14-11-2019       MO	Created.

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_PROPERTY]
	@User_ID NVARCHAR(55)
AS
BEGIN

				SELECT 
				Branch_ID
			,	Branch_Name
			FROM SETUP_BRANCH_MASTER
			WHERE 1=1
			AND IsActive = 1
			ORDER BY Branch_Name

			SELECT Branch_Id 
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER
			WHERE User_ID = @User_ID
END

