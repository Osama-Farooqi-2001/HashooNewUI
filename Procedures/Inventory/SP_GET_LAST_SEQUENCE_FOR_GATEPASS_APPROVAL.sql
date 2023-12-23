IF OBJECTPROPERTY(object_id('SP_GET_LAST_SEQUENCE_FOR_GATEPASS_APPROVAL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_LAST_SEQUENCE_FOR_GATEPASS_APPROVAL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to
AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       15-12-2023      ZA			  Created.     
                
</ChangeLog>

*******************************************************************************
*/

	
CREATE PROCEDURE [dbo].[SP_GET_LAST_SEQUENCE_FOR_GATEPASS_APPROVAL]
(
	@p_Approval_Sequence  INT
 ,	@GatePassID           NVARCHAR(30)
)
 
AS

  BEGIN --1

  	SELECT TOP 1 
	Approval_Sequence AS lastApproval
	FROM Gatepass_Workflow_Setup gws 
	INNER JOIN Gatepass_Master gm ON gm.Property_ID=gws.Property_ID 
	and gws.Is_Active=1 
	and gws.Is_Returnable=gm.Is_Returnable 
	and gws.Issue_Type=gm.Issue_Type
	And gws.Form_ID = 322 
	AND gws.Is_Last_Approval=1 
	AND GWS.Approval_Sequence = @p_Approval_Sequence
	And gm.Transaction_ID = @GatePassID

			
   END --1