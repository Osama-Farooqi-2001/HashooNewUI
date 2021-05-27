IF OBJECTPROPERTY(object_id('SP_UPDATE_SETUP_GENERAL_TERM'), N'IsProcedure') = 1
DROP PROCEDURE SP_UPDATE_SETUP_GENERAL_TERM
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

CREATE PROCEDURE [dbo].[SP_UPDATE_SETUP_GENERAL_TERM]
(   @p_GeneralTermID		int
   ,@p_Terms				nvarchar(Max)
   ,@p_Description			nvarchar(Max)
   ,@p_Isactive				bit
   ,@p_Modified_By_ID		nvarchar(100)
   ,@Is_Default				bit
)
AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE        @tState Nvarchar(Max)
			
		BEGIN TRY
		 BEGIN
		   BEGIN Transaction
			BEGIN 

				 UPDATE SETUP_GENERAL_TERMS
				  SET Terms          = @p_Terms
				  ,   Description    = @p_Description 
				  ,   Isactive       = @p_Isactive
				  ,   Modified_By_ID = @p_Modified_By_ID
				  ,   Modified_Date  = GETDATE()
				  ,	  Is_Default	 = @Is_Default

				 WHERE 1=1
				 AND GeneralTermID = @p_GeneralTermID
				 	 
				 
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