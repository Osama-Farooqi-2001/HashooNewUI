IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEM_DETAIL_UNSTOCK'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEM_DETAIL_UNSTOCK
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get excel data for stock on hand

ZA = ZUHAIR ALI

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       11-04-2019       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEM_DETAIL_UNSTOCK]

		@Category_ID			BIGINT
,		@BalanceDate			DATETIME
,		@Property_ID			BIGINT
,		@Stock_ID				BIGINT
,		@Department_ID			BIGINT
,		@Session_ID				NVARCHAR(MAX)

AS

BEGIN

		DECLARE 
		@Start_Date_Current_Month				DATETIME
,		@Start_Date_Previous_Month				DATETIME
,		@End_Date_Previous_Month				DATETIME
,		@Start_Date_Last_Threee_Previous_Month	DATETIME
,		@Warehouse_ID							INT

		SELECT @Warehouse_ID = SWM.Warehouse_ID FROM setup_warehouse_master SWM INNER JOIN SETUP_WAREHOUSE_DETAIL SWD ON SWD.Warehouse_ID = SWM.Warehouse_ID WHERE Branch_Id = @Property_ID AND SWD.Category_ID = @Category_ID
	 
		SELECT @Start_Date_Current_Month = DATEADD(mm, DATEDIFF(mm, 0, @BalanceDate), 0)

		SELECT @Start_Date_Previous_Month = DATEADD(mm, DATEDIFF(mm, 0, DATEADD(MONTH, -1, CONVERT(DATE, @BalanceDate))), 0)
		
		SELECT @End_Date_Previous_Month = DATEADD (dd, -1, DATEADD(mm, DATEDIFF(mm, 0, DATEADD(MONTH, -1, CONVERT(DATE, @BalanceDate))) + 1, 0))

