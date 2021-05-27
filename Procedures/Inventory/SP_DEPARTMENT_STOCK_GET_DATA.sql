IF OBJECTPROPERTY(OBJECT_ID('SP_DEPARTMENT_STOCK_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_DEPARTMENT_STOCK_GET_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Department Stock Data.

AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       06-11-2019       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_DEPARTMENT_STOCK_GET_DATA]

	@Stock_ID BIGINT

AS

BEGIN

		DECLARE 
		@Start_Date_Current_Month				DATETIME
,		@Start_Date_Previous_Month				DATETIME
,		@End_Date_Previous_Month				DATETIME
,		@Department_ID							BIGINT
,		@Property_ID							BIGINT		
,		@BalanceDate							DATETIME
,		@Is_Closed								BIT

		SELECT @BalanceDate = Stock_Date FROM DEPARTMENT_INVENTORY_STOCK_MASTER WHERE Stock_ID = @Stock_ID AND Is_Active = 1
		SELECT @Is_Closed = Is_Closed FROM DEPARTMENT_INVENTORY_STOCK_MASTER WHERE Stock_ID = @Stock_ID AND Is_Active = 1
		
		SELECT @Start_Date_Current_Month = DATEADD(mm, DATEDIFF(mm, 0, @BalanceDate), 0)
		SELECT @Start_Date_Previous_Month = DATEADD(mm, DATEDIFF(mm, 0, DATEADD(MONTH, -1, CONVERT(DATE, @BalanceDate))), 0)
		SELECT @End_Date_Previous_Month = DATEADD (dd, -1, DATEADD(mm, DATEDIFF(mm, 0, DATEADD(MONTH, -1, CONVERT(DATE, @BalanceDate))) + 1, 0))
		
		SELECT @Department_ID = Department_ID FROM DEPARTMENT_INVENTORY_STOCK_MASTER WHERE Stock_ID = @Stock_ID AND Is_Active = 1
		SELECT @Property_ID = Property_ID FROM DEPARTMENT_INVENTORY_STOCK_MASTER WHERE Stock_ID = @Stock_ID AND Is_Active = 1


		SELECT
		Stock_ID
	,	Department_ID
	,	Property_ID
	,	Prepared_By_ID
	,	CONVERT(VARCHAR(10), Stock_Date, 103) AS Stock_Date
	,	Is_Closed
	,	Comments
		FROM DEPARTMENT_INVENTORY_STOCK_MASTER
		WHERE 1=1
		AND Stock_ID = @Stock_ID

--IF @Is_Closed = 1 OR @Is_Closed = 0
--	BEGIN

			;WITH OpeningStock AS (

				SELECT DISTINCT
				ISD.Item_ID
			,	ISNULL(SUM(ISD.Stock_Quantity),DSDT.Stock_Quantity) AS Stock_Quantity
				FROM DEPARTMENT_INVENTORY_STOCK_DETAIL ISD
				INNER JOIN DEPARTMENT_INVENTORY_STOCK_MASTER ISM ON ISM.Stock_ID = ISD.Stock_ID
				LEFT JOIN DEPARTMENT_INVENTORY_STOCK_DETAIL_TEMP DSDT ON DSDT.Stock_ID = ISM.Stock_ID
				INNER JOIN INVENTORY_setup_item_master IM ON ISD.Item_ID = IM.Item_ID
				WHERE 1=1
				AND CONVERT(DATE,ISM.Stock_Date) BETWEEN CONVERT(DATE,@Start_Date_Previous_Month) AND CONVERT(DATE,@End_Date_Previous_Month)
				AND ISM.Is_Active = 1
				AND ISM.Is_Closed = 1			
				AND ISM.Department_ID = @Department_ID
				AND ISM.Property_ID = @Property_ID
				--AND ISM.Stock_ID = @Stock_ID
				GROUP BY ISD.Item_ID, DSDT.Stock_Quantity
			),

			Issued_Qty AS (

				SELECT DISTINCT
				ID.Item_ID
			,	ISNULL(SUM(CB.Issue_Quantity),0) AS Issue_Quantity
				FROM ISSUE_DETAIL ID
				INNER JOIN ISSUE_MASTER IMS ON IMS.Transaction_ID = ID.Transaction_ID
				INNER JOIN SETUP_DEPARTMENT_MASTER DM ON DM.Department_ID = IMS.Issue_ID AND IMS.Issue_Type = 'D'
				INNER JOIN INVENTORY_setup_item_master IM ON ID.Item_ID = IM.Item_ID
				INNER JOIN CURRENT_BALANCE CB ON CB.Item_ID = ID.Item_ID AND CB.Transaction_ID = IMS.Transaction_ID AND CB.Property_ID = @Property_ID
				WHERE 1=1
				AND CONVERT(DATE,CB.Created_Date) BETWEEN CONVERT(DATE,@Start_Date_Current_Month) AND CONVERT(DATE,@BalanceDate)
				AND IMS.Is_Active = 1
				AND IMS.Branch_ID = @Property_ID			
				AND IMS.Issue_ID = @Department_ID
				GROUP BY ID.Item_ID
			)

			SELECT
			ROW_NUMBER()OVER(ORDER BY ISM.Name ASC) AS SNo
		,	SCM.Category_Name AS Item_Group
		,	DSD.Item_ID
		,	ISM.Name AS Item_Name
		,	CONVERT(DECIMAL(18,2),ISNULL(OS.Stock_Quantity,ISNULL(DSDT.Opening_Balance,0.00))) AS Opening_Balance
		,	CONVERT(DECIMAL(18,2),ISNULL(IQ.Issue_Quantity,0.00)) AS Issued_Qty
		,	CONVERT(DECIMAL(18,2),ISNULL(DSD.Stock_Quantity,0.00)) AS Unconsumed_Qty
		,	ISM.Measurement_Type AS UoM
		,	CONVERT(DECIMAL(18,2),ISNULL(DSD.Unit_Price,0.00)) AS Unit_Price
		,	CONVERT(DECIMAL(18,2),ISNULL((DSD.Unit_Price * DSD.Stock_Quantity),0.00)) AS Total_Price
			FROM DEPARTMENT_INVENTORY_STOCK_DETAIL DSD
			INNER JOIN DEPARTMENT_INVENTORY_STOCK_MASTER DSM ON DSM.Stock_ID = DSD.Stock_ID
			LEFT JOIN DEPARTMENT_INVENTORY_STOCK_DETAIL_TEMP DSDT ON DSDT.Stock_ID = DSM.Stock_ID AND DSDT.Item_ID = DSD.Item_ID
			INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = DSD.Item_ID
			INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = ISM.Category_ID
			LEFT JOIN OpeningStock OS ON OS.Item_ID = DSD.Item_ID
			LEFT JOIN Issued_Qty IQ ON IQ.Item_ID = DSD.Item_ID
			WHERE 1=1
			AND DSD.Stock_ID = @Stock_ID
			AND DSM.Is_Active = 1
			ORDER BY SCM.Category_Name, ISM.Name
	--END
END
