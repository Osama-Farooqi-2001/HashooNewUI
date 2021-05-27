USE [PSL]
GO
/****** Object:  StoredProcedure [dbo].[SP_SALES_TAX_INVOICE_MASTER_INSERT]    Script Date: 7/10/2018 4:27:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for insert Payment Advice data.

MO = Muhammad Owais


<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  002        10-07-2018       MO		Script Updated.                  

</ChangeLog>

*******************************************************************************
*/

ALTER PROCEDURE [dbo].[SP_SALES_TAX_INVOICE_MASTER_INSERT] 
(
	@Sales_Tax_Invoice_ID bigint = NULL OUTPUT,
	--@Transaction_Date datetime = NULL,
	@Customer_ID bigint,
	@Sales_Tax_No text = NULL,
	@NTN_No text  = NULL, 
	@Total_Sale_Amount money,
	@Currency_ID bigint,
	@Comment text = NULL,
	@Status_ID bigint,
	@WthHoldingTax money ,
	--@Total_Amount bigint,
	@Prepared_By_ID varchar(50),
	@Prepared_Date datetime,
	@Prepared_Comment varchar(255) = NULL,
	@Payment_Due_Duration int,
	@CRC_No varchar(50) = null,
	@Ordered_For_Employee_ID bigint = null,
	@Delivery_Date datetime= null,
	@Received_By_Employee_ID bigint = null,
	@STax_Wth_Hold money,
	@Property_ID int = null,
	@PaymentDueDate date = null,
	@Department_ID int = null,
	@Receipt_ID NVARCHAR(20)
	--@PASourceDetail      PAYMENT_ADVICE_SOURCE_DETAIL ReadOnly,
	--@PAAttachmentDetail  PAYMENT_ADVICE_ATTACHMENT_DETAIL ReadOnly,
	--@PAItemDetail		 PAYMENT_ADVICE_ITEM_DETAIL ReadOnly
) 
AS
	BEGIN --1
			SET NOCOUNT ON
				DECLARE @IdentityID BIGINT
				,       @tState NVARCHAR(Max)
				,       @TransactionID NVARCHAR(Max)
				--,		@Receipt_ID NVARCHAR(20) = (SELECT DISTINCT Receipt_Master_ID FROM RECEIPT_MASTER WHERE Transaction_ID IN (SELECT DISTINCT Receipt_ID FROM @PASourceDetail))
				,       @FiscalYear VARCHAR(10)
				,		@Prefix VARCHAR(5)
				DECLARE	@PASourceDetail table 
				  ( 
						Source_Ref_ID NVARCHAR(40), 
						Receipt_ID	NVARCHAR(20)
				  )
				--DECLARE	@PAItemDetail table 
				--		   ( 
				--			   SNO								 INT,
				--			   Sales_Tax_Invoice_Item_Detail_ID  INT,
				--			   Item_ID							 NVARCHAR(25),
				--			   Item_Name						 NVARCHAR(250),
				--			   Quantity							 MONEY,
				--			   Unit_Amount						 MONEY,
				--			   GST_Percentage					 MONEY,
				--			   Total_Amount						 MONEY,
				--			   Description						 NVARCHAR(MAX),
				--			   GST_Amount						 MONEY,
				--			   Additional_Tax_Percentage		 MONEY,
				--			   Additional_Tax_Amount			 MONEY,
				--			   Total_Amount_Including_Tax		 MONEY,
				--			   Measurement_Type					 NVARCHAR(20),
				--			   Serial_No						 NVARCHAR(20)
				--		   );
			BEGIN TRY
			 BEGIN
		       BEGIN Transaction			   INSERT INTO @PASourceDetail
					(
						Source_Ref_ID
					)
					SELECT	PM.Transaction_ID
					FROM RECEIPT_SOURCE_DETAIL RSD
					INNER JOIN PURCHASE_ORDER_MASTER PM ON PM.Purchase_Order_ID = RSD.PO_ID
					WHERE Receipt_Master_ID = @Receipt_ID			   IF EXISTS(select DISTINCT STISM.Sales_Tax_Invoice_ID from SALES_TAX_INVOICE_SOURCE_DETAIL STISM
			   INNER JOIN SALES_TAX_INVOICE_MASTER STIM ON STIM.Sales_Tax_Invoice_ID = STISM.Sales_Tax_Invoice_ID
			   where STISM.Source_Ref_ID IN (SELECT Source_Ref_ID FROM @PASourceDetail)
			   AND STISM.Receipt_ID =  @Receipt_ID
			   AND STIM.Status_ID <> 3)			   BEGIN					SET @tState = 'Payment Advice is already generated. Please contact helpdesk.'
					SELECT @tState					Rollback Transaction			   END			   ELSE				BEGIN					SELECT  @FiscalYear=RIGHT(YEAR(Start_Date), 2) + RIGHT(YEAR(End_Date), 2) 					FROM SETUP_FINANCIAL_YEAR_MASTER
					WHERE GETDATE() BETWEEN Start_Date and End_Date

					SELECT @Prefix = Prefix FROM [ERPMembership].[dbo].[MEMBERSHIP_COMPANIES]
									 WHERE 1=1
									 AND CompanyID = (SELECT Company_ID FROM SETUP_BRANCH_MASTER
													 WHERE 1=1
													 AND Branch_ID = @Property_ID)

					/* getting POF080900001 into TransactionID */
					Select @TransactionID =(@Prefix+'PA'+@FiscalYear+SUBSTRING(CONVERT(VARCHAR,10000001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,12,13)) END)),3,10))  
					From Sales_Tax_Invoice_Master where SUBSTRING(Transaction_ID, 6 ,4) =@FiscalYear

			     BEGIN

				 with DATA AS(
							  SELECT 
								SSM.Sales_Tax_No AS 'Sales_Tax_No' 
								,SSM.NTR_No AS 'NTN'
								,((ISNULL(RD.Quantity,0) + ISNULL(RD.Tolerance_Quantity,0)) * ISNULL(RD.Unit_Price,0)) AS 'Total_Sale_Amount'
								,ISNULL(SCT.CreaditDays,0) AS CreditDays
								,RM.Receipt_Date AS 'Delivery_Date'
								,RM.Make_ID AS 'Received_By_Employee_ID'
								,IIF(ISNULL(SCT.CreaditDays, 0) = 0, GETDATE() + SCT.CreaditDays, NULL) AS 'Payment_Due_Date'
								,RM.Branch_ID AS Property
								,SDM.Department_ID AS 'Deparment'

									 
							  FROM RECEIPT_MASTER RM
							  INNER JOIN RECEIPT_DETAIL RD ON RD.Receipt_Master_ID = RM.Receipt_Master_ID
							  LEFT JOIN setup_supplier_master SSM ON SSM.Supplier_ID = @Customer_ID
							  LEFT JOIN SETUP_CREDIT_TERMS SCT ON SCT.CreditTermID = SSM.Credit_Term_ID
							  INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM ON SECM.Employee_ID = RM.Make_ID
							  INNER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = SECM.Department_Id
							  
							  WHERE 1 = 1
									AND RM.Receipt_Master_ID = @Receipt_ID
									)

						INSERT INTO [SALES_TAX_INVOICE_MASTER]
						(
							[Transaction_ID],
							[Transaction_Date],
							[Customer_ID],
							[Sales_Tax_No],
							[NTN_No],
							[Currency_ID],
							[Comment],
							[Status_ID],
							[Total_Sale_Amount],
							[Prepared_By_ID],
							[Prepared_Date],
							[Prepared_Comment],
							[Payment_Due_Duration],
							[Wth_Holding_Tax],
							CRC_No,
							Ordered_For_Employee_ID,
							Delivery_Date,
							Received_By_Employee_ID,
							STax_Wth_Hold,
							Property_ID,
							Payment_Due_Date,
							Department_ID
						)
							SELECT 
								  @TransactionID
								 ,GETDATE()
								 ,@Customer_ID
								 ,Sales_Tax_No
								 ,NTN
								 ,1
								 ,''
								 ,1
								 ,SUM(Total_Sale_Amount)
								 ,@Prepared_By_ID
								 ,GETDATE()
								 ,''
								 ,CreditDays
								 ,0
								 ,NULL
								 ,0
								 ,Delivery_Date
								 ,Received_By_Employee_ID
								 ,0
								 ,Property
								 ,Payment_Due_Date
								 ,Deparment
							FROM DATA
							--GROUP BY 
						Set @IdentityID = @@identity
			     END

				 BEGIN
						
						INSERT INTO [SALES_TAX_INVOICE_SOURCE_DETAIL]
						(
							[Sales_Tax_Invoice_ID],
							[Source_Ref_ID],
							[Receipt_ID]
						)
							SELECT
							    DISTINCT 
								@IdentityID,
								Source_Ref_ID,
								@Receipt_ID
						   FROM @PASourceDetail
				 END

				 --BEGIN
					--	INSERT INTO SALES_TAX_INVOICE_ATTACHMENT_DETAIL
					--	(
					--	[Sales_Tax_Invoice_ID],
					--	[Attachment],
					--	[Attachment_Ref_No]
					--	)
					--		SELECT 
					--			@IdentityID,
					--			Attachment,
					--			Attachment_Ref_No
					--		FROM @PAAttachmentDetail	

				 --END

				 BEGIN

						INSERT INTO [SALES_TAX_INVOICE_ITEM_DETAIL]
						(
							[Sales_Tax_Invoice_ID],
							[Item_ID],
							[Description],
							[Quantity],
							[Unit_Amount] ,
							[GST_Percentage] , 
							[Additional_Tax_Percentage],
							[Serial_No]
    
						)

							SELECT
								 @IdentityID 
								,RD.Item_ID
								,RD.Description
								,(case when SIM.Is_Serialized = 0 then RD.Quantity + RD.Tolerance_Quantity else 1 end ) AS Quantity
								,RD.Unit_Price as Unit_Amount
								,0
								,0 AS Additional_Tax_Percentage
								,RD.Serial_No   
							FROM RECEIPT_MASTER RM

							INNER JOIN RECEIPT_DETAIL RD
							ON RD.RECEIPT_MASTER_ID = RM.Receipt_Master_ID

							INNER JOIN dbo.INVENTORY_setup_Item_master SIM
							ON SIM.Item_ID = RD.Item_ID

							WHERE 1 = 1
								  AND  RM.Receipt_Master_ID = @Receipt_ID
								  AND  RM.Is_Active = 1
				 END					END
				Commit Transaction
				SELECT @IdentityID 
				END
			END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END --1

