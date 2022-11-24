IF OBJECTPROPERTY(OBJECT_ID('SP_SUPPLIER_UPDATE_COMPANY_ROLE_ASSIGNMENT'), N'IsProcedure') = 1
DROP PROCEDURE SP_SUPPLIER_UPDATE_COMPANY_ROLE_ASSIGNMENT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Insert Companies & Role Rights.

ZA = Zuhair Ali
AA = Azhar Ayoub

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       07-08-2022       ZA			  Created.   
                  
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SUPPLIER_UPDATE_COMPANY_ROLE_ASSIGNMENT]
(		
		@p_Supplier_Request_Master_ID					INT
,		@p_CompanyIDs					NVARCHAR(250)
,		@p_User_ID						NVARCHAR(60)

)

AS

BEGIN --1
		DECLARE @PrepraredBy NVARCHAR(60) = (SELECT Make_ID FROM Supplier_Request_Master WHERE Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID)

	    DECLARE @CompanyList Table
		(
					iSNo               int IDENTITY(1,1)
			,    iCompanyName       Nvarchar(250)
		)

		BEGIN

		INSERT INTO @CompanyList
        (
			iCompanyName
        )
        SELECT string 
        FROM Value_Split(@p_CompanyIDs, ',')
        WHERE LEN (STRING) > 0
        OPTION (MAXRECURSION 0)    

		END

		BEGIN

		INSERT INTO [ERPMembership].dbo.MEMBERSHIP_COMPANIES_USER 
		(       
				CompanyID
			,	UserName
		)
		SELECT 
		mc.CompanyID
	,	@p_User_ID
		FROM @CompanyList cl
		INNER JOIN [ERPMembership].dbo.MEMBERSHIP_COMPANIES mc ON cl.iCompanyName = mc.CompanyName
			
		UPDATE ERPMembership.dbo.aspnet_Membership SET 
		Is_Pass_Reset = 1
		WHERE UserId = (
						  SELECT UserId FROM ERPMembership.dbo.aspnet_CustomProfile
						  WHERE UserName = @p_User_ID
						)
		END

		BEGIN
			
			INSERT INTO [PSL].dbo.SECURITY_EMPLOYEE_ROLES
			(
					User_ID
				,	Role_ID
				,	Created_by_ID
				,	Created_Date
			)
			
			VALUES
			(
					@p_User_ID
				,	20
				,	@PrepraredBy
				,	GETDATE()
			)

			INSERT INTO [HHL].dbo.SECURITY_EMPLOYEE_ROLES
			(
					User_ID
				,	Role_ID
				,	Created_by_ID
				,	Created_Date
			)
			
			VALUES
			(
					@p_User_ID
				,	20
				,	@PrepraredBy
				,	GETDATE()
			)

		END

END --1
