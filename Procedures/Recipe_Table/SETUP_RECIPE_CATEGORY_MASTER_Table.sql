
CREATE TABLE [dbo].[SETUP_RECIPE_CATEGORY_MASTER](
	[Recipe_Category_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Recipe_Category] nvarchar(15) NOT NULL,
	[Is_Active] [bit] NULL,
	 
) ON [PRIMARY]
GO


