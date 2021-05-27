USE [PSL]
GO

/****** Object:  UserDefinedTableType [dbo].[SETUP_CATALOG_ITEM_DETAIL]    Script Date: 5/4/2018 3:58:16 PM ******/
CREATE TYPE [dbo].[SETUP_CATALOG_ITEM_DETAIL] AS TABLE(
	[Catalog_Item_Detail_ID] [int] NULL,
	[CATALOG_ID] [int] NULL,
	[ITEM_ID] [nvarchar](50) NULL,
	[DESCRIPTION] [nvarchar](2000) NULL,
	[UNIT_PRICE] [money] NULL,
	[DAYS] [int] NULL,
	[ITEMISACTIVE] [nvarchar](255) NULL,
	[PREPAREDBYID] [int] NULL,
	[DEACTIVATIONREASON] [nvarchar](255) NULL,
	[Item_Name] [nvarchar](255) NULL
)
GO


