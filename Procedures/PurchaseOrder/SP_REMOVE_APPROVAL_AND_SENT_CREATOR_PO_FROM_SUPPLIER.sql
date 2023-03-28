IF OBJECTPROPERTY(OBJECT_ID('SP_REMOVE_APPROVAL_AND_SENT_CREATOR_PO_FROM_SUPPLIER'), N'IsProcedure') = 1
DROP PROCEDURE SP_REMOVE_APPROVAL_AND_SENT_CREATOR_PO_FROM_SUPPLIER
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Send Back To The Intitiator From The Supplier End.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       22-02-2022       ZA			  Created.    
   
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_REMOVE_APPROVAL_AND_SENT_CREATOR_PO_FROM_SUPPLIER]
(
   
    @p_POID						bigint
   ,@User_ID                    Nvarchar(255)
   ,@Sent_To                    Nvarchar(255)
   ,@Sent_Comments              Nvarchar(max)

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
		
		INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO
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

		VALUES(
		 @User_ID
		,@p_POID
		,82
		,24
		,GETDATE()
		,@SentTo
		,GETDATE()
		,@Sent_Comments
		,10
		,'E'
		)

		UPDATE PURCHASE_ORDER_MASTER
		SET Approved1_By_ID  = null
		,   Approved1_Date   = null
		,   Approved1_Comment = null
		,   Approved2_By_ID  = null
		,   Approved2_Date   = null
		,   Approved2_Comment = null
		,   Approved3_By_ID  = null
		,   Approved3_Date   = null
		,   Approved3_Comment = null
		,   Approved4_By_ID  = null
		,   Approved4_Date   = null
		,   Approved4_Comment = null
		,   Approved5_By_ID  = null
		,   Approved5_Date   = null
		,   Approved5_Comment = null

		,   PO_Approved6_By_ID  = null
		,   PO_Approved6_Date   = null
		
		,   PO_Approved7_By_ID  = null
		,   PO_Approved7_Date   = null

		,   PO_Approved8_By_ID  = null
		,   PO_Approved8_Date   = null

		,   PO_Approved9_By_ID  = null
		,   PO_Approved9_Date   = null

		,   PO_Approved10_By_ID  = null
		,   PO_Approved10_Date   = null

		,   PO_Approved11_By_ID  = null
		,   PO_Approved11_Date   = null

		,   PO_Approved12_By_ID  = null
		,   PO_Approved12_Date   = null

		,	Is_last_Approval = 0
		,	IsSupplierApproved = NULL
		,	IsSupplierApprovedDate = NULL
			WHERE 1=1
			AND Purchase_Order_ID = @p_POID
             
  END --1