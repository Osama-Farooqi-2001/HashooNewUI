IF OBJECTPROPERTY(OBJECT_ID('SP_ISSUE_REQUEST_SEARCH_DATA_BY_STORE_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_ISSUE_REQUEST_SEARCH_DATA_BY_STORE_ID
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Category On Search Item Data.

AA = Azhar Ayub
ZA = Zuhair Ali
MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       19-02-2019       ZA			  Created.                
     
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_ISSUE_REQUEST_SEARCH_DATA_BY_STORE_ID] 
	
	@Store_ID	AS INT
AS

DECLARE 
		@p_OverGroup_ID		INT
	,	@Branch_Id			INT
	,	@startDate			DATETIME 
	,	@endDate			DATETIME
	,	@warehouse_id		INT
	,	@MonthStartDate     DATETIME
	,	@MonthEndDate       DATETIME


BEGIN
	
	SET @MonthStartDate	= DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()) , 0) 
	SET @MonthEndDate = DATEADD(SECOND, -1, DATEADD(MONTH, 1,  DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0)))

	select @startDate= start_date,@endDate = End_Date
	from SETUP_FINANCIAL_YEAR_MASTER
	where GETDATE() between Start_Date and End_Date
	 
	select @p_OverGroup_ID = Category_ID ,@Branch_Id = Branch_Id,@warehouse_id = swm.Warehouse_ID 
	from SETUP_WAREHOUSE_DETAIL swd
	inner join setup_warehouse_master swm on swm.Warehouse_ID = swd.Warehouse_ID
	where swd.Warehouse_ID = @Store_ID
	
	IF @Store_ID <> 0 AND @Store_ID <> ''
	BEGIN	
	;With GetPropertyItem as (
								SELECT DISTINCT 
								amrid.Item_ID 
								FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER amrm 
								INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL amrid ON amrm.Administrative_Material_Requisition_ID=  amrid.Administrative_Material_Requisition_ID
								WHERE 1=1
								AND BranchID = @Branch_Id
								AND amrm.Status_ID = 1
								
								UNION ALL

								SELECT Item_ID 
								FROM dbo.MONTHLY_STOCK_DETAIL_BY_PROPERTY
								WHERE 1=1 
								AND Property_ID = @Branch_Id 
								AND CONVERt(DATE,Balance_Date) BETWEEN CONVERT(DATE,@MonthStartDate) AND CONVERT(DATE,@MonthEndDate) 
								AND Balance_Quantity > 0
								AND Warehouse_ID= @warehouse_id

								UNION ALL

								SELECT DISTINCT rd.Item_ID
								FROM RECEIPT_MASTER rm
								INNER JOIN RECEIPT_DETAIL rd ON rm.Receipt_Master_ID = rd.Receipt_Master_ID
								WHERE 1=1
								AND rm.Branch_ID=  @Branch_Id
								AND RM.Warehouse_ID= @wareHouse_ID
								AND rm.Is_Active =1
								AND (rm.Checked_By IS NOT NULL AND rm.Checked_By <> '')

								)							
			SELECT 
			Item_ID
		,	Name AS Item_Name
			FROM INVENTORY_setup_item_master ism
			INNER JOIN SETUP_CATEGORY_MASTER scmm  ON scmm.Category_ID = ism.Category_ID
			--INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = scmm.Root_Category_ID
			WHERE ism.Is_Active = 1
			AND scmm.Root_Category_ID <> 0
			AND scmm.Root_Category_ID IN (SELECT Category_ID FROM SETUP_CATEGORY_MASTER WHERE 1=1 AND Root_Category_ID = @p_OverGroup_ID)
			AND Item_ID IN (SELECT Item_ID FROM GetPropertyItem)
			ORDER BY Name		
	END
END