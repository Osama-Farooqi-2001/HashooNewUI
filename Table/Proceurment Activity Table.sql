USE [PSL]
GO

/****** Object:  Table [dbo].[PROCUREMENT_SYSTEM_ACTIVITIES_MASTER]    Script Date: 4/16/2020 12:06:53 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PA](
	[System_Activity_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[User_ID] [varchar](50) NULL,
	[Transaction_ID] [varchar](50) NULL,
	[Form_ID] [int] NULL,
	[ActivityType_ID] [int] NULL,
	[Activity_Date] [datetime] NULL,
	[Sent_To] [int] NULL,
	[Send_Date] [datetime] NULL,
	[Sent_Comments] [text] NULL,
	[Reason_ID] [bigint] NULL,
	[Sent_To_Type] [varchar](1) NULL,
 CONSTRAINT [PK_PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PA] PRIMARY KEY CLUSTERED 
(
	[System_Activity_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


