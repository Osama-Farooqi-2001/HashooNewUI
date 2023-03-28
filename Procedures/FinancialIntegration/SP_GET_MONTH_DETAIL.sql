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
				DECLARE @MonthDate			DATE 
						,@date				DATE
						,@PropertyId		INT
						,@IsPostedBy		NVARCHAR(60)
						,@FXPropertyCode	INT
						,@FXProductId		INT
						,@Count				INT= 0
						,@Index				INT=0						 
						,@EndDate			DATETIME

			DECLARE  @MonthDetail TABLE 
						   (
								iSno			INT IDENTITY(1,1)
						   ,	iProperty		INT
						   ,	iIsPostedBy		NVARCHAR(60)
						   ,	FXiPropertyCode	INT
						   ,	FXiProductId	INT
						   )

			DECLARE  @AllPropertyMonthDetail TABLE
						   (
								iSno				INT IDENTITY(1,1)
						   ,	iMonthDate			DATETIME
						   ,	iPropertyId			INT
						   ,	MonthClosingDate	DATETIME
						   ,	iIsPostedBy			NVARCHAR(60)
						   ,	FXiPropertyCode		INT
						   ,	FXiProductId		INT
						   )

		SET @date = (SELECT DISTINCT Closing_Month FROM SETUP_MONTHLY_CLOSING_MASTER WHERE 1=1 AND IsActive = 1 AND IsPosted = 0) -- GET Closing month date

		SELECT @MonthDate = DATEADD(month, DATEDIFF(MONTH, 0, @date), 0) -- get month start date
 
		;WITH GetProperty AS (SELECT Property_id, IsPostedBy, BM.COA_ID, BM.Branch_Code FROM SETUP_MONTHLY_CLOSING_MASTER MCM INNER JOIN SETUP_BRANCH_MASTER BM ON BM.Branch_ID = MCM.Property_id WHERE 1=1 AND MCM.IsActive = 1 AND IsPosted = 0) --get all properties date

		INSERT INTO @MonthDetail
		Select Property_id, IsPostedBy, COA_ID, Branch_Code
		FROM GetProperty 

						 BEGIN -- LOOP BEGIN

									select @Count = Count(*) from @MonthDetail 
										   SELECT @Index = 1 
											  IF @Count > 0 
												 BEGIN -- COUNT  
													WHILE (@Index <= @Count) 
													 BEGIN --WHILE LOOP 
														SELECT @PropertyId = iProperty FROM @MonthDetail WHERE 1=1 AND iSNo = @Index
														SELECT @IsPostedBy = iIsPostedBy FROM @MonthDetail WHERE 1=1 AND iSNo = @Index
														SELECT @FXPropertyCode = FXiPropertyCode FROM @MonthDetail WHERE 1=1 AND iSNo = @Index
														SELECT @FXProductId = FXiProductId FROM @MonthDetail WHERE 1=1 AND iSNo = @Index

														;WITH ListDates(MonthDate) AS
														(    SELECT @MonthDate AS DATE
															UNION ALL
															SELECT DATEADD(DAY,1,MonthDate)
															FROM ListDates 
															WHERE MonthDate < @date)


														insert into @AllPropertyMonthDetail
														SELECT MonthDate,@PropertyId as PropertyId,@date MonthClosingDate, @IsPostedBy AS IsPostedby, @FXPropertyCode AS FXPropertyCode, @FXProductId AS FXProductId
														FROM ListDates
											 

										 
														SET @Index = @Index + 1

													 END --WHILE LOOP

												 END --COUNT
									 
									END -- LOOP END
						select iMonthDate as MonthDate,iPropertyId as PropertyId,MonthClosingDate , iIsPostedBy AS IsPostedBy, FXiPropertyCode AS FXPropertyCode, FXiProductId AS FXProductId
						from @AllPropertyMonthDetail
						 
						 
END

