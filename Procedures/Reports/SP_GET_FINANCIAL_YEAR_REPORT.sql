
IF OBJECTPROPERTY(OBJECT_ID('SP_GET_FINANCIAL_YEAR_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_FINANCIAL_YEAR_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create Procedure to Get Financial Year Report.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-06-2018      ZA			  Created.              

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_FINANCIAL_YEAR_REPORT]
(

		@Financial_Year_Date VARCHAR(50)
	,	@ItemID NVARCHAR(MAX)
	,	@Root_Category_ID INT
	,	@Property_ID INT
)
 
AS 
;With GetCategoryData as(SELECT Category_ID
							 FROM SETUP_CATEGORY_MASTER
							 WHERE 1=1
							 AND category_ID IN	(SELECT Category_ID
											     FROM SETUP_CATEGORY_MASTER
										         WHERE 1=1
										         AND Root_Category_ID IN (SELECT Category_ID
																			FROM SETUP_CATEGORY_MASTER
																		  WHERE Root_Category_ID  in (

																				SELECT Category_ID
																				FROM SETUP_CATEGORY_MASTER
																				WHERE 1=1
																			    AND (Category_ID =  @Root_Category_ID OR @Root_Category_ID = 0)) )
																			     UNION ALL
																				SELECT Category_ID
																				FROM SETUP_CATEGORY_MASTER
																				WHERE Root_Category_ID  in (

																				SELECT Category_ID
																				FROM SETUP_CATEGORY_MASTER
																				WHERE 1=1
																				AND (Category_ID =  @Root_Category_ID OR @Root_Category_ID = 0))  
																				UNION ALL 
																				SELECT Category_ID
																				FROM SETUP_CATEGORY_MASTER
																				WHERE (Category_ID =  @Root_Category_ID OR @Root_Category_ID = 0)))

	
	SELECT DISTINCT
	r.Financial_Year_Balance_ID AS ID
,	BM.Branch_Name
,	i.Item_ID
,	r.Item_ID
,	i.Name
,	CASE WHEN FD.Serial_No IS NULL THEN '' ELSE FD.Serial_No END AS Serial_No
,	CASE WHEN FD.Serial_No IS NULL THEN r.Balance_Quantity ELSE 1 END AS Quantity
,	ISNULL(r.Unit_Price,0) AS 'Unit_Price'
,	i.Measurement_Type 
,	(CASE WHEN FD.Serial_No IS NULL THEN r.Balance_Quantity ELSE 1 END) * IsNull(r.Unit_Price,0) AS Total_Price
,	N.Nature
,	r.Status_ID
,	w.Warehouse_Name 

	FROM Financial_Year_Balance r
	LEFT JOIN FINANCIAL_YEAR_BALANCE_DETAIL1 FD ON FD.Financial_Year_Balance_ID = r.Financial_Year_Balance_ID
	INNER JOIN setup_warehouse_master w ON r.Warehouse_ID = w.Warehouse_ID
	INNER JOIN SETUP_BRANCH_MASTER BM ON BM.Branch_ID = w.Branch_Id
	LEFT JOIN setup_nature_master N  ON N.Nature_ID = r.Item_Nature_ID
	LEFT JOIN INVENTORY_setup_item_master i ON i.Item_ID = r.Item_ID 
	WHERE 1=1 
	AND (Convert(date,r.Balance_Date) = @Financial_Year_Date OR @Financial_Year_Date = Getdate())
	AND (r.Item_ID = @ItemID OR @ItemID IS NULL OR @ItemID = '-1')
	AND (r.Property_ID = @Property_ID OR @Property_ID = -1)
	--AND r.Item_ID IN (SELECT ITEM_ID FROM inventory_setup_item_master WHERE Category_ID IN (SELECT Category_ID FROM dbo.GET_ITEM_CATEGORY_ALL(@Root_Category_ID)))
	AND i.Category_ID in (select Category_ID from GetCategoryData )
	ORDER BY r.Item_ID