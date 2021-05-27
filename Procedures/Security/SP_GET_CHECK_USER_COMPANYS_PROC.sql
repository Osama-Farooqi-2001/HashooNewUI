IF OBJECTPROPERTY(object_id('SP_GET_CHECK_USER_COMPANYS'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_CHECK_USER_COMPANYS
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_GET_CHECK_USER_COMPANYS]
( 
 	@UserName nvarchar(100)
	,@Company_ID int
 
)
As
   BEGIN
     SELECT mcu.CompanyID,CompanyName
	 FROM ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER mcu
	 INNER JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES  mc ON mcu.CompanyID = mc.CompanyID
	 WHERE 1=1
	 and UserName = @UserName


     SELECT mcu.CompanyID,CASE WHEN CompanyName = 'Pakistan Services Limited' THEN 'PSL' Else 'HHL'  END as CompanyName
	 FROM ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER mcu
	 INNER JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES  mc ON mcu.CompanyID = mc.CompanyID
	 WHERE 1=1
	 and UserName = @UserName
	 AND mcu.CompanyID <> @Company_ID
   END