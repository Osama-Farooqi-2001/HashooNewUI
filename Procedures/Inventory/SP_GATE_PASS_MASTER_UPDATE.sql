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
		@Gatepass_Source_Detail			GATEPASS_SOURCE_DETAIL	READONLY,
		@Gatepass_Item_Detail			GATE_PASS_DETAIL		READONLY,
		@AttachmentDetail				GATEPASS_ATTACHMENT_DETAIL	READONLY
	)

	AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE	@tState Nvarchar(Max)
			,		@version int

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
			,[Issue_Type],[Issue_To_ID],[Company_ID],[Is_Active],[Created_By_ID],[Created_Date],[Modified_By_ID],[Modified_Date],[Approval1_By_ID]
			,[Approval1_Date],[Approval2_By_ID],[Approval2_Date],[Approval3_By_ID],[Approval3_Date],[Approval4_By_ID],[Approval4_Date],[Approval5_By_ID]
			,[Approval5_Date],[Approval6_By_ID],[Approval6_Date],[Is_Closed],[Closed_By_ID],[Closed_Date],[Last_Approved],[Gatepass_Instructions],[Actual_Return_Date]
			,[Expected_Return_Date],[Approval7_By_ID],[Approval7_Date],[Approval8_By_ID],[Approval8_Date],[Approval9_By_ID],[Approval9_Date],[Approval10_By_ID]
			,[Approval10_Date],[Version],[isHODUpdate])
			SELECT 
				[Gatepass_ID],[Transaction_ID],[Gatepass_Date],[Department_ID],[Property_ID],[Gatepass_Reason_ID],[Is_Returnable]
			,[Issue_Type],[Issue_To_ID],[Company_ID],[Is_Active],[Created_By_ID],[Created_Date],[Modified_By_ID],[Modified_Date],[Approval1_By_ID]
			,[Approval1_Date],[Approval2_By_ID],[Approval2_Date],[Approval3_By_ID],[Approval3_Date],[Approval4_By_ID],[Approval4_Date],[Approval5_By_ID]
			,[Approval5_Date],[Approval6_By_ID],[Approval6_Date],[Is_Closed],[Closed_By_ID],[Closed_Date],[Last_Approved],[Gatepass_Instructions],[Actual_Return_Date]
			,[Expected_Return_Date],[Approval7_By_ID],[Approval7_Date],[Approval8_By_ID],[Approval8_Date],[Approval9_By_ID],[Approval9_Date],[Approval10_By_ID]
			,[Approval10_Date],[Version],@isHODUpdate
			FROM [dbo].[Gatepass_Master] where Gatepass_ID=@Gatepass_ID
			END
			--item detail history
			BEGIN
			INSERT INTO [Gatepass_Item_Detail_History]
			([Gatepass_ID],[Item_ID],[Description],[Serial_No],[Quantity],[IssueQuantity],[Is_IN],[IN_ID],[Version],[isHODUpdate])
			SELECT 
				[Gatepass_ID],[Item_ID],[Description],[Serial_No],[Quantity],[IssueQuantity],[Is_IN],[IN_ID],@version,@isHODUpdate
			FROM [dbo].[Gatepass_Item_Detail] where Gatepass_ID=@Gatepass_ID
			END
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
              BEGIN
			  delete from [Gatepass_Item_Detail] where Gatepass_ID=@Gatepass_ID
			  INSERT INTO [Gatepass_Item_Detail]
					(
							[Gatepass_ID],
							[Item_ID],
							[Description],
							[Serial_No],
							[Quantity],
							[IssueQuantity],
							[IS_IN],
							[IN_ID]
					)

			  SELECT @Gatepass_ID
			  ,      Item_ID
			  ,      Description
			  ,      Serial_No
			  ,      Quantity
			  ,		 IssueQuantity
			  ,		 IS_IN
			  ,		 IN_ID
			  FROM @Gatepass_Item_Detail
					
			  END

			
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