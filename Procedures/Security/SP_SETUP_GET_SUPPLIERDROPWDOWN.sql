IF OBJECTPROPERTY(object_id('SP_SETUP_GET_SUPPLIERDROPWDOWN'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_GET_SUPPLIERDROPWDOWN
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create Procedure to Supplier Dropdown Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       30-01-2018      ZA			  Created.
               
</ChangeLog>
*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_SETUP_GET_SUPPLIERDROPWDOWN]
	@Role_ID int
AS
BEGIN
			
			--DECLARE @UserList nvarchar(Max)
	
			--SELECT DISTINCT   @UserList = stuff((
			--								SELECT  ',' + u.User_ID
			--								FROM Security_Employee_Roles u
			--								WHERE 1=1
			--								 AND Role_ID = @Role_ID
			--								Order BY u.User_ID
			--								 for xml path('')
			--							   ),1,1,'')    
		 --   FROM Security_Employee_Roles
			--WHERE 1=1
			--AND Role_ID = @Role_ID

			SELECT 
			 (CASE WHEN SER.Role_ID IS NULL THEN 'False' Else 'True' End) 'Role',
			  SSM.User_ID,
			  SSM.Supplier_Name AS EMP_NAME,
			  '' AS Father_Name,
			  '' AS Designation			   
			FROM setup_supplier_master SSM
			LEFT OUTER JOIN Security_Employee_Roles SER ON SER.User_ID = SSM.User_ID
			WHERE IsActive = 1
			AND Supplier_Name = 'Supplier'
END
