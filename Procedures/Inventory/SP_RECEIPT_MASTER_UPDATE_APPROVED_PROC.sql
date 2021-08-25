IF OBJECTPROPERTY(object_id('SP_RECEIPT_MASTER_UPDATE_APPROVED'), N'IsProcedure') = 1
DROP PROCEDURE SP_RECEIPT_MASTER_UPDATE_APPROVED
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
CREATE PROCEDURE [dbo].[SP_RECEIPT_MASTER_UPDATE_APPROVED]
(
	 
	@Receipt_Master_ID					int,
	@Approved_By       					nvarchar(100), 
	@Modified_By_ID						nvarchar(50) = NULL
	
	 
	 
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE     @tState Nvarchar(Max)
			,@Employee_ID int
		BEGIN TRY
		 BEGIN
		   BEGIN Transaction
				SELECT @Employee_ID = Employee_ID 
				from SETUP_EMPLOYEE_PERSONAL_MASTER
				where User_ID = @Modified_By_ID
			BEGIN 			

						UPDATE receipt_master
						SET
							Approved2_By	= @Approved_By,
							Approved2_Date	= GetDate(),
							Edit_By			= @Modified_By_ID,
							Edit_Date		= GetDate(),
							Is_Closed		= 1
							,Closed_Date	= GetDate()
							,Closed_By_ID	= @Modified_By_ID
							WHERE 1=1
						AND	Receipt_Master_ID = @Receipt_Master_ID
	
			END	 
			

			;WITH GETPOQUANTITYDATA AS (	SELECT  
													SUM(poid.Quantity) AS POQuantity,
												   poid.Purchase_Order_ID

										FROM PURCHASE_ORDER_ITEM_DETAIL poid 
										INNER JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = POID.Purchase_Order_ID

										WHERE 1=1
										AND POM.Status_ID = 1
										AND POM.Purchase_Order_ID IN (Select po_id from RECEIPT_SOURCE_DETAIL where Receipt_Master_ID = @Receipt_Master_ID)
																			GROUP BY poid.Purchase_Order_ID )


										, GETRECEIVINGQTY AS (	SELECT  
																		   SUM(RD.Quantity) AS reQuantity,
																		   POM.Purchase_Order_ID

										FROM RECEIPT_MASTER RM 

										INNER JOIN RECEIPT_DETAIL RD ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
										INNER JOIN PURCHASE_ORDER_ITEM_DETAIL poid ON POID.PO_Item_Detail_ID = RD.PO_Item_Detail_ID
										INNER JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = POID.Purchase_Order_ID
										WHERE 1=1
										AND RM.Is_Active = 1
										AND POM.Purchase_Order_ID IN (Select po_id from RECEIPT_SOURCE_DETAIL  where Receipt_Master_ID = @Receipt_Master_ID)
																		GROUP BY POM.Purchase_Order_ID)

									

									UPDATE PURCHASE_ORDER_MASTER
									Set Is_Closed = 1,Is_Closed_By = @Employee_ID,Is_Closed_Date =  GetDate()
									WHERE 1=1
									and Purchase_Order_ID in (SELECT P.Purchase_Order_ID FROM GETPOQUANTITYDATA P
																INNER JOIN  GETRECEIVINGQTY r ON p.Purchase_Order_ID = r.Purchase_Order_ID
																Group BY P.Purchase_Order_ID,POQuantity ,reQuantity
																Having POQuantity = reQuantity )
													 
			--;With GetAllReceiptMasterData as (Select po_id from RECEIPT_SOURCE_DETAIL where Receipt_Master_ID = @Receipt_Master_ID )
			--, AllRetriveQuantity AS (

			--		SELECT  
			--		SUM(poid.Quantity) AS POQuantity,
			--		SUM(rd.Quantity) AS PRQuantity,
			--		poid.Purchase_Order_ID

			--		FROM RECEIPT_DETAIL rd
			--		INNER JOIN PURCHASE_ORDER_ITEM_DETAIL poid ON rd.PO_Item_Detail_ID = poid.PO_Item_Detail_ID
			--		WHERE 1=1
			--		AND Purchase_Order_ID IN (select po_id from GetAllReceiptMasterData)
			--		GROUP BY poid.Purchase_Order_ID
			--		HAVING SUM(poid.Quantity) = SUM(rd.Quantity)
					
			--		)
  

					--Update PURCHASE_ORDER_MASTER
					--Set Is_Closed = 1,Is_Closed_By = @Employee_ID,Is_Closed_Date =  GetDate()
					--WHERE 1=1
					--and  Purchase_Order_ID in (Select Purchase_Order_ID
					--from AllRetriveQuantity)

			
		COMMIT TRANSACTION		

		 END
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END --1
