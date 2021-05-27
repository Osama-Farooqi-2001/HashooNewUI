USE [PSL]
GO

/****** Object:  Table [dbo].[Article_Opening_Master]    Script Date: 2/22/2019 10:21:20 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Article_Opening_Master](
	[Article_Request_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Transaction_ID] [nvarchar](50) NOT NULL,
	[Effective_Date] [datetime] NOT NULL,
	[Property_ID] [int] NOT NULL,
	[Department_ID] [int] NOT NULL,
	[Prepared_By] [int] NOT NULL,
	[Prepared_Date] [datetime] NOT NULL,
	[Modified_By] [int] NULL,
	[Modified_Date] [datetime] NULL,
	[Approved1_By] [int] NULL,
	[Approved1_Date] [datetime] NULL,
	[IsApproved_1] [bit] NULL,
	[Approved2_By] [int] NULL,
	[Approved2_Date] [datetime] NULL,
	[IsApproved_2] [bit] NULL,
	[Approved3_By] [int] NULL,
	[Approved3_Date] [datetime] NULL,
	[IsApproved_3] [bit] NULL,
	[Approved4_By] [int] NULL,
	[Approved4_Date] [datetime] NULL,
	[IsApproved_4] [bit] NULL,
	[IsActive] [bit] NOT NULL,
 CONSTRAINT [PK_Article_Opening_Master_1] PRIMARY KEY CLUSTERED 
(
	[Article_Request_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


