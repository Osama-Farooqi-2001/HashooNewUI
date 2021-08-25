IF OBJECTPROPERTY(OBJECT_ID('SP_GET_REVISION_VALIDATIONS'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_REVISION_VALIDATIONS
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create Procedure To Check Validation of Items in SPO.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       27-04-2021      ZA			  Created.                   

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_REVISION_VALIDATIONS]
(
		@BPO_ID			NVARCHAR(30)
	,	@UserName		NVARCHAR(55)
)
 
AS 

		SELECT 
		BPO_ID
		FROM BLANKET_PURCHASE_ORDER_MASTER
		WHERE 1=1
		AND CONVERT(DATE,GETDATE()) <= CONVERT(DATE,Validity_Date)
		AND ISNULL(Supplier_Acceptance,0) = 1
		AND Is_Active = 1
		AND Is_Last_Approved = 1
		AND Transaction_ID = @BPO_ID

		SELECT 
		Branch_Id
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE 1=1
		AND User_ID = @UserName