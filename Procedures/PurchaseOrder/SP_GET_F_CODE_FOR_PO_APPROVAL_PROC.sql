IF OBJECTPROPERTY(OBJECT_ID('SP_GET_F_CODE_FOR_PO_APPROVAL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_F_CODE_FOR_PO_APPROVAL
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

CREATE PROCEDURE [dbo].[SP_GET_F_CODE_FOR_PO_APPROVAL]
(

  @p_Branch_ID             INT
 ,@p_Iscatalogue           BIT 
 ,@p_Isbudgeted            BIT
 ,@p_Expenditure_type_id   INT 
 ,@p_Amr_Type_ID           INT
 ,@p_PRValue               Decimal(18,2)
 ,@p_Approval_Sequence     INT
 ,@Category_Name           Nvarchar(250)
 ,@Transaction_ID          NVarchar(250)

)
 
AS
DECLARE @BranchType nvarchar(100)
,       @Prepared_by_ID nvarchar(100)
,       @Employee_ID int
,       @Category_ID int
,		@CompanyId	INT
,       @Root_Employee_ID int
,		@CompanyPrefix VARCHAR(3)
,		@HoAuthorityBranchId INT = 1

		SELECT @CompanyPrefix = SUBSTRING(@Transaction_ID,0,4)

		IF @CompanyPrefix = 'PSL'
		BEGIN
			SET @CompanyId = 1
		END
		ELSE 
		BEGIN
			SET @CompanyId = 2
		END

		 SELECT @Category_ID  = Category_ID
		 FROM SETUP_CATEGORY_MASTER
		 WHERE 1=1
		 AND Category_Name = @Category_Name

        SELECT @Prepared_by_ID = Prepared_By_ID
		FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER
		WHERE Transaction_ID = @Transaction_ID

		SELECT @Employee_ID = Employee_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE 1=1
		AND User_ID = @Prepared_by_ID

		SELECT @Root_Employee_ID = Root_Employee_ID
		FROM SETUP_EMPLOYEE_COMPANY_MASTER
		WHERE 1=1
		AND Employee_ID = @Employee_ID

  BEGIN --1

           SELECT @BranchType  = Branch_type
		   FROM SETUP_BRANCH_MASTER 
		   WHERE 1=1
		   AND Branch_ID = @p_Branch_ID


       IF  @BranchType = 'Head Office' AND @p_Branch_ID = 1 -- Just for No impact for Head office live environment thats why we are make condition for HOD Approval work
	    BEGIN
		IF @p_Approval_Sequence = 1 -- If Sequence 1 Check Over Group Categories
		
		BEGIN
			IF @p_Isbudgeted <> 0
		   BEGIN
					SELECT smcm.F_Code,sph.IslastApproved,smcm.Employee_ID
					  ,sepm.First_Name + ' ' + sepm.Last_Name AS Name
					  ,ftm.Designation 
					   FROM SETUP_POAPPROVAL_HIERARCHY sph
						INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID  AND sph.Branch_Id = @p_Branch_ID
						LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code 
						LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code 
						LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
						LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID 
					WHERE  1=1
					AND sepm.Branch_ID		=	@p_Branch_ID
					AND iscatalogue			=	@p_Iscatalogue
					AND isbudgeted			=	@p_Isbudgeted
					AND expenditure_type_id =	@p_Expenditure_type_id
					AND MCU.CompanyID		=	@CompanyId
					AND	(SPH.First_Level_Category = @Category_ID OR ISNULL(SPH.First_Level_Category,0) = 0)
					AND sph.Is_Active		=	1
					AND sepm.IsActive		=	1
					AND amr_Type_ID			=	@p_Amr_Type_ID
					AND (Value_From >= 0 AND Value_To <= @p_PRValue) 
					AND Approval_Sequence	=	@p_Approval_Sequence
					AND sph.Branch_Type		=	@BranchType

					 UNION
					SELECT smcm.F_Code,sph.IslastApproved,smcm.Employee_ID
					 ,sepm.First_Name + ' ' + sepm.Last_Name AS Name
					  ,ftm.Designation
					FROM SETUP_POAPPROVAL_HIERARCHY sph
					 INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID AND sph.Branch_Id = @p_Branch_ID
					 LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code
					 LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code 
					 LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
					 LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID 
					WHERE 1=1
					AND sepm.Branch_ID		=	@p_Branch_ID
					AND iscatalogue			=	@p_Iscatalogue
					AND isbudgeted			=	@p_Isbudgeted
					AND MCU.CompanyID		=	@CompanyId
					AND expenditure_type_id =	@p_Expenditure_type_id
					AND	(SPH.First_Level_Category = @Category_ID OR ISNULL(SPH.First_Level_Category,0) = 0)
					AND sph.Is_Active		=	1
					AND sepm.IsActive		=	1
					AND amr_Type_ID			=	@p_Amr_Type_ID
					AND (@p_PRValue Between Value_From AND Value_To)
					AND Approval_Sequence	=	@p_Approval_Sequence
					AND sph.Branch_Type		=	@BranchType
					AND	(SPH.First_Level_Category = @Category_ID OR ISNULL(SPH.First_Level_Category,0) = 0)
			 END
			ELSE
			 BEGIN
				SELECT smcm.F_Code
				      ,sph.IslastApproved
					  ,smcm.Employee_ID
					  ,sepm.First_Name + ' ' +  sepm.Last_Name AS Name
					  ,ftm.Designation 
				   FROM SETUP_POAPPROVAL_HIERARCHY sph
					INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID					
					LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code and sph.branch_id = @p_Branch_ID
					INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code
					LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
					LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID 
				WHERE  1=1
				AND (sph.IsHOAuthority = 1 AND  sph.Branch_ID		=		@p_Branch_ID OR sepm.Branch_ID = @p_Branch_ID)
				AND iscatalogue			=		@p_Iscatalogue
				AND isbudgeted			=		@p_Isbudgeted
				AND MCU.CompanyID		=	@CompanyId
				AND expenditure_type_id =		@p_Expenditure_type_id
				AND	(SPH.First_Level_Category = @Category_ID OR ISNULL(SPH.First_Level_Category,0) = 0)
				AND sph.Is_Active		=		1
				AND sepm.IsActive		=		1
				AND amr_Type_ID			=		@p_Amr_Type_ID
				AND (Value_From >= @p_PRValue AND Value_To <= @p_PRValue)
				AND Approval_Sequence	=		@p_Approval_Sequence
				AND sph.Branch_Type		=		@BranchType

				 UNION
				SELECT smcm.F_Code
				      ,sph.IslastApproved
					  ,smcm.Employee_ID
					  ,sepm.First_Name + ' ' + sepm.Last_Name AS Name
					  ,ftm.Designation
				FROM SETUP_POAPPROVAL_HIERARCHY sph
				 INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID
				 LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code AND sph.branch_id = @p_Branch_ID
				 INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code
				 LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
				 LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID 
				WHERE 1=1
				AND (sph.IsHOAuthority = 1 AND  sph.Branch_ID		=		@p_Branch_ID OR sepm.Branch_ID = @p_Branch_ID)
				AND iscatalogue			=		@p_Iscatalogue
				AND isbudgeted			=		@p_Isbudgeted
				AND expenditure_type_id =		@p_Expenditure_type_id
				AND MCU.CompanyID		=	@CompanyId
				AND	(SPH.First_Level_Category = @Category_ID OR ISNULL(SPH.First_Level_Category,0) = 0)
				AND sph.Is_Active		=		1
				AND sepm.IsActive		=		1
				AND amr_Type_ID			=		@p_Amr_Type_ID
				AND (@p_PRValue Between Value_From AND Value_To)
				AND Approval_Sequence	=		@p_Approval_Sequence
				AND sph.Branch_Type		=		@BranchType
			  END
		END
		
		ELSE IF @p_Approval_Sequence <> 1 -- IF Sequence Not 1 Not Checking Over Group Categories
		BEGIN

			BEGIN
			IF @p_Isbudgeted <> 0
		   BEGIN
					SELECT smcm.F_Code,sph.IslastApproved,smcm.Employee_ID
					  ,sepm.First_Name + ' ' + sepm.Last_Name AS Name
					  ,ftm.Designation 
					   FROM SETUP_POAPPROVAL_HIERARCHY sph
						INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID  AND sph.Branch_Id = @p_Branch_ID
						LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code 
						LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code 
						LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
						LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID 
					WHERE  1=1
					AND sepm.Branch_ID		=	@p_Branch_ID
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
					 ,sepm.First_Name + ' ' + sepm.Last_Name AS Name
					  ,ftm.Designation
					FROM SETUP_POAPPROVAL_HIERARCHY sph
					 INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID AND sph.Branch_Id = @p_Branch_ID
					 LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code
					 LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code 
					 LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
					 LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID 
					WHERE 1=1
					AND sepm.Branch_ID		=	@p_Branch_ID
					AND iscatalogue			=	@p_Iscatalogue
					AND isbudgeted			=	@p_Isbudgeted
					AND expenditure_type_id =	@p_Expenditure_type_id					
					AND MCU.CompanyID		=	@CompanyId
					AND	(SPH.First_Level_Category = @Category_ID OR ISNULL(SPH.First_Level_Category,0) = 0)
					AND sph.Is_Active		=	1
					AND sepm.IsActive		=	1
					AND amr_Type_ID			=	@p_Amr_Type_ID
					AND (@p_PRValue Between Value_From AND Value_To)
					AND Approval_Sequence	=	@p_Approval_Sequence
					AND sph.Branch_Type		=	@BranchType
			 END
			ELSE
			 BEGIN
				SELECT smcm.F_Code
				      ,sph.IslastApproved
					  ,smcm.Employee_ID
					  ,sepm.First_Name + ' ' +  sepm.Last_Name AS Name
					  ,ftm.Designation 
				   FROM SETUP_POAPPROVAL_HIERARCHY sph
					INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID					
					LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code and sph.branch_id = @p_Branch_ID
					INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code
					LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
					LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID 
				WHERE  1=1
				AND (sph.IsHOAuthority = 1 AND  sph.Branch_ID		=		@p_Branch_ID OR sepm.Branch_ID = @p_Branch_ID)
				AND iscatalogue			=		@p_Iscatalogue
				AND isbudgeted			=		@p_Isbudgeted
				AND expenditure_type_id =		@p_Expenditure_type_id				
				AND sph.Is_Active		=		1
				AND sepm.IsActive		=		1
				AND MCU.CompanyID		=	@CompanyId
				AND amr_Type_ID			=		@p_Amr_Type_ID
				AND (Value_From >= @p_PRValue AND Value_To <= @p_PRValue)
				AND	(SPH.First_Level_Category = @Category_ID OR ISNULL(SPH.First_Level_Category,0) = 0)
				AND Approval_Sequence	=		@p_Approval_Sequence
				AND sph.Branch_Type		=		@BranchType

				 UNION
				SELECT smcm.F_Code
				      ,sph.IslastApproved
					  ,smcm.Employee_ID
					  ,sepm.First_Name + ' ' + sepm.Last_Name AS Name
					  ,ftm.Designation
				FROM SETUP_POAPPROVAL_HIERARCHY sph
				 INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID
				 LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code   and sph.branch_id = @p_Branch_ID
				 INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code
				 LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
				 LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID 
				WHERE 1=1
				AND (sph.IsHOAuthority = 1 AND  sph.Branch_ID		=		@p_Branch_ID OR sepm.Branch_ID = @p_Branch_ID)
				AND iscatalogue			=		@p_Iscatalogue
				AND isbudgeted			=		@p_Isbudgeted
				AND expenditure_type_id =		@p_Expenditure_type_id				
				AND MCU.CompanyID		=	@CompanyId
				AND sph.Is_Active		=		1
				AND sepm.IsActive		=		1
				AND amr_Type_ID			=		@p_Amr_Type_ID
				AND (@p_PRValue Between Value_From AND Value_To)
				AND	(SPH.First_Level_Category = @Category_ID OR ISNULL(SPH.First_Level_Category,0) = 0)
				AND Approval_Sequence	=		@p_Approval_Sequence
				AND sph.Branch_Type		=		@BranchType
			  END
		END

		END

	   END
	   ELSE IF @p_Branch_ID <> 1 AND @BranchType <> 'Head Office' -- for Property
	
			BEGIN
		  IF @p_Isbudgeted <> 0
		   BEGIN
					SELECT smcm.F_Code,sph.IslastApproved,smcm.Employee_ID
					  ,sepm.First_Name + ' ' + sepm.Last_Name AS Name
					  ,ftm.Designation 
					   FROM SETUP_POAPPROVAL_HIERARCHY sph
						INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID  AND sph.Branch_Id = @p_Branch_ID
						LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code 
						 LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code 
						LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
						LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID 
					WHERE  1=1
					AND sepm.Branch_ID		=	@p_Branch_ID
					AND iscatalogue			=	@p_Iscatalogue
					AND isbudgeted			=	@p_Isbudgeted
					AND expenditure_type_id =	@p_Expenditure_type_id
					AND sph.Is_Active		=	1
					AND MCU.CompanyID		=	@CompanyId
					AND	(SPH.First_Level_Category = @Category_ID OR ISNULL(SPH.First_Level_Category,0) = 0)
					AND sepm.IsActive		=	1
					AND amr_Type_ID			=	@p_Amr_Type_ID
					AND (Value_From >= 0 AND Value_To <= @p_PRValue) 
					AND Approval_Sequence	=	@p_Approval_Sequence
					AND sph.Branch_Type		=	@BranchType

					 UNION
					SELECT smcm.F_Code,sph.IslastApproved,smcm.Employee_ID
					 ,sepm.First_Name + ' ' + sepm.Last_Name AS Name
					  ,ftm.Designation
					FROM SETUP_POAPPROVAL_HIERARCHY sph
					 INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID AND sph.Branch_Id = @p_Branch_ID
					 LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code
					 LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code 
					 LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
					 LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID 
					WHERE 1=1
					AND sepm.Branch_ID		=	@p_Branch_ID
					AND iscatalogue			=	@p_Iscatalogue
					AND isbudgeted			=	@p_Isbudgeted
					AND expenditure_type_id =	@p_Expenditure_type_id
					AND sph.Is_Active		=	1
					AND MCU.CompanyID		=	@CompanyId
					AND	(SPH.First_Level_Category = @Category_ID OR ISNULL(SPH.First_Level_Category,0) = 0)
					AND sepm.IsActive		=	1
					AND amr_Type_ID			=	@p_Amr_Type_ID
					AND (@p_PRValue Between Value_From AND Value_To)
					AND Approval_Sequence	=	@p_Approval_Sequence
					AND sph.Branch_Type		=	@BranchType
			 END
			ELSE 
			 BEGIN
				SELECT smcm.F_Code
				      ,sph.IslastApproved
					  ,smcm.Employee_ID
					  ,sepm.First_Name + ' ' +  sepm.Last_Name AS Name
					  ,ftm.Designation 
				   FROM SETUP_POAPPROVAL_HIERARCHY sph
					INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID					
					LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code and sph.branch_id = @p_Branch_ID
					INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code
					LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
					LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID 
				WHERE  1=1
				AND (sph.IsHOAuthority = 1 AND  sph.Branch_ID		=		@p_Branch_ID OR sepm.Branch_ID = @p_Branch_ID)
				AND iscatalogue			=		@p_Iscatalogue
				AND isbudgeted			=		@p_Isbudgeted
				AND expenditure_type_id =		@p_Expenditure_type_id
				AND sph.Is_Active		=		1
				AND sepm.IsActive		=		1
				AND MCU.CompanyID		=		@CompanyId
				AND	(SPH.First_Level_Category = @Category_ID OR ISNULL(SPH.First_Level_Category,0) = 0)
				AND amr_Type_ID			=		@p_Amr_Type_ID
				AND (Value_From >= @p_PRValue AND Value_To <= @p_PRValue)
				AND Approval_Sequence	=		@p_Approval_Sequence
				AND sph.Branch_Type		=		@BranchType

				 UNION
				SELECT smcm.F_Code
				      ,sph.IslastApproved
					  ,smcm.Employee_ID
					  ,sepm.First_Name + ' ' + sepm.Last_Name AS Name
					  ,ftm.Designation
				FROM SETUP_POAPPROVAL_HIERARCHY sph
				 INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID
				 LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code   and sph.branch_id = @p_Branch_ID
				 INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code
				 LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
				 LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID 
				WHERE 1=1
				AND (sph.IsHOAuthority = 1 AND  sepm.Branch_ID		=		@HoAuthorityBranchId OR sepm.Branch_ID = @p_Branch_ID)
				AND iscatalogue			=		@p_Iscatalogue
				AND isbudgeted			=		@p_Isbudgeted
				AND expenditure_type_id =		@p_Expenditure_type_id
				AND sph.Is_Active		=		1
				AND sepm.IsActive		=		1
				AND MCU.CompanyID		=		@CompanyId
				AND	(SPH.First_Level_Category = @Category_ID OR ISNULL(SPH.First_Level_Category,0) = 0)
				AND amr_Type_ID			=		@p_Amr_Type_ID
				AND (@p_PRValue Between Value_From AND Value_To)
				AND Approval_Sequence	=		@p_Approval_Sequence
				AND sph.Branch_Type		=		@BranchType
			  END
			END
	 

	 --BEGIN
	 --SELECT @Category_ID  = Category_ID
	 --FROM SETUP_CATEGORY_MASTER
	 --WHERE 1=1
	 --AND Category_Name = @Category_Name
		--  IF @p_Isbudgeted <> 0
		--   BEGIN
		--			SELECT smcm.F_Code,sph.IslastApproved,smcm.Employee_ID
		--			  ,sepm.First_Name + ' ' + sepm.Last_Name AS Name
		--			  ,ftm.Designation 
		--			   FROM SETUP_POAPPROVAL_HIERARCHY sph
		--				INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID  AND sph.Branch_Id = @p_Branch_ID
		--				LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code 
		--				 LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code 
		--				LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
		--			WHERE  1=1
		--			AND sepm.Branch_ID		=	@p_Branch_ID
		--			AND iscatalogue			=	@p_Iscatalogue
		--			AND isbudgeted			=	@p_Isbudgeted
		--			AND expenditure_type_id =	@p_Expenditure_type_id
		--			AND sph.Is_Active		=	1
		--			AND sepm.IsActive		=	1
		--			AND amr_Type_ID			=	@p_Amr_Type_ID
		--			AND (Value_From >= 0 AND Value_To <= @p_PRValue) 
		--			AND Approval_Sequence	=	@p_Approval_Sequence
		--			AND sph.Branch_Type		=	@BranchType

		--			 UNION
		--			SELECT smcm.F_Code,sph.IslastApproved,smcm.Employee_ID
		--			 ,sepm.First_Name + ' ' + sepm.Last_Name AS Name
		--			  ,ftm.Designation
		--			FROM SETUP_POAPPROVAL_HIERARCHY sph
		--			 INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID AND sph.Branch_Id = @p_Branch_ID
		--			 LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code
		--			 LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code 
		--			 LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
		--			WHERE 1=1
		--			AND sepm.Branch_ID		=	@p_Branch_ID
		--			AND iscatalogue			=	@p_Iscatalogue
		--			AND isbudgeted			=	@p_Isbudgeted
		--			AND expenditure_type_id =	@p_Expenditure_type_id
		--			AND sph.Is_Active		=	1
		--			AND sepm.IsActive		=	1
		--			AND amr_Type_ID			=	@p_Amr_Type_ID
		--			AND (@p_PRValue Between Value_From AND Value_To)
		--			AND Approval_Sequence	=	@p_Approval_Sequence
		--			AND sph.Branch_Type		=	@BranchType
		--	 END
		--	ELSE 
		--	 BEGIN
			
		--		SELECT smcm.F_Code
		--		      ,sph.IslastApproved
		--			  ,smcm.Employee_ID
		--			  ,sepm.First_Name + ' ' +  sepm.Last_Name AS Name
		--			  ,ftm.Designation 
					  
		--		   FROM SETUP_POAPPROVAL_HIERARCHY sph
		--			INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID					
		--			LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code
		--			INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code
		--			LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
		--			--LEFT JOIN SETUP_CATEGORY_MASTER scmm ON scmm.Category_ID = sph.First_Level_Category 
		--		WHERE  1=1
		--		AND (sph.IsHOAuthority = 1 AND  sph.Branch_ID		=		@p_Branch_ID OR sepm.Branch_ID = @p_Branch_ID)
		--		AND iscatalogue			=		@p_Iscatalogue
		--		AND isbudgeted			=		@p_Isbudgeted
		--		AND expenditure_type_id =		@p_Expenditure_type_id
		--		AND sph.Is_Active		=		1
		--		AND sepm.IsActive		=		1
		--		AND amr_Type_ID			=		@p_Amr_Type_ID
		--		AND (Value_From >= @p_PRValue AND Value_To <= @p_PRValue)
		--		AND Approval_Sequence	=		@p_Approval_Sequence
		--		AND sph.Branch_Type		=		@BranchType
				 
		--		 UNION ALL
		--		SELECT DISTINCT smcm.F_Code -- FOR F& B Director
		--		      ,sph.IslastApproved
		--			  ,smcm.Employee_ID
		--			  ,sepm.First_Name + ' ' + sepm.Last_Name AS Name
		--			  ,ftm.Designation
					  
		--		FROM SETUP_POAPPROVAL_HIERARCHY sph
		--		 INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID
		--		 LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code 
		--		 INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code
		--		 LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
				 
		--		WHERE 1=1
		--		AND (sph.IsHOAuthority			= 1 AND  sph.Branch_ID		=		@p_Branch_ID OR sepm.Branch_ID = @p_Branch_ID)
		--		AND sph.iscatalogue				=		@p_Iscatalogue
		--		AND sph.isbudgeted				=		@p_Isbudgeted
		--		AND sph.expenditure_type_id		=		@p_Expenditure_type_id
		--		AND sph.Is_Active				=		1
		--		AND sepm.IsActive				=		1
		--		AND sph.amr_Type_ID				=		@p_Amr_Type_ID
		--		AND (@p_PRValue Between sph.Value_From AND sph.Value_To)
		--		AND sph.Approval_Sequence		=		@p_Approval_Sequence
		--		AND sph.Branch_Type				=		@BranchType
		--	  AND sph.First_Level_Category = @Category_ID
		--		UNION ALL

		--		SELECT DISTINCT srcm.F_Code -- FOR HOD PR INITIATOR
		--		     , sph.IslastApproved
		--			 ,srcm.Employee_ID
		--			  ,sepm.First_Name + ' ' + sepm.Last_Name AS Name
		--		     ,ftm.Designation
					 
		--		FROM SETUP_POAPPROVAL_HIERARCHY sph
		--		 LEFT JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID
		--		 LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = @Root_Employee_ID
		--		 LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER srcm ON srcm.Employee_ID = sepm.Employee_ID
		--		 LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON srcm.F_Code = ftm.F_Code
				 
		--		WHERE 1=1
		--		AND (sph.Branch_ID				=		@p_Branch_ID)
		--		AND sph.iscatalogue				=		@p_Iscatalogue
		--		AND sph.isbudgeted				=		@p_Isbudgeted
		--		AND sph.expenditure_type_id		=		@p_Expenditure_type_id
		--		AND sph.Is_Active				=		1
		--		AND sepm.IsActive				=		1
		--		AND sph.amr_Type_ID				=		@p_Amr_Type_ID
		--		AND (@p_PRValue Between sph.Value_From AND sph.Value_To)
		--		AND sph.F_Code = 0
		--	    AND sph.First_Level_Category	= @Category_ID
		--	    AND sph.Approval_Sequence		=		@p_Approval_Sequence
		--		AND sph.Branch_Type				=		@BranchType

		--		UNION ALL

		--		SELECT DISTINCT smcm.F_Code
		--		      ,sph.IslastApproved
		--			  ,smcm.Employee_ID
		--			  ,sepm.First_Name + ' ' + sepm.Last_Name AS Name
		--			  ,ftm.Designation
					  
		--		FROM SETUP_POAPPROVAL_HIERARCHY sph
		--		 INNER JOIN SETUP_BRANCH_MASTER sbm ON sph.Branch_ID = sbm.Branch_ID
		--		 LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = sph.F_Code 
		--		 INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON smcm.F_Code = ftm.F_Code
		--		 LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID
				 
		--		WHERE 1=1
		--		AND (sph.IsHOAuthority			= 1 AND  sph.Branch_ID		=		@p_Branch_ID OR sepm.Branch_ID = @p_Branch_ID)
		--		AND sph.iscatalogue				=		@p_Iscatalogue
		--		AND sph.isbudgeted				=		@p_Isbudgeted
		--		AND sph.expenditure_type_id		=		@p_Expenditure_type_id
		--		AND sph.Is_Active				=		1
		--		AND sepm.IsActive				=		1
		--		AND sph.amr_Type_ID				=		@p_Amr_Type_ID
		--		AND (@p_PRValue Between sph.Value_From AND sph.Value_To)
		--		AND sph.Approval_Sequence		=		@p_Approval_Sequence
		--		AND sph.Branch_Type				=		@BranchType
		--		AND First_Level_Category = 0
		--	END

			--END
   END --1