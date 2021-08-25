SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[SETUP_CATALOG_ITEM_DETAIL_HISTORY](
	[Catalog_History_Item_Detail_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Catalog_Item_Detail_ID] [bigint] NULL,
	[Catalog_ID] [bigint] NULL,
	[Item_ID] [varchar](50) NULL,
	[Description] [nvarchar](2000) NULL,
	[Unit_Price] [decimal](18, 2) NULL,
	[Days] [int] NULL,
	[ItemIsActive] [bit] NULL,
	[Prepared_By_ID] [bigint] NULL,
	[Prepared_Date] [datetime] NULL,
	[Modified_By_ID] [bigint] NULL,
	[Modified_Date] [datetime] NULL,
	[DeactivationReason] [nvarchar](255) NULL,
 CONSTRAINT [PK_SETUP_CATALOG_ITEM_DETAIL_HISTORY] PRIMARY KEY CLUSTERED 
(
	[Catalog_History_Item_Detail_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO