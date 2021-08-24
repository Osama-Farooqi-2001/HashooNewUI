IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_GET_EMAIL'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_GET_EMAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        19-04-2021       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_GET_EMAIL] 

		@Send_to			VARCHAR(30)
,		@Prepared_By		VARCHAR(30)
,		@Branch_Id			INT
,		@Type				VARCHAR(3)
,		@Transaction_ID		VARCHAR(30)

AS

		SELECT 
		EPM.Email
	,	User_ID 
	,	SBM.Branch_Name
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER EPM
		INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = EPM.Branch_Id
		WHERE 1=1
		AND Employee_ID = @Send_to

		SELECT
		SSM.Supplier_Name
		FROM BLANKET_PURCHASE_ORDER_MASTER BPOM
		INNER JOIN setup_supplier_master SSM ON SSM.Supplier_ID = BPOM.Supplier_ID
		WHERE 1=1
		AND Transaction_ID = @Transaction_ID