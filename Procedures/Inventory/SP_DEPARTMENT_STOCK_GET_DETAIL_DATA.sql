IF OBJECTPROPERTY(OBJECT_ID('SP_DEPARTMENT_STOCK_GET_DETAIL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_DEPARTMENT_STOCK_GET_DETAIL_DATA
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

CREATE PROCEDURE [dbo].[SP_DEPARTMENT_STOCK_GET_DETAIL_DATA]

	@Stock_ID BIGINT
,	@Session_ID	NVARCHAR(MAX)
,	@Checked BIT
AS

BEGIN

DECLARE @BalanceDate							DATETIME
,		@Start_Date_Current_Month				DATETIME
,		@Start_Date_Previous_Month				DATETIME
,		@End_Date_Previous_Month				DATETIME
,		@Department_ID							BIGINT
,		@Property_ID							BIGINT	

IF @Checked = 0
BEGIN

		SELECT @BalanceDate = Stock_Date FROM DEPARTMENT_INVENTORY_STOCK_MASTER WHERE Stock_ID = @Stock_ID AND Is_Active = 1
		SELECT @Start_Date_Current_Month = DATEADD(mm, DATEDIFF(mm, 0, @BalanceDate), 0)
		SELECT @Start_Date_Previous_Month = DATEADD(mm, DATEDIFF(mm, 0, DATEADD(MONTH, -1, CONVERT(DATE, @BalanceDate))), 0)
		SELECT @End_Date_Previous_Month = DATEADD (dd, -1, DATEADD(mm, DATEDIFF(mm, 0, DATEADD(MONTH, -1, CONVERT(DATE, @BalanceDate))) + 1, 0))
		SELECT @Department_ID = Department_ID FROM DEPARTMENT_INVENTORY_STOCK_MASTER WHERE Stock_ID = @Stock_ID AND Is_Active = 1
		SELECT @Property_ID = Property_ID FROM DEPARTMENT_INVENTORY_STOCK_MASTER WHERE Stock_ID = @Stock_ID AND Is_Active = 1

		DELETE DEPARTMENT_INVENTORY_STOCK_DETAIL_TEMP
		WHERE 1=1
		AND Stock_ID = @Stock_ID

		;WITH OpeningStock AS (

				SELECT DISTINCT
				ISD.Item_ID
			,	ISNULL(SUM(Stock_Quantity),0) AS Stock_Quantity
				FROM DEPARTMENT_INVENTORY_STOCK_DETAIL ISD
				INNER JOIN DEPARTMENT_INVENTORY_STOCK_MASTER ISM ON ISM.Stock_ID = ISD.Stock_ID
				INNER JOIN INVENTORY_setup_item_master IM ON ISD.Item_ID = IM.Item_ID
				WHERE 1=1
				AND CONVERT(DATE,ISM.Stock_Date) BETWEEN CONVERT(DATE,@Start_Date_Previous_Month) AND CONVERT(DATE,@End_Date_Previous_Month)
				AND ISM.Is_Active = 1
				AND ISM.Is_Closed = 1			
				AND ISM.Department_ID = @Department_ID
				AND ISM.Property_ID = @Property_ID
				GROUP BY ISD.Item_ID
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

					INSERT INTO DEPARTMENT_INVENTORY_STOCK_DETAIL_TEMP
					
					(

					[Stock_ID],
					[Item_ID],
					[Opening_Balance],
					[Issued_Quantity],
					[Stock_Quantity],
					[Unit_Price],
					[Total_Amount],
					[Session_ID]

					)
					
					SELECT
					Stock_ID,
					DSD.Item_ID,
					CONVERT(DECIMAL(18,2),ISNULL(OS.Stock_Quantity,0.00)) AS Opening_Balance,
					CONVERT(DECIMAL(18,2),ISNULL(IQ.Issue_Quantity,0.00)) AS Issued_Qty,
					DSD.Stock_Quantity,
					Unit_Price,
					(Unit_Price * DSD.Stock_Quantity),
					@Session_ID

					FROM DEPARTMENT_INVENTORY_STOCK_DETAIL DSD
					LEFT JOIN OpeningStock OS ON DSD.Item_ID = OS.Item_ID
					LEFT JOIN Issued_Qty IQ ON IQ.Item_ID = DSD.Item_ID
					WHERE 1=1
					AND Stock_ID = @Stock_ID
END

END
