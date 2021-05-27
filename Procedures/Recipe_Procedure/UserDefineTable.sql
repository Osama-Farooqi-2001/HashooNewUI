USE [HHL]
GO

/****** Object:  UserDefinedTableType [dbo].[Recipe_Item_Detail]    Script Date: 7/15/2020 10:12:52 AM ******/
CREATE TYPE [dbo].[Recipe_Item_Detail] AS TABLE(
	[Recipe_Item_Detail_ID] [bigint] NULL,
	[Recipe_ID] [bigint] NULL,
	[Ingredient_Type_ID] [int] NULL,
	[Item_ID] [nvarchar](100) NULL,
	[Item_Name] [nvarchar](100) NULL,
	[Item_Group_Name] [nvarchar](100) NULL,
	[Category_ID] [int] NULL,
	[POT_Quantity] [decimal](18, 2) NULL,
	[Stand_Portion_UoM] [int] NULL,
	[UOM] [nvarchar](100) NULL,
	[Weight] [decimal](18, 2) NULL,
	[Cost_of_Sale] [decimal](18, 2) NULL,
	[Loss_Percentage] [int] NULL,
	[Actual_Quantity] [decimal](18, 2) NULL,
	[Comment] [nvarchar](255) NULL,
	[UnitPrice] [decimal](18, 2) NULL,
	[BaseUnit] [nvarchar](20) NULL,
	[COSPer] [decimal](18, 2) NULL
)
GO


