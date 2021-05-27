IF OBJECTPROPERTY(OBJECT_ID('SP_UPD_PRAPPROVALHIERARCHY_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_UPD_PRAPPROVALHIERARCHY_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update PR Approval Hierarchy Data.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        11-12-2017       ZA  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_UPD_PRAPPROVALHIERARCHY_DATA]

	@PRApproval_Id					bigint
,	@Value_From						bigint
,	@Value_To						bigint
,	@Expenditure_Type_ID			bigint
,	@Approval_Sequence				varchar(100)
,	@Functional_Code				bigint
,	@PR_Type_ID						bigint
,	@Catalogue						bit
,	@IsHod							bit
,	@Branch_Id						bigint
,	@Branch_Type					varchar(100)
,	@IsLastApproved					bit
,	@IsBudgeted						bit
,	@Modified_By					varchar(50)
,	@Is_Active						bit
,	@IsHoAuthority					bit
,   @isEditable                     bit
,   @Category_Ids                   Nvarchar(Max)
AS
BEGIN
DECLARE @tState nvarchar(Max)
DECLARE @CategoriesList Table
(
		iSNo				int IDENTITY(1,1)
	,	iCategoriesName		Nvarchar(max)
)
BEGIN TRY
	  BEGIN
	  INSERT INTO @CategoriesList
                (
					iCategoriesName
                )
    SELECT string 
    FROM Value_Split(@Category_Ids, ',')
    WHERE LEN (STRING) > 0
    OPTION (MAXRECURSION 0)    

		BEGIN Transaction
	
					UPDATE SETUP_PRAPPROVAL_HIERARCHY

					SET

						Value_From					=			@Value_From
					,	Value_To					=			@Value_To
					,	Expenditure_Type_ID			=			@Expenditure_Type_ID
					,	Approval_Sequence			=			@Approval_Sequence
					,	F_Code						=			@Functional_Code
					,	AMR_Type_ID					=			@PR_Type_ID		
					,	IsHod						=			@IsHod
					,	Branch_Id					=			@Branch_Id
					,	Branch_Type					=			@Branch_Type		
					,	IsLastApproved				=			@IsLastApproved
					,	IsCatalogue					=			@Catalogue
					,	IsBudgeted					=			@IsBudgeted
					,	Modified_Date				=			GETDATE()
					,	Modified_By					=			@Modified_By
					,	Is_Active					=			@Is_Active
					,	IsHOAuthority				=			@IsHoAuthority
					,   is_editable                 =           @isEditable
					WHERE 1=1

					AND PRApproval_Id				=			@PRApproval_Id	

					DELETE PR_APPROVAL_DETAIL_MAPPING_WITH_CATEGORY
					WHERE 1=1
					AND  PRApproval_Id				=			@PRApproval_Id	

					INSERT INTO PR_APPROVAL_DETAIL_MAPPING_WITH_CATEGORY
					(
						PRApproval_Id
					,	F_Code
					,	Category_ID
					,	AMR_Type_ID
					,	Created_by_ID
					,	Created_by_Date
					)

					SELECT

						@PRApproval_Id
					,   @Functional_Code
					,	CM.Category_ID
					,   @PR_Type_ID
					,	@Modified_By
					,	GETDATE() 
					FROM @CategoriesList CL
					INNER JOIN SETUP_CATEGORY_MASTER CM ON CL.iCategoriesName = CM.Category_Name
					WHERE 1=1
					AND Category_ID IN (	SELECT 
					Category_ID
 
					FROM SETUP_CATEGORY_MASTER
					WHERE Root_Category_ID <> 0 
					AND Root_Category_ID 
					NOT IN (
								SELECT Category_ID 
								FROM SETUP_CATEGORY_MASTER 
								WHERE 1=1 
								AND Root_Category_ID <> 0
							))

			COMMIT TRANSACTION	
		END

END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1