
CREATE TABLE [dbo].[SETUP_RECEIPT_WORKFLOW](
	[Receipt_Workflow_Id] [bigint] IDENTITY(1,1) NOT NULL,
	[Form_ID] [bigint] NOT NULL,
	[Approval_Sequence] [varchar](100) NOT NULL,
	[F_Code] [bigint] NULL,
	[IsHod] [bit] NOT NULL,
	[Branch_Id] [bigint] NOT NULL,
	[Branch_Type] [varchar](100) NOT NULL,
	[Store_ID] [bigint] NOT NULL,
	[IsLastApproved] [bit] NOT NULL,
	[Created_Date] [datetime] NOT NULL,
	[Created_By] [varchar](50) NOT NULL,
	[Modified_Date] [datetime] NULL,
	[Modified_By] [varchar](50) NULL,
	[Is_Active] [bit] NOT NULL,
 CONSTRAINT [PK_SETUP_RECEIPT_WORKFLOW] PRIMARY KEY CLUSTERED 
(
	[Receipt_Workflow_Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


