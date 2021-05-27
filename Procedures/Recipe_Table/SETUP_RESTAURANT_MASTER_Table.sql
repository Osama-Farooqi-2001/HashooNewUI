CREATE TABLE [dbo].[SETUP_RESTAURANT_MASTER](
	[Restaurant_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Restaurant_Name] nvarchar(100) NOT NULL,
	[Department_Code] [int] not NULL,
	[Property_ID] [int] not NULL,
	[Created_By_ID] [int] not NULL,
	[Created_Date] [datetime] not NULL,
	[Modified_By_ID] [int] NULL,
	[Modified_Date] [datetime] NULL,
	 
) ON [PRIMARY]
GO