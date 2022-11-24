/****** Object:  Table [dbo].[SUPPLIER_REQUEST_PROVINCIAL_DELIVERY_LOCATIONS_DETAIL]    Script Date: 10/21/2022 11:39:08 AM               Made by : HA  ******/

CREATE TABLE [dbo].[SUPPLIER_REQUEST_PROVINCIAL_DELIVERY_LOCATIONS_DETAIL](
	[Supplier_Details_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Supplier_Request_Master_ID] [bigint] NOT NULL,
	[Supplier_ID] [bigint] NOT NULL,
	[Address] [varchar](250) NOT NULL,
	[Phone] [varchar](25) NOT NULL,
	[City] [varchar](100) NOT NULL,
	[Province_ID] [int] NOT NULL,
	[FED_Percentage] [money] NOT NULL,
	[Sales_Tax_No] [nvarchar](50) NOT NULL,
	[Created_By_ID] [bigint] NOT NULL,
	[Created_Date] [datetime] NOT NULL,
	[Modified_By_ID] [bigint] NULL,
	[Modified_Date] [datetime] NULL,
	[Is_Active] [bit] NOT NULL,
 CONSTRAINT [PK_Supplier_Request_Provincial_Delivery_Locations_Detail] PRIMARY KEY CLUSTERED 
(
	[Supplier_Details_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO


