ALTER TABLE mrr_detail
    ADD 
        Unit_Price MONEY NULL;

Update mrr_detail
SET Unit_Price = 0
WHERE 1 = 1

ALTER TABLE mrr_detail
ALTER COLUMN Unit_Price MONEY NOT NULL;