IF OBJECTPROPERTY(OBJECT_ID('PAYMENT_ADVICE_ITEM_DETAIL'), N'IsUserTable') = 1
DROP TYPE  PAYMENT_ADVICE_ITEM_DETAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/****** Object:  UserDefinedTableType [dbo].[PAYMENT_ADVICE_ITEM_DETAIL]    Script Date: 1/24/2019 1:26:14 PM ******/
CREATE TYPE [dbo].[PAYMENT_ADVICE_ITEM_DETAIL] AS TABLE(
	[SNO] [int] NOT NULL,
	[Sales_Tax_Invoice_Item_Detail_ID] [int] NOT NULL,
	[Item_ID] [nvarchar](25) NOT NULL,
	[Item_Name] [nvarchar](250) NOT NULL,
	[Quantity] [money] NOT NULL,
	[Unit_Amount] [money] NULL,
	[GST_Percentage] [money] NULL,
	[Total_Amount] [money] NULL,
	[Description] [text] NULL,
	[GST_Amount] [money] NULL,
	[Additional_Tax_Percentage] [money] NULL,
	[Additional_Tax_Amount] [money] NULL,
	[Total_Amount_Including_Tax] [money] NULL,
	[Measurement_Type] [nvarchar](20) NULL,
	[Serial_No] [nvarchar](50) NULL
)
GO


