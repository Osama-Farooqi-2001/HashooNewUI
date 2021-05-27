IF OBJECTPROPERTY(object_id('SP_GET_PR_TYPE_SELECTION_AS_PER_REQ_DATE'), N'IsProcedure') = 1
DROP PROCEDURE [SP_GET_PR_TYPE_SELECTION_AS_PER_REQ_DATE]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       29-01-2018      ZA			  Created.                  
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_GET_PR_TYPE_SELECTION_AS_PER_REQ_DATE] (
@RequiredForDate datetime

)

AS
BEGIN

DECLARE @MonthEndDate DATETIME= Getdate() + 365
, @StartDate datetime,@Enddate datetime,@Count int
 
 Declare @Table Table(Date datetime,Dateday nvarchar(255),MonthNameDay nvarchar(255),Monthday  nvarchar(255) )
  

 IF convert(Date,@RequiredForDate) < Convert(Date,getdate())
 BEGIN
 select -1 as Error
 END

 ELSE 
 BEGIN

;WITH ctedaterange
    AS (SELECT [date]=Getdate()
        UNION ALL
        SELECT [date] + 1
        FROM   ctedaterange
        WHERE  [date] + 1 <= @MonthEndDate)
insert into @Table

 SELECT 
      CONVERT(VARCHAR(10), t1.[date], 120) AS [Date],
      Datename(dw, t1.[date])              AS [DATEDAY], 
      Datename(month, t1.[date])           AS [MonthName],
	  convert(varchar(5),t1.[date],110) as MonthDay
FROM   ctedaterange T1
where 1=1
and Datename(dw, t1.[date]) <> 'Sunday'
and  convert(varchar(5),t1.[date],110) not in (select Holiday_Date from SETUP_HOLIDAYS_MASTER where Getdate() between start_date and end_date)
OPTION (maxrecursion 0)  

  
 


  select  @Count = count(*)  
 from @Table
 where 1=1
 and date between Getdate() and @RequiredForDate
 --select @Count
   select am.AMR_Type_ID,am.AMR_Type_Name as AMR_Type_Name,1 'Error'
   from SETUP_AMR_TYPE_DAYS_DIFFERENTIATE d
   inner join SETUP_AMR_TYPE_MASTER am on am.AMR_Type_ID=  d.amr_type_id
   where 1=1
    and  @Count between dayfrom and dayto
	END
END
    	
	 