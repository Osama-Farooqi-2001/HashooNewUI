IF OBJECTPROPERTY(OBJECT_ID('SP_GET_BPO_VALIDITEMS'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_BPO_VALIDITEMS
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
   001       12-04-2021      ZA			  Created.                   

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_BPO_VALIDITEMS]
(

		@VALIDITYDATE DATETIME
	,	@ItemID NVARCHAR(MAX)
	,	@EffectiveDate DATETIME
	,	@Branch_Id NVARCHAR(MAX)
	,	@Supplier_ID BIGINT
	,	@BPO_ID NVARCHAR(30)
	,	@One_Time BIT

)
 
AS 

	DECLARE @BranchesList	TABLE
	(
			 iSNo               int IDENTITY(1,1)
		,    iBranchesName		NVARCHAR(MAX)
	)

	DECLARE @ItemsList		TABLE
	(
			 iSNo               INT IDENTITY(1,1)
		,    iItemIDs			NVARCHAR(MAX)
	)

	BEGIN

		INSERT INTO @BranchesList
            (
            iBranchesName
            )
        SELECT string 
            FROM Value_Split(@Branch_Id, ',')
        WHERE LEN (STRING) > 0
            OPTION (MAXRECURSION 0)    

	END

	BEGIN

		INSERT INTO @ItemsList
            (
            iItemIDs
            )
        SELECT string 
            FROM Value_Split(@ItemID, ',')
        WHERE LEN (STRING) > 0
            OPTION (MAXRECURSION 0)    

	END

	IF @One_Time <> 1
		BEGIN

			IF @BPO_ID = ''
			BEGIN
  
			 SELECT STRING_AGG(ISM.Name + ', ' + SSM.Supplier_Name,',') AS Details
			 
			 FROM BLANKET_PURCHASE_ORDER_MASTER BPO
			 INNER JOIN BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOID ON BPOID.BPO_ID = BPO.BPO_ID AND BPO.Is_Active = 1
			 INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = BPOID.Item_ID
			 INNER JOIN BLANKET_PURCHASE_ORDER_BRANCH_MAPPING BPOBM ON BPOBM.BPO_ID = BPO.BPO_ID
			 INNER JOIN BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = BPO.Supplier_ID AND SSM.BPO_ID = BPO.BPO_ID
			 --INNER JOIN setup_supplier_master SSM ON SSM.Supplier_ID = BPO.Supplier_ID
			 INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = BPO.Branch_ID
			 WHERE 1=1	 
			 AND (BPO.Effective_Date BETWEEN @EffectiveDate AND @VALIDITYDATE OR BPO.Validity_Date BETWEEN @EffectiveDate AND @VALIDITYDATE)
			 AND BPOID.Item_ID IN (SELECT iItemIDs FROM @ItemsList)
			 AND BPO.Supplier_ID = @Supplier_ID 
			 AND BPOID.Is_Active =1
			 AND BPOBM.Property_ID IN (SELECT sbm.Branch_ID FROM @BranchesList bl
			 INNER JOIN SETUP_BRANCH_MASTER sbm ON bl.iBranchesName = sbm.Branch_Name)

			END

			ELSE

			BEGIN

			 SELECT STRING_AGG(ISM.Name + ', ' + SSM.Supplier_Name,',') AS Details
			 FROM BLANKET_PURCHASE_ORDER_MASTER BPO
			 INNER JOIN BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOID ON BPOID.BPO_ID = BPO.BPO_ID AND BPO.Is_Active = 1
			 INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = BPOID.Item_ID
			 INNER JOIN BLANKET_PURCHASE_ORDER_BRANCH_MAPPING BPOBM ON BPOBM.BPO_ID = BPO.BPO_ID
			 INNER JOIN BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = BPO.Supplier_ID AND SSM.BPO_ID = BPO.BPO_ID
			 --INNER JOIN setup_supplier_master SSM ON SSM.Supplier_ID = BPO.Supplier_ID
			 INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = BPO.Branch_ID
			 WHERE 1=1	 
			 AND (BPO.Effective_Date BETWEEN @EffectiveDate AND @VALIDITYDATE OR BPO.Validity_Date BETWEEN @EffectiveDate AND @VALIDITYDATE)
			 AND BPOID.Item_ID IN (SELECT iItemIDs FROM @ItemsList)
			 AND BPO.Supplier_ID = @Supplier_ID 
			 AND BPO.Transaction_ID <> @BPO_ID
			 AND BPOID.Is_Active =1
			 AND BPOBM.Property_ID IN (SELECT sbm.Branch_ID FROM @BranchesList bl
			 INNER JOIN SETUP_BRANCH_MASTER sbm ON bl.iBranchesName = sbm.Branch_Name)

			END
		END

		ELSE
			BEGIN
				SELECT '' AS Details
			END
