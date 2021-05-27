IF OBJECTPROPERTY(object_id('SP_PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_INSERT_PR'), N'IsProcedure') = 1
DROP PROCEDURE [SP_PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_INSERT_PR]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-02-2018      ZA			  Description Add.
                
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_INSERT_PR]
(
	@System_Activity_ID bigint = NULL OUTPUT,
	@User_ID varchar(50) = NULL,
	@Transaction_ID varchar(50) = NULL,
	@Form_ID int = NULL,
	@Activity_Type_ID int = NULL,
	@Activity_Date datetime = NULL,
	@Sent_To int = NULL,
	@Send_Date datetime = NULL,
	@Sent_Comments Nvarchar(Max) = NULL,
	@RoutingReason bigint = NULL,
	@Sent_To_Type varchar(1)
)
AS
	SET NOCOUNT ON
	 
	INSERT INTO [PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR]
	(
		[User_ID],
		[Transaction_ID],
		[Form_ID],
		[ActivityType_ID],
		[Activity_Date],
		[Sent_To],
		[Send_Date],
		[Sent_Comments],
		[Reason_ID],
		[Sent_To_Type]
	)
	VALUES
	(
		@User_ID,
		@Transaction_ID,
		@Form_ID,
		@Activity_Type_ID,
		@Activity_Date,
		@Sent_To,
		@Send_Date,
		SUBSTRING(@Sent_Comments, 1, 1000) ,
		@RoutingReason,
		@Sent_To_Type
	)

	SELECT SCOPE_IDENTITY();

	RETURN @@Error
