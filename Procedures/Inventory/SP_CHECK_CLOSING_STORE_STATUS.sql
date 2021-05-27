IF OBJECTPROPERTY(OBJECT_ID('SP_CHECK_CLOSING_STORE_STATUS'), N'IsProcedure') = 1
DROP PROCEDURE SP_CHECK_CLOSING_STORE_STATUS
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/****** Object:  StoredProcedure [dbo].[SP_GET_ISSUE_REQUEST_LIST_DATA]    Script Date: 6/11/2018 1:26:19 PM ******/
 
--SP_MRR_GET_DATA 1
-- =============================================

-- =============================================
--SP_MRR_GET_DATA 1
CREATE PROCEDURE [dbo].[SP_CHECK_CLOSING_STORE_STATUS]
   @BalanceDate Datetime
   ,@Warehouse_id    int
   ,@Property_ID   int
AS
BEGIN
 Declare @ERROR Nvarchar(max)
	   IF EXISTS (select 1 from MONTHLY_STOCK_DETAIL_BY_PROPERTY WHERE 1=1 and balance_Date =(@BalanceDate + 1) and warehouse_id = @Warehouse_id and property_id  =@Property_ID)
	               BEGIN
				    
				      select 1 as CheckValue
				   END
	   else
	   BEGIN
	   select 0 as CheckValue
	   END
END
