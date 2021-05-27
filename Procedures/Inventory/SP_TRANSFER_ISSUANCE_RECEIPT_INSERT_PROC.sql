IF OBJECTPROPERTY(OBJECT_ID('SP_TRANSFER_ISSUANCE_RECEIPT_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_TRANSFER_ISSUANCE_RECEIPT_INSERT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_TRANSFER_ISSUANCE_RECEIPT_INSERT] 
(
	 	 
	@User_ID                Nvarchar(255) , 
	@IssueTransactionID     Nvarchar(255) 
	  
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @IdentityID int
			,       @tState Nvarchar(Max)
			,       @TransactionID as Nvarchar(Max)
			,       @FiscalYear as varchar(10)
			,		@Prefix as varchar(5) 
			,       @Attachment   Nvarchar(Max)
			,		@Employee_ID INT
			,		@Property_ID INT
			 
			 
		BEGIN TRY
		 BEGIN
		   BEGIN Transaction
				   /* getting 0809 into fiscalyear */
				  SELECT  @FiscalYear= RIGHT(YEAR(MAX(Start_Date)), 2) + RIGHT(YEAR(MAX(End_Date)), 2) 
				   FROM SETUP_FINANCIAL_YEAR_MASTER
				            
				 SELECT @Employee_ID=  Employee_ID
				 FROM	SETUP_EMPLOYEE_PERSONAL_MASTER
				 WHERE	1=1
				 AND	User_ID=  @User_ID
				
				 SELECT @Property_ID =  Branch_Id
				 FROM ISSUE_MASTER
				 WHERE 1=1
				 AND Transaction_ID = @IssueTransactionID

				 SELECT @TransactionID = ('PSL'+'RN'+@FiscalYear + SUBSTRING(CONVERT(VARCHAR,10000001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,11,13)) END)),3,10))
				 FROM RECEIPT_MASTER WHERE SUBSTRING(Transaction_ID, 6 ,4) = @FiscalYear

				BEGIN 

					INSERT INTO [RECEIPT_MASTER]
					(
							[Transaction_ID],
							[Receipt_Date],
							[DocumentTR_ID],
							[Branch_ID],
							[Make_Date],
							[Make_ID],
							[Warehouse_ID],
							[Origin_Type],
							[Is_Active],
							[Origin_ID],
							[Source_Ref_No],
							Checked_By,
							Checked_Date,
							Approved2_By,
							Approved2_Date,
							Is_Closed,
							Closed_By_ID,
							Closed_Date						
					)
					 
                    SELECT @TransactionID
					,      DATEADD(MINUTE, -1, Issue_Date)
					,      'Department Transfer'
					,      Branch_ID
					,      Make_Date
					,      @Employee_ID
					,      Warehouse_ID
					,      'D'
					,       1
					,      From_Department_ID
					,      ''
					,      @User_ID
					,      GETDATE()
					,      @User_ID
					,      GETDATE()
					,      1
					,      @Employee_ID
					,      GETDATE()
					FROM ISSUE_MASTER
					WHERE 1=1
					and Transaction_ID = @IssueTransactionID
					Set @IdentityID = @@IDENTITY


					  BEGIN
					  INSERT INTO RECEIPT_DETAIL
							 (
									Receipt_Master_ID
								 ,	Item_ID
								 ,	Description
								 ,	Serial_No
								 ,	Quantity
								 ,	Item_Nature_ID
								 ,	Type
								 ,	Status 
								 ,	Unit_Price 
								 ,	Measurement_Type
								 
							 )

							 SELECT @IdentityID
							 ,      simt.Item_ID
							 ,      simt.Description
							 ,      Serial_No
							 ,      Quantity
							 ,      1
							 ,      Type
							 ,      Status 
							 ,	    UnitPrice  
							 ,      Measurement_Type
  
							 FROM ISSUE_DETAIL id
							 INNER JOIN INVENTORY_setup_item_master simt ON simt.Item_ID= id.Item_ID
							 WHERE 1=1
							 AND Transaction_ID = @IssueTransactionID
                          
						  END
						  --select 1
						  BEGIN

							 INSERT INTO CURRENT_BALANCE(
							                   [Item_ID]
											  ,[Balance_Quantity]
											  ,[Receive_Quantity]
											  ,[Issue_Quantity]
											  ,[Transaction_ID]
											  ,[Warehouse_ID]
											  ,[Item_Nature_ID]
											  ,[Status_ID]
											  ,[Created_By_ID]
											  ,[Created_Date]
											  ,[Property_ID]
							 
							 )

							 SELECT rd.Item_ID
							 ,     0
							 ,     rd.Quantity
							 ,     0
							 ,     rm.Transaction_ID
							 ,     rm.Warehouse_ID
							 ,     1
							 ,     'O'
							 ,     @User_ID
							 ,     rm.Receipt_Date
							 ,	   @Property_ID
							 FROM RECEIPT_MASTER rm
							 INNER JOIN RECEIPT_DETAIL rd ON rm.Receipt_Master_ID = rd.Receipt_Master_ID
							 WHERE 1=1
							 AND rm.Receipt_Master_ID = @IdentityID
							 
							 END

							 BEGIN

							 INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN(

											   [User_ID]
											  ,[Transaction_ID]
											  ,[Form_ID]
											  ,[ActivityType_ID]
											  ,[Activity_Date]
											  ,[Sent_To]
											  ,[Send_Date]
											  ,[Sent_Comments]
											  ,[Reason_ID]
											  ,[Sent_To_Type]
							 )

							 SELECT @User_ID
							 ,      Receipt_Master_ID
							 ,      163
							 ,      1
							 ,      Getdate()
							 ,      @Employee_ID
							 ,      Getdate()
							 ,      ''
							 ,      1
							 ,      'E'
							 FROM RECEIPT_MASTER
							 WHERE 1=1
							 AND Receipt_Master_ID = @IdentityID
							 
					       END

					 
					 BEGIN
								 UPDATE ISSUE_MASTER
								 SET Checked_By = @User_ID ,Checked_Date = GETDATE(),Sent_To=@User_ID ,Sent_By= @User_ID, Receipt_Master_ID = @IdentityID
								 WHERE Transaction_ID = @IssueTransactionID
					 END
					BEGIN

							 INSERT INTO CURRENT_BALANCE(
							                   [Item_ID]
											  ,[Balance_Quantity]
											  ,[Receive_Quantity]
											  ,[Issue_Quantity]
											  ,[Transaction_ID]
											  ,[Warehouse_ID]
											  ,[Item_Nature_ID]
											  ,[Status_ID]
											  ,[Created_By_ID]
											  ,[Created_Date]
											  ,[Property_ID]
							 
							 )

							 SELECT ID.Item_ID
							 ,     0
							 ,     0
							 ,     id.Quantity
							 ,     IM.Transaction_ID
							 ,     IM.Warehouse_ID
							 ,     1
							 ,     'O'
							 ,     @User_ID
							 ,     IM.Issue_Date
							 ,	   @Property_ID

							 FROM ISSUE_MASTER IM
							 INNER JOIN ISSUE_DETAIL ID ON IM.Transaction_ID = ID.Transaction_ID
							 WHERE 1=1
							 and ID.Transaction_ID = @IssueTransactionID
					 END

					  BEGIN

							 INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN(

											   [User_ID]
											  ,[Transaction_ID]
											  ,[Form_ID]
											  ,[ActivityType_ID]
											  ,[Activity_Date]
											  ,[Sent_To]
											  ,[Send_Date]
											  ,[Sent_Comments]
											  ,[Reason_ID]
											  ,[Sent_To_Type]
							 )

							 SELECT @User_ID
							 ,      Transaction_ID
							 ,      161
							 ,      1
							 ,      Getdate()
							 ,      @Employee_ID
							 ,      Getdate()
							 ,      ''
							 ,      1
							 ,      'E'
							 FROM ISSUE_MASTER
							 WHERE 1=1
							 AND Transaction_ID = @IssueTransactionID
							 
					       END
			        
					COMMIT TRANSACTION

					SELECT @IdentityID
						
			 
			END	
				END
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END --1

 