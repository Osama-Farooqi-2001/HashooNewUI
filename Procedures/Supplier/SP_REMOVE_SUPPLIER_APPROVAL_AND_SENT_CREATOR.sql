IF OBJECTPROPERTY(OBJECT_ID('SP_REMOVE_SUPPLIER_APPROVAL_AND_SENT_CREATOR'), N'IsProcedure') = 1
DROP PROCEDURE SP_REMOVE_SUPPLIER_APPROVAL_AND_SENT_CREATOR
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Send Back Supplier Details

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       28-07-2022       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_REMOVE_SUPPLIER_APPROVAL_AND_SENT_CREATOR]
(
   
    @p_Supplier_Request_Master_ID				BIGINT
   ,@User_ID                    NVARCHAR(55)
   ,@Sent_To                    NVARCHAR(55)
   ,@Sent_Comments              NVARCHAR(max)

)
 
AS
  BEGIN --1
        DECLARE @Userid INT
		,       @SentTo INT

		SELECT @Userid = Employee_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE 1=1
		AND User_ID = @User_ID

		SELECT @SentTo = Employee_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE 1=1
		AND User_ID = @Sent_To
		
		INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST
		(
			 User_ID
		,	Supplier_Request_Master_ID
		,	Transaction_ID
		,	Form_ID
		,	ActivityType_ID 
		,	Activity_Date
		,	Sent_To
		,	Sent_To_Type
		,	Send_Date
		,	Sent_Comments
		,	Reason_ID

		)

		VALUES
		(
		
			@User_ID
		,	@p_Supplier_Request_Master_ID
		,	isnull((select Supplier_ID from Supplier_Request_Master where Supplier_Request_Master_ID=@p_Supplier_Request_Master_ID),0)
		,	25
		,	17
		,	GETDATE()
		,	@SentTo
		,	'E'
		,	GETDATE()
		,	@Sent_Comments
		,	10
		
		)

		UPDATE Supplier_Request_Master
		
		SET 
			Approved1_By  = NULL
		,   Approved1_Date   = NULL
		,	IsApproved_1 = NULL

		,   Approved2_By  = NULL
		,   Approved2_Date   = NULL
		,	IsApproved_2 = NULL

		,   Approved3_By  = NULL
		,   Approved3_Date   = NULL
		,	IsApproved_3 = NULL

		,   Approved4_By  = NULL
		,   Approved4_Date   = NULL
		,	IsApproved_4 = NULL

		,   Approved5_By  = NULL
		,   Approved5_Date   = NULL
		,	IsApproved_5 = NULL

		,   Approved6_By  = NULL
		,   Approved6_Date   = NULL
		,	IsApproved_6 = NULL
			WHERE 1=1
			AND Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID
            		
END --1