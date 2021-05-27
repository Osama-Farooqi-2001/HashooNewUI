
/****** Object:  Table [dbo].[PURCHASE_ORDER_MASTER_HISTORY]    Script Date: 4/20/2018 5:33:38 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[PURCHASE_ORDER_MASTER_HISTORY](
	[PO_History_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Purchase_Order_ID] [bigint] NOT NULL,
	[Transaction_ID] [varchar](20) NOT NULL,
	[Transaction_Date] [datetime] NOT NULL,
	[Comment] [text] NULL,
	[Supplier_ID] [bigint] NOT NULL,
	[Currency_ID] [bigint] NOT NULL,
	[Delivery_Date] [datetime] NOT NULL,
	[Status_ID] [bigint] NOT NULL,
	[Other_Charges] [money] NULL,
	[Total_Amount] [money] NULL,
	[Prepared_By_ID] [varchar](50) NOT NULL,
	[Prepared_Date] [datetime] NOT NULL,
	[Prepared_Comment] [varchar](255) NULL,
	[Modified_By_ID] [varchar](50) NULL,
	[Modified_Date] [datetime] NULL,
	[Status_Changed_By_ID] [varchar](50) NULL,
	[Status_Changed_Date] [datetime] NULL,
	[Approved1_By_ID] [varchar](50) NULL,
	[Approved1_Date] [datetime] NULL,
	[Approved1_Comment] [varchar](255) NULL,
	[Approved2_By_ID] [varchar](50) NULL,
	[Approved2_Date] [datetime] NULL,
	[Approved2_Commit_Date] [datetime] NULL,
	[Approved2_Comment] [varchar](255) NULL,
	[Approved3_By_ID] [varchar](50) NULL,
	[Approved3_Date] [datetime] NULL,
	[Approved3_Comment] [varchar](255) NULL,
	[Approved4_By_ID] [varchar](50) NULL,
	[Approved4_Date] [datetime] NULL,
	[Approved4_Comment] [varchar](255) NULL,
	[Received_Date] [datetime] NULL,
	[Expected_Receipt_Date] [datetime] NULL,
	[Import_Ref_No] [varchar](50) NULL,
	[Subject] [varchar](200) NULL,
	[Quotation_No] [varchar](50) NULL,
	[Quotation_Date] [varchar](100) NULL,
	[Note_For_Advance_Cheque_Note] [varchar](300) NULL,
	[WHT_RATE] [money] NULL,
	[Is_Accrued] [bit] NULL,
	[Order_From_PR] [bigint] NULL,
	[CRC_No] [varchar](15) NULL,
	[Send_To_Vendor] [bit] NULL,
	[STax_Wth_Hold] [money] NULL,
	[Deliver_To] [varchar](255) NULL,
	[IsSupplierApproved] [bit] NULL,
	[Substitue_User] [varchar](50) NULL,
	[Supplier_Delivered_Date] [datetime] NULL,
	[IsBravoUploaded] [bit] NULL,
	[IsBravoUploadedDate] [datetime] NULL,
	[IsSupplierApprovedDate] [datetime] NULL,
	[Expenditure_Type_ID] [int] NULL,
	[AMR_TYPE_ID] [int] NULL,
	[Is_Catalogue] [bit] NULL,
	[Is_Budgeted] [bit] NULL,
	[IsApproved1] [bit] NULL,
	[IsApproved2] [bit] NULL,
	[IsApproved3] [bit] NULL,
	[IsApproved4] [bit] NULL,
	[IsApproved5] [bit] NULL,
	[Branch_ID] [int] NULL,
	[Is_last_Approval] [bit] NULL,
	[Version] [int] NULL,
	[Approved5_By_ID] [varchar](50) NULL,
	[Approved5_Date] [datetime] NULL,
	[Approved5_Comment] [varchar](255) NULL,
 CONSTRAINT [PK_PURCHASE_ORDER_MASTER_HISTORY] PRIMARY KEY CLUSTERED 
(
	[PO_History_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


