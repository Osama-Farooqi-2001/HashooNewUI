IF OBJECTPROPERTY(OBJECT_ID('SP_Post_Fx_Finance_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_Post_Fx_Finance_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_Post_Fx_Finance_DATA]
	@PropertyID		INT
,	@UserId			NVARCHAR(100)
AS
BEGIN
	-- Posting should only be for that recievings who's supplier have COA code existed -- req from azhar -- done by HA 19-12-22
	declare @ValidateCount int,@propertyClosedDate datetime,@fromDate datetime,@toDate datetime,@suppliers varchar(max)=null
	
	select @propertyClosedDate=Closing_Month from SETUP_MONTHLY_CLOSING_MASTER where Property_id=@PropertyID and isposted is null and Month_Closed=1
	
	SELECT 
	@fromDate= @propertyClosedDate-DAY(@propertyClosedDate)+1, -- property closed date month first day 
	@toDate=EOMONTH(@propertyClosedDate) -- property closed date month last day
	
	select @ValidateCount=count(*) 
	from setup_supplier_master srm 
	LEFT JOIN RECEIPT_MASTER_SUPPLIER_DETAILS rmsd on srm.Supplier_ID = rmsd.Supplier_ID
	inner join RECEIPT_MASTER rm 
	on rmsd.Receipt_Master_Id=rm.Receipt_Master_ID 
	 where (srm.COA_ID is null or srm.COA_ID='') --no COA code
	 and rm.Branch_ID=@PropertyID				-- Property
	 and rm.Is_Active =1						-- closed
	 and Convert(date,rm.Receipt_Date) between Convert(date,@fromDate) and Convert(date,@toDate) --this month between clause from month closed for this property
	  
	 --closing master get date 
	 --
	 if @ValidateCount=0
	 begin
		UPDATE SETUP_MONTHLY_CLOSING_MASTER 
		SET IsPosted=0  
		,	IsPostedBy = @UserId
		WHERE 1=1
		AND Property_id=@PropertyID 
		and isposted is null  -- for this month 
		and Month_Closed=1
		and IsActive=1
		and Convert(date,Closing_Month)=Convert(date,@propertyClosedDate)
		select @ValidateCount as ErrorOccured
	end
	else
	begin
	 select @suppliers=coalesce(@suppliers+',','') + rmsd.Supplier_Name
	from setup_supplier_master srm 
	LEFT JOIN RECEIPT_MASTER_SUPPLIER_DETAILS rmsd on srm.Supplier_ID = rmsd.Supplier_ID
	inner join RECEIPT_MASTER rm 
	on rmsd.Receipt_Master_Id=rm.Receipt_Master_ID 
	 where (srm.COA_ID is null or srm.COA_ID='') --no COA code
	 and rm.Branch_ID=@PropertyID				-- Property
	 and rm.Is_Active =1						-- closed
	 and Convert(date,rm.Receipt_Date) between Convert(date,@fromDate) and Convert(date,@toDate) --this month between clause from month closed for this property
	 group by rmsd.Supplier_Name
	 select @ValidateCount as ErrorOccured,@suppliers as Suppliers
	end
END