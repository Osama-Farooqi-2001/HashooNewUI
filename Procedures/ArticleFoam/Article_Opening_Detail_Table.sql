USE [PSL]
GO

/****** Object:  Table [dbo].[Article_Opening_Detail]    Script Date: 2/22/2019 10:34:29 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Article_Opening_Detail](
	[Article_Request_Detail_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Article_Request_ID] [bigint] NOT NULL,
	[Over_Group_ID] [bigint] NOT NULL,
	[Major_Group_ID] [bigint] NOT NULL,
	[Item_Group_ID] [bigint] NOT NULL,
	[Article_Name] [nvarchar](250) NOT NULL,
	[Description] [nvarchar](max) NULL,
	[Unit_Of_Measurement] [nvarchar](50) NULL,
	[Expense_Type] [int] NOT NULL,
	[Item_Type] [nvarchar](5) NOT NULL,
	[Perishable] [bit] NOT NULL,
	[Most_Frequent] [bit] NOT NULL,
	[Serialized] [bit] NOT NULL,
 CONSTRAINT [PK_Article_Opening_Detail] PRIMARY KEY CLUSTERED 
(
	[Article_Request_Detail_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


