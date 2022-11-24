IF OBJECTPROPERTY(OBJECT_ID('SP_SUPPLIER_UPDATE_WORKFLOWAPPROVAL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SUPPLIER_UPDATE_WORKFLOWAPPROVAL_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Supplier Approval Hierarchy Data.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:				Author:		Description:                          
_________    ___________		_______		_____________________________________
  001        14-07-2022			ZA			Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SUPPLIER_UPDATE_WORKFLOWAPPROVAL_DATA]

	@SupplierWorkflowApproval_Id				INT
,	@User_Level									INT
,	@Approval_Sequence							INT
,	@Functional_Code							INT
,	@Property_Id								INT
,	@IsLastApproved								BIT
,	@Modified_By								NVARCHAR(50)
,	@Is_Active									BIT
,	@IsHoAuthority								BIT
,	@Company_ID								INT
AS
BEGIN
DECLARE @tState nvarchar(Max)

BEGIN TRY
	  BEGIN  

		BEGIN TRANSACTION
	
					UPDATE SUP_SUPPLIER_APPROVALWORKFLOW

					SET

						User_Level					=			@User_Level
					,	Approval_Sequence			=			@Approval_Sequence
					,	F_Code						=			@Functional_Code
					,	Property_Id					=			@Property_Id	
					,	Is_Last_Approved			=			@IsLastApproved
					,	Modified_By_Date			=			GETDATE()
					,	Modified_By_Id				=			@Modified_By
					,	Is_Active					=			@Is_Active
					,	Is_Ho_Authority				=			@IsHoAuthority
					,	Company_ID					=			@Company_ID
		
					WHERE 1=1

					AND SupplierWorkflowApproval_Id	=			@SupplierWorkflowApproval_Id	
					
			COMMIT TRANSACTION	
		END

END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1