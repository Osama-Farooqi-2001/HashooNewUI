IF OBJECTPROPERTY(OBJECT_ID('SP_CHECK_UPDATE_STATUS_PR'), N'IsProcedure') = 1
DROP PROCEDURE SP_CHECK_UPDATE_STATUS_PR
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to check and update the status of PR.


AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       14-01-2022       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_CHECK_UPDATE_STATUS_PR]

	@PO_ID		NVARCHAR(50)	

AS

BEGIN

	DECLARE @POID INT = (SELECT Purchase_Order_ID FROM PURCHASE_ORDER_MASTER WHERE 1=1 AND Transaction_ID = @PO_ID)

	DECLARE @PRIDList TABLE
	(
				iSNo				INT IDENTITY(1,1)
		,		iPRID				INT
	)

	INSERT INTO @PRIDList
	(
		iPRID
	)
	SELECT DISTINCT
	AMRM.Administrative_Material_Requisition_ID 
	FROM ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID
	INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM ON AMRM.Administrative_Material_Requisition_ID = AMRID.Administrative_Material_Requisition_ID
	INNER JOIN  PURCHASE_ORDER_SOURCE_DETAIL POSD ON POSD.Source_Transaction_ID = AMRM.Transaction_ID
	WHERE 1=1
	and amrm.Status_ID= 1
	AND POSD.Purchase_Order_ID = @POID
	
	;WITH GetPRItemDetail AS (		
									SELECT 
									SUM(AMRID.Quantity) AS PRQuantity
								,	AMRM.Administrative_Material_Requisition_ID
								,	AMRID.Item_ID
								,	AMRID.AMR_Item_Detail_ID
									FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM
									INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID ON AMRM.Administrative_Material_Requisition_ID = AMRID.Administrative_Material_Requisition_ID
									WHERE 1=1
									AND AMRM.Administrative_Material_Requisition_ID IN			(	
																									(SELECT iPRID FROM @PRIDList)
																								)	
									GROUP BY AMRM.Administrative_Material_Requisition_ID ,	AMRID.Item_ID, AMRID.AMR_Item_Detail_ID
							)																																										
		,GetPOItemDetail AS (	
							
									SELECT 
									SUM(AMRID.Quantity) AS PRQuantity
								,	AMRM.Administrative_Material_Requisition_ID
								,	SUM(poid.Quantity) AS POQty
								,	AMRID.Item_ID
								,	POID.AMR_Item_Detail_ID
									FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM
									INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID ON AMRM.Administrative_Material_Requisition_ID = AMRID.Administrative_Material_Requisition_ID
									LEFT JOIN PURCHASE_ORDER_ITEM_DETAIL POID on POID.AMR_Item_Detail_ID = AMRID.AMR_Item_Detail_ID AND AMRID.Item_ID = POID.Item_ID
									INNER JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = POID.Purchase_Order_ID AND POM.Status_ID = 1
									WHERE 1=1
									AND AMRM.Administrative_Material_Requisition_ID IN			(	
																									SELECT iPRID FROM @PRIDList
																								)	
									GROUP BY AMRM.Administrative_Material_Requisition_ID ,	AMRID.Item_ID, POID.AMR_Item_Detail_ID
							)																																										


	,GetStatus AS	(			
								SELECT 
								SUM(f.PRQuantity) AS PRQuantity
							,	f.Administrative_Material_Requisition_ID
							,	SUM(POQty) AS POQty
							,	SUM(f.PRQuantity) - SUM(POQty) AS Diff
							,	CASE WHEN SUM(f.PRQuantity) - SUM(POQty) = 0
								THEN 'Fully Allocated' ELSE 'Partial' END AS StatusPR
								FROM GetPRItemDetail f	
								LEFT JOIN GetPOItemDetail GPO ON GPO.AMR_Item_Detail_ID = f.AMR_Item_Detail_ID
								GROUP BY f.Administrative_Material_Requisition_ID
					)
	 
	 
			UPDATE df
		    SET df.Reason_ID = CASE WHEN d.StatusPR = 'Partial' THEN 29 ELSE 30 END
			FROM GetStatus d
			INNER JOIN  PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR df on df.Transaction_ID = d.Administrative_Material_Requisition_ID
			WHERE 1=1
			AND System_Activity_ID IN (
												SELECT MAX(so.System_Activity_ID) AS System_Activity_ID
												FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR SO 
												WHERE 1=1
												AND SO.Transaction_ID IN (
																			SELECT Administrative_Material_Requisition_ID FROM GetStatus
																		 )
												GROUP BY SO.Transaction_ID

										)	
END