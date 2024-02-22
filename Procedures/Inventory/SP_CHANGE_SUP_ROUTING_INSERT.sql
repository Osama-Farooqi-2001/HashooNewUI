IF OBJECTPROPERTY(OBJECT_ID('SP_CHANGE_SUP_ROUTING_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_CHANGE_SUP_ROUTING_INSERT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Insert PA Routing Data.

HA = Hussain ALi


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-12-2023       HA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_CHANGE_SUP_ROUTING_INSERT]
(
       @user_ID varchar(50) = NULL,
       @transaction_ID varchar(50) = NULL,
       @Sent_to varchar(50) = NULL,
       @Reason_ID bigint = NULL,
       @Sent_Comments text = NULL
)
AS
DECLARE @ActiveSUPID as bigint = (select Supplier_Request_Master_ID from Supplier_Request_Master where Transaction_ID = @transaction_ID and IsActive = 1)
IF EXISTS(select Supplier_Request_Master_ID from Supplier_Request_Master where Transaction_ID = @transaction_ID and IsActive = 1)
BEGIN
       IF EXISTS(select SEPM.USER_ID from SETUP_EMPLOYEE_PERSONAL_MASTER as SEPM where SEPM.Employee_ID = @Sent_to and SEPM.IsActive = 1)
                     BEGIN
                           insert into PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST
                           (
                                  user_ID,
                                  transaction_ID,
                                  form_ID,
                                  ActivityType_ID,
                                  Activity_date,
                                  Sent_to,
                                  Send_date,
                                  Sent_Comments,
                                  Reason_ID,
								  Sent_To_Type
                           )
                           values
                           (
                                  @user_ID,
                                  @ActiveSUPID,
                                  25,
                                  16,
                                  GETDATE(),
                                  @Sent_to,
                                  GETDATE(),
                                  'Re-routing: ' + convert(varchar(max),@Sent_Comments),
                                  @Reason_ID,
								  'E'
                           )
						   SELECT @ActiveSUPID
						   
                     END
       ELSE
                     BEGIN
                           RAISERROR('The Route To User ID is invalid or inactive.',16,1)
                     END
END
ELSE
BEGIN
              RAISERROR('The SUP ID is invalid or inactive.',16,1)
END

