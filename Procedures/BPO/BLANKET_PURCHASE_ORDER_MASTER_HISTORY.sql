SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[BLANKET_PURCHASE_ORDER_MASTER_HISTORY](
	[BPO_History_ID] [int] IDENTITY(1,1) NOT NULL,
	[BPO_ID] [int] NOT NULL,
	[Transaction_ID] [nvarchar](50) NOT NULL,
	[Branch_ID] [bigint] NOT NULL,
	[OverGroup_Category_ID] [int] NOT NULL,
	[CreditTermID] [bigint] NULL,
	[Delivery_Terms_ID] [int] NULL,
	[Competitive_Bidding_ID] [int] NULL,
	[Supplier_ID] [bigint] NOT NULL,
	[Expiry_Alert] [int] NOT NULL,
	[Subject] [nvarchar](500) NULL,
	[Effective_Date] [datetime] NOT NULL,
	[Validity_Date] [datetime] NOT NULL,
	[Payment_Terms_Description] [nvarchar](500) NULL,
	[Delivery_Terms_Description] [nvarchar](500) NULL,
	[RFQ_Date] [datetime] NULL,
	[RFQ_No] [nvarchar](50) NOT NULL,
	[Approved1_By] [nvarchar](50) NULL,
	[Approved1_By_Date] [datetime] NULL,
	[Is_Approved1] [bit] NULL,
	[Approved2_By] [nvarchar](50) NULL,
	[Approved2_By_Date] [datetime] NULL,
	[Is_Approved2] [bit] NULL,
	[Approved3_By] [nvarchar](50) NULL,
	[Approved3_By_Date] [datetime] NULL,
	[Is_Approved3] [bit] NULL,
	[Approved4_By] [nvarchar](50) NULL,
	[Approved4_By_Date] [datetime] NULL,
	[Is_Approved4] [bit] NULL,
	[Supplier_Acceptance] [bit] NULL,
	[Supplier_Acceptance_Date] [datetime] NULL,
	[Last_Approved_Date] [datetime] NULL,
	[Is_Last_Approved] [bit] NULL,
	[Is_Draft_Saved] [bit] NULL,
	[Is_Final_Saved] [bit] NULL,
	[BPO_One_Time] [bit] NULL,
	[Parent_BPO_Ref] [nvarchar](50) NULL,
	[Reason_BPO_One_Time] [nvarchar](250) NULL,
	[Created_By] [nvarchar](50) NOT NULL,
	[Created_Date] [datetime] NOT NULL,
	[Modified_By] [nvarchar](50) NULL,
	[Modified_Date] [datetime] NULL,
	[Is_Distributor_Allowed] [bit] NULL,
	[Version] [int] NULL,
	[Is_Active] [bit] NOT NULL,
 CONSTRAINT [PK_BLANKET_PURCHASE_ORDER_MASTER_HISTORY] PRIMARY KEY CLUSTERED 
(
	[BPO_History_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO