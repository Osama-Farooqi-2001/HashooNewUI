IF OBJECTPROPERTY(object_id('SP_GET_PAYMENT_TERM_DETAIL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PAYMENT_TERM_DETAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO.

AA = Azhar Ayub

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.       
              
</ChangeLog>

*******************************************************************************
*/
--- exec SP_PURCHASE_ORDER_SOURCE_VALIDATION 'AMR141500028' 

CREATE PROCEDURE [dbo].[SP_GET_PAYMENT_TERM_DETAIL](
 @p_PO_ID       INT
,@p_Supplier_ID INT
) 
  
AS 
       IF @p_PO_ID = 0
		BEGIN

		SELECT Supplier_ID as GeneralTermID,CAST(sct.Description + ' ' + CAST(sct.CreaditDays AS NVARCHAR(MAX)) + ' ' + 'days.' AS NVARCHAR(MAX)) AS PO_Payment_Term_Description, 0 AS Checked,1 AS tEnabled
		FROM setup_supplier_master ssm
		INNER JOIN SETUP_CREDIT_TERMS  sct ON ssm.Credit_Term_ID = sct.CreditTermID 
		WHERE 1=1
		AND Supplier_ID = @p_Supplier_ID
     
		 UNION ALL
    
		SELECT GeneralTermID ,Terms, CASE WHEN Is_Default = 0 OR Is_Default IS NULL THEN 0 ELSE 1 END AS Checked,1 as tEnabled
		FROM SETUP_GENERAL_TERMS
		WHERE 1=1
		AND Isactive = 1
		
		END

		ELSE
		
		BEGIN

					SELECT Supplier_ID as GeneralTermID,CAST(sct.Description + ' ' + CAST(sct.CreaditDays AS NVARCHAR(MAX)) + ' ' + 'days.' AS NVARCHAR(MAX)) AS PO_Payment_Term_Description, 0 AS Checked,1 AS tEnabled
					FROM setup_supplier_master ssm
					INNER JOIN SETUP_CREDIT_TERMS sct ON ssm.Credit_Term_ID = sct.CreditTermID 
					WHERE 1=1
					AND CAST(sct.Description + ' ' + CAST(sct.CreaditDays AS NVARCHAR(MAX)) + ' ' + 'days.' AS NVARCHAR(MAX)) not in (select Description from SETUP_MAPPING_PO_TERMS_DETAIL WHere PURCHASE_ORDER_ID = @p_PO_ID) 
					AND Supplier_ID = @p_Supplier_ID
     
					 UNION ALL
    
					SELECT GeneralTermID ,Terms, 0 as Checked,1 as tEnabled
					FROM SETUP_GENERAL_TERMS
					WHERE 1=1
					AND Isactive = 1
					AND Terms not in (select Description from SETUP_MAPPING_PO_TERMS_DETAIL WHere PURCHASE_ORDER_ID = @p_PO_ID) 
                    UNION ALL

					SELECT PO_TERM_DETAIL_ID AS GeneralTermID, Description AS PO_Payment_Term_Description, 1 as Checked,0 as tEnabled FROM SETUP_MAPPING_PO_TERMS_DETAIL
					WHERE PURCHASE_ORDER_ID = @p_PO_ID 
					AND Isactive = 1 
					Order by 1 desc
		   END
     