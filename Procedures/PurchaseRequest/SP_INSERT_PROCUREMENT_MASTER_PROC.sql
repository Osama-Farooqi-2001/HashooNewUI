IF OBJECTPROPERTY(object_id('SP_INSERT_PROCUREMENT_MASTER'), N'IsProcedure') = 1
DROP PROCEDURE SP_INSERT_PROCUREMENT_MASTER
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
CREATE PROCEDURE [dbo].[SP_INSERT_PROCUREMENT_MASTER]
(
	 @Transaction_ID             Nvarchar(100)	
	,@User_ID                    Nvarchar(100) 
	,@ActivityType_ID            int
	,@Reason_ID                  int
	,@Sent_Comments              NVarchar(Max)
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
				 SELECT @Purchase_Order_ID = Purchase_Order_ID 
				 FROM PURCHASE_ORDER_MASTER
				 WHERE 1=1
				 ANd Transaction_ID = @Transaction_ID

				 SELECT @Employee_ID = Employee_ID
				 FROM SETUP_EMPLOYEE_PERSONAL_MASTER
				 WHERE 1=1
				 AND User_ID = @User_ID
			BEGIN 			
			   ;WitH GetallDatabyPoTransaction as (Select Source_Transaction_ID from PURCHASE_ORDER_SOURCE_DETAIL
													WHERE 1=1
													AND Purchase_Order_ID = @Purchase_Order_ID)
												
												
																					
						INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR
						(User_ID
						,Transaction_ID
						,Form_ID
						,ActivityType_ID
						,Activity_Date
						,Sent_To
						,Send_Date
						,Sent_Comments
						,Reason_ID
						,Sent_To_Type)


						SELECT @User_ID
						,     amr.Administrative_Material_Requisition_ID
						,     102
						,     @ActivityType_ID
						,     GETDATE()
						,     @Employee_ID
						,     GETDATE()
						,     @Sent_Comments
						,     @Reason_ID
						,     'E'
						FROM GetallDatabyPoTransaction src
						INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER amr ON amr.Transaction_ID = src.Source_Transaction_ID
						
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
