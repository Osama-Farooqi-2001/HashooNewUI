IF OBJECTPROPERTY(object_id('SP_GET_SETUP_GENERAL_TERM'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SETUP_GENERAL_TERM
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

CREATE PROCEDURE [dbo].[SP_GET_SETUP_GENERAL_TERM]
 
AS
	BEGIN --1
		 
					SELECT
					Terms				=		Terms
			  ,		Description			=		Description
			  ,		Isactive			=		CASE WHEN Isactive = 1 THEN 'Yes' ELSE 'No' END
			  ,		GeneralTermID		=		GeneralTermID
			  ,		Is_Default			=		CASE WHEN Is_Default = 1 THEN 'Yes' ELSE 'No' END
					FROM  SETUP_GENERAL_TERMS
					ORDER BY 1
   
END --1