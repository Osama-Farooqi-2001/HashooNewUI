IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_SUPPLIER_APPROVAL_REVISION'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_SUPPLIER_APPROVAL_REVISION
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Accept Master Catalogue From Supplier.

AA = Azhar Ayub

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       21-04-2021       ZA			  Created.
   
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_SUPPLIER_APPROVAL_REVISION]
(
	@BPO_ID						INT
)

AS
	BEGIN --1
		SET NOCOUNT ON

			DECLARE     @tState NVARCHAR(MAX)
			,			@Identity INT
			,			@Prepared_By INT = (SELECT EPM.Employee_ID FROM BLANKET_PURCHASE_ORDER_MASTER BOM INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.User_ID = BOM.Created_By WHERE 1=1 AND BPO_ID = @BPO_ID)
			,			@BPO_Branch_ID INT = (SELECT Branch_ID FROM BLANKET_PURCHASE_ORDER_MASTER WHERE 1=1 AND BPO_ID = @BPO_ID)
			,			@BPO_Count INT
			,			@Index INT
			,			@BranchIndex INT
			,			@BPO_Item_ID NVARCHAR(30)
			,			@Catalog_Item_ID NVARCHAR(30)
			,			@Catalog_Item_Detail_ID INT
			,			@Catalog_Branch_ID INT
			,			@Catalog_ID INT = (SELECT Catalog_ID FROM SETUP_CATALOG_MASTER WHERE 1=1 AND BPO_ID = @BPO_ID AND Is_Active = 1)
			,			@BPO_Branch_Count INT
			,			@BPO_Distributor_Allowed INT = (SELECT ISNULL(Is_Distributor_Allowed,0) FROM BLANKET_PURCHASE_ORDER_MASTER WHERE 1=1 AND BPO_ID = @BPO_ID)
			,			@Supplier_Approval INT = (SELECT ISNULL(Supplier_Acceptance,0) FROM BLANKET_PURCHASE_ORDER_MASTER WHERE 1=1 AND BPO_ID = @BPO_ID)
			,			@Validity_Date DATETIME = (SELECT Validity_Date FROM BLANKET_PURCHASE_ORDER_MASTER WHERE BPO_ID = @BPO_ID)
			,			@Effective_Date DATETIME = (SELECT Effective_Date FROM BLANKET_PURCHASE_ORDER_MASTER WHERE BPO_ID = @BPO_ID)
			,			@Supplier_ID	INT = (SELECT Supplier_ID FROM BLANKET_PURCHASE_ORDER_MASTER WHERE BPO_ID = @BPO_ID)
			,			@Cat_ID			INT

			DECLARE @BPO_DATA TABLE
			(
				iSNo		INT IDENTITY(1,1)
			,	BPOItem_ID	NVARCHAR(30)

			)

			DECLARE @BPO_BRANCH_MAPPING_DATA TABLE
			(
				iSNo			INT IDENTITY(1,1)
			,	BPOBranch_ID	INT

			)

			DECLARE @CatalogData TABLE
			(
				iSNo		INT IDENTITY(1,1)
			,	CatItem_ID	NVARCHAR(30)
			,	Catalog_Item_Detail_ID INT
			)


		BEGIN TRY
		 BEGIN
		   BEGIN TRANSACTION

			BEGIN 

				DECLARE @BranchesList TABLE
				(
						 iSNo               INT IDENTITY(1,1)
					,    iBranchID			INT
				)

				DECLARE @ItemList TABLE
				(
						 iSNo               INT IDENTITY(1,1)
					,    iItemID			NVARCHAR(MAX)
				)

				BEGIN

					INSERT INTO @BranchesList
						(
							iBranchID
						)
						(
							SELECT 
							Property_ID 
							FROM BLANKET_PURCHASE_ORDER_BRANCH_MAPPING 
							WHERE BPO_ID = @BPO_ID
						)

					INSERT INTO @ItemList
						(
							iItemID
						)
						(
							SELECT 
							Item_ID 
							FROM BLANKET_PURCHASE_ORDER_ITEM_DETAIL 
							WHERE BPO_ID = @BPO_ID
						)

				END

				 SELECT @Cat_ID = CM.Catalog_ID
				 FROM SETUP_CATALOG_MASTER CM
				 INNER JOIN SETUP_CATALOG_ITEM_DETAIL CMD ON CM.Catalog_ID = CMD.Catalog_ID AND CM.Is_Active = 1
				 INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING BM ON CM.Catalog_ID = BM.Catalogue_ID
				 WHERE 1=1
				 --AND (Effective_Date between @EffectiveDate and @VALIDITYDATE OR Validity_Date between @VALIDITYDATE AND @EffectiveDate)
				 AND (Effective_Date BETWEEN @Effective_Date AND @Validity_Date OR Validity_Date BETWEEN @Effective_Date AND @Validity_Date)
				 AND cmd.Item_ID IN (SELECT iItemID FROM @ItemList)
				 AND CM.Supplier_ID = @Supplier_ID 
				 AND CMD.ItemIsActive = 1
				 AND BM.Branch_ID IN (SELECT iBranchID FROM @BranchesList)

				IF (@BPO_Distributor_Allowed = 0 OR @BPO_Distributor_Allowed = 1) AND @BPO_Branch_ID <> 1
				BEGIN
						IF EXISTS
						(
							SELECT
							CM.Catalog_ID
							FROM
							SETUP_CATALOG_MASTER CM
							INNER JOIN SETUP_CATALOG_ITEM_DETAIL CMD ON CM.Catalog_ID = CMD.Catalog_ID AND CM.Is_Active = 1
							INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING BM ON CM.Catalog_ID = BM.Catalogue_ID
							WHERE 1=1							 
							AND (Effective_Date BETWEEN @Effective_Date AND @Validity_Date OR Validity_Date BETWEEN @Effective_Date AND @Validity_Date)
							AND cmd.Item_ID IN (SELECT iItemID FROM @ItemList)
							AND CM.Supplier_ID = @Supplier_ID 
							AND CMD.ItemIsActive = 1
							AND BM.Branch_ID IN (SELECT iBranchID FROM @BranchesList)		
							--AND BPO_ID = @BPO_ID
							AND Is_Active = 1

						)

						BEGIN

							INSERT INTO @BPO_DATA
							(
								BPOItem_ID
							)
							SELECT 
							Item_ID
							FROM BLANKET_PURCHASE_ORDER_ITEM_DETAIL
							WHERE 1=1
							AND BPO_ID = @BPO_ID

							INSERT INTO @CatalogData
							(
								CatItem_ID
							,	Catalog_Item_Detail_ID
							)
							SELECT
							Item_ID
						,	Catalog_Item_Detail_ID
							FROM SETUP_CATALOG_ITEM_DETAIL CID
							INNER JOIN SETUP_CATALOG_MASTER CM ON CM.Catalog_ID = CID.Catalog_ID
							WHERE 1=1
							AND CM.BPO_ID = @BPO_ID

							INSERT INTO SETUP_CATALOG_MASTER_HISTORY
							(
								   [Catalog_ID]
								  ,[Catalog_Title]
								  ,[Quotation_ID]
								  ,[Supplier_ID]
								  ,[Prepared_By_ID]
								  ,[Prepared_Date]
								  ,[Modified_By_ID]
								  ,[Modified_Date]
								  ,[Is_Active]
								  ,[Validity_Date]
								  ,[Effective_Date]
								  ,[Comments]
								  ,[BPO_ID]

							)

							SELECT
								   [Catalog_ID]
								  ,[Catalog_Title]
								  ,[Quotation_ID]
								  ,[Supplier_ID]
								  ,[Prepared_By_ID]
								  ,[Prepared_Date]
								  ,[Modified_By_ID]
								  ,[Modified_Date]
								  ,[Is_Active]
								  ,[Validity_Date]
								  ,[Effective_Date]
								  ,[Comments]
								  ,[BPO_ID]
							FROM SETUP_CATALOG_MASTER
							WHERE 1=1
							AND BPO_ID = @BPO_ID

							INSERT INTO SETUP_CATALOG_ITEM_DETAIL_HISTORY
							(
								   [Catalog_Item_Detail_ID]
								  ,[Catalog_ID]
								  ,[Item_ID]
								  ,[Description]
								  ,[Unit_Price]
								  ,[Days]
								  ,[ItemIsActive]
								  ,[Prepared_By_ID]
								  ,[Prepared_Date]
								  ,[Modified_By_ID]
								  ,[Modified_Date]
								  ,[DeactivationReason]

							)

							SELECT

							       [Catalog_Item_Detail_ID]
								  ,CID.[Catalog_ID]
								  ,[Item_ID]
								  ,[Description]
								  ,[Unit_Price]
								  ,[Days]
								  ,[ItemIsActive]
								  ,CID.[Prepared_By_ID]
								  ,CID.[Prepared_Date]
								  ,CID.[Modified_By_ID]
								  ,CID.[Modified_Date]
								  ,[DeactivationReason]

							FROM SETUP_CATALOG_ITEM_DETAIL CID
							INNER JOIN SETUP_CATALOG_MASTER CM ON CM.Catalog_ID = CID.Catalog_ID
							WHERE 1=1
							AND CM.BPO_ID = @BPO_ID

							INSERT INTO SETUP_CATALOGUE_BRANCH_MAPPING_HISTORY
							(
							     [Catalog_Map_ID]
								,[Catalogue_ID]
								,[Branch_ID]
								,[Isactive]
								,[Created_By_ID]
								,[Created_Date]
								,[Modified_By_ID]
								,[Modified_Date]
							)

							SELECT
							       CBM.[Catalogue_Map_ID]
								  ,[Catalogue_ID]
								  ,[Branch_ID]
								  ,[Isactive]
								  ,[Created_By_ID]
								  ,[Created_Date]
								  ,CBM.[Modified_By_ID]
								  ,CBM.[Modified_Date]
							FROM SETUP_CATALOGUE_BRANCH_MAPPING CBM
							INNER JOIN SETUP_CATALOG_MASTER CM ON CM.Catalog_ID = CBM.Catalogue_ID
							WHERE 1=1
							AND CM.BPO_ID = @BPO_ID

							UPDATE CM
							SET CM.Catalog_Title = BPO.Subject
							,	CM.Quotation_ID = BPO.RFQ_No
							,	CM.Supplier_ID = BPO.Supplier_ID
							,	CM.Validity_Date = BPO.Validity_Date
							,	CM.Effective_Date = BPO.Effective_Date
							,	CM.Modified_By_ID = @Prepared_By
							,	CM.Modified_Date = GETDATE()
							FROM SETUP_CATALOG_MASTER CM 
							INNER JOIN BLANKET_PURCHASE_ORDER_MASTER BPO ON BPO.BPO_ID = CM.BPO_ID
							WHERE 1=1
							AND CM.BPO_ID = @BPO_ID

							SELECT @BPO_Count = COUNT(iSNo) FROM @BPO_DATA
							
							--Starting Index
							SELECT @Index = 1
							
							IF @BPO_Count > 0
							BEGIN --IF COUNT
								
								WHILE (@Index <= @BPO_Count)
								BEGIN --WHILE
									
									SELECT @BPO_Item_ID = BPOItem_ID FROM @BPO_DATA WHERE 1=1 AND iSNo = @Index
									SELECT @Catalog_Item_ID = CatItem_ID FROM @CatalogData WHERE 1=1 AND iSNo = @Index
									SELECT @Catalog_Item_Detail_ID = Catalog_Item_Detail_ID FROM @CatalogData WHERE 1=1 AND iSNo = @Index

									IF (@BPO_Item_ID = @Catalog_Item_ID)
									BEGIN --MATCH BPO Item ID To Catalog Item ID
											
											UPDATE CID
											SET CID.Item_ID = BPOID.Item_ID
										,		CID.Unit_Price = BPOID.Unit_Price
										,		CID.Description = BPOID.Description
										,		CID.Days = BPOID.TAT_Days
										,		CID.ItemIsActive = BPOID.Is_Active

											FROM SETUP_CATALOG_ITEM_DETAIL CID
											INNER JOIN SETUP_CATALOG_MASTER CM ON CM.Catalog_ID = CID.Catalog_ID
											INNER JOIN BLANKET_PURCHASE_ORDER_MASTER BOM ON BOM.BPO_ID = CM.BPO_ID
											INNER JOIN BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOID ON BPOID.BPO_ID = BOM.BPO_ID AND CID.Item_ID = BPOID.Item_ID
											WHERE 1=1
											AND CM.BPO_ID = @BPO_ID
											AND CID.Item_ID = @BPO_Item_ID
											--AND @BPO_Item_ID = @Catalog_Item_ID
											AND CID.Catalog_Item_Detail_ID = @Catalog_Item_Detail_ID

									END --MATCH BPO Item ID To Catalog Item ID

									--ELSE IF (@BPO_Item_ID <> @Catalog_Item_ID)
									--BEGIN -- NOT MATCHED WITH BPO ITEM AND CATALOG ITEM

									--		INSERT INTO SETUP_CATALOG_ITEM_DETAIL
									--		(
									--			Catalog_ID
									--		,	Item_ID
									--		,	[Description]
									--		,	Unit_Price
									--		,	[Days]
									--		,	[ItemIsActive]
									--		,	[Prepared_By_ID]
									--		,	[Prepared_Date]
									--		)

									--		SELECT
									--			@Catalog_ID
									--		,	Item_ID
									--		,	[Description]
									--		,	Unit_Price
									--		,	TAT_Days
									--		,	Is_Active
									--		,	@Prepared_By
									--		,	GETDATE()
						
									--		FROM BLANKET_PURCHASE_ORDER_ITEM_DETAIL
									--		WHERE BPO_ID = @BPO_ID
									--		AND Item_ID = @BPO_Item_ID
									--		--AND @BPO_Item_ID <> @Catalog_Item_ID

									--END  -- NOT MATCHED WITH BPO ITEM AND CATALOG ITEM

								SET @Index = @Index + 1
								END -- WHILE

							END -- IF COUNT

							DELETE CBM 
							FROM SETUP_CATALOGUE_BRANCH_MAPPING CBM
							INNER JOIN SETUP_CATALOG_MASTER CM ON CM.Catalog_ID = CBM.Catalogue_ID
							WHERE 1=1
							AND CM.BPO_ID = @BPO_ID

							INSERT INTO SETUP_CATALOGUE_BRANCH_MAPPING
							(
								Catalogue_ID
							,	Branch_ID
							,	Isactive
							,	Created_By_ID
							,	Created_Date
							)

							SELECT
								@Catalog_ID
							,	Property_ID
							,	Is_Active
							,	@Prepared_By
							,	GETDATE()
							FROM BLANKET_PURCHASE_ORDER_BRANCH_MAPPING
							WHERE BPO_ID = @BPO_ID

							UPDATE [BLANKET_PURCHASE_ORDER_MASTER]
							SET
							Supplier_Acceptance = 1
						,	Supplier_Acceptance_Date = GETDATE()
							
							WHERE 1=1
							AND	[BPO_ID] = @BPO_ID

						END

						ELSE

						BEGIN

						INSERT INTO SETUP_CATALOG_MASTER
						(

							Catalog_Title
						,	Quotation_ID
						,	Supplier_ID
						,	Prepared_By_ID
						,	Prepared_Date
						,	Is_Active
						,	Validity_Date
						,	Effective_Date
						,	BPO_ID

						)

						SELECT

							[Subject]
						,	RFQ_No
						,	Supplier_ID
						,	@Prepared_By
						,	GETDATE()
						,	1
						,	Validity_Date
						,	Effective_Date
						,	@BPO_ID

						FROM BLANKET_PURCHASE_ORDER_MASTER
						WHERE BPO_ID = @BPO_ID

						SET @Identity  = SCOPE_IDENTITY();

						INSERT INTO SETUP_CATALOG_ITEM_DETAIL
						(
							Catalog_ID
						,	Item_ID
						,	[Description]
						,	Unit_Price
						,	[Days]
						,	[ItemIsActive]
						,	[Prepared_By_ID]
						,	[Prepared_Date]
						)

						SELECT
							@Identity
						,	Item_ID
						,	[Description]
						,	Unit_Price
						,	TAT_Days
						,	Is_Active
						,	@Prepared_By
						,	GETDATE()
						
						FROM BLANKET_PURCHASE_ORDER_ITEM_DETAIL
						WHERE BPO_ID = @BPO_ID

						INSERT INTO SETUP_CATALOGUE_BRANCH_MAPPING
						(
							Catalogue_ID
						,	Branch_ID
						,	Isactive
						,	Created_By_ID
						,	Created_Date
						)

						SELECT
							@Identity
						,	Property_ID
						,	Is_Active
						,	@Prepared_By
						,	GETDATE()
						FROM BLANKET_PURCHASE_ORDER_BRANCH_MAPPING
						WHERE BPO_ID = @BPO_ID

						UPDATE [BLANKET_PURCHASE_ORDER_MASTER]
						SET
							Supplier_Acceptance = 1
						,	Supplier_Acceptance_Date = GETDATE()
							
							WHERE 1=1
							AND	[BPO_ID] = @BPO_ID

					END
				END

				ELSE IF @BPO_Distributor_Allowed = 0 AND @BPO_Branch_ID = 1
				BEGIN
						IF EXISTS
						(
							SELECT
							CM.Catalog_ID
							FROM
							SETUP_CATALOG_MASTER CM
							INNER JOIN SETUP_CATALOG_ITEM_DETAIL CMD ON CM.Catalog_ID = CMD.Catalog_ID AND CM.Is_Active = 1
							INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING BM ON CM.Catalog_ID = BM.Catalogue_ID
							WHERE 1=1							 
							AND (Effective_Date BETWEEN @Effective_Date AND @Validity_Date OR Validity_Date BETWEEN @Effective_Date AND @Validity_Date)
							AND cmd.Item_ID IN (SELECT iItemID FROM @ItemList)
							AND CM.Supplier_ID = @Supplier_ID 
							AND CMD.ItemIsActive = 1
							AND BM.Branch_ID IN (SELECT iBranchID FROM @BranchesList)		
							--AND BPO_ID = @BPO_ID
							AND Is_Active = 1

						)

						BEGIN

							INSERT INTO @BPO_DATA
							(
								BPOItem_ID
							)
							SELECT 
							Item_ID
							FROM BLANKET_PURCHASE_ORDER_ITEM_DETAIL
							WHERE 1=1
							AND BPO_ID = @BPO_ID

							INSERT INTO @CatalogData
							(
								CatItem_ID
							,	Catalog_Item_Detail_ID
							)
							SELECT
							Item_ID
						,	Catalog_Item_Detail_ID
							FROM SETUP_CATALOG_ITEM_DETAIL CID
							INNER JOIN SETUP_CATALOG_MASTER CM ON CM.Catalog_ID = CID.Catalog_ID
							WHERE 1=1
							AND CM.BPO_ID = @BPO_ID

							INSERT INTO SETUP_CATALOG_MASTER_HISTORY
							(
								   [Catalog_ID]
								  ,[Catalog_Title]
								  ,[Quotation_ID]
								  ,[Supplier_ID]
								  ,[Prepared_By_ID]
								  ,[Prepared_Date]
								  ,[Modified_By_ID]
								  ,[Modified_Date]
								  ,[Is_Active]
								  ,[Validity_Date]
								  ,[Effective_Date]
								  ,[Comments]
								  ,[BPO_ID]

							)

							SELECT
								   [Catalog_ID]
								  ,[Catalog_Title]
								  ,[Quotation_ID]
								  ,[Supplier_ID]
								  ,[Prepared_By_ID]
								  ,[Prepared_Date]
								  ,[Modified_By_ID]
								  ,[Modified_Date]
								  ,[Is_Active]
								  ,[Validity_Date]
								  ,[Effective_Date]
								  ,[Comments]
								  ,[BPO_ID]
							FROM SETUP_CATALOG_MASTER
							WHERE 1=1
							AND BPO_ID = @BPO_ID

							INSERT INTO SETUP_CATALOG_ITEM_DETAIL_HISTORY
							(
								   [Catalog_Item_Detail_ID]
								  ,[Catalog_ID]
								  ,[Item_ID]
								  ,[Description]
								  ,[Unit_Price]
								  ,[Days]
								  ,[ItemIsActive]
								  ,[Prepared_By_ID]
								  ,[Prepared_Date]
								  ,[Modified_By_ID]
								  ,[Modified_Date]
								  ,[DeactivationReason]

							)

							SELECT

							       [Catalog_Item_Detail_ID]
								  ,CID.[Catalog_ID]
								  ,[Item_ID]
								  ,[Description]
								  ,[Unit_Price]
								  ,[Days]
								  ,[ItemIsActive]
								  ,CID.[Prepared_By_ID]
								  ,CID.[Prepared_Date]
								  ,CID.[Modified_By_ID]
								  ,CID.[Modified_Date]
								  ,[DeactivationReason]

							FROM SETUP_CATALOG_ITEM_DETAIL CID
							INNER JOIN SETUP_CATALOG_MASTER CM ON CM.Catalog_ID = CID.Catalog_ID
							WHERE 1=1
							AND CM.BPO_ID = @BPO_ID

							INSERT INTO SETUP_CATALOGUE_BRANCH_MAPPING_HISTORY
							(
							     [Catalog_Map_ID]
								,[Catalogue_ID]
								,[Branch_ID]
								,[Isactive]
								,[Created_By_ID]
								,[Created_Date]
								,[Modified_By_ID]
								,[Modified_Date]
							)

							SELECT
							       CBM.[Catalogue_Map_ID]
								  ,[Catalogue_ID]
								  ,[Branch_ID]
								  ,[Isactive]
								  ,[Created_By_ID]
								  ,[Created_Date]
								  ,CBM.[Modified_By_ID]
								  ,CBM.[Modified_Date]
							FROM SETUP_CATALOGUE_BRANCH_MAPPING CBM
							INNER JOIN SETUP_CATALOG_MASTER CM ON CM.Catalog_ID = CBM.Catalogue_ID
							WHERE 1=1
							AND CM.BPO_ID = @BPO_ID

							UPDATE CM
							SET CM.Catalog_Title = BPO.Subject
							,	CM.Quotation_ID = BPO.RFQ_No
							,	CM.Supplier_ID = BPO.Supplier_ID
							,	CM.Validity_Date = BPO.Validity_Date
							,	CM.Effective_Date = BPO.Effective_Date
							,	CM.Modified_By_ID = @Prepared_By
							,	CM.Modified_Date = GETDATE()
							FROM SETUP_CATALOG_MASTER CM 
							INNER JOIN BLANKET_PURCHASE_ORDER_MASTER BPO ON BPO.BPO_ID = CM.BPO_ID
							WHERE 1=1
							AND CM.BPO_ID = @BPO_ID

							SELECT @BPO_Count = COUNT(iSNo) FROM @BPO_DATA
							
							--Starting Index
							SELECT @Index = 1
							
							IF @BPO_Count > 0
							BEGIN --IF COUNT
								
								WHILE (@Index <= @BPO_Count)
								BEGIN --WHILE
									
									SELECT @BPO_Item_ID = BPOItem_ID FROM @BPO_DATA WHERE 1=1 AND iSNo = @Index
									SELECT @Catalog_Item_ID = CatItem_ID FROM @CatalogData WHERE 1=1 AND iSNo = @Index
									SELECT @Catalog_Item_Detail_ID = Catalog_Item_Detail_ID FROM @CatalogData WHERE 1=1 AND iSNo = @Index

									IF (@BPO_Item_ID = @Catalog_Item_ID)
									BEGIN --MATCH BPO Item ID To Catalog Item ID
											
											UPDATE CID
											SET CID.Item_ID = BPOID.Item_ID
										,		CID.Unit_Price = BPOID.Unit_Price
										,		CID.Description = BPOID.Description
										,		CID.Days = BPOID.TAT_Days
										,		CID.ItemIsActive = BPOID.Is_Active

											FROM SETUP_CATALOG_ITEM_DETAIL CID
											INNER JOIN SETUP_CATALOG_MASTER CM ON CM.Catalog_ID = CID.Catalog_ID
											INNER JOIN BLANKET_PURCHASE_ORDER_MASTER BOM ON BOM.BPO_ID = CM.BPO_ID
											INNER JOIN BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOID ON BPOID.BPO_ID = BOM.BPO_ID AND CID.Item_ID = BPOID.Item_ID
											WHERE 1=1
											AND CM.BPO_ID = @BPO_ID
											AND CID.Item_ID = @BPO_Item_ID
											--AND @BPO_Item_ID = @Catalog_Item_ID
											AND CID.Catalog_Item_Detail_ID = @Catalog_Item_Detail_ID

									END --MATCH BPO Item ID To Catalog Item ID

									--ELSE IF (@BPO_Item_ID <> @Catalog_Item_ID)
									--BEGIN -- NOT MATCHED WITH BPO ITEM AND CATALOG ITEM

									--		INSERT INTO SETUP_CATALOG_ITEM_DETAIL
									--		(
									--			Catalog_ID
									--		,	Item_ID
									--		,	[Description]
									--		,	Unit_Price
									--		,	[Days]
									--		,	[ItemIsActive]
									--		,	[Prepared_By_ID]
									--		,	[Prepared_Date]
									--		)

									--		SELECT
									--			@Catalog_ID
									--		,	Item_ID
									--		,	[Description]
									--		,	Unit_Price
									--		,	TAT_Days
									--		,	Is_Active
									--		,	@Prepared_By
									--		,	GETDATE()
						
									--		FROM BLANKET_PURCHASE_ORDER_ITEM_DETAIL
									--		WHERE BPO_ID = @BPO_ID
									--		AND Item_ID = @BPO_Item_ID
									--		--AND @BPO_Item_ID <> @Catalog_Item_ID

									--END  -- NOT MATCHED WITH BPO ITEM AND CATALOG ITEM

								SET @Index = @Index + 1
								END -- WHILE

							END -- IF COUNT

							DELETE CBM 
							FROM SETUP_CATALOGUE_BRANCH_MAPPING CBM
							INNER JOIN SETUP_CATALOG_MASTER CM ON CM.Catalog_ID = CBM.Catalogue_ID
							WHERE 1=1
							AND CM.BPO_ID = @BPO_ID

							INSERT INTO SETUP_CATALOGUE_BRANCH_MAPPING
							(
								Catalogue_ID
							,	Branch_ID
							,	Isactive
							,	Created_By_ID
							,	Created_Date
							)

							SELECT
								@Catalog_ID
							,	Property_ID
							,	Is_Active
							,	@Prepared_By
							,	GETDATE()
							FROM BLANKET_PURCHASE_ORDER_BRANCH_MAPPING
							WHERE BPO_ID = @BPO_ID

							UPDATE [BLANKET_PURCHASE_ORDER_MASTER]
							SET
							Supplier_Acceptance = 1
						,	Supplier_Acceptance_Date = GETDATE()
							
							WHERE 1=1
							AND	[BPO_ID] = @BPO_ID

						END

						ELSE

						BEGIN

						INSERT INTO SETUP_CATALOG_MASTER
						(

							Catalog_Title
						,	Quotation_ID
						,	Supplier_ID
						,	Prepared_By_ID
						,	Prepared_Date
						,	Is_Active
						,	Validity_Date
						,	Effective_Date
						,	BPO_ID

						)

						SELECT

							[Subject]
						,	RFQ_No
						,	Supplier_ID
						,	@Prepared_By
						,	GETDATE()
						,	1
						,	Validity_Date
						,	Effective_Date
						,	@BPO_ID

						FROM BLANKET_PURCHASE_ORDER_MASTER
						WHERE BPO_ID = @BPO_ID

						SET @Identity  = SCOPE_IDENTITY();

						INSERT INTO SETUP_CATALOG_ITEM_DETAIL
						(
							Catalog_ID
						,	Item_ID
						,	[Description]
						,	Unit_Price
						,	[Days]
						,	[ItemIsActive]
						,	[Prepared_By_ID]
						,	[Prepared_Date]
						)

						SELECT
							@Identity
						,	Item_ID
						,	[Description]
						,	Unit_Price
						,	TAT_Days
						,	Is_Active
						,	@Prepared_By
						,	GETDATE()
						
						FROM BLANKET_PURCHASE_ORDER_ITEM_DETAIL
						WHERE BPO_ID = @BPO_ID

						INSERT INTO SETUP_CATALOGUE_BRANCH_MAPPING
						(
							Catalogue_ID
						,	Branch_ID
						,	Isactive
						,	Created_By_ID
						,	Created_Date
						)

						SELECT
							@Identity
						,	Property_ID
						,	Is_Active
						,	@Prepared_By
						,	GETDATE()
						FROM BLANKET_PURCHASE_ORDER_BRANCH_MAPPING
						WHERE BPO_ID = @BPO_ID

						UPDATE [BLANKET_PURCHASE_ORDER_MASTER]
						SET
							Supplier_Acceptance = 1
						,	Supplier_Acceptance_Date = GETDATE()
							
							WHERE 1=1
							AND	[BPO_ID] = @BPO_ID

					END
				END

				ELSE IF @BPO_Distributor_Allowed = 1 AND @BPO_Branch_ID = 1
				BEGIN
						UPDATE BLANKET_PURCHASE_ORDER_MASTER
						SET Supplier_Acceptance = 1
						,	Supplier_Acceptance_Date = GETDATE()
						WHERE 1=1
						AND BPO_ID = @BPO_ID
				END

			END	

		COMMIT TRANSACTION		
			
		END
		
		END TRY

BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
			ROLLBACK TRANSACTION
END CATCH

END --1
