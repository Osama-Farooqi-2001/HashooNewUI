IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_APPROVER_SUBSTITUTION_JOB'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_APPROVER_SUBSTITUTION_JOB
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Recipe Master.

HA = Hussain Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       08-12-2023       HA			  Created.                  

</ChangeLog>

*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_SETUP_APPROVER_SUBSTITUTION_JOB] 
( 
	@Approver_Substitution_Id INT,
	@User_Id_From INT,
	@User_Id_To INT,
	@Branch_ID INT
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @tState NVARCHAR(MAX)
					,@isJObRun bit, @isResigned bit
					,@PRIds varchar(max)
					,@POIds varchar(max)
					,@PAIds varchar(max)
		BEGIN TRY
		 BEGIN

		    BEGIN TRANSACTION
				select @isJObRun=Is_Job_Run,@isResigned=Is_Resigned,@PRIds=PR_Ids,@POIds=PO_Ids,@PAIds=PA_Ids from SETUP_APPROVER_SUBSTITUTION where Setup_Approver_Substitution_Id=@Approver_Substitution_Id
				
				if(@isJObRun=0) --
				begin
					--PR IDs
						set @PRIds=null
						select @PRIds=coalesce(@PRIds+',','')+convert(varchar(10),PRApproval_Id) from  SETUP_PRAPPROVAL_HIERARCHY
						WHERE 1=1
						AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
						Employee_ID = @User_Id_From) AND Branch_Id = @Branch_ID
					--PO IDs
						set @POIds=null
						select @POIds=coalesce(@POIds+',','')+convert(varchar(10),POApproval_Id) from  SETUP_POAPPROVAL_HIERARCHY
						WHERE 1=1
						AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
						Employee_ID = @User_Id_From) AND Branch_Id = @Branch_ID
					--PA IDs
						set @PAIds=null
						select @PAIds=coalesce(@PAIds+',','')+convert(varchar(10),PAApproval_ID) from  PAYMENT_ADVICE_WORKFLOW_SETUP
						WHERE 1=1
						AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
						Employee_ID = @User_Id_From) AND Property_ID = @Branch_ID
				end

				UPDATE SETUP_PRAPPROVAL_HIERARCHY
				SET F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_To) WHERE 1=1
				AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_From) AND Branch_Id = @Branch_ID
				AND (PRApproval_Id in (select val from dbo.Split(@PRIds,',')) or (@PRIds is null or @PRIds=''))

				UPDATE SETUP_POAPPROVAL_HIERARCHY
				SET F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_To) WHERE 1=1
				AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_From) AND Branch_Id = @Branch_ID
				AND (POApproval_Id in (select val from dbo.Split(@POIds,',')) or (@POIds is null or @POIds=''))
				
				UPDATE PAYMENT_ADVICE_WORKFLOW_SETUP
				SET F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_To) WHERE 1=1
				AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_From) AND Property_ID = @Branch_ID
				AND (PAApproval_ID in (select val from dbo.Split(@PAIds,',')) or (@PAIds is null or @PAIds=''))
				
				if(@isResigned=1)-- transfer the second label categories also
				begin
				update SETUP_PRAPPROVAL2NDLEVELCATEGORY set Employee_ID=@User_Id_To where Employee_ID=@User_Id_From
				end

				if(@isJObRun=1 or @isResigned=1) --already run and it's runing for second time
				begin
					update SETUP_APPROVER_SUBSTITUTION set Is_Closed=1 where Setup_Approver_Substitution_Id=@Approver_Substitution_Id
				end
				else
				begin  --runing job for the first time
					update SETUP_APPROVER_SUBSTITUTION set Is_Job_Run=1,PR_Ids=@PRIds,PO_Ids=@POIds,PA_Ids=@PAIds where Setup_Approver_Substitution_Id=@Approver_Substitution_Id
				end

			COMMIT TRANSACTION

			END	
		END TRY

		BEGIN CATCH
					SET @tState = ERROR_MESSAGE()
					SELECT @tState		
					ROLLBACK TRANSACTION
		END CATCH

END --1