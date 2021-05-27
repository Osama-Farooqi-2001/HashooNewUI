IF OBJECTPROPERTY(object_id('SP_GET_AUTO_CLOSED_PO'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_AUTO_CLOSED_PO
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/


CREATE PROCEDURE [dbo].[SP_GET_AUTO_CLOSED_PO](
  @User_ID                 INT
 ,@p_Receipt_Master_ID     INT 
 
)
 
AS
DECLARE @BranchType nvarchar(100)
  BEGIN --1
  
				WITH AllRetriveQuantity AS (

					select  poid.Quantity ,SUM(rd.Quantity) as PRQuantity,poid.Purchase_Order_ID
					from RECEIPT_DETAIL rd
					INNER JOIN PURCHASE_ORDER_ITEM_DETAIL poid ON rd.PO_Item_Detail_ID = poid.PO_Item_Detail_ID
					WHERE 1=1
					and Purchase_Order_ID IN (21,22)--@p_Receipt_Master_ID
					Group by poid.Quantity ,poid.Purchase_Order_ID
					having poid.Quantity = sum(rd.Quantity))
  

					Update PURCHASE_ORDER_MASTER
					Set Is_Closed = 1,Is_Closed_By = @User_ID,Is_Closed_Date =  GetDate()
					WHERE 1=1
					and  Purchase_Order_ID in (Select Purchase_Order_ID
					from AllRetriveQuantity)
   END


   