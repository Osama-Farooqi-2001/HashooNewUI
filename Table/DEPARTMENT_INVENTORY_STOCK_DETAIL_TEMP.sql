

/****** Object:  Table [dbo].[DEPARTMENT_INVENTORY_STOCK_DETAIL_TEMP]    Script Date: 11/20/2019 4:37:52 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[DEPARTMENT_INVENTORY_STOCK_DETAIL_TEMP](
	[Stock_Detail_Temp_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Stock_ID] [bigint] NOT NULL,
	[Item_ID] [nvarchar](25) NOT NULL,
	[Opening_Balance] [money] NULL,
	[Issued_Quantity] [money] NULL,
	[Stock_Quantity] [money] NOT NULL,
	[Unit_Price] [money] NOT NULL,
	[Total_Amount] [money] NULL,
	[Session_ID] [nvarchar](100) NOT NULL,
 CONSTRAINT [PK_Department_Inventory_Stock_Detail_Temp] PRIMARY KEY CLUSTERED 
(
	[Stock_Detail_Temp_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


