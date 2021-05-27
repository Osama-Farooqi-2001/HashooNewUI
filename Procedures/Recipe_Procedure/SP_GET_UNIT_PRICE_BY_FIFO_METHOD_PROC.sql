IF OBJECTPROPERTY(object_id('SP_GET_UNIT_PRICE_BY_FIFO_METHOD'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_UNIT_PRICE_BY_FIFO_METHOD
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


CREATE PROCEDURE [dbo].[SP_GET_UNIT_PRICE_BY_FIFO_METHOD](
   @Employee_ID           INT
  ,@Item_ID             Nvarchar(100)
  
)
 
AS
 
  BEGIN --1
     DECLARE @Branch_ID int
	  --SELECT @Branch_ID = Branch_Id
	  --FROM SETUP_EMPLOYEE_PERSONAL_MASTER
	  --WHERE 1=1
	  --AND Employee_ID  = @Employee_ID

			--SELECT MAX(id) AS Receipt_Detail_ID,Item_ID,Unit_Price
			--FROM RECEIPT_DETAIL rd
			--INNER JOIN RECEIPT_MASTER RM ON rm.Receipt_Master_ID = rd.Receipt_Master_ID
			--WHERE 1=1
			--AND Item_ID			= @Item_ID	
			--AND RM.Branch_ID	= @Branch_ID
			--AND RM.Approved2_By IS NOT NULL
			--AND Is_Closed		<> 1
			--GROUP BY Item_ID,Unit_Price
 
 select simt.Measurment_Type_Name as Measurement_Type ,Item_ID
 from INVENTORY_setup_item_master inv
 inner join SETUP_ITEM_MEASURMENT_TYPE simt on simt.Measurment_Type_Name = inv.Measurement_Type
 where Item_ID=  @Item_ID

		    
   END --1