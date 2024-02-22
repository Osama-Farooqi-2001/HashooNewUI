IF OBJECTPROPERTY(object_id('SP_GET_F_CODE_FOR_APPROVAL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_F_CODE_FOR_APPROVAL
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


CREATE PROCEDURE [dbo].[SP_GET_F_CODE_FOR_APPROVAL](
	@p_Branch_ID				INT
 ,	@p_Iscatalogue				BIT 
 ,	@p_Isbudgeted				BIT
 ,	@p_Expenditure_type_id		INT 
 ,	@p_Amr_Type_ID				INT
 ,	@p_PRValue					DECIMAL(18,2)
 ,	@p_Approval_Sequence		INT
 ,	@Major_Group_Category_ID	INT
)
 
AS
DECLARE @BranchType nvarchar(100)
,       @Count int
,		@CompanyId INT
,		@HoAuthorityBranchId INT = 1

  BEGIN --1
			
			SELECT @BranchType  = Branch_type, @CompanyId = Company_ID
			FROM SETUP_BRANCH_MASTER 
			WHERE 1=1
			AND Branch_ID = @p_Branch_ID
          
			IF @p_Isbudgeted <> 0
			BEGIN -- BUDGETED NOT EQUAL 0
					IF EXISTS(	SELECT 1 FROM SETUP_PRAPPROVAL_HIERARCHY sph
								INNER JOIN PR_APPROVAL_DETAIL_MAPPING_WITH_CATEGORY padmwc ON sph.PRApproval_Id = padmwc.PRApproval_Id
								WHERE 1=1
								AND sph.Branch_ID		=	@p_Branch_ID
								AND iscatalogue			=	@p_Iscatalogue
								AND isbudgeted			=	@p_Isbudgeted
								AND expenditure_type_id =	@p_Expenditure_type_id
								AND sph.Is_Active		=	1 
								AND sph.amr_Type_ID		=	@p_Amr_Type_ID
								AND Approval_Sequence	=	@p_Approval_Sequence
								AND padmwc.Category_ID  IS NOT NULL
							)


					BEGIN -- IF EXISTS BUDGETED NOT EQUAL 0
							 SELECT smcm.F_Code
								  ,sph.IslastApproved
								  ,smcm.Employee_ID
								  ,CONCAT_WS(' ',sepm.First_Name, sepm.Middle_Name, sepm.Last_Name) AS Name
								  ,ftm.Designation 
								  ,Is_Editable 
							  FROM SETUP_PRAPPROVAL_HIERARCHY sph
								INNER JOIN PR_APPROVAL_DETAIL_MAPPING_WITH_CATEGORY padmwc ON sph.PRApproval_Id = padmwc.PRApproval_Id
								INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID	AND sph.Branch_ID = @p_Branch_ID					
								LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code 
								INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code
								LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
								LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID
								 WHERE 1=1
								--AND (sph.IsHOAuthority = 1 AND  sph.Branch_ID		=		@p_Branch_ID OR sepm.Branch_ID = @p_Branch_ID)
									AND sepm.Branch_Id = CASE WHEN sph.IsHOAuthority = 1  
							         THEN 1
									 ELSE @p_Branch_ID END
								AND iscatalogue			=	@p_Iscatalogue
								AND isbudgeted			=	@p_Isbudgeted
								AND expenditure_type_id =	@p_Expenditure_type_id
								AND sph.Is_Active		=	1 
								AND sph.amr_Type_ID		=	@p_Amr_Type_ID
								AND MCU.CompanyID		=	@CompanyId
								AND Approval_Sequence	=	@p_Approval_Sequence
								AND padmwc.Category_ID  =   @Major_Group_Category_ID 
					END  -- IF EXISTS BUDGETED NOT EQUAL 0

					ELSE -- IF NOT EXISTS ELSE BUDGETED NOT EQUAL 0
					BEGIN -- ELSE BEGIN
					SELECT smcm.F_Code,sph.IslastApproved,smcm.Employee_ID
					  ,CONCAT_WS(' ',sepm.First_Name, sepm.Middle_Name, sepm.Last_Name) AS Name
					  ,ftm.Designation 
					  ,Is_Editable
					   FROM SETUP_PRAPPROVAL_HIERARCHY sph
						INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID AND sph.Branch_ID = @p_Branch_ID	
						LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code 
						LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code 
						LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
						LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID
					WHERE  1=1
					--	AND (sph.IsHOAuthority = 1 AND  sph.Branch_ID		=		@p_Branch_ID OR sepm.Branch_ID = @p_Branch_ID)
					AND sepm.Branch_Id = CASE WHEN sph.IsHOAuthority = 1  
							         THEN 1
									 ELSE @p_Branch_ID END
					AND iscatalogue			=	@p_Iscatalogue
					AND isbudgeted			=	@p_Isbudgeted
					AND expenditure_type_id =	@p_Expenditure_type_id
					AND sph.Is_Active		=	1
					AND MCU.CompanyID		=	@CompanyId
					AND sepm.IsActive		=	1
					AND amr_Type_ID			=	@p_Amr_Type_ID
					AND (Value_From >= 0 AND Value_To <= @p_PRValue) 
					AND Approval_Sequence	=	@p_Approval_Sequence
					AND sph.Branch_Type		=	@BranchType

					 UNION
					SELECT smcm.F_Code,sph.IslastApproved,smcm.Employee_ID
					 ,CONCAT_WS(' ',sepm.First_Name, sepm.Middle_Name, sepm.Last_Name) AS Name
					  ,ftm.Designation
					  ,Is_Editable
					FROM SETUP_PRAPPROVAL_HIERARCHY sph
					 INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID AND sph.Branch_ID = @p_Branch_ID	
					 LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code
					 LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code 
					 LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
					 LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID
					WHERE 1=1
					AND sepm.Branch_Id = CASE WHEN sph.IsHOAuthority = 1  
							         THEN 1
									 ELSE @p_Branch_ID END
					--AND (sph.IsHOAuthority = 1 AND  sph.Branch_ID		=		@p_Branch_ID OR sepm.Branch_ID = @p_Branch_ID)
					AND iscatalogue			=	@p_Iscatalogue
					AND isbudgeted			=	@p_Isbudgeted
					AND expenditure_type_id =	@p_Expenditure_type_id
					AND sph.Is_Active		=	1
					AND MCU.CompanyID		=	@CompanyId
					AND sepm.IsActive		=	1
					AND amr_Type_ID			=	@p_Amr_Type_ID
					AND (@p_PRValue Between Value_From AND Value_To)
					AND Approval_Sequence	=	@p_Approval_Sequence
					AND sph.Branch_Type		=	@BranchType
				END	-- END OF ELSE
			END -- BUDGETED NOT EQUAL 0
			
			ELSE -- BUDGETED EQUAL TO 0
			BEGIN

			  IF EXISTS(	SELECT 1 FROM SETUP_PRAPPROVAL_HIERARCHY sph
							INNER JOIN PR_APPROVAL_DETAIL_MAPPING_WITH_CATEGORY padmwc ON sph.PRApproval_Id = padmwc.PRApproval_Id
							WHERE 1=1
							AND sph.Branch_ID		=	@p_Branch_ID
							AND iscatalogue			=	@p_Iscatalogue
							AND isbudgeted			=	@p_Isbudgeted
							AND expenditure_type_id =	@p_Expenditure_type_id
							AND sph.Is_Active		=	1 
							AND sph.amr_Type_ID		=	@p_Amr_Type_ID
							AND Approval_Sequence	=	@p_Approval_Sequence
							AND padmwc.Category_ID  IS NOT NULL
						)

				BEGIN --IF EXISTS
					     SELECT smcm.F_Code
							  ,sph.IslastApproved
							  ,smcm.Employee_ID
							  ,CONCAT_WS(' ',sepm.First_Name, sepm.Middle_Name, sepm.Last_Name) AS Name
							  ,ftm.Designation 
							  ,Is_Editable 
						  FROM SETUP_PRAPPROVAL_HIERARCHY sph
							INNER JOIN PR_APPROVAL_DETAIL_MAPPING_WITH_CATEGORY padmwc ON sph.PRApproval_Id = padmwc.PRApproval_Id
							INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID					
							LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code 
							INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code
							LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
							LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID
							 WHERE 1=1
							 AND sepm.Branch_Id = CASE WHEN sph.IsHOAuthority = 1  
							         THEN 1
									 ELSE @p_Branch_ID END
							--	AND (sph.IsHOAuthority = 1 AND  sph.Branch_ID		=		@p_Branch_ID OR sepm.Branch_ID = @p_Branch_ID)
							AND iscatalogue			=	@p_Iscatalogue
							AND isbudgeted			=	@p_Isbudgeted
							AND expenditure_type_id =	@p_Expenditure_type_id
							AND sph.Is_Active		=	1 
							AND MCU.CompanyID		=	@CompanyId
							AND sepm.IsActive		=	1
							AND sph.amr_Type_ID		=	@p_Amr_Type_ID
							AND Approval_Sequence	=	@p_Approval_Sequence
							AND padmwc.Category_ID  =   @Major_Group_Category_ID 
				END --IF EXISTS

				ELSE
				BEGIN
				SELECT smcm.F_Code
				      ,sph.IslastApproved
					  ,smcm.Employee_ID
					  ,CONCAT_WS(' ',sepm.First_Name, sepm.Middle_Name, sepm.Last_Name) AS Name
					  ,ftm.Designation 
					  ,Is_Editable
				   FROM SETUP_PRAPPROVAL_HIERARCHY sph
					INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID	AND sph.Branch_ID = @p_Branch_ID			
					LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code 
					INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code
					LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
					LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID
				WHERE  1=1
				--AND (sph.IsHOAuthority = 1 AND  sph.Branch_ID		=		@p_Branch_ID OR sepm.Branch_ID = @p_Branch_ID)
				AND sepm.Branch_Id = CASE WHEN sph.IsHOAuthority = 1  
							         THEN 1
									 ELSE @p_Branch_ID END
				AND iscatalogue			=		@p_Iscatalogue
				AND isbudgeted			=		@p_Isbudgeted
				AND expenditure_type_id =		@p_Expenditure_type_id
				AND sph.Is_Active		=		1
				AND sepm.IsActive		=		1
				AND MCU.CompanyID		=	@CompanyId
				AND amr_Type_ID			=		@p_Amr_Type_ID
				AND (Value_From >= @p_PRValue AND Value_To <= @p_PRValue) 
				AND Approval_Sequence	=		@p_Approval_Sequence
				AND sph.Branch_Type		=		@BranchType

				 UNION
				SELECT smcm.F_Code
				      ,sph.IslastApproved
					  ,smcm.Employee_ID
					  ,CONCAT_WS(' ',sepm.First_Name, sepm.Middle_Name, sepm.Last_Name) AS Name
					  ,ftm.Designation
					  ,Is_Editable
				FROM SETUP_PRAPPROVAL_HIERARCHY sph
				 INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID and sph.Branch_ID = @p_Branch_ID
				 LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code 
				 INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code
				 LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
				 LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID
				WHERE 1=1
				--AND (sph.IsHOAuthority = 1 AND  sph.Branch_ID		=		@p_Branch_ID OR sepm.Branch_ID = @p_Branch_ID)
				AND sepm.Branch_Id = CASE WHEN sph.IsHOAuthority = 1  
							         THEN 1
									 ELSE @p_Branch_ID END
				AND iscatalogue			=		@p_Iscatalogue
				AND isbudgeted			=		@p_Isbudgeted
				AND expenditure_type_id =		@p_Expenditure_type_id
				AND sph.Is_Active		=		1
				AND sepm.IsActive		=		1
				AND MCU.CompanyID		=	@CompanyId
				AND amr_Type_ID			=		@p_Amr_Type_ID
				AND (@p_PRValue Between Value_From AND Value_To)
				AND Approval_Sequence	=		@p_Approval_Sequence
				AND sph.Branch_Type		=		@BranchType
				END
			END -- BUDGETED EQUAL TO 0
   END --1