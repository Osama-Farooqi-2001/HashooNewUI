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
			IF EXISTS (		
							SELECT System_Activity_ID
										FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER psm										
										WHERE Transaction_ID =(SELECT Gatepass_ID FROM Gatepass_Master WHERE Transaction_ID = @Transaction_ID)							
											 AND Form_ID = 322	
											 AND ActivityType_ID <> 18
											 AND ActivityType_ID = (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =(SELECT Gatepass_ID FROM Gatepass_Master WHERE Transaction_ID = @Transaction_ID) AND Form_ID = 322	AND ActivityType_ID <> 18 ORDER BY System_Activity_ID DESC)
											 AND System_Activity_ID > isnull((select top 1 System_Activity_ID from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =(SELECT Gatepass_ID FROM Gatepass_Master WHERE Transaction_ID = @Transaction_ID) AND Form_ID = 322	AND ActivityType_ID <> 18 and ActivityType_ID <> (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =(SELECT Gatepass_ID FROM Gatepass_Master WHERE Transaction_ID = @Transaction_ID) AND Form_ID = 322	AND ActivityType_ID <> 18 ORDER BY System_Activity_ID DESC) ORDER BY System_Activity_ID DESC),0)
											 AND Sent_To=@Employee_ID
									)
			BEGIN
				SELECT 1 AS VAL
				return
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
				return
			END

End