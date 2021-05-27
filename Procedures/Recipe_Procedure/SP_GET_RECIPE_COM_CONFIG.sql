IF OBJECTPROPERTY(object_id('SP_GET_RECIPE_COM_CONFIG'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_RECIPE_COM_CONFIG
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


CREATE PROCEDURE [dbo].[SP_GET_RECIPE_COM_CONFIG](
   @Unit_ID           Varchar(100) 
  
)
 
AS
 
  BEGIN --1
     DECLARE @Branch_ID int
	 
		 SELECT Is_Parent,Unit
		 FROM setup_recipe_com_config
		 WHERE unit = @Unit_ID

		    
   END --1