IF @Stock_ID = 0 -- For Create Transaction

   BEGIN

	;WITH OpeningStock AS ( -- for previous month 

							SELECT 
								ISD.Item_ID
							,	ISNULL(SUM(Stock_Quantity),0) AS Stock_Quantity -- for opening stock
							FROM DEPARTMENT_INVENTORY_STOCK_DETAIL ISD
							INNER JOIN DEPARTMENT_INVENTORY_STOCK_MASTER ISM ON ISM.Stock_ID = ISD.Stock_ID
							INNER JOIN INVENTORY_setup_item_master IM ON ISD.Item_ID = IM.Item_ID AND im.Is_Active = 1
							INNER JOIN SETUP_CATEGORY_MASTER IG ON IG.Category_ID = IM.Category_ID
							INNER JOIN SETUP_CATEGORY_MASTER MG ON MG.Category_ID = IG.Root_Category_ID
							INNER JOIN SETUP_CATEGORY_MASTER OG ON OG.Category_ID = MG.Root_Category_ID
							WHERE 1=1
							AND CONVERT(DATE,ISM.Stock_Date) BETWEEN CONVERT(DATE,@Start_Date_Previous_Month) AND CONVERT(DATE,@End_Date_Previous_Month)
							AND OG.Category_ID = @Category_ID
							AND ISM.Is_Active = 1
							AND ISM.Is_Closed = 1
							AND ISM.Property_ID = @Property_ID
							AND ISM.Department_ID = @Department_ID
							GROUP BY ISD.Item_ID
	                       ),

	Issued_Qty AS	( -- for current month

						SELECT 
								ID.Item_ID
							,	ISNULL(SUM(ID.Quantity),0) AS Issue_Quantity
						FROM ISSUE_DETAIL ID
						INNER JOIN ISSUE_MASTER IMS ON IMS.Transaction_ID = ID.Transaction_ID
						WHERE 1=1
						AND CONVERT(DATE,IMS.Issue_Date) BETWEEN CONVERT(DATE,@Start_Date_Current_Month) AND CONVERT(DATE,@BalanceDate)
						AND (IMS.Warehouse_ID = @Warehouse_ID)
						AND (IMS.Is_Active = 1)
						AND (IMS.Issue_ID = @Department_ID)
						AND (IMS.Issue_Type = 'D')
						AND (IMS.Document_ID = 3)
						AND (IMS.Branch_ID = @Property_ID)
						AND (IMS.Is_Active = 1)
						AND (Checked_By <> '' OR Checked_By IS NOT NULL)
						GROUP BY ID.Item_ID
	                  )

  , GetLastIssueNoteIDs AS
					  (
						SELECT
						MAX(ID.ID) AS Issue_Detail_ID
					,	ID.Item_ID
						FROM ISSUE_DETAIL ID
						INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
						WHERE 1=1
						AND (IM.Is_Active = 1)
						AND (IM.Warehouse_ID = @Warehouse_ID)
						AND (Checked_By <> '' OR Checked_By IS NOT NULL)
						AND (IM.Issue_ID = @Department_ID)
						AND (IM.Issue_Type = 'D')
						AND (IM.Branch_ID = @Property_ID)
						AND (IM.Document_ID = 3)
						AND (ID.UnitPrice > 0.00)
						GROUP BY ID.Item_ID
					  )

 , GetLastIssueNoteUnitPrice AS
					  (

						SELECT 
						ID.UnitPrice
					,	ID.Item_ID
						FROM ISSUE_DETAIL ID
						INNER JOIN GetLastIssueNoteIDs LIN ON LIN.Issue_Detail_ID = ID.ID
						INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
					  	WHERE 1=1
						AND (IM.Is_Active = 1)
						AND (IM.Warehouse_ID = @Warehouse_ID)
						AND (Checked_By <> '' OR Checked_By IS NOT NULL)
						AND (IM.Issue_ID = @Department_ID)
						AND (IM.Issue_Type = 'D')
						AND (IM.Branch_ID = @Property_ID)
						AND (IM.Document_ID = 3)
						AND (ID.UnitPrice > 0.00)

					  )

 , GetCurrentMonthDepartmentStock AS (SELECT sdst.Item_ID FROM DEPARTMENT_INVENTORY_STOCK_DETAIL sdst 
												INNER JOIN DEPARTMENT_INVENTORY_STOCK_MASTER dism ON dism.Stock_ID = sdst.Stock_ID
												INNER JOIN INVENTORY_setup_item_master IM ON sdst.Item_ID = IM.Item_ID 
												INNER JOIN SETUP_CATEGORY_MASTER IG ON IG.Category_ID = IM.Category_ID
												INNER JOIN SETUP_CATEGORY_MASTER MG ON MG.Category_ID = IG.Root_Category_ID
												INNER JOIN SETUP_CATEGORY_MASTER OG ON OG.Category_ID = MG.Root_Category_ID
												where 1=1
												and Stock_Date BETWEEN @Start_Date_Current_Month and EOMONTH(@BalanceDate)
												and Department_ID=  @Department_ID
												and OG.Category_ID = @Category_ID
												and dism.Property_ID = @Property_ID
											    AND im.Is_Active = 1
												and dism.Is_Active= 1)
		,FInalQuery	 as	(SELECT  DISTINCT
							
							CM.Category_Name AS Item_Group
						,	ISM.Measurement_Type AS UoM
						,	ISM.Item_ID
						,	ISM.Name AS 'Item_Name'
						,	CONVERT(DECIMAL(18,2),ISNULL(OS.Stock_Quantity,0)) AS 'Opening_Balance'
						,	CONVERT(DECIMAL(18,2),ISNULL(IQ.Issue_Quantity,0)) AS 'Issued_Qty'
						,	0.00 AS 'Unconsumed_Qty'
						,   CONVERT(DECIMAL(18,2),ISNULL(LIN.UnitPrice,0.00)) AS 'Unit_Price' --CONVERT(DECIMAL(18,2),dbo.GET_AVG_UNIT_PRICE(ISM.Item_ID, @BalanceDate, swd.Warehouse_ID, GETDATE())) AS 'Unit_Price'
						,	0.00 AS 'Total_Price'
						,   swm.warehouse_id
				FROM 
				INVENTORY_setup_item_master ISM
				INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
				INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
				INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID 
				INNER JOIN SETUP_WAREHOUSE_DETAIL swd on swd.Category_ID = SCMM.Category_ID
				INNER JOIN setup_warehouse_master swm on swm.Warehouse_ID = swd.Warehouse_ID		AND		Branch_Id = @Property_ID
				LEFT JOIN OpeningStock OS ON OS.Item_ID = ISM.Item_ID
				LEFT JOIN Issued_Qty IQ ON IQ.Item_ID = ISM.Item_ID
				LEFT JOIN GetLastIssueNoteUnitPrice LIN ON LIN.Item_ID = ISM.Item_ID
				LEFT JOIN ISSUE_DETAIL id ON id.Item_ID=  ISM.Item_ID
				LEFT JOIN ISSUE_MASTER IM ON im.Transaction_ID =id.Transaction_ID	
				WHERE 1=1
				AND SCMM.Category_ID = @Category_ID
				AND IM.Issue_ID		= @Department_ID
				AND IM.Branch_ID	= @Property_ID 
				and Issue_Type		= 'D'
				--AND ISM.Is_Active	= 1 
				AND IM.Is_Active	= 1
				AND (Checked_By <> '' AND Checked_By is not null) 
				AND ISM.Item_ID NOT IN (select Item_ID from DEPARTMENT_INVENTORY_STOCK_DETAIL_TEMP WHERE Session_ID =  @Session_ID)

				AND ism.Item_ID NOT IN (select Item_ID from GetCurrentMonthDepartmentStock)
										 
			 
	
				UNION ALL

				SELECT DISTINCT
				
				IG.Category_Name AS Item_Group
			,	ISM.Measurement_Type AS UoM
			,	ISM.Item_ID
			,	ISM.Name AS 'Item_Name'
			,	CONVERT(DECIMAL(18,2),ISNULL(ISDT.Opening_Balance,0)) AS 'Opening_Balance'
			,	CONVERT(DECIMAL(18,2),ISNULL(ISDT.Issued_Quantity,0)) AS 'Issued_Qty'
			,	CONVERT(DECIMAL(18,2),ISNULL(ISDT.Stock_Quantity,0.00)) AS 'Unconsumed_Qty'
			,	CONVERT(DECIMAL(18,2),ISNULL(ISDT.Unit_Price,0.00)) AS 'Unit_Price'
			,	CONVERT(DECIMAL(18,2),ISNULL(ISDT.Total_Amount,0.00)) AS 'Total_Price'
			,   swm.warehouse_id
				FROM DEPARTMENT_INVENTORY_STOCK_DETAIL_TEMP ISDT
				INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = ISDT.Item_ID
				INNER JOIN SETUP_CATEGORY_MASTER IG ON IG.Category_ID = ISM.Category_ID
				INNER JOIN SETUP_CATEGORY_MASTER MG ON MG.Category_ID = IG.Root_Category_ID
				INNER JOIN SETUP_CATEGORY_MASTER OG ON OG.Category_ID = MG.Root_Category_ID
				INNER JOIN SETUP_WAREHOUSE_DETAIL swd on swd.Category_ID = OG.Category_ID				
				INNER JOIN setup_warehouse_master swm on swm.Warehouse_id = swd.warehouse_id AND swm.branch_id = @Property_ID
				WHERE 1=1
				AND ISDT.Session_ID = @Session_ID
				AND OG.Category_ID = @Category_ID)

				--select ROW_NUMBER()OVER(ORDER BY Item_Name ASC) AS SNo ,*
				--from  FInalQuery
				--ORDER BY Item_Group,Item_Name


				select ROW_NUMBER()OVER(ORDER BY Item_ID ASC) AS SNo 
				
				,Item_Group
				,UoM,Item_ID,Item_Name,Opening_Balance,Issued_Qty,Unconsumed_Qty
				,Unit_Price AS 'Unit_Price'
				,Total_Price
				from  FInalQuery
				WHERE (Opening_Balance > 0.00 OR Issued_Qty > 0.00)
				ORDER BY Item_Name
      END

