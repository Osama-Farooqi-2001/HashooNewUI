IF OBJECTPROPERTY(OBJECT_ID('SP_REMOVE_APPROVAL_AND_SENT_CREATOR_BPO'), N'IsProcedure') = 1
DROP PROCEDURE SP_REMOVE_APPROVAL_AND_SENT_CREATOR_BPO
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       17-04-2021       ZA			  Created.

</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_REMOVE_APPROVAL_AND_SENT_CREATOR_BPO]
(
   
		@p_BPO_ID					INT
   ,	@User_ID                    NVARCHAR(25)
   ,	@Sent_To                    NVARCHAR(255)
   ,	@Sent_Comments              NVARCHAR(MAX)
   ,	@Sent_To_Type				VARCHAR(1)

)
 
AS
  BEGIN --1
        DECLARE @Userid int
		,       @SentTo int

		SELECT @Userid = Employee_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE 1=1
		AND User_id = @User_ID

		SELECT @SentTo = Employee_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE 1=1
		AND User_id = @Sent_To
		
		INSERT INTO    PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO
		(
			 User_ID
			,Transaction_ID
			,Form_ID
			,ActivityType_ID 
			,Activity_Date
			,Sent_To
			,Send_Date
			,Sent_Comments
			,Reason_ID
			,Sent_To_Type
		)

		VALUES
		(
		 @User_ID
		,@p_BPO_ID
		,390
		,24
		,GETDATE()
		,@SentTo
		,GETDATE()
		,@Sent_Comments
		,10
		,@Sent_To_Type
		)

		UPDATE BLANKET_PURCHASE_ORDER_MASTER
		SET Approved1_By				=		NULL
		,   Approved1_By_Date			=		NULL
		,	Is_Approved1				=		NULL
		,	Approved2_By				=		NULL
		,   Approved2_By_Date			=		NULL
		,	Is_Approved2				=		NULL
		,	Approved3_By				=		NULL
		,   Approved3_By_Date			=		NULL
		,	Is_Approved3				=		NULL
		,	Approved4_By				=		NULL
		,   Approved4_By_Date			=		NULL
		,	Is_Approved4				=		NULL
		,	Is_Last_Approved			=		NULL
		 
	    WHERE 1=1
		AND BPO_ID = @p_BPO_ID
             
  END --1