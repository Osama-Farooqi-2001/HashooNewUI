IF OBJECTPROPERTY(OBJECT_ID('SP_GATE_PASS_UPDATE_STATUS_CANCEL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GATE_PASS_UPDATE_STATUS_CANCEL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Gate Pass Cancel.

AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       18-07-2018       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_GATE_PASS_UPDATE_STATUS_CANCEL] 
		@User_Id VARCHAR(25)
	,	@Gatepass_ID BIGINT
AS
BEGIN  
	
	UPDATE Gatepass_Master
	SET 
			Is_Active = 0
	   ,	Modified_By_ID	= (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_Id)
	   ,	Modified_Date =	GETDATE()

	WHERE 1=1
	AND Gatepass_ID = @Gatepass_ID
END
