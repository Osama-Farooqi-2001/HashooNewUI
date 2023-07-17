IF OBJECTPROPERTY(OBJECT_ID('SP_GENERATE_AUTO_ISSUANCE_BY_DIRECT_ITEMS'), N'IsProcedure') = 1
DROP PROCEDURE SP_GENERATE_AUTO_ISSUANCE_BY_DIRECT_ITEMS
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Catalog Report Data.

Az=Azhar 
 

<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        27-12-2017       AZ	Created.
  
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GENERATE_AUTO_ISSUANCE_BY_DIRECT_ITEMS](

	@Receipt_Transaction_ID nvarchar(100), 
	@User_ID          nvarchar(100) ,
	@OutPut           Nvarchar(100) Output
	 
	 
	)
AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @IdentityID Nvarchar(Max)
			,       @tState Nvarchar(Max)
			,       @TransactionID as Nvarchar(Max)
			,       @FiscalYear as varchar(10)
			,       @Receipt_Master_ID int,@POID  as int
			,       @Request_For_Department_ID as int
			,       @IssuanceTransactionID Nvarchar(255)
			,		@Project bit
			,		@Employee_ID	INT = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID)
			,		@Receipt_Date DATE = (SELECT CONVERT(DATE,Receipt_Date) FROM RECEIPT_MASTER WHERE Transaction_ID = @Receipt_Transaction_ID)
		 
		BEGIN TRY
		 BEGIN
		   BEGIN Transaction
				   /* getting 0809 into fiscalyear */
					SELECT  @FiscalYear= RIGHT(YEAR(MAX(Start_Date)), 2) + RIGHT(YEAR(MAX(End_Date)), 2) 
					FROM SETUP_FINANCIAL_YEAR_MASTER 				  
					WHERE 1=1
					AND CONVERT(DATE,@Receipt_Date) BETWEEN CONVERT(DATE,Start_Date) AND CONVERT(DATE,End_Date)
					AND IsActive = 1
				  
				 BEGIN
					SELECT @TransactionID = ('PSL'+'IN'+@FiscalYear + SUBSTRING(CONVERT(VARCHAR,10000001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,10,13)) END)),3,10))
					FROM ISSUE_MASTER 
					WHERE 1=1
					AND SUBSTRING(Transaction_ID, 6 ,4) =@FiscalYear
					 
				 END
              
			  select @Receipt_Master_ID = Receipt_Master_ID
			  from RECEIPT_MASTER
			  where Transaction_ID= @Receipt_Transaction_ID

			  --select top 1 @POID = Purchase_Order_ID
			  --from RECEIPT_DETAIL  rd
			  --INNER JOIN PURCHASE_ORDER_MASTER POM ON rd.Source_Transaction_ID = pom.Transaction_ID
			  --where Receipt_Master_ID = @Receipt_Master_ID 

			  --select top 1 @Request_For_Department_ID = adrm.Request_For_Department_ID
			  --from PURCHASE_ORDER_ITEM_DETAIL PPID
			  --INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER adrm on adrm.Transaction_ID= ppid.Source_Transaction_ID
			  --WHERE 1=1
			  --and Purchase_Order_ID= @POID

			  SELECT @Project=  ISNULL(Is_Project,0) 
			  FROM SETUP_DEPARTMENT_MASTER
			  WHERE 1=1
			  and Department_ID = @Request_For_Department_ID
		 
			BEGIN  
			      IF EXISTS (select 1 from ISSUE_MASTER where Receipt_Master_ID  = @Receipt_Master_ID and Is_Active = 1)
				 BEGIN

								 SELECT  @IssuanceTransactionID =Transaction_ID
								 FROM ISSUE_MASTER
								 where Receipt_Master_ID  = @Receipt_Master_ID
								 and Is_Active =1


								  SET @OutPut = @IssuanceTransactionID
								  SELECT 1	
								  SELECT @OutPut
								  	
					             Commit Transaction		
								return
				   END
					 INSERT INTO ISSUE_MASTER( [Transaction_ID] 
											  ,[Source_Ref_No]
											  ,[External_Ref_No1]
											  ,[Issue_Date]
											  ,[Document_ID]  
											  ,[Make_Date]
											  ,[Make_ID] 
											  ,[Checked_By]
											  ,[Checked_Date] 
											  ,[Issue_ID]
											  ,[Issue_Type]
											  ,[Warehouse_ID]
											  ,[Service_ID]
											  ,[External_Ref_No2]
											  ,[Sent_By]
											  ,[Sent_To]
											  ,[Sending_Reason]
											  ,[Is_Active] 
											  ,[Branch_ID]
											  ,Receipt_Master_ID,Expenditure_Type_ID)
				    
									  SELECT   @TransactionID 
											  ,0
											  ,NULL
											  ,Getdate()
											  ,3 
											  ,Getdate()
											  ,@User_ID
											 
											  ,''
											  ,NULL 
											  ,Direct_Department_ID
											  ,'D'
											  ,Warehouse_ID
											  ,0
											  ,NULL
											  ,@User_ID
											  ,@User_ID
											  ,NULL
											  ,1
											  ,Branch_ID
											  ,Receipt_Master_ID
											  ,Case when @Project = 1 THEN 1 ELSE 2 end
									  from RECEIPT_MASTER
									  WHERE 1=1
									  and Receipt_Master_ID= @Receipt_Master_ID


				      				  INSERT INTO ISSUE_DETAIL([Transaction_ID]
															  ,[Item_ID]
															  ,[Serial_No]
															  ,[Quantity]
															  ,[From_Site_ID]
															  ,[To_Site_ID]
															  ,[Item_Nature_ID]
															  ,[Status] 
															  ,[UnitPrice]
															  ,[Description]
															   )
 
										SELECT   @TransactionID
										       , md.Item_ID
											   , md.Serial_No
											   , md.Quantity
											   , NULL
											   , NULL
											   , 1
											   , 'O'
										       , convert(decimal(18,2), dbo.GET_AVG_UNIT_PRICE(inv.Item_ID,Getdate(),rm.Warehouse_ID,Getdate()))
										       , inv.Description 
											   
										FROM RECEIPT_DETAIL md 
										INNER JOIN RECEIPT_MASTER rm ON rm.Receipt_Master_ID = md.Receipt_Master_ID
										INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID  = md.Item_ID
										WHERE 1=1
										 and rm.Receipt_Master_ID= @Receipt_Master_ID
										AND ISNULL(inv.Is_Store_Item,0) = 0
										--AND dbo.GET_ITEM_OB_QUANTITY(md.Item_ID,1,'O',rm.Warehouse_ID,Getdate()) >= md.Quantity  
									--	Group by md.Serial_No, md.Item_ID,md.Quantity,inv.Description,inv.Item_ID,rm.Warehouse_ID 


										INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN
										(
											 [Transaction_ID],
											 [User_ID],
											 [Form_ID],
											 [Activity_Date],
											 [Sent_To],
											 ActivityType_ID
										) 
										VALUES 
										( 
											 @TransactionID,
											 @User_ID,
											 161,
											 GETDATE(),
											 @Employee_ID,
											 1
										)
										
										SET @OutPut = @TransactionID
			      COMMIT TRANSACTION
  			 END
			END	
		END TRY
	
	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1