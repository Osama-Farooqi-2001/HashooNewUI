
/****** Object:  Table [dbo].[SUP_SUPPLIER_REQUEST_ATTACHMENTS]    Script Date: 10/21/2022 11:58:49 AM                  Made by : HA******/

CREATE TABLE [dbo].[SUP_SUPPLIER_REQUEST_ATTACHMENTS](
	[Supplier_Attachment_Id] [int] IDENTITY(1,1) NOT NULL,
	[Supplier_Request_Master_ID] [bigint] NOT NULL,
	[Supplier_Id] [bigint] NOT NULL,
	[Supplier_Attachment_Type_Id] [int] NOT NULL,
	[Attachment] [nvarchar](100) NOT NULL,
	[Attachment_Ref_No] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_SUP_SUPPLIER_REQUEST_ATTACHMENTS] PRIMARY KEY CLUSTERED 
(
	[Supplier_Attachment_Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
