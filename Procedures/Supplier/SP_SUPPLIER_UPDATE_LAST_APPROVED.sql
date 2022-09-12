IF OBJECTPROPERTY(OBJECT_ID('SP_SUPPLIER_UPDATE_LAST_APPROVED'), N'IsProcedure') = 1
DROP PROCEDURE SP_SUPPLIER_UPDATE_LAST_APPROVED
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Supplier as Last Approved.

ZA = Zuhair Ali
AA = Azhar Ayoub

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       07-08-2022       ZA			  Created.   
                  
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SUPPLIER_UPDATE_LAST_APPROVED]
(		
		@p_SupplierID					INT
)

AS

BEGIN --1
		
		UPDATE setup_supplier_master
		SET Is_Last_Approval = 1
		,	Last_Approved_Date = GETDATE()
		,	IsSupplierApproved = 1
		,	IsSupplierApprovedDate = GETDATE()
		WHERE 1=1
		AND Supplier_ID = @p_SupplierID

END --1
