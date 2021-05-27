
CREATE TYPE [dbo].[RECEIPT_ATTACHMENT_DETAIL] AS TABLE(
	[Receipt_Attachment_Detail_ID] [int] NULL,
	[Request_Master_ID] [int] NULL,
	[AMR_Attachment_Type_ID] [int] NULL,
	[AMR_Attachment_Type_Name] [nvarchar](255) NULL,
	[Attachment] [nvarchar](255) NULL,
	[Attachment_Ref_No] [nvarchar](255) NULL
)
GO


