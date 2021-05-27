IF OBJECTPROPERTY(object_id('SP_GET_SEARCH_FILTER_BY_ITEM'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SEARCH_FILTER_BY_ITEM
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

CREATE PROCEDURE [dbo].[SP_GET_SEARCH_FILTER_BY_ITEM]
(
        @p_IsCatalog bit
	,	@p_ItemID    Nvarchar(Max)
	,	@p_SecondLevelCategoryID int -- 2nd Level Category
	,	@p_Branch_ID	int
)
 
AS
  BEGIN --1
   
   DECLARE @PageSize   int
,		@Count		int
,       @SecondlevelCatName Nvarchar(Max)
,       @ItemID     Nvarchar(Max)
	 
	Select @SecondlevelCatName = s.Category_Name
	FROM SETUP_CATEGORY_MASTER  s
	Where 1=1
	and Category_ID = @p_SecondLevelCategoryID
	 if @p_ItemID = '' OR @p_ItemID IS NULL
	 SET  @p_ItemID = '-1'

   IF @p_IsCatalog = 1
	BEGIN
			 ;WITH Catalogue AS (
				  SELECT  
						  SNO			= ROW_NUMBER() OVER (ORDER BY istm.Item_ID)
						 ,Item_ID       = istm.Item_ID
						 ,Item_Name     = istm.Name
						 ,Description   = scid.Description
						 ,Supplier_ID	= scm.Supplier_ID
						 ,Supplier_Name = ssm.Supplier_Name
						 ,Catalog_ID	= scm.Catalog_ID
						 ,Catalog_Item_Detail_ID = scid.Catalog_Item_Detail_ID
						 ,Unit_Price    = ISNULL(scid.Unit_Price,1)
						 ,StatusID      = 0
						 ,SecondLevel   = @SecondlevelCatName 
						 ,ExpenseType   = sett.Expenditure_Type_Name 
				  FROM SETUP_CATALOG_MASTER scm
				   INNER JOIN SETUP_CATALOG_ITEM_DETAIL scid   ON scm.Catalog_ID   = scid.Catalog_ID AND scid.ItemIsActive = 1
				   INNER JOIN Inventory_setup_Item_master istm ON istm.Item_ID     = scid.Item_ID
				   INNER JOIN setup_supplier_master ssm        ON ssm.Supplier_ID  = scm.Supplier_ID
				   INNER JOIN SETUP_CATEGORY_MASTER scmm       ON scmm.Category_ID = istm.Category_ID
				   INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING sbm ON sbm.Catalogue_ID = scm.Catalog_ID AND sbm.Branch_ID = @p_Branch_ID AND GETDATE() BETWEEN  scm.Effective_Date AND scm.Validity_Date
				   INNER JOIN SETUP_EXPENDITURE_TYPE sett      ON sett.Expenditure_Type_ID = istm.Expenditure_Type_ID
				  WHERE 1=1
				  
				  AND scmm.Root_Category_ID =  @p_SecondLevelCategoryID
				  AND (istm.Item_ID = @p_ItemID OR @p_ItemID = '-1')
			      

				  )

				  SELECT * FROM Catalogue
				  ORDER BY Item_Name
				 
		END
	 ELSE
		BEGIN

			WITH GetUnit_PricebyMax_Item as (SELECT MAX(orid.po_Item_Detail_ID) as po_Item_Detail_ID,Item_ID, MAX(Unit_price) as Unit_price ,pom.Supplier_ID,ssm.Supplier_name
									 FROM PURCHASE_ORDER_ITEM_DETAIL orid
								   INNER JOIN PURCHASE_ORDER_MASTER pom ON orid.Purchase_Order_ID = pom.Purchase_Order_ID
								   INNER JOIN setup_supplier_master ssm        ON ssm.Supplier_ID  = pom.Supplier_ID
									  WHERE  1=1
								    GROUP BY  Item_ID,pom.Supplier_ID,ssm.Supplier_name
									  ),
	 		 Catalogue AS(
			   
			   SELECT
			   SNO			 = ROW_NUMBER() OVER (ORDER BY isim.Item_ID) 
			  ,Item_ID       = isim.Item_ID
			  ,Item_Name     = isim.Name
			  ,Description   = isim.Description
			  ,Supplier_ID	 = poid.Supplier_ID
			  ,Supplier_Name = ''
			  ,Catalog_ID	 = 0
			  ,Catalog_Item_Detail_ID = 0
			  ,Unit_Price    = ISNULL(poid.Unit_Price, 1)
			  ,StatusID      = 0
			  ,SecondLevel   = @SecondlevelCatName 
			  ,ExpenseType   = sett.Expenditure_Type_Name  
			 FROM Inventory_setup_Item_master isim
			 INNER JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = isim.Category_ID
			 LEFT JOIN GetUnit_PricebyMax_Item poid ON poid.Item_ID = isim.Item_ID
			 INNER JOIN SETUP_EXPENDITURE_TYPE sett      ON sett.Expenditure_Type_ID = isim.Expenditure_Type_ID
			 WHERE 1=1
			 AND scm.Root_Category_ID   =  @p_SecondLevelCategoryID
			  
			 AND (isim.Item_ID = @p_ItemID OR @p_ItemID = '-1')
			 AND isim.Item_ID not in ( SELECT istm.Item_ID
			                            FROM SETUP_CATALOG_MASTER scm 
			                            INNER JOIN SETUP_CATALOG_ITEM_DETAIL scid   ON scm.Catalog_ID   = scid.Catalog_ID and GetDate() Between Effective_Date and Validity_Date AND scm.Is_Active = 1  AND scid.ItemIsActive = 1
									    INNER JOIN Inventory_setup_Item_master istm ON istm.Item_ID     = scid.Item_ID
										INNER JOIN SETUP_CATEGORY_MASTER scmm       ON scmm.Category_ID = istm.Category_ID										
									   WHERE 1=1
									   AND scmm.Root_Category_ID = @p_SecondLevelCategoryID
										)
		    )
			 
			 select DISTINCT Item_ID, Item_Name
			 from Catalogue
			    Order by Item_Name

		END
END --1