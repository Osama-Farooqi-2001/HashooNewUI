IF OBJECTPROPERTY(OBJECT_ID('SP_GET_BPO_SPECIAL_PAYMENT_TERMS_DETAIL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_BPO_SPECIAL_PAYMENT_TERMS_DETAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       17-04-2021       ZA			  Created.
              
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_BPO_SPECIAL_PAYMENT_TERMS_DETAIL]
(
	@BPO_ID			INT
) 
  
AS 

		BEGIN

			SELECT 
			BPO_Special_Terms_Detail_ID
		,	Special_Payment_Terms
		,	1 AS Checked
		,	0 AS tEnabled
			FROM BLANKET_PURCHASE_ORDER_SPECIAL_TERMS
			WHERE BPO_ID = @BPO_ID

		END     