IF OBJECTPROPERTY(OBJECT_ID('SP_GET_POPUP_SEARCH_ITEMS_ARTICLE_RN'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_POPUP_SEARCH_ITEMS_ARTICLE_RN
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


CREATE PROCEDURE [dbo].[SP_GET_POPUP_SEARCH_ITEMS_ARTICLE_RN]
(	
		@Item_ID		NVARCHAR(MAX)
)
 
AS
  BEGIN --1
   
				SELECT DISTINCT
				--SNO					=	ROW_NUMBER() OVER (ORDER BY ISM.Item_ID)
				RD.Item_ID
			,	ISM.Name
			,	ISM.Description
			,	StatusID = 0
				FROM INVENTORY_setup_item_master ISM
				INNER JOIN RECEIPT_DETAIL RD ON RD.Item_ID = ISM.Item_ID 
				INNER JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
				WHERE 1=1
				AND RM.Is_Active = 1
				AND ISM.Is_Active = 1
				AND RD.Item_ID = @Item_ID
				ORDER BY ISM.Name
			
END --1