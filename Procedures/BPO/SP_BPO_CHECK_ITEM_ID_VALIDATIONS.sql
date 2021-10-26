IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_CHECK_ITEM_ID_VALIDATIONS'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_CHECK_ITEM_ID_VALIDATIONS
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Check Validations of Items.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       16-04-2021       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_CHECK_ITEM_ID_VALIDATIONS]

	@OverGroup_ID			INT,
	@ItemDetails			BLANKET_PURCHASE_ORDER_ITEM_DETAIL			READONLY

AS

BEGIN

			IF @OverGroup_ID = 1 -- FOOD
			BEGIN
				SELECT STRING_AGG(Item_ID,' , ') AS Item_Details
				FROM @ItemDetails
				WHERE 1=1
				AND SUBSTRING(Item_ID,1,2) <> '01'
			END

			ELSE IF @OverGroup_ID = 21 --BEVERAGES
			BEGIN
				SELECT STRING_AGG(Item_ID,' , ') AS Item_Details
				FROM @ItemDetails
				WHERE 1=1
				AND SUBSTRING(Item_ID,1,2) <> '02'				
			END

			ELSE IF @OverGroup_ID = 30 --GENERAL
			BEGIN
				SELECT STRING_AGG(Item_ID,' , ')
				FROM @ItemDetails
				WHERE 1=1
				AND SUBSTRING(Item_ID,1,2) <> '03'				
			END

			ELSE IF @OverGroup_ID = 43 --ENGINEERING
			BEGIN
				SELECT STRING_AGG(Item_ID,' , ') AS Item_Details
				FROM @ItemDetails
				WHERE 1=1
				AND SUBSTRING(Item_ID,1,2) <> '04'				
			END

			--SELECT STRING_AGG(ID.Item_ID,' , ')
			--FROM @ItemDetails ID
			--LEFT JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = ID.Item_ID

END