IF OBJECTPROPERTY(object_id('SP_ASSIGN_COMPANY_USER_MANUALLY'), N'IsProcedure') = 1
DROP PROCEDURE SP_ASSIGN_COMPANY_USER_MANUALLY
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
CREATE PROCEDURE [dbo].[SP_ASSIGN_COMPANY_USER_MANUALLY]
	(
		@CompanyID as int,
		@UserName as nvarchar(Max)
		
	)

AS
BEGIN --1
				declare @recordFound int=0
				set @recordFound=(select count(1) from [ErpMembership].dbo.MEMBERSHIP_COMPANIES_USER where UserName=@UserName and CompanyID=@CompanyID)
					if @recordFound=0
					begin
						INSERT INTO [ErpMembership].dbo.MEMBERSHIP_COMPANIES_USER 
						(UserName, CompanyID)
						VALUES 
						(@UserName, @CompanyID)
					end
END --1

