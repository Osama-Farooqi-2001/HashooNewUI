IF OBJECTPROPERTY(object_id('SP_GET_PRTYPE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PRTYPE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get PR Types
ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       22-12-2017       ZA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_PRTYPE]
 
AS
	BEGIN --1
		 
				SELECT
				AMR_Type_ID
			,	AMR_Type_Name
				
				FROM  SETUP_AMR_TYPE_MASTER
				ORDER BY AMR_Type_Name
END --1