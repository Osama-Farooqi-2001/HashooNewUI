

/****** Object:  Table [dbo].[SETUP_PRAPPROVAL2NDLEVELCATEGORY]    Script Date: 1/1/2018 1:22:05 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[SETUP_PRAPPROVAL2NDLEVELCATEGORY](
	[PRCatgeoryApproval_Id] [bigint] IDENTITY(1,1) NOT NULL,
	[Value_From] [bigint] NOT NULL,
	[Value_To] [bigint] NOT NULL,
	[Expenditure_Type_ID] [bigint] NOT NULL,
	[Employee_ID] [bigint] NOT NULL,
	[Category_ID] [bigint] NOT NULL,
	[AMR_Type_ID] [bigint] NOT NULL,
	[Branch_Id] [bigint] NOT NULL,	
	[IsCatalogue] [bit] NOT NULL,		
	[Created_Date] [datetime] NOT NULL,
	[Created_By] [varchar](50) NOT NULL,
	[Modified_Date] [datetime] NULL,
	[Modified_By] [varchar](50) NULL,
	[Is_Active] [bit] NOT NULL,
 CONSTRAINT [PK_SETUP_PRAPPROVAL2NDLEVELCATEGORY] PRIMARY KEY CLUSTERED 
(
	[PRCatgeoryApproval_Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO


