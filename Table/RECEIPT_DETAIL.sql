USE [HHL]
GO

/****** Object:  UserDefinedTableType [dbo].[RECEIPT_DETAIL]    Script Date: 2/19/2021 9:42:35 am ******/
CREATE TYPE [dbo].[RECEIPT_DETAIL] AS TABLE(
	[Receipt_Master_ID] [int] NULL,
	[SNo] [nvarchar](30) NULL,
	[IsSerialized] [nvarchar](30) NULL,
	[Item_ID] [nvarchar](50) NULL,
	[Ordered_Quantity] [int] NULL,
	[Item_Name] [nvarchar](max) NULL,
	[Stock_Item] [nvarchar](30) NULL,
	[Description] [nvarchar](max) NULL,
	[Unit_Price] decimal(18,2) NULL,
	[Total_Value] decimal(18,2) NULL,
	[POBalanceQty] [money] NULL,
	[iReceived_Qty] [money] NULL,
	[SerialNo] [nvarchar](30) NULL,
	[Tolerance_Quantity] [money] NULL,
	[Rejected_Qty] [money] NULL,
	[GstTax] [decimal](18, 2) NULL,
	[Remarks] [nvarchar](500) NULL,
	[Measurement_Type] [nvarchar](30) NULL,
	[Manufacturing_Date] [nvarchar](50) NULL,
	[Expiry_Date] [nvarchar](50) NULL,
	[Warranty_Period] [nvarchar](100) NULL,
	[Over_Group_Category] [nvarchar](100) NULL,
	[PO_item_Detail_ID] [nvarchar](100) NULL,
	[PO_Transaction_ID] [nvarchar](100) NULL
)
GO


