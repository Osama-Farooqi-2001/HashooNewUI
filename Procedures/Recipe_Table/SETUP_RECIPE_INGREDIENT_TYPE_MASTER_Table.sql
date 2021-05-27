CREATE TABLE [dbo].[SETUP_RECIPE_INGREDIENT_TYPE_MASTER](
	[Ingredient_Type_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Ingredient_Type] nvarchar(15) NOT NULL, 
	[Is_Active] bit  NULL,
	 
	 
) ON [PRIMARY]
GO