

/****** Object:  UserDefinedFunction [dbo].[GET_TRANSACTION_NEXTLEVEL_COUNT]    Script Date: 4/2/2018 1:20:43 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


--Exec GET_TRANSACTION_NEXTLEVEL_COUNT 'Administrative Material Request','muhammad.amir' 

ALTER FUNCTION [dbo].[GET_TRANSACTION_NEXTLEVEL_COUNT_FOR_VENDOR]
(
	 @Transaction_Name AS varchar(100)
	,@User_ID [varchar](20)
)
RETURNS int
AS
BEGIN

DECLARE @cnt INT
SET @cnt=0

declare @Supplier_ID bigint

select @Supplier_ID= Supplier_ID from setup_supplier_master 
where User_ID = @User_ID
 
 
   IF @Transaction_Name='Purchase Order'
BEGIN
	Select  @cnt=COUNT(*) 

From dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO SA
INNER join Purchase_Order_Master POM   
on POM.Purchase_Order_ID = SA.Transaction_ID and sa.Sent_To_Type = 'S'
where Form_ID = 82 and sent_to = @User_ID 
		AND ISNULL(pom.Is_Closed,0) <> 1 
		AND pom.Status_ID = 1
		 
		
END

ELSE IF @Transaction_Name='Blanket Purchase Order'
BEGIN
SELECT @cnt = COUNT(*)

FROM dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO SA
INNER JOIN BLANKET_PURCHASE_ORDER_MASTER BPOM ON BPOM.BPO_ID = SA.Transaction_ID
WHERE 1=1

	AND SA.Form_ID = 388  
	AND SA.Sent_To <> @Supplier_ID
	AND SA.Sent_To_Type = 'S'
	AND BPOM.Is_Active <> 0 
	AND SA.System_Activity_ID IN (
										  SELECT MAX(System_Activity_ID) 
										  FROM dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO 
										  WHERE BPOM.BPO_ID = SA.Transaction_ID 
										  AND Form_ID= 388
										  AND ActivityType_ID <> 18
										  GROUP BY Transaction_ID
								)
END


ELSE IF @Transaction_Name='Payment Advice'
BEGIN
SELECT @cnt = COUNT(*)

FROM dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PA SA
INNER JOIN SALES_TAX_INVOICE_MASTER STIM 
ON STIM.Sales_Tax_Invoice_ID = SA.Transaction_ID
where	
	SA.Form_ID = 116  
	AND SA.Sent_To <> @Supplier_ID --645545
	AND Status_ID <> 3 
	AND STIM.Prepared_By_ID = @User_ID
	AND (STIM.Closed_By_ID IS NULL OR STIM.Closed_By_ID = '')
			AND SA.System_Activity_ID IN (
										  SELECT Max(System_Activity_ID) 
										  FROM dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PA 
										  WHERE STIM.Sales_Tax_Invoice_ID = SA.Transaction_ID 
										  AND Form_ID= 116
										  AND ActivityType_ID <> 18
										  GROUP BY Transaction_ID
										 )
END



ELSE
BEGIN
	SET @cnt=0
END

Return isnull(@cnt,0)

End