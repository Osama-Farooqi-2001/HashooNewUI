IF OBJECTPROPERTY(object_id('SP_SETUP_SUPPLIER_MASTER_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE [SP_SETUP_SUPPLIER_MASTER_GET_DATA]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Supplier.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       30-03-2018      ZA			  Created.                  

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_SETUP_SUPPLIER_MASTER_GET_DATA] 
	@UserType			varchar(2)
,	@Company_ID			int
AS
    DECLARE @UserList nvarchar(Max)
	
		SELECT DISTINCT   @UserList = stuff((
											SELECT  ',' + u.UserName
											FROM [ERPMembership].dbo.MEMBERSHIP_COMPANIES_USER u
											INNER JOIN [ERPMembership].dbo.aspnet_CustomProfile CP ON u.UserName = CP.UserName
											WHERE 1=1
											AND CP.User_Type = 'S'
											Order BY u.UserName
											for xml path('')
										   ),1,1,'')    

	    FROM [ERPMembership].dbo.MEMBERSHIP_COMPANIES_USER u
		INNER JOIN [ERPMembership].dbo.aspnet_CustomProfile CP ON u.UserName = CP.UserName
		WHERE 1=1
		AND CP.User_Type = 'S'
		AND u.CompanyID = @Company_ID
		
	  IF @UserType = 'S' 
	    BEGIN

		SELECT 
			  CASE WHEN mcu.UserName IS NOT NULL THEN 'True' ELSE 'False' END AS Status,
			  SSM.User_ID,
			  SSM.Supplier_Name AS EMP_NAME,
			  SSM.Address1 AS Address1,
			  CM.City_Name AS City_Name,
			  BNM.Business_Nature_Name,
			  @UserList as UserList
			FROM [ERPMembership].[dbo].aspnet_CustomProfile CP
			LEFT OUTER JOIN setup_supplier_master SSM ON CP.UserName = SSM.User_ID AND CP.User_Type = 'S'
			LEFT OUTER JOIN [ERPMembership].[dbo].MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SSM.User_ID AND MCU.CompanyID = @Company_ID
			LEFT OUTER JOIN Security_Employee_Roles SER ON SER.User_ID = SSM.User_ID 
			LEFT JOIN SETUP_CITY_MASTER CM ON SSM.City_ID = CM.City_ID
			LEFT JOIN SETUP_BUSINESS_NATURE_MASTER BNM ON SSM.Business_Nature_ID = BNM.Business_Nature_ID
			WHERE SSM.IsActive = 1
			ORDER By 2

		END
