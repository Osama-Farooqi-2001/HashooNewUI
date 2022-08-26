IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_WORKFLOW_MASTER_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_WORKFLOW_MASTER_INSERT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert BPO Workflow Record.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       01-04-2021      ZA			  Created.    
   
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_WORKFLOW_MASTER_INSERT]
(
	
	@Overgroup_ID			INT,
	@Property_ID			INT, 
	@Approval_Sequence		INT,
	@Is_Last_Approval		BIT,
	@Is_HO_Authority		BIT,	
	@F_Code					INT,
	@Is_One_Time			BIT,
	@Is_Date_Revision		BIT,
	@Created_By				NVARCHAR(100)
	
)

AS
BEGIN --1
			SET NOCOUNT ON

			DECLARE @tState NVARCHAR(MAX)

	BEGIN TRY
		BEGIN

			BEGIN TRANSACTION

					INSERT INTO BLANKET_PURCHASE_ORDER_WORKFLOW
					(
						Overgroup_ID
					,	Branch_ID
					,	Approval_Sequence
					,	Is_Last_Approval
					,	Is_HO_Authority
					,	F_Code
					,	Is_One_Time
					,	Is_Date_Revision
					,	Created_By
					,	Created_Date
					,	Is_Active
					)

					VALUES
					(
						@Overgroup_ID
					,	@Property_ID
					,	@Approval_Sequence
					,	@Is_Last_Approval
					,	@Is_HO_Authority
					,	@F_Code
					,	@Is_One_Time
					,	@Is_Date_Revision
					,	@Created_By
					,	GETDATE()
					,	1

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