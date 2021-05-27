IF OBJECTPROPERTY(OBJECT_ID('SP_UPD_POAPPROVALHIERARCHY_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_UPD_POAPPROVALHIERARCHY_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update PO Approval Hierarchy Data.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        27-12-2017       ZA  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_UPD_POAPPROVALHIERARCHY_DATA]

	@POApproval_Id					bigint
,	@Value_From						bigint
,	@Value_To						bigint
,	@Expenditure_Type_ID			bigint
,	@Approval_Sequence				varchar(100)
,	@Functional_Code				bigint
,	@PR_Type_ID						bigint
,	@Catalogue						bit
,	@Branch_Id						bigint
,	@Branch_Type					varchar(100)
,	@IsLastApproved					bit
,	@IsBudgeted						bit
,	@Modified_By					varchar(50)
,	@Is_Active						bit
,	@IsHoAuthority					bit
,   @FirstLevelCategory             int
,	@Is_HOD							bit
AS
BEGIN
DECLARE @tState nvarchar(Max)

BEGIN TRY
	  BEGIN
		BEGIN Transaction
	
						UPDATE SETUP_POAPPROVAL_HIERARCHY

						SET

						Value_From					=			@Value_From
					,	Value_To					=			@Value_To
					,	Expenditure_Type_ID			=			@Expenditure_Type_ID
					,	Approval_Sequence			=			@Approval_Sequence
					,	F_Code						=			@Functional_Code
					,	AMR_Type_ID					=			@PR_Type_ID							
					,	Branch_Id					=			@Branch_Id
					,	Branch_Type					=			@Branch_Type
					,	IsLastApproved				=			@IsLastApproved
					,	IsCatalogue					=			@Catalogue
					,	IsBudgeted					=			@IsBudgeted
					,	Modified_Date				=			GETDATE()
					,	Modified_By					=			@Modified_By
					,	Is_Active					=			@Is_Active
					,	IsHOAuthority				=			@IsHoAuthority
					,   First_Level_Category        =           @FirstLevelCategory
					,	Is_HOD						=			@Is_HOD
						WHERE 1=1

						AND POApproval_Id			=			@POApproval_Id	

			COMMIT TRANSACTION	
		END

END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1