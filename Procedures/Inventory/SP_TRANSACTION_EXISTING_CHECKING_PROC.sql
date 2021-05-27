IF OBJECTPROPERTY(object_id('SP_TRANSACTION_EXISTING_CHECKING'), N'IsProcedure') = 1
DROP PROCEDURE [SP_TRANSACTION_EXISTING_CHECKING]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Item Detail Data of Catalogue.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       10-19-2017      AA			  Created.     
   002		 21-03-2018		 ZA			  Script Added.
                
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_TRANSACTION_EXISTING_CHECKING]

(	
	@TransactionID Nvarchar(Max)
)

AS	

BEGIN
SELECT Transaction_ID 
FROM Receipt_master 
WHERE 1=1
AND  Checked_Date Is Not NULL 
AND Transaction_ID = @TransactionID
END



