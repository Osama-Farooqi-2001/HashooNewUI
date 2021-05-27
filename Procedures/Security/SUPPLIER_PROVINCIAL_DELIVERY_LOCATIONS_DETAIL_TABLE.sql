USE [PSL]
GO

/****** Object:  Table [dbo].[SUPPLIER_PROVINCIAL_DELIVERY_LOCATIONS_DETAIL]    Script Date: 6/13/2018 1:25:41 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[SUPPLIER_PROVINCIAL_DELIVERY_LOCATIONS_DETAIL](
[Supplier_Details_ID] [bigint] IDENTITY(1,1) NOT NULL,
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
CONSTRAINT [PK_Supplier_Provincial_Delivery_Locations_Detail] PRIMARY KEY CLUSTERED 
(
[Supplier_Details_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO