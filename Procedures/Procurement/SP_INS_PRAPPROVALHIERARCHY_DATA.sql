IF OBJECTPROPERTY(OBJECT_ID('SP_INS_PRAPPROVALHIERARCHY_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_INS_PRAPPROVALHIERARCHY_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Insert PR Approval Hierarchy Data.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        20-12-2017       ZA  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_INS_PRAPPROVALHIERARCHY_DATA]

	@Value_From						bigint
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
,	@Created_By						varchar(50)
,	@Is_Active						bit
,	@IsHoAuthority					bit
,   @isEditable                     bit
,   @Category_ID					nvarchar(max)
AS
BEGIN
DECLARE @tState VARCHAR(MAX)
,       @IDENTITY int
DECLARE @CategoriesList Table
(
		iSNo				int IDENTITY(1,1)
	,	iCategoriesName		Nvarchar(max)
)
BEGIN TRY
	  BEGIN
		BEGIN Transaction
		INSERT INTO @CategoriesList
                (
					iCategoriesName
                )
		SELECT string 
		FROM Value_Split(@Category_ID, ',')
		WHERE LEN (STRING) > 0
		OPTION (MAXRECURSION 0)    

	INSERT INTO SETUP_PRAPPROVAL_HIERARCHY
	(
		Value_From
	,	Value_To
	,	Expenditure_Type_ID
	,	Approval_Sequence
	,	F_Code
	,	AMR_Type_ID
	,	IsHod
	,	Branch_Id
	,	Branch_Type
	,	IsLastApproved
	,	IsCatalogue
	,	IsBudgeted
	,	IsHOAuthority
	,	Created_Date
	,	Created_By
	,	Is_Active
	,   Is_Editable
	)
	
	VALUES
	( 
		@Value_From
	,	@Value_To
	,	@Expenditure_Type_ID
	,	@Approval_Sequence
	,	@Functional_Code
	,	@PR_Type_ID
	,	@IsHod
	,	@Branch_Id
	,	@Branch_Type
	,	@IsLastApproved
	,	@Catalogue
	,	@IsBudgeted
	,	@IsHoAuthority
	,	GETDATE()
	,	@Created_By
	,	@Is_Active 
	,	@isEditable
	)
	SET @IDENTITY = SCOPE_IDENTITY();

	INSERT INTO PR_APPROVAL_DETAIL_MAPPING_WITH_CATEGORY(
	 PRApproval_Id
	,F_Code
	,Category_ID
	,AMR_Type_ID
	,Created_by_ID
	,Created_by_Date
	)
	SELECT

		@IDENTITY
    ,	@Functional_Code
	,	CM.Category_ID
	,   @PR_Type_ID
	,	@Created_By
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