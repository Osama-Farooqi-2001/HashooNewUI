IF OBJECTPROPERTY(OBJECT_ID('SP_GET_Fx_Finance_Logs_REPORT_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_Fx_Finance_Logs_REPORT_DATA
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

CREATE PROCEDURE [dbo].[SP_GET_Fx_Finance_Logs_REPORT_DATA]
		@Property			BIGINT
,		@FromDate			NVARCHAR(50) = NULL
,		@ToDate				NVARCHAR(50) = NULL
,		@StartRecord		INT
,		@IsExcelDownload	INT
,		@Form_ID			INT
,		@JVType				INT

AS 

BEGIN

DECLARE @PageSize INT

SELECT @PageSize = Page_Size
FROM SETUP_PAGING_MASTER
WHERE 
1 = 1
AND Form_Id = @Form_ID

			IF @FromDate IS NULL OR @FromDate = ''
			BEGIN
				SELECT @FromDate = '1/1/1990'
			END

			IF @ToDate IS NULL OR @ToDate =''
			BEGIN
				SELECT @ToDate = '1/1/2999'
			END 

			IF @IsExcelDownload = 0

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
					AND (ffl.Statuscode = @JVType)
					AND (CONVERT(DATE, ffl.Logdate) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))

					)
					,GetData AS (
									SELECT COUNT(*) AS Count
								,	(SELECT CONVERT(VARCHAR(MAX),@pageSize)) AS PageSize 
									FROM FxFinanceLogsDate dt 
								)
					
					SELECT DISTINCT
						dd.[Id],
						dd.[Logdate],
						CASE WHEN dd.[Statuscode] = 1 THEN 'Success' ELSE 'Failure' END AS Statuscode,
						dd.[Requestbody],
						dd.[Responsemessage],
						dd.[Lastprocess],
						dd.[Failureattempt],
						case when dd.[IsDirty]=1 then 'Yes' else 'NO' end as IsDirty,
						dd.[PropertyId],
						dd.[Branch_Name],
						gd.Count,
						gd.PageSize
					FROM FxFinanceLogsDate dd
					CROSS JOIN GetData gd
					ORDER BY dd.[Id] OFFSET @StartRecord ROWS FETCH NEXT @PageSize ROWS ONLY OPTION (RECOMPILE);

			END

			ELSE IF @IsExcelDownload = 1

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
					AND (ffl.Statuscode = @JVType)
					AND (CONVERT(DATE, ffl.Logdate) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))

					)
					
					
					SELECT DISTINCT
						dd.[Logdate] as 'Log Date',
						CASE WHEN dd.[Statuscode] = 1 THEN 'Success' ELSE 'Failure' END AS 'Status Code',
						dd.[Requestbody] as 'Request Body',
						dd.[Responsemessage] as 'Response Message',
						dd.[Lastprocess] as 'Last Process',
						dd.[Failureattempt] as 'Failure Attempt',
						case when dd.[IsDirty]=1 then 'Yes' else 'NO' end as 'Data Modified',
						dd.[Branch_Name] as 'Property Name'
					FROM FxFinanceLogsDate dd
					--ORDER BY dd.[Id]

			END

END