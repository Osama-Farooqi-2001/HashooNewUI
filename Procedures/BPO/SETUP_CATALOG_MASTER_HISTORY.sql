SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[SETUP_CATALOG_MASTER_HISTORY](
	[Catalog_History_ID] [int] IDENTITY(1,1) NOT NULL,
	[Catalog_ID] [bigint] NULL,
	[Catalog_Title] [varchar](100) NULL,
	[Quotation_ID] [varchar](50) NULL,
	[Supplier_ID] [bigint] NULL,
	[Prepared_By_ID] [bigint] NULL,
	[Prepared_Date] [datetime] NULL,
	[Modified_By_ID] [bigint] NULL,
	[Modified_Date] [datetime] NULL,
	[Is_Active] [bit] NULL,
	[Validity_Date] [datetime] NULL,
	[Effective_Date] [datetime] NULL,
	[Comments] [nvarchar](255) NULL,
	[BPO_ID] [int] NULL,
 CONSTRAINT [PK_Setup_Catelog_Master_HISTORY] PRIMARY KEY CLUSTERED 
(
	[Catalog_History_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO