IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_CANCEL'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_CANCEL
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
   001       08-07-2021      ZA			  Created.                
     
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_CANCEL] 
(
	@BPO_ID									NVARCHAR(30)
,	@Comments								NVARCHAR(MAX)
)

AS

BEGIN

	DECLARE @BPOID INT = (SELECT BPO_ID FROM BLANKET_PURCHASE_ORDER_MASTER WHERE 1=1 AND Transaction_ID = @BPO_ID)
	,		@PreparedByID INT = (SELECT EPM.Employee_ID FROM BLANKET_PURCHASE_ORDER_MASTER BPOM INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.User_ID = BPOM.Created_By WHERE 1=1 AND Transaction_ID = @BPO_ID)
    	
	UPDATE BLANKET_PURCHASE_ORDER_MASTER
	SET 
		Is_Active						=			0
	,	Modified_By						=			(SELECT Created_By FROM BLANKET_PURCHASE_ORDER_MASTER WHERE 1=1 AND Transaction_ID = @BPO_ID)
	,	Modified_Date					=			GETDATE()
	WHERE 1=1
	AND Transaction_ID = @BPO_ID

	UPDATE SETUP_CATALOG_MASTER
	SET Is_Active = 0
	WHERE 1=1
	AND BPO_ID = @BPOID

	INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO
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
		(SELECT Created_By FROM BLANKET_PURCHASE_ORDER_MASTER WHERE 1=1 AND Transaction_ID = @BPO_ID),
		@BPOID,
		390,
		1,
		GETDATE(),
		@PreparedByID,
		GETDATE(),
		SUBSTRING(@Comments, 1, 1000) ,
		27,
		'E'
	)

END		    