
/****** Object:  Table [dbo].[Gatepass_Item_Detail]    Script Date: 9/10/2018 12:23:17 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Gatepass_Item_Detail](
	[Gatepass_Item_Detail_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Gatepass_ID] [bigint] NULL,
	[Item_ID] [varchar](50) NULL,
	[Description] [varchar](1000) NULL,
	[Serial_No] [varchar](50) NULL,
	[Quantity] [money] NULL,
 CONSTRAINT [PK_Gatepass_Item_Detail] PRIMARY KEY CLUSTERED 
(
	[Gatepass_Item_Detail_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


