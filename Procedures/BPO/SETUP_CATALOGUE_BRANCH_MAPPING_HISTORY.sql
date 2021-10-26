SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[SETUP_CATALOGUE_BRANCH_MAPPING_HISTORY](
	[Catalogue_Map_History_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Catalog_Map_ID] [bigint] NULL,
	[Catalogue_ID] [nvarchar](250) NULL,
	[Branch_ID] [nvarchar](500) NULL,
	[Isactive] [bit] NULL,
	[Created_By_ID] [nvarchar](50) NULL,
	[Created_Date] [datetime] NULL,
	[Modified_By_ID] [nvarchar](50) NULL,
	[Modified_Date] [datetime] NULL,
 CONSTRAINT [PK_SETUP_CATALOGUE_BRANCH_MAPPING_HISTORY] PRIMARY KEY CLUSTERED 
(
	[Catalogue_Map_History_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO