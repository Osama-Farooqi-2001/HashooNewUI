IF OBJECTPROPERTY(OBJECT_ID('SP_ISSUE_LAST_TRANSACTION_GET_DATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_ISSUE_LAST_TRANSACTION_GET_DATE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_ISSUE_LAST_TRANSACTION_GET_DATE]
(
	@Transaction_ID AS Varchar(20),
	@Warehouse_ID AS Bigint,
	@DocumentType Int
)
AS
BEGIN

Select MAX(CB.Created_Date)'Last_Date',Item_ID From Current_Balance CB 
Where CB.Item_ID in (select distinct Item_ID from Issue_detail ID
					 INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
					where ID.Transaction_ID=@Transaction_ID  and CB.Item_Nature_ID = ID.Item_Nature_ID and CB.Status_ID = ID.Status AND Is_Active = 1 AND Document_ID = @DocumentType)
	and CB.Warehouse_ID=@Warehouse_ID
	and Substring(CB.Transaction_ID,4,2) <> 'RN'
	AND CB.Property_ID = (SELECT Branch_ID FROM setup_warehouse_master WHERE Warehouse_ID = @Warehouse_ID)
Group by CB.Item_ID
Order by 1 desc

END


