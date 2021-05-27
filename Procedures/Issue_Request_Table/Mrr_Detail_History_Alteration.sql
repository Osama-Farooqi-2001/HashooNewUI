ALTER TABLE mrr_detail_history
    ADD 
        Unit_Price MONEY NULL;

Update mrr_detail_history
SET Unit_Price = 0
WHERE 1 = 1

ALTER TABLE mrr_detail_history
ALTER COLUMN Unit_Price MONEY NOT NULL;