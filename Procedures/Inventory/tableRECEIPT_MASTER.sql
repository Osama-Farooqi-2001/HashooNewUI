USE [PSL]
GO

/****** Object:  Table [dbo].[RECEIPT_MASTER]    Script Date: 5/24/2018 2:01:39 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[RECEIPT_MASTER](
    [Receipt_Master_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Transaction_ID] [nvarchar](20) NOT NULL,
	[DocumentTR_ID] [varchar](20) NULL,
	[Source_Ref_No] [nvarchar](20) NULL,
	[External_Ref_No1] [nvarchar](20) NULL,
	[Receipt_Date] [datetime] NULL,
	[Document_ID] [bigint] NULL,
	[PH_Link_Detail_ID] [bigint] NULL,
	[IGP_No] [varchar](25) NULL,
	[DC_No] [varchar](25) NULL,
	[Vehicle_No] [varchar](25) NULL,
	[Make_Date] [datetime] NULL,
	[Make_ID] [nvarchar](20) NULL,
	[Edit_By] [nvarchar](20) NULL,
	[Edit_Date] [datetime] NULL,
	[Checked_By] [nvarchar](20) NULL,
	[Checked_Date] [datetime] NULL,
	[Given_By] [nvarchar](20) NULL,
	[Given_Date] [datetime] NULL,
	[Origin_ID] [bigint] NULL,
	[Warehouse_ID] [bigint] NULL,
	[Origin_Type] [nvarchar](1) NULL,
	[External_Ref_No2] [nvarchar](20) NULL,
	[Sent_To] [nvarchar](20) NULL,
	[Sent_By] [nvarchar](20) NULL,
	[Sending_Reason] [ntext] NULL,
	[Is_Active] [bit] NULL,
	[MPR_Transaction_ID] [varchar](20) NULL,
	[Inspection_Report_No] [varchar](30) NULL,
	[Supplier_Invoice_No] [varchar](30) NULL,
	[Purchase_Type_ID] [int] NULL,
	[Advance_Rate] [money] NULL,
	[Employee_ID] [bigint] NULL,
	[Total_Amount] [money] NULL,
	[Approved2_By] [varchar](20) NULL,
	[Approved2_Date] [datetime] NULL,
	[Billing_Date] [datetime] NULL,
	[Service_ID] [bigint] NULL,
	[Section_ID] [bigint] NULL,
	[STR_No] [varchar](25) NULL,
	[Is_Full_Qty_Rec] [bit] NULL,
	[CRC_Code] [varchar](50) NULL,
	[Status_Changed_By_ID] [varchar](50) NULL,
	[Status_Changed_Date] [datetime] NULL,
 CONSTRAINT [receipt_master_PRIMARY] PRIMARY KEY NONCLUSTERED 
(
	[Transaction_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Trans__0E6E26BF]  DEFAULT (N'') FOR [Transaction_ID]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Sourc__0F624AF8]  DEFAULT (N'') FOR [Source_Ref_No]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Exter__10566F31]  DEFAULT (N'') FOR [External_Ref_No1]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Recei__114A936A]  DEFAULT (NULL) FOR [Receipt_Date]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Docum__123EB7A3]  DEFAULT ((0)) FOR [Document_ID]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Make___1332DBDC]  DEFAULT (NULL) FOR [Make_Date]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Make___14270015]  DEFAULT (N'') FOR [Make_ID]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Edit___151B244E]  DEFAULT (N'') FOR [Edit_By]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Edit___160F4887]  DEFAULT (NULL) FOR [Edit_Date]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Check__17036CC0]  DEFAULT (N'') FOR [Checked_By]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Check__17F790F9]  DEFAULT (NULL) FOR [Checked_Date]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Given__18EBB532]  DEFAULT (N'') FOR [Given_By]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Given__19DFD96B]  DEFAULT (NULL) FOR [Given_Date]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Origi__1AD3FDA4]  DEFAULT ((0)) FOR [Origin_ID]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Wareh__1BC821DD]  DEFAULT ((0)) FOR [Warehouse_ID]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Origi__1CBC4616]  DEFAULT (N'0') FOR [Origin_Type]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Exter__1DB06A4F]  DEFAULT (N'') FOR [External_Ref_No2]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Sent___1EA48E88]  DEFAULT (N'ramemon') FOR [Sent_To]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Sent___1F98B2C1]  DEFAULT (N'ramemon') FOR [Sent_By]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Sendi__208CD6FA]  DEFAULT (NULL) FOR [Sending_Reason]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF_receipt_master_Is_Active]  DEFAULT ((1)) FOR [Is_Active]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Advan__2DF28A67]  DEFAULT ((0)) FOR [Advance_Rate]
GO

ALTER TABLE [dbo].[RECEIPT_MASTER] ADD  CONSTRAINT [DF__receipt_m__Total__2EE6AEA0]  DEFAULT ((0)) FOR [Total_Amount]
GO


