IF OBJECTPROPERTY(object_id('SP_CATALOG_GET_DATA_BY_BRANCH'), N'IsProcedure') = 1
DROP PROCEDURE [SP_CATALOG_GET_DATA_BY_BRANCH]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get catalog list on basis of branch

MO = Muhammad Owais


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       29-04-2019       MO			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_CATALOG_GET_DATA_BY_BRANCH]
(	
	@Property_ID  NVARCHAR(20)
)
AS	

	Select 
	DISTINCT
	SCM.Catalog_Title
	From SETUP_CATALOGUE_BRANCH_MAPPING SCBM
	INNER JOIN SETUP_CATALOG_MASTER SCM ON SCM.Catalog_ID = SCBM.Catalogue_ID
	Where 1=1
	AND (SCBM.Branch_ID = @Property_ID OR @Property_ID = '-1')
	AND SCM.Is_Active = 1
	ORDER BY 1
