IF OBJECTPROPERTY(OBJECT_ID('SP_AUTO_ISSUANCE_DIRECT_ITEM'), N'IsProcedure') = 1
DROP PROCEDURE SP_AUTO_ISSUANCE_DIRECT_ITEM
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/****** Object:  StoredProcedure [dbo].[SP_GET_ISSUE_REQUEST_LIST_DATA]    Script Date: 6/11/2018 1:26:19 PM ******/
 
--SP_MRR_GET_DATA 1
-- =============================================
-- Author:		<Author,Muhammad Owais>
-- Create date: <Create Date,12-06-2018>
-- Description:	<Description,For getting data of issue request>
-- =============================================
--SP_MRR_GET_DATA 1
CREATE PROCEDURE [dbo].[SP_AUTO_ISSUANCE_DIRECT_ITEM]
   @Transaction_ID Nvarchar(100)
AS
BEGIN
 
	 
	 SELECT Distinct rm.Transaction_ID
	 FROM RECEIPT_MASTER rm
	 INNER JOIN RECEIPT_DETAIL rd ON rm.Receipt_Master_ID= rd.Receipt_Master_ID
	 INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID=  rd.Item_ID
	 WHERE 1=1
	 AND rm.Transaction_ID= @Transaction_ID
	 AND ISNULL(inv.Is_Store_Item,0)= 0
	 AND rm.Is_Active = 1

END
