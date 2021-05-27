IF OBJECTPROPERTY(OBJECT_ID('SP_GET_RECEIPT_WORKFLOW_FCODE_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_RECEIPT_WORKFLOW_FCODE_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Receipt Workflow Fcode Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        29-06-2018       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_RECEIPT_WORKFLOW_FCODE_DATA]

	@Branch_Id			bigint
,	@IsHOD				bit

AS
BEGIN
DECLARE @tState nvarchar(Max)

BEGIN TRY
		
		IF @IsHOD = 0
		
		BEGIN
			SELECT
			Employee_ID
			,	CAST(Employee_ID As Varchar) + ' '+'|'  + ' '+ First_Name + ' ' + Middle_Name + ' ' + Last_Name AS UserName
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER
			WHERE 1=1
			AND IsActive = 1
			AND Branch_Id = @Branch_Id
			AND User_ID IS NOT NULL
			ORDER BY First_Name

		END

		ELSE IF @IsHOD = 1

		BEGIN
			SELECT '' AS Employee_ID, '' AS UserName 
		END

		SELECT Branch_Type
		FROM SETUP_BRANCH_MASTER
		WHERE 1=1
		AND Branch_ID = @Branch_Id
END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1