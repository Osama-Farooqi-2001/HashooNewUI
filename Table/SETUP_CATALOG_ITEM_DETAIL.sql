USE [HHL]
GO

/****** Object:  UserDefinedTableType [dbo].[SETUP_CATALOG_ITEM_DETAIL]    Script Date: 2/19/2021 9:42:42 am ******/
CREATE TYPE [dbo].[SETUP_CATALOG_ITEM_DETAIL] AS TABLE(
	[Catalog_Item_Detail_ID] [int] NULL,
	[CATALOG_ID] [int] NULL,
	[ITEM_ID] [nvarchar](50) NULL,
	[DESCRIPTION] [nvarchar](2000) NULL,
	[UNIT_PRICE] Decimal(18,2) NULL,
	[DAYS] [int] NULL,
	[ITEMISACTIVE] [nvarchar](255) NULL,
	[PREPAREDBYID] [int] NULL,
	[DEACTIVATIONREASON] [nvarchar](255) NULL,
	[Item_Name] [nvarchar](255) NULL
)
GO


