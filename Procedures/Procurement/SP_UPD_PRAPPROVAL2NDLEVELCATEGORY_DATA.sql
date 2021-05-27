IF OBJECTPROPERTY(OBJECT_ID('SP_UPD_PRAPPROVAL2NDLEVELCATEGORY_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_UPD_PRAPPROVAL2NDLEVELCATEGORY_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update PR Approval 2nd Level Category Data.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        27-12-2017       ZA  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_UPD_PRAPPROVAL2NDLEVELCATEGORY_DATA]

	@PRCatgeoryApproval_Id			bigint
,	@Value_From						bigint
,	@Value_To						bigint
,	@Expenditure_Type_ID			bigint
,	@Employee_ID					bigint
,	@Category_ID					nvarchar(max)
,	@PR_Type_ID						bigint
,	@Catalogue						bit
,	@Branch_Id						bigint
,	@Modified_By					varchar(50)
,	@Is_Active						bit
,   @Is_Budgeted                    bit
,	@IsHoAuthority					bit

AS
BEGIN

DECLARE @tState nvarchar(Max)
,		@IDENTITY INT
,		@COUNT INT
,		@INDEX INT
,		@Cat_Id INT

DECLARE @CategoriesList Table
(
		iSNo				int IDENTITY(1,1)
	,	iCategoriesName		nvarchar(max)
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

						UPDATE SETUP_PRAPPROVAL2NDLEVELCATEGORY

						SET

						Value_From					=			@Value_From
					,	Value_To					=			@Value_To
					,	Expenditure_Type_ID			=			@Expenditure_Type_ID
					,	Employee_ID					=			@Employee_ID
					,	Category_ID					=			0
					,	AMR_Type_ID					=			@PR_Type_ID							
					,	Branch_Id					=			@Branch_Id					
					,	IsCatalogue					=			@Catalogue					
					,	Modified_Date				=			GETDATE()
					,	Modified_By					=			@Modified_By
					,	Is_Active					=			@Is_Active					
					,   is_Budgeted                 =           @Is_Budgeted
					,	IsHoAuthority				=			@IsHoAuthority
						WHERE 1=1

						AND PRCategoryApproval_Id	=			@PRCatgeoryApproval_Id	
						
						UPDATE SETUP_PR_SECONDLEVELMAPPING
						SET Is_Active = 0
						,   Modified_By		= @Modified_By
						,   Modified_Date	= GETDATE()
						WHERE 1=1
						AND PRCategoryApproval_Id IN (SELECT PRCategoryApproval_Id FROM SETUP_PR_SECONDLEVELMAPPING WHERE 1=1 AND PRCategoryApproval_Id = @PRCatgeoryApproval_Id)


						SELECT @COUNT  = COUNT(iSNo) FROM @CategoriesList

						SELECT @INDEX = 1
						IF @COUNT > 0

						BEGIN --7  
                        WHILE (@INDEX <= @COUNT)
                         BEGIN --8
								 SELECT @Cat_Id = CM.Category_ID FROM @CategoriesList CL
								 INNER JOIN SETUP_CATEGORY_MASTER CM ON CL.iCategoriesName = CM.Category_Name WHERE 1=1 AND iSNo = @Index AND Category_ID IN (SELECT 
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
								 IF EXISTS (SELECT 1
										FROM SETUP_PR_SECONDLEVELMAPPING
										WHERE 1=1
										AND PRCategoryApproval_Id		=	@PRCatgeoryApproval_Id
										AND Category_ID					=	@Cat_Id )
								
										BEGIN
											 UPDATE SETUP_PR_SECONDLEVELMAPPING
											 SET Is_Active = 1
											 ,   Modified_By	= @Modified_By
											 ,   Modified_Date	= GETDATE()
											 WHERE 1=1
											 AND PRCategoryApproval_Id		= @PRCatgeoryApproval_Id
											 AND Category_ID				= @Cat_Id   
										END

								  ELSE 

									 INSERT INTO SETUP_PR_SECONDLEVELMAPPING
									 (
											PRCategoryApproval_Id
										,	Category_ID									 
										,	Created_By
										,	Created_Date
										,	Is_Active
									)

									VALUES
									(
											@PRCatgeoryApproval_Id
										,	@Cat_Id
										,	@Modified_By
										,	GETDATE()
										,	1
									)
                           SET @INDEX = @INDEX + 1
                         END --8
                     END --7

			COMMIT TRANSACTION	
		END

END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1