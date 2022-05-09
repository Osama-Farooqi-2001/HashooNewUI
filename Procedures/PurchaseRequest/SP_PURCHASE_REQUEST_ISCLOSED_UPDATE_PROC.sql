IF OBJECTPROPERTY(object_id('SP_PURCHASE_REQUEST_ISCLOSED_UPDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_PURCHASE_REQUEST_ISCLOSED_UPDATE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_PURCHASE_REQUEST_ISCLOSED_UPDATE]
(
	@PR_ID			bigint,
	@p_IsClosed     bit,
	@p_LoginUser_ID int,
	@AttachmentDetail		ADMINISTRATIVE_MATERIAL_REQUISITION_ATTACHMENT_DETAIL READONLY
	
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE     @tState Nvarchar(Max)

		BEGIN TRY
		 BEGIN
		   BEGIN TRANSACTION
				
			BEGIN 			

			  UPDATE ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER
			  SET Is_Closed = @p_IsClosed
			  ,   Is_Closed_By = @p_LoginUser_ID
			  ,   Is_Closed_Date = getdate()
			  WHERE 1=1
			  AND Administrative_Material_Requisition_ID = @PR_ID
				
				INSERT INTO ADMINISTRATIVE_MATERIAL_REQUISITION_ATTACHMENT_DETAIL
				(
					Administrative_Material_Requisition_ID
				,	AMR_Attachment_Type_ID
				,	Attachment
				,	Attachment_Ref_No
				,	Is_Closure_Attachment

				)
				SELECT
				@PR_ID
			,	AMR_Attachment_Type_ID
			,	Attachment
			,	Attachment_Ref_No
			,	1
				FROM @AttachmentDetail
			END	 
		COMMIT TRANSACTION		

		 END
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END --1

 


