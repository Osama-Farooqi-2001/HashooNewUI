IF OBJECTPROPERTY(OBJECT_ID('RECEIPT_DETAIL'), N'IsUserTable') = 1
DROP TYPE  RECEIPT_DETAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/****** Object:  UserDefinedTableType [dbo].[RECEIPT_DETAIL]    Script Date: 1/23/2019 3:50:35 PM ******/
CREATE TYPE [dbo].[RECEIPT_DETAIL] AS TABLE(
	[Receipt_Master_ID] [int] NULL,
	[SNo] [nvarchar](30) NULL,
	[IsSerialized] [nvarchar](30) NULL,
	[Item_ID] [nvarchar](50) NULL,
	[Ordered_Quantity] [int] NULL,
	[Item_Name] [nvarchar](max) NULL,
	[Description] [nvarchar](max) NULL,
	[Unit_Price] [money] NULL,
	[Total_Value] [money] NULL,
	[POBalanceQty] [money] NULL,
	[iReceived_Qty] [money] NULL,
	[SerialNo] [nvarchar](30) NULL,
	[Tolerance_Quantity] [money] NULL,
	[Rejected_Qty] [money] NULL,
	[Remarks] [nvarchar](500) NULL,
	[Measurement_Type] [nvarchar](30) NULL,
	[Manufacturing_Date] [datetime] NULL,
	[Expiry_Date] [datetime] NULL,
	[Warranty_Period] [nvarchar](100) NULL,
	[Over_Group_Category] [nvarchar](100) NULL,
	[PO_item_Detail_ID] [nvarchar](100) NULL,
	[PO_Transaction_ID] [nvarchar](100) NULL
)
GO
