IF OBJECTPROPERTY(OBJECT_ID('SP_GET_COST_VALUATION_VALUE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_COST_VALUATION_VALUE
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

CREATE PROCEDURE [dbo].[SP_GET_COST_VALUATION_VALUE]
(
    @ItemDetails			ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL READONLY
   ,@p_Budgtedornonbudgetd	Nvarchar(Max)
   ,@p_Department_ID        int
   ,@p_branch_ID            int
)
 
AS
  BEGIN --1
             DECLARE @CheckedValueBudNNonBud int			 
             
			  DECLARE @GetAllDatabudgetedNNonbudgted Table
				(
					  Row_No                    int
					 ,BudgetHead                Nvarchar(255)
					 ,Item_ID                   Nvarchar(255)
					 ,Category_Name             Nvarchar(255)
					 ,budgetedValueBefore       DECIMAL(18,2)
					 ,ItemTotalPrice            DECIMAL(18,2)
					 ,budgetedValueAfter        DECIMAL(18,2)
					 ,BudgetedStatus            Nvarchar(255)
					 ,Category_ID               int
					 ,Transaction_ID            Nvarchar(255)
					 ,Is_BudgetedStatus         bit
					 ,Item_Name                 Nvarchar(255)
					 ,ExpenTypeID               int
					 ,ItemType                  Nvarchar(100)
					 ,Quantity                  int
					 ,Unit_Price                Decimal(18,2)
					 ,Expense_Budget_ID         int
					 ,Item_Description          Nvarchar(Max)
					 ,Fix_Asset_Code			nvarchar(max)
					 ,Supplier_Name				nvarchar(max)
					 ,Effective_Date			nvarchar(max)
					 ,Validity_Date				nvarchar(max)
					 ,Catalog_ID				INT
					 ,Catalog_Item_Detail_ID	INT
					 ,Supplier_ID				nvarchar(max)
				)

				DECLARE @GetTotalPricebyItems Table
				(
						 iSNo                   INT IDENTITY(1,1)
					,    iTotalValue            Decimal(18,2)
					,    iItemID                Nvarchar(max)
					,    iCategory_ID           int
					,    iExpense_Budget_ID     int
					,    iQuantity              int
					,    iUnitPrice             Decimal(18,2)
					,    iItemDesc              Nvarchar(mAX)
					,	 iSupplier_Name			NVARCHAR(MAX)
					,	 iEffective_Date		NVARCHAR(MAX)
					,	 iValidity_Date			NVARCHAR(MAX)
					,	 iCatalog_ID			INT
					,	 iCatalog_Item_Detail_ID INT
					,	 iSupplier_ID			NVARCHAR(MAX)
				)				
           
				INSERT INTO @GetTotalPricebyItems
				(
										 iTotalValue            
									,    iItemID                
									,    iCategory_ID            
									,    iExpense_Budget_ID      
									,    iQuantity               
									,    iUnitPrice             
									,    iItemDesc     
									,	 iSupplier_Name
									,	 iEffective_Date
									,	 iValidity_Date
									,	 iCatalog_ID
									,	 iCatalog_Item_Detail_ID
									,	 iSupplier_ID
				 )

				 SELECT SUM(d.Quantity * d.Estimated_Unit_Price) AS TotalValue
			                                       ,d.Item_ID 
												   ,d.Category_ID
												   ,d.Expense_Budget_ID
												   ,d.Quantity
												   ,d.Estimated_Unit_Price
												   ,CAST(d.Item_Description AS NVARCHAR(MAX))
												   ,d.Supplier_Name
												   ,CASE WHEN d.Effective_Date = '1900-01-01 00:00:00.000' THEN NULL ELSE d.Effective_Date END AS Effective_Date
												   ,CASE WHEN d.Validity_Date = '1900-01-01 00:00:00.000' THEN NULL ELSE d.Validity_Date END AS Validity_Date
												   ,d.Catalog_ID
												   ,d.Catalog_Item_Detail_ID
												   ,d.Supplier_ID
				 from @ItemDetails d
				 INNER JOIN INVENTORY_setup_item_master isim ON isim.Item_ID = d.Item_ID
				 LEFT JOIN EXPENSE_BUDGET_MASTER edm ON edm.Category_ID = d.Category_ID  AND edm.Department_ID = @p_Department_ID AND edm.Branch_ID = @p_branch_ID AND Approved1_By_ID IS NOT NULL AND Approved1_Date IS NOT NULL AND GetDate() Between edm.Start_Date AND edm.End_Date AND edm.Is_Active = 1
				 LEFT JOIN EXPENSE_BUDGET_DETAIL ebd ON ebd.Expense_Budget_ID = d.Expense_Budget_ID
				 Group by  d.Item_ID ,d.Category_ID,d.Expense_Budget_ID,d.Quantity,d.Estimated_Unit_Price, d.Supplier_Name, d.Effective_Date, d.Validity_Date, d.Supplier_ID,CAST(d.Item_Description AS NVARCHAR(MAX)), d.Catalog_ID, d.Catalog_Item_Detail_ID

                      
      ; WITH DeductPreviousValueAsPerCategory AS (	Select amrd.Category_ID,amrd.Expense_Budget_ID,ISNULL(SUM(amrd.Quantity * amrd.Estimated_Unit_Price),0) as TotalPreviousValue --- Get previous Value
			                                          FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER amrm
			                                         INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL amrd ON amrm.Administrative_Material_Requisition_ID = amrd.Administrative_Material_Requisition_ID
													 INNER JOIN INVENTORY_setup_item_master isim ON isim.Item_ID = amrd.Item_ID
											         LEFT JOIN EXPENSE_BUDGET_MASTER edm ON edm.Category_ID = isim.Category_ID AND amrd.Expense_Budget_ID = edm.Expense_Budget_ID   AND edm.Approved1_By_ID IS NOT NULL AND edm.Approved1_Date IS NOT NULL AND GetDate() Between edm.Start_Date AND edm.End_Date AND edm.Is_Active = 1
											         LEFT JOIN EXPENSE_BUDGET_DETAIL ebd ON ebd.Expense_Budget_ID = edm.Expense_Budget_ID
													 WHERE 1=1
													 AND Status_ID <> 3
													 AND amrm.Request_For_Department_ID = @p_Department_ID
													 AND amrm.BranchID = @p_Branch_ID
													 AND amrm.Prepared_Date Between edm.Start_Date AND edm.End_Date
													 GROUP BY amrd.Category_ID ,amrd.Expense_Budget_ID)      

				INSERT INTO @GetAllDatabudgetedNNonbudgted(
					  Row_No
					 ,BudgetHead
					 ,Item_ID
					 ,Category_Name
					 ,budgetedValueBefore
					 ,ItemTotalPrice
					 ,budgetedValueAfter
					 ,BudgetedStatus
					 ,Category_ID
					 ,Transaction_ID
					 ,Is_BudgetedStatus
					 ,Item_Name
					 ,ExpenTypeID
					 ,ItemType
					 ,Quantity
					 ,Unit_Price
					 ,Expense_Budget_ID
					 ,Item_Description
					 ,Fix_Asset_Code
					 ,Supplier_Name
					 ,Effective_Date
					 ,Validity_Date
					 ,Catalog_ID
					 ,Catalog_Item_Detail_ID
					 ,Supplier_ID
					 )


				SELECT   DISTINCT
							ROW_NUMBER() OVER(ORDER BY ivm.Name ASC) AS Row_No
						   ,BudgetHead				= ebd.Description
						   ,Item_ID					= q.Item_ID
						   ,Category_Name			= cscm.Category_Name
						   ,budgetedValueBefore		= ((stp.iTotalValue + ebd.Amount - ( SELECT SUM(r2.iTotalValue) FROM @GetTotalPricebyItems r2 WHERE r2.iItemID <= q.Item_ID AND r2.iCategory_ID = q.Category_ID))) - ISNULL(dpc.TotalPreviousValue,0)   
						   ,ItemTotalPrice			= stp.iTotalValue
						   ,budgetedValueAfter		= (ebd.Amount - (SELECT SUM(r2.iTotalValue) FROM @GetTotalPricebyItems r2 WHERE r2.iItemID <= q.Item_ID AND r2.iCategory_ID = q.Category_ID))  - ISNULL(dpc.TotalPreviousValue,0)   
						   ,BudgetedStatus			= CASE WHEN (ebd.Amount - (SELECT SUM(r2.iTotalValue) FROM @GetTotalPricebyItems r2 WHERE r2.iItemID <= q.Item_ID AND r2.iCategory_ID = q.Category_ID))  - ISNULL(dpc.TotalPreviousValue,0) < 0
															THEN 'Non-Budgeted'
															ELSE 'Budgeted'
													  END
						   ,cscm.Category_ID
						   ,edm.Transaction_ID
						   ,Is_BudgetedStatus		= CASE WHEN (ebd.Amount - (SELECT SUM(r2.iTotalValue) FROM @GetTotalPricebyItems r2 WHERE r2.iItemID <= q.Item_ID AND r2.iCategory_ID = q.Category_ID))  - ISNULL(dpc.TotalPreviousValue,0)  < 0
															THEN 0
															ELSE 1
													  END
					       ,Item_Name               = ivm.Name
						   ,ExpenTypeID             = sett.Expenditure_Type_ID
						   ,ItemType                = sett.Expenditure_Type_Name
						   ,Quantity                = stp.iQuantity
						   ,Unit_Price              = stp.iUnitPrice 
						   ,q.Expense_Budget_ID
						   ,stp.iItemDesc
						   --,null
						   ,q.Fix_Asset_Code
						   ,q.Supplier_Name
							,CASE WHEN q.Effective_Date = '1900-01-01 00:00:00.000' THEN NULL ELSE q.Effective_Date END AS Effective_Date
							,CASE WHEN q.Validity_Date = '1900-01-01 00:00:00.000' THEN NULL ELSE q.Validity_Date END AS Validity_Date
							,q.Catalog_ID
							,q.Catalog_Item_Detail_ID
						   ,q.Supplier_ID
		 		FROM @ItemDetails q 
					
					LEFT JOIN INVENTORY_setup_item_master ivm ON ivm.Item_ID = q.Item_ID
					LEFT JOIN SETUP_CATEGORY_MASTER  cscm ON cscm.Category_ID = ivm.Category_ID
					LEFT JOIN SETUP_EXPENDITURE_TYPE sett ON sett.Expenditure_Type_ID  = ivm.Expenditure_Type_ID
					LEFT JOIN @GetTotalPricebyItems stp ON stp.iItemID = q.Item_ID
					LEFT JOIN DeductPreviousValueAsPerCategory dpc ON dpc.Category_ID = cscm.Category_ID
					LEFT JOIN EXPENSE_BUDGET_MASTER edm ON edm.Category_ID = q.Category_ID AND edm.Expense_Budget_ID = stp.iExpense_Budget_ID  AND edm.Department_ID = @p_Department_ID AND edm.Branch_ID = @p_branch_ID AND Approved1_By_ID IS NOT NULL AND Approved1_Date IS NOT NULL AND GetDate() Between edm.Start_Date AND edm.End_Date AND edm.Is_Active = 1
					LEFT JOIN EXPENSE_BUDGET_DETAIL ebd ON ebd.Expense_Budget_ID = q.Expense_Budget_ID
				WHERE 1=1
				 
				 
			IF EXISTS (SELECT 1
			            FROM @GetAllDatabudgetedNNonbudgted
					   WHERE 1=1
					   AND BudgetedStatus NOT IN (SELECT BudgetedStatus FROM @GetAllDatabudgetedNNonbudgted WHERE 1=1 AND BudgetedStatus = @p_Budgtedornonbudgetd ) 
					   )
					   BEGIN
					    SET @CheckedValueBudNNonBud = 1
					   END

					   ELSE 

					   BEGIN
					   SET @CheckedValueBudNNonBud = 0
					   END

               
			   SELECT Row_No as SNO
			   ,      BudgetHead
			   ,      ss.Item_ID
			   ,      Category_Name
			   ,      budgetedValueBefore
			   ,      ItemTotalPrice
			   ,      BudgetedStatus
			   ,      ss.Category_ID
			   ,      Transaction_ID
			   ,      budgetedValueAfter
			   ,      @CheckedValueBudNNonBud AS CheckValueBudNNonBud
			   ,      CASE WHEN BudgetedStatus = 'Budgeted' THEN 1 ELSE 0 END AS Is_BudgetedStatus
			   ,      Item_Name
			   ,      0 as AMR_Item_Detail_ID
			   ,      ExpenTypeID
			   ,      ItemType
			   ,      Item_Description as Item_Description
			   ,      Quantity
			   ,      Unit_Price
			   ,      isim.Measurement_Type as  Measurement_Type
			   ,      ItemType as Expenditure_Type_Name  
			   ,      Expense_Budget_ID
			   ,	  ss.Fix_Asset_Code
			   ,	  ss.Supplier_Name AS Supplier_Name
			   ,	  CASE WHEN ss.Effective_Date = '1900-01-01 00:00:00.000' THEN NULL ELSE ss.Effective_Date END AS Effective_Date
			   ,	  CASE WHEN ss.Validity_Date = '1900-01-01 00:00:00.000' THEN NULL ELSE ss.Validity_Date END AS Validity_Date
			   ,	  ss.Catalog_ID
			   ,	  ss.Catalog_Item_Detail_ID
			   ,	  ss.Supplier_ID AS Supplier_ID
					FROM @GetAllDatabudgetedNNonbudgted ss
					INNER JOIN INVENTORY_setup_item_master isim ON ss.Item_ID  = isim.Item_ID
			    
			   ORDER BY ss.Item_Name

  END --1