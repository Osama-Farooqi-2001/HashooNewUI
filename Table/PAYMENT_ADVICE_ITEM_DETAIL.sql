USE [HHL]
GO

/****** Object:  UserDefinedTableType [dbo].[PAYMENT_ADVICE_ITEM_DETAIL]    Script Date: 2/19/2021 9:42:24 am ******/
CREATE TYPE [dbo].[PAYMENT_ADVICE_ITEM_DETAIL] AS TABLE(
	[SNO] [int] NOT NULL,
	[Sales_Tax_Invoice_Item_Detail_ID] [int] NOT NULL,
	[Item_ID] [nvarchar](25) NOT NULL,
	[Item_Name] [nvarchar](250) NOT NULL,
	[Quantity] [money] NOT NULL,
	[Unit_Amount] decimal(18,2) NULL,
	[GST_Percentage] [money] NULL,
	[Total_Amount]  decimal(18,2) NULL,
	[Description] [text] NULL,
	[GST_Amount]  decimal(18,2) NULL,
	[Additional_Tax_Percentage] [money] NULL,
	[Additional_Tax_Amount] [money] NULL,
	[Total_Amount_Including_Tax] [money] NULL,
	[Measurement_Type] [nvarchar](20) NULL,
	[Serial_No] [nvarchar](50) NULL
)
GO


