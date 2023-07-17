IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_GET_EMAIL'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_GET_EMAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        19-04-2021       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_GET_EMAIL] 

		@Send_to			VARCHAR(30)
,		@Prepared_By		VARCHAR(30)
,		@Type				VARCHAR(3)
,		@Transaction_ID		VARCHAR(30)

AS
		
		DECLARE @Employee_ID INT = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1=1 AND User_ID = @Send_to)
		DECLARE @Is_Last_Approved BIT = (SELECT ISNULL(Is_Last_Approved,0) FROM BLANKET_PURCHASE_ORDER_MASTER WHERE Transaction_ID = @Transaction_ID)
		DECLARE @Branch_ID INT = (SELECT Branch_ID FROM BLANKET_PURCHASE_ORDER_MASTER WHERE Transaction_ID = @Transaction_ID)
		DECLARE @BPO_ID INT = (SELECT BPO_ID FROM BLANKET_PURCHASE_ORDER_MASTER WHERE Transaction_ID = @Transaction_ID)
		DECLARE @p_SecondaryEmail NVARCHAR(MAX) = (SELECT ISNULL(Secondary_Email,'') FROM BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS WHERE 1=1 AND BPO_ID = @BPO_ID)

		DECLARE @CompanyPrefix VARCHAR(3)
		,		@CompanyId	INT

		SELECT @CompanyPrefix = SUBSTRING(@Transaction_ID,0,4)

		IF @CompanyPrefix = 'PSL'
		BEGIN
			SET @CompanyId = 1
		END
		ELSE 
		BEGIN
			SET @CompanyId = 2
		END

		IF @Is_Last_Approved = 0
		
		BEGIN

			SELECT 
			EPM.Email
		,	User_ID 
		,	SBM.Branch_Name
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER EPM
			INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = EPM.Branch_Id
			LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = EPM.User_ID 
			WHERE 1=1
			AND Employee_ID = @Employee_ID
			AND MCU.CompanyID = @CompanyId

			SELECT
			SSM.Supplier_Name
			FROM BLANKET_PURCHASE_ORDER_MASTER BPOM
			INNER JOIN BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = BPOM.Supplier_ID AND SSM.BPO_ID = BPOM.BPO_ID
			WHERE 1=1
			AND BPOM.Transaction_ID = @Transaction_ID

		END

		ELSE

		BEGIN

			IF @Branch_ID = 1
			BEGIN

			SELECT 
			Email 
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER
			WHERE 1=1
			AND User_ID = @Prepared_By

			SELECT DISTINCT
			STRING_AGG(EPM.Email,';') AS CC
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER EPM
			INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ECM ON ECM.Employee_ID = EPM.Employee_ID
			LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = EPM.User_ID 
			WHERE 1=1
			AND ECM.Department_Id IN (1,7)
			AND MCU.CompanyID = @CompanyId
			AND EPM.Branch_Id IN (SELECT Property_ID FROM BLANKET_PURCHASE_ORDER_BRANCH_MAPPING BOM WHERE BPO_ID = @BPO_ID)
			AND EPM.IsActive = 1

			SELECT
			SSM.Supplier_Name,CASE WHEN SSM.Secondary_Email IS NULL OR SSM.Secondary_Email = '' THEN SSM.Email ELSE SSM.Email +';'+ ISNULL(SSM.Secondary_Email,'') END AS Email, '' AS CC, SBM.Branch_Name
			--SSM.Supplier_Name, SSM.Email, '' AS CC, SBM.Branch_Name
			FROM BLANKET_PURCHASE_ORDER_MASTER BPOM
			INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = BPOM.Branch_ID
			INNER JOIN BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = BPOM.Supplier_ID AND SSM.BPO_ID = BPOM.BPO_ID
			WHERE 1=1
			AND BPOM.Transaction_ID = @Transaction_ID

			END

			ELSE

			BEGIN

			SELECT 
			Email 
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER
			WHERE 1=1
			AND User_ID = @Prepared_By

			SELECT DISTINCT
			EPM2.Email AS Email
			FROM BLANKET_PURCHASE_ORDER_MASTER BPO
			INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.User_ID = BPO.Created_By
			INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ECM ON ECM.Employee_ID = EPM.Employee_ID
			INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER EPM2 ON EPM2.Employee_ID = ECM.Root_Employee_ID
			LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = EPM.User_ID 
			LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU2 ON MCU.UserName = EPM2.User_ID 
			WHERE 1=1
			AND ECM.Department_Id = 7
			AND MCU.CompanyID = @CompanyId
			AND MCU.CompanyID = @CompanyId
			AND EPM.Branch_Id = @Branch_ID
			AND EPM.IsActive = 1

			SELECT
			SSM.Supplier_Name,CASE WHEN SSM.Secondary_Email IS NULL OR SSM.Secondary_Email = '' THEN SSM.Email ELSE SSM.Email +';'+ ISNULL(SSM.Secondary_Email,'') END AS Email, '' AS CC, SBM.Branch_Name
			--SSM.Supplier_Name, SSM.Email, '' AS CC, SBM.Branch_Name
			FROM BLANKET_PURCHASE_ORDER_MASTER BPOM
			INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = BPOM.Branch_ID
			INNER JOIN BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = BPOM.Supplier_ID  AND SSM.BPO_ID = BPOM.BPO_ID
			WHERE 1=1
			AND BPOM.Transaction_ID = @Transaction_ID

			END

		END