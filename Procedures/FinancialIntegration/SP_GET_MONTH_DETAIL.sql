IF OBJECTPROPERTY(OBJECT_ID('SP_GET_MONTH_DETAIL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_MONTH_DETAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Exp Type for Stock Report Data.

MO = Muhammad Owais

<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        14-11-2019       MO	Created.

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_MONTH_DETAIL]

AS
BEGIN
				DECLARE @MonthDate   DATE 
						,@date       DATE
						,@PropertyId int
						,@Count	     int= 0
						,@Index      int=0
						 
						,@EndDate    DATETIME



			DECLARE  @MonthDetail TABLE 
						   (iSno int identity(1,1)
						   ,iProperty int)
			DECLARE  @AllPropertyMonthDetail TABLE
						   (iSno int identity(1,1)
						   ,iMonthDate datetime
						   ,iPropertyId int
						   ,MonthClosingDate datetime)

		Set @date = (select distinct Closing_Month from SETUP_MONTHLY_CLOSING_MASTER where 1=1 and IsActive = 1 and IsPosted = 0) -- GET Closing month date

		SELECT @MonthDate = DATEADD(month, DATEDIFF(month, 0, @date), 0) -- get month start date
 
		;WITH GetProperty as (select Property_id from SETUP_MONTHLY_CLOSING_MASTER where 1=1 and IsActive = 1 and IsPosted = 0) --get all properties date

		INSERT INTO @MonthDetail
		Select Property_id 
		FROM GetProperty 

						 BEGIN -- LOOP BEGIN

									select @Count = Count(*) from @MonthDetail 
										   SELECT @Index = 1 
											  IF @Count > 0 
												 BEGIN -- COUNT  
													WHILE (@Index <= @Count) 
													 BEGIN --WHILE LOOP 
														SELECT @PropertyId = iProperty FROM @MonthDetail WHERE 1=1 AND iSNo = @Index
								 
							 
											
														;WITH ListDates(MonthDate) AS
														(    SELECT @MonthDate AS DATE
															UNION ALL
															SELECT DATEADD(DAY,1,MonthDate)
															FROM ListDates 
															WHERE MonthDate < @date)


														insert into @AllPropertyMonthDetail
														SELECT MonthDate,@PropertyId as PropertyId,@date MonthClosingDate
														FROM ListDates
											 

										 
														SET @Index = @Index + 1

													 END --WHILE LOOP

												 END --COUNT
									 
									END -- LOOP END
						select iMonthDate as MonthDate,iPropertyId as PropertyId,MonthClosingDate 
						from @AllPropertyMonthDetail
						 
						 
END

