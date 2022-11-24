/*
*******************************************************************************

-- Description / Purpose: -- Table created to add supplier revision

HA = Hussain Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       21-09-2022      HA			  Created.                

</ChangeLog>

*******************************************************************************
*/
CREATE TABLE [dbo].[Supplier_Request_Detail](
	[Supplier_ID] [bigint] NULL,
	[Supplier_Request_Master_ID] [bigint] NULL,
	[User_ID] [nvarchar](250) NULL
) ON [PRIMARY]

GO

