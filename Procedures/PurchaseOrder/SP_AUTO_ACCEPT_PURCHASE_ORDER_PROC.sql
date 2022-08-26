IF OBJECTPROPERTY(OBJECT_ID('SP_AUTO_ACCEPT_PURCHASE_ORDER'), N'IsProcedure') = 1
DROP PROCEDURE SP_AUTO_ACCEPT_PURCHASE_ORDER
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get PO Attachment Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-03-2018       ZA			  Script Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_AUTO_ACCEPT_PURCHASE_ORDER] 
 
AS
BEGIN

	DECLARE		@BPO_Count_PSL	INT
	,			@Index_PSL		INT
	,			@BPOID_PSL		INT
	,			@BPO_Count_HHL	INT
	,			@Index_HHL		INT
	,			@BPOID_HHL		INT

	INSERT INTO HHL.dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO(User_ID,Transaction_ID,Form_ID,ActivityType_ID,Activity_Date,Sent_To,Send_Date,Reason_ID,Sent_To_Type, Sent_Comments)

	SELECT ssm.User_ID,pom.Purchase_Order_ID,82,4,GETDATE(),ssm.Supplier_ID,GETDATE(),16,'S', 'Auto: Supplier Approval'
	FROM HHL.dbo.PURCHASE_ORDER_MASTER POM
	INNER JOIN HHL.dbo.PURCHASE_ORDER_SUPPLIER_DETAILS ssm ON pom.Supplier_ID= ssm.Supplier_ID
	WHERE 1=1
	AND POM.Is_last_Approval = 1
	AND Status_ID = 1
	AND IsSupplierApproved  IS NULL
	AND DATEDIFF(SECOND, ISNULL(POM.Approved2_Date,ISNULL(POM.Approved3_Date,POM.Approved4_Date)), GETDATE()) / 3600.0 >= 48
	AND AMR_TYPE_ID <> 10
	AND Branch_ID <> 1

	UPDATE HHL.dbo.PURCHASE_ORDER_MASTER
	SET		IsSupplierApproved = 1
		,	IsSupplierApprovedDate = GETDATE()
	WHERE 1=1
	AND Is_last_Approval = 1
	AND Status_ID = 1
	AND IsSupplierApproved  IS NULL
	AND DATEDIFF(SECOND, ISNULL(Approved2_Date,ISNULL(Approved3_Date,Approved4_Date)), GETDATE()) / 3600.0 >= 48
	AND AMR_TYPE_ID <> 10
	AND Branch_ID <> 1

-- Master Catalogue HHL Start Acceptance

	INSERT INTO HHL.dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO(User_ID,Transaction_ID,Form_ID,ActivityType_ID,Activity_Date,Sent_To,Send_Date,Reason_ID,Sent_To_Type, Sent_Comments)
	SELECT ssm.User_ID,BPO.BPO_ID,390,0,GETDATE(),BPO.Supplier_ID,GETDATE(),25,'S', 'Auto: Supplier Approval'
	FROM HHL.dbo.BLANKET_PURCHASE_ORDER_MASTER BPO
	INNER JOIN HHL.dbo.BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS ssm ON BPO.Supplier_ID = ssm.Supplier_ID
	WHERE 1=1
	AND ISNULL(BPO.Is_Last_Approved,0) = 1
	AND BPO.Is_Active = 1
	AND BPO.Supplier_Acceptance IS NULL
	AND DATEDIFF(SECOND, ISNULL(Approved2_By_Date,ISNULL(Approved3_By_Date,Approved4_By_Date)), GETDATE()) / 3600.0 >= 48

	DECLARE @BPO_IDS_HHL TABLE
	(
		iSNo			INT	IDENTITY(1,1)
	,	BPO_ID_HHL		INT
	)

	INSERT INTO @BPO_IDS_HHL
	(
		BPO_ID_HHL
	)
	SELECT BPO.BPO_ID 
	FROM [HHL].dbo.BLANKET_PURCHASE_ORDER_MASTER BPO
	WHERE 1=1
	AND ISNULL(BPO.Is_Last_Approved,0) = 1
	AND BPO.Is_Active = 1
	AND BPO.Supplier_Acceptance IS NULL
	AND DATEDIFF(SECOND, ISNULL(Approved2_By_Date,ISNULL(Approved3_By_Date,Approved4_By_Date)), GETDATE()) / 3600.0 >= 48

	SELECT @BPO_Count_HHL = COUNT(iSNo) FROM @BPO_IDS_HHL

	--Starting Index
	SELECT @Index_HHL = 1

	IF @BPO_Count_HHL > 0
	BEGIN -- IF COUNT BEGIN

			WHILE (@Index_HHL <= @BPO_Count_HHL)
			BEGIN --WHILE BEGIN

				SELECT @BPOID_HHL = CAST(BPO_ID_HHL AS INT) FROM @BPO_IDS_HHL WHERE 1=1 AND iSNo = @Index_HHL
								
				EXEC [HHL].dbo.SP_BPO_SUPPLIER_APPROVAL @BPOID_HHL

				SET @Index_HHL = @Index_HHL + 1

			END -- WHILE END

	END -- IF COUNT END

