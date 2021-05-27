SELECT * FROM SECURITY_FORMS
WHERE 1 = 1
	  AND Form_Name IN (
						'PO KPI Report'
						,'PR KPI Report'
						,'PO Receiving Balance Report'
						,'Department/Stock Transfer Report'
						,'Pending Inv Transaction History Report'
						,'Price Comparison Report'
						,'Slow Moving Report'
						,'Exp Items Difference'
						,'Inventory Aging Report'
						,'Re Order Stock Report'
						,'Issue Request Report'
						,'Issue Note Report'
						,'Receipt Note Report'
						)
ORDER BY 1 DESC


UPDATE SETUP_PAGING_MASTER
SET Page_Size = 100
WHERE 1 = 1
	  AND Form_Id IN (
						329
						,330
						,331
						,352
						,351
						,350
						,349
						,348
						,347
						,346
						,344
						,343
						,340
					 )