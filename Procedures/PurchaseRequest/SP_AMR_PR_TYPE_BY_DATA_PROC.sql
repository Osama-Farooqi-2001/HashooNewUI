IF OBJECTPROPERTY(object_id('SP_AMR_PR_TYPE_BY_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_AMR_PR_TYPE_BY_DATA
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
CREATE PROCEDURE [dbo].[SP_AMR_PR_TYPE_BY_DATA] 
@Is_Catalog as bit  -- prepared by user
AS
BEGIN

          IF @Is_Catalog = 1


			SELECT AMR.AMR_Type_ID,AMR.AMR_Type_Name
		    FROM SETUP_AMR_TYPE_MASTER AMR
			WHERE 1=1
			AND Show_InCatalogue = @Is_Catalog
			ORDER BY AMR.AMR_Type_ID ASC

		  ELSE

		  SELECT AMR_Type_ID,AMR_Type_Name
		    FROM SETUP_AMR_TYPE_MASTER
			WHERE 1=1
		   AND Show_InNonCatalogue = 1
			 ORDER BY AMR_Type_ID ASC
			 
END