IF OBJECTPROPERTY(object_id('SP_UPDATE_UNCLOSED_PR'), N'IsProcedure') = 1
DROP PROCEDURE SP_UPDATE_UNCLOSED_PR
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
CREATE PROCEDURE [dbo].[SP_UPDATE_UNCLOSED_PR]
(
	 @Transaction_ID             Nvarchar(100)	
	 ,@User_ID                   nvarchar(100)
	 ,@Sent_Comments             Nvarchar(255)
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE     @tState Nvarchar(Max)
			,           @Purchase_Order_ID int
			,           @Employee_ID       int

		

		BEGIN TRY
		 BEGIN
		   BEGIN Transaction
		         SELECT @Employee_ID = Employee_ID
				 FROM SETUP_EMPLOYEE_PERSONAL_MASTER
				 WHERE 1=1
				 AND user_id = @User_ID
				 SELECT @Purchase_Order_ID = Purchase_Order_ID 
				 FROM PURCHASE_ORDER_MASTER
				 WHERE 1=1
				 ANd Transaction_ID = @Transaction_ID

				 
			BEGIN 			
			   ;WitH GetallDatabyPoTransaction as (Select Source_Transaction_ID from PURCHASE_ORDER_SOURCE_DETAIL
													WHERE 1=1
													AND Purchase_Order_ID = @Purchase_Order_ID)
												
												
						UPDATE ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER
						SET Is_Closed = 0, Is_Closed_By = null,Is_Closed_Date= null
						WHERE 1=1
						AND Transaction_ID IN (SELECT Source_Transaction_ID from GetallDatabyPoTransaction)
						
				--insert into PROCUREMENT_SYSTEM_ACTIVITIES_MASTER(
				--User_ID
				--,Transaction_ID
				--,Form_ID
				--,ActivityType_ID
				--,Activity_Date
				--,Sent_To
				--,Send_Date
				--,Sent_Comments
				--,Reason_ID
				--,Sent_To_Type
				--)
				--Values(@User_ID,@Purchase_Order_ID,82,21,GetDate(),@Employee_ID,GetDate(),@Sent_Comments,14,'S')
			END	 
		COMMIT TRANSACTION		

		 END
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END --1
