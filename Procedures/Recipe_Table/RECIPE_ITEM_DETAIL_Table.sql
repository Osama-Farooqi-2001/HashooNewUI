CREATE TABLE [dbo].[RECIPE_ITEM_DETAIL](
	[Recipe_Item_Detail_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Recipe_ID] int NOT NULL, 
	[Ingredient_Type_ID] int  NULL, 
	[Item_ID] bigint NOT NULL, 
	[Quantity] money NULL, 
	[Stand_Portion_UoM] int NULL, 
	[Weight] money NULL, 
	[Loss_Percentage] money NULL, 
	[Actual_Quantity] money NULL, 
	[Comment] nvarchar(max)  NULL, 
	[Is_Active] bit  NULL,
	[Created_By_ID] int,
	[Created_Date] datetime,
	[Modify_by_ID] int,
	[Modify_Date] Datetime 
	 
) ON [PRIMARY]
GO