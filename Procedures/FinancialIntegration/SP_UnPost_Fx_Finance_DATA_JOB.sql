IF OBJECTPROPERTY(OBJECT_ID('SP_UnPost_Fx_Finance_DATA_JOB'), N'IsProcedure') = 1
DROP PROCEDURE SP_UnPost_Fx_Finance_DATA_JOB
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_UnPost_Fx_Finance_DATA_JOB] 
	@PropertyID		INT
AS
BEGIN

	declare @propertyClosedDate datetime,@fromDate datetime,@toDate datetime
	
	select top (1) @propertyClosedDate= Closing_Month from SETUP_MONTHLY_CLOSING_MASTER where Property_id=@PropertyID and isposted =1 and Month_Closed=1 order by Closing_ID desc
	
	SELECT 
	@fromDate= @propertyClosedDate-DAY(@propertyClosedDate)+1, -- property closed date month first day 
	@toDate=EOMONTH(@propertyClosedDate) -- property closed date month last day
	
		UPDATE SETUP_MONTHLY_CLOSING_MASTER 
		SET IsPosted=NULL 
		,	IsPostedBy = NULL
		WHERE 1=1
		AND Property_id=@PropertyID 
		and isposted = 1 
		and Month_Closed=1
		and IsActive=1
		and Convert(date,Closing_Month)=Convert(date,@propertyClosedDate)

		UPDATE ISSUE_MASTER
		SET		Is_IDs_Posted = NULL
		,		IDs_Posted_By = NULL
		,		IDs_Posted_Date = NULL
		WHERE 1=1
		and Convert(date,Issue_Date) between Convert(date,@fromDate) and Convert(date,@toDate)
		AND Branch_ID=@PropertyID 

		UPDATE RECEIPT_MASTER
		SET		Is_IDs_Posted = NULL
		,		IDs_Posted_By = NULL
		,		IDs_Posted_Date = NULL
		WHERE 1=1
		and Convert(date,Receipt_Date) between Convert(date,@fromDate) and Convert(date,@toDate)
		AND Branch_ID=@PropertyID 

END