IF OBJECTPROPERTY(OBJECT_ID('SP_SYSTEM_EMAIL_BPO_ROUTING_LOGS_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_SYSTEM_EMAIL_BPO_ROUTING_LOGS_INSERT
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
  001        17-04-2021       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SYSTEM_EMAIL_BPO_ROUTING_LOGS_INSERT] 
	@Form_ID BIGINT,
	@Transaction_ID varchar(50),
	@Sent_By_ID bigint,
	@Sent_By_Email varchar(max),
	@Sent_By_Type VARCHAR(1),
	@Sent_To_Type VARCHAR(1),
	@Comments varchar(250) = NULL
AS
BEGIN


	insert into SYSTEM_EMAIL_ROUTING_LOGS
	(
		form_ID,
		Transaction_ID,
		Sent_By_ID,
		Sent_To_ID,
		Sent_Date,
		Sent_By_Type,
		Sent_To_Type,
		Comments
	)
	values
	(
		@Form_ID,
		@Transaction_ID,
		@Sent_By_ID,
		(
			case @Sent_To_Type 
			when 'E' then  (select Employee_ID from SETUP_EMPLOYEE_PERSONAL_MASTER where Email =  Rtrim(ltrim(@Sent_By_Email)))
			when 'S' then  (select Supplier_ID from BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS where Email =  Rtrim(ltrim(@Sent_By_Email)))	  
			end
		),
		getdate(),
		@Sent_By_Type,
		@Sent_To_Type,
		@Comments
	)


	
END
