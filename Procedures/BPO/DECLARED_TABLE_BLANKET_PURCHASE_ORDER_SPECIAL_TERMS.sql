USE [PSL]
GO

CREATE TYPE [dbo].[BLANKET_PURCHASE_ORDER_SPECIAL_TERMS] AS TABLE
(
	[BPO_Special_Terms_Detail_ID] [int] NULL,	
	[Special_Payment_Terms] [nvarchar](4000) NULL,
	[Checked] [bit] NULL,
	[tEnabled] [bit] NULL	
)
GO