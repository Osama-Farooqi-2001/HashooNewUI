IF OBJECTPROPERTY(object_id('SP_GET_ITEM_BY_CATEGORY'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEM_BY_CATEGORY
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


CREATE PROCEDURE [dbo].[SP_GET_ITEM_BY_CATEGORY](
  @p_IsCatalog				bit
 ,@p_CategoryID				int -- 3rd level category
 ,@p_ItemIDs				Nvarchar(Max)
 ,@p_SecondLevelCategoryID	int -- 2nd Level Category
 ,@p_Department_ID			INT
 ,@p_branch_ID				INT
 ,@Form_Id					INT
 ,@Row_Index				INT
)
 
AS
  BEGIN --1
   DECLARE @SecondlevelCatName Nvarchar(Max)
,	@PageSize   int
,	@Count		int


	SELECT 
	@PageSize = Page_Size
	FROM SETUP_PAGING_MASTER
	WHERE 
	1 = 1
	AND Form_Id = @Form_Id

   IF @p_ItemIDs = '' 
   BEGIN
   SET @p_ItemIDs = null
   END
   IF @p_IsCatalog = 1

        
	IF @p_CategoryID = 0
		BEGIN
		 Set @p_CategoryID = -1
		END
		SELECT @SecondlevelCatName = s.Category_Name
		FROM SETUP_CATEGORY_MASTER  s
		WHERE 1=1
		AND Category_ID = @p_CategoryID

	 
   DECLARE @ItemsList Table
				(
						 iSNo               int IDENTITY(1,1)
					,    iItemID            Nvarchar(250)
				)

	IF @p_ItemIDs IS NOT NULL AND @p_IsCatalog = 1
	 BEGIN
				BEGIN

			         INSERT INTO @ItemsList
                         (
                            iItemID
                         )
                        SELECT string 
                            FROM Value_Split(@p_ItemIDs, ',')
                        WHERE LEN (STRING) > 0
                            OPTION (MAXRECURSION 0)    

			     END


				 BEGIN
				;WITH Data AS(
						 SELECT 
						  SNO			= ROW_NUMBER() OVER (ORDER BY istm.Name)
						 ,Item_ID       = scid.Item_ID
						 ,Item_Name     = istm.Name
						 ,Description   = scid.Description
						 ,Supplier_Name = ssm.Supplier_Name
						 ,Unit_Price    = ISNULL(scid.Unit_Price,1)
						 ,StatusID      = 0
						 ,ExpenseType   = sett.Expenditure_Type_Name
						 ,Thirdlevel    = @SecondlevelCatName 
						 ,Expense_Budget_ID = ebm.Expense_Budget_ID
						 ,Supplier_ID		= ssm.Supplier_ID
						 ,Catalog_ID		= scm.Catalog_ID
						 ,Catalog_Item_Detail_ID = scid.Catalog_Item_Detail_ID
						 
				  FROM SETUP_CATALOG_MASTER scm
				  INNER JOIN SETUP_CATALOG_ITEM_DETAIL scid   ON scm.Catalog_ID   = scid.Catalog_ID AND scid.itemisactive = 1
				  INNER JOIN Inventory_setup_Item_master istm ON istm.Item_ID     = scid.Item_ID
				  INNER JOIN setup_supplier_master ssm        ON ssm.Supplier_ID  = scm.Supplier_ID
				  INNER JOIN SETUP_CATEGORY_MASTER scmm       ON scmm.Category_ID = istm.Category_ID
				  INNER JOIN SETUP_EXPENDITURE_TYPE sett      ON sett.Expenditure_Type_ID = istm.Expenditure_Type_ID
				  INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING sbm ON sbm.Catalogue_ID = scm.Catalog_ID AND sbm.Branch_ID = @p_branch_ID AND GETDATE() BETWEEN scm.Effective_Date AND scm.Validity_Date  
				  LEFT JOIN EXPENSE_BUDGET_MASTER ebm        ON ebm.Category_ID  = scmm.Category_ID AND ebm.Is_Active = 1 AND ebm.Department_ID = @p_Department_ID AND ebm.Branch_ID = @p_branch_ID AND Approved1_By_ID IS NOT NULL AND Approved1_Date IS NOT NULL AND GetDate() Between ebm.Start_Date AND ebm.End_Date
				  WHERE 1=1
				  AND(@p_CategoryID = -1 OR scmm.Category_ID =  @p_CategoryID)
				  AND scid.Item_ID NOT IN (SELECT iItemID FROM @ItemsList )
				  AND scmm.Root_Category_ID = @p_SecondLevelCategoryID
				  AND istm.Is_Active = 1

				  UNION ALL

				   SELECT 
						  SNO			= ROW_NUMBER() OVER (ORDER BY istm.Name)
						 ,Item_ID       = scid.Item_ID
				         ,Item_Name     = istm.Name
						 ,Description   = scid.Description
						 ,Supplier_Name = ssm.Supplier_Name
						 ,Unit_Price    = ISNULL(scid.Unit_Price,1)
						 ,StatusID      = 1
						 ,ExpenseType   = sett.Expenditure_Type_Name 
						 ,Thirdlevel    = @SecondlevelCatName 
						 ,Expense_Budget_ID = ebm.Expense_Budget_ID
						 ,Supplier_ID		= ssm.Supplier_ID
						 ,Catalog_ID		= scm.Catalog_ID
						 ,Catalog_Item_Detail_ID = scid.Catalog_Item_Detail_ID
						  
				  FROM SETUP_CATALOG_MASTER scm
				   INNER JOIN SETUP_CATALOG_ITEM_DETAIL scid   ON scm.Catalog_ID   = scid.Catalog_ID  AND scid.itemisactive = 1
				   INNER JOIN Inventory_setup_Item_master istm ON istm.Item_ID     = scid.Item_ID
				   INNER JOIN setup_supplier_master ssm        ON ssm.Supplier_ID  = scm.Supplier_ID
				   INNER JOIN SETUP_CATEGORY_MASTER scmm       ON scmm.Category_ID = istm.Category_ID
				   INNER JOIN SETUP_EXPENDITURE_TYPE sett      ON sett.Expenditure_Type_ID = istm.Expenditure_Type_ID
				   INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING sbm ON sbm.Catalogue_ID = scm.Catalog_ID AND sbm.Branch_ID = @p_branch_ID AND GETDATE() BETWEEN scm.Effective_Date AND scm.Validity_Date  
				   LEFT JOIN EXPENSE_BUDGET_MASTER ebm        ON ebm.Category_ID  = scmm.Category_ID AND ebm.Is_Active = 1 AND ebm.Department_ID = @p_Department_ID AND ebm.Branch_ID = @p_branch_ID AND Approved1_By_ID IS NOT NULL AND Approved1_Date IS NOT NULL AND GetDate() Between ebm.Start_Date AND ebm.End_Date
				  WHERE 1=1
				  AND(@p_CategoryID = -1 OR scmm.Category_ID =  @p_CategoryID)
				  AND scid.Item_ID IN (SELECT iItemID FROM @ItemsList )
				  AND scmm.Root_Category_ID = @p_SecondLevelCategoryID
				  AND istm.Is_Active = 1
				  )

				SELECT * FROM Data
				WHERE 1=1
				AND SNO BETWEEN'' + CONVERT(Varchar,@Row_Index) + '' AND '' + CONVERT(Varchar,@Row_Index+@PageSize) + ''
				Order by Item_Name

				 END
				
				 SELECT COUNT(istm.Item_ID) AS 'Count'	
				 FROM SETUP_CATALOG_MASTER scm
				 INNER JOIN SETUP_CATALOG_ITEM_DETAIL scid   ON scm.Catalog_ID   = scid.Catalog_ID  AND scid.itemisactive = 1
				 INNER JOIN Inventory_setup_Item_master istm ON istm.Item_ID     = scid.Item_ID
				 INNER JOIN setup_supplier_master ssm        ON ssm.Supplier_ID  = scm.Supplier_ID
				 INNER JOIN SETUP_CATEGORY_MASTER scmm       ON scmm.Category_ID = istm.Category_ID
				 INNER JOIN SETUP_EXPENDITURE_TYPE sett      ON sett.Expenditure_Type_ID = istm.Expenditure_Type_ID
				 INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING sbm ON sbm.Catalogue_ID = scm.Catalog_ID AND sbm.Branch_ID = @p_branch_ID AND GETDATE() BETWEEN scm.Effective_Date AND scm.Validity_Date  
				 LEFT JOIN EXPENSE_BUDGET_MASTER ebm        ON ebm.Category_ID  = scmm.Category_ID AND ebm.Is_Active = 1 AND ebm.Department_ID = @p_Department_ID AND ebm.Branch_ID = @p_branch_ID AND Approved1_By_ID IS NOT NULL AND Approved1_Date IS NOT NULL AND GetDate() Between ebm.Start_Date AND ebm.End_Date
				 WHERE 1=1
				 AND(@p_CategoryID = -1 OR scmm.Category_ID =  @p_CategoryID)
				 AND scid.Item_ID IN (SELECT iItemID FROM @ItemsList )
				 AND scmm.Root_Category_ID = @p_SecondLevelCategoryID
				 AND istm.Is_Active = 1

				SELECT Page_Size
				FROM SETUP_PAGING_MASTER
				WHERE 1=1
				AND Form_Id = @Form_Id
      END
 ELSE IF @p_IsCatalog = 1 AND @p_ItemIDs IS NULL
	      BEGIN
		  ;WITH Data As (

		  SELECT 
				  SNO					=		ROW_NUMBER() OVER (ORDER BY istm.Name)
				 ,Item_ID				=		scid.Item_ID
		         ,Item_Name				=		istm.Name
			     ,Description			=		scid.Description
			     ,Supplier_Name			=		ssm.Supplier_Name
			     ,Unit_Price			=		ISNULL(scid.Unit_Price,1)
				 ,StatusID				=		0
				 ,ExpenseType			=		sett.Expenditure_Type_Name
				 ,Thirdlevel			=		@SecondlevelCatName 
				 ,Expense_Budget_ID		=		ebm.Expense_Budget_ID
				 ,Supplier_ID			=		ssm.Supplier_ID
				 ,Catalog_ID			=		scm.Catalog_ID
				 ,Catalog_Item_Detail_ID=		scid.Catalog_Item_Detail_ID
				 
		  FROM SETUP_CATALOG_MASTER scm
		   INNER JOIN SETUP_CATALOG_ITEM_DETAIL scid   ON scm.Catalog_ID   = scid.Catalog_ID  AND scid.itemisactive = 1
		   INNER JOIN Inventory_setup_Item_master istm ON istm.Item_ID     = scid.Item_ID
		   INNER JOIN setup_supplier_master ssm        ON ssm.Supplier_ID  = scm.Supplier_ID
		   INNER JOIN SETUP_CATEGORY_MASTER scmm       ON scmm.Category_ID = istm.Category_ID
		   INNER JOIN SETUP_EXPENDITURE_TYPE sett      ON sett.Expenditure_Type_ID = istm.Expenditure_Type_ID
		   INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING sbm ON sbm.Catalogue_ID = scm.Catalog_ID AND sbm.Branch_ID = @p_branch_ID AND GETDATE() BETWEEN scm.Effective_Date AND scm.Validity_Date  
		   LEFT JOIN EXPENSE_BUDGET_MASTER ebm        ON ebm.Category_ID  = scmm.Category_ID AND ebm.Is_Active = 1 AND ebm.Department_ID = @p_Department_ID AND ebm.Branch_ID = @p_branch_ID AND Approved1_By_ID IS NOT NULL AND Approved1_Date IS NOT NULL AND GetDate() Between ebm.Start_Date AND ebm.End_Date
		  WHERE 1=1
		 
		  AND scmm.Root_Category_ID = @p_SecondLevelCategoryID
		  AND(@p_CategoryID = -1 OR scmm.Category_ID =  @p_CategoryID)
		  AND istm.Is_Active = 1
		  )

		SELECT * FROM Data
		WHERE 1=1
		AND SNO BETWEEN'' + CONVERT(Varchar,@Row_Index) + '' AND '' + CONVERT(Varchar,@Row_Index+@PageSize) + ''
		Order by  Item_Name

		  SELECT COUNT(istm.Item_ID) AS 'Count'
		  FROM SETUP_CATALOG_MASTER scm
		   INNER JOIN SETUP_CATALOG_ITEM_DETAIL scid   ON scm.Catalog_ID   = scid.Catalog_ID  AND scid.itemisactive = 1
		   INNER JOIN Inventory_setup_Item_master istm ON istm.Item_ID     = scid.Item_ID
		   INNER JOIN setup_supplier_master ssm        ON ssm.Supplier_ID  = scm.Supplier_ID
		   INNER JOIN SETUP_CATEGORY_MASTER scmm       ON scmm.Category_ID = istm.Category_ID
		   INNER JOIN SETUP_EXPENDITURE_TYPE sett      ON sett.Expenditure_Type_ID = istm.Expenditure_Type_ID
		   INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING sbm ON sbm.Catalogue_ID = scm.Catalog_ID AND sbm.Branch_ID = @p_branch_ID AND GETDATE() BETWEEN scm.Effective_Date AND scm.Validity_Date  
		   LEFT JOIN EXPENSE_BUDGET_MASTER ebm        ON ebm.Category_ID  = scmm.Category_ID AND ebm.Is_Active = 1 AND ebm.Department_ID = @p_Department_ID AND ebm.Branch_ID = @p_branch_ID AND Approved1_By_ID IS NOT NULL AND Approved1_Date IS NOT NULL AND GetDate() Between ebm.Start_Date AND ebm.End_Date
		  WHERE 1=1
		 
		  AND scmm.Root_Category_ID = @p_SecondLevelCategoryID
		  AND(@p_CategoryID = -1 OR scmm.Category_ID =  @p_CategoryID)
		  AND istm.Is_Active = 1		  
		  
			SELECT Page_Size
			FROM SETUP_PAGING_MASTER
			WHERE 1=1
			AND Form_Id = @Form_Id
				
		  END
		 
   ELSE


      		 BEGIN
		;WITH Data AS(
			 SELECT
			   SNO			= ROW_NUMBER() OVER (ORDER BY isim.Name) 
			  ,Item_ID       = isim.Item_ID
			  ,Item_Name     = isim.Name
			  ,Description   = isim.Description
			  ,StatusID     =  0
			  ,Supplier_Name = NULL
			  ,Unit_Price    = 1
			  ,ExpenseType   = sett.Expenditure_Type_Name
			  ,Thirdlevel    = @SecondlevelCatName
			  ,Expense_Budget_ID = ebm.Expense_Budget_ID
			  ,Supplier_ID		= ''
			  ,Catalog_ID		= ''
			  ,Catalog_Item_Detail_ID = ''
			 
			 FROM Inventory_setup_Item_master isim
			 INNER JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = isim.Category_ID
			 INNER JOIN SETUP_EXPENDITURE_TYPE sett      ON sett.Expenditure_Type_ID = isim.Expenditure_Type_ID
			 LEFT JOIN EXPENSE_BUDGET_MASTER ebm        ON ebm.Category_ID  = scm.Category_ID AND ebm.Is_Active = 1 AND ebm.Department_ID = @p_Department_ID AND ebm.Branch_ID = @p_branch_ID AND Approved1_By_ID IS NOT NULL AND Approved1_Date IS NOT NULL AND GetDate() Between ebm.Start_Date AND ebm.End_Date
			  WHERE 1=1
			AND isim.Item_ID nOT IN (Select Item_ID from SETUP_CATALOG_ITEM_DETAIL )
		    AND scm.Category_ID = @p_CategoryID
			AND isim.Is_Active = 1
			)

			SELECT * FROM Data
			WHERE 1=1
			AND SNO BETWEEN'' + CONVERT(Varchar,@Row_Index) + '' AND '' + CONVERT(Varchar,@Row_Index+@PageSize) + ''
			Order by  Item_Name ASC

			SELECT COUNT(isim.Item_ID) AS 'Count'
			FROM Inventory_setup_Item_master isim
			INNER JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = isim.Category_ID
			INNER JOIN SETUP_EXPENDITURE_TYPE sett      ON sett.Expenditure_Type_ID = isim.Expenditure_Type_ID
			LEFT JOIN EXPENSE_BUDGET_MASTER ebm        ON ebm.Category_ID  = scm.Category_ID AND ebm.Is_Active = 1 AND ebm.Department_ID = @p_Department_ID AND ebm.Branch_ID = @p_branch_ID AND Approved1_By_ID IS NOT NULL AND Approved1_Date IS NOT NULL AND GetDate() Between ebm.Start_Date AND ebm.End_Date
			WHERE 1=1
			AND isim.Item_ID NOT IN (Select Item_ID from SETUP_CATALOG_ITEM_DETAIL scit INNER JOIN SETUP_CATALOG_MASTER scm ON scit.Catalog_ID = scit.Catalog_ID WHERE 1=1 AND GetDate() BETWEEN Effective_Date AND Validity_Date AND scm.Is_Active = 1  AND scit.ItemIsActive = 1)
		    AND scm.Category_ID = @p_CategoryID
			AND isim.Is_Active = 1

			SELECT Page_Size
			FROM SETUP_PAGING_MASTER
			WHERE 1=1
			AND Form_Id = @Form_Id

			END
			 
END --1

SELECT Category_Name
FROM SETUP_CATEGORY_MASTER  s
WHERE 1=1
AND Category_ID = @p_CategoryID