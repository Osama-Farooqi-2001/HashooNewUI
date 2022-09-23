IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PAYMENT_TERM_DETAIL'), N'IsProcedure') = 1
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
,@p_CatalogueNonCatalogueChecked BIT
) 
  
AS 
       IF @p_PO_ID = 0 AND @p_CatalogueNonCatalogueChecked = 1
		BEGIN

		SELECT Supplier_ID as GeneralTermID,CAST(sct.Description + ' ' + CAST(sct.CreaditDays AS NVARCHAR(MAX)) + ' ' + 'days.' AS NVARCHAR(MAX)) AS PO_Payment_Term_Description, 0 AS Checked,1 AS tEnabled
		--FROM PURCHASE_ORDER_SUPPLIER_DETAILS ssm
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

		ELSE IF @p_PO_ID = 0 AND @p_CatalogueNonCatalogueChecked = 0
		BEGIN
		
			--SELECT Supplier_ID as GeneralTermID,CAST(sct.Description + ' ' + CAST(sct.CreaditDays AS NVARCHAR(MAX)) + ' ' + 'days.' AS NVARCHAR(MAX)) AS PO_Payment_Term_Description, 0 AS Checked,1 AS tEnabled
			--FROM setup_supplier_master ssm
			--INNER JOIN SETUP_CREDIT_TERMS  sct ON ssm.Credit_Term_ID = sct.CreditTermID 
			--WHERE 1=1
			--AND Supplier_ID = @p_Supplier_ID
     
			--UNION ALL
    
			--SELECT GeneralTermID ,Terms, CASE WHEN Is_Default = 0 OR Is_Default IS NULL THEN 0 ELSE 1 END AS Checked,1 as tEnabled
			--FROM SETUP_GENERAL_TERMS
			--WHERE 1=1
			--AND Isactive = 1

			--UNION ALL

			SELECT DISTINCT BPO_Special_Terms_Detail_ID AS GeneralTermID, Special_Payment_Terms AS PO_Payment_Term_Description, 1 AS Checked, 1 AS tEnabled 
			FROM BLANKET_PURCHASE_ORDER_SPECIAL_TERMS ST
			INNER JOIN BLANKET_PURCHASE_ORDER_MASTER BPO ON BPO.BPO_ID = ST.BPO_ID
			INNER JOIN BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOID ON BPOID.BPO_ID = BPO.BPO_ID
			INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID ON AMRID.Item_ID = BPOID.Item_ID
			WHERE 1=1
			AND BPO.Supplier_ID = @p_Supplier_ID
			AND GETDATE() BETWEEN BPO.Effective_Date AND BPO.Validity_Date
			AND GETDATE() BETWEEN AMRID.Effective_Date AND AMRID.Validity_Date
		END

		ELSE
		
		BEGIN

					SELECT Supplier_ID as GeneralTermID,CAST(sct.Description + ' ' + CAST(sct.CreaditDays AS NVARCHAR(MAX)) + ' ' + 'days.' AS NVARCHAR(MAX)) AS PO_Payment_Term_Description, 0 AS Checked,1 AS tEnabled
					--FROM PURCHASE_ORDER_SUPPLIER_DETAILS ssm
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
     