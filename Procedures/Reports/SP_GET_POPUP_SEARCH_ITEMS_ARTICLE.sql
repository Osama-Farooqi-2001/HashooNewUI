IF OBJECTPROPERTY(OBJECT_ID('SP_GET_POPUP_SEARCH_ITEMS_ARTICLE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_POPUP_SEARCH_ITEMS_ARTICLE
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


CREATE PROCEDURE [dbo].[SP_GET_POPUP_SEARCH_ITEMS_ARTICLE]
(	
		@Item_ID		NVARCHAR(MAX)
)
 
AS
  BEGIN --1
   
				SELECT DISTINCT
				--SNO					=	ROW_NUMBER() OVER (ORDER BY ISM.Item_ID)
				AMRID.Item_ID
			,	ISM.Name
			,	ISM.Description
			,	StatusID = 0
				FROM INVENTORY_setup_item_master ISM
				INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID ON AMRID.Item_ID = ISM.Item_ID
				INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM ON AMRM.Administrative_Material_Requisition_ID = AMRID.Administrative_Material_Requisition_ID
				WHERE 1=1
				AND AMRM.Status_ID = 1
				AND ISM.Is_Active = 1
				AND AMRID.Item_ID = @Item_ID
				ORDER BY ISM.Name
			
END --1