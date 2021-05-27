USE [PSL]
GO

/****** Object:  UserDefinedTableType [dbo].[PAYMENT_ADVICE_ATTACHMENT_DETAIL]    Script Date: 7/19/2018 5:27:41 PM ******/
DROP TYPE [dbo].[PAYMENT_ADVICE_ATTACHMENT_DETAIL]
GO

/****** Object:  UserDefinedTableType [dbo].[PAYMENT_ADVICE_ATTACHMENT_DETAIL]    Script Date: 7/19/2018 5:27:41 PM ******/
CREATE TYPE [dbo].[PAYMENT_ADVICE_ATTACHMENT_DETAIL] AS TABLE(
	[SNO] [int] NULL,
	[Sales_Tax_Invoice_ID] [int] NULL,
	[Attachment] [nvarchar](250) NULL,
	[Attachment_Ref_No] [nvarchar](20) NULL
)
GO


