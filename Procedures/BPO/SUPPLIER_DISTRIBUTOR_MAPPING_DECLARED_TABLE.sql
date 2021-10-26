
CREATE TYPE [dbo].[SUPPLIER_DISTRIBUTOR_MAPPING] AS TABLE(
	[Distributor_ID] [bigint] NULL,
	[Distributor_Name] [varchar](250) NULL,
	[Phone] [varchar](25) NOT NULL,
	[Contact_Person] [varchar](50) NOT NULL,
	[Address] [varchar](400) NOT NULL,
	[Is_Active] [bit] NOT NULL
)
GO


