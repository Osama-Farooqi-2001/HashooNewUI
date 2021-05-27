IF OBJECTPROPERTY(OBJECT_ID('SP_MONTHLY_CLOSING_INVENTORY_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_MONTHLY_CLOSING_INVENTORY_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Startup Data on Base of User ID.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        18-11-2020       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_MONTHLY_CLOSING_INVENTORY_STARTUP_DATA]

@UserName NVARCHAR(255)

AS
BEGIN
Declare @Branch_ID int

SELECT 
@Branch_ID = Branch_ID 

FROM SETUP_EMPLOYEE_PERSONAL_MASTER
WHERE User_ID = @UserName


SELECT
Branch_ID,
Branch_Name
FROM SETUP_BRANCH_MASTER
WHERE 1=1
AND IsActive = 1
ORDER BY Branch_Name

SELECT 
Branch_ID 

FROM SETUP_EMPLOYEE_PERSONAL_MASTER
WHERE User_ID = @UserName 

select swm.Warehouse_ID StoreID,Warehouse_Name StoreName
from setup_warehouse_master swm 
inner join SETUP_WAREHOUSE_DETAIL swd on swm.Warehouse_ID = swd.Warehouse_ID
where 1=1
and swm.Branch_Id=  @Branch_ID
Order by 2
END