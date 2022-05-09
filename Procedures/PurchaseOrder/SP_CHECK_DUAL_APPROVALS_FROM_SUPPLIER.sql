IF OBJECTPROPERTY(OBJECT_ID('SP_CHECK_DUAL_APPROVALS_FROM_SUPPLIER'), N'IsProcedure') = 1
DROP PROCEDURE SP_CHECK_DUAL_APPROVALS_FROM_SUPPLIER
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to check duplication of approvals from supplier end.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       22-02-2022       ZA			  Created.      
   
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_CHECK_DUAL_APPROVALS_FROM_SUPPLIER]
(   
    @p_POID						INT
)
 
AS
  BEGIN --1
        
		SELECT
		CASE 
			WHEN IsSupplierApproved = 0 THEN '0' 
			WHEN IsSupplierApproved = 1 THEN '1'
			WHEN Is_last_Approval = 0 THEN '2' 
			WHEN IsSupplierApproved IS NULL THEN '3'
		END AS DualCheck
		
		FROM PURCHASE_ORDER_MASTER
        WHERE 1=1
		AND Purchase_Order_ID = @p_POID

  END --1