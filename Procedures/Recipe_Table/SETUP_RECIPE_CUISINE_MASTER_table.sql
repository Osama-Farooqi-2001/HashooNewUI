
CREATE TABLE [dbo].[SETUP_RECIPE_CUISINE_MASTER](
	[Recipe_Cuisine_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Recipe_Cuisine] nvarchar(100) NOT NULL,
	[Is_Active] [bit] not NULL,
	[Created_By_ID] [int] not NULL,
	[Created_Date] [datetime] not NULL,
	[Modified_By_ID] [int] NULL,
	[Modified_Date] [datetime] NULL,
	 
) ON [PRIMARY]
GO