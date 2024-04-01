IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_APPROVER_SUBSTITUTION_JOB'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_APPROVER_SUBSTITUTION_JOB
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to run job for approver substitution.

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
					,@JobCreator varchar(60)
					,@PRApprovalIds varchar(max)
					,@POApprovalIds varchar(max)
					,@PAApprovalIds varchar(max)
					,@GPApprovalIds varchar(max)
					,@BPOApprovalIds varchar(max)
					,@AOApprovalIds varchar(max)
					,@SUPApprovalIds varchar(max)
					,@REApprovalIds varchar(max)
		BEGIN TRY
		 BEGIN

		    BEGIN TRANSACTION
				select @isJObRun=Is_Job_Run,@isResigned=Is_Resigned,@JobCreator=Created_By,@PRApprovalIds=PRApproval_Ids,@POApprovalIds=POApproval_Ids,@PAApprovalIds=PAApproval_Ids,
				@GPApprovalIds=GPApproval_Ids,@BPOApprovalIds=BPOApproval_Ids,@AOApprovalIds=AOApproval_Ids,@SUPApprovalIds=SUPApproval_Ids,@REApprovalIds=REApproval_Ids
				from SETUP_APPROVER_SUBSTITUTION where Setup_Approver_Substitution_Id=@Approver_Substitution_Id
				
				-- 1: getting the Ids which will be affected
				if(@isJObRun=0) -- runing for first time 
				begin
					set @PRApprovalIds=null;set @POApprovalIds=null;set @PAApprovalIds=null
					--PR IDs
						select @PRApprovalIds=coalesce(@PRApprovalIds+',','')+convert(varchar(10),PRApproval_Id) from  SETUP_PRAPPROVAL_HIERARCHY
						WHERE 1=1 AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE Employee_ID = @User_Id_From) AND Branch_Id = @Branch_ID
					--PO IDs
						select @POApprovalIds=coalesce(@POApprovalIds+',','')+convert(varchar(10),POApproval_Id) from  SETUP_POAPPROVAL_HIERARCHY
						WHERE 1=1 AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE Employee_ID = @User_Id_From) AND Branch_Id = @Branch_ID
					--PA IDs
						select @PAApprovalIds=coalesce(@PAApprovalIds+',','')+convert(varchar(10),PAApproval_ID) from  PAYMENT_ADVICE_WORKFLOW_SETUP
						WHERE 1=1 AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE Employee_ID = @User_Id_From) AND Property_ID = @Branch_ID
					--GP IDs	
						select @GPApprovalIds=coalesce(@GPApprovalIds+',','')+convert(varchar(10),GatePass_Workflow_ID) from  Gatepass_Workflow_Setup
						WHERE 1=1 AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE Employee_ID = @User_Id_From) AND Property_ID = @Branch_ID 
					--BPO IDs
						select @BPOApprovalIds=coalesce(@BPOApprovalIds+',','')+convert(varchar(10),BPO_Workflow_ID) from   BLANKET_PURCHASE_ORDER_WORKFLOW
						WHERE 1=1 AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE Employee_ID = @User_Id_From) AND Branch_ID = @Branch_ID
					--AO IDs
						select @AOApprovalIds=coalesce(@AOApprovalIds+',','')+convert(varchar(10),Approval_Workflow_ID) from ARTICLE_OPENING_REQUEST_WORKFLOW
						WHERE 1=1 AND Employee_ID = @User_Id_From AND Property_ID = @Branch_ID
					--SUP IDs
						select @SUPApprovalIds=coalesce(@SUPApprovalIds+',','')+convert(varchar(10),SupplierWorkflowApproval_Id) from  SUP_SUPPLIER_APPROVALWORKFLOW
						WHERE 1=1 AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE Employee_ID = @User_Id_From) AND Property_ID = @Branch_ID
					--RE IDs
						select @REApprovalIds=coalesce(@REApprovalIds+',','')+convert(varchar(10),RE_Approval_ID) from  SETUP_RECEIPT_APPROVAL_HIERARCHY
						WHERE 1=1 AND Employee_ID = @User_Id_From AND Property_ID = @Branch_ID
				end
				----------------------------------

				-- 2: Updating Approval Workflow Hierarchy
				if(@isResigned=1)
				begin
				UPDATE SETUP_PRAPPROVAL_HIERARCHY
				SET F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_To),Modified_Date=GETDATE(),Modified_By=@JobCreator WHERE 1=1
				AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_From) AND Branch_Id = @Branch_ID
				AND (PRApproval_Id in (select val from dbo.Split(@PRApprovalIds,',')) or (@PRApprovalIds is null or @PRApprovalIds=''))

				UPDATE SETUP_POAPPROVAL_HIERARCHY
				SET F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_To),Modified_Date=GETDATE(),Modified_By=@JobCreator WHERE 1=1
				AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_From) AND Branch_Id = @Branch_ID
				AND (POApproval_Id in (select val from dbo.Split(@POApprovalIds,',')) or (@POApprovalIds is null or @POApprovalIds=''))
				
				UPDATE PAYMENT_ADVICE_WORKFLOW_SETUP
				SET F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_To),Modified_Date=GETDATE(),Modified_By_ID=@JobCreator WHERE 1=1
				AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_From) AND Property_ID = @Branch_ID
				AND (PAApproval_ID in (select val from dbo.Split(@PAApprovalIds,',')) or (@PAApprovalIds is null or @PAApprovalIds=''))
				
				UPDATE Gatepass_Workflow_Setup
				SET F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_To),Modified_Date=GETDATE(),Modified_By=@JobCreator WHERE 1=1
				AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_From) AND Property_ID = @Branch_ID
				AND (GatePass_Workflow_ID in (select val from dbo.Split(@GPApprovalIds,',')) or (@GPApprovalIds is null or @GPApprovalIds=''))
				
				UPDATE BLANKET_PURCHASE_ORDER_WORKFLOW
				SET F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_To),Modified_Date=GETDATE(),Modified_By=@JobCreator WHERE 1=1
				AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_From) AND Branch_ID = @Branch_ID
				AND (BPO_Workflow_ID in (select val from dbo.Split(@BPOApprovalIds,',')) or (@BPOApprovalIds is null or @BPOApprovalIds=''))
				
				UPDATE ARTICLE_OPENING_REQUEST_WORKFLOW
				SET Employee_ID = @User_Id_To,Modified_Date=GETDATE(),Modified_By=@JobCreator WHERE 1=1
				AND Employee_ID = @User_Id_From AND Property_ID = @Branch_ID
				AND (Approval_Workflow_ID in (select val from dbo.Split(@AOApprovalIds,',')) or (@AOApprovalIds is null or @AOApprovalIds=''))
				
				UPDATE SUP_SUPPLIER_APPROVALWORKFLOW
				SET F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_To),Modified_By_Date=GETDATE(),Modified_By_Id=@JobCreator WHERE 1=1
				AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_From) AND Property_ID = @Branch_ID
				AND (SupplierWorkflowApproval_Id in (select val from dbo.Split(@SUPApprovalIds,',')) or (@SUPApprovalIds is null or @SUPApprovalIds=''))
				
				UPDATE SETUP_RECEIPT_APPROVAL_HIERARCHY
				SET Employee_ID = @User_Id_To,Modified_Date=GETDATE(),Modified_by_ID=(select Employee_ID from SETUP_EMPLOYEE_PERSONAL_MASTER where User_ID=@JobCreator) WHERE 1=1
				AND Employee_ID = @User_Id_From AND Property_ID = @Branch_ID
				AND (RE_Approval_ID in (select val from dbo.Split(@REApprovalIds,',')) or (@REApprovalIds is null or @REApprovalIds=''))
				end
				else
				begin
				UPDATE SETUP_PRAPPROVAL_HIERARCHY
				SET F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_To) WHERE 1=1
				AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_From) AND Branch_Id = @Branch_ID
				AND (PRApproval_Id in (select val from dbo.Split(@PRApprovalIds,',')) or (@PRApprovalIds is null or @PRApprovalIds=''))

				UPDATE SETUP_POAPPROVAL_HIERARCHY
				SET F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_To) WHERE 1=1
				AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_From) AND Branch_Id = @Branch_ID
				AND (POApproval_Id in (select val from dbo.Split(@POApprovalIds,',')) or (@POApprovalIds is null or @POApprovalIds=''))
				
				UPDATE PAYMENT_ADVICE_WORKFLOW_SETUP
				SET F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_To) WHERE 1=1
				AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_From) AND Property_ID = @Branch_ID
				AND (PAApproval_ID in (select val from dbo.Split(@PAApprovalIds,',')) or (@PAApprovalIds is null or @PAApprovalIds=''))
				
				UPDATE Gatepass_Workflow_Setup
				SET F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_To) WHERE 1=1
				AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_From) AND Property_ID = @Branch_ID
				AND (GatePass_Workflow_ID in (select val from dbo.Split(@GPApprovalIds,',')) or (@GPApprovalIds is null or @GPApprovalIds=''))
				
				UPDATE BLANKET_PURCHASE_ORDER_WORKFLOW
				SET F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_To) WHERE 1=1
				AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_From) AND Branch_ID = @Branch_ID
				AND (BPO_Workflow_ID in (select val from dbo.Split(@BPOApprovalIds,',')) or (@BPOApprovalIds is null or @BPOApprovalIds=''))
				
				UPDATE ARTICLE_OPENING_REQUEST_WORKFLOW
				SET Employee_ID = @User_Id_To WHERE 1=1
				AND Employee_ID = @User_Id_From AND Property_ID = @Branch_ID
				AND (Approval_Workflow_ID in (select val from dbo.Split(@AOApprovalIds,',')) or (@AOApprovalIds is null or @AOApprovalIds=''))
				
				UPDATE SUP_SUPPLIER_APPROVALWORKFLOW
				SET F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_To) WHERE 1=1
				AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE
				Employee_ID = @User_Id_From) AND Property_ID = @Branch_ID
				AND (SupplierWorkflowApproval_Id in (select val from dbo.Split(@SUPApprovalIds,',')) or (@SUPApprovalIds is null or @SUPApprovalIds=''))
				
				UPDATE SETUP_RECEIPT_APPROVAL_HIERARCHY
				SET Employee_ID = @User_Id_To WHERE 1=1
				AND Employee_ID = @User_Id_From AND Property_ID = @Branch_ID
				AND (RE_Approval_ID in (select val from dbo.Split(@REApprovalIds,',')) or (@REApprovalIds is null or @REApprovalIds=''))
				end
				---------------------------------
				
				-- 3: transfer the second label categories also + Deactive the employee (only in case of resign) + change HOD from [From] to [To]
				if(@isResigned=1)
				begin
				update SETUP_PRAPPROVAL2NDLEVELCATEGORY set Employee_ID=@User_Id_To,Modified_Date=GETDATE(),Modified_By=@JobCreator where Employee_ID=@User_Id_From
				update SETUP_EMPLOYEE_PERSONAL_MASTER set IsActive=0,Modified_Date=GETDATE(),Modified_By_ID=@JobCreator WHERE Employee_ID = @User_Id_From
				update SETUP_EMPLOYEE_COMPANY_MASTER set IsActive=0,Modified_Date=GETDATE(),Modified_By_ID=@JobCreator WHERE Employee_ID = @User_Id_From
				update ERPMembership.dbo.aspnet_CustomProfile set IsActive=0,LastUpdatedDate=GETDATE() where UserName=(select User_ID from SETUP_EMPLOYEE_PERSONAL_MASTER where Employee_ID = @User_Id_From)
				if exists(select Employee_ID from SETUP_EMPLOYEE_COMPANY_MASTER where Root_Employee_ID = @User_Id_From)
						  begin
						  update SETUP_EMPLOYEE_COMPANY_MASTER set Root_Employee_ID=@User_Id_To where Root_Employee_ID=@User_Id_From
						  end
				end
				--------------------------------

				-- 4: setting status after job run 
				if(@isJObRun=1 or @isResigned=1) --already run and it's runing for second time
				begin
					update SETUP_APPROVER_SUBSTITUTION 
					set Is_Closed=1,JobClosedTime=GETDATE() 
					where Setup_Approver_Substitution_Id=@Approver_Substitution_Id
				end
				else
				begin  --runing job for the first time
					update SETUP_APPROVER_SUBSTITUTION 
					set Is_Job_Run=1,JobRunTime=GETDATE(),PRApproval_Ids=@PRApprovalIds,POApproval_Ids=@POApprovalIds,PAApproval_Ids=@PAApprovalIds,
					GPApproval_Ids=@GPApprovalIds,BPOApproval_Ids=@BPOApprovalIds,AOApproval_Ids=@AOApprovalIds,SUPApproval_Ids=@SUPApprovalIds,REApproval_Ids=@REApprovalIds 
					where Setup_Approver_Substitution_Id=@Approver_Substitution_Id
				end
				----------------------------------

			COMMIT TRANSACTION

			END	
		END TRY

		BEGIN CATCH
					SET @tState = ERROR_MESSAGE()
					SELECT @tState		
					ROLLBACK TRANSACTION
		END CATCH

END --1