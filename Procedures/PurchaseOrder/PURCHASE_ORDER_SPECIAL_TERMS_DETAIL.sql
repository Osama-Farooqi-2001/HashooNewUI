

/****** Object:  UserDefinedTableType [dbo].[PURCHASE_ORDER_SPECIAL_TERMS_DETAIL]    Script Date: 12/28/2021 4:57:59 PM ******/
CREATE TYPE [dbo].[PURCHASE_ORDER_SPECIAL_TERMS_DETAIL] AS TABLE(
	[Special_Terms_ID] [int]  NULL,
	[Special_Terms] [nvarchar](4000)  NULL,
	[Checked] [bit]  NULL,
	[tEnabled] [bit]  NULL
)
GO


