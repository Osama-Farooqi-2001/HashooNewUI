IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PERISIABLE_ITEM_ISSUE_REQUEST'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PERISIABLE_ITEM_ISSUE_REQUEST
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get PO Attachment Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       18-02-2019       ZA			  Script Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_PERISIABLE_ITEM_ISSUE_REQUEST] 
(

		@Store_ID INT
,		@MRR_Date Date		=	NULL
,		@Property_ID	INT
)
AS
BEGIN
	
	
		BEGIN

				DECLARE @StartDate DATETIME, @EndDate AS DATETIME, @BalQuantity AS MONEY

				-- Get Fiscal Year Start And End Dates
				SELECT @EndDate=End_Date FROM Setup_Financial_Year_Master
				WHERE ISNUll(@MRR_Date,Getdate()) BETWEEN Start_Date AND End_Date

				--- if in case multiple OB setup in Financial year balance table so pick last OB balance date
				SELECT @StartDate = MAX(Balance_Date) 
				FROM FINANCIAL_YEAR_BALANCE 
				WHERE Balance_Date <= ISNUll(@MRR_Date,Getdate())
				AND Property_ID = @Property_ID
	            
				
				;WITH Unit_Price_DATA AS (
						select 'R' as Type, IsNull(SUM(Quantity),0) As Quantity,IsNull(Sum(Quantity*Unit_Price) + Sum(IsNull(Handling_Charges,0)),0) TotalPrice 
						,Item_ID, Warehouse_ID
						from receipt_detail RD 
						JOIN receipt_MASTER RM ON RD.Receipt_Master_ID=RM.Receipt_Master_ID 
						Where RM.Is_Active=1 
					--	and RM.RECEIPT_DATE BETWEEN @StartDate and @EndDate 
						And RM.Document_ID <> 43 And RM.Origin_Type <> 'W' 
						and (RM.Checked_By<>'' and RM.Checked_By Is Not Null) 
						and RM.RECEIPT_DATE >= @StartDate  
						AND RM.Branch_ID = @Property_ID
						and RM.RECEIPT_DATE <= IsNull(@MRR_Date,getDate()) 
						--AND Item_Id = ISNULL(@ItemId,Item_ID)  
						--AND Warehouse_Id = ISNULL(@WarehouseId,Warehouse_Id)
						Group by Item_ID, Warehouse_ID 
						--	UNION ALL -- 'Warehouse movement Issue' Transfer Item Add
						--SELECT 'R' as Type, IsNull(SUM(Quantity),0) As Quantity,IsNull(Sum(Quantity*Unit_Price) + Sum(IsNull(Handling_Charges,0)),0) TotalPrice
						--	FROM receipt_detail RD 
						--JOIN receipt_MASTER RM ON RD.Receipt_Master_ID=RM.Receipt_Master_ID and RM.Is_Active=1
						-- and RM.RECEIPT_DATE BETWEEN @StartDate and @EndDate 
						--And RM.Document_ID = 43	And RM.Origin_Type = 'W' 
						--AND (RM.Checked_By<>'' and RM.Checked_By Is Not Null)  
						--And RM.RECEIPT_DATE <= IsNull(@MRR_Date,getDate())

						UNION ALL
						select 'I' as Type,IsNull(Sum(Quantity),0) As Quantity ,IsNull(Sum(Quantity * UnitPrice),0) TotalPrice,Item_ID,Warehouse_ID
						 from ISSUE_DETAIL ID 
						JOIN ISSUE_MASTER IM ON ID.Transaction_ID=IM.Transaction_ID 
						WHERE 1=1 
						AND IM.Is_Active=1 
						AND IM.ISSUE_DATE >= @StartDate   
						And IM.ISSUE_DATE <= IsNull(@MRR_Date,ISSUE_DATE) 
						AND Item_Id = Item_ID  
						AND IM.Branch_ID = @Property_ID
						AND Warehouse_Id = ISNULL(@Store_ID,Warehouse_Id)
						Group by Item_ID,Warehouse_ID

						--UNION ALL --'Warehouse movement Issue'
						--SELECT 'I' as Type, IsNull(Sum(Quantity),0) As Quantity,IsNull(Sum(Quantity * Unit_Price) + Sum(IsNull(Handling_Charges,0)),0) TotalPrice 
						--FROM receipt_detail RD 
						--JOIN receipt_MASTER RM ON RD.Receipt_Master_ID=RM.Receipt_Master_ID and RM.Is_Active=1 and RM.RECEIPT_DATE BETWEEN @StartDate and @EndDate 
						--AND RM.Document_ID = 43	And RM.Origin_Type = 'W' 
						--AND (RM.Checked_By<>'' and RM.Checked_By Is Not Null)  
						--AND RM.RECEIPT_DATE <= IsNull(@MRR_Date,RM.RECEIPT_DATE)

						UNION ALL 
						select 'F' as Type,Balance_Quantity,Balance_Quantity * isnull(Unit_Price,0) as TotalPrice,Item_ID ,Warehouse_ID from dbo.Financial_Year_Balance 
					   WHERE Balance_Date BETWEEN @StartDate AND @EndDate AND Property_ID = @Property_ID
					   --AND Warehouse_Id = ISNULL(@WarehouseId,Warehouse_Id)
					   --AND Item_Id = ISNULL(@ItemId,Item_ID)  
										)

						,CalculateUnit_Price as(  Select (sum(Case When Type='F' Then Quantity Else 0 End) + Sum(Case When Type='R' Then Quantity Else 0 End)) - Sum(Case When Type='I' Then Quantity Else 0 End)  as Total_Quantity
										   , (sum(Case When Type='F' Then TotalPrice Else 0 End) + Sum(Case When Type='R' Then TotalPrice Else 0 End)) - Sum(Case When Type='I' Then TotalPrice Else 0 End)  as Total_Price ,Item_ID,Warehouse_ID
									 from Unit_Price_DATA Group by Item_ID,Warehouse_ID)
				
				,GETALLDATA as(	
							SELECT 		  
						   ISIM.Name AS Item_Name,
						   ISIM.Item_ID,
						   sum(fyb.Balance_Quantity) as Balance_Quantity
				FROM SETUP_CATEGORY_MASTER scm 
				INNER JOIN INVENTORY_setup_item_master ISIM  
				ON SCM.Category_ID = ISIM.Category_ID
				LEFT JOIN Financial_Year_Balance fyb ON fyb.Item_ID = ISIM.Item_ID AND fyb.Warehouse_ID= @Store_ID AND fyb.Created_Date BETWEEN @StartDate AND @EndDate AND Property_ID = @Property_ID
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
											)

				 GROUP BY ISIM.Name,ISIM.Item_ID)
 

				SELECT 
				ROW_NUMBER() OVER( ORDER BY inv.Item_ID ASC) AS SNO,
				inv.Item_ID,
				inv.Name AS Item_Name,
				inv.Description,
				0 AS Quantity,
				ISNULL(Round(ss.Total_Price / (Case When ss.Total_Quantity = 0 Then 1 Else ss.Total_Quantity  End) ,2), 0) as Unit_Price,
				0 AS Total_Price,	
				CONVERT(VARCHAR(10),ISNUll(d.Balance_Quantity,0) + sum(ISNULL(cb.Receive_Quantity,0)) - SUM(ISNULL(cb.Issue_Quantity,0))) AS StockQty,
				inv.Measurement_Type AS Measurement_Type,
				CASE WHEN inv.Is_Store_Item = 1 THEN 'Stock' ELSE 'Direct' END AS [StockNonStock],
				CASE WHEN inv.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END AS Serialized,
				CASE WHEN inv.IsPerishable = 1 THEN 'Yes' ELSE 'No' END AS Perishable

				FROM GETALLDATA d
		
				LEFT JOIN CURRENT_BALANCE cb ON cb.Item_ID = d.Item_ID and cb.Warehouse_ID= @Store_ID AND cb.Created_Date < ISNUll(@MRR_Date,Getdate()) AND cb.Property_ID = @Property_ID
				INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = d.Item_ID
				LEFT JOIN CalculateUnit_Price ss ON ss.Item_ID  = cb.Item_ID and ss.Warehouse_ID = cb.Warehouse_ID
				WHERE 1=1
				AND inv.IsPerishable = 1
				AND inv.Is_Active = 1

				GROUP BY 
							inv.Item_ID
						,	inv.Description
						,	inv.Name
						,	inv.Measurement_Type 
						,	d.Balance_Quantity
						,	ss.Total_Quantity
						,   ss.Total_Price
						,	inv.Is_Store_Item
						,	inv.Is_Serialized
						,	inv.IsPerishable

				ORDER BY 
							inv.Item_ID
						,	Item_Name
			 			 
	 
		END

END