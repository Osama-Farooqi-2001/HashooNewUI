IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_GET_ITEM_BY_CATEGORY'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_GET_ITEM_BY_CATEGORY
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

Description / Purpose: 

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       30-03-2021       ZA			  Created.     
   
</ChangeLog>
*******************************************************************************
*/


CREATE PROCEDURE [dbo].[SP_BPO_GET_ITEM_BY_CATEGORY]
(
 	@p_Overgroup_ID				INT
 ,	@p_ItemIDs					NVARCHAR(Max)
 ,	@p_Form_Id					INT
 ,	@p_Row_Index				INT
 ,	@p_Category_ID				INT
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
		AND Form_Id = @p_Form_Id

		IF @p_ItemIDs = '' 
		BEGIN
		SET @p_ItemIDs = null
		END

		IF @p_Overgroup_ID = 0
		BEGIN
		SET @p_Overgroup_ID = -1
		END

		SELECT @SecondlevelCatName = s.Category_Name
		FROM SETUP_CATEGORY_MASTER  s
		WHERE 1=1
		AND Category_ID IN (SELECT Category_ID FROM SETUP_CATEGORY_MASTER WHERE 1=1 AND Root_Category_ID = @p_Overgroup_ID)

		DECLARE @ItemsList TABLE
		(
					iSNo               INT IDENTITY(1,1)
			,		iItemID            Nvarchar(250)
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

      	BEGIN

		;WITH Data AS(

				SELECT
				SNO					=		ROW_NUMBER() OVER (ORDER BY isim.Name) 
			  ,	Item_ID				=		isim.Item_ID
			  ,	Item_Name			=		isim.Name
			  ,	Description			=		isim.Description
			  ,	SecondLevel			=		@SecondlevelCatName	
			  ,	Measurement_Type	=		isim.Measurement_Type
			  ,	Stock_Item			=		CASE WHEN isim.Is_Store_Item = 1 THEN 'Stock' ELSE 'Direct' END
			  ,	Perishable			=		CASE WHEN isim.IsPerishable = 1 THEN 'Yes' ELSE 'No' END
			  ,	Serialized			=		CASE WHEN isim.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END
			  ,	ExpenseType			=		sett.Expenditure_Type_Name
			  ,	StatusID			=		0

			 FROM Inventory_setup_Item_master isim
			 INNER JOIN SETUP_CATEGORY_MASTER scm		ON scm.Category_ID = isim.Category_ID
			 INNER JOIN SETUP_CATEGORY_MASTER SCMM		ON SCMM.Category_ID = SCM.Root_Category_ID
			 INNER JOIN SETUP_EXPENDITURE_TYPE sett     ON sett.Expenditure_Type_ID = isim.Expenditure_Type_ID			 
			 WHERE 1=1
			 AND isim.Item_ID NOT IN (SELECT Item_ID FROM BLANKET_PURCHASE_ORDER_ITEM_DETAIL)
		     AND SCMM.Category_ID = @p_Category_ID
			 AND isim.Is_Active = 1
			)

			SELECT * FROM Data
			WHERE 1=1
			AND SNO BETWEEN'' + CONVERT(VARCHAR,@p_Row_Index) + '' AND '' + CONVERT(VARCHAR,@p_Row_Index+@PageSize) + ''
			Order by  Item_Name ASC

			SELECT COUNT(isim.Item_ID) AS 'Count'
			FROM Inventory_setup_Item_master ISIM
			INNER JOIN SETUP_CATEGORY_MASTER SCM		ON SCM.Category_ID = ISIM.Category_ID
			INNER JOIN SETUP_CATEGORY_MASTER SCMM		ON SCMM.Category_ID = SCM.Root_Category_ID
			INNER JOIN SETUP_EXPENDITURE_TYPE sett     ON sett.Expenditure_Type_ID = isim.Expenditure_Type_ID				
			WHERE 1=1
			AND isim.Item_ID NOT IN (SELECT Item_ID FROM BLANKET_PURCHASE_ORDER_ITEM_DETAIL scit INNER JOIN BLANKET_PURCHASE_ORDER_MASTER scm ON scit.BPO_ID = scit.BPO_ID WHERE 1=1 AND scm.Is_Active = 1  AND scit.Is_Active = 1)
		    AND SCMM.Category_ID = @p_Category_ID
			AND isim.Is_Active = 1

			SELECT Page_Size
			FROM SETUP_PAGING_MASTER
			WHERE 1=1
			AND Form_Id = @p_Form_Id

			END
			 
END --1

SELECT Category_Name
FROM SETUP_CATEGORY_MASTER  s
WHERE 1=1
AND Category_ID IN (SELECT Category_ID FROM SETUP_CATEGORY_MASTER WHERE 1=1 AND Category_ID = @p_Category_ID)