IF OBJECTPROPERTY(object_id('SP_REMOVE_APPROVAL_AND_SENT_CREATOR'), N'IsProcedure') = 1
DROP PROCEDURE SP_REMOVE_APPROVAL_AND_SENT_CREATOR
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_REMOVE_APPROVAL_AND_SENT_CREATOR](
   
    @p_PRMaterialRequsitionID	bigint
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
		AND IsActive = 1

		SELECT @SentTo = Employee_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE 1=1
		AND User_id = @Sent_To
		AND IsActive = 1
		
		INSERT INTO    PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR(
			 User_ID
			,Transaction_ID
			,Form_ID
			,ActivityType_ID 
			,Activity_Date
			,Sent_To
			,Send_Date
			,Sent_Comments
			,Reason_ID
		)

		VALUES(
		@User_ID
		,@p_PRMaterialRequsitionID
		,102
		,17
		,GETDATE()
		,@SentTo
		,GETDATE()
		,@Sent_Comments
		,10
		)

		UPDATE ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER
		SET 
			Approved1_By_ID  = null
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
		
		,   Approved6_By_ID  = null
		,   Approved6_Date   = null
		,   Approved6_Comment = null	
		
		,   Approved7_By_ID  = null
		,   Approved7_Date   = null
		,   Approved7_Comment = null
		
		,   Approved8_By_ID  = null
		,   Approved8_Date   = null
		,   Approved8_Comment = null

		,   Approved9_By_ID  = null
		,   Approved9_Date   = null
		,   Approved9_Comment = null

		,   Approved10_By_ID  = null
		,   Approved10_Date   = null
		,   Approved10_Comment = null

		,   Approved11_By_ID  = null
		,   Approved11_Date   = null		

		,   Approved12_By_ID  = null
		,   Approved12_Date   = null
		
	WHERE 1=1
	AND Administrative_Material_Requisition_ID = @p_PRMaterialRequsitionID
            
		
			 
  END --1