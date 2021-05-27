select *
from ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL

Alter table ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL
Alter column Estimated_Unit_Price Decimal(18,2)

select  *
from PURCHASE_ORDER_ITEM_DETAIL



Alter table PURCHASE_ORDER_ITEM_DETAIL
Alter column unit_price Decimal(18,2)

select *
from SETUP_CATALOG_ITEM_DETAIL


Alter table SETUP_CATALOG_ITEM_DETAIL
Alter column unit_price Decimal(18,2)



select *
from RECEIPT_DETAIL


Alter table RECEIPT_DETAIL
Alter column Unit_Price Decimal(18,2)


select *
from SALES_TAX_INVOICE_ITEM_DETAIL




Alter table SALES_TAX_INVOICE_ITEM_DETAIL
Alter column Unit_Amount Decimal(18,2)


select *
from mrr_detail


Alter table mrr_detail
Alter column Unit_Price Decimal(18,2)


select *
from ISSUE_DETAIL


Alter table ISSUE_DETAIL
Alter column UnitPrice Decimal(18,2)



Alter table MONTHLY_STOCK_DETAIL_BY_PROPERTY
Alter column Unit_Price decimal(18,2)



Alter table FINANCIAL_YEAR_BALANCE
Alter column Unit_Price decimal(18,2)
 