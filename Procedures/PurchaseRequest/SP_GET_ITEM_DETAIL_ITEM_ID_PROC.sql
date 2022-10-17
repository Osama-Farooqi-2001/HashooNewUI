IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEM_DETAIL_ITEM_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEM_DETAIL_ITEM_ID
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEM_DETAIL_ITEM_ID]
(
	
	@p_ItemIDs					NVARCHAR(MAX)
 ,	@p_IsCatalog				BIT
 ,	@p_Expenditure_Type			NVARCHAR(MAX)
 ,	@p_Department_ID			INT
 ,	@p_branch_ID				INT
 ,	@p_Supplier_ID				NVARCHAR(MAX)
 ,	@p_Catalog_ID				NVARCHAR(MAX)
 ,	@p_Catalog_Item_Detail_ID	NVARCHAR(MAX)
 ,	@p_AddItemButtonID			INT
 ,	@p_AMRID					INT

)
 
AS
	BEGIN --1
	       DECLARE @CheckedValue int = 0,@COunt int
	
		   DECLARE @ItemsList TABLE
						(
								 iSNo               INT IDENTITY(1,1)
							,    iItemID            NVARCHAR(MAX)
						)

		   DECLARE @SupplierList TABLE
						(
								 iSNo               INT IDENTITY(1,1)
							,    iSupplier          NVARCHAR(MAX)
						)
		   DECLARE @CatalogList TABLE
						(
								 iSNo               INT IDENTITY(1,1)
							,    iCatalogID         NVARCHAR(MAX)
						)
		   DECLARE @CatalogItemDetailList TABLE
						(
								 iSNo						INT IDENTITY(1,1)
							,    iCatalogItemDetailID       NVARCHAR(MAX)
						)

				INSERT INTO @ItemsList
                (
                iItemID
                )
				SELECT string 
                FROM Value_Split(@p_ItemIDs, ',')
				WHERE LEN (STRING) > 0
                OPTION (MAXRECURSION 0)   

				INSERT INTO @SupplierList
                (
                iSupplier
                )
				SELECT string 
				FROM Value_Split(@p_Supplier_ID, ',')
				WHERE LEN (STRING) > 0
				OPTION (MAXRECURSION 0)  
				
				INSERT INTO @CatalogList
                (
                iCatalogID
                )
				SELECT string 
				FROM Value_Split(@p_Catalog_ID, ',')
				WHERE LEN (STRING) > 0
				OPTION (MAXRECURSION 0)  

				INSERT INTO @CatalogItemDetailList
                (
                iCatalogItemDetailID
                )
				SELECT string 
				FROM Value_Split(@p_Catalog_Item_Detail_ID, ',')
				WHERE LEN (STRING) > 0
				OPTION (MAXRECURSION 0)  

	            IF EXISTS
						   (	
								SELECT 1
								FROM Inventory_setup_Item_master D
								WHERE 1=1
								AND Expenditure_Type_ID NOT IN (SELECT Expenditure_Type_ID FROM SETUP_EXPENDITURE_TYPE WHERE 1=1 AND Expenditure_Type_ID = @p_Expenditure_Type )
								AND D.Item_ID IN 
								(SELECT iItemID FROM @ItemsList)
						   )
			   
					 BEGIN
					  SET @CheckedValue = 1
					 END
				ELSE
					 BEGIN
					  SET @CheckedValue = 0
					 END
	    
	 IF @p_IsCatalog = 1 AND @p_AddItemButtonID = 0
	   
			 BEGIN
					 
					 SELECT					  
				     AMR_Item_Detail_ID			= 0
					,Item_ID					= scid.Item_ID
					,Item_Name					= istm.Name
					,Item_Description			= scid.Description
					,ItemType					= see.Expenditure_Type_ID
					,Expenditure_Type_Name		= see.Expenditure_Type_Name
					,Quantity					= ISNULL(ISNULL(AMRID.Quantity,0),ISNULL(SLM.Reorder_Level,0))
					,Purpose_ID					= 0
					,Purpose_Name				= null
					,Department_Detail_ID		= 0
					,Dept_Name					= null
					,User_ID					= 0
					,User_Name					= null
					,OrderForDetail = null
					,Payment_Mode_ID  =0
					,Payment_Mode_Name = null
					,Supplier_ID = ssm.Supplier_ID
					,Supplier_Name = ssm.Supplier_Name
					,Effective_Date = FORMAT (scm.Effective_Date, 'd', 'en-US')
					,Validity_Date = FORMAT (scm.Validity_Date, 'd', 'en-US')
					,Catalog_ID = scm.Catalog_ID
					,Catalog_Item_Detail_ID = scid.Catalog_Item_Detail_ID
					,Estimated_Unit_Price =0
					,Estimated_Sales_Tax_Perc = 0
					,Estimated_Sales_Tax_Amount = 0
					,Payment_Terms = null
					,Available_Quantity = 0
					,Measurement_Type = istm.Measurement_Type
					,Expenditure_Type_ID =0
					,Expenditure_Type_Name = null
					,PHF_Available_Quantity = 0
					,BudgetHead_Name = null
					,Employee_ID = 0
					,Total_Price=0
					,Net_Total_Price = 0
					,Tag_Number = null
					,Capex_Ref_No = null
					,PervItemID = 0
					,PervItemName = null
					,DOP = null
					,PervItemUnitPrice = 0
					,Book_Value = 0
					,Serial_No = 0
					,Unit_Price    = ISNULL(scid.Unit_Price,1)
				--	,Expense_Budget_ID = 0
					,Category_Name = scmm.Category_Name
					,Administrative_Material_Requisition_ID = 0
					,SNO = 0
					,CheckedValue = @CheckedValue
					,scmm.Category_ID
					,ebm.Expense_Budget_ID
					,edd.Description as BudgetHead
					,''as BudgetedStatus 
					,0 as budgetedValueBefore
					,0 as ItemTotalPrice
					,0 as budgetedValueAfter
					,0 AS Stock
					--,(SELECT dbo.GET_ITEM_OB_PR_QUANTITY(scid.Item_ID, GETDATE())) AS Stock
					,'' AS Fix_Asset_Code					
				  FROM SETUP_CATALOG_MASTER scm
				   INNER JOIN SETUP_CATALOG_ITEM_DETAIL scid   ON scm.Catalog_ID   = scid.Catalog_ID AND scid.ItemIsActive = 1
				   INNER JOIN Inventory_setup_Item_master istm ON istm.Item_ID     = scid.Item_ID
				   INNER JOIN setup_supplier_master ssm        ON ssm.Supplier_ID  = scm.Supplier_ID
				   INNER JOIN SETUP_CATEGORY_MASTER scmm       ON scmm.Category_ID = istm.Category_ID
				   INNER JOIN SETUP_EXPENDITURE_TYPE see       ON see.Expenditure_Type_ID = istm.Expenditure_Type_ID
				   INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING sbm ON sbm.Catalogue_ID = scm.Catalog_ID AND sbm.Branch_ID = @p_branch_ID AND GETDATE() BETWEEN scm.Effective_Date  AND  scm.Validity_Date
				   LEFT JOIN EXPENSE_BUDGET_MASTER ebm         ON ebm.Category_ID  = scmm.Category_ID AND ebm.Is_Active = 1 AND ebm.Department_ID = @p_Department_ID AND ebm.Branch_ID = @p_branch_ID AND Approved1_By_ID IS NOT NULL AND ebm.Approved1_Date IS NOT NULL AND GetDate() Between ebm.Start_Date AND ebm.End_Date
				   LEFT JOIN EXPENSE_BUDGET_DETAIL edd         ON edd.Expense_Budget_ID  = ebm.Expense_Budget_ID
				   LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID ON AMRID.Item_ID = istm.Item_ID AND AMRID.Administrative_Material_Requisition_ID = @p_AMRID
				   LEFT JOIN SETUP_ITEM_STOCK_LEVEL_MASTER SLM ON SLM.Item_ID = scid.Item_ID AND SLM.Property_ID = @p_branch_ID
				  WHERE 1=1
				  AND scm.Is_Active= 1
				  AND scid.Item_ID IN (SELECT iItemID FROM @ItemsList)
				  AND scm.Supplier_ID IN (SELECT DISTINCT iSupplier FROM @SupplierList)
				  AND scm.Catalog_ID IN (SELECT DISTINCT iCatalogID FROM @CatalogList)
				  AND scid.Catalog_Item_Detail_ID IN (SELECT DISTINCT iCatalogItemDetailID FROM @CatalogItemDetailList)
				  ORDER BY istm.Name

				  
              END

			ELSE IF @p_IsCatalog = 1 AND @p_AddItemButtonID = 1
	   
			 BEGIN
					 
					 SELECT					  
				     AMR_Item_Detail_ID = 0
					,Item_ID       = scid.Item_ID
					,Item_Name     = istm.Name
					,Item_Description     =  scid.Description
					,ItemType        = see.Expenditure_Type_ID
					,Expenditure_Type_Name  = see.Expenditure_Type_Name
					,Quantity       = ISNULL(ISNULL(AMRID.Quantity,0),ISNULL(SLM.Reorder_Level,0))
					,Purpose_ID   = 0
					,Purpose_Name = null
					,Department_Detail_ID = 0
					,Dept_Name = null
					,User_ID = 0
					,User_Name = null
					,OrderForDetail = null
					,Payment_Mode_ID  =0
					,Payment_Mode_Name = null
					,Supplier_ID = ssm.Supplier_ID
					,Supplier_Name = ssm.Supplier_Name
					,Effective_Date = FORMAT (scm.Effective_Date, 'd', 'en-US')
					,Validity_Date = FORMAT (scm.Validity_Date, 'd', 'en-US')
					,Catalog_ID = scm.Catalog_ID
					,Catalog_Item_Detail_ID = scid.Catalog_Item_Detail_ID
					,Estimated_Unit_Price =0
					,Estimated_Sales_Tax_Perc = 0
					,Estimated_Sales_Tax_Amount = 0
					,Payment_Terms = null
					,Available_Quantity = 0
					,Measurement_Type = istm.Measurement_Type
					,Expenditure_Type_ID =0
					,Expenditure_Type_Name = null
					,PHF_Available_Quantity = 0
					,BudgetHead_Name = null
					,Employee_ID = 0
					,Total_Price=0
					,Net_Total_Price = 0
					,Tag_Number = null
					,Capex_Ref_No = null
					,PervItemID = 0
					,PervItemName = null
					,DOP = null
					,PervItemUnitPrice = 0
					,Book_Value = 0
					,Serial_No = 0
					,Unit_Price    = ISNULL(scid.Unit_Price,1)
				--	,Expense_Budget_ID = 0
					,Category_Name = scmm.Category_Name
					,Administrative_Material_Requisition_ID = 0
					,SNO = 0
					,CheckedValue = @CheckedValue
					,scmm.Category_ID
					,ebm.Expense_Budget_ID
					,edd.Description as BudgetHead
					,''as BudgetedStatus 
					,0 as budgetedValueBefore
					,0 as ItemTotalPrice
					,0 as budgetedValueAfter
					,0 AS Stock
					--,(SELECT dbo.GET_ITEM_OB_PR_QUANTITY(scid.Item_ID, GETDATE())) AS Stock
					,'' AS Fix_Asset_Code					
				  FROM SETUP_CATALOG_MASTER scm
				   INNER JOIN SETUP_CATALOG_ITEM_DETAIL scid   ON scm.Catalog_ID   = scid.Catalog_ID AND scid.ItemIsActive = 1
				   INNER JOIN Inventory_setup_Item_master istm ON istm.Item_ID     = scid.Item_ID
				   INNER JOIN setup_supplier_master ssm        ON ssm.Supplier_ID  = scm.Supplier_ID
				   INNER JOIN SETUP_CATEGORY_MASTER scmm       ON scmm.Category_ID = istm.Category_ID
				   INNER JOIN SETUP_EXPENDITURE_TYPE see       ON see.Expenditure_Type_ID = istm.Expenditure_Type_ID
				   INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING sbm ON sbm.Catalogue_ID = scm.Catalog_ID AND sbm.Branch_ID = @p_branch_ID AND GETDATE() BETWEEN scm.Effective_Date  AND  scm.Validity_Date
				   LEFT JOIN EXPENSE_BUDGET_MASTER ebm         ON ebm.Category_ID  = scmm.Category_ID AND ebm.Is_Active = 1 AND ebm.Department_ID = @p_Department_ID AND ebm.Branch_ID = @p_branch_ID AND ebm.Approved1_By_ID IS NOT NULL AND ebm.Approved1_Date IS NOT NULL AND GetDate() Between ebm.Start_Date AND ebm.End_Date
				   LEFT JOIN EXPENSE_BUDGET_DETAIL edd         ON edd.Expense_Budget_ID  = ebm.Expense_Budget_ID
				   LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID ON AMRID.Item_ID = istm.Item_ID AND AMRID.Administrative_Material_Requisition_ID = @p_AMRID
				   LEFT JOIN SETUP_ITEM_STOCK_LEVEL_MASTER SLM ON SLM.Item_ID = scid.Item_ID AND SLM.Property_ID = @p_branch_ID
				  WHERE 1=1
				  AND scm.Is_Active= 1
				  AND scid.Item_ID IN (SELECT iItemID FROM @ItemsList)
				  ORDER BY istm.Name

				  
              END

		ELSE
		  BEGIN

		  WITH GetUnit_PricebyMax_Item AS ( 
		  
												SELECT MAX(orid.po_Item_Detail_ID) as po_Item_Detail_ID,inst.Item_ID
												FROM PURCHASE_ORDER_ITEM_DETAIL orid
												INNER JOIN PURCHASE_ORDER_MASTER pom ON orid.Purchase_Order_ID = pom.Purchase_Order_ID
												INNER JOIN INVENTORY_setup_item_master inst ON inst.Item_ID = orid.Item_ID
												WHERE  1=1
												AND Branch_ID = @p_branch_ID
												GROUP BY  inst.Item_ID
										),

			GetlastUnitPriceAndSupplierName AS (	
			
													SELECT 
													Unit_price
												,	poid.Item_ID
													FROM  PURCHASE_ORDER_ITEM_DETAIL poid
													INNER JOIN PURCHASE_ORDER_MASTER pom		ON poid.Purchase_Order_ID		=		pom.Purchase_Order_ID
													INNER JOIN GetUnit_PricebyMax_Item sss		ON poid.po_Item_Detail_ID		=		sss.po_Item_Detail_ID
													WHERE 1=1
													AND POM.Branch_ID = @p_branch_ID

												)


		  		SELECT
					  
						 AMR_Item_Detail_ID = 0
						,Item_ID       = scm.Item_ID
						,Item_Name     = scm.Name--.Description
						,Item_Description     = scm.Description
						,ItemType        = see.Expenditure_Type_ID
						,Expenditure_Type_Name  = see.Expenditure_Type_Name
						,Quantity        = ISNULL(ISNULL(AMRID.Quantity,0),ISNULL(SLM.Reorder_Level,0))
						,Purpose_ID   = 0
						,Purpose_Name = null
						,Department_Detail_ID = 0
						,Dept_Name = null
						,User_ID = 0
						,User_Name = null
						,OrderForDetail = null
						,Payment_Mode_ID  =0
						,Payment_Mode_Name = null
						,Supplier_ID = ''
						,Supplier_Name = ''
						,Effective_Date = ''
						,Validity_Date = ''
						,Catalog_ID = ''
						,Catalog_Item_Detail_ID = ''
						,Estimated_Unit_Price =0
						,Estimated_Sales_Tax_Perc = 0
						,Estimated_Sales_Tax_Amount = 0
						,Payment_Terms = null
						,Available_Quantity = 0
						,Measurement_Type = scm.Measurement_Type
						,Expenditure_Type_ID =0
						,Expenditure_Type_Name = null
						,PHF_Available_Quantity = 0
						,BudgetHead_Name = null
						,Employee_ID = 0
						,Total_Price=0
						,Net_Total_Price = 0
						,Tag_Number = null
						,Capex_Ref_No = null
						,PervItemID = 0
						,PervItemName = null
						,DOP = null
						,PervItemUnitPrice = 0
						,Book_Value = 0
						,Serial_No = 0
						,Unit_Price    = ISNULL(poid.Unit_Price, 1)
						--,Expense_Budget_ID = 0
						,Category_Name = scmm.Category_Name
						,Administrative_Material_Requisition_ID = 0
						,SNO = 0
						,@CheckedValue AS CheckedValue 
						,scmm.Category_ID
						,ebm.Expense_Budget_ID
					    ,edd.Description as BudgetHead
						,''as BudgetedStatus 
						,0 as budgetedValueBefore
						,0 as ItemTotalPrice
						,0 as budgetedValueAfter
						,0 AS Stock
						--,(SELECT dbo.GET_ITEM_OB_PR_QUANTITY(poid.Item_ID, GETDATE())) AS Stock
						,'' AS Fix_Asset_Code
						FROM Inventory_setup_Item_master scm
						LEFT JOIN GetlastUnitPriceAndSupplierName poid			ON		poid.Item_ID				=	scm.Item_ID
						LEFT JOIN SETUP_CATEGORY_MASTER scmm					ON		scmm.Category_ID			=	scm.Category_ID
						LEFT JOIN SETUP_EXPENDITURE_TYPE see					ON		see.Expenditure_Type_ID		=	scm.Expenditure_Type_ID
						LEFT JOIN EXPENSE_BUDGET_MASTER ebm						ON		ebm.Category_ID				=	scmm.Category_ID AND ebm.Is_Active = 1 AND ebm.Department_ID = @p_Department_ID AND ebm.Branch_ID = @p_branch_ID AND Approved1_By_ID IS NOT NULL AND Approved1_Date IS NOT NULL AND GetDate() Between ebm.Start_Date AND ebm.End_Date
						LEFT JOIN EXPENSE_BUDGET_DETAIL edd						ON		edd.Expense_Budget_ID		=	ebm.Expense_Budget_ID
						LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID ON AMRID.Item_ID = scm.Item_ID AND AMRID.Administrative_Material_Requisition_ID = @p_AMRID
						LEFT JOIN SETUP_ITEM_STOCK_LEVEL_MASTER SLM ON SLM.Item_ID = poid.Item_ID AND SLM.Property_ID = @p_branch_ID
						WHERE 1=1
				  
						AND scm.Item_ID IN (SELECT iItemID FROM @ItemsList)
						ORDER BY scm.Name

					  --SELECT dbo.GET_ITEM_OB_PR_QUANTITY((SELECT iItemID FROM @ItemsList), GETDATE())
		  END

END --1