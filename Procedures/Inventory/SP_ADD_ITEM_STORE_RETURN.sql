IF OBJECTPROPERTY(object_id('SP_ADD_ITEM_STORE_RETURN'), N'IsProcedure') = 1
DROP PROCEDURE SP_ADD_ITEM_STORE_RETURN
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to add item in store return.

ZA = ZUHAIR ALI

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       22-01-2021       ZA			  Created.                
   
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_ADD_ITEM_STORE_RETURN]
(
		@Item_ID				NVARCHAR(MAX)
  ,		@Return_Qty				DECIMAL(18,2)
  ,		@Unit_Price				DECIMAL(18,2)
  ,		@p_RECEIPT_DETAIL		RECEIPT_DETAIL READONLY
)
     
AS
							SELECT
							ROW_NUMBER() OVER(ORDER BY @Item_ID) AS  UniqueID 
					 ,      ROW_NUMBER() OVER(ORDER BY @Item_ID) AS  SNo        
					 ,		CASE WHEN ISM.Is_Serialized = 1 THEN 'Yes' ELSe 'No' END AS Is_Serialized
					 ,		@Item_ID AS Item_ID    
					 ,		0 as Ordered_Quantity 
					 ,		ISM.Name as Item_Name
					 ,		CASE WHEN ISNULL(ISM.Is_Store_Item,0) = 1 THEN 'Stock' ELSE 'Non-Stock' END AS Stock_Item
					 ,		ISM.Description 
					 ,		CAST(@Unit_Price AS DECIMAL(18,2)) AS Unit_Price
					 ,		CAST(@Return_Qty AS DECIMAL(18,2)) * CAST(@Unit_Price AS DECIMAL(18,2)) AS Total_Value
					 ,		0.00  AS POBalanceQty 
					 ,		@Return_Qty AS iReceived_Qty
					 ,		'' Serial_No
					 ,		0.00 Tolerance_Qty
					 ,		0.00 AS Rejected_Qty
					 ,		0.00 as GstTax
					 ,		'' AS Remarks
					 ,		0.00 AS TotalPer
					 ,		0.00 AS TotalTaxValue					 
					 ,		ISM.Measurement_Type
					 ,		'' Manufacturing_Date
					 ,		'' Expiry_Date
					 ,		'' Warranty_Period
					 ,		'' AS Category_Name
					 ,		0 AS iPO_Item_Detail_ID
					 ,		'' AS i_PO_Transaction_ID

							 FROM INVENTORY_setup_item_master ISM
							 WHERE ISM.Item_ID = @Item_ID					 						 

GO