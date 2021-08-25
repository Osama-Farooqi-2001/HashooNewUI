SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[BLANKET_PURCHASE_ORDER_DELIVERY_TERMS](
	[Delivery_Terms_ID] [int] IDENTITY(1,1) NOT NULL,
	[Delivery_Code] [nvarchar](50) NOT NULL,
	[Delivery_Terms] [nvarchar](500) NOT NULL,
	[Created_By] [nvarchar](50) NULL,
	[Created_Date] [datetime] NULL,
	[Modified_By] [nvarchar](50) NULL,
	[Modified_Date] [datetime] NULL,
	[Is_Active] [bit] NOT NULL,
 CONSTRAINT [PK_BPO_DELIVERY_TERMS] PRIMARY KEY CLUSTERED 
(
	[Delivery_Terms_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO