
/****** Object:  Table [dbo].[DEPARTMENT_INVENTORY_STOCK_MASTER]    Script Date: 11/20/2019 4:37:22 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[DEPARTMENT_INVENTORY_STOCK_MASTER](
	[Stock_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Department_ID] [bigint] NOT NULL,
	[Stock_Date] [datetime] NOT NULL,
	[Is_Closed] [bit] NULL,
	[Property_ID] [bigint] NOT NULL,
	[Comments] [nvarchar](max) NULL,
	[Prepared_By_ID] [bigint] NOT NULL,
	[Prepared_Date] [datetime] NOT NULL,
	[Modified_By_ID] [bigint] NULL,
	[Modified_Date] [datetime] NULL,
	[Is_Active] [bit] NOT NULL,
 CONSTRAINT [PK_Department_Inventory_Stock_Master] PRIMARY KEY CLUSTERED 
(
	[Stock_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


