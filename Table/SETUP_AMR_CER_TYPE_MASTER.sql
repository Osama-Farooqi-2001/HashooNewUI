CREATE TABLE [dbo].[SETUP_AMR_CER_TYPE_MASTER](
	[AMR_CER_Type_ID] [int] IDENTITY(1,1) NOT NULL,
	[AMR_CER_Type_Name] [varchar](25) NOT NULL,
	[Show_InCatalogue] [bit] NULL,
	[Show_InNonCatalogue] [bit] NULL,
 CONSTRAINT [PK_SETUP_AMR_CER_TYPE_MASTER] PRIMARY KEY CLUSTERED 
(
	[AMR_CER_Type_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

insert into [SETUP_AMR_CER_TYPE_MASTER](AMR_CER_Type_Name,Show_InCatalogue,Show_InNonCatalogue)
values
('Normal',1,1),
('Urgent',1,1),
('Emergency',1,1),
('EXPOST Facto',1,1)


