IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEM_AS_PER_DEPARTMENT_ISSUANCE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEM_AS_PER_DEPARTMENT_ISSUANCE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

ZA = Zuhair Ali
AA = Azhar Ayoub

<ChangeLog>

Change No:		Date:				Author:			Description:                          
_________		___________			_______			__________________________
  001			10-06-2020			  AA				Created.

</ChangeLog>

********************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEM_AS_PER_DEPARTMENT_ISSUANCE]
 
	 @WareHouse_ID			INT 
	,@Issue_Date            Datetime
	,@Department_ID         INT
	,@Employee_ID           INT
AS
BEGIN
	DECLARE 
		@Start_Date_Current_Month				DATETIME
,		@Start_Date_Previous_Month				DATETIME
,		@End_Date_Previous_Month				DATETIME
,       @Property_ID                            INT

SELECT @Property_ID = Branch_Id 
from SETUP_EMPLOYEE_PERSONAL_MASTER
where Employee_ID= @Employee_ID

		SELECT @Start_Date_Previous_Month = DATEADD(mm, DATEDIFF(mm, 0, DATEADD(MONTH, -1, CONVERT(DATE, @Issue_Date))), 0)
		
		SELECT @End_Date_Previous_Month = DATEADD (dd, -1, DATEADD(mm, DATEDIFF(mm, 0, DATEADD(MONTH, -1, CONVERT(DATE, @Issue_Date))) + 1, 0))

		SELECT @Start_Date_Current_Month = DATEADD(mm, DATEDIFF(mm, 0, @Issue_Date), 0)
		
		;WITH OpeningStock AS ( -- GET PREVIOUS MONTH OPENIN STOCK

								SELECT 
								ISD.Item_ID
							,	ISNULL(SUM(Stock_Quantity),0) AS Stock_Quantity -- for opening stock
							FROM DEPARTMENT_INVENTORY_STOCK_DETAIL ISD
							INNER JOIN DEPARTMENT_INVENTORY_STOCK_MASTER ISM ON ISM.Stock_ID = ISD.Stock_ID
							INNER JOIN INVENTORY_setup_item_master IM ON IM.Item_ID = ISD.Item_ID AND im.Is_Active = 1
							INNER JOIN SETUP_CATEGORY_MASTER IG ON IG.Category_ID = IM.Category_ID
							INNER JOIN SETUP_CATEGORY_MASTER MG ON MG.Category_ID = IG.Root_Category_ID
							INNER JOIN SETUP_CATEGORY_MASTER OG ON OG.Category_ID = MG.Root_Category_ID
							INNER JOIN SETUP_WAREHOUSE_DETAIL SWD ON SWD.Category_ID = OG.Category_ID
							INNER JOIN setup_warehouse_master SWM ON SWM.Warehouse_ID = SWD.Warehouse_ID  AND SWM.Warehouse_ID = @WareHouse_ID AND SWM.Branch_Id = @Property_ID
							WHERE 1=1
							AND CONVERT(DATE,ISM.Stock_Date) BETWEEN CONVERT(DATE,@Start_Date_Previous_Month) AND CONVERT(DATE,@End_Date_Previous_Month)							
							AND ISM.Is_Active = 1
							AND ISM.Is_Closed = 1
							AND ISM.Property_ID = @Property_ID
							AND ISM.Department_ID = @Department_ID
							
							GROUP BY ISD.Item_ID
	                       ),
						  
						  Issue_Qty AS
						  (

							SELECT
							ID.Item_ID
						,	SUM(ID.Quantity) AS Issued_Qty
							FROM ISSUE_DETAIL ID
							INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
							WHERE 1=1
							AND (IM.Warehouse_ID = @WareHouse_ID)
							AND IM.Branch_ID = @Property_ID
							AND (Checked_By IS NOT NULL AND Checked_By  <> '')
							AND IM.Is_Active  = 1
							AND IM.Document_ID = 3
							AND im.Issue_ID   = @Department_ID
							AND im.Issue_Type = 'D'
							AND CONVERT(DATE,Issue_Date) BETWEEN CONVERT(DATE,@Start_Date_Current_Month) AND CONVERT(DATE,@Issue_Date)
							GROUP BY ID.Item_ID
						  )

							SELECT
							ISM.Item_ID
						,	ISNULL(IQ.Issued_Qty,0.00) AS Issue_Quantity
						,	ISNULL(OS.Stock_Quantity,0.00) AS Current_Month_Opening_Stock
						,	ISM.Name AS Item_Name
						,	ISM.Name AS Item_Detail
							FROM INVENTORY_setup_item_master ISM
							LEFT JOIN Issue_Qty IQ ON IQ.Item_ID = ISM.Item_ID
							LEFT JOIN OpeningStock OS ON OS.Item_ID = ISM.Item_ID
							WHERE 1=1
							AND (IQ.Issued_Qty > 0.00 OR OS.Stock_Quantity > 0.00)
							ORDER BY Item_Name

 
END
