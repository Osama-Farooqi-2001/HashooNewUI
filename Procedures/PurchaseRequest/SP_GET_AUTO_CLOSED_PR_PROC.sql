IF OBJECTPROPERTY(object_id('SP_GET_AUTO_CLOSED_PR'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_AUTO_CLOSED_PR
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.
   002		 16-11-2021		  ZA			  Catalogue PO Auto Acceptance.

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_AUTO_CLOSED_PR](
  @User_ID                 INT
 ,@p_POID                  INT 
 
)
 
AS
DECLARE @BranchType nvarchar(100)
,		@PO_Tye NVARCHAR(50) = (SELECT AMR_TYPE_ID FROM PURCHASE_ORDER_MASTER WHERE Purchase_Order_ID = @p_POID)
,		@POCatalogueType INT = (SELECT ISNULL(Is_Catalogue,0) FROM PURCHASE_ORDER_MASTER WHERE Purchase_Order_ID = @p_POID)

  BEGIN --1
						IF (@PO_Tye = 10 OR @POCatalogueType = 1)
						BEGIN -- Auto Supplier Acceptance Begin

						INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO
						(
						User_ID,
						Transaction_ID,
						Form_ID,
						ActivityType_ID,
						Activity_Date,
						Sent_To,
						Send_Date,
						Sent_Comments,
						Reason_ID,
						Sent_To_Type
						)

						VALUES(

						(SELECT User_ID FROM 
						PURCHASE_ORDER_MASTER POM 
						INNER JOIN setup_supplier_master SSM ON SSM.Supplier_ID = POM.Supplier_ID
						where Purchase_Order_ID = @p_POID),

						@p_POID,

						82,
						1,
						GETDATE(),

						(SELECT POM.Supplier_ID FROM 
						PURCHASE_ORDER_MASTER POM 
						WHERE Purchase_Order_ID = @p_POID),

						GETDATE(),
						'Auto: Supplier Approval',
						16,
						'S'
						)

						UPDATE PURCHASE_ORDER_MASTER
						SET IsSupplierApproved = 1
						,	IsSupplierApprovedDate = GETDATE()
						WHERE Purchase_Order_ID = @p_POID

						END -- Auto Supplier Acceptance End

						;WITH GetAllSource AS ( SELECT *
												FROM  PURCHASE_ORDER_ITEM_DETAIL
												WHERE 1=1
												AND Purchase_Order_ID = @p_POID)

						,AllPR as(SELECT Source_Transaction_ID PR_TransactionID,sum(Quantity) as POQuantity
										FROM PURCHASE_ORDER_ITEM_DETAIL
										WHERE 1=1
										AND Purchase_Order_ID in (
										SELECT Purchase_Order_ID
										FROM PURCHASE_ORDER_SOURCE_DETAIL
										WHERE Source_Transaction_ID in (
										SELECT Source_Transaction_ID
										FROM GetAllSource))
										Group by Source_Transaction_ID)


						,FinalQuery as(select d.PR_TransactionID,d.POQuantity,Sum(adm.Quantity)as PR_Qty
								from AllPR d
								INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER am ON am.Transaction_ID = d.PR_TransactionID
								INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL adm ON adm.Administrative_Material_Requisition_ID = am.Administrative_Material_Requisition_ID
								GROUP BY d.PR_TransactionID,d.POQuantity
								Having d.POQuantity = Sum(adm.Quantity))
					

					UPDATE ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER
					SET 
					Is_Closed = 1
				,	Is_Closed_By = @User_ID
				,	Is_Closed_Date = GETDATE()
					WHERE 1=1
					AND  Transaction_ID IN (	
						SELECT PR_TransactionID
						FROM FinalQuery
					)
   END