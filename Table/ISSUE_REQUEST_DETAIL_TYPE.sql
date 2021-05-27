USE [HHL]
GO

/****** Object:  UserDefinedTableType [dbo].[ISSUE_REQUEST_DETAIL_TYPE]    Script Date: 2/19/2021 9:45:47 am ******/
CREATE TYPE [dbo].[ISSUE_REQUEST_DETAIL_TYPE] AS TABLE(
	[Item_ID] [nvarchar](50) NOT NULL,
	[Quantity] [money] NOT NULL,
	[Unit_Price] decimal(18,2) NOT NULL,
	[Description] [nvarchar](max) NULL,
	[Stock/NonStock] [nvarchar](50) NULL,
	[Serialized] [nvarchar](50) NULL,
	[Perishable] [nvarchar](50) NULL
)
GO


