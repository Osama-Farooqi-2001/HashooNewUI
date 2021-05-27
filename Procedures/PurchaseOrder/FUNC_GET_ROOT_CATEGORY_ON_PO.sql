
CREATE FUNCTION [dbo].[GET_ROOT_CATEGORY_ON_PO]
(
	@CategoryID  Bigint
)
RETURNS Varchar(2000)
AS
BEGIN
	DECLARE @Category VARCHAR(2000);
	WITH cteCategory AS ( 
		  SELECT Category_Id, Root_Category_Id, Category_Name
		  FROM Setup_Category_Master
		  WHERE Category_Id = @CategoryID
	UNION ALL
		  SELECT a.Category_Id, a.Root_Category_Id, a.Category_Name
		  FROM setup_category_master a
		  INNER JOIN cteCategory c
		  ON a.Category_Id = c.Root_Category_Id
	)
	SELECT @Category = SUBSTRING(
					(SELECT Distinct ' - ' + CONVERT(VARCHAR,Category_Name) 
					FROM cteCategory
					ORDER BY 1
					FOR XML PATH( '' )
					),3,1000)
	RETURN @Category
END






GO


