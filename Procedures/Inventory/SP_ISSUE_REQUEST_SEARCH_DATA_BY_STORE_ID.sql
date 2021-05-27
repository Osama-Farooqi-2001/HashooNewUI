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
		@p_OverGroup_ID INT,@Branch_Id int,@startDate datetime ,@endDate datetime,@warehouse_id int


BEGIN
	
	select @startDate= start_date,@endDate = End_Date
	from SETUP_FINANCIAL_YEAR_MASTER
	where GETDATE() between Start_Date and End_Date
	 
	select @p_OverGroup_ID = Category_ID ,@Branch_Id = Branch_Id,@warehouse_id = swm.Warehouse_ID 
	from SETUP_WAREHOUSE_DETAIL swd
	inner join setup_warehouse_master swm on swm.Warehouse_ID = swd.Warehouse_ID
	where swd.Warehouse_ID = @Store_ID
	
	


	IF @Store_ID <> 0 AND @Store_ID <> ''
	BEGIN	
	;With GetPropertyItem as (select distinct amrid.Item_ID from ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER amrm 
	                         inner join ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL amrid
							 on amrm.Administrative_Material_Requisition_ID=  amrid.Administrative_Material_Requisition_ID
								where 1=1
								and BranchID = @Branch_Id
								and amrm.Status_ID = 1
								
								UNION ALL

								SELECT Item_ID 
								FROM FINANCIAL_YEAR_BALANCE 
								WHERE 1=1 
								and Property_ID = @Branch_Id 
								and Balance_Date BETWEEN @startDate AND @endDate 
								AND Balance_Quantity > 0
								and Warehouse_ID= @warehouse_id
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