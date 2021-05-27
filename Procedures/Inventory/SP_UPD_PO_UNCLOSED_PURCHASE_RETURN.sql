IF OBJECTPROPERTY(OBJECT_ID('SP_UPD_PO_UNCLOSED_PURCHASE_RETURN'), N'IsProcedure') = 1
DROP PROCEDURE SP_UPD_PO_UNCLOSED_PURCHASE_RETURN
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

 
AA = Azhar Ayoub
ZA = Zuhair Ali

<ChangeLog>

Change No:		Date:				Author:			Description:                          
_________		___________			_______			__________________________
  001			22-03-2021			  ZA				Created.

</ChangeLog>

********************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_UPD_PO_UNCLOSED_PURCHASE_RETURN]

		@Transaction_ID		NVARCHAR(MAX)
	 ,	@Source_Ref_No		NVARCHAR(100)
AS 

DECLARE @RECEIPT_TRANSACTION_ID NVARCHAR(50)
,		@RECEIPT_ID INT
,		@PO_ID INT

SELECT @RECEIPT_TRANSACTION_ID = Receipt_Transaction_ID FROM ISSUE_MASTER WHERE Transaction_ID = @Transaction_ID
SELECT @RECEIPT_ID = Receipt_Master_ID FROM RECEIPT_MASTER WHERE Transaction_ID = @RECEIPT_TRANSACTION_ID
SELECT @PO_ID = PO_ID FROM RECEIPT_SOURCE_DETAIL WHERE Receipt_Master_ID = @RECEIPT_ID

UPDATE PURCHASE_ORDER_MASTER
SET Is_Closed = 0
,	Is_Closed_By = NULL
,	Is_Closed_Date = NULL
WHERE Purchase_Order_ID = @PO_ID
