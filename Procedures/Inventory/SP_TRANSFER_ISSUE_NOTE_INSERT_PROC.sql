IF OBJECTPROPERTY(OBJECT_ID('SP_TRANSFER_ISSUE_NOTE_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_TRANSFER_ISSUE_NOTE_INSERT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

 
AA = Azhar Ayoub
 

<ChangeLog>

Change No:		Date:				Author:			Description:                          
_________		___________			_______			__________________________
  001			26-11-2019			  AA				Created.

</ChangeLog>

********************************************************************************
*/
 
CREATE PROCEDURE [dbo].[SP_TRANSFER_ISSUE_NOTE_INSERT] 
(
	 
	 @Issue_Date 		[datetime],
	 @Document_ID		[bigint] = NULL, 
	 @Make_ID			[nvarchar](20),
	 @Issue_ID			[bigint], 
	 @Warehouse_ID 		[bigint],  
     @Item_ID			[nvarchar](50), 
     @Quantity			MONEY, 
     @UnitPrice         [Money], 
	 @FromDepartmentID  INT,
	 @TransactionID     varchar(100) = null,
	 @Expenditure_Type_ID  int,
	 @OutPut   varchar(100) OUTPUT
	 

	 
)
AS 
SET NOCOUNT ON

DECLARE @DocumentTRID as varchar(20) = NULL,
		@GenerateTransactionID as varchar(20),
	    @FiscalYear as varchar(10),
        @Branch_ID int,
	    @Prefix as varchar(5),
	    @tState NVARCHAR(Max),
		@message      NVARCHAR(Max)

SELECT @Branch_ID =Branch_Id
FROM SETUP_EMPLOYEE_PERSONAL_MASTER
WHERE 1=1
AND User_ID = @Make_ID

SELECT  @FiscalYear=RIGHT(YEAR(MAX(Start_Date)), 2) + RIGHT(YEAR(MAX(End_Date)), 2) 
 
FROM setup_financial_year_master

 

                   Select @GenerateTransactionID =('PSL'+'IN'+@FiscalYear+SUBSTRING(CONVERT(VARCHAR,10000001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,11,13)) END)),3,10)) 
				   From ISSUE_MASTER where SUBSTRING(Transaction_ID, 6 ,4) = @FiscalYear

				   IF EXISTS(select 1 from ISSUE_DETAIL where Transaction_ID = @TransactionID and Item_ID = @Item_ID)
				   BEGIN
				     Set @message = 'The Item is already exists in issue detail.' -- Exit from SP
											    raiserror(@message ,16,1)
												return
				   END
				  
				    
 			 BEGIN TRY
				BEGIN
					BEGIN TRANSACTION

						


						IF EXISTS (SELECT 1 
						            FROM Issue_Master 
								   WHERE 1=1
								   AND Transaction_ID = @TransactionID )
									  BEGIN
										 BEGIN
											INSERT INTO [issue_detail] 
											   ( [Transaction_ID],
											   [Item_ID],
											   [Serial_No],
											   [Quantity],
											   [From_Site_ID],
											   [To_Site_ID],
											   [Item_Nature_ID],
											   [Status],
											   [Type],
											   [UnitPrice],
											   [Description]
											   --[From_Serial_No], 
											   --[To_Serial_No]
										) 
 
										VALUES 
											  ( @TransactionID,
											   RTRIM(LTRIM(@Item_ID)),
											   NULL,
											   @Quantity,
											   0,
											   0,
											   1,
											   'O',
											   '',
											--convert(decimal(18,2),  dbo.GET_AVG_UNIT_PRICE(@Item_ID,@Issue_Date,@Warehouse_ID,Getdate())),
												(SELECT TOP 1 ISNULL(UnitPrice,0) FROM ISSUE_DETAIL ID 
												INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID 
												WHERE 1=1
												AND (IM.Is_Active = 1)
												AND (IM.Document_ID = 3)
												AND (IM.Branch_ID = @Branch_ID)
												AND (IM.Warehouse_ID = @Warehouse_ID)
												AND (IM.Issue_ID = @FromDepartmentID)
												AND (IM.Issue_Type = 'D')
												AND (ID.Item_ID = @Item_ID)
												ORDER BY ID DESC),
											   ''
      
										)
									END
								END
ELSE
    BEGIN 
			  BEGIN
			    INSERT INTO [Issue_Master] 
						(
							 [DocumentTR_ID],
							 [Transaction_ID],
							 [Source_Ref_No],
							 [External_Ref_No1],
							 [Issue_Date],
							 [Document_ID],
							-- [Purpose_ID],
							 [PH_Link_Detail_ID],
							 [Make_Date],
							 [Make_ID],
							 [Issue_ID],
							 [Issue_Type],
							 [Warehouse_ID],
							 
							 [External_Ref_No2],
							 [Sent_By],
							 [Sent_To],
							 [Sending_Reason],
							 [Is_Active],
							 [Job_Code],
							 [Projection_Code],
							 [Billing_Date],
							 [Section_ID],
							 [Branch_ID],
							 [From_Department_ID],
							 Expenditure_Type_ID
						) 
						VALUES 
						( 
							 NULL,
							 @GenerateTransactionID,
							 NULL,
							 NULL,
							 @Issue_Date,
							 @Document_ID,
							 
							 NULL,
							 Getdate(),
							 @Make_ID,
							 @Issue_ID,
							 'D',
							 @Warehouse_ID ,
							 NULL,
							 @Make_ID,
							 @Make_ID,
							 'Transfer issue note Qty',
							 1,
							 NULL,
							 NULL,
							 NULL, 
							 NULL,
							 @Branch_ID,
							 @FromDepartmentID,
							 @Expenditure_Type_ID
						)
			  END
			  BEGIN
		        INSERT INTO [issue_detail] 
						   ( [Transaction_ID],
						   [Item_ID],
						   [Serial_No],
						   [Quantity],
						   [From_Site_ID],
						   [To_Site_ID],
						   [Item_Nature_ID],
						   [Status],
						   [Type],
						   [UnitPrice],
						   [Description] 
					) 
 
					VALUES 
						  ( @GenerateTransactionID,
						   RTRIM(LTRIM(@Item_ID)),
						   '',
						   @Quantity,
						   0,
						   0,
						   1,
						   'O',
						   '',
						 --convert(decimal(18,2),  dbo.GET_AVG_UNIT_PRICE(@Item_ID,@Issue_Date,@Warehouse_ID,Getdate())),
						 	(SELECT TOP 1 ISNULL(UnitPrice,0) FROM ISSUE_DETAIL ID 
							INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID 
							WHERE 1=1
							AND (IM.Is_Active = 1)
							AND (IM.Document_ID = 3)
							AND (IM.Branch_ID = @Branch_ID)
							AND (IM.Warehouse_ID = @Warehouse_ID)
							AND (IM.Issue_ID = @FromDepartmentID)
							AND (IM.Issue_Type = 'D')
							AND (ID.Item_ID = @Item_ID)
							ORDER BY ID DESC),
						   '' 
					)
		      END
    END
        IF @TransactionID = ''
		BEGIN
		  SET @OutPut = @GenerateTransactionID
		END
		ELSE
		BEGIN
		 SET @OutPut = @TransactionID
		END
		  
		 
		-- ISNULL(@TransactionID,@GenerateTransactionID)
 	Commit Transaction
	END	
		END TRY
BEGIN CATCH
		SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH