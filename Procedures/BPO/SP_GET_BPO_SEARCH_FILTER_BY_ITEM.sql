IF OBJECTPROPERTY(OBJECT_ID('SP_GET_BPO_SEARCH_FILTER_BY_ITEM'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_BPO_SEARCH_FILTER_BY_ITEM
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Search Items in Popup.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       30-03-2021       ZA			  Created.                  

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_GET_BPO_SEARCH_FILTER_BY_ITEM]
(
		@p_ItemID		NVARCHAR(MAX)
	,	@p_Overgroup_ID INT
	,	@p_Form_ID		INT
)
 
AS
  BEGIN --1
   
   DECLARE	@PageSize			INT
,			@Count				INT
,			@MajorGroupCatName	NVARCHAR(MAX)
,			@ItemID				NVARCHAR(MAX)
	 
	SELECT	@MajorGroupCatName = s.Category_Name
	FROM	SETUP_CATEGORY_MASTER  s
	WHERE	1=1
	AND		Root_Category_ID = @p_Overgroup_ID

	IF @p_ItemID = '' OR @p_ItemID IS NULL
	SET  @p_ItemID = '-1'

			 ;WITH Catalogue AS (

				  SELECT  
						  SNO					=		ROW_NUMBER() OVER (ORDER BY istm.Item_ID)
						 ,Item_ID				=		istm.Item_ID
						 ,Item_Name				=		istm.Name
						 ,Description			=		istm.Description
						 ,Measurement_Type		=		istm.Measurement_Type
						 ,Stock_Item			=		CASE WHEN istm.Is_Store_Item = 1 THEN 'Stock' ELSE 'Direct' END
						 ,Perishable			=		CASE WHEN istm.IsPerishable = 1 THEN 'Yes' ELSE 'No' END
						 ,Serialized			=		CASE WHEN istm.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END
						 ,StatusID				=		0
						 ,SecondLevel			=		@MajorGroupCatName 
						 ,ExpenseType			=		sett.Expenditure_Type_Name 
				  FROM Inventory_setup_Item_master istm				   				   
				  INNER JOIN SETUP_CATEGORY_MASTER scmm       ON scmm.Category_ID = istm.Category_ID
				  INNER JOIN SETUP_CATEGORY_MASTER SCM		  ON SCM.Category_ID = scmm.Root_Category_ID
				  INNER JOIN SETUP_CATEGORY_MASTER OG		  ON OG.Category_ID = SCM.Root_Category_ID			  
				  INNER JOIN SETUP_EXPENDITURE_TYPE sett      ON sett.Expenditure_Type_ID = istm.Expenditure_Type_ID
				  WHERE 1=1
				  
				  AND OG.Category_ID =  @p_Overgroup_ID
				  AND istm.Is_Active =  1
				  AND (istm.Item_ID = @p_ItemID OR @p_ItemID = '-1')
			      
				  )

				  SELECT * FROM Catalogue
				  ORDER BY Item_Name

				SELECT COUNT(isim.Item_ID) AS 'Count'
				FROM Inventory_setup_Item_master ISIM
				INNER JOIN SETUP_CATEGORY_MASTER SCM		ON SCM.Category_ID = ISIM.Category_ID
				INNER JOIN SETUP_CATEGORY_MASTER SCMM		ON SCMM.Category_ID = SCM.Root_Category_ID
				INNER JOIN SETUP_CATEGORY_MASTER OG		  ON OG.Category_ID = SCM.Root_Category_ID
				INNER JOIN SETUP_EXPENDITURE_TYPE sett     ON sett.Expenditure_Type_ID = isim.Expenditure_Type_ID				
				WHERE 1=1
				AND OG.Category_ID =  @p_Overgroup_ID
				AND ISIM.Is_Active =  1
				AND (ISIM.Item_ID = @p_ItemID OR @p_ItemID = '-1')

				SELECT Page_Size
				FROM SETUP_PAGING_MASTER
				WHERE 1=1
				AND Form_Id = @p_Form_Id
				 		
END --1