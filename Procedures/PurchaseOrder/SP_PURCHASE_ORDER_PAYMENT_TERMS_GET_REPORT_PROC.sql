IF OBJECTPROPERTY(OBJECT_ID('SP_PURCHASE_ORDER_PAYMENT_TERMS_GET_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_PURCHASE_ORDER_PAYMENT_TERMS_GET_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE  SP_PURCHASE_ORDER_PAYMENT_TERMS_GET_REPORT
	@Transaction_ID Varchar(30)
AS
DECLARE @Purchase_Order_ID as bigint
,		@Is_Catalog INT = (SELECT Is_Catalogue FROM PURCHASE_ORDER_MASTER WHERE Transaction_ID = @Transaction_ID) 

SELECT @Purchase_Order_ID = Purchase_Order_ID FROM Purchase_Order_MasterWhere Transaction_ID=@Transaction_ID


BEGIN

	IF @Is_Catalog = 1
		BEGIN
				;WITH CreditTerms AS 
				(
				--	SELECT 
				--	@Transaction_ID AS Transaction_ID
				--,	CAST(sct.Description + ' ' + CAST(sct.CreaditDays AS NVARCHAR(MAX)) + ' ' + 'days.' AS NVARCHAR(MAX)) AS [Description]
				--,	0 AS Purchase_Order_ID
				--,	0 AS Po_Term_Detail_ID
				--	FROM setup_supplier_master ssm
				--	INNER JOIN SETUP_CREDIT_TERMS  sct ON ssm.Credit_Term_ID = sct.CreditTermID 
				--	WHERE 1=1
				--	AND Supplier_ID = (SELECT Supplier_ID FROM PURCHASE_ORDER_MASTER WHERE Transaction_ID = @Transaction_ID)
     
				--	UNION ALL
    
					SELECT 
					@Transaction_ID AS Transaction_ID
				,	Terms AS [Description]
				,	0 AS Purchase_Order_ID
				,	0 AS Po_Term_Detail_ID
					FROM SETUP_GENERAL_TERMS
					WHERE 1=1
					AND Isactive = 1
					AND Is_Default = 1
				)	

			,	CombinedQuery AS

				(

					SELECT
					@Transaction_ID AS Transaction_ID
				,	Description
				,	Purchase_Order_ID
				,	Po_Term_Detail_ID
					FROM CreditTerms

					UNION ALL

					SELECT
	
					@Transaction_ID AS Transaction_ID,
					POPTD.[Description] AS [Description],
					POPTD.[Purchase_Order_ID] AS Purchase_Order_ID,
					POPTD.[Po_Term_Detail_ID] AS Po_Term_Detail_ID
	   
					FROM SETUP_MAPPING_PO_TERMS_DETAIL POPTD
    	 
					WHERE 1=1
					AND POPTD.Purchase_Order_ID= @Purchase_Order_ID

				)

				SELECT 
				Transaction_ID
			,	CAST(ROW_NUMBER() OVER (ORDER BY Purchase_Order_ID ASC) AS VARCHAR) + '. ' + [Description] AS [Description]
			,	Purchase_Order_ID
			,	PO_TERM_DETAIL_ID
				FROM CombinedQuery
		END

	ELSE IF @Is_Catalog = 0
		BEGIN
					SELECT	
					@Transaction_ID as Transaction_ID,
					CAST(ROW_NUMBER() OVER (ORDER BY POPTD.Po_Term_Detail_ID ASC) AS VARCHAR) + '. ' + POPTD.[Description] AS [Description],
					POPTD.[Purchase_Order_ID],
					POPTD.[Po_Term_Detail_ID]
	   
					FROM SETUP_MAPPING_PO_TERMS_DETAIL POPTD
    	 
					WHERE 1=1
					AND POPTD.Purchase_Order_ID= @Purchase_Order_ID
					ORDER By POPTD.Po_Term_Detail_ID
		END
END
GO