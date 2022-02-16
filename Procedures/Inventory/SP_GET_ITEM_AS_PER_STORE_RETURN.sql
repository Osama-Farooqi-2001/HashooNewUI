IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEM_AS_PER_STORE_RETURN'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEM_AS_PER_STORE_RETURN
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
  001			29-12-2020			  ZA				Created.

</ChangeLog>

********************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEM_AS_PER_STORE_RETURN] 
 
		@Receipt_Date			DATETIME
	,	@Department_ID			INT
	,	@Employee_ID			INT
	,	@Transaction_ID			NVARCHAR(30)

AS
BEGIN

		DECLARE 
		@Start_Date_Current_Month				DATETIME
,		@Start_Date_Previous_Month				DATETIME
,		@End_Date_Previous_Month				DATETIME
,       @Property_ID                            INT
,		@WareHouse_ID							INT 

		SELECT @Property_ID = Branch_Id 
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE Employee_ID= @Employee_ID

		SELECT @WareHouse_ID = Warehouse_ID
		FROM ISSUE_MASTER
		WHERE 1=1
		AND Transaction_ID = @Transaction_ID

		SELECT @Start_Date_Previous_Month = DATEADD(mm, DATEDIFF(mm, 0, DATEADD(MONTH, -1, CONVERT(DATE, @Receipt_Date))), 0)
		
		SELECT @End_Date_Previous_Month = DATEADD (dd, -1, DATEADD(mm, DATEDIFF(mm, 0, DATEADD(MONTH, -1, CONVERT(DATE, @Receipt_Date))) + 1, 0))

		SELECT @Start_Date_Current_Month = DATEADD(mm, DATEDIFF(mm, 0, @Receipt_Date), 0)
				
						  
					;WITH Issue_Qty AS
						  (

							SELECT
							ID.Item_ID
						,	SUM(ID.Quantity) AS Issued_Qty
						,	ID.ID
							FROM ISSUE_DETAIL ID
							INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
							WHERE 1=1
							AND (IM.Warehouse_ID = @WareHouse_ID)
							AND IM.Branch_ID = @Property_ID
							AND (Checked_By IS NOT NULL OR Checked_By  <> '')
							AND im.Is_Active  = 1
							AND IM.Document_ID = 3
							AND im.Issue_ID   = @Department_ID
							AND im.Issue_Type = 'D'
							AND IM.Transaction_ID = @Transaction_ID
							--AND CONVERT(DATE,Issue_Date) BETWEEN CONVERT(DATE,@Start_Date_Current_Month) AND CONVERT(DATE,@Receipt_Date)
							GROUP BY ID.Item_ID, ID.ID
						  ),

						  PreviousStoreReturnQty AS
						  (

						  	SELECT
							RD.Item_ID
						,	SUM(RD.Quantity) AS Receipt_Qty
							FROM RECEIPT_DETAIL RD
							INNER JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
							WHERE 1=1
							AND (RM.Warehouse_ID = @WareHouse_ID)
							AND (RM.Branch_ID = @Property_ID)
							--AND (Checked_By IS NULL OR Checked_By = '')
							AND RM.Is_Active  = 1
							AND RM.Origin_ID   = @Department_ID
							AND RM.DocumentTR_ID = 'Store Return'
							AND RM.Issue_Note_Transaction_ID = @Transaction_ID
							--AND CONVERT(DATE,Receipt_Date) BETWEEN CONVERT(DATE,@Start_Date_Current_Month) AND CONVERT(DATE,@Receipt_Date)
							GROUP BY RD.Item_ID

						  )


							SELECT
							ISM.Item_ID
						,	ISNULL(IQ.Issued_Qty,0.00) - ISNULL(PRQ.Receipt_Qty,0.00) AS Issue_Quantity						
						,	ISNULL(PRQ.Receipt_Qty,0.00) AS PreviousReceiptQty
						,	ISM.Name AS Item_Name
						,	ISM.Name AS Item_Detail
						,	IQ.ID AS IN_Detail_ID
							FROM INVENTORY_setup_item_master ISM
							LEFT JOIN Issue_Qty IQ ON IQ.Item_ID = ISM.Item_ID							
							LEFT JOIN PreviousStoreReturnQty PRQ ON PRQ.Item_ID = ISM.Item_ID
							WHERE 1=1
							AND (IQ.Issued_Qty > 0.00)
							ORDER BY Item_Name		


							SELECT Warehouse_ID 
							FROM ISSUE_MASTER
							WHERE 1=1
							AND Transaction_ID = @Transaction_ID
END