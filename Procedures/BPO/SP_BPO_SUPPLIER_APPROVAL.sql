IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_SUPPLIER_APPROVAL'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_SUPPLIER_APPROVAL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update BPO Master Details.

AA = Azhar Ayub

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       21-04-2021       ZA			  Created.
   
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_SUPPLIER_APPROVAL]
(
	@BPO_ID						INT
)

AS
	BEGIN --1
		SET NOCOUNT ON

			DECLARE     @tState NVARCHAR(MAX)
			,			@Identity INT
			,			@Prepared_By INT = (SELECT EPM.Employee_ID FROM BLANKET_PURCHASE_ORDER_MASTER BOM INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.User_ID = BOM.Created_By WHERE 1=1 AND BPO_ID = @BPO_ID)
		BEGIN TRY
		 BEGIN
		   BEGIN TRANSACTION

			BEGIN 			

						UPDATE [BLANKET_PURCHASE_ORDER_MASTER]
						SET
							Supplier_Acceptance = 1
						,	Supplier_Acceptance_Date = GETDATE()
							
							WHERE 1=1
							AND	[BPO_ID] = @BPO_ID



						INSERT INTO SETUP_CATALOG_MASTER
						(

							Catalog_Title
						,	Quotation_ID
						,	Supplier_ID
						,	Prepared_By_ID
						,	Prepared_Date
						,	Is_Active
						,	Validity_Date
						,	Effective_Date

						)

						SELECT

							[Subject]
						,	RFQ_No
						,	Supplier_ID
						,	(SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID  = Created_By)
						,	GETDATE()
						,	1
						,	Validity_Date
						,	Effective_Date

						FROM BLANKET_PURCHASE_ORDER_MASTER
						WHERE BPO_ID = @BPO_ID

						SET @Identity  = SCOPE_IDENTITY();

						INSERT INTO SETUP_CATALOG_ITEM_DETAIL
						(
							Catalog_ID
						,	Item_ID
						,	[Description]
						,	Unit_Price
						,	[Days]
						,	[ItemIsActive]
						)

						SELECT
							@Identity
						,	Item_ID
						,	[Description]
						,	Unit_Price
						,	TAT_Days
						,	Is_Active
						
						FROM BLANKET_PURCHASE_ORDER_ITEM_DETAIL
						WHERE BPO_ID = @BPO_ID

						INSERT INTO ADMINISTRATIVE_CATALOG_ATTACHMENT_DETAIL
						(
							CATALOG_ID
						,	CATALOG_Attachment_Type_ID
						,	Attachment
						,	Attachment_Ref_No
						)
						SELECT
							@Identity
						,	BPO_Attachment_Type_ID
						,	Attachment
						,	Attachment_Ref_No
						FROM BLANKET_PURCHASE_ORDER_ATTACHMENT_DETAIL
						WHERE BPO_ID = @BPO_ID

						INSERT INTO SETUP_CATALOGUE_BRANCH_MAPPING
						(
							Catalogue_ID
						,	Branch_ID
						,	Isactive
						,	Created_By_ID
						,	Created_Date
						)

						SELECT
							@Identity
						,	Property_ID
						,	Is_Active
						,	@Prepared_By
						,	GETDATE()
						FROM BLANKET_PURCHASE_ORDER_BRANCH_MAPPING
						WHERE BPO_ID = @BPO_ID
			END	

		COMMIT TRANSACTION		

		END
		
		END TRY

BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
			ROLLBACK TRANSACTION
END CATCH

END --1
