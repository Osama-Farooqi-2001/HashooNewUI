IF OBJECTPROPERTY(OBJECT_ID('SP_GET_EXPIRED_ITEMS_REPORT_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_EXPIRED_ITEMS_REPORT_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Expired Items Report Data.

MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       09-12-2019       MO			  Created.      
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_EXPIRED_ITEMS_REPORT_DATA]
		@CategoryId		BIGINT,
		@Date			DATETIME,
		@StartRecord    INT,
		@Property_ID	INT

AS

BEGIN

DECLARE 
		@PageSize		INT,
		@ExpDiffernce	INT, 
		@StartDate DATETIME, 
		@EndDate AS DATETIME
		
		SELECT 
		@PageSize = Page_Size
		FROM SETUP_PAGING_MASTER
		WHERE 
		1 = 1
		AND Form_Id = 344

		SELECT 
		@ExpDiffernce = Config_Value
		FROM Com_Config
		WHERE 1 = 1
		AND ComConfigId = 2


		SELECT @EndDate=End_Date, @StartDate = Start_Date FROM Setup_Financial_Year_Master
		WHERE CONVERT(DATE,@Date) BETWEEN Start_Date AND End_Date
				
				;WITH GetFinancialYearQuantityData AS (		
				
															SELECT 
															SUM(Balance_Quantity) AS Balance_Quantity
														,	fyb.Item_ID
														,	fyb.Warehouse_ID 
															FROM dbo.Financial_Year_Balance fyb															
															WHERE Balance_Date BETWEEN @StartDate AND @EndDate 	
															AND (fyb.Property_ID = @Property_ID OR @Property_ID = -1)
															GROUP BY 
															fyb.Item_ID
														,	fyb.Warehouse_ID
														
														)

				,GetCurrentBalanceQuantity AS			(		
				
															SELECT   
															SUM(Receive_Quantity) as Receive_Quantity   
														,	SUM(Issue_Quantity) AS Issue_Quantity
														,	cb.Item_ID
														,	cb.Warehouse_ID
															FROM CURRENT_BALANCE cb															
															WHERE 1 = 1 
															AND Created_Date >= @StartDate + ' 00:00:00' 
															AND (cb.Property_ID = @Property_ID OR @Property_ID = -1)
															AND Created_Date < CONVERT(DATE,@EndDate) 
															GROUP BY 
															cb.Item_ID
														,	cb.Warehouse_ID
												
														)

				,GetUpdatedDataDATA AS (

								SELECT
								DISTINCT
								ISIM.Item_ID AS Article_ID,
								SBM.Branch_Name,
								ISIM.Name AS Items,
								Max(RM.Receipt_Date) AS Receipt_Date, 
								IIF(YEAR(Max(RD.Expiry_Date)) = 1900, NULL, Max(RD.Expiry_Date)) AS Item_Expiry_Date,
								(ISNULL(gfy.Balance_Quantity ,0) + ISNULL(dd.Receive_Quantity,0)) - ISNULL(dd.Issue_Quantity,0) AS Stock_Avail
								
								FROM RECEIPT_DETAIL RD 
								INNER JOIN			RECEIPT_MASTER RM						ON			RM.Receipt_Master_ID	=		RD.Receipt_Master_ID
								INNER JOIN			INVENTORY_setup_item_master ISIM		ON			ISIM.Item_ID			=		RD.Item_ID
								INNER JOIN			SETUP_CATEGORY_MASTER Item_G			ON			Item_G.Category_ID		=		ISIM.Category_ID
								INNER JOIN			SETUP_CATEGORY_MASTER Major_G			ON			Major_G.Category_ID		=		Item_G.Root_Category_ID
								INNER JOIN			SETUP_CATEGORY_MASTER Over_G			ON			Over_G.Category_ID		=		Major_G.Root_Category_ID
								LEFT JOIN			GetFinancialYearQuantityData gfy		ON			gfy.Item_ID				=		RD.Item_ID
								LEFT JOIN			GetCurrentBalanceQuantity dd			ON			dd.Item_ID				=		RD.Item_ID
								INNER JOIN			SETUP_BRANCH_MASTER SBM					ON			SBM.Branch_ID			=		RM.Branch_ID
								
								WHERE 1 = 1
								AND (Over_G.Category_ID = @CategoryId OR @CategoryId = -1)
								AND (ISNULL(gfy.Balance_Quantity ,0) + ISNULL(dd.Receive_Quantity,0)) - ISNULL(dd.Issue_Quantity,0) > 0
								AND RM.Is_Active = 1
								AND (rm.Checked_By is not null AND rm.Checked_By <> '')
								AND (RM.Branch_ID = @Property_ID OR @Property_ID = -1)
								
								GROUP BY 
								ISIM.Item_ID
							,	SBM.Branch_Name
							,	ISIM.Name
							,	gfy.Balance_Quantity
							,	dd.Receive_Quantity
							,	dd.Issue_Quantity
				) 
				 
				,GetDataAll as (Select Article_ID,Branch_Name,Items,Item_Expiry_Date as [Expiry_Date],Stock_Avail,Receipt_Date,
				CASE WHEN DATEDIFF(dd, @Date, Item_Expiry_Date) >  @ExpDiffernce THEN 'Not Expired'
									 WHEN DATEDIFF(dd,@Date, Item_Expiry_Date) BETWEEN 1 AND @ExpDiffernce THEN 'Near to Expire' 
									 WHEN DATEDIFF(dd, @Date, Item_Expiry_Date) <=  0 THEN 'Expired' END AS Expiry

				from GetUpdatedDataDATA)
				,GetData as(select COUNT(*) AS Count,(SELECT CONVERT(VARCHAR(MAX), @PageSize)) AS PageSize FROM GetDataAll ) SELECT * FROM GetDataAll dd CROSS JOIN GetData ORDER BY dd.Items OFFSET @StartRecord ROWS FETCH NEXT @PageSize ROWS ONLY OPTION (RECOMPILE);
END