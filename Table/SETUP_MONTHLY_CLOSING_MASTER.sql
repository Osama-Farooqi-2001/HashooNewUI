

/****** Object:  Table [dbo].[SETUP_COMPANY_MASTER]    Script Date: 11/12/2020 12:49:17 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[SETUP_MONTHLY_CLOSING_MASTER](
	[Closing_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Property_id] INT NOT NULL,
	[Month_Closed] BIT NULL,
	[Closing_Month] DATETIME NOT NULL, 
	[Closed_By_Emp_ID] [varchar](50) NULL,
	[Closed_Date] [datetime] NULL,
	[Modified_By_ID] [varchar](50) NULL,
	[Modified_Date] [datetime] NULL,
	[IsActive] [bit] NOT NULL,
	 
 CONSTRAINT [PK_SETUP_MONTHLY_CLOSING_MASTER] PRIMARY KEY CLUSTERED 
(
	[Closing_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


