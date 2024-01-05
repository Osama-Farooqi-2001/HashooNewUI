IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_DESIGNATION_MASTER_UPDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_DESIGNATION_MASTER_UPDATE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get GP Routing Data.

HA = Hussain Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       01-04-2024       HA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SETUP_DESIGNATION_MASTER_UPDATE] 
@F_Code int,
@Designation NVARCHAR(MAX),
@ModifiedBy nvarchar(60)

AS
BEGIN
IF NOT EXISTS (SELECT Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER
WHERE Designation = @Designation) 
BEGIN
		UPDATE SETUP_FUNCTIONAL_TITLE_MASTER SET
				 Designation=@Designation
				,Modified_By=@ModifiedBy
				,Modified_Date=GETDATE()
		where F_Code= @F_Code
		UPDATE SETUP_EMPLOYEE_COMPANY_MASTER		SET Designation = @Designation		WHERE F_Code= @F_Code
END
else
Begin
	RAISERROR('Designation already exists.',16,1)
end
END




