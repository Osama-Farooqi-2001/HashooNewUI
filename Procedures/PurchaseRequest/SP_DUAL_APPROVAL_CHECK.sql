IF OBJECTPROPERTY(OBJECT_ID('SP_DUAL_APPROVAL_CHECK'), N'IsProcedure') = 1
DROP PROCEDURE SP_DUAL_APPROVAL_CHECK
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose		:		Create procedure to Check Dual Approval.
-- Status ID	=		1		=		Prefix Checking If Not in The Same Prefix Return.
-- Status ID	=		2		=		If Approval is Equal to 2 Return.
-- Status ID	=		3		=		If Approval is More Than 2 Return.

ZA = Zuhair Ali
MO = Muhammad Owais
AA = Azhar Ayoub

<ChangeLog>

Change No:		Date:				Author:			Description:                          
_________		___________			_______			__________________________
  001			23-07-2019			  ZA				Created.

</ChangeLog>

********************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_DUAL_APPROVAL_CHECK]

	@Transaction_ID				VARCHAR(25),
	@Approval_Sequence			INT,
	@Branch_ID					INT,
	@Employee_ID                INT
	
AS
BEGIN

DECLARE @Type NVARCHAR(3)
 ,		@Sent_TO bigint
 ,		@ARType NVARCHAR(3)
		SET @Type = SUBSTRING(@Transaction_ID, 4, 2)
		SET @ARType = SUBSTRING(@Transaction_ID, 1, 2)

IF @Type = 'PR' OR @Type = 'CR'
BEGIN
  select @Sent_TO   =  Sent_To
  from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR
  where System_Activity_ID = (
								SELECT max(System_Activity_ID)
								FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR
								WHERE 1=1
								AND Transaction_ID = (SELECT Administrative_Material_Requisition_ID FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER WHERE Transaction_ID = @Transaction_ID)
								AND Form_ID = 102)
	IF @Sent_TO = @Employee_ID
	        BEGIN
				SELECT 1 AS VAL
				return
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
				return
			END


		IF @Approval_Sequence = 1
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER 
							WHERE 1=1
							AND Approved1_By_ID IS NULL
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END


		IF @Approval_Sequence = 2
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER 
							WHERE 1=1
							AND Approved2_By_ID IS NULL
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END

		IF @Approval_Sequence = 3
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER 
							WHERE 1=1
							AND Approved3_By_ID IS NULL
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END

		IF @Approval_Sequence = 4
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER 
							WHERE 1=1
							AND Approved4_By_ID IS NULL
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END

		IF @Approval_Sequence = 5
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER 
							WHERE 1=1
							AND Approved5_By_ID IS NULL
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END

		IF @Approval_Sequence = 6
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER 
							WHERE 1=1
							AND Approved6_By_ID IS NULL
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END

		IF @Approval_Sequence = 7
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER 
							WHERE 1=1
							AND Approved7_By_ID IS NULL
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END

		IF @Approval_Sequence = 8
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER 
							WHERE 1=1
							AND Approved8_By_ID IS NULL
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END

		IF @Approval_Sequence = 9
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER 
							WHERE 1=1
							AND Approved9_By_ID IS NULL
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END

		IF @Approval_Sequence = 10
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER 
							WHERE 1=1
							AND Approved10_By_ID IS NULL
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END

		IF @Approval_Sequence = 11
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER 
							WHERE 1=1
							AND Approved11_By_ID IS NULL
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END

		IF @Approval_Sequence = 12
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER 
							WHERE 1=1
							AND Approved12_By_ID IS NULL
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END

	END

END

IF @Type = 'PO'
BEGIN
   select @Sent_TO   =  Sent_To
  from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO
  where System_Activity_ID = (
								SELECT max(System_Activity_ID)
								FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO
								WHERE 1=1
								and Transaction_ID = (SELECT Purchase_Order_ID FROM PURCHASE_ORDER_MASTER WHERE Transaction_ID = @Transaction_ID)
								AND Form_ID = 82)
	IF @Sent_TO = @Employee_ID
	        BEGIN
				SELECT 1 AS VAL
				return
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
				return
			END
		IF @Approval_Sequence = 1
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM PURCHASE_ORDER_MASTER 
							WHERE 1=1
							AND Approved1_By_ID IS NULL
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END


		IF @Approval_Sequence = 2
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM PURCHASE_ORDER_MASTER 
							WHERE 1=1
							AND Approved2_By_ID IS NULL
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END

		IF @Approval_Sequence = 3
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM PURCHASE_ORDER_MASTER 
							WHERE 1=1
							AND Approved3_By_ID IS NULL
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END

		IF @Approval_Sequence = 4
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM PURCHASE_ORDER_MASTER 
							WHERE 1=1
							AND Approved4_By_ID IS NULL
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END

		IF @Approval_Sequence = 5
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM PURCHASE_ORDER_MASTER 
							WHERE 1=1
							AND Approved5_By_ID IS NULL
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END
		
