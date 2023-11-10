IF OBJECTPROPERTY(OBJECT_ID('SP_SUPPLIER_GET_EMAIL'), N'IsProcedure') = 1
DROP PROCEDURE SP_SUPPLIER_GET_EMAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Email Details

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       03-08-2022		  ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SUPPLIER_GET_EMAIL] 

	@Send_to				VARCHAR(50)
,	@Prepared_By			VARCHAR(50)
,	@OrderFor				BIGINT
,	@Branch_Id				INT
,	@Transaction_ID			VARCHAR(25)

AS
		DECLARE @p_CompanyId INT = (SELECT Company_ID FROM Supplier_Request_Master WHERE Transaction_Id = @Transaction_ID)
		DECLARE @p_SecondaryEmail NVARCHAR(MAX) = (SELECT ISNULL(Secondary_Email,'') FROM Supplier_Request_Master WHERE 1=1 AND Supplier_Request_Master_ID = @OrderFor)
		DECLARE @p_CCEmail NVARCHAR(70)

		IF @p_CompanyId = 1
		BEGIN
		 SELECT @p_CCEmail = Email FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1=1 AND User_ID = 'mansoor.alam'
		END

		ELSE IF @p_CompanyId = 2 
		BEGIN
		SELECT @p_CCEmail = Email FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1=1 AND User_ID = 'zeeshan.siddique'
		END

		SELECT 
		Email
	,	USER_ID 
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER 
		WHERE 1=1
		AND Employee_ID = @Send_to

		SELECT 
		Email + ';' + @p_CCEmail AS Email
	,	USER_ID 
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER 
		WHERE 1=1
		AND (User_ID = @Prepared_By OR Employee_ID = @Prepared_By)

		SELECT 
		Email + ';' + @p_SecondaryEmail AS Email
	,	USER_ID 
		FROM Supplier_Request_Master 
		WHERE 1=1
		AND Supplier_Request_Master_ID = @OrderFor