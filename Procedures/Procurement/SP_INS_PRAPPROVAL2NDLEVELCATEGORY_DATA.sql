IF OBJECTPROPERTY(OBJECT_ID('SP_INS_PRAPPROVAL2NDLEVELCATEGORY_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_INS_PRAPPROVAL2NDLEVELCATEGORY_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Insert PR Approval 2nd Level Category Data.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        01-01-2018       ZA  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_INS_PRAPPROVAL2NDLEVELCATEGORY_DATA]

	@Value_From						bigint
,	@Value_To						bigint
,	@Expenditure_Type_ID			bigint
,	@Employee_ID					bigint
,	@Category_ID					nvarchar(max)
,	@PR_Type_ID						bigint
,	@Catalogue						bit
,	@Branch_Id						bigint
,	@Created_By						varchar(50)
,	@Is_Active						bit
,   @Is_Budgeted                    bit
,	@IsHoAuthority					bit

AS
BEGIN

DECLARE @tState VARCHAR(MAX)
,		@IDENTITY INT
DECLARE @CategoriesList Table
(
		iSNo				int IDENTITY(1,1)
	,	iCategoriesName		Nvarchar(max)
)

BEGIN TRY
	  BEGIN
		BEGIN TRANSACTION

	INSERT INTO @CategoriesList
                (
					iCategoriesName
                )
    SELECT string 
    FROM Value_Split(@Category_ID, ',')
    WHERE LEN (STRING) > 0
    OPTION (MAXRECURSION 0)    

	INSERT INTO SETUP_PRAPPROVAL2NDLEVELCATEGORY
	(
		Value_From
	,	Value_To
	,	Expenditure_Type_ID
	,	Employee_ID
	,	Category_ID
	,	AMR_Type_ID	
	,	Branch_Id	
	,	IsCatalogue
	,	Created_Date
	,	Created_By
	,	Is_Active
	,   is_Budgeted
	,	IsHoAuthority
	)
	
	VALUES
	( 
		@Value_From
	,	@Value_To
	,	@Expenditure_Type_ID
	,	@Employee_ID
	,	0
	,	@PR_Type_ID	
	,	@Branch_Id	
	,	@Catalogue	
	,	GETDATE()
	,	@Created_By
	,	@Is_Active 
	,   @Is_Budgeted
	,	@IsHoAuthority
	)

	SET @IDENTITY = SCOPE_IDENTITY();

	INSERT INTO SETUP_PR_SECONDLEVELMAPPING
	(
		PRCategoryApproval_Id
	,	Category_ID
	,	Created_By
	,	Created_Date
	,	Is_Active
	)

	SELECT

		@IDENTITY
	,	CM.Category_ID
	,	@Created_By
	,	GETDATE()
	,	1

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