-- Master Catalogue HHL End Acceptance

	INSERT INTO PSL.DBO.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO(User_ID,Transaction_ID,Form_ID,ActivityType_ID,Activity_Date,Sent_To,Send_Date,Reason_ID,Sent_To_Type, Sent_Comments)

	SELECT ssm.User_ID,pom.Purchase_Order_ID,82,4,GETDATE(),ssm.Supplier_ID,GETDATE(),16,'S', 'Auto: Supplier Approval'
	FROM PSL.DBO.PURCHASE_ORDER_MASTER pom
	INNER JOIN PURCHASE_ORDER_SUPPLIER_DETAILS ssm on pom.Supplier_ID= ssm.Supplier_ID
	WHERE 1=1
	AND pom.Is_last_Approval = 1
	AND Status_ID = 1
	AND IsSupplierApproved  IS NULL
	AND DATEDIFF(SECOND, ISNULL(pom.Approved2_Date,ISNULL(pom.Approved3_Date,pom.Approved4_Date)), GETDATE()) / 3600.0 >= 48
	AND AMR_TYPE_ID <> 10
	AND Branch_ID <> 1

	UPDATE PSL.DBO.PURCHASE_ORDER_MASTER
	SET		IsSupplierApproved = 1
	,		IsSupplierApprovedDate = GETDATE()
	WHERE 1=1
	AND Is_last_Approval = 1
	AND Status_ID = 1
	AND IsSupplierApproved  IS NULL
	AND DATEDIFF(SECOND, ISNULL(Approved2_Date,ISNULL(Approved3_Date,Approved4_Date)), GETDATE()) / 3600.0 >= 48
	AND AMR_TYPE_ID <> 10
	AND Branch_ID <> 1

-- Master Catalogue PSL Start Acceptance

	INSERT INTO PSL.dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO(User_ID,Transaction_ID,Form_ID,ActivityType_ID,Activity_Date,Sent_To,Send_Date,Reason_ID,Sent_To_Type, Sent_Comments)
	SELECT ssm.User_ID,BPO.BPO_ID,390,0,GETDATE(),BPO.Supplier_ID,GETDATE(),25,'S', 'Auto: Supplier Approval'
	FROM PSL.dbo.BLANKET_PURCHASE_ORDER_MASTER BPO
	INNER JOIN PSL.dbo.BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS ssm ON BPO.Supplier_ID = ssm.Supplier_ID
	WHERE 1=1
	AND ISNULL(BPO.Is_Last_Approved,0) = 1
	AND BPO.Is_Active = 1
	AND BPO.Supplier_Acceptance IS NULL
	AND DATEDIFF(SECOND, ISNULL(Approved2_By_Date,ISNULL(Approved3_By_Date,Approved4_By_Date)), GETDATE()) / 3600.0 >= 48

	DECLARE @BPO_IDS_PSL TABLE
	(
		iSNo			INT	IDENTITY(1,1)
	,	BPO_ID_PSL		INT
	)

	INSERT INTO @BPO_IDS_PSL
	(
		BPO_ID_PSL
	)
	SELECT BPO.BPO_ID 
	FROM [PSL].dbo.BLANKET_PURCHASE_ORDER_MASTER BPO
	WHERE 1=1
	AND ISNULL(BPO.Is_Last_Approved,0) = 1
	AND BPO.Is_Active = 1
	AND BPO.Supplier_Acceptance IS NULL
	AND DATEDIFF(SECOND, ISNULL(Approved2_By_Date,ISNULL(Approved3_By_Date,Approved4_By_Date)), GETDATE()) / 3600.0 >= 48

	SELECT @BPO_Count_PSL = COUNT(iSNo) FROM @BPO_IDS_PSL

	--Starting Index
	SELECT @Index_PSL = 1

	IF @BPO_Count_PSL > 0
	BEGIN -- IF COUNT BEGIN

			WHILE (@Index_PSL <= @BPO_Count_PSL)
			BEGIN --WHILE BEGIN

				SELECT @BPOID_PSL = CAST(BPO_ID_PSL AS INT) FROM @BPO_IDS_PSL WHERE 1=1 AND iSNo = @Index_PSL
				
				EXEC [PSL].dbo.SP_BPO_SUPPLIER_APPROVAL @BPOID_PSL

				SET @Index_PSL = @Index_PSL + 1

			END -- WHILE END

	END -- IF COUNT END

-- Master Catalogue PSL End Acceptance

END