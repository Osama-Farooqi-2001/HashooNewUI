IF OBJECTPROPERTY(object_id('SP_INSERT_SETUP_CREDIT_TERM'), N'IsProcedure') = 1
DROP PROCEDURE SP_INSERT_SETUP_CREDIT_TERM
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

CREATE PROCEDURE [dbo].[SP_INSERT_SETUP_CREDIT_TERM]
(
    @p_Days		           bigint
   ,@p_Description         nvarchar(250)
   ,@p_Created_By_ID       nvarchar(100)
  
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
					INSERT INTO SETUP_CREDIT_TERMS
					(
					   CreaditDays
					  ,Description
					  ,Created_By_ID
					  ,Created_Date
					  
					)
					VALUES
					(
					   @p_Days
					  ,@p_Description
					  ,@p_Created_By_ID
					  ,GETDATE()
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