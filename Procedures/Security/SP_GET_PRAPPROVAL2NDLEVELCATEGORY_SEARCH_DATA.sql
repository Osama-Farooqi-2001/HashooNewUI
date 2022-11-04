IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PRAPPROVAL2NDLEVELCATEGORY_SEARCH_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PRAPPROVAL2NDLEVELCATEGORY_SEARCH_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get PR Approval 2nd Level Category Data.

ZA = Zuhair Ali
MO = Muhammad Owais


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  002        09-08-2018       MO		Updated.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_PRAPPROVAL2NDLEVELCATEGORY_SEARCH_DATA]
(
	@Property_ID	  VARCHAR(25)
,	@Employee_ID	  VARCHAR(25)
,	@PR_Type          VARCHAR(25)
,	@Expenditure_Type VARCHAR(25)
,	@Category_ID      VARCHAR(MAX)
,	@Is_Catlogue      BIT = 0
,	@ActiveStatus	  BIT
)
AS
BEGIN
DECLARE @tState nvarchar(Max)
,		@Transaction_IDs nvarchar(max)


DECLARE @Categories_ID Table
				(
						 iSNo               int IDENTITY(1,1)
					,    iCategories_ID		Nvarchar(MAX)					 
				)
DECLARE @Count int
			BEGIN
						INSERT INTO @Categories_ID
                        (
                            iCategories_ID						 
                        )
                        SELECT string
                        FROM Value_Split(@Category_ID, ',')
                        WHERE LEN (STRING) > 0
                        OPTION (MAXRECURSION 0)
			 END
SELECT @Count = COUNT(*) FROM @Categories_ID

