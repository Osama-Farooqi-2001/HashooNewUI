IF OBJECTPROPERTY(object_id('SP_PR_GET_2NDLEVELMAPPING'), N'IsProcedure') = 1
DROP PROCEDURE [SP_PR_GET_2NDLEVELMAPPING]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get 2nd Level Mapping or PR.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______			_____________________________________
   001       16-02-2018      ZA				Created.         
            
</ChangeLog>
*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_PR_GET_2NDLEVELMAPPING]
(	
	 @PRCatgeoryApproval_Id int	
)
AS	

	SELECT 
	PRCatgeoryApproval_Id		=		SCM.PRCategoryApproval_Id,
	Category_ID					=		SCM.Category_ID,
	Category_Name				=		sbm.Category_Name,
	Flag						=		1
	FROM SETUP_PR_SECONDLEVELMAPPING SCM
	INNER JOIN SETUP_CATEGORY_MASTER sbm ON sbm.Category_ID = SCM.Category_ID
	WHERE 1=1
	AND SCM.Is_Active = 1
	AND SCM.PRCategoryApproval_Id = @PRCatgeoryApproval_Id
	  
	UNION ALL

	SELECT Category_ID    = 0,	
	Category_ID			  = SCM.Category_ID,
	Category_Name         = SCM.Category_Name,
	Flag                  = 0
	FROM SETUP_CATEGORY_MASTER SCM
	WHERE 1=1
	AND Root_Category_ID <> 0 
	AND Root_Category_ID 
	NOT IN (
				SELECT Category_ID 
				FROM SETUP_CATEGORY_MASTER 
				WHERE 1=1 
				AND Root_Category_ID <> 0
			)
	AND SCM.Category_ID
	NOT IN (
				SELECT Category_ID 
				FROM SETUP_PR_SECONDLEVELMAPPING t 
				WHERE 1=1 
				AND t.PRCategoryApproval_Id = @PRCatgeoryApproval_Id
				AND t.Is_Active = 1
			)

	ORDER BY Category_Name ASC