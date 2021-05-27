IF OBJECTPROPERTY(OBJECT_ID('SP_MONTH_CHECK_BY_USER_DETAIL'), N'IsProcedure') = 1
DROP PROCEDURE SP_MONTH_CHECK_BY_USER_DETAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
 
CREATE PROCEDURE [dbo].[SP_MONTH_CHECK_BY_USER_DETAIL]
    @Date             Datetime = null
   ,@Property_ID      int
AS
BEGIN
 
 DECLARE @StartDate datetime,@CheckDate varChar(255)

 select @StartDate= Start_Date
 from SETUP_FINANCIAL_YEAR_MASTER
 where @Date between Start_Date AND End_Date
	  
	SELECT Month_Closed,Closing_Month
	FROM SETUP_MONTHLY_CLOSING_MASTER
	WHERE isactive = 1
	AND Convert(Date,@Date) between Convert(Date,@StartDate) and Convert(Date,Closing_month)
	AND month_closed = 1  
	and Property_id = @Property_ID
	 
   SELECT  @CheckDate = convert(varchar(7), Closing_Month, 126)     -- MONTH(Closing_Month) 
	FROM SETUP_MONTHLY_CLOSING_MASTER
	WHERE isactive = 1
	--AND Convert(Date,@Date) between Convert(Date,@StartDate) and Convert(Date,Closing_month)
	AND month_closed = 0  
	and Property_id = @Property_ID
	
	IF @CheckDate  <> Cast(convert(varchar(7),@Date, 126) as  nvarchar(100))   --MONTH(@Date)
	BEGIN
		SELECT Month_Closed,Closing_Month, 0 AS StatusCheck
		FROM SETUP_MONTHLY_CLOSING_MASTER
		WHERE isactive = 1
		--AND Convert(Date,@Date) between Convert(Date,@StartDate) and Convert(Date,Closing_month)
		AND month_closed = 0  
		and Property_id = @Property_ID
	END
	ELSE
	BEGIN
	select 1 as StatusCheck
	END

END
 