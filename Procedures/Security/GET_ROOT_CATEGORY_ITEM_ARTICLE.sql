ALTER FUNCTION [dbo].[GET_ROOT_CATEGORY_ITEM_ARTICLE]
(
	@CategoryID  Bigint
)
RETURNS Varchar(2000)
AS
BEGIN
	DECLARE @Category VARCHAR(2000);
	SELECT @Category = SCMM.Category_Name + ' | ' + SCM.Category_Name + ' | ' + CM.Category_Name
 FROM INVENTORY_setup_item_master ISM 
 INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
 INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
 INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
 WHERE 1 = 1
		AND ISM.Is_Active = 1
		AND CM.Category_ID = @CategoryID
 ORDER BY CM.Category_ID ASC
	RETURN @Category
END