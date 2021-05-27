
/****** Object:  Table [dbo].[Meal_Period_Master]    Script Date: 1/4/2019 7:49:11 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Meal_Period_Master](
	[Meal_Period_ID] [int] IDENTITY(1,1) NOT NULL,
	[Meal_Period] [nvarchar](100) NULL,
 CONSTRAINT [PK_Meal_Period_Master] PRIMARY KEY CLUSTERED 
(
	[Meal_Period_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


