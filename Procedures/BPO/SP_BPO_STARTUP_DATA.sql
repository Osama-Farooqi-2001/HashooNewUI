IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get BPO Startup Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-03-2021       ZA			Created Script.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_STARTUP_DATA]-- 914, 'Edit', 'PSLMC2223000154', 'S'

	@EmployeeID			BIGINT
,	@OperationMode		VARCHAR(10)
,	@MCTransactionId	VARCHAR(30)
,	@UserType			VARCHAR(5)
AS
BEGIN
		DECLARE @Branch_ID INT = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1=1 AND Employee_ID = @EmployeeID)

		DECLARE @User_ID VARCHAR(60) = (SELECT User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1=1 AND Employee_ID = @EmployeeID)

		DECLARE @PreparedBy VARCHAR(60) = (SELECT Created_By FROM BLANKET_PURCHASE_ORDER_MASTER WHERE 1=1 AND Transaction_ID = @MCTransactionId)

		IF @OperationMode = 'Add' AND @UserType = 'E'
		BEGIN

		SELECT 
		SSM.Supplier_ID
	,	SSM.Supplier_Name 
		FROM Setup_Supplier_Master SSM
		WHERE 1 = 1
		AND SSM.IsActive = 1
		AND SSM.User_ID IS NOT NULL

		--AND (SSM.COA_ID IS NOT NULL OR SSM.COA_ID <> '') -- due to requirement from zuhair 06-10-22
		AND SSM.IsSupplierApproved = 1
		ORDER BY 2

		IF @Branch_ID = 1
			
			BEGIN

				SELECT 
				BPOM.BPO_ID
			,	BM.Branch_Name + ' - ' + BPOM.Transaction_ID AS BPORefDetails
				FROM BLANKET_PURCHASE_ORDER_MASTER BPOM
				INNER JOIN SETUP_BRANCH_MASTER BM ON BM.Branch_ID = BPOM.Branch_ID
				INNER JOIN BLANKET_PURCHASE_ORDER_BRANCH_MAPPING BMP ON BMP.BPO_ID = BPOM.BPO_ID
				WHERE 1=1
				AND (BPOM.Is_Active = 1)
				AND ISNULL(BPOM.Is_Last_Approved,0) = 1
				AND ISNULL(BPOM.Supplier_Acceptance,0) = 1
				AND (BPOM.BPO_One_Time <> 1)
				AND (BMP.Property_ID = @Branch_ID)
				ORDER BY BPOM.Transaction_ID

			END
		
			ELSE

			BEGIN

			SELECT 
			BPOM.BPO_ID
		,	BM.Branch_Name + ' - ' + BPOM.Transaction_ID AS BPORefDetails
			FROM BLANKET_PURCHASE_ORDER_MASTER BPOM
			INNER JOIN BLANKET_PURCHASE_ORDER_BRANCH_MAPPING BMP ON BMP.BPO_ID = BPOM.BPO_ID
			INNER JOIN SETUP_BRANCH_MASTER BM ON BM.Branch_ID = BPOM.Branch_ID
			WHERE 1=1
			AND (BPOM.Is_Active = 1)
			AND (BMP.Property_ID = @Branch_ID)
			AND ISNULL(BPOM.Is_Last_Approved,0) = 1
			AND ISNULL(BPOM.Supplier_Acceptance,0) = 1		
			AND (BPOM.BPO_One_Time <> 1)
			ORDER BY BPOM.Transaction_ID

			END
		
			SELECT
			Category_ID
		,	Category_Name
			FROM SETUP_CATEGORY_MASTER
			WHERE Root_Category_ID = 0
			ORDER BY Category_Name

			SELECT 
			AMR_Attachment_Type_ID as BPO_Attachment_Type_ID, 
			AMR_Attachment_Type_Name as BPO_Attachment_Type_Name
			FROM SETUP_AMR_ATTACHMENT_TYPE_MASTER

			SELECT 
			Competitive_Bidding_ID
		,	Bidding_Code + ' - ' + Bidding_Process AS Bidding_Process
			FROM BLANKET_PURCHASE_ORDER_COMPETITIVE_BIDDING
			WHERE 1=1
			AND Is_Active = 1
			AND Competitive_Bidding_ID <> 6
			ORDER BY Bidding_Process

			SELECT 
			Delivery_Terms_ID
		,	Delivery_Code + ' - ' + Delivery_Terms AS Delivery_Terms
			FROM BLANKET_PURCHASE_ORDER_DELIVERY_TERMS
			WHERE 1=1
			AND Is_Active = 1
			AND Delivery_Terms_ID <> 13
			ORDER BY Delivery_Terms

			SELECT 
			Payment_Terms_ID
		,	Payment_Code + ' - ' + Payment_Terms AS Payment_Terms
			FROM BLANKET_PURCHASE_ORDER_PAYMENT_TERMS
			WHERE 1=1
			AND Is_Active = 1
			ORDER BY Payment_Terms

			SELECT
			RFQType_ID
		,	RFQType_Name
			FROM BLANKET_PURCHASE_ORDER_RFQ_TYPE
			WHERE 1=1
			AND Is_Active = 1
			AND RFQType_ID <> 3
			ORDER BY RFQType_Name

		END

		IF @OperationMode = 'Edit' AND @User_ID = @PreparedBy AND @UserType = 'E'
		BEGIN

			SELECT 
		SSM.Supplier_ID
	,	SSM.Supplier_Name 
		FROM Setup_Supplier_Master SSM
		WHERE 1 = 1
		AND SSM.IsActive = 1
		AND SSM.User_ID IS NOT NULL
		AND (SSM.COA_ID IS NOT NULL OR SSM.COA_ID <> '')
		--AND SSM.IsSupplierApproved = 1
		ORDER BY 2

		IF @Branch_ID = 1
			
			BEGIN

				SELECT 
				BPOM.BPO_ID
			,	BM.Branch_Name + ' - ' + BPOM.Transaction_ID AS BPORefDetails
				FROM BLANKET_PURCHASE_ORDER_MASTER BPOM
				INNER JOIN SETUP_BRANCH_MASTER BM ON BM.Branch_ID = BPOM.Branch_ID
				INNER JOIN BLANKET_PURCHASE_ORDER_BRANCH_MAPPING BMP ON BMP.BPO_ID = BPOM.BPO_ID
				WHERE 1=1
				AND (BPOM.Is_Active = 1)
				AND ISNULL(BPOM.Is_Last_Approved,0) = 1
				AND ISNULL(BPOM.Supplier_Acceptance,0) = 1
				AND (BPOM.BPO_One_Time <> 1)
				AND (BMP.Property_ID = @Branch_ID)
				ORDER BY BPOM.Transaction_ID


			END
		
			ELSE

			BEGIN

			SELECT 
			BPOM.BPO_ID
		,	BM.Branch_Name + ' - ' + BPOM.Transaction_ID AS BPORefDetails
			FROM BLANKET_PURCHASE_ORDER_MASTER BPOM
			INNER JOIN BLANKET_PURCHASE_ORDER_BRANCH_MAPPING BMP ON BMP.BPO_ID = BPOM.BPO_ID
			INNER JOIN SETUP_BRANCH_MASTER BM ON BM.Branch_ID = BPOM.Branch_ID
			WHERE 1=1
			AND (BPOM.Is_Active = 1)
			AND (BMP.Property_ID = @Branch_ID)
			AND ISNULL(BPOM.Is_Last_Approved,0) = 1
			AND ISNULL(BPOM.Supplier_Acceptance,0) = 1		
			AND (BPOM.BPO_One_Time <> 1)
			ORDER BY BPOM.Transaction_ID

			END
		
			SELECT
			Category_ID
		,	Category_Name
			FROM SETUP_CATEGORY_MASTER
			WHERE Root_Category_ID = 0
			ORDER BY Category_Name

			SELECT 
			AMR_Attachment_Type_ID as BPO_Attachment_Type_ID, 
			AMR_Attachment_Type_Name as BPO_Attachment_Type_Name
			FROM SETUP_AMR_ATTACHMENT_TYPE_MASTER

			SELECT 
			Competitive_Bidding_ID
		,	Bidding_Code + ' - ' + Bidding_Process AS Bidding_Process
			FROM BLANKET_PURCHASE_ORDER_COMPETITIVE_BIDDING
			WHERE 1=1
			AND Is_Active = 1
			AND Competitive_Bidding_ID <> 6
			ORDER BY Bidding_Process

			SELECT 
			Delivery_Terms_ID
		,	Delivery_Code + ' - ' + Delivery_Terms AS Delivery_Terms
			FROM BLANKET_PURCHASE_ORDER_DELIVERY_TERMS
			WHERE 1=1
			AND Is_Active = 1
			AND Delivery_Terms_ID <> 13
			ORDER BY Delivery_Terms

			SELECT 
			Payment_Terms_ID
		,	Payment_Code + ' - ' + Payment_Terms AS Payment_Terms
			FROM BLANKET_PURCHASE_ORDER_PAYMENT_TERMS
			WHERE 1=1
			AND Is_Active = 1
			ORDER BY Payment_Terms

			SELECT
			RFQType_ID
		,	RFQType_Name
			FROM BLANKET_PURCHASE_ORDER_RFQ_TYPE
			WHERE 1=1
			AND Is_Active = 1
			AND RFQType_ID <> 3
			ORDER BY RFQType_Name

		END

		IF @OperationMode = 'Edit' AND @User_ID <> @PreparedBy AND @UserType = 'E'
		BEGIN

		SELECT 
		SSM.Supplier_ID
	,	SSM.Supplier_Name 
		FROM Setup_Supplier_Master SSM
		WHERE 1 = 1
		AND SSM.IsActive = 1
		AND SSM.User_ID IS NOT NULL
		AND (SSM.COA_ID IS NOT NULL OR SSM.COA_ID <> '')
		--AND SSM.IsSupplierApproved = 1
		ORDER BY 2

		IF @Branch_ID = 1
			
			BEGIN

				SELECT 
				BPOM.BPO_ID
			,	BM.Branch_Name + ' - ' + BPOM.Transaction_ID AS BPORefDetails
				FROM BLANKET_PURCHASE_ORDER_MASTER BPOM
				INNER JOIN SETUP_BRANCH_MASTER BM ON BM.Branch_ID = BPOM.Branch_ID
				INNER JOIN BLANKET_PURCHASE_ORDER_BRANCH_MAPPING BMP ON BMP.BPO_ID = BPOM.BPO_ID
				WHERE 1=1
				AND (BPOM.Is_Active = 1)
				AND ISNULL(BPOM.Is_Last_Approved,0) = 1
				AND ISNULL(BPOM.Supplier_Acceptance,0) = 1
				AND (BPOM.BPO_One_Time <> 1)
				AND (BMP.Property_ID = @Branch_ID)
				ORDER BY BPOM.Transaction_ID


			END
		
			ELSE

			BEGIN

			SELECT 
			BPOM.BPO_ID
		,	BM.Branch_Name + ' - ' + BPOM.Transaction_ID AS BPORefDetails
			FROM BLANKET_PURCHASE_ORDER_MASTER BPOM
			INNER JOIN BLANKET_PURCHASE_ORDER_BRANCH_MAPPING BMP ON BMP.BPO_ID = BPOM.BPO_ID
			INNER JOIN SETUP_BRANCH_MASTER BM ON BM.Branch_ID = BPOM.Branch_ID
			WHERE 1=1
			AND (BPOM.Is_Active = 1)
			AND (BMP.Property_ID = @Branch_ID)
			AND ISNULL(BPOM.Is_Last_Approved,0) = 1
			AND ISNULL(BPOM.Supplier_Acceptance,0) = 1		
			AND (BPOM.BPO_One_Time <> 1)
			ORDER BY BPOM.Transaction_ID

			END
		
			SELECT
			Category_ID
		,	Category_Name
			FROM SETUP_CATEGORY_MASTER
			WHERE Root_Category_ID = 0
			ORDER BY Category_Name

			SELECT 
			AMR_Attachment_Type_ID as BPO_Attachment_Type_ID, 
			AMR_Attachment_Type_Name as BPO_Attachment_Type_Name
			FROM SETUP_AMR_ATTACHMENT_TYPE_MASTER

			SELECT 
			Competitive_Bidding_ID
		,	Bidding_Code + ' - ' + Bidding_Process AS Bidding_Process
			FROM BLANKET_PURCHASE_ORDER_COMPETITIVE_BIDDING
			WHERE 1=1
			AND Is_Active = 1
			ORDER BY Bidding_Process

			SELECT 
			Delivery_Terms_ID
		,	Delivery_Code + ' - ' + Delivery_Terms AS Delivery_Terms
			FROM BLANKET_PURCHASE_ORDER_DELIVERY_TERMS
			WHERE 1=1
			AND Is_Active = 1
			ORDER BY Delivery_Terms

			SELECT 
			Payment_Terms_ID
		,	Payment_Code + ' - ' + Payment_Terms AS Payment_Terms
			FROM BLANKET_PURCHASE_ORDER_PAYMENT_TERMS
			WHERE 1=1
			AND Is_Active = 1
			ORDER BY Payment_Terms

			SELECT
			RFQType_ID
		,	RFQType_Name
			FROM BLANKET_PURCHASE_ORDER_RFQ_TYPE
			WHERE 1=1
			AND Is_Active = 1
			ORDER BY RFQType_Name

		END

		IF @UserType = 'S' AND @OperationMode = 'Edit'
		BEGIN

		SELECT 
		SSM.Supplier_ID
	,	SSM.Supplier_Name 
		FROM Setup_Supplier_Master SSM
		WHERE 1 = 1
		AND SSM.IsActive = 1
		AND SSM.User_ID IS NOT NULL
		AND (SSM.COA_ID IS NOT NULL OR SSM.COA_ID <> '')
		--AND SSM.IsSupplierApproved = 1
		ORDER BY 2

		IF @Branch_ID = 1
			
			BEGIN

				SELECT 
				BPOM.BPO_ID
			,	BM.Branch_Name + ' - ' + BPOM.Transaction_ID AS BPORefDetails
				FROM BLANKET_PURCHASE_ORDER_MASTER BPOM
				INNER JOIN SETUP_BRANCH_MASTER BM ON BM.Branch_ID = BPOM.Branch_ID
				INNER JOIN BLANKET_PURCHASE_ORDER_BRANCH_MAPPING BMP ON BMP.BPO_ID = BPOM.BPO_ID
				WHERE 1=1
				AND (BPOM.Is_Active = 1)
				AND ISNULL(BPOM.Is_Last_Approved,0) = 1
				AND ISNULL(BPOM.Supplier_Acceptance,0) = 1
				AND (BPOM.BPO_One_Time <> 1)
				AND (BMP.Property_ID = @Branch_ID)
				ORDER BY BPOM.Transaction_ID


			END
		
			ELSE

			BEGIN

			SELECT 
			BPOM.BPO_ID
		,	BM.Branch_Name + ' - ' + BPOM.Transaction_ID AS BPORefDetails
			FROM BLANKET_PURCHASE_ORDER_MASTER BPOM
			INNER JOIN BLANKET_PURCHASE_ORDER_BRANCH_MAPPING BMP ON BMP.BPO_ID = BPOM.BPO_ID
			INNER JOIN SETUP_BRANCH_MASTER BM ON BM.Branch_ID = BPOM.Branch_ID
			WHERE 1=1
			AND (BPOM.Is_Active = 1)
			AND (BMP.Property_ID = @Branch_ID)
			AND ISNULL(BPOM.Is_Last_Approved,0) = 1
			AND ISNULL(BPOM.Supplier_Acceptance,0) = 1		
			AND (BPOM.BPO_One_Time <> 1)
			ORDER BY BPOM.Transaction_ID

			END
		
			SELECT
			Category_ID
		,	Category_Name
			FROM SETUP_CATEGORY_MASTER
			WHERE Root_Category_ID = 0
			ORDER BY Category_Name

			SELECT 
			AMR_Attachment_Type_ID as BPO_Attachment_Type_ID, 
			AMR_Attachment_Type_Name as BPO_Attachment_Type_Name
			FROM SETUP_AMR_ATTACHMENT_TYPE_MASTER

			SELECT 
			Competitive_Bidding_ID
		,	Bidding_Code + ' - ' + Bidding_Process AS Bidding_Process
			FROM BLANKET_PURCHASE_ORDER_COMPETITIVE_BIDDING
			WHERE 1=1
			AND Is_Active = 1
			ORDER BY Bidding_Process

			SELECT 
			Delivery_Terms_ID
		,	Delivery_Code + ' - ' + Delivery_Terms AS Delivery_Terms
			FROM BLANKET_PURCHASE_ORDER_DELIVERY_TERMS
			WHERE 1=1
			AND Is_Active = 1
			ORDER BY Delivery_Terms

			SELECT 
			Payment_Terms_ID
		,	Payment_Code + ' - ' + Payment_Terms AS Payment_Terms
			FROM BLANKET_PURCHASE_ORDER_PAYMENT_TERMS
			WHERE 1=1
			AND Is_Active = 1
			ORDER BY Payment_Terms

			SELECT
			RFQType_ID
		,	RFQType_Name
			FROM BLANKET_PURCHASE_ORDER_RFQ_TYPE
			WHERE 1=1
			AND Is_Active = 1
			ORDER BY RFQType_Name

		END


END