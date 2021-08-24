USE [PSL]
GO

CREATE TYPE [dbo].[BLANKET_PURCHASE_ORDER_ATTACHMENT_DETAIL] AS TABLE
(
	[BPO_Attachment_ID] [int] NULL,
	[BPO_Attachment_Type_ID] [int] NULL,
	[BPO_Attachment_Type_Name] [nvarchar](255) NULL,
	[Attachment] [nvarchar](500) NULL,
	[Attachment_Ref_No] [nvarchar](500) NULL,
	[Is_Supplier_Visible] [bit]
)
GO