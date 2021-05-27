IF OBJECTPROPERTY(OBJECT_ID('mrr_master_history'), N'IsTable') = 1
DROP Table  mrr_master_history
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[mrr_master_history](
	[Issue_Request_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Transaction_ID] [nvarchar](20) NOT NULL,
	[Property_ID] [bigint] NOT NULL,
	[Requested_By_Department] [bigint] NOT NULL,
	[External_Ref_No1] [nvarchar](20) NULL,
	[Received_Date] [datetime] NULL,
	[Material_Required_Date] [datetime] NULL,
	[MRR_Date] [datetime] NULL,
	[Required_For_ID] [bigint] NOT NULL,
	[Required_For_Type] [nvarchar](1) NOT NULL,
	[PH_Link_Detail_ID] [bigint] NULL,
	[Make_Date] [datetime] NULL,
	[Make_ID] [nvarchar](20) NULL,
	[Edit_By] [nvarchar](20) NULL,
	[Edit_Date] [datetime] NULL,
	[Is_Closed_By] [nvarchar](20) NULL,
	[Is_Closed] [bit] NULL,
	[Is_Closed_Data] [datetime] NULL,
	[Checked_By] [nvarchar](20) NULL,
	[Checked_Date] [datetime] NULL,
	[Service_ID] [bigint] NULL,
	[Purpose_ID] [bigint] NULL,
	[Remarks] [ntext] NULL,
	[Received_by] [nvarchar](20) NULL,
	[Approved_By] [nvarchar](20) NULL,
	[Approved_Date] [datetime] NULL,
	[Sent_By] [nvarchar](20) NULL,
	[Sent_To] [nvarchar](20) NULL,
	[Sending_Reason] [ntext] NULL,
	[IsActive] [bit] NOT NULL,
	[Verified_By] [nvarchar](20) NULL,
	[Verified_Date] [datetime] NULL,
	[Job_Code] [varchar](50) NULL,
	[Projection_Code] [varchar](50) NULL,
	[Store_ID] [bigint] NOT NULL,
	[Approved2_By] [nvarchar](20) NULL,
	[Approved2_Date] [datetime] NULL,
	[Is_LastApproval] [bit] NULL,
	[Comments] [nvarchar](255) NULL,
	[Meal_Period_ID] [int] NULL,
	[Meal_Type_ID] [int] NULL,
 CONSTRAINT [PK_mrr_master_history] PRIMARY KEY CLUSTERED 
(
	[Issue_Request_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO