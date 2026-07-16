Alter PROCEDURE [dbo].[Get_One_Time_Supplier]
	@Branchid AS BIGINT
	
AS
BEGIN
	
	

    -- Insert statements for procedure here
	SELECT SupplierName,'' AS Supplier_COA_Code,
	 ISNULL(POM.Is_Closed,0) AS Is_Active,Branch_ID,OneTimeSupplierId
	from PURCHASE_ORDER_MASTER POM 
	where IsOneTimeSupplier=1
	 AND		
	 POM.branch_id = @Branchid 
	 and OneTimeSupplierId not in  (select supplier_ID from SETUP_ONE_TIME_SUPPLIER_COA_MAPPING where Branch_ID = @Branchid)

	 UNION ALL

	 select pom.SupplierName as SupplierName,ss.Supplier_COA_Code 
	 ,ISNULL(POM.Is_Closed,0) AS Is_Active,ss.Branch_ID,OneTimeSupplierId
	 from SETUP_ONE_TIME_SUPPLIER_COA_MAPPING ss
	 inner join PURCHASE_ORDER_MASTER pom on ss.supplier_id =pom.OneTimeSupplierId
	 where ss.Branch_ID = @Branchid
      ORDER  BY POM.SupplierName 
END
GO