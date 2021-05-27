IF OBJECTPROPERTY(OBJECT_ID('SP_CHANGE_PO_ROUTING_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_CHANGE_PO_ROUTING_INSERT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Insert PO Routing Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-03-2018       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_CHANGE_PO_ROUTING_INSERT]
(
       @user_ID varchar(50) = NULL,
       @transaction_ID varchar(50) = NULL,
       @Sent_to varchar(50) = NULL,
       @Reason_ID bigint = NULL,
       @Sent_Comments text = NULL
)
AS
DECLARE @ActivePRID as bigint = (select Purchase_Order_ID from PURCHASE_ORDER_MASTER where Transaction_ID = @transaction_ID and Status_ID = 1)
IF EXISTS(select Purchase_Order_ID from PURCHASE_ORDER_MASTER where Transaction_ID = @transaction_ID and Status_ID = 1)
BEGIN
       IF EXISTS(select SEPM.USER_ID from SETUP_EMPLOYEE_PERSONAL_MASTER as SEPM where SEPM.Employee_ID = @Sent_to and SEPM.IsActive = 1)
                     BEGIN
                           INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO
                           (
                                  user_ID,
                                  transaction_ID,
                                  form_ID,
                                  ActivityType_ID,
                                  Activity_date,
                                  Sent_to,
                                  Send_date,
                                  Sent_Comments,
                                  Reason_ID
                           )
                           VALUES
                           (
                                  @user_ID,
                                  @ActivePRID,
                                  82,
                                  16,
                                  GETDATE(),
                                  @Sent_to,
                                  GETDATE(),
                                  'Re-routing: ' + CONVERT(VARCHAR(MAX),@Sent_Comments),
                                  @Reason_ID
                           )
						   SELECT @ActivePRID
						   
                     END
       ELSE
                     BEGIN
                           RAISERROR('The Route To User ID is invalid or inactive.',16,1)
                     END
END
ELSE
BEGIN
              RAISERROR('The PO ID is invalid or inactive.',16,1)
END

