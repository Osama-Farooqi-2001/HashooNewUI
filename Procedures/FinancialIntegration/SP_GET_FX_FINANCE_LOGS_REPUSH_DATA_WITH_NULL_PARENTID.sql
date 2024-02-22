IF OBJECTPROPERTY(OBJECT_ID('SP_GET_FX_FINANCE_LOGS_REPUSH_DATA_WITH_NULL_PARENTID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_FX_FINANCE_LOGS_REPUSH_DATA_WITH_NULL_PARENTID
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

CREATE PROCEDURE [dbo].[SP_GET_FX_FINANCE_LOGS_REPUSH_DATA_WITH_NULL_PARENTID]

		@Property			BIGINT
,		@ToDate				NVARCHAR(50) = NULL

AS 

BEGIN

			IF @ToDate IS NULL OR @ToDate =''
			BEGIN
				SELECT @ToDate = '1/1/2999'
			END 

			SELECT 
			ffl.[Requestbody],
			ffl.[Id],						
			ffl.MonthDate
			FROM FxFinanceLogs ffl
			inner join SETUP_BRANCH_MASTER sbm on sbm.Branch_ID=ffl.PropertyId
			WHERE 1=1
			AND (ffl.PropertyId = @Property OR @Property = -1)
			AND (ffl.Statuscode = 1)
			AND (CONVERT(DATE, ffl.MonthDate) BETWEEN CONVERT(DATE,@ToDate) AND CONVERT(DATE,@ToDate))
			AND (ffl.ParentId IS NULL)					
END