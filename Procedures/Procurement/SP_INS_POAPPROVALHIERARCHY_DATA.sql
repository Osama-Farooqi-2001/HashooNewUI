IF OBJECTPROPERTY(OBJECT_ID('SP_INS_POAPPROVALHIERARCHY_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_INS_POAPPROVALHIERARCHY_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Insert PO Approval Hierarchy Data.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        27-12-2017       ZA  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_INS_POAPPROVALHIERARCHY_DATA]

	@Value_From						bigint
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
,	@Created_By						varchar(50)
,	@Is_Active						bit
,	@IsHoAuthority					bit
,   @FirstLevelCategory             int
,	@Is_HOD							bit
AS
BEGIN
DECLARE @tState VARCHAR(MAX)

BEGIN TRY
	  BEGIN
		BEGIN Transaction

	INSERT INTO SETUP_POAPPROVAL_HIERARCHY
	(
		Value_From
	,	Value_To
	,	Expenditure_Type_ID
	,	Approval_Sequence
	,	F_Code
	,	AMR_Type_ID	
	,	Branch_Id
	,	Branch_Type
	,	IsLastApproved
	,	IsCatalogue
	,	IsBudgeted
	,	IsHOAuthority
	,	Created_Date
	,	Created_By
	,	Is_Active
	,   First_Level_Category
	,	Is_HOD
	)
	
	VALUES
	( 
		@Value_From
	,	@Value_To
	,	@Expenditure_Type_ID
	,	@Approval_Sequence
	,	@Functional_Code
	,	@PR_Type_ID	
	,	@Branch_Id
	,	@Branch_Type
	,	@IsLastApproved
	,	@Catalogue
	,	@IsBudgeted
	,	@IsHoAuthority
	,	GETDATE()
	,	@Created_By
	,	@Is_Active 
	,   @FirstLevelCategory
	,	@Is_HOD
	)
	

	COMMIT TRANSACTION	
								 
END
		
END TRY
	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1