ELSE
BEGIN

	;WITH OpeningStock AS (

		SELECT DISTINCT
		ISD.Item_ID
	,	ISNULL(SUM(Stock_Quantity),0) AS Stock_Quantity
		FROM DEPARTMENT_INVENTORY_STOCK_DETAIL ISD
		INNER JOIN DEPARTMENT_INVENTORY_STOCK_MASTER ISM ON ISM.Stock_ID = ISD.Stock_ID
		INNER JOIN INVENTORY_setup_item_master IM ON ISD.Item_ID = IM.Item_ID
		INNER JOIN SETUP_CATEGORY_MASTER IG ON IG.Category_ID = IM.Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER MG ON MG.Category_ID = IG.Root_Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER OG ON OG.Category_ID = MG.Root_Category_ID
		WHERE 1=1
		AND CONVERT(DATE,ISM.Stock_Date) BETWEEN CONVERT(DATE,@Start_Date_Previous_Month) AND CONVERT(DATE,@End_Date_Previous_Month)
		AND ISM.Is_Active = 1
		AND ISM.Is_Closed = 1
		AND OG.Category_ID = @Category_ID
		AND ISM.Department_ID = @Department_ID
		AND ISM.Property_ID = @Property_ID
		GROUP BY ISD.Item_ID
	)

