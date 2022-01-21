IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PO_SPECIAL_PAYMENT_TERMS_DETAIL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PO_SPECIAL_PAYMENT_TERMS_DETAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Special Terms of PO.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       24-12-2021       ZA			  Created.
              
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_PO_SPECIAL_PAYMENT_TERMS_DETAIL]
(
	@PO_ID			INT
) 
  
AS 

		BEGIN

			SELECT 
			Special_Terms_ID
		,	Special_Terms
		,	1 AS Checked
		,	0 AS tEnabled
			FROM PURCHASE_ORDER_SPECIAL_TERMS
			WHERE PO_ID = @PO_ID

		END     