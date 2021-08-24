IF OBJECTPROPERTY(OBJECT_ID('SP_GET_SUPPLIER_VALIDATIONS'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SUPPLIER_VALIDATIONS
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Provide validations of supplier on Page Load.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       12-04-2021      ZA			  Created.   
                  
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_SUPPLIER_VALIDATIONS]

@BPO_ID			NVARCHAR(30)

AS
BEGIN

		SELECT 
		BPO_ID
		FROM BLANKET_PURCHASE_ORDER_MASTER
		WHERE 1=1		
		AND Supplier_Acceptance IS NULL
		AND Is_Active = 1
		AND Transaction_ID = @BPO_ID

END