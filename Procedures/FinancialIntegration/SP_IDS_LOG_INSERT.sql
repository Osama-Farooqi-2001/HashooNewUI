IF OBJECTPROPERTY(OBJECT_ID('SP_IDS_LOG_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_IDS_LOG_INSERT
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

CREATE PROCEDURE [dbo].[SP_IDS_LOG_INSERT]
	@LogDate DateTime2
	,@StatusCode int
	,@RequestBody nvarchar(Max)
	,@ResponseMessage nvarchar(Max)
	,@LastProcess  DateTime2
	,@FailureAttempt int
	,@IsDirty bit
AS
BEGIN

				insert into FxFinanceLogs(logdate,statuscode,requestbody,responsemessage,lastprocess,failureattempt,IsDirty)
				Values(@LogDate,@StatusCode,@RequestBody,@ResponseMessage,@LastProcess,@FailureAttempt,@IsDirty)
END

