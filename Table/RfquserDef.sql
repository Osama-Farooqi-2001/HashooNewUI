 

/****** Object:  UserDefinedTableType [dbo].[RFQ_SUPPLIER_ITEM_RESPONSE_DETAIL]    Script Date: 3/18/2020 12:13:57 PM ******/
CREATE TYPE [dbo].[RFQ_SUPPLIER_ITEM_RESPONSE_DETAIL] AS TABLE(
	[RFQ_ID] [bigint] NOT NULL,
	[RFQ_ITEM_DETAIL_ID] [bigint] NOT NULL,
	[Supplier_ID] [bigint] NOT NULL,
	[Unit_Price] [money] NOT NULL,
	[Remarks] [varchar](250) NOT NULL,
	[Alternate_price] [money] NULL,
	[Additional_Cost] [money] NULL
)
GO

/****** Object:  UserDefinedTableType [dbo].[RFQ_SUPPLIER_QUESTION_RESPONSE_DETAIL]    Script Date: 3/18/2020 12:13:57 PM ******/
CREATE TYPE [dbo].[RFQ_SUPPLIER_QUESTION_RESPONSE_DETAIL] AS TABLE(
	[RFQ_ID] [bigint] NOT NULL,
	[RFQ_Question_Detail_ID] [bigint] NOT NULL,
	[Supplier_ID] [bigint] NOT NULL,
	[Response] [text] NOT NULL,
	[Remarks] [varchar](255) NULL
)
GO

