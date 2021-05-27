 
/****** Object:  UserDefinedTableType [dbo].[INSPECTION_DETAIL]    Script Date: 7/23/2018 11:50:58 AM ******/
CREATE TYPE [dbo].[INSPECTION_DETAIL] AS TABLE(
	[Inspection_Report_ID] [bigint] NOT NULL,
	[Item_ID] [nvarchar](50) NOT NULL,
	[Serial_No] [nvarchar](30) NOT NULL,
	[Quantity] [money] NOT NULL,
	[Status] [nvarchar](10) NOT NULL,
	[Description] [nvarchar](30) NOT NULL
)
GO


