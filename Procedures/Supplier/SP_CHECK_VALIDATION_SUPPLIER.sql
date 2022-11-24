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
,	@p_Supplier_Request_Master_ID				INT
,	@p_Primary_Email			NVARCHAR(50)

)
AS

DECLARE 
		@NTR_No			NVARCHAR(50)
,		@CNIC_No		NVARCHAR(50)
,		@Email  		NVARCHAR(50)
,		@Result  		INT
,		@Supplier  		NVARCHAR(100)

set @Result=0

IF @p_Operation_Mode = 'Add'

	BEGIN

	SELECT @NTR_No = count(NTR_No) FROM Supplier_Request_Master WHERE NTR_No = @p_NTR_No AND IsActive = 1
	SELECT @CNIC_No = count(CNIC_No) FROM Supplier_Request_Master WHERE CNIC_No = @p_CNIC_No AND IsActive = 1
	SELECT @Email = count(Email) FROM Supplier_Request_Master WHERE Email = @p_Primary_Email AND IsActive = 1


	IF @NTR_No > 0
	BEGIN

		set @Result=1
		set @Supplier=(select top 1 Supplier_Name FROM Supplier_Request_Master WHERE NTR_No = @p_NTR_No AND IsActive = 1)

	END


	IF @CNIC_No > 0 and @Result=0
	BEGIN
		set @Result=2
		set @Supplier=(SELECT top 1 Supplier_Name FROM Supplier_Request_Master WHERE CNIC_No = @p_CNIC_No AND IsActive = 1)
	END


	IF @Email > 0 and @Result=0
	BEGIN
		set @Result=3
		set @Supplier=(SELECT top 1 Supplier_Name FROM Supplier_Request_Master WHERE Email = @p_Primary_Email AND IsActive = 1)
	END


END

IF @p_Operation_Mode = 'Edit'
BEGIN

	SELECT @NTR_No = count(NTR_No) FROM Supplier_Request_Master WHERE NTR_No = @p_NTR_No AND IsActive = 1 AND Supplier_Request_Master_ID <> @p_Supplier_Request_Master_ID
	SELECT @CNIC_No = count(CNIC_No) FROM Supplier_Request_Master WHERE CNIC_No = @p_CNIC_No AND IsActive = 1 AND Supplier_Request_Master_ID <> @p_Supplier_Request_Master_ID
	SELECT @Email = count(Email) FROM Supplier_Request_Master WHERE Email = @p_Primary_Email AND IsActive = 1 AND Supplier_Request_Master_ID <> @p_Supplier_Request_Master_ID

	IF @NTR_No > 0
	BEGIN

		set @Result=1
		set @Supplier=(SELECT top 1 Supplier_Name FROM Supplier_Request_Master WHERE NTR_No = @p_NTR_No AND IsActive = 1 AND Supplier_Request_Master_ID <> @p_Supplier_Request_Master_ID)

	END


	IF @CNIC_No > 0 and @Result=0
	BEGIN
		set @Result=2
		set @Supplier=(SELECT top 1 Supplier_Name FROM Supplier_Request_Master WHERE CNIC_No = @p_CNIC_No AND IsActive = 1 AND Supplier_Request_Master_ID <> @p_Supplier_Request_Master_ID)
	END


	IF @Email > 0 and @Result=0
	BEGIN
		set @Result=3
		set @Supplier=(SELECT top 1 Supplier_Name FROM Supplier_Request_Master WHERE Email = @p_Primary_Email AND IsActive = 1 AND Supplier_Request_Master_ID <> @p_Supplier_Request_Master_ID)
	END

END

select @Result as Result
select @Supplier as Supplier_Name