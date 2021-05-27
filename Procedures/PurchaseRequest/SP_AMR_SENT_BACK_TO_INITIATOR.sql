IF OBJECTPROPERTY(OBJECT_ID('SP_AMR_SENT_BACK_TO_INITIATOR'), N'IsProcedure') = 1
DROP PROCEDURE SP_AMR_SENT_BACK_TO_INITIATOR
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Sent Back To Initiator and Sent Back To Procurement Department.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       08-03-2018       ZA			  Created.       
              
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_AMR_SENT_BACK_TO_INITIATOR]
(	

	@IsSentBack bit
,	@IsLastApproved bit
,	@User_ID varchar(100)
,	@AMRID int
,	@SentComments varchar(250)

)
AS	
 
 DECLARE	@PreparedBy VARCHAR(100)
 ,			@Employee_ID INT
 ,			@UserName VARCHAR(100)
BEGIN

			SELECT @PreparedBy = Prepared_By_ID FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER
			WHERE 1=1
			AND Administrative_Material_Requisition_ID = @AMRID

			SELECT @Employee_ID = Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER 
			WHERE 1=1
			AND User_ID = @PreparedBy

		IF (@IsLastApproved = 1 AND @IsSentBack = 1 AND (@PreparedBy <> @User_ID))
		BEGIN

			SELECT @UserName = First_Name + '' + CASE WHEN Middle_Name = '' OR Middle_Name IS NULL THEN ' ' ELSE + ' ' + Middle_Name + ' ' END + '' + Last_Name
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER
			WHERE 1=1
			AND Employee_ID = @Employee_ID

			INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR
			(
				User_ID
			,	Transaction_ID
			,	Form_ID
			,	ActivityType_ID
			,	Activity_Date
			,	Sent_To
			,	Send_Date
			,	Sent_Comments
			,	Reason_ID
			,	Sent_To_Type
			)

			VALUES
			(
				@User_ID
			,	@AMRID
			,	102
			,	24
			,	GETDATE()
			,	@Employee_ID
			,	GETDATE()
			,	@SentComments
			,	10
			,	'E'
			)

			SELECT @UserName AS UserLevel			

		END
	
		IF (@IsLastApproved = 1 AND @IsSentBack = 0 AND (@PreparedBy = @User_ID) )

		BEGIN
			
			SELECT @Employee_ID = Sent_To  
			FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR
			WHERE System_Activity_ID IN ( select MAX(System_Activity_ID)  from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR
			WHERE 1=1
			AND Transaction_ID = @AMRID
			AND Form_ID = 102
			AND  System_Activity_ID NOT IN (select MAX(System_Activity_ID) from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR WHERE Transaction_ID = @AMRID AND Form_ID = 102))
			
			SELECT @UserName = First_Name + '' + CASE WHEN Middle_Name = '' OR Middle_Name IS NULL THEN ' ' ELSE + ' ' + Middle_Name + ' ' END + '' + Last_Name
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER
			WHERE 1=1
			AND Employee_ID = @Employee_ID

			INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR
			(
				User_ID
			,	Transaction_ID
			,	Form_ID
			,	ActivityType_ID
			,	Activity_Date
			,	Sent_To
			,	Send_Date
			,	Sent_Comments
			,	Reason_ID
			,	Sent_To_Type
			)

			VALUES
			(
				@User_ID
			,	@AMRID
			,	102
			,	25
			,	GETDATE()
			,	@Employee_ID
			,	GETDATE()
			,	@SentComments
			,	12
			,	'E'
			)
			
			SELECT @UserName AS UserLevel						
		END

END