/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Version of Purchase Order.
HA = Hussain Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       23-08-2022       HA			  Created.                  
</ChangeLog>

*******************************************************************************
*/
CREATE TABLE [dbo].[SETUP_AMR_SUB_TYPE_MASTER](
	[AMR_SUB_Type_ID] [int] IDENTITY(1,1) NOT NULL,
	[AMR_SUB_Type_Name] [varchar](25) NOT NULL,
	[AMR_Type_ID] [int] NOT NULL,
	[Is_Active] [bit] Not NULL,
	[Created_By] [int]  NULL,
	[Created_Date] [datetime]  NULL,
	[Modified_By] [int]  NULL,
	[Modified_Date] [datetime]  NULL,

 CONSTRAINT [PK_SETUP_AMR_SUB_TYPE_MASTER] PRIMARY KEY CLUSTERED 
(
	[AMR_SUB_Type_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

insert into [SETUP_AMR_SUB_TYPE_MASTER](AMR_SUB_Type_Name,AMR_Type_ID,Is_Active,Created_By,Created_Date,Modified_By,Modified_Date)
values
('Normal',8,1,1,GETDATE(),1,GETDATE()),
('Urgent',8,1,1,GETDATE(),1,GETDATE()),
('Emergency',8,1,1,GETDATE(),1,GETDATE()),
('EXPOST Facto',8,1,1,GETDATE(),1,GETDATE())


