
/****** Object:  Table [dbo].[ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER_HISTORY]    Script Date: 4/20/2018 5:00:40 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER_HISTORY](
	[AMR_History_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Administrative_Material_Requisition_ID] [bigint] NOT NULL,
	[Transaction_ID] [varchar](20) NOT NULL,
	[Transaction_Date] [datetime] NOT NULL,
	[Material_Required_Date] [datetime] NULL,
	[Source_Ref_No] [varchar](20) NULL,
	[Comment] [text] NULL,
	[Total_Price] [money] NULL,
	[Status_ID] [bigint] NOT NULL,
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
	[Approved2_Comment] [varchar](255) NULL,
	[Approved3_By_ID] [varchar](50) NULL,
	[Approved3_Date] [datetime] NULL,
	[Approved3_Comment] [varchar](255) NULL,
	[Approved3_Commit_Date] [datetime] NULL,
	[Approved4_By_ID] [varchar](50) NULL,
	[Approved4_Date] [datetime] NULL,
	[Approved4_Comment] [varchar](50) NULL,
	[Approved4_Commit_Date] [datetime] NULL,
	[Approved5_By_ID] [varchar](50) NULL,
	[Approved5_Date] [datetime] NULL,
	[Approved5_Comment] [varchar](250) NULL,
	[Approved6_By_ID] [varchar](50) NULL,
	[Approved6_Date] [datetime] NULL,
	[Approved6_Comment] [varchar](255) NULL,
	[Approved7_By_ID] [varchar](50) NULL,
	[Approved7_Date] [datetime] NULL,
	[Approved7_Comment] [varchar](255) NULL,
	[Approved8_By_ID] [varchar](50) NULL,
	[Approved8_Date] [datetime] NULL,
	[Approved8_Comment] [varchar](255) NULL,
	[Received_By_ID] [varchar](50) NULL,
	[Received_Date] [datetime] NULL,
	[Received_Comment] [varchar](255) NULL,
	[Expenditure_Type_ID] [int] NULL,
	[Currency_ID] [bigint] NULL,
	[Is_Budgeted] [bit] NULL,
	[CatalogItem] [bit] NULL,
	[Is_Own_CRC] [bit] NULL,
	[CRC_Code] [varchar](15) NULL,
	[Deliver_To] [varchar](255) NULL,
	[Sales_Tax_WH_Perc] [money] NULL,
	[Income_Tax_WH_Perc] [money] NULL,
	[IsApproved1] [bit] NULL,
	[IsApproved2] [bit] NULL,
	[AMR_Type_ID] [int] NULL,
	[IsApproved3] [bit] NULL,
	[Acc_Dep] [money] NULL,
	[Is_Orignal] [bit] NULL,
	[IsApproved4] [bit] NULL,
	[Justification] [varchar](255) NULL,
	[Is_TechnicalAssessment] [bit] NULL,
	[Category_Id] [bigint] NULL,
	[IsApproved5] [bit] NULL,
	[IsApproved6] [bit] NULL,
	[IsApproved7] [bit] NULL,
	[IsApproved8] [bit] NULL,
	[Substitue_User] [varchar](50) NULL,
	[Is_Initiator_Reviewed_TA] [bit] NULL,
	[Order_For_Detail] [varchar](500) NULL,
	[Existing_Item_Detail] [varchar](250) NULL,
	[Budgeted_Value] [money] NULL,
	[BranchID] [int] NULL,
	[Is_Catalog] [bit] NULL,
	[Is_last_Approval] [bit] NULL,
	[Department_ID] [int] NULL,
	[Version] [int] NULL,
	[Request_For_Department_ID] [int] NULL,
	[Request_For_Department] [int] NULL,
 CONSTRAINT [PK_ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER_HISTORY] PRIMARY KEY CLUSTERED 
(
	[AMR_History_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Transaction_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


