IF OBJECTPROPERTY(OBJECT_ID('SP_GATE_PASS_UPDATE_MARK_APPROVALS_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GATE_PASS_UPDATE_MARK_APPROVALS_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to.

AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       18-07-2018       ZA			  Created.      
   002		 24-05-2023		  ZA			  Attachment.

</ChangeLog>

*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_GATE_PASS_UPDATE_MARK_APPROVALS_DATA] 
(
	@TransactionID			bigint			,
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
	@Approval10Date			datetime = NULL	,
	@User_ID				varchar(60)		,
	@Last_Approval			bit				,
	@IsItemCheckOut			BIT				,
	@ItemOutValue			NVARCHAR(10)
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @tState NVARCHAR(Max)

		BEGIN TRY
		 BEGIN
		   BEGIN TRANSACTION
			  BEGIN 

					IF @IsItemCheckOut = 0
					BEGIN

					UPDATE Gatepass_Master
					SET 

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
					Approval10_Date = @Approval10Date,
					Modified_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID),
					Modified_Date = GETDATE(),
					Last_Approved = @Last_Approval

					WHERE 1=1
					AND Gatepass_ID = @TransactionID
					END

					IF @IsItemCheckOut = 1 AND @ItemOutValue = '1'
					BEGIN
						UPDATE Gatepass_Master
						SET 

						Approval1_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval1), 
						Approval1_Date = @Approval1Date,

						Modified_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID),
						Modified_Date = GETDATE(),
						IsCheckedOut = @IsItemCheckOut,
						Last_Approved = @Last_Approval
						WHERE 1=1
						AND Gatepass_ID = @TransactionID
					END

					IF @IsItemCheckOut = 1 AND @ItemOutValue = '2'
					BEGIN
						UPDATE Gatepass_Master
						SET 

						Approval1_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval1), 
						Approval1_Date = @Approval1Date,

						Modified_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID),
						Modified_Date = GETDATE(),
						IsCheckedOut = @IsItemCheckOut,
						Last_Approved = @Last_Approval
						WHERE 1=1
						AND Gatepass_ID = @TransactionID
					END

					IF @IsItemCheckOut = 1 AND @ItemOutValue = '3'
					BEGIN
						UPDATE Gatepass_Master
						SET 

						Approval1_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval1), 
						Approval1_Date = @Approval1Date,
						Approval2_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval2),
						Approval2_Date = @Approval2Date,

						Modified_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID),
						Modified_Date = GETDATE(),
						IsCheckedOut = @IsItemCheckOut,
						Last_Approved = @Last_Approval
						WHERE 1=1
						AND Gatepass_ID = @TransactionID
					END

					IF @IsItemCheckOut = 1 AND @ItemOutValue = '4'
					BEGIN
						UPDATE Gatepass_Master
						SET 

						Approval1_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval1), 
						Approval1_Date = @Approval1Date,
						Approval2_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval2),
						Approval2_Date = @Approval2Date,
						Approval3_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval3),
						Approval3_Date = @Approval3Date,

						Modified_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID),
						Modified_Date = GETDATE(),
						IsCheckedOut = @IsItemCheckOut,
						Last_Approved = @Last_Approval
						WHERE 1=1
						AND Gatepass_ID = @TransactionID
					END

					IF @IsItemCheckOut = 1 AND @ItemOutValue = '5'
					BEGIN
						UPDATE Gatepass_Master
						SET 

						Approval1_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval1), 
						Approval1_Date = @Approval1Date,
						Approval2_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval2),
						Approval2_Date = @Approval2Date,
						Approval3_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval3),
						Approval3_Date = @Approval3Date,
						Approval4_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Approval4),
						Approval4_Date = @Approval4Date,

						Modified_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID),
						Modified_Date = GETDATE(),
						IsCheckedOut = @IsItemCheckOut,
						Last_Approved = @Last_Approval
						WHERE 1=1
						AND Gatepass_ID = @TransactionID
					END

					IF @IsItemCheckOut = 1 AND @ItemOutValue = '6'
					BEGIN
						UPDATE Gatepass_Master
						SET 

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

						Modified_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID),
						Modified_Date = GETDATE(),
						IsCheckedOut = @IsItemCheckOut,
						Last_Approved = @Last_Approval
						WHERE 1=1
						AND Gatepass_ID = @TransactionID
					END

					IF @IsItemCheckOut = 1 AND @ItemOutValue = '7'
					BEGIN
						UPDATE Gatepass_Master
						SET 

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

						Modified_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID),
						Modified_Date = GETDATE(),
						IsCheckedOut = @IsItemCheckOut,
						Last_Approved = @Last_Approval
						WHERE 1=1
						AND Gatepass_ID = @TransactionID
					END

					IF @IsItemCheckOut = 1 AND @ItemOutValue = '8'
					BEGIN
						UPDATE Gatepass_Master
						SET 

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

						Modified_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID),
						Modified_Date = GETDATE(),
						IsCheckedOut = @IsItemCheckOut,
						Last_Approved = @Last_Approval
						WHERE 1=1
						AND Gatepass_ID = @TransactionID
					END

					IF @IsItemCheckOut = 1 AND @ItemOutValue = '9'
					BEGIN
						UPDATE Gatepass_Master
						SET 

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

						Modified_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID),
						Modified_Date = GETDATE(),
						IsCheckedOut = @IsItemCheckOut,
						Last_Approved = @Last_Approval
						WHERE 1=1
						AND Gatepass_ID = @TransactionID
					END

					IF @IsItemCheckOut = 1 AND @ItemOutValue = '10'
					BEGIN
						UPDATE Gatepass_Master
						SET 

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

						Modified_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID),
						Modified_Date = GETDATE(),
						IsCheckedOut = @IsItemCheckOut,
						Last_Approved = @Last_Approval
						WHERE 1=1
						AND Gatepass_ID = @TransactionID
					END

			  END
			COMMIT TRANSACTION
			END
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
END CATCH
END --1