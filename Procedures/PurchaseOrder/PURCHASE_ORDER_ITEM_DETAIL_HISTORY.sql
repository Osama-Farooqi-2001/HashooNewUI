
/****** Object:  Table [dbo].[PURCHASE_ORDER_ITEM_DETAIL_HISTORY]    Script Date: 4/20/2018 5:35:45 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[PURCHASE_ORDER_ITEM_DETAIL_HISTORY](
	[PO_Item_Detail_History_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[PO_Item_Detail_ID] [bigint] NOT NULL,
	[Purchase_Order_ID] [bigint] NOT NULL,
	[Source_Transaction_ID] [varchar](20) NOT NULL,
	[MPR_Item_Detail_ID] [bigint] NULL,
	[AMR_Item_Detail_ID] [bigint] NULL,
	[Item_ID] [varchar](50) NOT NULL,
	[Item_Description] [text] NULL,
	[Quantity] [money] NULL,
	[Unit_Price] [money] NOT NULL,
	[Tax_Rate] [money] NOT NULL,
	[Estimated_Landed_Cost] [money] NULL,
	[FED_Rate] [money] NOT NULL,
	[Department_Detail_Id] [bigint] NULL,
	[From_Series] [varchar](50) NULL,
	[To_Series] [varchar](50) NULL,
 CONSTRAINT [PK_PURCHASE_ORDER_ITEM_DETAIL_HISTORY] PRIMARY KEY CLUSTERED 
(
	[PO_Item_Detail_History_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO



