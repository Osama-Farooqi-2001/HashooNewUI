
/****** Object:  Table [dbo].[FINANCIAL_YEAR_BALANCE]    Script Date: 11/15/2020 2:50:08 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[MONTHLY_STOCK_DETAIL_BY_PROPERTY](
	[Stock_Detail_ID] [bigint] IDENTITY(1,1) NOT NULL,
	
	[Item_ID] [varchar](50) NOT NULL,
	[Balance_Quantity] [money] NOT NULL,
	[Balance_Date] [datetime] NOT NULL,
	[Warehouse_ID] [bigint] NOT NULL,
	[Created_By_ID] [varchar](50) NOT NULL,
	[Created_Date] [datetime] NOT NULL,
	[Modified_By_ID] [varchar](50) NULL,
	[Modified_Date] [datetime] NULL,
	[Unit_Price] [money] NULL,
	[Property_ID] [int] NULL,
 CONSTRAINT [PK_MONTHLY_STOCK_DETAIL_BY_PROPERTY] PRIMARY KEY CLUSTERED 
(
	[Stock_Detail_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


