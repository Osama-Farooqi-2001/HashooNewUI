/****** Object:  UserDefinedTableType [dbo].[ISSUE_REQUEST_DETAIL_TYPE]    Script Date: 6/28/2018 6:33:25 PM ******/
--DROP TYPE [dbo].[ISSUE_REQUEST_DETAIL_TYPE]
--GO

/****** Object:  UserDefinedTableType [dbo].[ISSUE_REQUEST_DETAIL_TYPE]    Script Date: 6/28/2018 6:33:25 PM ******/
CREATE TYPE [dbo].[ISSUE_REQUEST_DETAIL_TYPE] AS TABLE(
	[Item_ID] [nvarchar](50) NOT NULL,
	[Quantity] [money] NOT NULL,
	[Unit_Price] [money] NOT NULL,
	[Description] [nvarchar](max) NULL
)
GO


