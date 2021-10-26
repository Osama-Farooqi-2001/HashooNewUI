IF OBJECTPROPERTY(OBJECT_ID('SP_GET_SPECIAL_PAYMENT_TERMS_DETAIL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SPECIAL_PAYMENT_TERMS_DETAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       07-04-2021       ZA			  Created.
              
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_SPECIAL_PAYMENT_TERMS_DETAIL]
(
	@p_BPOID			INT
) 
  
AS 

		BEGIN

					SELECT Supplier_ID as GeneralTermID,CAST(sct.Description + ' ' + CAST(sct.CreaditDays AS NVARCHAR(MAX)) + ' ' + 'days.' AS NVARCHAR(MAX)) AS PO_Payment_Term_Description, 0 AS Checked,1 AS tEnabled
					FROM setup_supplier_master ssm
					INNER JOIN SETUP_CREDIT_TERMS sct ON ssm.Credit_Term_ID = sct.CreditTermID 
					WHERE 1=1
					AND CAST(sct.Description + ' ' + CAST(sct.CreaditDays AS NVARCHAR(MAX)) + ' ' + 'days.' AS NVARCHAR(MAX)) not in (select Description from SETUP_MAPPING_PO_TERMS_DETAIL WHere PURCHASE_ORDER_ID = @p_BPOID) 
     
					 UNION ALL
    
					SELECT GeneralTermID ,Terms, 0 as Checked,1 as tEnabled
					FROM SETUP_GENERAL_TERMS
					WHERE 1=1
					AND Isactive = 1
					AND Terms not in (select Description from SETUP_MAPPING_PO_TERMS_DETAIL WHere PURCHASE_ORDER_ID = @p_BPOID) 
                    UNION ALL

					SELECT PO_TERM_DETAIL_ID AS GeneralTermID, Description AS PO_Payment_Term_Description, 1 as Checked,0 as tEnabled FROM SETUP_MAPPING_PO_TERMS_DETAIL
					WHERE PURCHASE_ORDER_ID = @p_BPOID 
					AND Isactive = 1 
					Order by 1 desc
		END     