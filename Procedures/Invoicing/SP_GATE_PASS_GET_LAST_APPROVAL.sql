IF OBJECTPROPERTY(OBJECT_ID('SP_GATE_PASS_GET_LAST_APPROVAL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GATE_PASS_GET_LAST_APPROVAL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Gate Pass Last Approval.

AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       04-08-2020       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_GATE_PASS_GET_LAST_APPROVAL] 
	@Gatepass_ID BIGINT
AS
BEGIN  
	
	SELECT 
	ISNULL(Last_Approved,0) AS Last_Approved
	FROM Gatepass_Master
	WHERE 1=1
	AND Gatepass_ID = @Gatepass_ID
END
