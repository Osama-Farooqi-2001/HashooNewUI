IF OBJECTPROPERTY(OBJECT_ID('SP_DUAL_APPROVAL_CHECK_GP'), N'IsProcedure') = 1
DROP PROCEDURE SP_DUAL_APPROVAL_CHECK_GP
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************
HA = Hussain Ali

<ChangeLog>

Change No:		Date:				Author:			Description:                          
_________		___________			_______			__________________________
  001			23-07-2019			  ZA				Created.

</ChangeLog>

********************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_DUAL_APPROVAL_CHECK_GP]

	@Transaction_ID				VARCHAR(25),
	@Approval_Sequence			INT,
	@Branch_ID					INT,
	@Employee_ID                INT
	
AS
BEGIN
			declare @LatestActivity int
			
			SELECT @LatestActivity=ActivityType_ID
			FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER psm INNER JOIN Gatepass_Master d
			on psm.Transaction_ID = d.Gatepass_ID AND d.Transaction_ID=@Transaction_ID AND isnull(d.Is_Closed,0)<>1 									
			WHERE psm.Form_ID = 322	AND psm.System_Activity_ID = (select MAX(System_Activity_ID) from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322)
			AND psm.Sent_To<>@Employee_ID

			IF EXISTS (select Gatepass_ID from  Gatepass_Master where Transaction_ID=@Transaction_ID and Is_Active<>1)
			BEGIN -- already disapproved
				SELECT 2 AS VAL
				return
			END
			ELSE IF (@LatestActivity= 17)
			BEGIN -- already sent backed
				SELECT 3 AS VAL
				return
			END
			ELSE IF EXISTS (		
							SELECT System_Activity_ID
										FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER psm INNER JOIN Gatepass_Master d
										on psm.Transaction_ID = d.Gatepass_ID AND d.Transaction_ID=@Transaction_ID AND isnull(d.Is_Closed,0)<>1 									
										WHERE psm.Form_ID = 322	
											 --AND ActivityType_ID <> 18
											 AND psm.ActivityType_ID = (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322 ORDER BY System_Activity_ID DESC)
											 AND psm.System_Activity_ID > isnull((select top 1 System_Activity_ID from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322 and ActivityType_ID <> (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322 ORDER BY System_Activity_ID DESC) ORDER BY System_Activity_ID DESC),0)
											 AND psm.Sent_To=@Employee_ID
									)
			BEGIN -- success you can proceed
				SELECT 1 AS VAL
				return
			END

			ELSE
			BEGIN -- already approved
				SELECT 0 AS VAL
				return
			END

End