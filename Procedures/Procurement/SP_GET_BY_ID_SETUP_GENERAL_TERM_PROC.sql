IF OBJECTPROPERTY(object_id('SP_GET_BY_ID_SETUP_GENERAL_TERM'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_BY_ID_SETUP_GENERAL_TERM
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

CREATE PROCEDURE [dbo].[SP_GET_BY_ID_SETUP_GENERAL_TERM]
 (
 @p_GeneralTermID int
 )
AS
	BEGIN --1
		 
			  SELECT
			   Terms = Terms
			   ,Description = Description
			   ,Isactive = Isactive
			  FROM  SETUP_GENERAL_TERMS
			 WHERE 1=1
			 AND GeneraltermID = @p_GeneralTermID
   
END --1