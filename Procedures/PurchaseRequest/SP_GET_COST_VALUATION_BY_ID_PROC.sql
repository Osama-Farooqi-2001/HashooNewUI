IF OBJECTPROPERTY(object_id('SP_GET_COST_VALUATION_BY_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_COST_VALUATION_BY_ID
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

CREATE PROCEDURE [dbo].[SP_GET_COST_VALUATION_BY_ID](

   @AdministrativeMaterialRequestID INT
  ,@Req_Dep_ID                      INT
  ,@p_Branch_ID                     INT

)
 
AS
	BEGIN --1
	
	DECLARE @CancelledPR as int


	SELECT @CancelledPR = Status_ID
	FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER
	WHERE Administrative_Material_Requisition_ID = @AdministrativeMaterialRequestID
	IF @CancelledPR <> 3
	BEGIN

; WITH GetTotalPricebyItems AS 
			(
			
					    SELECT 
							ISNULL(SUM(amrid.Quantity * amrid.Estimated_Unit_Price),0) AS TotalValue
						,	ivm.Item_ID
						,	amrm.Administrative_Material_Requisition_ID
						,	ivm.Category_ID
						,   amrm.Request_For_Department_ID
						,   amrm.Is_Budgeted
						,   amrid.Expense_Budget_ID
						,   amrid.AMR_Item_Detail_ID
						,	ISNULL(amrid.Supplier_ID,'') AS Supplier_ID
						,	ISNULL(ssm.Supplier_Name,'') AS Supplier_Name
						--,	CASE WHEN (amrid.Effective_Date  = '' OR amrid.Effective_Date IS NULL) THEN '' ELSE amrid.Effective_Date END AS EFfective_Date
						--,	CASE WHEN (amrid.Validity_Date = '' OR amrid.Validity_Date IS NULL) THEN '' ELSE amrid.Validity_Date END AS Validity_Date
						,	amrid.Validity_Date
						,	amrid.Effective_Date
						,	amrid.Catalog_ID
						,	amrid.Catalog_Item_Detail_ID
						,   see.Expenditure_Type_Name as ItemType
						,   see.Expenditure_Type_Name
						,   Cast(amrid.Item_Description as nvarchar(Max)) as Item_Description
						,   amrid.Quantity 
						,   amrid.Estimated_Unit_Price as Unit_Price  
						,	amrm.Total_Price
						,	ISNULL(amrid.Fix_Asset_Code ,'') As Fix_Asset_Code
						
						FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER amrm
						INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL amrid ON amrm.Administrative_Material_Requisition_ID = amrid.Administrative_Material_Requisition_ID
						LEFT JOIN setup_supplier_master SSM ON SSM.Supplier_ID = AMRID.Supplier_ID
						INNER JOIN INVENTORY_setup_item_master ivm ON ivm.Item_ID = amrid.Item_ID
						INNER JOIN SETUP_EXPENDITURE_TYPE see ON see.Expenditure_Type_ID = ivm.Expenditure_Type_ID
						LEFT JOIN EXPENSE_BUDGET_MASTER edm ON edm.Category_ID  =	ivm.Category_ID AND edm.Expense_Budget_ID = amrid.Expense_Budget_ID AND edm.Department_ID = @Req_Dep_ID AND edm.Branch_ID = @p_branch_ID AND edm.Approved1_By_ID IS NOT NULL AND edm.Approved1_Date IS NOT NULL AND GetDate() Between edm.Start_Date AND edm.End_Date
						WHERE 1=1
							AND amrm.Administrative_Material_Requisition_ID = @AdministrativeMaterialRequestID
							AND amrm.Request_For_Department_ID = @Req_Dep_ID
							AND amrm.BranchID				   = @p_Branch_ID
							AND amrm.Status_ID <> 3
							AND amrm.Prepared_Date <= Getdate()
						GROUP BY 
							ivm.Item_ID
						,	amrm.Administrative_Material_Requisition_ID
						,	ivm.Category_ID
						,   amrm.Request_For_Department_ID
						,   amrm.Is_Budgeted
						,   amrid.Expense_Budget_ID
						,   amrid.AMR_Item_Detail_ID
						,   see.Expenditure_Type_Name
						,   Cast(amrid.Item_Description as nvarchar(Max))
						,   amrid.Quantity 
						,   amrid.Estimated_Unit_Price
						,   amrm.Total_Price 
						,	amrid.Fix_Asset_Code
						,	amrid.Supplier_ID
						,	Supplier_Name
						,	amrid.Effective_Date
						,	amrid.Validity_Date
						,	amrid.Catalog_ID
						,	amrid.Catalog_Item_Detail_ID
			)

			
			 SELECT		ROW_NUMBER()			OVER(ORDER BY cscm.Category_Name ASC) AS SNO,
						BudgetHead			=	ebd.Description
				   ,	Item_ID				=	a.Item_ID
				   ,	Category_Name		=	cscm.Category_Name
				   ,	budgetedValueBefore =	a.TotalValue + ebd.Amount - (SELECT SUM(r2.TotalValue) FROM GetTotalPricebyItems r2 WHERE r2.Item_ID <= ivm.Item_ID AND r2.Category_ID =ivm.Category_ID ) --- (ild.Quantity * ild.Unit_Price)
				   --,	budgetedValueBefore =	(SELECT SUM(r2.TotalValue) FROM GetTotalPricebyItems r2 WHERE r2.Item_ID <= ivm.Item_ID AND r2.Category_ID =ivm.Category_ID )
				   ,	ItemTotalPrice		=	a.TotalValue
				   ,	budgetedValueAfter  =	ebd.Amount - (SELECT SUM(r2.TotalValue) FROM GetTotalPricebyItems r2 WHERE r2.Item_ID <= ivm.Item_ID AND r2.Category_ID =ivm.Category_ID) -- SUM(stp.TotalValue) OVER (ORDER BY i.iItemID  ROWS UNBOUNDED PRECEDING) 					  
				   ,	BudgetedStatus		=	CASE WHEN  Is_Budgeted = 0
												THEN 'Non-Budgeted'
												ELSE 'Budgeted'
												END
					   
				   ,	cscm.Category_ID
				   ,	edm.Transaction_ID
				   ,    ivm.Name as Item_Name
				   ,    AMR_Item_Detail_ID
				   ,    a.ItemType
				   ,    Expenditure_Type_Name
				   ,    Item_Description
				   ,    Quantity
				   ,    Unit_Price
				   ,    ivm.Measurement_Type
				   ,    a.Expense_Budget_ID
				   ,    Total_Price
				   ,	a.Fix_Asset_Code
				   ,	ISNULL(a.Supplier_ID, '') AS Supplier_ID
				   ,	ISNULL(a.Supplier_Name,'') AS Supplier_Name
				   --,	CASE WHEN (a.Effective_Date  = '' OR a.Effective_Date IS NULL) THEN '' ELSE a.Effective_Date END AS EFfective_Date
				   --,	CASE WHEN (a.Validity_Date = '' OR a.Validity_Date IS NULL) THEN '' ELSE a.Validity_Date END AS Validity_Date
				   ,	a.Validity_Date
				   ,	a.Effective_Date
				   ,	a.Catalog_ID
				   ,	a.Catalog_Item_Detail_ID
			FROM GetTotalPricebyItems a
			INNER JOIN INVENTORY_setup_item_master ivm ON ivm.Item_ID		=		a.Item_ID
			INNER JOIN SETUP_CATEGORY_MASTER cscm ON cscm.Category_ID		=		ivm.Category_ID
			INNER JOIN EXPENSE_BUDGET_MASTER edm ON edm.Category_ID			=		ivm.Category_ID AND edm.Department_ID = @Req_Dep_ID AND edm.Branch_ID = @p_branch_ID AND Approved1_By_ID IS NOT NULL AND Approved1_Date IS NOT NULL AND GetDate() Between edm.Start_Date AND edm.End_Date
			INNER JOIN EXPENSE_BUDGET_DETAIL ebd ON ebd.Expense_Budget_ID	=		edm.Expense_Budget_ID
			WHERE 1=1
			AND a.Administrative_Material_Requisition_ID					=		@AdministrativeMaterialRequestID
			ORDER BY ivm.Name
			 END
			 
			 ELSE
			  
			  BEGIN
; WITH GetTotalPricebyItems AS 
			(
			
					    SELECT 
							ISNULL(SUM(amrid.Quantity * amrid.Estimated_Unit_Price),0) AS TotalValue
						,	ivm.Item_ID
						,	amrm.Administrative_Material_Requisition_ID
						,	ivm.Category_ID
						,   amrm.Request_For_Department_ID
						,   amrm.Is_Budgeted
						,   amrid.Expense_Budget_ID
						,   amrid.AMR_Item_Detail_ID
						,   see.Expenditure_Type_Name as ItemType
						,   see.Expenditure_Type_Name
						,   Cast(amrid.Item_Description as nvarchar(Max)) as Item_Description
						,   amrid.Quantity 
						,   amrid.Estimated_Unit_Price as Unit_Price  
						,	amrm.Total_Price
						,	ISNULL(amrid.Fix_Asset_Code ,'') As Fix_Asset_Code
						,	ISNULL(amrid.Supplier_ID,'') AS Supplier_ID
						,	ISNULL(ssm.Supplier_Name,'') AS Supplier_Name
						--,	CASE WHEN (amrid.Effective_Date  = '' OR amrid.Effective_Date IS NULL) THEN '' ELSE amrid.Effective_Date END AS EFfective_Date
						--,	CASE WHEN (amrid.Validity_Date = '' OR amrid.Validity_Date IS NULL) THEN '' ELSE amrid.Validity_Date END AS Validity_Date
						,	amrid.Validity_Date
						,	amrid.Effective_Date
						,	amrid.Catalog_ID
						,	amrid.Catalog_Item_Detail_ID
						FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER amrm
						INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL amrid ON amrm.Administrative_Material_Requisition_ID = amrid.Administrative_Material_Requisition_ID
						LEFT JOIN setup_supplier_master ssm on ssm.Supplier_ID = amrid.Supplier_ID
						INNER JOIN INVENTORY_setup_item_master ivm ON ivm.Item_ID = amrid.Item_ID
						INNER JOIN SETUP_EXPENDITURE_TYPE see ON see.Expenditure_Type_ID = ivm.Expenditure_Type_ID
						LEFT JOIN EXPENSE_BUDGET_MASTER edm ON edm.Category_ID  =	ivm.Category_ID AND edm.Expense_Budget_ID = amrid.Expense_Budget_ID AND edm.Department_ID = @Req_Dep_ID AND edm.Branch_ID = @p_branch_ID AND edm.Approved1_By_ID IS NOT NULL AND edm.Approved1_Date IS NOT NULL AND GetDate() Between edm.Start_Date AND edm.End_Date
						WHERE 1=1
							AND amrm.Administrative_Material_Requisition_ID = @AdministrativeMaterialRequestID
							AND amrm.Request_For_Department_ID = @Req_Dep_ID
							AND amrm.BranchID				   = @p_Branch_ID
					 
							AND amrm.Prepared_Date <= Getdate()
						GROUP BY 
							ivm.Item_ID
						,	amrm.Administrative_Material_Requisition_ID
						,	ivm.Category_ID
						,   amrm.Request_For_Department_ID
						,   amrm.Is_Budgeted
						,   amrid.Expense_Budget_ID
						,   amrid.AMR_Item_Detail_ID
						,   see.Expenditure_Type_Name
						,   Cast(amrid.Item_Description as nvarchar(Max))
						,   amrid.Quantity 
						,   amrid.Estimated_Unit_Price
						,   amrm.Total_Price
						,	amrid.Fix_Asset_Code
						,	amrid.Supplier_ID
						,	Supplier_Name
						,	amrid.Effective_Date
						,	amrid.Validity_Date
						,	amrid.Catalog_ID
						,	amrid.Catalog_Item_Detail_ID
			)

			
			 SELECT		ROW_NUMBER()			OVER(ORDER BY cscm.Category_Name ASC) AS SNO,
						BudgetHead			=	ebd.Description
				   ,	Item_ID				=	a.Item_ID
				   ,	Category_Name		=	cscm.Category_Name
				   ,	budgetedValueBefore =	a.TotalValue + ebd.Amount - (SELECT SUM(r2.TotalValue) FROM GetTotalPricebyItems r2 WHERE r2.Item_ID <= ivm.Item_ID AND r2.Category_ID =ivm.Category_ID ) --- (ild.Quantity * ild.Unit_Price)
				   --,	budgetedValueBefore =	(SELECT SUM(r2.TotalValue) FROM GetTotalPricebyItems r2 WHERE r2.Item_ID <= ivm.Item_ID AND r2.Category_ID =ivm.Category_ID )
				   ,	ItemTotalPrice		=	a.TotalValue
				   ,	budgetedValueAfter  =	ebd.Amount - (SELECT SUM(r2.TotalValue) FROM GetTotalPricebyItems r2 WHERE r2.Item_ID <= ivm.Item_ID AND r2.Category_ID =ivm.Category_ID) -- SUM(stp.TotalValue) OVER (ORDER BY i.iItemID  ROWS UNBOUNDED PRECEDING) 					  
				   ,	BudgetedStatus		=	CASE WHEN  Is_Budgeted = 0
												THEN 'Non-Budgeted'
												ELSE 'Budgeted'
												END
					   
				   ,	cscm.Category_ID
				   ,	edm.Transaction_ID
				   ,    ivm.Name as Item_Name
				   ,    AMR_Item_Detail_ID
				   ,    a.ItemType
				   ,    Expenditure_Type_Name
				   ,    Item_Description
				   ,    Quantity
				   ,    Unit_Price
				   ,    ivm.Measurement_Type
				   ,    a.Expense_Budget_ID
				   ,    Total_Price
				   ,	a.Fix_Asset_Code
				   ,	ISNULL(a.Supplier_ID, '') AS Supplier_ID
				   ,	ISNULL(a.Supplier_Name,'') AS Supplier_Name
				   ,	CASE WHEN (a.Effective_Date  = '' OR a.Effective_Date IS NULL) THEN '' ELSE a.Effective_Date END AS EFfective_Date
				   ,	CASE WHEN (a.Validity_Date = '' OR a.Validity_Date IS NULL) THEN '' ELSE a.Validity_Date END AS Validity_Date
				   ,	a.Validity_Date
				   ,	a.Effective_Date
				   ,	a.Catalog_ID
				   ,	a.Catalog_Item_Detail_ID
			FROM GetTotalPricebyItems a
			INNER JOIN INVENTORY_setup_item_master ivm ON ivm.Item_ID		=		a.Item_ID
			INNER JOIN SETUP_CATEGORY_MASTER cscm ON cscm.Category_ID		=		ivm.Category_ID
			INNER JOIN EXPENSE_BUDGET_MASTER edm ON edm.Category_ID			=		ivm.Category_ID AND edm.Department_ID = @Req_Dep_ID AND edm.Branch_ID = @p_branch_ID AND Approved1_By_ID IS NOT NULL AND Approved1_Date IS NOT NULL AND GetDate() Between edm.Start_Date AND edm.End_Date
			INNER JOIN EXPENSE_BUDGET_DETAIL ebd ON ebd.Expense_Budget_ID	=		edm.Expense_Budget_ID
			WHERE 1=1
			AND a.Administrative_Material_Requisition_ID					=		@AdministrativeMaterialRequestID
			ORDER BY ivm.Name
			 END
   END --1