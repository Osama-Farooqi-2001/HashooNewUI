IF OBJECTPROPERTY(object_id('SP_PURCHASE_ORDER_ISCLOSED_UPDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_PURCHASE_ORDER_ISCLOSED_UPDATE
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
CREATE PROCEDURE [dbo].[SP_PURCHASE_ORDER_ISCLOSED_UPDATE]
(
	@Purchase_Order_ID			bigint,
	@p_IsClosed     bit,
	@p_LoginUser_ID int	
	 
	
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE     @tState Nvarchar(Max)

		BEGIN TRY
		 BEGIN
		   
		   BEGIN TRANSACTION
				
			BEGIN 			

			  UPDATE PURCHASE_ORDER_MASTER
			  SET Is_Closed = @p_IsClosed
			  ,   Is_Closed_By = @p_LoginUser_ID
			  ,   Is_Closed_Date = getdate()
			  ,	  Is_Manual_Closed = 1
			  WHERE 1=1
			  AND Purchase_Order_ID = @Purchase_Order_ID
	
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

 


