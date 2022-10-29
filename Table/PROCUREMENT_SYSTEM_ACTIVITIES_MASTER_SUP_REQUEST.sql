-- Created by HA on 28-10-22 
CREATE TABLE [dbo].[PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST](
	[System_Activity_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[User_ID] [varchar](50) NULL,
	[Transaction_ID] [varchar](50) NULL,  -- Supplier_ID
	[Supplier_Request_Master_ID] int,
	[Form_ID] [int] NULL,
	[ActivityType_ID] [int] NULL,
	[Activity_Date] [datetime] NULL,
	[Sent_To] [int] NULL,
	[Send_Date] [datetime] NULL,
	[Sent_Comments] [text] NULL,
	[Reason_ID] [bigint] NULL,
	[Sent_To_Type] [varchar](1) NULL,
 CONSTRAINT [PK_PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST] PRIMARY KEY CLUSTERED 
(
	[System_Activity_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
