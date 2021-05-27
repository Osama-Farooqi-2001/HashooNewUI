
/****** Object:  Table [dbo].[Com_Config]    Script Date: 9/28/2018 10:04:36 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Com_Config](
	[ComConfigId] [int] IDENTITY(1,1) NOT NULL,
	[Config_Value] [int] NOT NULL,
	[Config_Paramater] [nvarchar](50) NOT NULL,
	[From_Date] [datetime] NOT NULL,
	[To_Date] [datetime] NOT NULL,
	[Created_Date] [datetime] NOT NULL,
	[Created_By] [nvarchar](50) NOT NULL,
	[Modified_Date] [datetime] NULL,
	[Modified_By] [nvarchar](50) NULL,
	[Is_Active] [bit] NOT NULL,
 CONSTRAINT [PK_Com_Config] PRIMARY KEY CLUSTERED 
(
	[ComConfigId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


