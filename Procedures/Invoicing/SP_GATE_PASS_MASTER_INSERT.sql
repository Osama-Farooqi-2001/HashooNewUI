IF OBJECTPROPERTY(OBJECT_ID('SP_GATE_PASS_MASTER_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_GATE_PASS_MASTER_INSERT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Pass Master Insert.
AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       17-07-2018       ZA			  Created.                  
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_GATE_PASS_MASTER_INSERT] 
	(
		@Property_ID					BIGINT,
		@Department_ID					BIGINT,
		@Gatepass_Date					DATETIME,
		@Is_Returnable					BIT,
		@Issue_Type						VARCHAR(2),
		@Issue_To_ID					BIGINT,
		@Company_ID						BIGINT,
		@Reason_ID						BIGINT,
		@Created_ID						BIGINT,
		@ActualReturnDate               DATETIME = NULL,
		@ExpectedReturndate             DATETIME = NULL,
		@Gatepass_Instructions			nvarchar(1000),
		@TotalAmount					NVARCHAR(10),
		@RequestForDepartmentId			NVARCHAR(20),
		@Gatepass_Source_Detail			GATEPASS_SOURCE_DETAIL		READONLY,
		@Gatepass_Item_Detail			GATE_PASS_DETAIL			READONLY,
		@AttachmentDetail				GATEPASS_ATTACHMENT_DETAIL	READONLY
	)

	AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @IdentityID int
			,       @tState Nvarchar(Max)
			,       @TransactionID as varchar(20)
			,       @FiscalYear as varchar(10)
			,		@Prefix as varchar(5) 
			,		@Attachment NVARCHAR(MAX)

		BEGIN TRY
		 BEGIN
		   BEGIN Transaction

				SELECT  @FiscalYear=RIGHT(YEAR(MAX(Start_Date)), 2) + RIGHT(YEAR(MAX(End_Date)), 2) 
				FROM SETUP_FINANCIAL_YEAR_MASTER

				SELECT @Attachment = Attachment
				FROM @AttachmentDetail 
				 
				 SELECT @Prefix = Prefix FROM [ERPMembership].[dbo].[MEMBERSHIP_COMPANIES]
				 WHERE 1=1
				 AND CompanyID = (SELECT Company_ID FROM SETUP_BRANCH_MASTER
								 WHERE 1=1
								 AND Branch_ID = @Property_ID)
				
				SELECT @TransactionID = (@Prefix+'GP'+@FiscalYear+SUBSTRING(CONVERT(VARCHAR,10000001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,11,12)) END)),3,10)) 
				FROM Gatepass_Master WHERE SUBSTRING(Transaction_ID, 6 ,4) =@FiscalYear
				
				if(@ExpectedReturndate='1800-01-01')
				begin
					set @ExpectedReturndate =null
				end
					if(@ActualReturnDate='1800-01-01')
				begin
					set @ActualReturnDate =null
				end
			 BEGIN
				INSERT INTO [Gatepass_Master]
					 (
						[Transaction_ID],
						[Gatepass_Date],
						[Department_ID],
						[Property_ID],
						[Gatepass_Reason_ID],
						[Is_Returnable],
						[Issue_Type],
						[Issue_To_ID],
						[Company_ID],
						[Is_Active],
						[Created_By_ID],
						[Created_Date],
						Actual_Return_Date,
						Expected_Return_Date,
						Gatepass_Instructions,
						TotalAmount,
						RequestForDepartment,
						IsCheckedOut
					)
				  VALUES
						 (
							@TransactionID,
							@Gatepass_Date,
							@Department_ID,
							@Property_ID,
							@Reason_ID,
							@Is_Returnable,
							@Issue_Type,
							@Issue_To_ID,
							@Company_ID,
							1,
							@Created_ID,
							GETDATE(),
							@ActualReturnDate,
							@ExpectedReturndate,
							@Gatepass_Instructions,
							@TotalAmount,
							@RequestForDepartmentId,
							0
						 )
			      END

				  SET @IdentityID = @@IDENTITY
				  

			  BEGIN
				   INSERT INTO Gatepass_Source_Detail
				   (
				    [Gatepass_ID],
					[Issue_ID]
				   )
				   SELECT DISTINCT
				    @IdentityID
				   ,Issue_Name
				   FROM @Gatepass_Source_Detail
				   where Issue_ID is not null
			  END
				  
              BEGIN
			  INSERT INTO [Gatepass_Item_Detail]
					(
							[Gatepass_ID],
							[Item_ID],
							[Description],
							[Serial_No],
							[Quantity],
							[IssueQuantity],
							[Pre_Receive_Quantity],
							[ReceivedQuantity],
							[IS_IN],
							[IN_ID]
					)

			  SELECT @IdentityID
			  ,      Item_ID
			  ,      Description
			  ,      Serial_No
			  ,      Quantity
			  ,		 IssueQuantity
			  ,		 0.00
			  ,		 CASE WHEN @Is_Returnable = 1 THEN ReceivedQuantity ELSE 0.00 END
			  ,		 IS_IN
			  ,		 IN_ID
			  FROM @Gatepass_Item_Detail
					
			  END

			  BEGIN
				   IF @Attachment IS NOT NULL
				   BEGIN
						INSERT INTO  GATEPASS_ATTACHMENT_DETAIL
						(
						
								GatePassId
						,		AttachmentTypeId
						,		Attachment
						,		AttachmentRefNo						

						)

						SELECT  
								@IdentityID
						,		[AttachmentTypeId]
						,		@TransactionID + '-' + [Attachment]
						,		[AttachmentRefNo]						

						FROM @AttachmentDetail
					END
			   END

			COMMIT TRANSACTION

			SELECT @IdentityID
						
			 
			END	
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END --1