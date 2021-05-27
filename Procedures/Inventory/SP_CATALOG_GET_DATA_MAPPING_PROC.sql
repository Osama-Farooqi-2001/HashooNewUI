IF OBJECTPROPERTY(OBJECT_ID('SP_CATALOG_GET_DATA_MAPPING'), N'IsProcedure') = 1
DROP PROCEDURE SP_CATALOG_GET_DATA_MAPPING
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
   001       10-19-2017      AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/
--- exec [dbo].[SP_CATALOG_MASTER_GET_DATA] 'a'
CREATE PROCEDURE [dbo].[SP_CATALOG_GET_DATA_MAPPING]
(	
	 @p_CatalogID int
	,@CompanyID  int
	
)
AS	
	Select 
	Catalogue_ID   = SCM.Catalogue_ID,
	Branch_ID      = SCM.Branch_ID,
	IsActive       = (CASE WHEN SCM.IsActive = 1 THEN 'Yes' ELSE 'No' END) ,
	Branch_Name    = sbm.Branch_Name,
	Flag           = 1
	From SETUP_CATALOGUE_BRANCH_MAPPING SCM
	 INNER JOIN SETUP_BRANCH_MASTER sbm ON sbm.Branch_ID = SCM.Branch_ID
	Where 1=1
	AND SCM.Catalogue_ID = @p_CatalogID
	AND sbm.Company_ID = @CompanyID
	AND sbm.IsActive = 1
	--AND SCM.IsActive = 1
	  
	UNION ALL

	SELECT Catalogue_ID   = 0,
	Branch_ID			  = SCM.Branch_ID,
	IsActive              = (CASE WHEN SCM.IsActive = 1 THEN 'Yes' ELSE 'No' END) ,
	Branch_Name           = SCM.Branch_Name,
	Flag                  = 0
	FROM SETUP_BRANCH_MASTER SCM
	WHERE 1=1
	AND SCM.IsActive =1 
	AND SCM.Company_ID = @CompanyID
	AND Branch_ID NOT IN (SELECT Branch_ID FROM SETUP_CATALOGUE_BRANCH_MAPPING  t WHERE 1=1 AND t.Catalogue_ID = @p_CatalogID)

	ORDER BY Branch_Name