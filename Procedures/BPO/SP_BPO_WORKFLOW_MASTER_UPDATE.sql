IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_WORKFLOW_MASTER_UPDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_WORKFLOW_MASTER_UPDATE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update BPO Workflow Record.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       01-04-2021      ZA			  Created.    
   
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_WORKFLOW_MASTER_UPDATE]
(
	@BPO_Workflow_ID		INT,
	@Overgroup_ID			INT,
	@Property_ID			INT, 
	@Approval_Sequence		INT,
	@Is_Last_Approval		BIT,
	@Is_HO_Authority		BIT,	
	@F_Code					INT,
	@Is_One_Time			BIT,
	@Modified_By			NVARCHAR(100),
	@Is_Date_Revision		BIT,
	@Is_Active				BIT
	
)

AS
BEGIN --1
			SET NOCOUNT ON

			DECLARE @tState NVARCHAR(MAX)

	BEGIN TRY
		BEGIN

			BEGIN TRANSACTION

					UPDATE BLANKET_PURCHASE_ORDER_WORKFLOW
					SET 
					
						Overgroup_ID		=		@Overgroup_ID
					,	Branch_ID			=		@Property_ID
					,	Approval_Sequence	=		@Approval_Sequence
					,	Is_Last_Approval	=		@Is_Last_Approval
					,	Is_HO_Authority		=		@Is_HO_Authority
					,	F_Code				=		@F_Code
					,	Is_One_Time			=		@Is_One_Time
					,	Is_Date_Revision	=		@Is_Date_Revision
					,	Modified_By			=		@Modified_By
					,	Modified_Date		=		GETDATE()
					,	Is_Active			=		@Is_Active
					
					WHERE 1=1
					AND	BPO_Workflow_ID		=		@BPO_Workflow_ID
		       
			COMMIT TRANSACTION					
			 
		END	
	END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
			ROLLBACK TRANSACTION
	END CATCH

END --1