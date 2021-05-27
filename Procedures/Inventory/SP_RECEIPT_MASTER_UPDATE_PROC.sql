IF OBJECTPROPERTY(object_id('SP_RECEIPT_MASTER_UPDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_RECEIPT_MASTER_UPDATE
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
CREATE PROCEDURE [dbo].[SP_RECEIPT_MASTER_UPDATE]
(
	 
	@Receipt_Master_ID					int,
	@Checked_By       					nvarchar(100), 
	@Modified_By_ID						varchar(50) = NULL
	
	 
	 
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE     @tState Nvarchar(Max)

		BEGIN TRY
		 BEGIN
		   BEGIN Transaction
				
			BEGIN 			

						UPDATE receipt_master
						SET
							Checked_By = @Checked_By,
							Checked_Date = GetDate(),
							Edit_By      = @Modified_By_ID,
							Edit_Date    = GetDate()
							WHERE 1=1
						AND	Receipt_Master_ID = @Receipt_Master_ID
	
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
