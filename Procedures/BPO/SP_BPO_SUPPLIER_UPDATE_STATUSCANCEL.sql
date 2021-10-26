IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_SUPPLIER_UPDATE_STATUSCANCEL'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_SUPPLIER_UPDATE_STATUSCANCEL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-04-2021      ZA			  Created.                
     
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_SUPPLIER_UPDATE_STATUSCANCEL] 
(
	@User_Id								VARCHAR(25)
,	@BPO_ID									INT
,	@Sent_Comments							NVARCHAR(255)
,	@Sent_To_Type							VARCHAR(1)
)

AS

DECLARE @Employee_ID INT

BEGIN

	SELECT @Employee_ID = EPM.Employee_ID
	FROM BLANKET_PURCHASE_ORDER_MASTER BPOM
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.User_ID = BPOM.Created_By
	WHERE BPO_ID = @BPO_ID
    	
	UPDATE BLANKET_PURCHASE_ORDER_MASTER
	SET 
		Is_Active						=			0
	,	Modified_By						=			@User_Id
	,	Modified_Date					=			GETDATE()

	,	Supplier_Acceptance				=			0
	,	Supplier_Acceptance_Date		=			GETDATE()

	WHERE 1=1
	AND BPO_ID = @BPO_ID

	INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO
	(
		User_ID
	,	Transaction_ID
	,	Form_ID
	,	ActivityType_ID
	,	Activity_Date
	,	Sent_To
	,	Send_Date
	,	Sent_Comments
	,	Reason_ID
	,	Sent_To_Type
	
	)

	VALUES
	( 
		@User_Id
	,	@BPO_ID
	,	388
	,	21
	,	GETDATE()
	,	@Employee_ID
	,	GETDATE()
	,	@Sent_Comments
	,	9
	,	@Sent_To_Type
		
	)

END		    