IF OBJECTPROPERTY(OBJECT_ID('SP_GET_POPUP_ITEMS_ARTICLE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_POPUP_ITEMS_ARTICLE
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


CREATE PROCEDURE [dbo].[SP_GET_POPUP_ITEMS_ARTICLE](
	
		@Item_ID		NVARCHAR(MAX)
	,	@Form_Id		INT
	,	@Row_Index		INT
	,	@Property_ID	INT
)
 
AS
  BEGIN --1
   
   DECLARE @PageSize   int
,		@Count		int
,       @SecondlevelCatName Nvarchar(Max)
	
	SELECT 
	@PageSize = Page_Size
	FROM SETUP_PAGING_MASTER
	WHERE 
	1 = 1
	AND Form_Id = @Form_Id
	
	DECLARE @ItemsList Table
				(
						 iSNo               INT IDENTITY(1,1)
					,    iItemID            NVARCHAR(250)
				)

				BEGIN

			         INSERT INTO @ItemsList
                         (
                            iItemID
                         )
                        SELECT string 
                            FROM Value_Split(@Item_ID, ',')
                        WHERE LEN (STRING) > 0
                            OPTION (MAXRECURSION 0)    

			      END

		;WITH ItemPopup AS
		(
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
				AND (AMRM.BranchID = @Property_ID OR @Property_ID = -1)
				AND AMRID.Item_ID NOT IN (SELECT iItemID FROM @ItemsList)

				UNION ALL

				SELECT DISTINCT
				--SNO					=	ROW_NUMBER() OVER (ORDER BY ISM.Item_ID)
				AMRID.Item_ID
			,	ISM.Name
			,	ISM.Description
			,	StatusID = 1
				FROM INVENTORY_setup_item_master ISM
				INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID ON AMRID.Item_ID = ISM.Item_ID
				INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM ON AMRM.Administrative_Material_Requisition_ID = AMRID.Administrative_Material_Requisition_ID
				WHERE 1=1
				AND AMRM.Status_ID = 1
				AND ISM.Is_Active = 1
				AND AMRID.Item_ID IN (SELECT iItemID FROM @ItemsList)

		)
		, DataQuery AS (

			SELECT DISTINCT ROW_NUMBER() OVER (ORDER BY Item_ID) AS SNO, * FROM ItemPopup

			)

			SELECT DISTINCT ROW_NUMBER() OVER (ORDER BY Item_ID) AS SNO, * FROM DataQuery
			WHERE 1=1
			--AND SNO BETWEEN'' + CONVERT(Varchar,@Row_Index) + '' AND '' + CONVERT(Varchar,@Row_Index+@PageSize) + ''
			ORDER BY Name

			--SELECT * FROM ItemPopup
			--WHERE 1=1
			--AND SNO BETWEEN'' + CONVERT(Varchar,@Row_Index) + '' AND '' + CONVERT(Varchar,@Row_Index+@PageSize) + ''
			--ORDER BY Name

			SELECT DISTINCT
			COUNT(ISM.Item_ID) AS 'Count'	
			FROM INVENTORY_setup_item_master ISM
			INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID ON AMRID.Item_ID = ISM.Item_ID
			INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM ON AMRM.Administrative_Material_Requisition_ID = AMRID.Administrative_Material_Requisition_ID
			WHERE 1=1
			AND AMRM.Status_ID = 1
			--AND AMRID.Item_ID NOT IN (SELECT iItemID FROM @ItemsList)

			SELECT Page_Size
			FROM SETUP_PAGING_MASTER
			WHERE 1=1
			AND Form_Id = @Form_Id

END --1