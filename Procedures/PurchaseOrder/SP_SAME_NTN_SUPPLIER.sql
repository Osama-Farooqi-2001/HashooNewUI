cREATE PROCEDURE [dbo].[SP_SAME_NTN_SUPPLIER](@NTN nvarchar(255))
AS	
begin

	SELECT Count(*) TotalCount
	FROM PURCHASE_ORDER_MASTER
	WHERE 1=1
  AND CONVERT(date, Prepared_Date) BETWEEN CONVERT(date, GETDATE()-182.5) AND CONVERT(date, GETDATE())
  AND Status_ID = 1
  AND ISNULL(IsOneTimeSupplier,0) = 1
  AND UPPER(NTN) = UPPER(@NTN);

end

 
  