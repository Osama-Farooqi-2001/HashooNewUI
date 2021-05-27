USE [HHL]
GO

/****** Object:  UserDefinedTableType [dbo].[PURCHASE_ORDER_ITEM_DETAIL]    Script Date: 2/19/2021 9:42:30 am ******/
CREATE TYPE [dbo].[PURCHASE_ORDER_ITEM_DETAIL] AS TABLE(
	[SNO] [int] NULL,
	[PO_Item_Detail_ID] [int] NULL,
	[Source_Transaction_ID] [nvarchar](max) NULL,
	[MPR_Item_Detail_ID] [nvarchar](max) NULL,
	[AMR_Item_Detail_ID] [nvarchar](max) NULL,
	[Item_ID] [nvarchar](max) NULL,
	[Category_Name] [nvarchar](max) NULL,
	[Item_Name] [nvarchar](max) NULL,
	[Item_Description] [nvarchar](max) NULL,
	[Requested_Quantity] [int] NULL,
	[Unordered_Quantity] [int] NULL,
	[Ordered_Quantity] [int] NULL,
	[Unit_Price] Decimal(18,2) NULL,
	[Tax_Rate] [money] NULL,
	[TotalPer] [money] NULL,
	[TotalTaxValue] Decimal(18,2) NULL,
	[Total_Amount] Decimal(18,2) NULL,
	[Net_Amount] Decimal(18,2) NULL,
	[Branch_Name] [nvarchar](max) NULL,
	[MeasurementType] [nvarchar](255) NULL,
	[PhoneNo] [int] NULL,
	[Department_ID] [int] NULL
)
GO


