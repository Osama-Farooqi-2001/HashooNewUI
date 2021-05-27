USE [PSL]
GO

/****** Object:  Table [dbo].[SETUP_PRAPPROVAL_HIERARCHY]    Script Date: 12/22/2017 3:19:21 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[SETUP_PRAPPROVAL_HIERARCHY](
	[PRApproval_Id] [bigint] IDENTITY(1,1) NOT NULL,
	[Value_From] [bigint] NOT NULL,
	[Value_To] [bigint] NOT NULL,
	[Expenditure_Type_ID] [bigint] NOT NULL,
	[Approval_Sequence] [varchar](100) NOT NULL,
	[F_Code] [bigint] NOT NULL,
	[AMR_Type_ID] [bigint] NOT NULL,
	[IsHod] [bit] NOT NULL,
	[Branch_Id] [bigint] NOT NULL,
	[IsLastApproved] [bit] NOT NULL,
	[IsCatalogue] [bit] NOT NULL,
	[IsBudgeted] [bit] NOT NULL,
	[IsHOAuthority] [bit] NOT NULL,
	[Created_Date] [datetime] NOT NULL,
	[Created_By] [varchar](50) NOT NULL,
	[Modified_Date] [datetime] NULL,
	[Modified_By] [varchar](50) NULL,
	[Is_Active] [bit] NOT NULL,
 CONSTRAINT [PK_SETUP_PRAPPROVAL_HIERARCHY] PRIMARY KEY CLUSTERED 
(
	[PRApproval_Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO


