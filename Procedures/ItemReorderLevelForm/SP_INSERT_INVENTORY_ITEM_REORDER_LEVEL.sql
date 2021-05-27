IF OBJECTPROPERTY(OBJECT_ID('SP_INSERT_INVENTORY_ITEM_REORDER_LEVEL'), N'IsProcedure') = 1
DROP PROCEDURE SP_INSERT_INVENTORY_ITEM_REORDER_LEVEL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Insert Item Reorder Level.

MO = MUHAMMAD OWAIS


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        27-11-2019       MO	Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_INSERT_INVENTORY_ITEM_REORDER_LEVEL]

	@Property					    BIGINT
,	@ItemGroup						BIGINT
,	@Make_ID						BIGINT
,	@Active							BIT
,	@Item_Stock_Level			    SETUP_ITEM_STOCK_LEVEL_DETAIL readonly
AS

	BEGIN --1

		SET NOCOUNT ON
			DECLARE @tState NVARCHAR(Max)

		BEGIN TRY
		 BEGIN
		  BEGIN Transaction
		   
			  BEGIN 

					DELETE FROM SETUP_ITEM_STOCK_LEVEL_MASTER
					WHERE 1 = 1
					AND Property_ID = @Property
					AND Category_ID = @ItemGroup


					INSERT INTO [SETUP_ITEM_STOCK_LEVEL_MASTER]
					(
						Property_ID,
						Category_ID,
						Item_ID,
						Minimum_Level,
						Reorder_Level,
						Maximum_Level,
						Prepared_By_ID,
						Prepared_Date,
						Is_Active
					)
						SELECT 
						@Property,
						@ItemGroup,
						Item_ID,
						Minimum_Level,
						Reorder_Level,
						Maximum_Level,
						@Make_ID,
						GETDATE(),
						@Active
						FROM @Item_Stock_Level
						WHERE 1=1
						/* To Insert Only Those Values in The Database Where Minimum, Reorder and Maximum Level is Greater Then Zero. */
						AND (Minimum_Level > 0 OR Reorder_Level > 0 OR Maximum_Level > 0)
			  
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