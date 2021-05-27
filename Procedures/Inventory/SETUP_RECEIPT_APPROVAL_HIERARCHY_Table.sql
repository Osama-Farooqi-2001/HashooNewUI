USE [PSL]
GO

/****** Object:  Table [dbo].[RECEIPT_SOURCE_DETAIL]    Script Date: 5/24/2018 2:01:54 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[SETUP_RECEIPT_APPROVAL_HIERARCHY](
	[RE_Approval_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Form_ID] int NOT NULL,
	[Property_ID] int NULL,
	[Store_ID] int NULL,
	[Approval_Sequence] int NULL,
	[Employee_ID] int NULL,
	[Is_HOD] bit NULL,
	[Is_LastApproval] bit NULL,
	[Is_Active] bit NULL,
	[Created_by_ID] int NULL,
	[Created_Date] Datetime NULL,
	[Modified_by_ID] int NULL,
	[Modified_Date] Datetime NULL,
 CONSTRAINT [PK_RECEIPT_APPROVAL_HIERARCHY] PRIMARY KEY CLUSTERED 
(
	[RE_Approval_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


