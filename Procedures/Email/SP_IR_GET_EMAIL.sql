/****** Object:  StoredProcedure [dbo].[SP_AMR_GET_EMAIL]    Script Date: 4/5/2018 3:18:06 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--  exec SP_AMR_MASTER_STARTUP_DATA 'g'
Alter PROCEDURE [dbo].[SP_IR_GET_EMAIL] 
@Send_to as varchar(20),
@Prepared_By as varchar(20),
@OrderFor as bigint
,@Required_For_Approval Nvarchar(100)
	,@Required_for_ID int
AS

DECLARE @email nvarchar(100)
,		@Branch_ID INT = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Prepared_By)

IF @Required_For_Approval =  'Required_For_Hod' 
BEGIN
	   SELECT @email= sepm.Email
	   FROM SETUP_DEPARTMENT_MASTER sdm
	   INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER secm on secm.Department_Id=  sdm.Department_Id
	   INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm on sepm.Employee_ID=  secm.Employee_ID
	   WHERE 1=1
	   AND sdm.Department_ID = @Required_for_ID
	   AND sepm.Branch_Id = @Branch_ID
	   AND sepm.Is_HOD=  1

	    SELECT Email,USER_ID from SETUP_EMPLOYEE_PERSONAL_MASTER where Employee_ID = @Send_to-- '" & Me.txtSendTo.Text & "'; 
		--select Email + ';' + ISNULL(@email,'') as Email,USER_ID from SETUP_EMPLOYEE_PERSONAL_MASTER where Employee_ID =  @Prepared_By --'" & Me.ddlPreparedBy.SelectedValue & "'; 
		SELECT ISNULL(@email,'') as Email
		SELECT Email,USER_ID from SETUP_EMPLOYEE_PERSONAL_MASTER where Employee_ID =@OrderFor -- '" & Me.ddlOrderFor.SelectedValue & "'
		SELECT Email,USER_ID from setup_supplier_master where supplier_id =@OrderFor -- '" & Me.ddlOrderFor.SelectedValue & "'
END

ELSE

BEGIN

		SELECT Email,USER_ID from SETUP_EMPLOYEE_PERSONAL_MASTER where Employee_ID = @Send_to-- '" & Me.txtSendTo.Text & "'; 
		SELECT Email,USER_ID from SETUP_EMPLOYEE_PERSONAL_MASTER where Employee_ID =  @Prepared_By --'" & Me.ddlPreparedBy.SelectedValue & "'; 
		SELECT Email,USER_ID from SETUP_EMPLOYEE_PERSONAL_MASTER where Employee_ID =@OrderFor -- '" & Me.ddlOrderFor.SelectedValue & "'
		SELECT Email,USER_ID from setup_supplier_master where supplier_id =@OrderFor -- '" & Me.ddlOrderFor.SelectedValue & "'

END  