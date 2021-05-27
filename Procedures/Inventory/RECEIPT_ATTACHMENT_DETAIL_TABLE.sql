

CREATE TABLE [dbo].[RECEIPT_ATTACHMENT_DETAIL](
	[Receipt_Attachment_Detail_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Request_Master_ID] [bigint] NOT NULL,
	[AMR_Attachment_Type_ID] [bigint] NOT NULL,
	[Attachment] [varchar](100) NOT NULL,
	[Attachment_Ref_No] [varchar](50) NULL
) ON [PRIMARY]
GO


