IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_SUPPLIER_APPROVAL_CHECK'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_SUPPLIER_APPROVAL_CHECK
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Check Supplier Approval Details.

AA = Azhar Ayub

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       15-11-2021       ZA			  Created.
   
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_SUPPLIER_APPROVAL_CHECK]
(
	@BPO_ID						INT
)

AS
	BEGIN --1
		SET NOCOUNT ON

			DECLARE		@Supplier_Approval INT = (SELECT ISNULL(Supplier_Acceptance,0) FROM BLANKET_PURCHASE_ORDER_MASTER WHERE 1=1 AND BPO_ID = @BPO_ID)
			
			IF @Supplier_Approval = 1
			BEGIN
					SELECT 1
					SELECT User_ID AS SupplierUserID FROM setup_supplier_master
					--SELECT User_ID AS SupplierUserID FROM BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS
					WHERE Supplier_ID = (SELECT Supplier_ID FROM BLANKET_PURCHASE_ORDER_MASTER WHERE BPO_ID = @BPO_ID)
			END
			ELSE IF @Supplier_Approval = 0
			BEGIN
					SELECT 0
					SELECT User_ID AS SupplierUserID FROM setup_supplier_master
					--SELECT User_ID AS SupplierUserID FROM BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS
					WHERE Supplier_ID = (SELECT Supplier_ID FROM BLANKET_PURCHASE_ORDER_MASTER WHERE BPO_ID = @BPO_ID)
			END
END --1
