IF OBJECTPROPERTY(object_id('SP_INSERT_SETUP_GENERAL_TERM'), N'IsProcedure') = 1
DROP PROCEDURE SP_INSERT_SETUP_GENERAL_TERM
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

CREATE PROCEDURE [dbo].[SP_INSERT_SETUP_GENERAL_TERM]
(
    @p_Terms				nvarchar(Max)
   ,@p_Description			nvarchar(Max)
   ,@p_Isactive				bit
   ,@p_Created_By_ID		nvarchar(100)
   ,@Is_Default				bit
)
AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @IdentityID int
			,       @tState Nvarchar(Max)
		BEGIN TRY
		 BEGIN
		   BEGIN Transaction
			BEGIN 
					INSERT INTO SETUP_GENERAL_TERMS
					(
					   Terms
					  ,Description
					  ,Isactive
					  ,Created_By_ID
					  ,Created_Date
					  ,Is_Default
					)
					VALUES
					(
					   @p_Terms
					  ,@p_Description
					  ,@p_Isactive
					  ,@p_Created_By_ID
					  ,GETDATE()
					  ,@Is_Default
					)
				    
					Set @IdentityID = @@identity
				END
 
			Commit Transaction		

					SELECT @IdentityID
						
			 
			END	
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END --1