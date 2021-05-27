IF OBJECTPROPERTY(object_id('SP_UPDATE_SETUP_CREDIT_TERM'), N'IsProcedure') = 1
DROP PROCEDURE SP_UPDATE_SETUP_CREDIT_TERM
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

CREATE PROCEDURE [dbo].[SP_UPDATE_SETUP_CREDIT_TERM]
(   @p_CreditTermID       int
   ,@p_Days		           bigint
   ,@p_Description         nvarchar(250)
   ,@p_Modified_By_ID      nvarchar(100)
  
)
AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE        @tState Nvarchar(Max)
			
		BEGIN TRY
		 BEGIN
		   BEGIN Transaction
			BEGIN 

				 UPDATE SETUP_CREDIT_TERMS
				  SET CreaditDays    = @p_Days
				  ,   Description    = @p_Description 
				  ,   Modified_By_ID = @p_Modified_By_ID
				  ,   Modified_Date  = GETDATE()
				 WHERE 1=1
				 AND CreditTermID = @p_CreditTermID
				 	 
				 
			END
 
			Commit Transaction		

			 
			END	
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END --1