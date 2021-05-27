IF OBJECTPROPERTY(OBJECT_ID('SP_GENERATE_AUTO_ISSUANCE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GENERATE_AUTO_ISSUANCE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Catalog Report Data.

ZA = Zuhair Ali
MO = Muhammad Owais

<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        27-12-2017       ZA	Created.
  002		 02-04-2019		  MO	Updated and add qutation ref filter and column                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GENERATE_AUTO_ISSUANCE]
(

	@Issue_Request_ID int,
	@User_ID          nvarchar(100),
	@OutPut           Nvarchar(100) Output
	 
)
AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @IdentityID Nvarchar(Max)
			,       @tState Nvarchar(Max)
			,       @TransactionID as Nvarchar(Max)
			,       @FiscalYear as varchar(10)
			,		@Prefix as varchar(5) 
			,       @Attachment   Nvarchar(Max)
			,       @Count        int
			,       @IR_Transaction_ID Nvarchar(100)
			,       @IssuanceTransactionID Nvarchar(255)
			,		@Employee_ID	INT = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID)

		BEGIN TRY
		 BEGIN
		   BEGIN Transaction
				   /* getting 0809 into fiscalyear */
				  SELECT  @FiscalYear= RIGHT(YEAR(MAX(Start_Date)), 2) + RIGHT(YEAR(MAX(End_Date)), 2) 
				   FROM SETUP_FINANCIAL_YEAR_MASTER

				 BEGIN
					SELECT @TransactionID = ('HHL'+'IN'+@FiscalYear + SUBSTRING(CONVERT(VARCHAR,10000001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,11,12)) END)),3,10))
					FROM ISSUE_MASTER 
					WHERE 1=1
					AND SUBSTRING(Transaction_ID, 6 ,4) =@FiscalYear
					 
				 END
				 select @IR_Transaction_ID = Transaction_ID
				 from mrr_master
				 where 1=1
				 and Issue_Request_ID= @Issue_Request_ID

				
				IF EXISTS (SELECT 1 FROM ISSUE_MASTER WHERE External_Ref_No1  = @IR_Transaction_ID AND Is_Active = 1)
				 BEGIN

								 SELECT  @IssuanceTransactionID =Transaction_ID
								 FROM ISSUE_MASTER
								 where External_Ref_No1  = @IR_Transaction_ID
								 and is_active = 1


								  SET @OutPut = @IssuanceTransactionID
								  SELECT 1	
								  SELECT @OutPut
								  	
					     Commit Transaction		
								return
				   END
		  
		 
			BEGIN  
					 INSERT INTO ISSUE_MASTER( [Transaction_ID]
											  ,[DocumentTR_ID]
											  ,[Source_Ref_No]
											  ,[External_Ref_No1]
											  ,[Issue_Date]
											  ,[Document_ID]
											  ,[Section_ID]
											  ,[Purpose_ID]
											  ,[PH_Link_Detail_ID]
											  ,[Make_Date]
											  ,[Make_ID]											  
											  ,[Checked_By]
											  ,[Checked_Date]
											  ,[Received_By]
											  ,[Received_Date]
											  ,[Issue_ID]
											  ,[Issue_Type]
											  ,[Warehouse_ID]
											  ,[Service_ID]
											  ,[External_Ref_No2]
											  ,[Sent_By]
											  ,[Sent_To]
											  ,[Sending_Reason]
											  ,[Is_Active]
											  ,[Job_Code]
											  ,[Projection_Code]
											  ,[Approved2_By]
											  ,[Approved2_Date]
											  ,[Billing_Date]
											  ,[CRC_Code]
											  ,[Status_Changed_By_ID]
											  ,[Status_Changed_Date]
											  ,[Branch_ID],[Expenditure_Type_ID])
				    
									  SELECT   @TransactionID
											  ,null
											  ,0
											  ,Transaction_ID
											  ,GETDATE()
											  ,3
											  ,NULL
											  ,0
											  ,NULL
											  ,GETDATE()
											  ,@User_ID
											 
											  ,''
											  ,NULL
											  ,''
											  ,NULL
											  ,Required_For_ID
											  ,Required_For_Type
											  ,Store_ID
											  ,0
											  ,NULL
											  ,@User_ID
											  ,@User_ID
											  ,NULL
											  ,1
											  ,NULL
											  ,NULL
											  ,NULL
											  ,NULL
											  ,NULL
											  ,NULL
											  ,NULL
											  ,NULL
											  ,Property_ID
								              ,CASE WHEN ISNULL(sdm.Is_Project,0) = 1
											   THEN 1
											   ELSE 2 END 
												FROM mrr_master mm
												LEFT JOIN SETUP_DEPARTMENT_MASTER sdm ON sdm.Department_ID = mm.Required_For_ID
												WHERE 1=1
												AND Issue_Request_ID= @Issue_Request_ID


				                       ;With GetIssanceQty as (SELECT SUM(Quantity)as Quantity ,Item_ID
																 FROM ISSUE_MASTER IM
																INNER JOIN ISSUE_DETAIL ID ON im.Transaction_ID = id.Transaction_ID
																AND Is_Active=  1 WHERE 1=1 and  External_Ref_No1 = @IR_Transaction_ID Group by Item_ID)


									  INSERT INTO ISSUE_DETAIL([Transaction_ID]
															  ,[Item_ID]
															  ,[Serial_No]
															  ,[Quantity]
															  ,[From_Site_ID]
															  ,[To_Site_ID]
															  ,[Item_Nature_ID]
															  ,[Status]															   
															  ,[UnitPrice]
															  ,[Description])
 
										SELECT   @TransactionID
										       , md.Item_ID
											   , ''
											   , md.Quantity - ISNULL(d.Quantity,0) -- Previouse Qty Minus
											   , NULL
											   , NULL
											   , 1
											   , 'O'
										       , Convert(decimal(18,2),dbo.GET_AVG_UNIT_PRICE(inv.Item_ID,Getdate(),mm.Store_ID,Getdate()))
										       , inv.Description

										FROM mrr_detail md 
										INNER JOIN mrr_master mm ON md.Issue_Request_ID = mm.Issue_Request_ID
										INNER JOIN INVENTORY_setup_item_master inv ON md.Item_ID = inv.Item_ID and inv.Is_Serialized = 0
										LEFT JOIN GetIssanceQty d ON d.item_ID = md.Item_ID
										WHERE 1=1
										AND md.Issue_Request_ID= @Issue_Request_ID
										AND dbo.GET_ITEM_OB_QUANTITY(md.Item_ID,1,'O',mm.Store_ID,Getdate()) >= md.Quantity 
										AND (ISNULL(md.Quantity,0) - ISNULL(d.Quantity,0)) > 0
										GROUP BY md.Item_ID,md.Quantity,inv.Description,inv.Item_ID,mm.Store_ID,d.Quantity
										 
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

 

