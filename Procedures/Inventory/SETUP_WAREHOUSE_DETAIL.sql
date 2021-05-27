USE [PSL]
GO

/****** Object:  Table [dbo].[SETUP_WAREHOUSE_DETAIL]    Script Date: 12/9/2017 1:53:39 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[SETUP_WAREHOUSE_DETAIL](
	[WarehouseDetailId] [int] IDENTITY(1,1) NOT NULL,
	[Warehouse_ID] [int] NULL,
	[Category_ID] [int] NULL,
	[Created_Date] [datetime] NULL,
	[Created_By] [int] NULL,
	[Modified_Date] [datetime] NOT NULL,
	[Modified_By] [int] NOT NULL
) ON [PRIMARY]

GO


