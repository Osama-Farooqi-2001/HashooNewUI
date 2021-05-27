USE [PSL]
GO

/****** Object:  Table [dbo].[RECEIPT_DETAIL]    Script Date: 5/24/2018 2:02:03 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[RECEIPT_DETAIL](
	[Receipt_Master_ID] int NOT NULL,
	[Item_ID] [nvarchar](50) NOT NULL,
	[Serial_No] [nvarchar](30) NULL,
	[Quantity] [money] NULL,
	[From_Site_ID] [bigint] NULL,
	[To_Site_ID] [bigint] NULL,
	[Item_Nature_ID] [bigint] NULL,
	[Type] [nvarchar](1) NULL,
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Status] [nvarchar](1) NULL,
	[TAX_Rate] [money] NULL,
	[FED_Rate] [money] NULL,
	[Unit_Price] [money] NULL,
	[Transfer_Item_ID] [nvarchar](50) NULL,
	[Handling_Charges] [money] NULL,
	[Description] [varchar](500) NULL,
	[Total_Value] [money] NULL,
	[From_Serial_No] [varchar](50) NULL,
	[To_Serial_no] [varchar](50) NULL,
	[POBalanceQty] [money] NULL,
 CONSTRAINT [receipt_detail_PRIMARY] PRIMARY KEY NONCLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

 

ALTER TABLE [dbo].[RECEIPT_DETAIL] ADD  CONSTRAINT [DF__receipt_d__Item___03F0984C]  DEFAULT (N'') FOR [Item_ID]
GO

ALTER TABLE [dbo].[RECEIPT_DETAIL] ADD  CONSTRAINT [DF__receipt_d__Seria__04E4BC85]  DEFAULT (N'') FOR [Serial_No]
GO

ALTER TABLE [dbo].[RECEIPT_DETAIL] ADD  CONSTRAINT [DF__receipt_d__Quant__05D8E0BE]  DEFAULT ((0)) FOR [Quantity]
GO

ALTER TABLE [dbo].[RECEIPT_DETAIL] ADD  CONSTRAINT [DF__receipt_d__From___07C12930]  DEFAULT ((0)) FOR [From_Site_ID]
GO

ALTER TABLE [dbo].[RECEIPT_DETAIL] ADD  CONSTRAINT [DF__receipt_d__To_Si__08B54D69]  DEFAULT ((0)) FOR [To_Site_ID]
GO

ALTER TABLE [dbo].[RECEIPT_DETAIL] ADD  CONSTRAINT [DF__receipt_d__Natur__09A971A2]  DEFAULT ((0)) FOR [Item_Nature_ID]
GO

ALTER TABLE [dbo].[RECEIPT_DETAIL] ADD  CONSTRAINT [DF__receipt_de__Type__0A9D95DB]  DEFAULT (N'') FOR [Type]
GO

ALTER TABLE [dbo].[RECEIPT_DETAIL] ADD  CONSTRAINT [DF__receipt_d__Statu__0B91BA14]  DEFAULT (N'') FOR [Status]
GO

ALTER TABLE [dbo].[RECEIPT_DETAIL] ADD  CONSTRAINT [DF__receipt_d__TAX_R__2FDAD2D9]  DEFAULT ((0)) FOR [TAX_Rate]
GO

ALTER TABLE [dbo].[RECEIPT_DETAIL] ADD  CONSTRAINT [DF__receipt_d__FED_R__30CEF712]  DEFAULT ((0)) FOR [FED_Rate]
GO

ALTER TABLE [dbo].[RECEIPT_DETAIL] ADD  CONSTRAINT [DF__receipt_d__Unit___31C31B4B]  DEFAULT ((0)) FOR [Unit_Price]
GO