, GetLastIssueNoteIDs AS
					  (
						SELECT
						MAX(ID.ID) AS Issue_Detail_ID
					,	ID.Item_ID
						FROM ISSUE_DETAIL ID
						INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
						WHERE 1=1
						AND (IM.Is_Active = 1)
						AND (IM.Warehouse_ID = @Warehouse_ID)
						AND (Checked_By <> '' OR Checked_By IS NOT NULL)
						AND (IM.Issue_ID = @Department_ID)
						AND (IM.Issue_Type = 'D')
						AND (IM.Branch_ID = @Property_ID)
						AND (IM.Document_ID = 3)
						AND (ID.UnitPrice > 0.00)
						GROUP BY ID.Item_ID
					  )

 , GetLastIssueNoteUnitPrice AS
					  (

						SELECT 
						ID.UnitPrice
					,	ID.Item_ID
						FROM ISSUE_DETAIL ID
						INNER JOIN GetLastIssueNoteIDs LIN ON LIN.Issue_Detail_ID = ID.ID
						INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
					  	WHERE 1=1
						AND (IM.Is_Active = 1)
						AND (IM.Warehouse_ID = @Warehouse_ID)
						AND (Checked_By <> '' OR Checked_By IS NOT NULL)
						AND (IM.Issue_ID = @Department_ID)
						AND (IM.Issue_Type = 'D')
						AND (IM.Branch_ID = @Property_ID)
						AND (IM.Document_ID = 3)
						AND (ID.UnitPrice > 0.00)						

					  )


,	Issued_Qty AS (

 

		SELECT DISTINCT
		ID.Item_ID
	,	ISNULL(SUM(ID.Quantity),0) AS Issue_Quantity	
		FROM ISSUE_DETAIL ID
		INNER JOIN ISSUE_MASTER IMS ON IMS.Transaction_ID = ID.Transaction_ID  AND IMS.Issue_Type = 'D'
		INNER JOIN INVENTORY_setup_item_master IM ON ID.Item_ID = IM.Item_ID 
		INNER JOIN SETUP_CATEGORY_MASTER IG ON IG.Category_ID = IM.Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER MG ON MG.Category_ID = IG.Root_Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER OG ON OG.Category_ID = MG.Root_Category_ID
		WHERE 1=1
		AND CONVERT(DATE,IMS.Issue_Date) BETWEEN CONVERT(DATE,@Start_Date_Current_Month) AND CONVERT(DATE,@BalanceDate)
		AND IMS.Is_Active = 1
		AND IMS.Document_ID = 3
		AND IMS.Branch_ID = @Property_ID
		AND OG.Category_ID = @Category_ID
		AND IMS.Issue_ID = @Department_ID
		and Issue_Type = 'D'
		AND (Checked_By <> '' AND Checked_By IS NOT NULL)
		GROUP BY ID.Item_ID
	)


, GetCurrentMonthDepartmentStock as (SELECT		sdst.Item_ID FROM DEPARTMENT_INVENTORY_STOCK_DETAIL  sdst 
												INNER JOIN DEPARTMENT_INVENTORY_STOCK_MASTER dism ON dism.Stock_ID = sdst.Stock_ID
												INNER JOIN INVENTORY_setup_item_master IM ON sdst.Item_ID = IM.Item_ID 
												INNER JOIN SETUP_CATEGORY_MASTER IG ON IG.Category_ID = IM.Category_ID
												INNER JOIN SETUP_CATEGORY_MASTER MG ON MG.Category_ID = IG.Root_Category_ID
												INNER JOIN SETUP_CATEGORY_MASTER OG ON OG.Category_ID = MG.Root_Category_ID
												WHERE 1=1
												AND Stock_Date BETWEEN @Start_Date_Current_Month and EOMONTH(@BalanceDate)
												AND Department_ID=  @Department_ID
												AND OG.Category_ID = @Category_ID
											    AND im.Is_Active = 1
												AND dism.Is_Active= 1)

