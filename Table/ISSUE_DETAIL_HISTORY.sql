USE [HHL]
GO

/****** Object:  Table [dbo].[ISSUE_DETAIL]    Script Date: 11/27/2020 9:54:26 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[ISSUE_DETAIL_HISTORY](
	[Transaction_ID] [nvarchar](20) NOT NULL,
	[Item_ID] [nvarchar](50) NOT NULL,
	[Serial_No] [nvarchar](30) NULL,
	[Quantity] [money] NULL,
	[From_Site_ID] [bigint] NULL,
	[To_Site_ID] [bigint] NULL,
	[Item_Nature_ID] [bigint] NULL,
	[Status] [nvarchar](1) NULL,
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Type] [varchar](1) NULL,
	[UnitPrice] [money] NULL,
	[Description] [varchar](500) NULL,
	[From_Serial_No] [varchar](50) NULL,
	[To_Serial_no] [varchar](50) NULL)
 