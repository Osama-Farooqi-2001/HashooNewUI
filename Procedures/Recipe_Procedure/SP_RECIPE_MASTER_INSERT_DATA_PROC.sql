IF OBJECTPROPERTY(object_id('SP_RECIPE_MASTER_INSERT_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_RECIPE_MASTER_INSERT_DATA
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
CREATE PROCEDURE [dbo].[SP_RECIPE_MASTER_INSERT_DATA] 
( 
	@Recipe_Category_ID				BIGINT = NULL,
	@Recipe_Cuisine_ID				BIGINT = NULL,
	@Department_ID					BIGINT = NULL,
	@Property_ID					BIGINT = NULL,
	@Restaurant_ID					BIGINT,
	@Category_ID					BIGINT,
	@Comment						Nvarchar(Max),
	@Recipe_Yield					Decimal(18,2),
	@Units_of_Measurement           Nvarchar(10),
	@Portion_Size					money,
	@Number_of_Portion				money,
	@Weight							Decimal(18,2),
	@Weight_UoM						Nvarchar(10),
	@Production_Item_ID				Nvarchar(100),
	@Net_Weight						Decimal(18,2),
	@Production_Loss				money,
	@Sale_Price						money,
	@Created_By_ID					BIGINT,
	@Recipe_Title                   Nvarchar(255),
	@ImageURL	                   Nvarchar(500),
	@Recipe_Item_Detail             Recipe_Item_Detail ReadOnly 
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @IdentityID BIGINT
			,       @tState NVARCHAR(Max)
			,       @TransactionID NVARCHAR(Max)
			,       @FiscalYear VARCHAR(10)
			,		@Prefix VARCHAR(5) ,@VWeight Money

		BEGIN TRY
		 BEGIN
		   BEGIN Transaction
				   /* getting 0809 into fiscalyear */
				  SELECT  @FiscalYear= RIGHT(YEAR(MAX(Start_Date)), 2) + RIGHT(YEAR(MAX(End_Date)), 2) 
				  FROM SETUP_FINANCIAL_YEAR_MASTER
				  WHERE Getdate() BETWEEN Start_Date and End_Date

             

				 SELECT @Prefix = Prefix FROM [ERPMembership].[dbo].[MEMBERSHIP_COMPANIES]
				 WHERE 1=1
				 AND CompanyID = (SELECT Company_ID FROM SETUP_BRANCH_MASTER
								 WHERE 1=1
								 AND Branch_ID = @Property_ID)
				
				  /* getting MPR080900001 into TransactionID */
				 SELECT @TransactionID = (@Prefix+'RC'+@FiscalYear+SUBSTRING(CONVERT(VARCHAR,10000001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,12,10)) END)),3,10))  
				   From RECIPE_MASTER where SUBSTRING(Transaction_ID, 6 ,4) =@FiscalYear
 
 
			  BEGIN 
					INSERT INTO RECIPE_MASTER
					(
						Transaction_ID,
						Recipe_Category_ID,
						Recipe_Cuisine_ID,
						Department_ID,
						Property_ID,
						Restaurant_ID,
						Category_ID,
						Comment,
						Recipe_Yield,
						Units_of_Measurement,
						Portion_Size,
						Number_of_Portion,
						Weight,
						Portion_UoM,
						Production_Item_ID,
						Production_Loss,
						Sale_Price,
						Created_By_ID,
						Created_Date,
						Recipe_Title,
						is_active,
						Net_Weight,ImageURL

					)
					VALUES
					(
						@TransactionID,
						@Recipe_Category_ID,
						@Recipe_Cuisine_ID,
						@Department_ID,
						@Property_ID,
						@Restaurant_ID,
						@Category_ID,
						@Comment,
						@Recipe_Yield,
						@Units_of_Measurement,
						@Portion_Size,
						@Number_of_Portion,
						@Weight,
						@Weight_UoM,
						@Production_Item_ID,
					
						@Production_Loss,
						@Sale_Price,
						@Created_By_ID,
						Getdate(),
						UPPER(@Recipe_Title)
						,1,@Net_Weight ,@ImageURL
					)
				    
					Set @IdentityID = @@identity
			  END

              BEGIN
			   

				   INSERT INTO Recipe_Item_Detail(
					Recipe_ID,
					Ingredient_Type_ID,
					Item_ID,
					Quantity,
					Stand_Portion_UoM,
					Weight,
					Loss_Percentage,
					Actual_Quantity,
					Comment,
					Is_Active,
					Parent_Recipe_ID,
					Created_By_ID,  
					Created_Date ,BaseUnit
					)

				SELECT 
				    @IdentityID,
					Ingredient_Type_ID,
					Item_ID,
					POT_Quantity,
					Stand_Portion_UoM,
					Weight,
					Loss_Percentage,
					Actual_Quantity,
					Comment,
					1,
					0,
					@Created_By_ID,
					Getdate() ,BaseUnit
		       FROM @Recipe_Item_Detail rid
			 ----  inner join SETUP_ITEM_MEASURMENT_TYPE simt ON simt.Measurment_Type_Name = rid.Stand_Portion_UoM
			 END
			  
			  select @VWeight=  sum(Weight)
			  from Recipe_Item_Detail
			  WHERE  Recipe_ID= @IdentityID

			  Update RECIPE_MASTER
			  SET Net_Weight = @VWeight
			  WHERE 1=1
			  and Recipe_ID=  @IdentityID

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