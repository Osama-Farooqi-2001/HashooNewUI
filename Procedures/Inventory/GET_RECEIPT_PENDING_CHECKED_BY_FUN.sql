
/****** Object:  UserDefinedFunction [dbo].[GET_RECEIPT_PENDING_CHECKED_BY]    Script Date: 10/24/2019 1:30:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER FUNCTION [dbo].[GET_RECEIPT_PENDING_CHECKED_BY]
(
	-- Add the parameters for the function here
	@Transaction_ID AS Varchar(40),
	@Warehouse_ID AS Bigint,
	@Receipt_Date AS DateTime
)
RETURNS varchar(MAX)
AS
BEGIN

DECLARE @Transaction_IDs varchar(MAX),@Receipt_Master_ID int

SELECT @Receipt_Master_ID = Receipt_Master_ID
FROM RECEIPT_MASTER
WHERE Transaction_ID= @Transaction_ID

DECLARE @TABLE TABLE(Item_ID varchar(50))
INSERT INTO @TABLE select distinct Item_ID from Receipt_detail where Receipt_Master_ID=@Receipt_Master_ID

;WITH DATA AS (
 
select distinct RM.Transaction_ID from Receipt_Detail RD 
JOIN Receipt_Master RM on RD.Receipt_Master_ID=RM.Receipt_Master_ID  and RM.Is_Active=1
WHERE RD.ITEM_ID in (select Item_ID from @TABLE)
and Warehouse_ID=@Warehouse_ID 
and RM.Transaction_ID<>@Transaction_ID
and (RM.Checked_Date is NULL Or RM.Checked_Date ='')
and RM.Receipt_Date < @Receipt_Date
)
SELECT @Transaction_IDs= COALESCE(@Transaction_IDs + ', ', '') + CAST(Transaction_ID as varchar(40)) FROM DATA

RETURN ISNULL(@Transaction_IDs,'')

END

