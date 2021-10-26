IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_UPDATE_STATUSCANCEL'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_UPDATE_STATUSCANCEL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       17-04-2021      ZA			  Created.                
     
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_UPDATE_STATUSCANCEL] 
(
	@User_Id								VARCHAR(25)
,	@BPO_ID									INT

,   @Approved1_By_ID						VARCHAR(50) = NULL
,	@Approved1_Date							DATETIME = NULL		
,	@IsApproved1Approved					BIT = NULL

,	@Approved2_By_ID						VARCHAR(50) = NULL
,	@Approved2_Date							DATETIME = NULL
,	@IsApproved2Approved					BIT = NULL

,	@Approved3_By_ID						VARCHAR(50) = NULL
,	@Approved3_Date							DATETIME = NULL
,	@IsApproved3Approved					BIT = NULL

,	@Approved4_By_ID						VARCHAR(50) = NULL
,	@Approved4_Date							DATETIME = NULL
,	@IsApproved4Approved					BIT = NULL

,	@Sent_Comments							NVARCHAR(255)
,	@Sent_To_Type							VARCHAR(1)
)

AS
DECLARE @Employee_ID int

BEGIN

	SELECT @Employee_ID = Employee_ID
	FROM SETUP_EMPLOYEE_PERSONAL_MASTER
	WHERE User_ID = @User_Id
    	
	UPDATE BLANKET_PURCHASE_ORDER_MASTER
	SET 
		Is_Active						=			0
	,	Modified_By						=			@User_Id
	,	Modified_Date					=			GETDATE()

	,	Approved1_By					=			@Approved1_By_ID
	,	Approved1_By_Date				=			@Approved1_Date
	,	Is_Approved1					=			@IsApproved1Approved

	,	Approved2_By					=			@Approved2_By_ID
	,	Approved2_By_Date				=			@Approved2_Date
	,	Is_Approved2					=			@IsApproved2Approved

	,	Approved3_By					=			@Approved3_By_ID
	,	Approved3_By_Date				=			@Approved3_Date
	,	Is_Approved3					=			@IsApproved3Approved
							
	,	Approved4_By					=			@Approved4_By_ID
	,	Approved4_By_Date				=			@Approved4_Date
	,	Is_Approved4					=			@IsApproved4Approved

	WHERE 1=1
	AND BPO_ID = @BPO_ID

	INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO
	(
		User_ID
	,	Transaction_ID
	,	Form_ID
	,	ActivityType_ID
	,	Activity_Date
	,	Sent_To
	,	Send_Date
	,	Sent_Comments
	,	Reason_ID
	,	Sent_To_Type
	
	)

	VALUES
	( 
		@User_Id
	,	@BPO_ID
	,	390
	,	21
	,	GETDATE()
	,	@Employee_ID
	,	GETDATE()
	,	@Sent_Comments
	,	26
	,	@Sent_To_Type
		
	)

END		    