IF OBJECTPROPERTY(OBJECT_ID('SP_RECIPE_MASTER_UPDATE_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_RECIPE_MASTER_UPDATE_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Recipe Master.

AA = Azhar Ayub
ZA = Zuhair Ali
MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       02-08-2018       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_RECIPE_MASTER_UPDATE_DATA] 
( 
	@Recipe_ID						BIGINT = NULL,
	@Recipe_Category_ID				BIGINT = NULL,
	@Recipe_Cuisine_ID				BIGINT = NULL,
	@Department_ID					BIGINT = NULL,
	@Property_ID					BIGINT = NULL,
	@Restaurant_ID					BIGINT,
	@Category_ID					BIGINT,
	@Comment						NVARCHAR(Max),
	@Recipe_Yield					DECIMAL(18,2),
	@Units_of_Measurement           NVARCHAR(10),
	@Portion_Size					MONEY,
	@Number_of_Portion				MONEY,
	@Weight							DECIMAL(18,2),
	@Weight_UoM						NVARCHAR(10),
	@Production_Item_ID				NVARCHAR(100),
	@Net_Weight						Decimal(18,2),
	@Production_Loss				MONEY,
	@Sale_Price						MONEY,
	@Modified_By_ID					BIGINT,
	@Recipe_Title                   NVARCHAR(255),
	@IsActive                       bit,
	@ImageURL                       nvarchar(500),
	@Recipe_Item_Detail             Recipe_Item_Detail READONLY 
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @tState NVARCHAR(MAX)
			,		@RecipeID NVARCHAR(20),@VWeight money
			,       @Count int = 0
			
		BEGIN TRY
		 BEGIN

		    BEGIN TRANSACTION
				
				SELECT @RecipeID = Recipe_ID FROM @Recipe_Item_Detail

				UPDATE RECIPE_MASTER
				SET				
				Recipe_Category_ID				=				@Recipe_Category_ID
			,	Recipe_Cuisine_ID				=				@Recipe_Cuisine_ID
			,	Department_ID					=				@Department_ID
			,	Property_ID						=				@Property_ID
			,	Restaurant_ID					=				@Restaurant_ID
			,	Category_ID						=				@Category_ID
			,	Comment							=				@Comment
			,	Recipe_Yield					=				@Recipe_Yield
			,	Units_of_Measurement			=				@Units_of_Measurement
			,	Portion_Size					=				@Portion_Size
			,	Number_of_Portion				=				@Number_of_Portion
			,	Weight							=				@Weight
			,	Portion_UoM						=				@Weight_UoM
			,	Production_Item_ID				=				@Production_Item_ID
			,	Net_Weight						=				@Net_Weight
			,	Production_Loss					=				@Production_Loss
			,	Sale_Price						=				@Sale_Price
			,	Modified_By_ID					=				@Modified_By_ID
			,	Modified_Date					=				GETDATE()
			,	Recipe_Title					=				UPPER(@Recipe_Title)
			,   Is_Active                       =               @IsActive
			,  ImageURL                        =               @ImageURL
				WHERE 1=1
				AND Recipe_ID					=				@Recipe_ID

				IF @RecipeID IS NOT NULL
				BEGIN
					
					DELETE Recipe_Item_Detail
					WHERE 1=1
					AND Recipe_ID = @Recipe_ID

					 
				
					INSERT INTO Recipe_Item_Detail
					(
							Recipe_ID
						,	Ingredient_Type_ID
						,	Item_ID
						,	Quantity
						,	Stand_Portion_UoM
						,	Weight
						,	Loss_Percentage
						,	Actual_Quantity
						,	Comment
						,	Is_Active
						,	Parent_Recipe_ID
						,	Created_By_ID
						,	Created_Date ,BaseUnit
					)

					SELECT 
							@Recipe_ID
						,	Ingredient_Type_ID
						,	Item_ID
						,	POT_Quantity
						,	 Stand_Portion_UoM
						,	Weight
						,	Loss_Percentage
						,	Actual_Quantity
						,	Comment
						,	1
						,	0
						,	@Modified_By_ID
						,	GETDATE(),BaseUnit

				   FROM @Recipe_Item_Detail rid
				  


			

				END

				--select * from RECIPE_MASTER where Recipe_ID = 6
				  		  
			  select @VWeight=  sum(Weight)
			  from Recipe_Item_Detail
			  WHERE  Recipe_ID= @Recipe_ID

			  Update RECIPE_MASTER
			  SET Net_Weight = @VWeight
			  WHERE 1=1
			  and Recipe_ID=  @Recipe_ID
			COMMIT TRANSACTION

			END	
		END TRY

BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
			ROLLBACK TRANSACTION
END CATCH

END --1