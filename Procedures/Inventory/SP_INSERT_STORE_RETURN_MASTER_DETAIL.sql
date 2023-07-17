IF OBJECTPROPERTY(OBJECT_ID('SP_INSERT_STORE_RETURN_MASTER_DETAIL'), N'IsProcedure') = 1
DROP PROCEDURE SP_INSERT_STORE_RETURN_MASTER_DETAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- CREATE PROCEDURE TO GENERATE STORE RETURN.

AA = Azhar Ayub

ZA = Zuhair Ali

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       11-02-2021       ZA			  Created.            
   
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_INSERT_STORE_RETURN_MASTER_DETAIL] 
(
	 
	@Receipt_Date           DATETIME = NULL,
	@DocumentTR_ID          VARCHAR(50),
	@Branch_ID              INT = null,
	@User_ID                INT = null,
	@Warehouse_ID           INT  = null,
	@Origin_Type            VARCHAR(10),
	@Origin_ID              INT,
	@Transaction_ID			VARCHAR(30),
	@IssueNoteDetailID		INT,
	@p_RECEIPT_DETAIL RECEIPT_DETAIL						READONLY,
	@p_RECEIPT_ATTACHMENT_DETAIL RECEIPT_ATTACHMENT_DETAIL	READONLY	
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
			,		@IssueDate DATETIME
			,		@IssueID NVARCHAR(30)
			,		@DocumentTRID NVARCHAR(30)

		BEGIN TRY
		 BEGIN
		   BEGIN TRANSACTION

				 /* getting 0809 into fiscalyear */
				 SELECT  @FiscalYear= RIGHT(YEAR(MAX(Start_Date)), 2) + RIGHT(YEAR(MAX(End_Date)), 2) 
				 FROM SETUP_FINANCIAL_YEAR_MASTER
				 WHERE 1=1
				 AND CONVERT(DATE,@Receipt_Date) BETWEEN CONVERT(DATE,Start_Date) AND CONVERT(DATE,End_Date)
				 AND IsActive = 1

				 SELECT @Prefix = Prefix FROM [ERPMembership].[dbo].[MEMBERSHIP_COMPANIES]
				 WHERE 1=1
				 AND CompanyID = (SELECT Company_ID FROM SETUP_BRANCH_MASTER
								 WHERE 1=1
								 AND Branch_ID = @Branch_ID)
				 
				 
				 SELECT @TransactionID = (@Prefix+'SR'+@FiscalYear + SUBSTRING(CONVERT(VARCHAR,10000001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,11,13)) END)),3,10)) 
				 FROM RECEIPT_MASTER 				 
				 WHERE 1=1
				 AND SUBSTRING(Transaction_ID, 6 ,4) = @FiscalYear
				 AND SUBSTRING(Transaction_ID, 1,5) = @Prefix+'SR'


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
							[Issue_Note_Transaction_ID]

					)
					VALUES
					(
						@TransactionID,
						@Receipt_Date,
						@DocumentTR_ID,
						@Branch_ID,
						GETDATE(),
						@User_ID,
						@Warehouse_ID,
						@Origin_Type,
						1,
						@Origin_ID,
						@Transaction_ID
										 
					)
				    
					SET @IdentityID = SCOPE_IDENTITY()

					SELECT @IssueID = Issue_Note_Transaction_ID, @DocumentTRID = DocumentTR_ID
					FROM RECEIPT_MASTER
					WHERE 1=1
					AND Receipt_Master_ID = @IdentityID

					SELECT @IssueDate = Issue_Date
					FROM ISSUE_MASTER 
					WHERE 1=1
					AND Transaction_ID = @IssueID

					IF @DocumentTRID = 'Store Return'
					BEGIN
						
						SET @Receipt_Date = @IssueDate
						SET @Receipt_Date = DATEADD(MINUTE,2,@IssueDate)

					END

					UPDATE RECEIPT_MASTER
					SET Receipt_Date = @Receipt_Date
					WHERE 1=1
					AND Receipt_Master_ID = @IdentityID

					SELECT @Attachment = Attachment 
					FROM @p_RECEIPT_ATTACHMENT_DETAIL

				END
				 BEGIN							
							BEGIN

							 INSERT INTO RECEIPT_DETAIL
							 (
									Receipt_Master_ID
								 ,	Item_ID
								 ,	Quantity
								 ,	Item_Nature_ID
								 ,	Status
								 ,	Unit_Price
								 ,	Total_Value
								 ,	Measurement_Type
								 ,	IN_Detail_ID
							 )
				 

								 SELECT
									@IdentityID
								,	rd.Item_ID
								,	rd.iReceived_Qty
								,	1
								,	'O'
								,	rd.Unit_Price
								,	rd.Total_Value
								,	rd.Measurement_Type
								,	@IssueNoteDetailID
								
									FROM @p_RECEIPT_DETAIL rd
									WHERE (rd.iReceived_Qty <> 0)
							END				 

			 IF @Attachment IS NOT NULL
				BEGIN
							INSERT INTO RECEIPT_ATTACHMENT_DETAIL
							(
									Receipt_Master_ID
								,	AMR_Attachment_Type_ID
								,	Attachment
								,	Attachment_Ref_No
							)

							SELECT @IdentityID
								,  AMR_Attachment_Type_ID
								,  @TransactionID + '-' + Attachment
								,  Attachment_Ref_No
							FROM @p_RECEIPT_ATTACHMENT_DETAIL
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

 