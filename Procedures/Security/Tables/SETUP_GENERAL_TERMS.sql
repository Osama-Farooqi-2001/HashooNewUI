USE [PSL]
GO

/****** Object:  Table [dbo].[SETUP_CREDIT_TERMS]    Script Date: 22-Nov-17 12:54:20 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[SETUP_GENERAL_TERMS](
	[GeneralTermID] [bigint] IDENTITY(1,1) NOT NULL,
	[Terms] [nvarchar](250) NOT NULL,
	[Description] [nvarchar](500)  NULL,
	[Isactive] bit NOT NULL,
	[Created_By_ID] [nvarchar](50) NOT NULL,
	[Created_Date] DATETIME NOT NULL,
	[Modified_By_ID] [nvarchar](50)  NULL,
	[Modified_Date] [DATETIME]  NULL,
	 
 CONSTRAINT [PK_SETUP_GENERAL_TERMS] PRIMARY KEY CLUSTERED 
(
	[GeneralTermID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
