IF OBJECTPROPERTY(object_id('SP_GET_SEARCH_FILTER_ISSUE_REQUEST_BY_ITEM'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SEARCH_FILTER_ISSUE_REQUEST_BY_ITEM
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
_________    ___________    _______		_____________________________________
   001       19-02-2019       ZA			  Created.                  

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_GET_SEARCH_FILTER_ISSUE_REQUEST_BY_ITEM]
(

		@p_ItemID						NVARCHAR(MAX)
	,	@p_Store_ID						INT
	,	@MRR_Date						DATE	=	NULL
)
 
AS
  BEGIN --1
   
   DECLARE 
			@PageSize				INT
	,		@Count					INT
	,       @SecondlevelCatName		NVARCHAR(MAX)
	,       @ItemID					NVARCHAR(MAX)
	,		@StartDate				DATETIME
	,		@EndDate				DATETIME
	,		@BalQuantity			MONEY
	,		@p_OverGroup_ID			INT

			SELECT @p_OverGroup_ID = Category_ID FROM SETUP_WAREHOUSE_DETAIL WHERE Warehouse_ID = @p_Store_ID
	 
			--SELECT @SecondlevelCatName = s.Category_Name
			--FROM SETUP_CATEGORY_MASTER  s
			--WHERE 1=1
			--AND Category_ID = @p_SecondLevelCategoryID
			--IF @p_ItemID = '' OR @p_ItemID IS NULL
			--BEGIN
			--SET  @p_ItemID = '-1'
			--END

			---- Get Fiscal Year Start And End Dates
			--SELECT @EndDate=End_Date FROM Setup_Financial_Year_Master
			--WHERE ISNUll(@MRR_Date,Getdate()) BETWEEN Start_Date AND End_Date

			----- if in case multiple OB setup in Financial year balance table so pick last OB balance date
			--SELECT @StartDate = MAX(Balance_Date) From financial_year_balance 
			--WHERE Balance_Date <= ISNUll(@MRR_Date,Getdate())


			--;WITH GETALLDATA AS(	
			--						SELECT 		  
			--							ISIM.Name AS Item_Name,
			--							ISIM.Item_ID,
			--							SUM(fyb.Balance_Quantity) as Balance_Quantity
			--						FROM SETUP_CATEGORY_MASTER scm 
			--						INNER JOIN INVENTORY_setup_item_master ISIM  
			--						ON SCM.Category_ID = ISIM.Category_ID
			--						LEFT join Financial_Year_Balance fyb ON fyb.Item_ID = ISIM.Item_ID AND fyb.Warehouse_ID= @p_Store_ID AND fyb.Created_Date BETWEEN @StartDate AND @EndDate
			--						WHERE 1=1
			--						AND ISIM.Is_Active = 1
			--						AND scm.Root_Category_ID = @p_SecondLevelCategoryID
			--						AND Root_Category_ID  IN  (
			--																select Category_ID
			--																from SETUP_CATEGORY_MASTER isim
			--																WHERE 1=1
			--																AND Root_Category_ID  IN (
			--																							SELECT Category_ID  
			--																							FROM  SETUP_WAREHOUSE_DETAIL SWD
			--																							INNER JOIN setup_warehouse_master swm 
			--																							ON swm.Warehouse_ID= swd.Warehouse_ID
			--																							WHERE 1=1
			--																							AND SWD.Warehouse_ID =@p_Store_ID
			--																							AND SWD.Is_Active = 1
			--																						 )
			--															)

			--						 GROUP BY ISIM.Name,ISIM.Item_ID),

	 		 ;WITH Catalogue AS(
			   
			   SELECT
						SNO							=		ROW_NUMBER() OVER (ORDER BY isim.Item_ID) 
					,	Item_ID						=		isim.Item_ID
					,	Item_Name					=		isim.Name
					,	Description					=		isim.Description
					,	Quantity					=		1
					,	SecondLevel					=		@SecondlevelCatName 
					--,	StockQty					=		CONVERT(VARCHAR(10),ISNUll(d.Balance_Quantity,0) + SUM(ISNULL(cb.Receive_Quantity,0)) - SUM(ISNULL(cb.Issue_Quantity,0)))
					,	Measurement_Type			=		isim.Measurement_Type
					,	StatusID					=		0
			 FROM Inventory_setup_Item_master isim
				INNER JOIN SETUP_CATEGORY_MASTER scm		ON scm.Category_ID = isim.Category_ID
				--INNER JOIN GETALLDATA d						ON d.Item_ID = isim.Item_ID
				--LEFT JOIN CURRENT_BALANCE cb				ON cb.Item_ID = d.Item_ID and cb.Warehouse_ID= @p_Store_ID AND cb.Created_Date < ISNUll(@MRR_Date,Getdate())
			 WHERE 1=1
			 --AND scm.Root_Category_ID   =  @p_SecondLevelCategoryID

			 AND scm.Root_Category_ID <> 0
			 AND scm.Root_Category_ID IN (SELECT Category_ID FROM SETUP_CATEGORY_MASTER WHERE 1=1 AND Root_Category_ID = @p_OverGroup_ID)
			  
			 AND (isim.Item_ID = @p_ItemID OR @p_ItemID = '-1')

			 GROUP BY 
					isim.Item_ID
				,	isim.Description
				,	isim.Name
				,	isim.Measurement_Type 
				--,	d.Balance_Quantity
		    )
			 
			SELECT *
			FROM Catalogue
			ORDER BY Item_Name

END --1