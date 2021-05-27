USE [PSL]
GO

/****** Object:  Table [dbo].[INVENTORY_setup_item_master]    Script Date: 12/14/2017 4:18:42 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[INVENTORY_setup_item_master](
	[Category_ID] [bigint] NOT NULL CONSTRAINT [DF__setup_ite__Categ__6BE40491]  DEFAULT ((0)),
	[Item_ID] [nvarchar](50) NOT NULL CONSTRAINT [DF__setup_ite__Item___6CD828CA]  DEFAULT (N''),
	[Name] [nvarchar](100) NOT NULL CONSTRAINT [DF__setup_item__Name__6DCC4D03]  DEFAULT (N''),
	[Description] [nvarchar](255) NULL CONSTRAINT [DF__setup_ite__Descr__6EC0713C]  DEFAULT (N''),
	[Part_No] [nvarchar](100) NULL CONSTRAINT [DF__setup_ite__Part___6FB49575]  DEFAULT (N''),
	[Make_ID] [nvarchar](20) NULL CONSTRAINT [DF__setup_ite__Make___719CDDE7]  DEFAULT (N''),
	[Make_Date] [datetime] NULL CONSTRAINT [DF__setup_ite__Make___72910220]  DEFAULT (NULL),
	[Edit_By] [nvarchar](20) NULL CONSTRAINT [DF__setup_ite__Edit___73852659]  DEFAULT (N''),
	[Edit_Date] [datetime] NULL CONSTRAINT [DF__setup_ite__Edit___74794A92]  DEFAULT (NULL),
	[Item_Type] [nvarchar](1) NULL CONSTRAINT [DF__setup_ite__Item___756D6ECB]  DEFAULT (N''),
	[Expiry_Date] [datetime] NULL CONSTRAINT [DF__setup_ite__Expir__76619304]  DEFAULT (NULL),
	[Warehouse_ID] [bigint] NULL CONSTRAINT [DF__setup_ite__Wareh__7755B73D]  DEFAULT ((0)),
	[Minimum_Level] [bigint] NULL CONSTRAINT [DF__setup_ite__Minim__7849DB76]  DEFAULT ((0)),
	[Maximum_Level] [bigint] NULL CONSTRAINT [DF__setup_ite__Maxim__793DFFAF]  DEFAULT ((0)),
	[Reorder_Level] [bigint] NULL CONSTRAINT [DF__setup_ite__Reord__7A3223E8]  DEFAULT ((0)),
	[Measurement_Type] [nvarchar](10) NULL CONSTRAINT [DF__setup_ite__Measu__7B264821]  DEFAULT (N''),
	[Last_Price] [money] NULL CONSTRAINT [DF__setup_ite__Last___7C1A6C5A]  DEFAULT ((0)),
	[Standard_Price] [money] NULL CONSTRAINT [DF__setup_ite__Stand__7D0E9093]  DEFAULT ((0)),
	[Item_Mode] [varchar](15) NULL,
	[Is_Active] [bit] NULL,
	[Item_Location] [varchar](30) NULL,
	[Is_Serialized] [bit] NULL,
	[Ungerer_Name] [varchar](50) NULL,
	[Expenditure_Type_ID] [int] NULL,
	[ItemPic_url] [varchar](150) NULL,
	[COA_Code] [varchar](50) NULL,
	[Asset_Code] [varchar](25) NULL,
	[Employee_Tagging] [bit] NULL,
	[Financial_Head_ID] [bigint] NULL,
	[Technical_Assessment_Required] [bit] NULL,
	[IsPerishable] [bit] NULL,
	[MostFrequentItems] [bit] NULL,
 CONSTRAINT [INVENTORY_setup_item_master_PRIMARY] PRIMARY KEY NONCLUSTERED 
(
	[Item_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO


