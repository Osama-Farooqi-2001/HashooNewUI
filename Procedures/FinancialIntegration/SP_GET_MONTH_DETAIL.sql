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

Declare @MonthDate DATETIME ,@date DATETIME,@PropertyId int
Set @date = (select Closing_Month from SETUP_MONTHLY_CLOSING_MASTER where 1=1 and IsActive = 1 and IsPosted = 0)
SET @PropertyId = (select Property_id from SETUP_MONTHLY_CLOSING_MASTER where 1=1 and IsActive = 1 and IsPosted = 0)
SELECT @MonthDate = DATEADD(month, DATEDIFF(month, 0, @date), 0)   
 

 
 
;WITH N(N) AS 
				(SELECT 1 FROM(VALUES(1),(1),(1),(1),(1),(1))M(N)),
					tally(N)AS(SELECT ROW_NUMBER()OVER(ORDER BY N.N)FROM N,N a)
				SELECT top(day(EOMONTH(@MonthDate)))
				N MonthDay,
				dateadd(d,N-1, @MonthDate) MonthDate ,@PropertyId as PropertyId,@date MonthClosingDate
				 
FROM tally
END

