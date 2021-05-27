
/****** Object:  Table [dbo].[ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL_HISTORY]    Script Date: 4/20/2018 5:03:24 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL_HISTORY](
	[AMR_Detail_History_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[AMR_Item_Detail_ID] [bigint] NOT NULL,
	[Administrative_Material_Requisition_ID] [bigint] NOT NULL,
	[Item_ID] [varchar](50) NOT NULL,
	[Item_Description] [text] NULL,
	[Quantity] [int] NOT NULL,
	[Purpose_ID] [bigint] NOT NULL,
	[Department_Detail_ID] [bigint] NULL,
	[User_ID] [varchar](50) NULL,
	[Payment_Mode_ID] [int] NULL,
	[Supplier_ID] [bigint] NULL,
	[Estimated_Unit_Price] [money] NOT NULL,
	[Payment_Terms] [varchar](255) NULL,
	[From_Series] [varchar](50) NULL,
	[To_Series] [varchar](50) NULL,
	[BudgetHead_Name] [varchar](255) NULL,
	[Employee_ID] [bigint] NULL,
	[Sales_Tax_Perc] [money] NULL,
	[Tag_Number] [varchar](29) NULL,
	[Capex_Ref_No] [varchar](20) NULL,
	[Expense_Budget_ID] [bigint] NULL,
	[Acc_Dep] [money] NULL,
	[Book_Value] [money] NULL,
	[Category_ID] [bigint] NULL,
 CONSTRAINT [PK_ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL_HISTORY] PRIMARY KEY CLUSTERED 
(
	[AMR_Detail_History_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


