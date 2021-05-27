IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_PROPERTY_MASTER_GET_BY_USER_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_PROPERTY_MASTER_GET_BY_USER_ID
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Property Master Data on Based of User ID.

ZA = Zuhair Ali


<ChangeLog>

Change No:		Date:				Author:			Description:                          
_________		___________			_______			_____________________________________
  001			09-04-2020			ZA				Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SETUP_PROPERTY_MASTER_GET_BY_USER_ID]
(
@User_ID NVARCHAR(55)
)
AS
BEGIN

	SELECT 
	Branch_ID
,	Branch_Name
	FROM SETUP_BRANCH_MASTER
	WHERE 1=1
	AND IsActive = 1
	ORDER BY Branch_Name

	SELECT Branch_Id 
	FROM SETUP_EMPLOYEE_PERSONAL_MASTER
	WHERE User_ID = @User_ID

END