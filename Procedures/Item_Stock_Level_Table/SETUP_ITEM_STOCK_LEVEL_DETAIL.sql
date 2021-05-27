IF OBJECTPROPERTY(OBJECT_ID('SETUP_ITEM_STOCK_LEVEL_DETAIL'), N'IsUserTable') = 1
DROP TYPE  SETUP_ITEM_STOCK_LEVEL_DETAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/****** Object:  UserDefinedTableType [dbo].[RECEIPT_DETAIL]    Script Date: 11/27/2019 3:50:35 PM ******/
CREATE TYPE [dbo].[SETUP_ITEM_STOCK_LEVEL_DETAIL] AS TABLE(
	[Item_ID] [nvarchar](50) NULL,
	[Minimum_Level] [money] NULL,
	[Reorder_Level] [money] NULL,
	[Maximum_Level] [money] NULL
)
GO
