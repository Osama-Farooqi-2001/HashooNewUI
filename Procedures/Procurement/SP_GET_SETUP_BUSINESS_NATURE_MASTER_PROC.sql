IF OBJECTPROPERTY(object_id('SP_GET_SETUP_BUSINESS_NATURE_MASTER'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SETUP_BUSINESS_NATURE_MASTER
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_SETUP_BUSINESS_NATURE_MASTER]
 
AS
	BEGIN --1
		 
			  SELECT
			   Business_Nature_ID = Business_Nature_ID
			  ,Business_Nature_Name = Business_Nature_Name
			  FROM  SETUP_BUSINESS_NATURE_MASTER
			  order by Business_Nature_Name
   
END --1