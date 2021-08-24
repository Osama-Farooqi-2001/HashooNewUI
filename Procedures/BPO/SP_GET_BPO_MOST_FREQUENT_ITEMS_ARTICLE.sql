IF OBJECTPROPERTY(OBJECT_ID('SP_GET_BPO_MOST_FREQUENT_ITEMS_ARTICLE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_BPO_MOST_FREQUENT_ITEMS_ARTICLE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get BPO Most Frequest Items Articles.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       30-03-2021       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/


CREATE PROCEDURE [dbo].[SP_GET_BPO_MOST_FREQUENT_ITEMS_ARTICLE]
(

		@p_ItemIDs						NVARCHAR(MAX)
	,	@p_Overgroup_ID					INT
	,	@p_Form_Id						INT
	,	@p_Row_Index					INT
)
 
AS
  BEGIN --1
   
   DECLARE	@PageSize   INT
	,		@Count		INT
	,       @SecondlevelCatName NVARCHAR(Max)

	SELECT 
	@PageSize = Page_Size
	FROM SETUP_PAGING_MASTER
	WHERE 
	1 = 1
	AND Form_Id = @p_Form_Id

	SELECT @SecondlevelCatName = s.Category_Name
	FROM SETUP_CATEGORY_MASTER  s
	WHERE 1=1
	AND Category_ID IN (@p_Overgroup_ID)
	
				DECLARE @ItemsList Table
				(
						 iSNo               INT IDENTITY(1,1)
					,    iItemID            NVARCHAR(MAX)
				)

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


					;WITH Catalogue AS(
			   

									SELECT    DISTINCT
									SNO							=		ROW_NUMBER() OVER (ORDER BY isim.Item_ID) 
								,	Item_ID						=		isim.Item_ID
								,	Item_Name					=		isim.Name
								,	Description					=		isim.Description
								,	SecondLevel					=		@SecondlevelCatName 								
								,	Measurement_Type			=		isim.Measurement_Type
								,	Stock_Item					=		CASE WHEN isim.Is_Store_Item = 1 THEN 'Stock' ELSE 'Direct' END
								,	Perishable					=		CASE WHEN isim.IsPerishable = 1 THEN 'Yes' ELSE 'No' END
								,	Serialized					=		CASE WHEN isim.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END
								,	ExpenseType					=		sett.Expenditure_Type_Name
								,	StatusID					=		1
								FROM Inventory_setup_Item_master isim
								INNER JOIN @ItemsList il					ON il.iItemID = isim.Item_ID
								INNER JOIN SETUP_EXPENDITURE_TYPE sett      ON sett.Expenditure_Type_ID = isim.Expenditure_Type_ID
								INNER JOIN SETUP_CATEGORY_MASTER scm		ON scm.Category_ID = isim.Category_ID								
								WHERE 1=1
						         
								AND scm.Root_Category_ID <> 0
								AND scm.Root_Category_ID IN (SELECT Category_ID FROM SETUP_CATEGORY_MASTER WHERE 1=1 AND Root_Category_ID = @p_OverGroup_ID)
								AND isim.MostFrequentItems = 1
								AND isim.Is_Active = 1
								GROUP BY 
									isim.Item_ID
								,	isim.Description
								,	isim.Name
								,	isim.Measurement_Type 
								,	sett.Expenditure_Type_Name
								,	isim.Is_Store_Item
								,	isim.Is_Serialized
								,	isim.IsPerishable

									UNION ALL

									SELECT DISTINCT
									SNO							=		ROW_NUMBER() OVER (ORDER BY isim.Item_ID) 
								,	Item_ID						=		isim.Item_ID
								,	Item_Name					=		isim.Name
								,	Description					=		isim.Description								
								,	SecondLevel					=		@SecondlevelCatName 								
								,	Measurement_Type			=		isim.Measurement_Type
								,	Stock_Item					=		CASE WHEN isim.Is_Store_Item = 1 THEN 'Stock' ELSE 'Direct' END
								,	Perishable					=		CASE WHEN isim.IsPerishable = 1 THEN 'Yes' ELSE 'No' END
								,	Serialized					=		CASE WHEN isim.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END
								,	ExpenseType					=		sett.Expenditure_Type_Name
								,	StatusID					=		0
								FROM Inventory_setup_Item_master isim
								INNER JOIN SETUP_CATEGORY_MASTER scm		ON scm.Category_ID = isim.Category_ID	
								INNER JOIN SETUP_EXPENDITURE_TYPE sett      ON sett.Expenditure_Type_ID = isim.Expenditure_Type_ID
								WHERE 1=1								
								AND scm.Root_Category_ID <> 0
								AND scm.Root_Category_ID IN (SELECT Category_ID FROM SETUP_CATEGORY_MASTER WHERE 1=1 AND Root_Category_ID = @p_OverGroup_ID)
								AND isim.MostFrequentItems = 1
								AND isim.Is_Active = 1
								AND isim.Item_ID NOT IN (select iItemID from @ItemsList)	
								GROUP BY 
									isim.Item_ID
								,	isim.Description
								,	isim.Name
								,	isim.Measurement_Type
								,	sett.Expenditure_Type_Name
								,	isim.Is_Store_Item
								,	isim.Is_Serialized
								,	isim.IsPerishable
				)

				SELECT DISTINCT * FROM Catalogue
				WHERE 1=1
				AND SNO BETWEEN'' + CONVERT(Varchar,@p_Row_Index) + '' AND '' + CONVERT(Varchar,@p_Row_Index+@PageSize) + ''
				ORDER BY 					
				Item_Name	
		
				SELECT COUNT(isim.Item_ID) AS 'Count'
				FROM 	
				inventory_setup_Item_master isim
				INNER JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = isim.Category_ID
				WHERE 1=1 
				AND scm.Root_Category_ID <> 0
				AND scm.Root_Category_ID IN (SELECT Category_ID FROM SETUP_CATEGORY_MASTER WHERE 1=1 AND Root_Category_ID = @p_OverGroup_ID)
				AND isim.MostFrequentItems = 1
				AND isim.Is_Active = 1				
				AND isim.Item_ID NOT IN (SELECT iItemID FROM @ItemsList)
									   					
				SELECT Page_Size
				FROM SETUP_PAGING_MASTER
				WHERE 1=1
				AND Form_Id = @p_Form_Id

END --1