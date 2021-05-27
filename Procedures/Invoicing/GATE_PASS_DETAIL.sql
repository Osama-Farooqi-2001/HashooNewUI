USE [PSL]
GO

CREATE TYPE [dbo].[GATE_PASS_DETAIL] AS TABLE(
	[SNO] [int] NOT NULL,
	[Item_ID] [nvarchar](100) NOT NULL,
	[Item_Name] [nvarchar](200) NOT NULL,
	[Serial_No] [nvarchar](200) NULL,
	[Quantity] [money] NOT NULL,
	[Description] [nvarchar](max) NULL,
	[Measurement_Type] [nvarchar](20) NULL

)
GO