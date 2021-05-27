USE [PSL]
GO

CREATE TYPE [dbo].[GATEPASS_SOURCE_DETAIL] AS TABLE
(
	[Issue_ID] [int] NULL,
	[Issue_Name] [nvarchar](100) NULL,
	[Required_For] [nvarchar](200) NULL
)
GO


