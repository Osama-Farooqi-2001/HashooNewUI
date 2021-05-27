IF OBJECTPROPERTY(object_id('SP_GET_MOST_FREQUENT_ITEMS_ARTICLE_ISSUE_REQUEST'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_MOST_FREQUENT_ITEMS_ARTICLE_ISSUE_REQUEST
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


CREATE PROCEDURE [dbo].[SP_GET_MOST_FREQUENT_ITEMS_ARTICLE_ISSUE_REQUEST](

		@p_ItemIDs						NVARCHAR(MAX)
	,	@Form_Id						INT
	,	@Row_Index						INT
	,   @p_Store_ID						INT	
	,	@MRR_Date						DATE	=	NULL
)
 
AS
  BEGIN --1
   
   DECLARE	@PageSize   int
	,		@Count		int
	,       @SecondlevelCatName Nvarchar(Max)
	,		@StartDate DATETIME
	,		@EndDate AS DATETIME
	,		@BalQuantity AS MONEY
	,		@p_OverGroup_ID			INT,@Branch_Id int
	 ,@wareHouse_ID int
	SELECT 
	@PageSize = Page_Size
	FROM SETUP_PAGING_MASTER
	WHERE 
	1 = 1
	AND Form_Id = @Form_Id
		 select @startDate= start_date,@endDate = End_Date
		from SETUP_FINANCIAL_YEAR_MASTER
		where GETDATE() between Start_Date and End_Date

	--SELECT @p_OverGroup_ID = Category_ID FROM SETUP_WAREHOUSE_DETAIL WHERE Warehouse_ID = @p_Store_ID
	select @p_OverGroup_ID = Category_ID ,@Branch_Id = Branch_Id,@wareHouse_ID = swm.Warehouse_ID
	from SETUP_WAREHOUSE_DETAIL swd
	inner join setup_warehouse_master swm on swm.Warehouse_ID = swd.Warehouse_ID
	where swd.Warehouse_ID = @p_Store_ID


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

				  ;With GetPropertyItem as (select distinct amrid.Item_ID from ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER amrm 
	                         inner join ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL amrid
							 on amrm.Administrative_Material_Requisition_ID=  amrid.Administrative_Material_Requisition_ID
								where 1=1
								and BranchID = @Branch_Id
								and amrm.Status_ID = 1
								
								UNION ALL
								
								select Item_ID from FINANCIAL_YEAR_BALANCE where 1=1 and Property_ID = @Branch_Id and Balance_Date between @startDate and @endDate and Balance_Quantity > 0 and Warehouse_ID = @wareHouse_ID)	

					,Catalogue AS(
			   

					SELECT    DISTINCT
									SNO							=		ROW_NUMBER() OVER (ORDER BY isim.Item_ID) 
								,	Item_ID						=		isim.Item_ID
								,	Item_Name					=		isim.Name
								,	Description					=		isim.Description
								,	Quantity					=		1
								,	SecondLevel					=		@SecondlevelCatName 
								--,	StockQty					=		CONVERT(VARCHAR(10),ISNUll(d.Balance_Quantity,0) + sum(ISNULL(cb.Receive_Quantity,0)) - SUM(ISNULL(cb.Issue_Quantity,0)))
								,	Measurement_Type			=		isim.Measurement_Type
								,	StatusID					=		1
								FROM Inventory_setup_Item_master isim
								INNER JOIN @ItemsList il					ON il.iItemID = isim.Item_ID
								INNER JOIN SETUP_CATEGORY_MASTER scm		ON scm.Category_ID = isim.Category_ID
								--INNER JOIN GETALLDATA d						ON d.Item_ID = isim.Item_ID
								--LEFT JOIN CURRENT_BALANCE cb				ON cb.Item_ID = d.Item_ID and cb.Warehouse_ID= @p_Store_ID AND cb.Created_Date < ISNUll(@MRR_Date,Getdate())
								WHERE 1=1
						         
							    and Item_ID in (select Item_ID from GetPropertyItem)
								AND scm.Root_Category_ID <> 0
								AND scm.Root_Category_ID IN (SELECT Category_ID FROM SETUP_CATEGORY_MASTER WHERE 1=1 AND Root_Category_ID = @p_OverGroup_ID)
								AND isim.MostFrequentItems = 1
								AND isim.Is_Active = 1
								GROUP BY 
									isim.Item_ID
								,	isim.Description
								,	isim.Name
								,	isim.Measurement_Type 
								--,	d.Balance_Quantity

								UNION ALL


								SELECT DISTINCT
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
								
							    and Item_ID in (select Item_ID from GetPropertyItem)
								AND scm.Root_Category_ID <> 0
								AND scm.Root_Category_ID IN (SELECT Category_ID FROM SETUP_CATEGORY_MASTER WHERE 1=1 AND Root_Category_ID = @p_OverGroup_ID)
								AND isim.MostFrequentItems = 1
								AND isim.Is_Active = 1
								AND isim.Item_ID not in (select iItemID from @ItemsList)	
								GROUP BY 
									isim.Item_ID
								,	isim.Description
								,	isim.Name
								,	isim.Measurement_Type 
								--,	d.Balance_Quantity											
				)

				SELECT DISTINCT * FROM Catalogue
				WHERE 1=1
				AND SNO BETWEEN'' + CONVERT(Varchar,@Row_Index) + '' AND '' + CONVERT(Varchar,@Row_Index+@PageSize) + ''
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
				AND isim.Item_ID not in (select iItemID from @ItemsList)
									   					
				SELECT Page_Size
				FROM SETUP_PAGING_MASTER
				WHERE 1=1
				AND Form_Id = @Form_Id

END --1