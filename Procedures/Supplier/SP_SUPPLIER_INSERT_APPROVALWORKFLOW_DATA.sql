IF OBJECTPROPERTY(OBJECT_ID('SP_SUPPLIER_INSERT_APPROVALWORKFLOW_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SUPPLIER_INSERT_APPROVALWORKFLOW_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Insert Supplier Approval Hierarchy Data.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:				Author:		Description:                          
_________    ___________		_______		_____________________________________
  001        14-07-2022			ZA			Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SUPPLIER_INSERT_APPROVALWORKFLOW_DATA]

	@User_Level						INT
,	@Approval_Sequence				INT
,	@Functional_Code				INT
,	@Property_Id					INT
,	@Created_By						NVARCHAR(50)
,	@Is_Active						BIT
,	@IsHoAuthority					BIT
,	@IsLastApproved					BIT
,	@Company_ID						INT
AS
BEGIN
DECLARE @tState VARCHAR(MAX)
,       @IDENTITY int

BEGIN TRY
	  BEGIN
	
	BEGIN TRANSACTION

	INSERT INTO SUP_SUPPLIER_APPROVALWORKFLOW
	(
		User_Level
	,	Approval_Sequence
	,	F_Code
	,	Property_Id
	,	Is_Last_Approved
	,	Is_Ho_Authority
	,	Created_Date
	,	Created_By_Id
	,	Is_Active
	,	Company_ID
	)
	
	VALUES
	( 
		@User_Level
	,	@Approval_Sequence
	,	@Functional_Code
	,	@Property_Id
	,	@IsLastApproved
	,	@IsHoAuthority
	,	GETDATE()
	,	@Created_By
	,	@Is_Active 
	,	@Company_ID
	)

	SET @IDENTITY = SCOPE_IDENTITY();

	COMMIT TRANSACTION	
								 
END
		
END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1