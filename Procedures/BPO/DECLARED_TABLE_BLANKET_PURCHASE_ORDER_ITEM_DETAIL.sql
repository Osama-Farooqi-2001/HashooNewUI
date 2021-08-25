

CREATE TYPE [dbo].[BLANKET_PURCHASE_ORDER_ITEM_DETAIL] AS TABLE
(
	[SNO] [int] NULL,
	[BPO_Detail_ID] [int] NULL,
	[Item_ID] [nvarchar](50) NULL,
	[Item_Name] [nvarchar](255) NULL,
	[Measurement_Type] [nvarchar](100) NULL,
	[Description] [nvarchar](2000) NULL,
	[Expenditure_Type] [nvarchar](25),
	[Stock_Item][nvarchar](25),
	[Is_Perishable][nvarchar](25),
	[Is_Serialized][nvarchar](25),
	[Quantity][decimal](18,2),
	[Unit_Price] [decimal](18, 2) NULL,
	[Total_Price] [decimal](18,2),
	[TAT_Days] [int] NULL,
	[Is_Active] [nvarchar](255) NULL
)
GO