END

IF @Type = 'IR'
BEGIN
select @Sent_TO   =  Sent_To
  from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR
  where System_Activity_ID = (
								SELECT max(System_Activity_ID)
								FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR
								WHERE 1=1
								AND Transaction_ID = (SELECT Issue_Request_ID FROM mrr_master WHERE Transaction_ID = @Transaction_ID)
								AND Form_ID = 159)

	IF @Sent_TO = @Employee_ID
	        BEGIN
				SELECT 1 AS VAL
				return
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
				return
			END
		IF @Approval_Sequence = 2
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM mrr_master 
							WHERE 1=1
							AND (Checked_By IS NULL OR Checked_By = '')
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END


		IF @Approval_Sequence = 3
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM mrr_master 
							WHERE 1=1
							AND (Approved_By IS NULL OR Approved_By = '')
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END		

		IF @Approval_Sequence = 4
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM mrr_master 
							WHERE 1=1
							AND (Approved2_By IS NULL OR Approved2_By = '')
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END		

END

IF @Type = 'GP'
BEGIN
select @Sent_TO   =  Sent_To
  from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER
  where System_Activity_ID = (
								SELECT MAX(System_Activity_ID)
								FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER
								WHERE 1=1
								AND Transaction_ID = (SELECT Gatepass_ID FROM Gatepass_Master WHERE Transaction_ID = @Transaction_ID)
								AND Form_ID = 322)

	IF @Sent_TO = @Employee_ID
	        BEGIN
				SELECT 1 AS VAL
				return
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
				return
			END
		IF @Approval_Sequence = 1
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM Gatepass_Master 
							WHERE 1=1
							AND (Approval1_By_ID IS NULL)
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END


		IF @Approval_Sequence = 2
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM Gatepass_Master 
							WHERE 1=1
							AND (Approval2_By_ID IS NULL)
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END		

		IF @Approval_Sequence = 3
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM Gatepass_Master 
							WHERE 1=1
							AND (Approval3_By_ID IS NULL)
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END	
		
		IF @Approval_Sequence = 4
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM Gatepass_Master 
							WHERE 1=1
							AND (Approval4_By_ID IS NULL)
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END

		IF @Approval_Sequence = 5
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM Gatepass_Master 
							WHERE 1=1
							AND (Approval5_By_ID IS NULL)
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END

		IF @Approval_Sequence = 5
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM Gatepass_Master 
							WHERE 1=1
							AND (Approval6_By_ID IS NULL)
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END

END

IF @Type = 'SP'

BEGIN

	SELECT @Sent_TO   =  Sent_To
	FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST
	WHERE System_Activity_ID = (
								SELECT MAX(System_Activity_ID)
								FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST
								WHERE 1=1
								AND Supplier_Request_Master_Id = (SELECT Supplier_Request_Master_ID FROM Supplier_Request_Master WHERE Transaction_ID = @Transaction_ID)
								AND Form_ID = 25
							   )

	IF @Sent_TO = @Employee_ID
	BEGIN
		SELECT 1 AS VAL
		RETURN
	END

	ELSE
	BEGIN
		SELECT 0 AS VAL
		RETURN
	END

	IF @Approval_Sequence = 1
	BEGIN
			
		IF EXISTS (		
						SELECT Transaction_ID 
						FROM Supplier_Request_Master 
						WHERE 1=1
						AND (Approved1_By IS NULL)
						AND Transaction_ID = @Transaction_ID
					)
		BEGIN
			SELECT 1 AS VAL
		END

		ELSE
		BEGIN
			SELECT 0 AS VAL
		END
			
	END

	IF @Approval_Sequence = 2
	BEGIN
			
		IF EXISTS (		
						SELECT Transaction_ID 
						FROM Supplier_Request_Master 
						WHERE 1=1
						AND (Approved2_By IS NULL)
						AND Transaction_ID = @Transaction_ID
					)
		BEGIN
			SELECT 1 AS VAL
		END

		ELSE
		BEGIN
			SELECT 0 AS VAL
		END
			
	END

	IF @Approval_Sequence = 3
	BEGIN
			
		IF EXISTS (		
						SELECT Transaction_ID 
						FROM Supplier_Request_Master 
						WHERE 1=1
						AND (Approved3_By IS NULL)
						AND Transaction_ID = @Transaction_ID
					)
		BEGIN
			SELECT 1 AS VAL
		END

		ELSE
		BEGIN
			SELECT 0 AS VAL
		END
			
	END

	IF @Approval_Sequence = 4
	BEGIN
			
		IF EXISTS (		
						SELECT Transaction_ID 
						FROM Supplier_Request_Master 
						WHERE 1=1
						AND (Approved4_By IS NULL)
						AND Transaction_ID = @Transaction_ID
					)
		BEGIN
			SELECT 1 AS VAL
		END

		ELSE
		BEGIN
			SELECT 0 AS VAL
		END
			
	END

	IF @Approval_Sequence = 5
	BEGIN
			
		IF EXISTS (		
						SELECT Transaction_ID 
						FROM Supplier_Request_Master 
						WHERE 1=1
						AND (Approved5_By IS NULL)
						AND Transaction_ID = @Transaction_ID
					)
		BEGIN
			SELECT 1 AS VAL
		END

		ELSE
		BEGIN
			SELECT 0 AS VAL
		END
			
	END

	IF @Approval_Sequence = 6
	BEGIN
			
		IF EXISTS (		
						SELECT Transaction_ID 
						FROM Supplier_Request_Master 
						WHERE 1=1
						AND (Approved6_By IS NULL)
						AND Transaction_ID = @Transaction_ID
					)
		BEGIN
			SELECT 1 AS VAL
		END

		ELSE
		BEGIN
			SELECT 0 AS VAL
		END
			
	END

