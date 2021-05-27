 

/****** Object:  Table [dbo].[SETUP_DEPARTMENT_COA_MAPPING]    Script Date: 2/13/2020 10:21:21 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[SETUP_DEPARTMENT_COA_MAPPING](
	[Department_Mapping_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Company_ID] [int] NOT NULL,
	[Branch_ID] [int] NOT NULL,
	[Department_ID] [bigint] NOT NULL,
	[Department_COA_Code] [varchar](50) NULL,
	[Prepared_By_ID] [int] NOT NULL,
	[Prepared_Date] [datetime] NOT NULL,
	[Modified_By_ID] [int] NULL,
	[Modified_Date] [datetime] NULL,
	[Is_Active] [bit] NOT NULL,
 CONSTRAINT [PK_SETUP_DEPARTMENT_COA_MAPPING] PRIMARY KEY CLUSTERED 
(
	[Department_Mapping_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Object:  Table [dbo].[SETUP_SUPPLIER_COA_MAPPING]    Script Date: 2/13/2020 10:21:22 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[SETUP_SUPPLIER_COA_MAPPING](
	[Supplier_Mapping_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Company_ID] [int] NOT NULL,
	[Branch_ID] [int] NOT NULL,
	[Supplier_ID] [bigint] NOT NULL,
	[Supplier_COA_Code] [varchar](50) NULL,
	[Prepared_By_ID] [int] NOT NULL,
	[Prepared_Date] [datetime] NOT NULL,
	[Modified_By_ID] [int] NULL,
	[Modified_Date] [datetime] NULL,
	[Is_Active] [bit] NOT NULL,
 CONSTRAINT [PK_SETUP_SUPPLIER_COA_MAPPING] PRIMARY KEY CLUSTERED 
(
	[Supplier_Mapping_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Object:  Table [dbo].[SETUP_TAX_COA_MAPPING]    Script Date: 2/13/2020 10:21:22 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[SETUP_TAX_COA_MAPPING](
	[Tax_Mapping_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Company_ID] [int] NOT NULL,
	[Branch_ID] [int] NOT NULL,
	[Tax_Name] [varchar](100) NOT NULL,
	[Tax_Rate] [decimal](18, 2) NOT NULL,
	[Tax_COA_Code] [varchar](50) NULL,
	[Tax_COA_Title] [varchar](150) NULL,
	[Prepared_By_ID] [int] NOT NULL,
	[Prepared_Date] [datetime] NOT NULL,
	[Modified_By_ID] [int] NULL,
	[Modified_Date] [datetime] NULL,
	[Is_Active] [bit] NOT NULL,
 CONSTRAINT [PK_SETUP_TAX_MAPPING] PRIMARY KEY CLUSTERED 
(
	[Tax_Mapping_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Object:  Table [dbo].[SETUP_ITEM_CATEGORY_COA_MAPPING]    Script Date: 2/13/2020 10:21:22 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[SETUP_ITEM_CATEGORY_COA_MAPPING](
	[Item_Category_Mapping_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Company_ID] [int] NOT NULL,
	[Branch_ID] [int] NOT NULL,
	[Over_Group_Category_ID] [bigint] NOT NULL,
	[Item_Group_Category_ID] [bigint] NOT NULL,
	[Inventory_COA_Code] [varchar](50) NULL,
	[Inventory_COA_Title] [varchar](150) NULL,
	[Expense_COA_Code] [varchar](50) NULL,
	[Expense_COA_Title] [varchar](150) NULL,
	[Capex_COA_Code] [varchar](50) NULL,
	[Capex_COA_Title] [varchar](150) NULL,
	[Prepared_By_ID] [int] NOT NULL,
	[Prepared_Date] [datetime] NOT NULL,
	[Modified_By_ID] [int] NULL,
	[Modified_Date] [datetime] NULL,
	[Is_Active] [bit] NOT NULL,
 CONSTRAINT [PK_SETUP_ITEM_CATEGORY_MAPPING] PRIMARY KEY CLUSTERED 
(
	[Item_Category_Mapping_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Object:  Table [dbo].[SETUP_EXPENSE_TYPE_DETAIL_COA]    Script Date: 2/13/2020 10:21:22 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[SETUP_EXPENSE_TYPE_DETAIL_COA](
	[Expense_Type_Detail_COA_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Expense_Type_ID] [int] NOT NULL,
	[Department_ID] [bigint] NOT NULL,
	[COA_ID] [varchar](20) NOT NULL,
 CONSTRAINT [PK_SETUP_EXPENSE_TYPE_DETAIL_COA] PRIMARY KEY CLUSTERED 
(
	[Expense_Type_Detail_COA_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[SETUP_ITEM_CATEGORY_COA_MAPPING] ADD  CONSTRAINT [DF_SETUP_ITEM_CATEGORY_COA_MAPPING_Is_Active]  DEFAULT ((0)) FOR [Is_Active]
GO


