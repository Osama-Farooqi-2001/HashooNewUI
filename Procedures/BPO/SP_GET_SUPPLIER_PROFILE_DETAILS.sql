IF OBJECTPROPERTY(OBJECT_ID('SP_GET_SUPPLIER_PROFILE_DETAILS'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SUPPLIER_PROFILE_DETAILS
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       07-04-2021       ZA			  Created.
              
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_SUPPLIER_PROFILE_DETAILS]
(
	@Supplier_ID			INT
) 
  
AS 

DECLARE @ContactPerson	NVARCHAR(200)
,		@ContactNumber	NVARCHAR(50)
,		@Email			NVARCHAR(50)

			SELECT @ContactPerson = 'Contact Person: ' + Contact_Person
			FROM setup_supplier_master
			WHERE 1=1
			AND Supplier_ID = @Supplier_ID
			AND IsSupplierApproved = 1

			SELECT @ContactNumber = 'Contact Number: ' + Mobile_No
			FROM setup_supplier_master
			WHERE 1=1
			AND Supplier_ID = @Supplier_ID
			AND IsSupplierApproved = 1

			SELECT @Email = 'Email: ' + Email
			FROM setup_supplier_master
			WHERE 1=1
			AND Supplier_ID = @Supplier_ID
			AND IsSupplierApproved = 1

			SELECT @ContactPerson AS Contact_Person

			SELECT @ContactNumber AS Contact_Number

			SELECT @Email AS Email

			SELECT 
			TOP 1 (SMM.Supplier_ID)
			FROM setup_supplier_master SMM
			INNER JOIN SUPPLIER_DISTRIBUTOR_MAPPING SDM ON SDM.Supplier_ID = SMM.Supplier_ID
			WHERE 1=1
			AND SMM.Supplier_ID = @Supplier_ID
			AND IsSupplierApproved = 1
