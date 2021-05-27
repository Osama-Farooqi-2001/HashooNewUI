USE [PSL]
GO

/****** Object:  Table [dbo].[Article_Opening_Request_Workflow]    Script Date: 2/22/2019 10:52:22 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Article_Opening_Request_Workflow](
	[Approval_Workflow_ID] [int] IDENTITY(1,1) NOT NULL,
	[Property_ID] [bigint] NOT NULL,
	[Employee_ID] [bigint] NOT NULL,
	[Is_Head_Office_Authority] [bit] NOT NULL,
	[Is_Active] [bit] NOT NULL,
	[Category_ID] [bigint] NOT NULL,
	[Approval_Sequence_ID] [int] NOT NULL,
	[Is_Last_Approved] [bit] NOT NULL,
	[Is_Editable] [bit] NOT NULL,
 CONSTRAINT [PK_Article_Opening_Request_Workflow] PRIMARY KEY CLUSTERED 
(
	[Approval_Workflow_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


