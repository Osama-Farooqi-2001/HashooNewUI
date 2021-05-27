USE [HHL]
GO

/****** Object:  Table [dbo].[ISSUE_MASTER]    Script Date: 11/27/2020 9:54:03 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[ISSUE_MASTER_HISTORY](
	[Transaction_ID] [nvarchar](20) NOT NULL,
	[DocumentTR_ID] [varchar](20) NULL,
	[Source_Ref_No] [nvarchar](20) NULL,
	[External_Ref_No1] [nvarchar](20) NULL,
	[Issue_Date] [datetime] NULL,
	[Document_ID] [bigint] NULL,
	[Section_ID] [bigint] NULL,
	[Purpose_ID] [bigint] NULL,
	[PH_Link_Detail_ID] [bigint] NULL,
	[Make_Date] [datetime] NULL,
	[Make_ID] [nvarchar](20) NULL,
	[Edit_By] [nvarchar](20) NULL,
	[Edit_Date] [datetime] NULL,
	[Checked_By] [nvarchar](20) NULL,
	[Checked_Date] [datetime] NULL,
	[Received_By] [nvarchar](20) NULL,
	[Received_Date] [datetime] NULL,
	[Issue_ID] [bigint] NULL,
	[Issue_Type] [nvarchar](1) NULL,
	[Warehouse_ID] [bigint] NULL,
	[Service_ID] [bigint] NULL,
	[External_Ref_No2] [nvarchar](20) NULL,
	[Sent_By] [nvarchar](20) NULL,
	[Sent_To] [nvarchar](20) NULL,
	[Sending_Reason] [ntext] NULL,
	[Is_Active] [bit] NULL,
	[Job_Code] [varchar](50) NULL,
	[Projection_Code] [varchar](50) NULL,
	[Approved2_By] [varchar](20) NULL,
	[Approved2_Date] [datetime] NULL,
	[Billing_Date] [datetime] NULL,
	[CRC_Code] [varchar](50) NULL,
	[Status_Changed_By_ID] [varchar](50) NULL,
	[Status_Changed_Date] [datetime] NULL,
	[Branch_ID] [int] NULL,
	[Receipt_Master_ID] [bigint] NULL,
	[From_Department_ID] [bigint] NULL,
	[posted_in_gl] [bit] NULL,
	[Expenditure_Type_ID] [int] NULL,
	[Posting_By] [int] NULL,
	[Posting_Date] [datetime] NULL)
 
