IF OBJECTPROPERTY(OBJECT_ID('SP_UPDATE_GATE_PASS_IS_CLOSED_RETURNABLE'), N'IsProcedure') = 1
DROP PROCEDURE SP_UPDATE_GATE_PASS_IS_CLOSED_RETURNABLE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Gate Pass Data.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       09-08-2023       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_UPDATE_GATE_PASS_IS_CLOSED_RETURNABLE] 
(
	@Gatepass_ID			bigint,
	@Closed_By_ID			varchar(20)		,
	@Approval1				varchar(60)		,
	@Approval1Date			datetime = NULL	,
	@Approval2				varchar(60)		,
	@Approval2Date			datetime = NULL	,
	@Approval3				varchar(60)		,
	@Approval3Date			datetime = NULL	,
	@Approval4				varchar(60)		,
	@Approval4Date			datetime = NULL	,
	@Approval5				varchar(60)		,
	@Approval5Date			datetime = NULL	,
	@Approval6				varchar(60)		,
	@Approval6Date			datetime = NULL	,
	@Approval7				varchar(60)		,
	@Approval7Date			datetime = NULL	,
	@Approval8				varchar(60)		,
	@Approval8Date			datetime = NULL	,
	@Approval9				varchar(60)		,
	@Approval9Date			datetime = NULL	,
	@Approval10				varchar(60)		,
	@Approval10Date			datetime = NULL	

)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @tState NVARCHAR(Max)

		BEGIN TRY
		 BEGIN
		   BEGIN TRANSACTION
			  BEGIN 
			  
				UPDATE Gatepass_Master
				SET 
					Is_Closed = 1,
					Closed_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Closed_By_ID), 
					Closed_Date = GETDATE(),
					Modified_Date = GETDATE(),
					Modified_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Closed_By_ID),
					Approval1_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval1), 
					Approval1_Date = @Approval1Date,
					Approval2_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval2),
					Approval2_Date = @Approval2Date,
					Approval3_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval3),
					Approval3_Date = @Approval3Date,
					Approval4_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval4),
					Approval4_Date = @Approval4Date,
					Approval5_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval5),
					Approval5_Date = @Approval5Date,
					Approval6_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval6),
					Approval6_Date = @Approval6Date,
					Approval7_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval7),
					Approval7_Date = @Approval7Date,
					Approval8_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval8),
					Approval8_Date = @Approval8Date,
					Approval9_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval9),
					Approval9_Date = @Approval9Date,
					Approval10_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval10),
					Approval10_Date = @Approval10Date

					WHERE 1=1
					AND Gatepass_ID = @Gatepass_ID	
			  END
			
			COMMIT TRANSACTION
			END
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
END CATCH
END --1