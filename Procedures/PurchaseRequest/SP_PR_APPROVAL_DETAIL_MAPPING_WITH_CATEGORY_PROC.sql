IF OBJECTPROPERTY(object_id('SP_PR_APPROVAL_DETAIL_MAPPING_WITH_CATEGORY'), N'IsProcedure') = 1
DROP PROCEDURE [SP_PR_APPROVAL_DETAIL_MAPPING_WITH_CATEGORY]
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

CREATE PROCEDURE [dbo].[SP_PR_APPROVAL_DETAIL_MAPPING_WITH_CATEGORY]
(	
	 @PRCatgeoryApproval_Id int	
)
AS	

	SELECT 
	PRCatgeoryApproval_Id		=		SCM.PR_Approval_Source_ID,
	Category_ID					=		SCM.Category_ID,
	Category_Name				=		sbm.Category_Name,
	Flag						=		1
	FROM PR_APPROVAL_DETAIL_MAPPING_WITH_CATEGORY SCM
	INNER JOIN SETUP_CATEGORY_MASTER sbm ON sbm.Category_ID = SCM.Category_ID
	WHERE 1=1
	
	AND SCM.PRApproval_Id =  @PRCatgeoryApproval_Id
	  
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
				FROM PR_APPROVAL_DETAIL_MAPPING_WITH_CATEGORY t 
				WHERE 1=1 
				AND t.PRApproval_Id = @PRCatgeoryApproval_Id
			)

	ORDER BY Category_Name ASC