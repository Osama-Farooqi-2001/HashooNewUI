/*
*******************************************************************************

-- Description / Purpose: -- Create procedure CER Type DD values

HA = Hussain Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________         
   001		 12-08-2022       HA              created           
</ChangeLog>

*******************************************************************************
*/
create PROCEDURE [dbo].[SP_AMR_CER_TYPE_BY_DATA] 
@Is_Catalog as bit  -- prepared by user
AS
BEGIN

          IF @Is_Catalog = 1


			SELECT AMR.AMR_CER_Type_ID,AMR.AMR_CER_Type_Name
		    FROM SETUP_AMR_CER_TYPE_MASTER AMR
			WHERE 1=1
			AND Show_InCatalogue = @Is_Catalog
			ORDER BY AMR.AMR_CER_Type_ID ASC

		  ELSE

		  SELECT AMR_CER_Type_ID,AMR_CER_Type_Name
		    FROM SETUP_CER_AMR_CER_TYPE_MASTER
			WHERE 1=1
		   AND Show_InNonCatalogue = 1
			 ORDER BY AMR_CER_Type_ID ASC
			 
END