IF OBJECTPROPERTY(OBJECT_ID('SP_GATE_PASS_MASTER_UPDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GATE_PASS_MASTER_UPDATE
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
CREATE PROCEDURE [dbo].[SP_GATE_PASS_MASTER_UPDATE] 
	(
		@Gatepass_ID					BIGINT,
		@Is_Returnable					BIT,
		@Issue_Type						VARCHAR(2),
		@Issue_To_ID					BIGINT,
		@Reason_ID						BIGINT,
		@Modified_BY_ID					BIGINT,
		@ActualReturnDate               DATETIME = NULL,
		@ExpectedReturndate             DATETIME = NULL,
		@Gatepass_Instructions			nvarchar(1000),
		@isHODUpdate					BIT,
		@IsItemCheckedOut				BIT,
		@TotalAmount					NVARCHAR(10),
		@RequestForDepartmentId			NVARCHAR(20),
		@Gatepass_Source_Detail			GATEPASS_SOURCE_DETAIL	READONLY,
		@Gatepass_Item_Detail			GATE_PASS_DETAIL		READONLY,
		@AttachmentDetail				GATEPASS_ATTACHMENT_DETAIL	READONLY
	)

	AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE	@tState Nvarchar(Max)
			,		@version			INT
			,		@Count				INT
			,		@Index				INT
			,		@ItemId				VARCHAR(25)
			,		@ActReqQty			DECIMAL(18,2)
			,		@ActItemId			VARCHAR(25)
			,		@ReqQty				DECIMAL(18,2)
			,		@NotAvailble		INT
			,		@NotAvailableItemId	NVARCHAR(25)
			,		@SourceDescription	VARCHAR(1000)
			,		@TargetDescription	VARCHAR(1000)

		BEGIN TRY
		 BEGIN
		   BEGIN TRANSACTION

		   if(@ExpectedReturndate='1800-01-01')
			begin
			set @ExpectedReturndate =null
			end
			if(@ActualReturnDate='1800-01-01')
			begin
			set @ActualReturnDate =null
			end
			select @version=isnull([version],0)  from Gatepass_Master where Gatepass_ID=@Gatepass_ID
			-- update the history tables
			--master history
			BEGIN
			Insert into Gatepass_Master_History
			([Gatepass_ID],[Transaction_ID],[Gatepass_Date],[Department_ID],[Property_ID],[Gatepass_Reason_ID],[Is_Returnable]
			,[Issue_Type],[Issue_To_ID],[Company_ID],[TotalAmount],[RequestForDepartment],[Is_Active],[Created_By_ID],[Created_Date],[Modified_By_ID],[Modified_Date],[Approval1_By_ID]
			,[Approval1_Date],[Approval2_By_ID],[Approval2_Date],[Approval3_By_ID],[Approval3_Date],[Approval4_By_ID],[Approval4_Date],[Approval5_By_ID]
			,[Approval5_Date],[Approval6_By_ID],[Approval6_Date],[Is_Closed],[Closed_By_ID],[Closed_Date],[Last_Approved],[Gatepass_Instructions],[Actual_Return_Date]
			,[Expected_Return_Date],[Approval7_By_ID],[Approval7_Date],[Approval8_By_ID],[Approval8_Date],[Approval9_By_ID],[Approval9_Date],[Approval10_By_ID]
			,[Approval10_Date],[Version],[isHODUpdate])
				SELECT 
				[Gatepass_ID],[Transaction_ID],[Gatepass_Date],[Department_ID],[Property_ID],[Gatepass_Reason_ID],[Is_Returnable]
			,	[Issue_Type],[Issue_To_ID],[Company_ID],[TotalAmount],[RequestForDepartment],[Is_Active],[Created_By_ID],[Created_Date],[Modified_By_ID],[Modified_Date],[Approval1_By_ID]
			,	[Approval1_Date],[Approval2_By_ID],[Approval2_Date],[Approval3_By_ID],[Approval3_Date],[Approval4_By_ID],[Approval4_Date],[Approval5_By_ID]
			,	[Approval5_Date],[Approval6_By_ID],[Approval6_Date],[Is_Closed],[Closed_By_ID],[Closed_Date],[Last_Approved],[Gatepass_Instructions],[Actual_Return_Date]
			,	[Expected_Return_Date],[Approval7_By_ID],[Approval7_Date],[Approval8_By_ID],[Approval8_Date],[Approval9_By_ID],[Approval9_Date],[Approval10_By_ID]
			,	[Approval10_Date],[Version],@isHODUpdate
				FROM [dbo].[Gatepass_Master] where Gatepass_ID=@Gatepass_ID
			END
			
			
			--item detail history

					DECLARE @GatePassItemDetail TABLE
					(
						iSNo			INT IDENTITY(1,1)
					,	iItemId			VARCHAR(60)
					,	iQuantity		DECIMAL(18,2)
					,	iAvailable		INT
					,	iDescription	VARCHAR(1000)
					)

					INSERT INTO @GatePassItemDetail
					(

						iItemId			
					,	iQuantity		
					,	iAvailable
					,	iDescription
					)
					SELECT
					GPID.Item_ID
				,	GPID.Quantity
				,	1
				,	Description
					FROM @Gatepass_Item_Detail GPID
					
					UNION 
					
					SELECT
					GPID.Item_ID
				,	GPID.Quantity
				,	0
				,	Description
					FROM Gatepass_Item_Detail GPID
					WHERE Gatepass_ID = @Gatepass_ID
					AND Item_ID NOT IN (SELECT Item_ID FROM @Gatepass_Item_Detail)
					
					BEGIN -- LOOP BEGIN

						SELECT @Count  = COUNT(iSNo) FROM @GatePassItemDetail

						SELECT @Index = 1

						IF @Count > 0
									 
							BEGIN -- COUNT 
										
							WHILE (@Index <= @Count)
							BEGIN --WHILE BEGIN

								SELECT @ItemId = ISNULL(iItemId,''), @ReqQty = ISNULL(iQuantity,0), @NotAvailble = iAvailable, @TargetDescription = iDescription FROM @GatePassItemDetail WHERE 1=1 AND iSNo = @Index

								SELECT @NotAvailableItemId = iItemId FROM @GatePassItemDetail WHERE 1=1 AND iSNo = @Index AND iAvailable = 0

								SELECT @ActItemId = ISNULL(Item_ID,''), @ActReqQty = ISNULL(Quantity,0), @SourceDescription = Description  FROM Gatepass_Item_Detail WHERE 1=1 AND Gatepass_ID = @Gatepass_ID AND Item_ID = @ItemId

								--WHEN QUANTITY IS MISMATCHED
								IF @ReqQty <> @ActReqQty AND @ItemId = @ActItemId AND @ReqQty <> 0
								BEGIN
									
								INSERT INTO Gatepass_Item_Detail_History
								(
									Gatepass_ID
								,	Item_ID
								,	Quantity								
								,	[Description]
								,	Serial_No
								,	IssueQuantity
								,	Is_IN
								,	IN_ID
								,	[Version]
								,	isHODUpdate								
								,	ModifiedBy
								,	ModifiedDate
								,	Justification
								)

								SELECT
									@Gatepass_ID
								,	Item_ID
								,	Quantity
								,	Description	
								,	Serial_No
								,	IssueQuantity
								,	Is_IN
								,	IN_ID
								,	@version
								,	@isHODUpdate
								,	@Modified_BY_ID
								,	GETDATE()
								,	'Quantity Modified'
								FROM Gatepass_Item_Detail
								WHERE 1=1
								AND Gatepass_ID = @Gatepass_ID
								AND Item_ID = @ItemId

								UPDATE Gatepass_Item_Detail
								SET Justification = 'Quantity Modified'
								,	ModifiedBy = @Modified_BY_ID
								,	Description = @TargetDescription
								,	ModifiedDate = GETDATE()
								,	Quantity = @ReqQty								
								WHERE 1=1
								AND Gatepass_ID = @Gatepass_ID
								AND Item_ID = @ItemId

								END

								--WHEN DESCRIPTION MISMATCHED MEANS NEWLY INSERTED
								IF ISNULL(@ActItemId,'') = @ItemId AND @ReqQty = ISNULL(@ActReqQty,0) AND @ReqQty <> 0 AND ISNULL(@SourceDescription,'') <> ISNULL(@TargetDescription,'')
								BEGIN
									
									INSERT INTO Gatepass_Item_Detail_History
									(
										Gatepass_ID
									,	Item_ID
									,	Quantity								
									,	[Description]
									,	Serial_No
									,	IssueQuantity
									,	Is_IN
									,	IN_ID
									,	[Version]
									,	isHODUpdate								
									,	ModifiedBy
									,	ModifiedDate
									,	Justification
									)
									SELECT
										@Gatepass_ID
									,	Item_ID
									,	Quantity
									,	Description
									,	Serial_No
									,	IssueQuantity
									,	Is_IN
									,	IN_ID
									,	@version
									,	@isHODUpdate
									,	@Modified_BY_ID
									,	GETDATE()
									,	'Change in Description'
									FROM @Gatepass_Item_Detail
									WHERE 1=1
									AND Item_ID = @ItemId									

									UPDATE Gatepass_Item_Detail
									SET Justification = 'Change in Description'
									,	ModifiedBy = @Modified_BY_ID
									,	ModifiedDate = GETDATE()
									,	Description = @TargetDescription								
									WHERE 1=1
									AND Gatepass_ID = @Gatepass_ID
									AND Item_ID = @ItemId

								END

								--WHEN ITEM ID MISMATCHED MEANS NEWLY INSERTED
								IF ISNULL(@ActItemId,'') <> @ItemId AND @ReqQty <> ISNULL(@ActReqQty,0) AND @ReqQty <> 0
								BEGIN
									
									INSERT INTO Gatepass_Item_Detail_History
									(
										Gatepass_ID
									,	Item_ID
									,	Quantity								
									,	[Description]
									,	Serial_No
									,	IssueQuantity
									,	Is_IN
									,	IN_ID
									,	[Version]
									,	isHODUpdate								
									,	ModifiedBy
									,	ModifiedDate
									,	Justification
									)
									SELECT
										@Gatepass_ID
									,	Item_ID
									,	Quantity
									,	Description
									,	Serial_No
									,	IssueQuantity
									,	Is_IN
									,	IN_ID
									,	@version
									,	@isHODUpdate
									,	@Modified_BY_ID
									,	GETDATE()
									,	'New Record Inserted'
									FROM @Gatepass_Item_Detail
									WHERE 1=1
									AND Item_ID = @ItemId									

									INSERT INTO Gatepass_Item_Detail
									(
										Gatepass_ID
									,	Item_ID
									,	Quantity								
									,	[Description]
									,	Serial_No
									,	IssueQuantity
									,	Is_IN
									,	IN_ID							
									,	ModifiedBy
									,	ModifiedDate
									,	Justification
									)
									SELECT
										@Gatepass_ID
									,	Item_ID
									,	Quantity
									,	Description
									,	Serial_No
									,	IssueQuantity
									,	Is_IN
									,	IN_ID
									,	@Modified_BY_ID
									,	GETDATE()
									,	'New Record Inserted'
									FROM @Gatepass_Item_Detail
									WHERE 1=1
									AND Item_ID = @ItemId

								END

								--WHEN USER TRY TO REMOVE ITEM FROM TABLE MAINTAIN A HISTORY
								IF @NotAvailble = 0 

								BEGIN

								INSERT INTO Gatepass_Item_Detail_History
								(
										Gatepass_ID
									,	Item_ID
									,	Quantity								
									,	[Description]
									,	Serial_No
									,	IssueQuantity
									,	Is_IN
									,	IN_ID
									,	[Version]
									,	isHODUpdate								
									,	ModifiedBy
									,	ModifiedDate
									,	Justification
								)
								SELECT
										Gatepass_ID
									,	Item_ID
									,	Quantity
									,	Description
									,	Serial_No
									,	IssueQuantity
									,	Is_IN
									,	IN_ID
									,	@version
									,	@isHODUpdate									
									,	@Modified_BY_ID
									,	GETDATE()
									,	'Item Removed'
								FROM Gatepass_Item_Detail
								WHERE 1=1
								AND Gatepass_ID = @Gatepass_ID								
								AND Item_ID = @NotAvailableItemId

								DELETE Gatepass_Item_Detail
								WHERE 1=1
								AND Gatepass_ID = @Gatepass_ID
								AND Item_ID = @NotAvailableItemId

								END

								SET @Index = @Index + 1

							END --WHILE END

							END -- COUNT

					END -- LOOP END


			--BEGIN
			--INSERT INTO [Gatepass_Item_Detail_History]
			--([Gatepass_ID],[Item_ID],[Description],[Serial_No],[Quantity],[IssueQuantity],[Is_IN],[IN_ID],[Version],[isHODUpdate])
			--SELECT 
			--	[Gatepass_ID],[Item_ID],[Description],[Serial_No],[Quantity],[IssueQuantity],[Is_IN],[IN_ID],@version,@isHODUpdate
			--FROM [dbo].[Gatepass_Item_Detail] where Gatepass_ID=@Gatepass_ID
			--END
			--source detail history
			BEGIN
			Insert into [Gatepass_Source_Detail_History]
			([Gatepass_ID],[Issue_ID],[Version],[isHODUpdate])
			SELECT 
				[Gatepass_ID],[Issue_ID],@version,@isHODUpdate
			FROM [dbo].[Gatepass_Source_Detail] where Gatepass_ID=@Gatepass_ID
			END

			--updating the actual tables data
		   -- update gate pass master
			 BEGIN
				Update [Gatepass_Master]
					 SET
						[Gatepass_Reason_ID]=@Reason_ID,
						[Is_Returnable]=@Is_Returnable,
						[Issue_Type]=@Issue_Type,
						[Issue_To_ID]=@Issue_To_ID,
						[Modified_By_ID]=@Modified_BY_ID,
						[Modified_Date]=GETDATE(),
						Actual_Return_Date=@ActualReturnDate,
						Expected_Return_Date=@ExpectedReturndate,
						Gatepass_Instructions=@Gatepass_Instructions,
						IsCheckedOut = @IsItemCheckedOut,
						TotalAmount = @TotalAmount,
						RequestForDepartment = @RequestForDepartmentId,
						[Version]=(@version+1)
				where
				Gatepass_ID=@Gatepass_ID
			  END
			  -- update source detail
			  BEGIN
			  delete from Gatepass_Source_Detail where Gatepass_ID=@Gatepass_ID
				   INSERT INTO Gatepass_Source_Detail
				   (
				    [Gatepass_ID],
					[Issue_ID]
				   )
				   SELECT DISTINCT
				    @Gatepass_ID
				   ,Issue_Name
				   FROM @Gatepass_Source_Detail
				   where Issue_ID is not null
			  END
			  -- update item detail
     --         BEGIN
			  --delete from [Gatepass_Item_Detail] where Gatepass_ID=@Gatepass_ID
			  --INSERT INTO [Gatepass_Item_Detail]
					--(
					--		[Gatepass_ID],
					--		[Item_ID],
					--		[Description],
					--		[Serial_No],
					--		[Quantity],
					--		[IssueQuantity],
					--		[ReceivedQuantity],
					--		[IS_IN],
					--		[IN_ID]
					--)

			  --SELECT @Gatepass_ID
			  --,      Item_ID
			  --,      Description
			  --,      Serial_No
			  --,      Quantity
			  --,		 IssueQuantity
			  --,		 ReceivedQuantity
			  --,		 IS_IN
			  --,		 IN_ID
			  --FROM @Gatepass_Item_Detail
					
			  --END

			
			BEGIN
							  
				DELETE GATEPASS_ATTACHMENT_DETAIL
				WHERE 1=1
				AND	[GatePassId] = @Gatepass_ID
							 
				INSERT INTO GATEPASS_ATTACHMENT_DETAIL
				(
					GatePassId
				,	AttachmentTypeId
				,	Attachment
				,	AttachmentRefNo				
				)

				SELECT 
						@Gatepass_ID
				,		AttachmentTypeId
				,		Attachment
				,		AttachmentRefNo
				FROM @AttachmentDetail

			END

			COMMIT TRANSACTION

			SELECT @Gatepass_ID
						
			 
			END	
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END --1