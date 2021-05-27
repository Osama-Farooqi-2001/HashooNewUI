IF OBJECTPROPERTY(OBJECT_ID('SETUP_CONSUMPTION_JV_UNPOSTING_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SETUP_CONSUMPTION_JV_UNPOSTING_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- FOR UNPOSTING JVS.
ZA = ZUHAIR ALI
AA = AZHAR AYOUB

<ChangeLog>
Change No:		 Date:          Author:			Description:                          
_________		___________    _______			_____________________________________
  001			13-02-2020       ZA				Created.
</ChangeLog>
*******************************************************************************
*/
Create  PROCEDURE [dbo].[SETUP_CONSUMPTION_JV_UNPOSTING_DATA] 
(
	@Transaction_ID AS Nvarchar(max),
	@Employee_ID	AS int
)
AS
BEGIN

				DECLARE @Trunsaction_ID Table
				(
						 iSNo               int IDENTITY(1,1)
					,    iTrunsaction_ID    Nvarchar(250)
					 
				)

				INSERT INTO @Trunsaction_ID
                    (
						iTrunsaction_ID						 
                    )
                SELECT string
                FROM Value_Split(@Transaction_ID, ',')
                WHERE LEN (STRING) > 0
                OPTION (MAXRECURSION 0)    

				UPDATE ISSUE_MASTER
				SET		Is_IDs_Posted = 0
				,		IDs_Posted_By = @Employee_ID
				,		IDs_Posted_Date = Getdate()
				WHERE 1=1
				AND Transaction_ID IN (SELECT iTrunsaction_ID FROM @Trunsaction_ID)
				and (IDs_Posted_By is not null and IDs_Posted_By <> 0)

				UPDATE RECEIPT_MASTER
				SET		Is_IDs_Posted = 0
				,		IDs_Posted_By = @Employee_ID
				,		IDs_Posted_Date = Getdate()
				WHERE 1=1
				AND Transaction_ID IN (SELECT iTrunsaction_ID FROM @Trunsaction_ID)
				and (IDs_Posted_By is not null and IDs_Posted_By <> 0)

END