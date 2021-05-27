
/****** Object:  Table [dbo].[SETUP_ITEM_STOCK_LEVEL_MASTER]    Script Date: 11/19/2019 3:23:58 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[SETUP_ITEM_STOCK_LEVEL_MASTER](
	[Stock_Level_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Property_ID] [bigint] NOT NULL,
	[Category_ID] [bigint] NOT NULL,
	[Item_ID] [varchar](25) NOT NULL,
	[Minimum_Level] [money] NOT NULL,
	[Reorder_Level] [money] NOT NULL,
	[Maximum_Level] [money] NOT NULL,
	[Prepared_By_ID] [bigint] NOT NULL,
	[Prepared_Date] [datetime] NOT NULL,
	[Modified_By_ID] [bigint] NULL,
	[Modified_Date] [datetime] NULL,
	[Is_Active] [bit] NOT NULL,
 CONSTRAINT [PK_SETUP_ITEM_STOCK_LEVEL_MASTER] PRIMARY KEY CLUSTERED 
(
	[Stock_Level_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

INSERT INTO SECURITY_FORMS
VALUES(340, 'Inventrory Item Order Level Setup', NULL, 1, 0, 0, 0, 0, 'azhar.ayoub', GETDATE(), NULL, NULL, 1)

INSERT INTO SECURITY_MODULES_DETAIL
VALUES(340, 1)
