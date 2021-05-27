IF OBJECTPROPERTY(OBJECT_ID('mrr_detail_history'), N'IsTable') = 1
DROP Table  mrr_detail_history
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[mrr_detail_history](
	[Issue_Request_ID] [bigint] NOT NULL,
	[Item_ID] [nvarchar](50) NOT NULL,
	[Quantity] [money] NOT NULL,
	[From_Site_ID] [bigint] NULL,
	[To_Site_ID] [bigint] NULL,
	[Nature_ID] [bigint] NULL,
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Description] [text] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


