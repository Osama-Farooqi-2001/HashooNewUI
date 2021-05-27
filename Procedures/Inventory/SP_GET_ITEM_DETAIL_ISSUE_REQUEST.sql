IF OBJECTPROPERTY(object_id('SP_GET_ITEM_DETAIL_ISSUE_REQUEST'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEM_DETAIL_ISSUE_REQUEST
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

Change No:		Date:				Author:			Description:                          
_________		___________			_______			_____________________________________
   001			19-02-2019			  ZA			  Created.          
           
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEM_DETAIL_ISSUE_REQUEST]
(
	@p_Category_ID          INT
,	@MRR_Date Date		=	NULL
,	@Store_ID				INT
)
 
AS
  BEGIN --1
	
	DECLARE @StartDate DATETIME, @EndDate AS DATETIME, @BalQuantity AS MONEY

	-- Get Fiscal Year Start And End Dates
	SELECT @EndDate=End_Date FROM Setup_Financial_Year_Master
	WHERE ISNUll(@MRR_Date,Getdate()) BETWEEN Start_Date AND End_Date

	--- if in case multiple OB setup in Financial year balance table so pick last OB balance date
	SELECT @StartDate = MAX(Balance_Date) From financial_year_balance 
	WHERE Balance_Date <= ISNUll(@MRR_Date,Getdate())
	            
	;WITH GETALLDATA as(	
				SELECT 		  
			   ISIM.Name AS Item_Name,
			   ISIM.Item_ID,
			   sum(fyb.Balance_Quantity) as Balance_Quantity
	FROM SETUP_CATEGORY_MASTER scm 
	INNER JOIN INVENTORY_setup_item_master ISIM  
	ON SCM.Category_ID = ISIM.Category_ID
	LEFT JOIN Financial_Year_Balance fyb ON fyb.Item_ID = ISIM.Item_ID AND fyb.Warehouse_ID= @Store_ID AND fyb.Created_Date BETWEEN @StartDate AND @EndDate
	WHERE 1=1
	AND ISIM.Is_Active = 1
	AND Root_Category_ID  IN  (
											select Category_ID
											from SETUP_CATEGORY_MASTER isim
											WHERE 1=1
											AND Root_Category_ID  IN (
																		SELECT Category_ID  
																		FROM  SETUP_WAREHOUSE_DETAIL SWD
																		INNER JOIN setup_warehouse_master swm 
																		ON swm.Warehouse_ID= swd.Warehouse_ID
																		WHERE 1=1
																		AND SWD.Warehouse_ID =@Store_ID
																		AND SWD.Is_Active = 1
																	 )
	AND scm.Category_ID = @p_Category_ID									)

     GROUP BY ISIM.Name,ISIM.Item_ID)
 

    SELECT 

	inv.Item_ID,
	inv.Name AS Item_Name,
	inv.Description,
	0 AS Quantity,	
	CONVERT(VARCHAR(10),ISNUll(d.Balance_Quantity,0) + sum(ISNULL(cb.Receive_Quantity,0)) - SUM(ISNULL(cb.Issue_Quantity,0))) AS StockQty,
	inv.Measurement_Type AS Measurement_Type

	FROM GETALLDATA d
		
	LEFT JOIN CURRENT_BALANCE cb ON cb.Item_ID = d.Item_ID and cb.Warehouse_ID= @Store_ID AND cb.Created_Date < ISNUll(@MRR_Date,Getdate())
	INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = d.Item_ID
	WHERE 1=1

	GROUP BY 
				inv.Item_ID
			,	inv.Description
			,	inv.Name
			,	inv.Measurement_Type 
			,	d.Balance_Quantity

	ORDER BY 
				inv.Item_ID
			,	Item_Name
			 			 
  END --1