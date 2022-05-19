IF OBJECTPROPERTY(OBJECT_ID('SP_GET_POPUP_SEARCH_ITEMS_ARTICLE_PO'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_POPUP_SEARCH_ITEMS_ARTICLE_PO
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Item/Articles.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:		Date:				Author:			Description:                          
_________		___________			_______			_____________
   001			13-10-2021			ZA				Created.                  

</ChangeLog>

*******************************************************************************
*/


CREATE PROCEDURE [dbo].[SP_GET_POPUP_SEARCH_ITEMS_ARTICLE_PO]
(	
		@Item_ID		NVARCHAR(MAX)
)
 
AS
  BEGIN --1
   
				SELECT DISTINCT
				--SNO					=	ROW_NUMBER() OVER (ORDER BY ISM.Item_ID)
				POID.Item_ID
			,	ISM.Name
			,	ISM.Description
			,	StatusID = 0
				FROM INVENTORY_setup_item_master ISM
				INNER JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.Item_ID = ISM.Item_ID
				INNER JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = POID.Purchase_Order_ID
				WHERE 1=1
				AND POM.Status_ID = 1
				AND ISM.Is_Active = 1
				AND POID.Item_ID = @Item_ID
				ORDER BY ISM.Name
			
END --1