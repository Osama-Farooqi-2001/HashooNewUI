/*
*******************************************************************************

-- Description / Purpose: -- Create Table for supplier financial status.
HA = Hussain Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       21-10-2022       HA			  Created.                  
</ChangeLog>

*******************************************************************************
*/
CREATE TABLE [dbo].[Setup_Supplier_Financial_Status](
	[Financial_Status_ID] [int] IDENTITY(1,1) NOT NULL,
	[Financial_Status_Name] [nvarchar](30) NOT NULL,
	[Show_For_NTN] [bit] NOT NULL,
	[Show_For_STRN] [bit] NOT NULL,
	[Is_Active] [bit] Not NULL,
	[Created_By] [int]  NULL,
	[Created_Date] [datetime]  NULL,
	[Modified_By] [int]  NULL,
	[Modified_Date] [datetime]  NULL,

 CONSTRAINT [PK_Setup_Supplier_Financial_Status] PRIMARY KEY CLUSTERED 
(
	[Financial_Status_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
