IF OBJECTPROPERTY(object_id('SP_ISSUE_REQUEST_GET_ITEM_BY_CATEGORY'), N'IsProcedure') = 1
DROP PROCEDURE SP_ISSUE_REQUEST_GET_ITEM_BY_CATEGORY
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO

AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______			_____________________________________
   001       19-02-2019       ZA			  Created.        
             
</ChangeLog>

*******************************************************************************
*/


CREATE PROCEDURE [dbo].[SP_ISSUE_REQUEST_GET_ITEM_BY_CATEGORY](
	
		@Category_ID				INT	
	,	@p_ItemIDs					NVARCHAR(MAX)
	,	@p_Store_ID					INT
	,	@Form_Id					INT
	,	@Row_Index					INT
 	,	@MRR_Date					DATE	=	NULL	
)
 
AS
  BEGIN --1
   DECLARE 
			@SecondlevelCatName Nvarchar(Max)
	,		@PageSize   int
	,		@Count		int
	,		@StartDate DATETIME
	,		@EndDate AS DATETIME
	,		@BalQuantity AS MONEY
	,		@p_OverGroup_ID			INT
		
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
        
		--IF @p_CategoryID = 0
		--	BEGIN
		--	 SET @p_CategoryID = -1
		--	END

		SELECT @p_OverGroup_ID = Category_ID FROM SETUP_WAREHOUSE_DETAIL WHERE Warehouse_ID = @p_Store_ID

		SELECT @SecondlevelCatName = s.Category_Name
		FROM SETUP_CATEGORY_MASTER  s
		WHERE 1=1
		AND Root_Category_ID <> 0
		AND Root_Category_ID IN (SELECT Category_ID FROM SETUP_CATEGORY_MASTER WHERE 1=1 AND Root_Category_ID = @p_OverGroup_ID)

	 
		DECLARE @ItemsList Table
				(
						 iSNo               int IDENTITY(1,1)
					,    iItemID            Nvarchar(250)
				)
		
		--;WITH GETALLDATA AS(	
		--							SELECT 		  
		--								ISIM.Name AS Item_Name,
		--								ISIM.Item_ID,
		--								SUM(fyb.Balance_Quantity) as Balance_Quantity
		--							FROM SETUP_CATEGORY_MASTER scm 
		--							INNER JOIN INVENTORY_setup_item_master ISIM  
		--							ON SCM.Category_ID = ISIM.Category_ID
		--							LEFT join Financial_Year_Balance fyb ON fyb.Item_ID = ISIM.Item_ID AND fyb.Warehouse_ID= @p_Store_ID AND fyb.Created_Date BETWEEN @StartDate AND @EndDate
		--							WHERE 1=1
		--							AND ISIM.Is_Active = 1
		--							AND Root_Category_ID  IN  (
		--														select Category_ID
		--														from SETUP_CATEGORY_MASTER isim
		--														WHERE 1=1
		--														AND Root_Category_ID  IN (
		--																					SELECT Category_ID  
		--																					FROM  SETUP_WAREHOUSE_DETAIL SWD
		--																					INNER JOIN setup_warehouse_master swm 
		--																					ON swm.Warehouse_ID= swd.Warehouse_ID
		--																					WHERE 1=1
		--																					AND SWD.Warehouse_ID =@p_Store_ID
		--																					AND SWD.Is_Active = 1
		--																					)
		--														)

		--							 GROUP BY ISIM.Name,ISIM.Item_ID),


			;WITH Data AS(
			 SELECT
				SNO							=		ROW_NUMBER() OVER (ORDER BY isim.Item_ID) 
			,	Item_ID						=		isim.Item_ID
			,	Item_Name					=		isim.Name
			,	Description					=		isim.Description
			--,	Quantity					=		1
			,	SecondLevel					=		@SecondlevelCatName 
			--,	StockQty					=		CONVERT(VARCHAR(10),ISNUll(d.Balance_Quantity,0) + SUM(ISNULL(cb.Receive_Quantity,0)) - SUM(ISNULL(cb.Issue_Quantity,0)))																
			,	Measurement_Type			=		isim.Measurement_Type
			,	StatusID					=		0
			 FROM Inventory_setup_Item_master isim
			 INNER JOIN SETUP_CATEGORY_MASTER scm			ON scm.Category_ID = isim.Category_ID		
			 --INNER JOIN GETALLDATA d						ON d.Item_ID = isim.Item_ID	 
			 --LEFT JOIN CURRENT_BALANCE cb					ON cb.Item_ID = d.Item_ID and cb.Warehouse_ID= @p_Store_ID AND cb.Created_Date < ISNUll(@MRR_Date,Getdate())
			 WHERE 1=1
			 AND isim.Category_ID = @Category_ID
			 AND isim.Is_Active = 1

			 GROUP BY 
				isim.Item_ID
			,	isim.Description
			,	isim.Name
			,	isim.Measurement_Type 
			--,	d.Balance_Quantity
			)

			SELECT * FROM Data
			WHERE 1=1
			AND SNO BETWEEN'' + CONVERT(Varchar,@Row_Index) + '' AND '' + CONVERT(Varchar,@Row_Index+@PageSize) + ''
			ORDER BY Item_Name ASC

			SELECT COUNT(isim.Item_ID) AS 'Count'
			FROM Inventory_setup_Item_master isim
			INNER JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = isim.Category_ID		
			WHERE 1=1
			AND isim.Category_ID = @Category_ID
			AND isim.Is_Active = 1

			SELECT Page_Size
			FROM SETUP_PAGING_MASTER
			WHERE 1=1
			AND Form_Id = @Form_Id
			 
END --1

			SELECT Category_Name
			FROM SETUP_CATEGORY_MASTER  s
			WHERE 1=1
			AND s.Category_ID = @Category_ID