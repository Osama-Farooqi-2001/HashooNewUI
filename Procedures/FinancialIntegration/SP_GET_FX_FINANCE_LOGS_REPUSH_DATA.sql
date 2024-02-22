IF OBJECTPROPERTY(OBJECT_ID('SP_GET_FX_FINANCE_LOGS_REPUSH_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_FX_FINANCE_LOGS_REPUSH_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- 

ZA = ZUHAIR ALI

<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        19-02-2024       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_FX_FINANCE_LOGS_REPUSH_DATA]
		@Property			BIGINT
,		@ToDate				NVARCHAR(50) = NULL
,		@JsonDownload		INT

AS 

BEGIN

			IF @ToDate IS NULL OR @ToDate =''
			BEGIN
				SELECT @ToDate = '1/1/2999'
			END 

			IF @JsonDownload = 0

			BEGIN

			;WITH FxFinanceLogsDate AS (

					SELECT 
						ffl.[Id],
						ffl.[Logdate],
						ffl.[Statuscode],
						ffl.[Requestbody],
						ffl.[Responsemessage],
						ffl.[Lastprocess],
						ffl.[Failureattempt],
						ffl.[IsDirty],
						ffl.[PropertyId],
						sbm.[Branch_Name]
					FROM FxFinanceLogs ffl
					inner join SETUP_BRANCH_MASTER sbm on sbm.Branch_ID=ffl.PropertyId
					WHERE 1=1
					AND (ffl.PropertyId = @Property OR @Property = -1)
					AND (ffl.Statuscode = 1)
					AND (CONVERT(DATE, ffl.MonthDate) BETWEEN CONVERT(DATE,@ToDate) AND CONVERT(DATE,@ToDate))

					)

					SELECT DISTINCT
						dd.[Id],
						dd.[Logdate],
						dd.[Statuscode],
						dd.[Requestbody],
						dd.[Responsemessage],
						dd.[Lastprocess],
						dd.[Failureattempt],
						case when dd.[IsDirty]=1 then 'Yes' else 'NO' end as IsDirty,
						dd.[PropertyId],
						dd.[Branch_Name]
					FROM FxFinanceLogsDate dd					
			END

			ELSE
			BEGIN
			
			;WITH FxFinanceLogsDate AS (

					SELECT 
						ffl.[Id],
						ffl.[Logdate],
						ffl.[Statuscode],
						ffl.[Requestbody],
						ffl.[Responsemessage],
						ffl.[Lastprocess],
						ffl.[Failureattempt],
						ffl.[IsDirty],
						ffl.[PropertyId],
						sbm.[Branch_Name]
					FROM FxFinanceLogs ffl
					inner join SETUP_BRANCH_MASTER sbm on sbm.Branch_ID=ffl.PropertyId
					WHERE 1=1
					AND (ffl.PropertyId = @Property OR @Property = -1)
					AND (ffl.Statuscode = 1)
					AND (CONVERT(DATE, ffl.MonthDate) BETWEEN CONVERT(DATE,@ToDate) AND CONVERT(DATE,@ToDate))

					)

					SELECT DISTINCT

					dd.[Requestbody]
						
					FROM FxFinanceLogsDate dd		

			END
END