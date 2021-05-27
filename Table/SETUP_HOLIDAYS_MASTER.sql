 

CREATE TABLE [dbo].[SETUP_HOLIDAYS_MASTER](
	[Holidays_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Holiday_Date] Nvarchar(max) NULL,
	[Holiday] Nvarchar(max) NULL,
	[Created_by_ID] int,
	[Created_Date] Datetime,
	[Modify_By_ID] int,
	[modify_Date] Datetime
 CONSTRAINT [PK_SETUP_HOLIDAYS_MASTER] PRIMARY KEY CLUSTERED 
(
	[Holidays_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


