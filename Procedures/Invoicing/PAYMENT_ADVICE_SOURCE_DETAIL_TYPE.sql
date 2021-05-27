USE [PSL]
GO

/****** Object:  UserDefinedTableType [dbo].[PAYMENT_ADVICE_SOURCE_DETAIL]    Script Date: 7/17/2018 11:31:10 AM ******/
CREATE TYPE [dbo].[PAYMENT_ADVICE_SOURCE_DETAIL] AS TABLE(
	[Unique_ID] [int] NOT NULL,
	[Source_Ref_ID] [nvarchar](20) NOT NULL,
	[Receipt_ID] [nvarchar](20) NOT NULL
)
GO


