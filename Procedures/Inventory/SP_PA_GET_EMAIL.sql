IF OBJECTPROPERTY(OBJECT_ID('SP_PA_GET_EMAIL'), N'IsProcedure') = 1
DROP PROCEDURE SP_PA_GET_EMAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Insert PA Routing Data.

HA = Hussain ALi


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       27-12-2023       HA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_PA_GET_EMAIL]
(
@Send_to as varchar(20),
@Prepared_By as varchar(20)
)
AS
Begin
		SELECT Email,USER_ID from SETUP_EMPLOYEE_PERSONAL_MASTER where Employee_ID = @Send_to
		SELECT Email,USER_ID from SETUP_EMPLOYEE_PERSONAL_MASTER where Employee_ID =  @Prepared_By
End