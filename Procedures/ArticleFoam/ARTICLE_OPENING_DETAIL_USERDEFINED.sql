IF OBJECTPROPERTY(OBJECT_ID('ARTICLE_OPENING_DETAIL'), N'IsUserTable') = 1
DROP TYPE ARTICLE_OPENING_DETAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TYPE [dbo].[ARTICLE_OPENING_DETAIL] AS TABLE(
	[Over_Group_ID] [bigint] NOT NULL,
	[Major_Group_ID] [bigint] NOT NULL,
	[Item_Group_ID] [bigint] NOT NULL,
	[Article_Name] [nvarchar](250) NOT NULL,
	[Description] [nvarchar](max) NULL,
	[Unit_Of_Measurement] [nvarchar](50) NULL,
	[Expense_Type] [int] NOT NULL,
	[Item_Type] [nvarchar](5) NOT NULL,
	[Perishable] [nvarchar](5) NOT NULL,
	[Most_Frequent] [nvarchar](5) NOT NULL,
	[Serialized] [nvarchar](5) NOT NULL,
	[Is_Store_Item] [nvarchar](5) NOT NULL
)
GO


