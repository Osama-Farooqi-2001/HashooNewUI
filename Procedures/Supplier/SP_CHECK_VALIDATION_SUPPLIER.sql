IF OBJECTPROPERTY(OBJECT_ID('SP_CHECK_VALIDATION_SUPPLIER'), N'IsProcedure') = 1
DROP PROCEDURE SP_CHECK_VALIDATION_SUPPLIER
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Check Validation of Insert & Update Supplier.

ZA = Zuhair Ali
AA = Azhar Ayoub

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       02-08-2022      ZA				Created.


1 = National Tax Number
2 = CNIC Number
                
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_CHECK_VALIDATION_SUPPLIER]
(
	@p_NTR_No					NVARCHAR(50)
,	@p_CNIC_No					NVARCHAR(50)
,	@p_Operation_Mode			NVARCHAR(10)
,	@p_Supplier_Id				INT

)
AS

DECLARE 
		@NTR_No			NVARCHAR(50)
,		@CNIC_No		NVARCHAR(50)

IF @p_Operation_Mode = 'Add'

	BEGIN

	SELECT @NTR_No = NTR_No FROM setup_supplier_master WHERE NTR_No = @p_NTR_No AND IsActive = 1
	SELECT @CNIC_No = CNIC_No FROM setup_supplier_master WHERE CNIC_No = @p_CNIC_No AND IsActive = 1


	IF @NTR_No > 0
	BEGIN

		SELECT 1 AS Result
		SELECT Supplier_Name FROM setup_supplier_master WHERE NTR_No = @NTR_No

	END
	ELSE 
	BEGIN
		SELECT 0 AS Result
	END

	IF @CNIC_No > 0
	BEGIN
		SELECT 2 AS Result
		SELECT Supplier_Name FROM setup_supplier_master WHERE CNIC_No = @CNIC_No
	END
	ELSE 
	BEGIN
		SELECT 0 AS Result
	END

END

IF @p_Operation_Mode = 'Edit'
BEGIN

	SELECT @NTR_No = NTR_No FROM setup_supplier_master WHERE NTR_No = @p_NTR_No AND IsActive = 1 AND Supplier_ID <> @p_Supplier_Id
	SELECT @CNIC_No = CNIC_No FROM setup_supplier_master WHERE CNIC_No = @p_CNIC_No AND IsActive = 1 AND Supplier_ID <> @p_Supplier_Id

	IF @NTR_No > 0
	BEGIN

		SELECT 1 AS Result
		SELECT Supplier_Name FROM setup_supplier_master WHERE NTR_No = @NTR_No

	END
	ELSE 
	BEGIN
		SELECT 0 AS Result
	END

	IF @CNIC_No > 0
	BEGIN
		SELECT 2 AS Result
		SELECT Supplier_Name FROM setup_supplier_master WHERE CNIC_No = @CNIC_No
	END
	ELSE 
	BEGIN
		SELECT 0 AS Result
	END
END