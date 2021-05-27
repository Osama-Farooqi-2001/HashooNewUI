IF OBJECTPROPERTY(OBJECT_ID('SP_ISSUE_NOTE_VALIDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_ISSUE_NOTE_VALIDATE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to validate Issue Note.

ZA = Zuhair Ali
MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  002        13-03-2019       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/


CREATE PROCEDURE [dbo].[SP_ISSUE_NOTE_VALIDATE] 
(   
   @Issue_Request_ID INT
)
AS 


SELECT mrr.Issue_Request_ID FROM mrr_master mrr
LEFT JOIN ISSUE_MASTER im on im.Issue_ID = mrr.Required_For_ID
WHERE mrr.IsActive = 1
AND im.External_Ref_No1 NOT IN (SELECT Transaction_ID FROM mrr_master WHERE Issue_Request_ID = @Issue_Request_ID)
AND mrr.Issue_Request_ID = @Issue_Request_ID
