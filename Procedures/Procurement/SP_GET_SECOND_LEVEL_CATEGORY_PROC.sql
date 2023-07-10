IF OBJECTPROPERTY(object_id('SP_GET_SECOND_LEVEL_CATEGORY'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SECOND_LEVEL_CATEGORY 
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


CREATE PROCEDURE [dbo].[SP_GET_SECOND_LEVEL_CATEGORY](
  @p_Branch_ID             INT
 , @p_Iscatalogue           BIT 
 ,@p_Isbudgeted            BIT
 ,@p_Expenditure_type_id   INT 
 ,@p_Amr_Type_ID           INT
 ,@p_PRValue               Decimal(18,2)
 ,@p_Category_ID           INT
)
 
AS
--DECLARE @BranchType nvarchar(100)
  BEGIN --1
     --      SELECT @BranchType  = Branch_type
		   --FROM SETUP_BRANCH_MASTER 
		   --WHERE 1=1
		   --AND Branch_ID = @p_Branch_ID
          
		-- IF  @p_Branch_ID = 16
		-- BEGIN
		-- SELECT smcm.F_Code,smcm.Employee_ID,sepm.User_ID
		--	   FROM SETUP_PRAPPROVAL2NDLEVELCATEGORY sph
		--		INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID
		--		LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.Employee_ID = sph.Employee_ID 
		--		LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
		--		INNER JOIN SETUP_PR_SECONDLEVELMAPPING selm ON selm.PRCategoryApproval_Id  = sph.PRCategoryApproval_Id AND sph.Branch_Id = 1
		--	WHERE  1=1
		--	AND ( sph.Branch_ID		=		1 OR sepm.Branch_ID = 1)
		--	AND iscatalogue			=	@p_Iscatalogue
		--	AND is_budgeted			=	@p_Isbudgeted
		--	AND expenditure_type_id =	@p_Expenditure_type_id
		--	AND selm.is_active			=   1
		--	AND sph.Is_Active			=   1
		--	AND amr_Type_ID			=   @p_Amr_Type_ID
		----	AND (selm.Category_ID         =   @p_Category_ID OR 
		--	AND (selm.Category_ID = @p_Category_ID OR @p_Category_ID = -1)
		--	AND (Value_From >= @p_PRValue AND Value_To <= @p_PRValue) 
		--	AND sepm.User_ID IS NOT NULL
		--	--AND sph.Branch_Type		= @BranchType

		--	 UNION
		--	SELECT smcm.F_Code,smcm.Employee_ID,sepm.User_ID
		--	FROM SETUP_PRAPPROVAL2NDLEVELCATEGORY sph
		--	 INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID
		--	 LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.Employee_ID = sph.Employee_ID 
		--	 LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
		--	 INNER JOIN SETUP_PR_SECONDLEVELMAPPING selm ON selm.PRCategoryApproval_Id = sph.PRCategoryApproval_Id AND sph.Branch_Id = 1
		--	WHERE 1=1
		--	AND ( sph.Branch_ID		=		1 OR sepm.Branch_ID = 1)
		--	AND iscatalogue			= @p_Iscatalogue
		--	AND is_budgeted			= @p_Isbudgeted
		--	AND expenditure_type_id = @p_Expenditure_type_id
		--	AND selm.is_active			=   1
		--	AND sph.Is_Active			=   1
		--	AND amr_Type_ID			= @p_Amr_Type_ID
		--	AND amr_Type_ID			= @p_Amr_Type_ID
		--	AND (selm.Category_ID = @p_Category_ID OR @p_Category_ID = -1)
		--	AND (@p_PRValue Between Value_From AND Value_To)
		--	AND sepm.User_ID IS NOT NULL
		-- END
		-- ELSE
		-- BEGIN
			SELECT smcm.F_Code,smcm.Employee_ID,sepm.User_ID
			   FROM SETUP_PRAPPROVAL2NDLEVELCATEGORY sph
				INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID
				LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.Employee_ID = sph.Employee_ID 
				LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
				INNER JOIN SETUP_PR_SECONDLEVELMAPPING selm ON selm.PRCategoryApproval_Id  = sph.PRCategoryApproval_Id AND sph.Branch_Id = @p_Branch_ID
			WHERE  1=1
			AND (sph.IsHOAuthority = 1 AND  sph.Branch_ID		=		@p_Branch_ID OR sepm.Branch_ID = @p_Branch_ID)
			AND iscatalogue			=	@p_Iscatalogue
			AND is_budgeted			=	@p_Isbudgeted
			AND expenditure_type_id =	@p_Expenditure_type_id
			AND selm.is_active			=   1
			AND sph.Is_Active			=   1
			AND amr_Type_ID			=   @p_Amr_Type_ID
		--	AND (selm.Category_ID         =   @p_Category_ID OR 
			AND (selm.Category_ID = @p_Category_ID OR @p_Category_ID = -1)
			AND (Value_From >= @p_PRValue AND Value_To <= @p_PRValue) 
			AND sepm.User_ID IS NOT NULL
			--AND sph.Branch_Type		= @BranchType

			 UNION
			SELECT smcm.F_Code,smcm.Employee_ID,sepm.User_ID
			FROM SETUP_PRAPPROVAL2NDLEVELCATEGORY sph
			 INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID
			 LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.Employee_ID = sph.Employee_ID 
			 LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
			 INNER JOIN SETUP_PR_SECONDLEVELMAPPING selm ON selm.PRCategoryApproval_Id = sph.PRCategoryApproval_Id AND sph.Branch_Id = @p_Branch_ID
			WHERE 1=1
			AND (sph.IsHOAuthority = 1 AND  sph.Branch_ID		=		@p_Branch_ID OR sepm.Branch_ID = @p_Branch_ID)
			AND iscatalogue			= @p_Iscatalogue
			AND is_budgeted			= @p_Isbudgeted
			AND expenditure_type_id = @p_Expenditure_type_id
			AND selm.is_active			=   1
			AND sph.Is_Active			=   1
			AND amr_Type_ID			= @p_Amr_Type_ID
			AND amr_Type_ID			= @p_Amr_Type_ID
			AND (selm.Category_ID = @p_Category_ID OR @p_Category_ID = -1)
			AND (@p_PRValue Between Value_From AND Value_To)
			AND sepm.User_ID IS NOT NULL
			--END
			--AND sph.Branch_Type		= @BranchType
   END --1

  