END

IF @Type = 'MC'

BEGIN

	SELECT @Sent_TO   =  Sent_To
	FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO
	WHERE System_Activity_ID = (
								SELECT MAX(System_Activity_ID)
								FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO
								WHERE 1=1
								AND Transaction_ID = (SELECT BPO_ID FROM BLANKET_PURCHASE_ORDER_MASTER WHERE Transaction_ID = @Transaction_ID)
								AND Form_ID = 390
							   )

	IF @Sent_TO = @Employee_ID
	BEGIN
		SELECT 1 AS VAL
		return
	END

	ELSE
	BEGIN
		SELECT 0 AS VAL
		return
	END

	IF @Approval_Sequence = 1
	BEGIN
			
		IF EXISTS (		
						SELECT Transaction_ID 
						FROM BLANKET_PURCHASE_ORDER_MASTER 
						WHERE 1=1
						AND (Approved1_By IS NULL)
						AND Transaction_ID = @Transaction_ID
					)
		BEGIN
			SELECT 1 AS VAL
		END

		ELSE
		BEGIN
			SELECT 0 AS VAL
		END
			
	END

	IF @Approval_Sequence = 2
	BEGIN
			
		IF EXISTS (		
						SELECT Transaction_ID 
						FROM BLANKET_PURCHASE_ORDER_MASTER 
						WHERE 1=1
						AND (Approved2_By IS NULL)
						AND Transaction_ID = @Transaction_ID
					)
		BEGIN
			SELECT 1 AS VAL
		END

		ELSE
		BEGIN
			SELECT 0 AS VAL
		END
			
	END

	IF @Approval_Sequence = 3
	BEGIN
			
		IF EXISTS (		
						SELECT Transaction_ID 
						FROM BLANKET_PURCHASE_ORDER_MASTER 
						WHERE 1=1
						AND (Approved3_By IS NULL)
						AND Transaction_ID = @Transaction_ID
					)
		BEGIN
			SELECT 1 AS VAL
		END

		ELSE
		BEGIN
			SELECT 0 AS VAL
		END
			
	END

	IF @Approval_Sequence = 4
	BEGIN
			
		IF EXISTS (		
						SELECT Transaction_ID 
						FROM BLANKET_PURCHASE_ORDER_MASTER 
						WHERE 1=1
						AND (Approved4_By IS NULL)
						AND Transaction_ID = @Transaction_ID
					)
		BEGIN
			SELECT 1 AS VAL
		END

		ELSE
		BEGIN
			SELECT 0 AS VAL
		END
			
	END

END

IF @ARType = 'AR'
BEGIN
select @Sent_TO   =  Sent_To
  from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER
  where System_Activity_ID = (
								SELECT max(System_Activity_ID)
								FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER
								WHERE 1=1
								AND Transaction_ID = (SELECT Article_Request_ID FROM Article_Opening_Master WHERE Transaction_ID = @Transaction_ID)
								AND Form_ID = 335)
	IF @Sent_TO = @Employee_ID
	        BEGIN
				SELECT 1 AS VAL
				return
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
				return
			END


		IF @Approval_Sequence = 1
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM Article_Opening_Master 
							WHERE 1=1
							AND (Approved1_By IS NULL OR Approved1_By = '')
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END


		IF @Approval_Sequence = 2
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM Article_Opening_Master 
							WHERE 1=1
							AND (Approved2_By IS NULL OR Approved2_By = '')
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END		

		IF @Approval_Sequence = 3
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM Article_Opening_Master 
							WHERE 1=1
							AND (Approved3_By IS NULL OR Approved3_By = '')
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END	
		
		IF @Approval_Sequence = 4
		BEGIN
			
			IF EXISTS (		
							SELECT Transaction_ID 
							FROM Article_Opening_Master 
							WHERE 1=1
							AND (Approved4_By IS NULL OR Approved4_By = '')
							AND Transaction_ID = @Transaction_ID
					  )
			BEGIN
				SELECT 1 AS VAL
			END

			ELSE
			BEGIN
				SELECT 0 AS VAL
			END
			
		END	

END
