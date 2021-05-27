USE [PSL]
GO

/****** Object:  UserDefinedTableType [dbo].[RECEIPT_DETAIL]    Script Date: 7/30/2018 11:45:50 AM ******/
CREATE TYPE [dbo].[RECEIPT_DETAIL] AS TABLE(
	[Receipt_Master_ID] [int] NULL,
	[SNo] [nvarchar](30) NULL,
	[IsSerialized] [nvarchar](30) NULL,
	[Item_ID] [nvarchar](50) NULL,
	[Ordered_Quantity] [int] NULL,
	[Item_Name] [nvarchar](200) NULL,
	[Description] [nvarchar](500) NULL,
	[Unit_Price] [money] NULL,
	[Total_Value] [money] NULL,
	[POBalanceQty] [money] NULL,
	[iReceived_Qty] [int] NULL,
	[SerialNo] [nvarchar](30) NULL,
	[Tolerance_Quantity] [money] NULL,
	[Measurement_Type] [nvarchar](30) NULL,
	[Manufacturing_Date] [datetime] NULL,
	[Expiry_Date] [datetime] NULL,
	[Warranty_Period] [nvarchar](100) NULL,
	[Over_Group_Category] [nvarchar](100) NULL,
	[PO_item_Detail_ID] [nvarchar](100) NULL,
	[PO_Transaction_ID] [nvarchar](100) NULL
)
GO


