IF OBJECTPROPERTY(OBJECT_ID('SP_AMR_GET_ITEM_CATALOG_NONCATALOG_SEARCH_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_AMR_GET_ITEM_CATALOG_NONCATALOG_SEARCH_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Category On Search Item Data
AA = Azhar Ayub
ZA = Zuhair Ali
MO = Muhammad Owais

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       04-092018       ZA			  Created.                  
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_AMR_GET_ITEM_CATALOG_NONCATALOG_SEARCH_DATA] 
		@Is_Catalogue AS BIT
	,	@User_ID AS VARCHAR(40)
	,	@Category_Id AS INT
AS

DECLARE 
		@p_Branch_ID INT
,		@p_Department_ID INT


BEGIN

		
		SELECT @p_Branch_ID = Branch_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID
		SELECT @p_Department_ID = ECM.Department_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER EPM 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ECM ON ECM.Employee_ID = EPM.Employee_ID WHERE User_ID = @User_ID
	IF @Category_Id = 0 OR @Category_Id = ''
	BEGIN				
		IF @Is_Catalogue = 1
		BEGIN
				
				;WITH Data AS(

			     SELECT  DISTINCT
						  Item_ID       = istm.Item_ID
						 ,Item_Name     = istm.Name

				  FROM SETUP_CATALOG_MASTER scm
				   INNER JOIN SETUP_CATALOG_ITEM_DETAIL scid   ON scm.Catalog_ID   = scid.Catalog_ID AND scid.ItemIsActive= 1
				   --INNER JOIN @ItemsList il ON      il.iItemID = scid.Item_ID
				   INNER JOIN Inventory_setup_Item_master istm ON istm.Item_ID     = scid.Item_ID
				   INNER JOIN setup_supplier_master ssm        ON ssm.Supplier_ID  = scm.Supplier_ID
				   INNER JOIN SETUP_CATEGORY_MASTER scmm       ON scmm.Category_ID = istm.Category_ID
				   INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING sbm ON sbm.Catalogue_ID = scm.Catalog_ID AND sbm.Branch_ID = @p_Branch_ID AND GETDATE() BETWEEN scm.Effective_Date AND scm.Validity_Date  
				   INNER JOIN SETUP_EXPENDITURE_TYPE sett      ON sett.Expenditure_Type_ID = istm.Expenditure_Type_ID
				   LEFT JOIN EXPENSE_BUDGET_MASTER ebm        ON ebm.Category_ID  = scmm.Category_ID AND sbm.IsActive = 1 AND ebm.Department_ID = @p_Department_ID AND ebm.Branch_ID = @p_branch_ID AND ebm.Approved1_By_ID IS NOT NULL AND ebm.Approved1_Date IS NOT NULL AND GetDate() Between ebm.Start_Date AND ebm.End_Date
				  WHERE 1=1
				  AND istm.Is_Active = 1
				  AND scm.Is_Active = 1
				  and istm.Name <> ''
				  UNION ALL

				  SELECT  DISTINCT
						 
						  Item_ID       = istm.Item_ID
						 ,Item_Name     = istm.Name
				  FROM SETUP_CATALOG_MASTER scm
				   INNER JOIN SETUP_CATALOG_ITEM_DETAIL scid   ON scm.Catalog_ID   = scid.Catalog_ID AND scid.ItemIsActive= 1
				   INNER JOIN Inventory_setup_Item_master istm ON istm.Item_ID     = scid.Item_ID
				   INNER JOIN setup_supplier_master ssm        ON ssm.Supplier_ID  = scm.Supplier_ID
				   INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING sbm ON sbm.Catalogue_ID = scm.Catalog_ID AND sbm.Branch_ID = @p_Branch_ID AND GETDATE() BETWEEN scm.Effective_Date AND scm.Validity_Date  
				   INNER JOIN SETUP_CATEGORY_MASTER scmm       ON scmm.Category_ID = istm.Category_ID
				   INNER JOIN SETUP_EXPENDITURE_TYPE sett      ON sett.Expenditure_Type_ID = istm.Expenditure_Type_ID
				   LEFT  JOIN EXPENSE_BUDGET_MASTER ebm        ON ebm.Category_ID  = scmm.Category_ID AND sbm.IsActive = 1 AND ebm.Department_ID = @p_Department_ID AND ebm.Branch_ID = @p_branch_ID AND ebm.Approved1_By_ID IS NOT NULL AND ebm.Approved1_Date IS NOT NULL  AND GetDate() Between ebm.Start_Date AND ebm.End_Date
				  WHERE 1=1
				  AND istm.Is_Active = 1
				   AND scm.Is_Active = 1
				   and istm.Name <> ''
				)
				SELECT DISTINCT Item_ID, Item_Name FROM Data
				Order by  Item_Name
		END

		IF @Is_Catalogue = 0 
		BEGIN
				
				SELECT 
				Item_ID
			,	Name AS Item_Name
				FROM INVENTORY_setup_item_master
				WHERE Is_Active = 1
				AND Item_ID not in ( SELECT istm.Item_ID
										FROM SETUP_CATALOG_MASTER scm 
										INNER JOIN SETUP_CATALOG_ITEM_DETAIL scid   ON scm.Catalog_ID   = scid.Catalog_ID and GetDate() Between Effective_Date and Validity_Date AND scm.Is_Active = 1 AND scid.ItemIsActive= 1
										INNER JOIN Inventory_setup_Item_master istm ON istm.Item_ID     = scid.Item_ID
										INNER JOIN SETUP_CATEGORY_MASTER scmm       ON scmm.Category_ID = istm.Category_ID	
										INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING scbm ON scbm.Branch_ID = @p_branch_ID and scbm.Catalogue_ID = scm.Catalog_ID
										WHERE 1=1
										And scm.Is_Active =1
														and istm.Name <> ''								
									)
				ORDER BY Name
		END
	END

	ELSE IF @Category_Id <> 0 OR @Category_Id <> ''
	BEGIN
		IF @Is_Catalogue = 1
		BEGIN
				
				;WITH Data AS(

			     SELECT  DISTINCT
						  Item_ID       = istm.Item_ID
						 ,Item_Name     = istm.Name

				  FROM SETUP_CATALOG_MASTER scm
				   INNER JOIN SETUP_CATALOG_ITEM_DETAIL scid   ON scm.Catalog_ID   = scid.Catalog_ID AND scid.ItemIsActive= 1
				   --INNER JOIN @ItemsList il ON      il.iItemID = scid.Item_ID
				   INNER JOIN Inventory_setup_Item_master istm ON istm.Item_ID     = scid.Item_ID
				   INNER JOIN setup_supplier_master ssm        ON ssm.Supplier_ID  = scm.Supplier_ID
				   INNER JOIN SETUP_CATEGORY_MASTER scmm       ON scmm.Category_ID = istm.Category_ID
				   INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING sbm ON sbm.Catalogue_ID = scm.Catalog_ID AND sbm.Branch_ID = @p_Branch_ID AND GETDATE() BETWEEN scm.Effective_Date AND scm.Validity_Date  
				   INNER JOIN SETUP_EXPENDITURE_TYPE sett      ON sett.Expenditure_Type_ID = istm.Expenditure_Type_ID
				   LEFT JOIN EXPENSE_BUDGET_MASTER ebm        ON ebm.Category_ID  = scmm.Category_ID AND sbm.IsActive = 1 AND ebm.Department_ID = @p_Department_ID AND ebm.Branch_ID = @p_branch_ID AND ebm.Approved1_By_ID IS NOT NULL AND ebm.Approved1_Date IS NOT NULL AND GetDate() Between ebm.Start_Date AND ebm.End_Date
				  WHERE 1=1
				  AND istm.Is_Active = 1
				  AND scmm.Root_Category_ID = @Category_Id
				  AND scm.Is_Active = 1
				  and istm.Name <> ''
				  UNION ALL

				  SELECT  DISTINCT
						 
						  Item_ID       = istm.Item_ID
						 ,Item_Name     = istm.Name
				  FROM SETUP_CATALOG_MASTER scm
				   INNER JOIN SETUP_CATALOG_ITEM_DETAIL scid   ON scm.Catalog_ID   = scid.Catalog_ID AND scid.ItemIsActive= 1
				   INNER JOIN Inventory_setup_Item_master istm ON istm.Item_ID     = scid.Item_ID
				   INNER JOIN setup_supplier_master ssm        ON ssm.Supplier_ID  = scm.Supplier_ID
				   INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING sbm ON sbm.Catalogue_ID = scm.Catalog_ID AND sbm.Branch_ID = @p_Branch_ID AND GETDATE() BETWEEN scm.Effective_Date AND scm.Validity_Date  
				   INNER JOIN SETUP_CATEGORY_MASTER scmm       ON scmm.Category_ID = istm.Category_ID
				   INNER JOIN SETUP_EXPENDITURE_TYPE sett      ON sett.Expenditure_Type_ID = istm.Expenditure_Type_ID
				   LEFT  JOIN EXPENSE_BUDGET_MASTER ebm        ON ebm.Category_ID  = scmm.Category_ID AND sbm.IsActive = 1 AND ebm.Department_ID = @p_Department_ID AND ebm.Branch_ID = @p_branch_ID AND Approved1_By_ID IS NOT NULL AND ebm.Approved1_Date IS NOT NULL  AND GetDate() Between ebm.Start_Date AND ebm.End_Date
				  WHERE 1=1
				  AND istm.Is_Active = 1
				  AND scmm.Root_Category_ID = @Category_Id
				  AND scm.Is_Active = 1
				  and istm.Name <> ''
				)
				SELECT DISTINCT Item_ID, Item_Name FROM Data
				Order by  Item_Name
		END

		IF @Is_Catalogue = 0 
		BEGIN
				
				SELECT 
				Item_ID
			,	Name AS Item_Name
				FROM INVENTORY_setup_item_master ism
				INNER JOIN SETUP_CATEGORY_MASTER scmm  ON scmm.Category_ID = ism.Category_ID
				WHERE Is_Active = 1
				AND Item_ID not in ( SELECT istm.Item_ID
										FROM SETUP_CATALOG_MASTER scm 
										INNER JOIN SETUP_CATALOG_ITEM_DETAIL scid   ON scm.Catalog_ID   = scid.Catalog_ID and GetDate() Between Effective_Date and Validity_Date AND scm.Is_Active = 1  AND scid.ItemIsActive= 1
										INNER JOIN Inventory_setup_Item_master istm ON istm.Item_ID     = scid.Item_ID
										INNER JOIN SETUP_CATEGORY_MASTER scmm       ON scmm.Category_ID = istm.Category_ID	
										INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING scbm ON scbm.Branch_ID = @p_branch_ID and scbm.Catalogue_ID = scm.Catalog_ID
										WHERE 1=1
										And scm.Is_Active =1											
									)
				and ism.Name <> ''
				AND scmm.Root_Category_ID = @Category_Id
				ORDER BY Name
		END
	END
END