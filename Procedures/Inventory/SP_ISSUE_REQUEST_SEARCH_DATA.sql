IF OBJECTPROPERTY(OBJECT_ID('SP_ISSUE_REQUEST_SEARCH_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_ISSUE_REQUEST_SEARCH_DATA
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

CREATE PROCEDURE [dbo].[SP_ISSUE_REQUEST_SEARCH_DATA] 
	
		@Store_ID AS INT
AS


BEGIN

	DECLARE 
	@p_OverGroup_ID INT,@Branch_Id int,@startDate datetime ,@endDate datetime,@wareHouse_ID int


	
	 
	select @startDate= start_date,@endDate = End_Date
	from SETUP_FINANCIAL_YEAR_MASTER
	where GETDATE() between Start_Date and End_Date
	 
	select @p_OverGroup_ID = Category_ID ,@Branch_Id = Branch_Id,@wareHouse_ID  = swm.Warehouse_ID
	from SETUP_WAREHOUSE_DETAIL swd
	inner join setup_warehouse_master swm on swm.Warehouse_ID = swd.Warehouse_ID
	where swd.Warehouse_ID = @Store_ID


	IF @Store_ID <> 0 OR @Store_ID <> ''
	BEGIN		
	;With GetPropertyItem as (select distinct amrid.Item_ID from ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER amrm 
	                         inner join ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL amrid
							 on amrm.Administrative_Material_Requisition_ID=  amrid.Administrative_Material_Requisition_ID
								where 1=1
								and BranchID = @Branch_Id
								and amrm.Status_ID = 1
								UNION ALL
								select Item_ID from FINANCIAL_YEAR_BALANCE where 1=1 and Property_ID = @Branch_Id and Balance_Date between @startDate and @endDate and Balance_Quantity > 0 and Warehouse_ID = @wareHouse_ID)											
			SELECT 
			Item_ID
		,	Name AS Item_Name
			FROM INVENTORY_setup_item_master ism
			INNER JOIN SETUP_CATEGORY_MASTER scmm  ON scmm.Category_ID = ism.Category_ID	
			WHERE ism.Is_Active = 1
			AND scmm.Root_Category_ID <> 0
			AND scmm.Root_Category_ID IN (SELECT Category_ID FROM SETUP_CATEGORY_MASTER WHERE 1=1 AND Root_Category_ID = @p_OverGroup_ID)
			
			and Item_ID in (select Item_ID from GetPropertyItem)
			ORDER BY Name
	END
END