,FinalQuery as (		
					SELECT DISTINCT
		 
	 				CM.Category_Name AS Item_Group
				,	ISM.Item_ID
				,	ISM.Name AS 'Item_Name'
				,	ISM.Measurement_Type AS UoM
				,	CONVERT(DECIMAL(18,2),ISNULL(OS.Stock_Quantity,0)) AS 'Opening_Balance'
				,	CONVERT(DECIMAL(18,2),ISNULL(IQ.Issue_Quantity,0)) AS 'Issued_Qty'
				,	0.00 AS 'Unconsumed_Qty'
				,   CONVERT(DECIMAL(18,2),ISNULL(LIN.UnitPrice,0.00)) AS 'Unit_Price'	--CONVERT(DECIMAL(18,2),dbo.GET_AVG_UNIT_PRICE(ISM.Item_ID, @BalanceDate, swd.Warehouse_ID, GETDATE())) AS 'Unit_Price'
				,	0.00 AS 'Total_Price'
				,   swm.warehouse_id
					FROM 
					INVENTORY_setup_item_master ISM
					INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
					INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
					INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
					INNER JOIN SETUP_WAREHOUSE_DETAIL swd on swd.Category_ID = SCMM.Category_ID
					INNER JOIN setup_warehouse_master swm on swm.Warehouse_id = swd.warehouse_id AND swm.branch_id = @Property_ID
					LEFT JOIN OpeningStock OS ON OS.Item_ID = ISM.Item_ID
					LEFT JOIN Issued_Qty IQ ON IQ.Item_ID = ISM.Item_ID
					LEFT JOIN GetLastIssueNoteUnitPrice LIN ON LIN.Item_ID = ISM.Item_ID
					LEFT JOIN ISSUE_DETAIL id ON id.Item_ID=  ism.Item_ID
					LEFT JOIN ISSUE_MASTER IM ON im.Transaction_ID =id.Transaction_ID					
					WHERE 1=1

					AND SCMM.Category_ID = @Category_ID
					AND IM.Issue_ID		= @Department_ID
					AND IM.Branch_ID	= @Property_ID 
					AND Issue_Type		= 'D' 
					AND IM.Is_Active	= 1
					AND (Checked_By <> '' AND Checked_By IS NOT NULL) 
					AND ism.Item_ID NOT IN (SELECT Item_ID FROM DEPARTMENT_INVENTORY_STOCK_DETAIL_TEMP WHERE Stock_ID = @Stock_ID)
					AND ism.Item_ID NOT IN (SELECT Item_ID FROM GetCurrentMonthDepartmentStock)

		UNION ALL

		SELECT 
		 
	 	IG.Category_Name AS Item_Group
	,	ISM.Item_ID
	,	ISM.Name AS 'Item_Name'
	,	ISM.Measurement_Type AS UoM
	,	CONVERT(DECIMAL(18,2),ISNULL(OS.Stock_Quantity,0)) AS 'Opening_Balance'
	,	CONVERT(DECIMAL(18,2),ISNULL(IQ.Issue_Quantity,0)) AS 'Issued_Qty'
	,	CONVERT(DECIMAL(18,2),ISNULL(ISDT.Stock_Quantity,0.00)) AS 'Unconsumed_Qty'
	,	CONVERT(DECIMAL(18,2),ISNULL(ISDT.Unit_Price,0.00)) AS 'Unit_Price'
	,	CONVERT(DECIMAL(18,2),ISNULL(ISDT.Total_Amount,0.00)) AS 'Total_Price'
	,   swm.warehouse_id
		FROM DEPARTMENT_INVENTORY_STOCK_DETAIL_TEMP ISDT
		INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = ISDT.Item_ID
		INNER JOIN SETUP_CATEGORY_MASTER IG ON IG.Category_ID = ISM.Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER MG ON MG.Category_ID = IG.Root_Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER OG ON OG.Category_ID = MG.Root_Category_ID
		INNER JOIN SETUP_WAREHOUSE_DETAIL swd on swd.Category_ID = OG.Category_ID
		INNER JOIN setup_warehouse_master swm on swm.Warehouse_id = swd.warehouse_id and  swm.branch_id = @Property_ID
		LEFT JOIN OpeningStock OS ON OS.Item_ID = ISM.Item_ID 
		LEFT JOIN Issued_Qty IQ ON IQ.Item_ID = ISM.Item_ID
		WHERE 1=1
		AND OG.Category_ID = @Category_ID
		AND ISDT.Stock_ID = @Stock_ID)

		--select ROW_NUMBER()OVER(ORDER BY Item_Name ASC) AS SNo ,*
		--from FinalQuery
		--ORDER BY Item_Group,Item_Name

		
				select ROW_NUMBER()OVER(ORDER BY Item_ID ASC) AS SNo 
				
				,Item_Group
				,UoM,Item_ID,Item_Name,Opening_Balance,Issued_Qty,Unconsumed_Qty
				,Unit_Price AS 'Unit_Price'
				,Total_Price
				from  FInalQuery
				WHERE (Opening_Balance > 0.00 OR Issued_Qty > 0.00)
				ORDER BY Item_Name
		
END

END