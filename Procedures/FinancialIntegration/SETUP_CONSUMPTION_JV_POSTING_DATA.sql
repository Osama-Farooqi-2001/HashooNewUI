IF OBJECTPROPERTY(OBJECT_ID('SETUP_CONSUMPTION_JV_POSTING_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SETUP_CONSUMPTION_JV_POSTING_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- For created category master data
Nj = Azhar ayoub

<ChangeLog>
Change No:   Date:          Author: Description:                          
_________    ___________    _______ _____________________________________
  001       13-02-2020       AZ  Created.
</ChangeLog>
*******************************************************************************
*/
Create  PROCEDURE [dbo].[SETUP_CONSUMPTION_JV_POSTING_DATA] 
(
	@Transaction_ID AS Nvarchar(max),
	@Employee_ID	AS int
)
AS
BEGIN
DECLARE @Year as Varchar(5)
,		@Month as Varchar(5)
,		@CurrentMonth as Varchar(5)
,		@Period  as Varchar(50)
,       @Consumption_Journal_Types Varchar(50)
,       @ConsumptionTrans_Journal_Types Varchar(50) 
,       @ConsumptionEG_Journal_Types Varchar(30)
,       @PropertyID int
,       @LENGTH  INT
,       @StartDate Datetime
  DECLARE @Trunsaction_ID Table
				(
						 iSNo               int IDENTITY(1,1)
					,    iTrunsaction_ID    Nvarchar(250)
					 
				)

				SELECT @Consumption_Journal_Types = Config_Value
				FROM Com_Config
				WHERE Config_Paramater ='Consumption'

				SELECT @ConsumptionTrans_Journal_Types = Config_Value
				FROM Com_Config
				WHERE Config_Paramater ='ConsumptionTrans'

				SELECT @ConsumptionEG_Journal_Types = Config_Value
				FROM Com_Config
				WHERE Config_Paramater ='ConsumptionEG'

				SELECT @PropertyID=  Branch_Id
				FROM SETUP_EMPLOYEE_PERSONAL_MASTER
				where Employee_ID = @Employee_ID

				SELECT @StartDate=    Max(Start_Date)
				FROM SETUP_FINANCIAL_YEAR_MASTER

			 
  --Period Date

  
		        BEGIN

			         INSERT INTO @Trunsaction_ID
                         (
                            iTrunsaction_ID
						 
                         )
                        SELECT string
                            FROM Value_Split(@Transaction_ID, ',')
                        WHERE LEN (STRING) > 0
                            OPTION (MAXRECURSION 0)    

			     END


					SELECT @Year =Max(Year(start_date))  
					FROM SETUP_FINANCIAL_YEAR_MASTER 

					SELECT @Month =Max(month(start_date))  
					FROM SETUP_FINANCIAL_YEAR_MASTER 
					
 
			-- For Consumption Debit Entry
	;WITH GetDebitEntry as(	SELECT  CASE WHEN im.expenditure_type_id  = 1
							 THEN siccm.Capex_COA_Code
							ELSE
							     siccm.Expense_COA_Code END						AS 	'GL Code',

						   CASE WHEN im.expenditure_type_id  = 1
							 THEN siccm.Capex_COA_Title
							ELSE
							siccm.Expense_COA_Title END							AS 	'Account Title' 
						,	sdcm.Department_COA_Code							AS 'T-Code1'
						,	scm1.Category_Name									AS 'Comment 1 '
						,	scm.Category_Name									AS 'Comment 2'
						,	CASE WHEN im.Expenditure_Type_ID =  1
							THEN siccm.Capex_COA_Title + ' '+ sdm.Name 
							ELSE siccm.Expense_COA_Title + ' ' + sdm.Name end		AS 'Description'
						 ,	im.Transaction_ID										AS 'Transaction Reference'
						-- ,@Period												AS 'Period'
						 ,  DATEDIFF(month,@StartDate , IM.Issue_Date) + 1   AS 'Period'
						 ,	@Employee_ID												AS 'Journal Source'
						 ,	CASE WHEN im.Document_ID = 3 AND scm2.Category_ID in (1,21)
								THEN  @Consumption_Journal_Types	
								WHEN im.Document_ID = 3 AND scm2.Category_ID in (30,43)
								THEN @ConsumptionEG_Journal_Types
								ELSE @ConsumptionTrans_Journal_Types	END		AS 'Journal Type '
						 ,	sum(id.Quantity *  id.UnitPrice)						AS 'Amount'
						 ,	format(im.Issue_Date	,'dd/MM/yyyy')										AS 'Transaction Date '
						 ,	0   Ordering
							FROM ISSUE_MASTER IM
							INNER JOIN ISSUE_DETAIL ID ON IM.Transaction_ID = ID.Transaction_ID
							INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID= id.Item_ID
							INNER join SETUP_DEPARTMENT_MASTER sdm ON sdm.Department_ID = im.Issue_ID 
							LEFT JOIN SETUP_ITEM_CATEGORY_COA_MAPPING siccm ON siccm.Item_Group_Category_ID = inv.Category_ID and siccm.Branch_ID = @PropertyID
							LEFT JOIN SETUP_DEPARTMENT_COA_MAPPING sdcm ON sdcm.Department_ID = im.Issue_ID and sdcm.Branch_ID = @PropertyID
							INNER JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = inv.Category_ID
							INNER JOIN SETUP_CATEGORY_MASTER scm1 ON scm1.Category_ID = scm.Root_Category_ID
							INNER JOIN SETUP_CATEGORY_MASTER scm2 ON scm2.Category_ID=  scm1.Root_Category_ID
							WHERE 1=1
							AND IM.Transaction_ID in (SELECT iTrunsaction_ID from @Trunsaction_ID)
							AND IM.Issue_Type = 'D'
							AND IM.Branch_ID = @PropertyID
							GROUP BY 
							im.expenditure_type_id
						,	siccm.Capex_COA_Code
						,	siccm.Expense_COA_Code
						,	siccm.Capex_COA_Title
						,	sdcm.Department_COA_Code
						,	scm1.Category_Name
						,	scm.Category_Name
						,	im.Transaction_ID
						,	im.Issue_Date
						,	Expense_COA_Title
						,	sdm.Name
						,	im.Document_ID
						,	scm2.Category_ID
			
			)



,GetDebitStoreReturnEntryDR as (SELECT  CASE WHEN im.Document_ID  = 3
												THEN siccm.Inventory_COA_Code	
											 ELSE
												siccm.Expense_COA_Code END	AS 'GL Code', 
									   CASE WHEN im.Document_ID  = 3
										 THEN siccm.Inventory_COA_Title
										ELSE
											siccm.Expense_COA_Title END		AS 	'Account Title'  
						 ,CASE WHEN im.Document_ID  = 3 
									THEN sdcm.Department_COA_Code			
						 ELSE sdcm1.Department_COA_Code	end					AS 'T-Code1'
						 , scm1.Category_Name								AS 'Comment 1 '
						 , scm.Category_Name								AS 'Comment 2' 
						 , CASE WHEN im.Document_ID =  3
						  THEN siccm.Inventory_COA_Title + ' '+ sdm.Name 
						  ELSE siccm.Expense_COA_Title  end AS 'Description' 
						 ,rm.Transaction_ID									AS 'Transaction Reference'
						
						 , DATEDIFF(month,@StartDate , IM.Issue_Date) + 1    AS 'Period'
						-- ,@Period											AS 'Period'
						 ,@Employee_ID										AS 'Journal Source'
							 ,'Store Return'	AS 'Journal Type '
						 ,sum(rd.Quantity *  rd.Unit_Price)					AS 'Amount'
						 ,format(im.Issue_Date	,'dd/MM/yyyy')											AS 'Transaction Date '
						 ,0   Ordering
				from ISSUE_MASTER im
				INNER JOIN ISSUE_DETAIL id ON im.Transaction_ID = id.Transaction_ID
				INNER JOIN RECEIPT_MASTER rm on rm.Issue_Note_Transaction_ID = im.Transaction_ID
				INNER JOIN RECEIPT_DETAIL rd on rd.Receipt_Master_ID = rm.Receipt_Master_ID and id.item_id = rd.item_id
				INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID= rd.Item_ID
				INNER join SETUP_DEPARTMENT_MASTER sdm ON sdm.Department_ID = im.Issue_ID 
				LEFT JOIN SETUP_ITEM_CATEGORY_COA_MAPPING siccm ON siccm.Item_Group_Category_ID = inv.Category_ID and siccm.Branch_ID = @PropertyID
				LEFT JOIN SETUP_DEPARTMENT_COA_MAPPING sdcm ON sdcm.Department_ID = im.Issue_ID AND im.Document_ID= 3 and sdcm.Branch_ID = @PropertyID
				LEFT JOIN SETUP_DEPARTMENT_COA_MAPPING sdcm1 ON sdcm1.Department_ID = im.From_Department_ID AND im.Document_ID= 55 and sdcm1.Branch_ID = @PropertyID
				INNER JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = inv.Category_ID
				INNER JOIN SETUP_CATEGORY_MASTER scm1 ON scm1.Category_ID = scm.Root_Category_ID
				INNER JOIN SETUP_CATEGORY_MASTER scm2 ON scm2.Category_ID=  scm1.Root_Category_ID
				
				WHERE 1=1
				and im.Issue_Type = 'D'
				and (im.Checked_By is not null and im.Checked_By <> '')
				and im.Branch_ID = @PropertyID
				AND RM.Branch_ID = @PropertyID
				and rm.DocumentTR_ID= 'Store Return'
				and im.Is_Active= 1
				and im.Transaction_ID in (SELECT iTrunsaction_ID from @Trunsaction_ID)
				GROUP BY im.expenditure_type_id,siccm.Capex_COA_Code,siccm.Expense_COA_Code
				,siccm.Capex_COA_Title,sdcm.Department_COA_Code,scm1.Category_Name,scm.Category_Name
				,im.Transaction_ID,im.Issue_Date,Expense_COA_Title,sdm.Name,im.Document_ID,siccm.Inventory_COA_Code,siccm.Inventory_COA_Title
				,sdcm1.Department_COA_Code,scm2.Category_ID,rm.Transaction_ID)




				--Credit Entry
 ,GetConsumptionCreditEntry as (SELECT  CASE WHEN im.Document_ID  = 3
												THEN siccm.Inventory_COA_Code	
											 ELSE
												siccm.Expense_COA_Code END	AS 'GL Code', 
									   CASE WHEN im.Document_ID  = 3
										 THEN siccm.Inventory_COA_Title
										ELSE
											siccm.Expense_COA_Title END		AS 	'Account Title'  
						 ,CASE WHEN im.Document_ID  = 3 
									THEN sdcm.Department_COA_Code			
						 ELSE sdcm1.Department_COA_Code	end					AS 'T-Code1'
						 , scm1.Category_Name								AS 'Comment 1 '
						 , scm.Category_Name								AS 'Comment 2' 
						 , CASE WHEN im.Document_ID =  3
						  THEN siccm.Inventory_COA_Title + ' '+ sdm.Name 
						  ELSE siccm.Expense_COA_Title  end AS 'Description' 
						 ,im.Transaction_ID									AS 'Transaction Reference'
						
						 , DATEDIFF(month,@StartDate , IM.Issue_Date) + 1    AS 'Period'
						-- ,@Period											AS 'Period'
						 ,@Employee_ID											AS 'Journal Source'
							 ,CASE WHEN im.Document_ID = 3 AND scm2.Category_ID in (1,21)
								THEN  @Consumption_Journal_Types	
								WHEN im.Document_ID = 3 AND scm2.Category_ID in (30,43)
								THEN @ConsumptionEG_Journal_Types
								ELSE @ConsumptionTrans_Journal_Types	END		AS 'Journal Type '
						 ,-sum(id.Quantity *  id.UnitPrice)					AS 'Amount'
						 ,format(im.Issue_Date	,'dd/MM/yyyy')											AS 'Transaction Date '
						 ,1   Ordering
				from ISSUE_MASTER im
				INNER JOIN ISSUE_DETAIL id ON im.Transaction_ID = id.Transaction_ID
				INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID= id.Item_ID
				INNER join SETUP_DEPARTMENT_MASTER sdm ON sdm.Department_ID = im.Issue_ID 
				LEFT JOIN SETUP_ITEM_CATEGORY_COA_MAPPING siccm ON siccm.Item_Group_Category_ID = inv.Category_ID and siccm.Branch_ID = @PropertyID
				LEFT JOIN SETUP_DEPARTMENT_COA_MAPPING sdcm ON sdcm.Department_ID = im.Issue_ID AND im.Document_ID= 3 and sdcm.Branch_ID = @PropertyID
				LEFT JOIN SETUP_DEPARTMENT_COA_MAPPING sdcm1 ON sdcm1.Department_ID = im.From_Department_ID AND im.Document_ID= 55 and sdcm1.Branch_ID = @PropertyID
				INNER JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = inv.Category_ID
				INNER JOIN SETUP_CATEGORY_MASTER scm1 ON scm1.Category_ID = scm.Root_Category_ID
					INNER JOIN SETUP_CATEGORY_MASTER scm2 ON scm2.Category_ID=  scm1.Root_Category_ID

				WHERE 1=1
				and im.Issue_Type = 'D'
				and im.Transaction_ID in (  select iTrunsaction_ID from @Trunsaction_ID)
				AND IM.Branch_ID = @PropertyID
				GROUP BY im.expenditure_type_id,siccm.Capex_COA_Code,siccm.Expense_COA_Code
				,siccm.Capex_COA_Title,sdcm.Department_COA_Code,scm1.Category_Name,scm.Category_Name
				,im.Transaction_ID,im.Issue_Date,Expense_COA_Title,sdm.Name,im.Document_ID,siccm.Inventory_COA_Code,siccm.Inventory_COA_Title
				,sdcm1.Department_COA_Code,scm2.Category_ID)

,GetConsumtionStoreReturnCR as (SELECT  CASE WHEN im.expenditure_type_id  = 1
										 THEN siccm.Capex_COA_Code
										ELSE
											 siccm.Expense_COA_Code END						AS 	'GL Code',

									   CASE WHEN im.expenditure_type_id  = 1
										 THEN siccm.Capex_COA_Title
										ELSE
											siccm.Expense_COA_Title END						AS 	'Account Title' 
									, sdcm.Department_COA_Code								AS 'T-Code1'
									, scm1.Category_Name									AS 'Comment 1 '
									, scm.Category_Name									AS 'Comment 2'
									, CASE WHEN im.Expenditure_Type_ID =  1
									  THEN siccm.Capex_COA_Title + ' '+ sdm.Name 
									  ELSE siccm.Expense_COA_Title + ' ' + sdm.Name end		AS 'Description'
									 ,rm.Transaction_ID										AS 'Transaction Reference'
									-- ,@Period												AS 'Period'
									,  DATEDIFF(month,@StartDate , IM.Issue_Date) + 1   AS 'Period'
									 ,@Employee_ID												AS 'Journal Source'
									 ,'Store Return'	AS 'Journal Type '
									 ,-sum(rd.Quantity *  rd.Unit_Price)						AS 'Amount'
									 ,format(im.Issue_Date	,'dd/MM/yyyy')										AS 'Transaction Date '
						  ,1   Ordering
				from ISSUE_MASTER im
				INNER JOIN ISSUE_DETAIL id ON im.Transaction_ID = id.Transaction_ID
				INNER JOIN RECEIPT_MASTER rm on rm.Issue_Note_Transaction_ID = im.Transaction_ID
				INNER JOIN RECEIPT_DETAIL rd on rd.Receipt_Master_ID=  rm.Receipt_Master_ID and id.item_id = rd.item_id
				INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID= rd.Item_ID
				INNER join SETUP_DEPARTMENT_MASTER sdm ON sdm.Department_ID = im.Issue_ID 
				LEFT JOIN SETUP_ITEM_CATEGORY_COA_MAPPING siccm ON siccm.Item_Group_Category_ID = inv.Category_ID and siccm.Branch_ID = @PropertyID
				LEFT JOIN SETUP_DEPARTMENT_COA_MAPPING sdcm ON sdcm.Department_ID = im.Issue_ID and sdcm.Branch_ID = @PropertyID
				INNER JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = inv.Category_ID
				INNER JOIN SETUP_CATEGORY_MASTER scm1 ON scm1.Category_ID = scm.Root_Category_ID
				INNER JOIN SETUP_CATEGORY_MASTER scm2 ON scm2.Category_ID=  scm1.Root_Category_ID
				
				WHERE 1=1
				and im.Issue_Type = 'D'
				and (im.Checked_By is not null and im.Checked_By <> '')
				and im.Branch_ID = @PropertyID
				and rm.DocumentTR_ID= 'Store Return'
				and im.Is_Active= 1
				AND RM.Branch_ID = @PropertyID
				and im.Transaction_ID in (  select iTrunsaction_ID from @Trunsaction_ID)
				GROUP BY im.expenditure_type_id,siccm.Capex_COA_Code,siccm.Expense_COA_Code
				,siccm.Capex_COA_Title,sdcm.Department_COA_Code,scm1.Category_Name,scm.Category_Name
				,im.Transaction_ID,im.Issue_Date,Expense_COA_Title,sdm.Name,im.Document_ID,scm2.Category_ID,rm.Transaction_ID)
					 ,FinalQuery as (	 SELECT *
											FROM GetDebitEntry dd
										 UNION ALL
										 select *
										 from GetDebitStoreReturnEntryDR
										 UNION ALL
										 SELECT *
											FROM GetConsumptionCreditEntry
											UNION ALL
											select *
											from GetConsumtionStoreReturnCR)
						 select [GL Code]
						 ,		[Account Title]
						 ,		[T-Code1],[Comment 1 ]
						 ,		[Comment 2]
						 ,		[Description]
						 ,		[Transaction Reference]
						 ,		CASE WHEN LEN(Period) = 1
								THEN @Year+'/'+ '00' + convert(Nvarchar(100),Period)
								ELSE @Year+'/'+ '0' + convert(Nvarchar(100),Period) END as Period 
						 ,		[Journal Source]
						 ,		[Journal Type ]
						 ,		Amount
						 ,		[Transaction Date ] 
						 into #FinalQuery
						 from FinalQuery  

						 Group by [GL Code],[Account Title],[T-Code1],[Comment 1 ],[Comment 2],[Description]
						 ,[Transaction Reference],Period,[Journal Source],[Journal Type ],Amount,[Transaction Date ] 
						-- Order by [Transaction Reference],Amount desc

						 SELECT *
						 FROM #FinalQuery
						 ORDER BY [Transaction Reference],Amount DESC

						UPDATE ISSUE_MASTER
						SET		Posted_In_GL = 1
						,		Posting_By = @Employee_ID
						,		Posting_Date = GETDATE()
						WHERE 1=1
						AND Transaction_ID IN (SELECT [Transaction Reference] FROM #FinalQuery)
						AND Branch_ID = @PropertyID

						DROP TABLE #FinalQuery
END