BEGIN TRY
		IF (@Count = 0)
		BEGIN
			SELECT
			PRCatgeoryApproval_Id		=				PRH.PRCategoryApproval_Id
		,	Value_From					=				PRH.Value_From
		,	Value_To					=				PRH.Value_To
		,	Expenditure_Type_ID			=				PRH.Expenditure_Type_ID
		,	Expenditure_Type_Name		=				ET.Expenditure_Type_Name
		,	Employee_ID					=				PRH.Employee_ID
		,	Employee_Name				=				ECM.First_Name + ' ' + ECM.Middle_Name + ' ' + ECM.Last_Name
		,	Category_ID					=				PRH.Category_ID	
		,	Category_Name				=				CM.Category_Name	
		,	AMR_Type_ID					=				PRH.AMR_Type_ID
		,	AMR_Type_Name				=				AMR.AMR_Type_Name
		,	IsCatalogue					=				CASE WHEN PRH.IsCatalogue = 1 THEN 'Yes' ELSE 'No' END		
		,	Branch_Id					=				PRH.Branch_Id
		,	Branch_Name					=				BM.Branch_Name		
		,	Created_Date				=				ISNULL(PRH.Created_Date,'')
		,	Created_By					=				PRH.Created_By
		,	Modified_Date				=				CASE WHEN PRH.Modified_Date IS NULL OR PRH.Modified_Date = '1900-01-01 00:00:00.000' THEN NULL ELSE  PRH.Modified_Date END
		,	Modified_By					=				PRH.Modified_By
		,	Is_Active					=				CASE WHEN PRH.Is_Active = 1 THEN 'Yes' ELSE 'No' END
		,   is_Budgeted                 =               CASE WHEN PRH.is_Budgeted =1 THEN 'Yes' ELSE 'No' END
		,	IsHoAuthority				=				CASE WHEN PRH.IsHoAuthority =1 THEN 'Yes' ELSE 'No' END
			
			FROM	SETUP_PRAPPROVAL2NDLEVELCATEGORY PRH
					INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER ECM ON PRH.Employee_ID			=		ECM.Employee_ID
					LEFT JOIN SETUP_CATEGORY_MASTER CM ON PRH.Category_ID						=		CM.Category_ID
					INNER JOIN SETUP_Expenditure_Type ET ON PRH.Expenditure_Type_ID				=		ET.Expenditure_Type_ID
					INNER JOIN SETUP_BRANCH_MASTER BM ON PRH.Branch_Id							=		BM.Branch_ID			
					INNER JOIN SETUP_AMR_TYPE_MASTER AMR ON PRH.AMR_Type_ID						=		AMR.AMR_Type_ID
					
			
			WHERE 1=1

			AND (PRH.Branch_Id = @Property_ID OR @Property_ID = -1)
			AND (PRH.Employee_ID = @Employee_ID OR @Employee_ID = -1)
			AND (PRH.Expenditure_Type_ID = @Expenditure_Type OR @Expenditure_Type = -1)
			AND (PRH.AMR_Type_ID = @PR_Type OR @PR_Type = -1)
			AND PRH.IsCatalogue = @Is_Catlogue
			AND PRH.Is_Active = @ActiveStatus
			--AND (SLM.Category_ID IN (SELECT iCategories_ID FROM @Categories_ID))
			--AND PRH.Employee_ID IN ( SELECT PAL.Employee_ID FROM SETUP_PR_SECONDLEVELMAPPING SLM
			--						INNER JOIN SETUP_PRAPPROVAL2NDLEVELCATEGORY PAL ON PAL.PRCategoryApproval_Id = SLM.PRCategoryApproval_Id
			--						WHERE SLM.Category_ID IN (SELECT iCategories_ID FROM @Categories_ID)
			--					   )

			ORDER BY BM.Branch_Name ASC
			END

			ELSE

			BEGIN
			
			SELECT
			PRCatgeoryApproval_Id		=				PRH.PRCategoryApproval_Id
		,	Value_From					=				PRH.Value_From
		,	Value_To					=				PRH.Value_To
		,	Expenditure_Type_ID			=				PRH.Expenditure_Type_ID
		,	Expenditure_Type_Name		=				ET.Expenditure_Type_Name
		,	Employee_ID					=				PRH.Employee_ID
		,	Employee_Name				=				ECM.First_Name + ' ' + ECM.Middle_Name + ' ' + ECM.Last_Name
		,	Category_ID					=				PRH.Category_ID	
		,	Category_Name				=				CM.Category_Name	
		,	AMR_Type_ID					=				PRH.AMR_Type_ID
		,	AMR_Type_Name				=				AMR.AMR_Type_Name
		,	IsCatalogue					=				CASE WHEN PRH.IsCatalogue = 1 THEN 'Yes' ELSE 'No' END		
		,	Branch_Id					=				PRH.Branch_Id
		,	Branch_Name					=				BM.Branch_Name		
		,	Created_Date				=				ISNULL(PRH.Created_Date,'')
		,	Created_By					=				PRH.Created_By
		,	Modified_Date				=				CASE WHEN PRH.Modified_Date IS NULL OR PRH.Modified_Date = '1900-01-01 00:00:00.000' THEN NULL ELSE  PRH.Modified_Date END
		,	Modified_By					=				PRH.Modified_By
		,	Is_Active					=				CASE WHEN PRH.Is_Active = 1 THEN 'Yes' ELSE 'No' END
		,   is_Budgeted                 =               CASE WHEN PRH.is_Budgeted =1 THEN 'Yes' ELSE 'No' END
		,	IsHoAuthority				=				CASE WHEN PRH.IsHoAuthority =1 THEN 'Yes' ELSE 'No' END
			
			FROM	SETUP_PRAPPROVAL2NDLEVELCATEGORY PRH
					INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER ECM ON PRH.Employee_ID			=		ECM.Employee_ID
					LEFT JOIN SETUP_CATEGORY_MASTER CM ON PRH.Category_ID						=		CM.Category_ID
					INNER JOIN SETUP_Expenditure_Type ET ON PRH.Expenditure_Type_ID				=		ET.Expenditure_Type_ID
					INNER JOIN SETUP_BRANCH_MASTER BM ON PRH.Branch_Id							=		BM.Branch_ID			
					INNER JOIN SETUP_AMR_TYPE_MASTER AMR ON PRH.AMR_Type_ID						=		AMR.AMR_Type_ID
					INNER JOIN SETUP_PR_SECONDLEVELMAPPING SLM ON SLM.PRCategoryApproval_Id		=		PRH.PRCategoryApproval_Id
			WHERE 1=1

			AND (PRH.Branch_Id = @Property_ID OR @Property_ID = -1)
			AND (PRH.Employee_ID = @Employee_ID OR @Employee_ID = -1)
			AND (PRH.Expenditure_Type_ID = @Expenditure_Type OR @Expenditure_Type = -1)
			AND (PRH.AMR_Type_ID = @PR_Type OR @PR_Type = -1)
			AND PRH.IsCatalogue = @Is_Catlogue
			AND PRH.Is_Active = @ActiveStatus
			AND SLM.Is_Active = @ActiveStatus
			AND (SLM.Category_ID IN (SELECT iCategories_ID FROM @Categories_ID))
			--AND PRH.Employee_ID IN ( SELECT PAL.Employee_ID FROM SETUP_PR_SECONDLEVELMAPPING SLM
			--						INNER JOIN SETUP_PRAPPROVAL2NDLEVELCATEGORY PAL ON PAL.PRCategoryApproval_Id = SLM.PRCategoryApproval_Id
			--						WHERE SLM.Category_ID IN (SELECT iCategories_ID FROM @Categories_ID)
			--					   )

			ORDER BY BM.Branch_Name ASC
			END

END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1