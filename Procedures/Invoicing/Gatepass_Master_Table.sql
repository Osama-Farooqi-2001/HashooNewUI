CREATE TABLE [dbo].[Gatepass_Master](
       [Gatepass_ID] [bigint] IDENTITY(1,1) NOT NULL,
       [Transaction_ID] [varchar](20) NOT NULL,
       [Gatepass_Date] [date] NULL,
       [Department_ID] [bigint] NOT NULL,
       [Property_ID] [bigint] NOT NULL,
       [Gatepass_Reason_ID] [bigint] NOT NULL,
       [Is_Returnable] [bit] NULL,
       [Issue_Type] [char](1) NULL,
       [Issue_To_ID] [bigint] NULL,
       [Company_ID] [bigint] NOT NULL,
       [Is_Active] [bit] NOT NULL,
       [Created_By_ID] [bigint] NOT NULL,
       [Created_Date] [datetime] NOT NULL,
       [Modified_By_ID] [bigint] NULL,
       [Modified_Date] [datetime] NULL,
       [Approval1_By_ID] [bigint] NULL,
       [Approval1_Date] [datetime] NULL,
       [Approval2_By_ID] [bigint] NULL,
       [Approval2_Date] [datetime] NULL,
       [Approval3_By_ID] [bigint] NULL,
       [Approval3_Date] [datetime] NULL,
       [Approval4_By_ID] [bigint] NULL,
       [Approval4_Date] [datetime] NULL,
       [Approval5_By_ID] [bigint] NULL,
       [Approval5_Date] [datetime] NULL,
       [Approval6_By_ID] [bigint] NULL,
       [Approval6_Date] [datetime] NULL,
       [Is_Closed] [bit] NULL,
       [Closed_By_ID] [bigint] NULL,
       [Closed_Date] [datetime] NULL,
CONSTRAINT [PK_Gatepass_Master] PRIMARY KEY CLUSTERED 
(
       [Gatepass_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
