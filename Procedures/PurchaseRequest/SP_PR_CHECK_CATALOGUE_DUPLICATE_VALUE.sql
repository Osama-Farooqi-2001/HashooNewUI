IF OBJECTPROPERTY(OBJECT_ID('SP_PR_CHECK_CATALOGUE_DUPLICATE_VALUE'), N'IsProcedure') = 1
DROP PROCEDURE SP_PR_CHECK_CATALOGUE_DUPLICATE_VALUE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure To Get Duplicate Values in PR in Case of Multiple Catalogues.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   002		 21-03-2018		 ZA				Created.
                
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_PR_CHECK_CATALOGUE_DUPLICATE_VALUE]

(	
	@ItemDetails          ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL READONLY
	,@isMarketValue       int=0
)

AS	

BEGIN


SELECT
    Item_ID, COUNT(Item_ID)
FROM
    @ItemDetails
GROUP BY
    Item_ID
HAVING 
    COUNT(Item_ID) > 1


if @isMarketValue = 1
begin
 declare @Items nvarchar(max)
set @Items=null
select @Items=coalesce(@Items +',','')+istm.Name from @ItemDetails AMRID
inner join Inventory_setup_Item_master istm on AMRID.Item_ID=istm.Item_ID
where istm.IsPerishable<>1
select @Items as ItemsList
end

END