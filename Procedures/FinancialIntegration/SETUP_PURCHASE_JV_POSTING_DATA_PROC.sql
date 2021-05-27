IF OBJECTPROPERTY(OBJECT_ID('SETUP_PURCHASE_JV_POSTING_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SETUP_PURCHASE_JV_POSTING_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- For created category master data

AA = Azhar Ayub

<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001       13-02-2020       AA			Created.

</ChangeLog>
*******************************************************************************
*/
Create PROCEDURE [dbo].[SETUP_PURCHASE_JV_POSTING_DATA] 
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
,       @Purchase_Journal_Types Varchar(50)
,       @Tax_Journal_Types Varchar(50)
,	    @Supplier_Journal_Types  Varchar(50)
,       @Property_ID int
,       @LENGTH  INT,      @StartDate Datetime
  DECLARE @Trunsaction_ID Table
				(
						 iSNo               int IDENTITY(1,1)
					,    iTrunsaction_ID    Nvarchar(250)
					 
				)

				SELECT @Property_ID=  Branch_Id
				FROM SETUP_EMPLOYEE_PERSONAL_MASTER
				where Employee_ID=  @Employee_ID

				SELECT @Purchase_Journal_Types = Config_Value
				FROM Com_Config
				WHERE Config_Paramater ='Purchase'

				SELECT @Tax_Journal_Types = Config_Value
				FROM Com_Config
				WHERE Config_Paramater ='Tax'

				SELECT @Supplier_Journal_Types = Config_Value
				FROM Com_Config
				WHERE Config_Paramater ='Supplier'
				SELECT @StartDate=    Max(Start_Date)
				FROM SETUP_FINANCIAL_YEAR_MASTER

				DECLARE  @Transactions Table (iTransactionID nvarchar(100))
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


-- For Receipt CateogryWise Debit Data
   ;With GetReceiptData as (SELECT  siccm.Inventory_COA_Code					AS 'Account Code (COA)'
					       ,siccm.Inventory_COA_Title							AS 'Account Title'
						   ,scm1.Category_Name									AS 'COMMENT -1'
						   ,scm.Category_Name									AS 'COMMENT -2'
					       ,rm.Transaction_ID									AS 'COMMENT -3'
						   , sscm.Supplier_COA_Code +' - ' + ssm.Supplier_Name	AS 'Description'
						   ,CASE WHEN rm.InvoiceNo = '' OR rm.InvoiceNo IS NULL 
						    THEN rm.DeliveryChallanNo 
							ELSE ISNULL(rm.InvoiceNo,rm.DeliveryChallanNo) END  AS 'Transaction Reference'
					      , DATEDIFF(month,@StartDate , rm.Receipt_Date) + 1    AS 'Period'
						   ,@Employee_ID										AS 'Journal Source'
						   ,@Purchase_Journal_Types								AS 'Journal Type'
						   ,Sum(Total_Value)									AS 'Base Amount'
						   ,format(rm.invoicedate,'dd/MM/yyyy')					AS 'Invoice Date'
						   ,format(rm.receipt_date,'dd/MM/yyyy')				AS 'Transaction Date'
						   ,0													AS Ordering
					from RECEIPT_MASTER rm
					INNER JOIN RECEIPT_DETAIL rd					ON rm.Receipt_Master_ID  = rd.Receipt_Master_ID
					inner join  INVENTORY_setup_item_master inv		ON inv.Item_ID=  rd.item_ID
					INNER JOIN SETUP_CATEGORY_MASTER scm			ON scm.Category_ID = inv.Category_ID
					INNER JOIN SETUP_CATEGORY_MASTER scm1			ON scm1.Category_ID=  scm.Root_Category_ID
                    INNER JOIN Setup_Supplier_Master ssm			ON SSm.supplier_id = rm.Origin_ID and rm.Origin_Type = 'S'
					LEFT JOIN SETUP_ITEM_CATEGORY_COA_MAPPING siccm ON siccm.Item_Group_Category_ID = scm.Category_ID and siccm.Branch_ID = @Property_ID
					INNER JOIN SETUP_SUPPLIER_COA_MAPPING sscm	ON sscm.Supplier_ID  = rm.Origin_ID and sscm.Branch_ID = @Property_ID
					WHERE 1=1
					and rm.transaction_id in (select iTrunsaction_ID from @Trunsaction_ID)
					GROUP BY scm1.Category_Name,scm.Category_Name,rm.Transaction_ID,ssm.Supplier_Name
					,rm.InvoiceNo,rm.DeliveryChallanNo,rm.invoicedate,rm.receipt_date,siccm.Inventory_COA_Code,siccm.Inventory_COA_Title,sscm.Supplier_COA_Code)

-- For GSt Data debit entry
, GetGSTValues as (SELECT  stca.Tax_COA_Code												AS 'Account Code (COA)'
					       ,stca.Tax_COA_Title												AS 'Account Title'
						   ,CONVERT(Varchar(25),  ISNULL(stca.Tax_Rate,0))								AS  'COMMENT -1'
						   ,''																AS 'COMMENT -2'
					       ,rm.Transaction_ID												AS 'COMMENT -3'
						   ,sscm.Supplier_COA_Code +' - ' + ssm.Supplier_Name				AS 'Description'
						   ,CASE WHEN rm.InvoiceNo = '' OR rm.InvoiceNo IS NULL 
						    THEN rm.DeliveryChallanNo 
							ELSE ISNULL(rm.InvoiceNo,rm.DeliveryChallanNo) END AS 'Transaction Reference'
					       , DATEDIFF(month,@StartDate , rm.Receipt_Date) + 1   AS 'Period'
						   ,@Employee_ID													AS 'Journal Source'
						   ,@Tax_Journal_Types												AS 'Journal Type'
						   ,SUM(Total_Value) * stca.Tax_Rate / 100							AS 'Base Amount'
						   ,FORMAT(rm.invoicedate,'dd/MM/yyyy')								AS 'Invoice Date'
						   ,FORMAT(rm.receipt_date,'dd/MM/yyyy')							AS 'Transaction Date'
						   ,0													AS Ordering
					from RECEIPT_MASTER rm
					INNER JOIN RECEIPT_DETAIL rd					ON rm.Receipt_Master_ID  = rd.Receipt_Master_ID 
                    INNER JOIN SETUP_TAX_COA_MAPPING stca			ON stca.Tax_Rate = rd.GstTax  AND stca.Branch_ID= @Property_ID
					 INNER JOIN Setup_Supplier_Master ssm			ON SSm.supplier_id = rm.Origin_ID and rm.Origin_Type = 'S'
					  INNER JOIN SETUP_SUPPLIER_COA_MAPPING sscm	ON sscm.Supplier_ID  = rm.Origin_ID  AND sscm.Branch_ID= @Property_ID
					WHERE 1=1
					and rm.transaction_id in (select iTrunsaction_ID from @Trunsaction_ID)
					GROUP BY rm.Transaction_ID,ssm.Supplier_Name
					,rm.InvoiceNo,rm.DeliveryChallanNo,rm.invoicedate,rm.receipt_date,sscm.Supplier_COA_Code, stca.Tax_COA_Code,stca.Tax_COA_Title,stca.Tax_Rate )


					, GetPurchaseReturnDR as (SELECT   sscm.Supplier_COA_Code					AS 'Account Code (COA)'
									   ,ssm.Supplier_Name									AS 'Account Title'
									   ,''													AS  'COMMENT -1'
									   ,''													AS 'COMMENT -2'
									   ,im.Transaction_ID									AS 'COMMENT -3'
									   ,sscm.Supplier_COA_Code +' - ' + ssm.Supplier_Name	AS 'Description'
									   ,CASE WHEN rm.InvoiceNo = '' OR rm.InvoiceNo IS NULL 
										THEN rm.DeliveryChallanNo 
										ELSE ISNULL(rm.InvoiceNo,rm.DeliveryChallanNo) END  AS 'Transaction Reference'
									 , DATEDIFF(month,@StartDate , im.Issue_Date) + 1   AS 'Period'
									 ,@Employee_ID										AS 'Journal Source'
									   ,'PurchaseReturn'								    AS 'Journal Type'
									   ,SUM(ISNULL((ID.Quantity * ID.UnitPrice),0))               AS  'Base Amount'
									   ,FORMAT(rm.invoicedate,'dd/MM/yyyy')					AS 'Invoice Date'
									   ,FORMAT(rm.receipt_date,'dd/MM/yyyy')				AS 'Transaction Date'
										,0													AS Ordering
							from ISSUE_MASTER im
							INNER JOIN ISSUE_DETAIL ID					ON im.Transaction_ID		=	ID.Transaction_ID and  im.Document_ID=  7
							INNER JOIN SETUP_SUPPLIER_COA_MAPPING sscm	ON sscm.Supplier_ID			=	im.Issue_ID  and sscm.Branch_ID= @Property_ID
							INNER JOIN Setup_Supplier_Master ssm		ON SSm.supplier_id			=	im.Issue_ID and im.Issue_Type = 'S' 
							INNER JOIn RECEIPT_MASTER rm				ON rm.Transaction_ID		=	im.Receipt_Transaction_ID
							inner join RECEIPT_DETAIL rd on rd.Receipt_Master_ID = rm.Receipt_Master_ID and id.item_id = rd.item_id
							WHERE 1=1
							and rm.transaction_id in (select iTrunsaction_ID from @Trunsaction_ID)
							 
							and rm.Is_Active= 1
							and (im.Checked_By is not null and im.Checked_By <> '')
							and im.Is_Active = 1
							and im.Branch_ID=  @Property_ID
						    and im.Document_ID=  7
							GROUP BY rm.Transaction_ID,ssm.Supplier_Name
							,rm.InvoiceNo,rm.DeliveryChallanNo,im.Transaction_ID,rm.invoicedate,rm.receipt_date,sscm.Supplier_COA_Code,im.Issue_Date )
--For Supplier Credit single data 
, GetSupplierDetailForINV as (SELECT  sscm.Supplier_COA_Code							AS 'Account Code (COA)'
					       ,ssm.Supplier_Name									AS 'Account Title'
						   ,''													AS  'COMMENT -1'
						   ,''													AS 'COMMENT -2'
					       ,rm.Transaction_ID									AS 'COMMENT -3'
						   ,sscm.Supplier_COA_Code +' - ' + ssm.Supplier_Name	AS 'Description'
						   ,CASE WHEN rm.InvoiceNo = '' OR rm.InvoiceNo IS NULL 
						    THEN rm.DeliveryChallanNo 
							ELSE ISNULL(rm.InvoiceNo,rm.DeliveryChallanNo) END  AS 'Transaction Reference'
					     , DATEDIFF(month,@StartDate , rm.Receipt_Date) + 1   AS 'Period'
						   ,@Employee_ID										AS 'Journal Source'
						   ,@Supplier_Journal_Types								AS 'Journal Type'
						   ,-(SUM(Total_Value)) AS  'Base Amount'
						   ,FORMAT(rm.invoicedate,'dd/MM/yyyy')					AS 'Invoice Date'
						   ,FORMAT(rm.receipt_date,'dd/MM/yyyy')				AS 'Transaction Date'
						   ,1													AS Ordering
					from RECEIPT_MASTER rm
					INNER JOIN RECEIPT_DETAIL rd				ON rm.Receipt_Master_ID  = rd.Receipt_Master_ID 
                    INNER JOIN SETUP_SUPPLIER_COA_MAPPING sscm	ON sscm.Supplier_ID  = rm.Origin_ID  and sscm.Branch_ID= @Property_ID
					 INNER JOIN Setup_Supplier_Master ssm		ON SSm.supplier_id = rm.Origin_ID and rm.Origin_Type = 'S' 
                    LEFT JOIN SETUP_TAX_COA_MAPPING stca		ON stca.Tax_Rate = rd.GstTax  and stca.Branch_ID= @Property_ID
					WHERE 1=1
					and rm.transaction_id in (SELECT iTrunsaction_ID FROM @Trunsaction_ID)
					GROUP BY rm.Transaction_ID,ssm.Supplier_Name
					,rm.InvoiceNo,rm.DeliveryChallanNo,rm.invoicedate,rm.receipt_date,sscm.Supplier_COA_Code )

, GetSupplierDetailForGST as (SELECT  sscm.Supplier_COA_Code					AS 'Account Code (COA)'
					       ,ssm.Supplier_Name									AS 'Account Title'
						   ,''													AS  'COMMENT -1'
						   ,''													AS 'COMMENT -2'
					       ,rm.Transaction_ID									AS 'COMMENT -3'
						   ,sscm.Supplier_COA_Code +' - ' + ssm.Supplier_Name	AS 'Description'
						   ,CASE WHEN rm.InvoiceNo = '' OR rm.InvoiceNo IS NULL 
						    THEN rm.DeliveryChallanNo 
							ELSE ISNULL(rm.InvoiceNo,rm.DeliveryChallanNo) END  AS 'Transaction Reference'
					      , DATEDIFF(month,@StartDate , rm.Receipt_Date) + 1   AS 'Period'
						   ,@Employee_ID										AS 'Journal Source'
						   ,@Tax_Journal_Types								AS 'Journal Type'
						   ,-(SUM((Total_Value) * ISNULL(stca.Tax_Rate,0) / 100)) AS  'Base Amount'
						   ,FORMAT(rm.invoicedate,'dd/MM/yyyy')					AS 'Invoice Date'
						   ,FORMAT(rm.receipt_date,'dd/MM/yyyy')				AS 'Transaction Date'
						    ,1													AS Ordering
					from RECEIPT_MASTER rm
					INNER JOIN RECEIPT_DETAIL rd				ON rm.Receipt_Master_ID  = rd.Receipt_Master_ID 
                    INNER JOIN SETUP_SUPPLIER_COA_MAPPING sscm	ON sscm.Supplier_ID  = rm.Origin_ID  and sscm.Branch_ID= @Property_ID
					 INNER JOIN Setup_Supplier_Master ssm		ON SSm.supplier_id = rm.Origin_ID and rm.Origin_Type = 'S' 
                    INNER JOIN SETUP_TAX_COA_MAPPING stca		ON stca.Tax_Rate = rd.GstTax  and stca.Branch_ID= @Property_ID
					WHERE 1=1
					and rm.transaction_id in (SELECT iTrunsaction_ID FROM @Trunsaction_ID)
					GROUP BY rm.Transaction_ID,ssm.Supplier_Name
					,rm.InvoiceNo,rm.DeliveryChallanNo,rm.invoicedate,rm.receipt_date,sscm.Supplier_COA_Code )

,GetPurchaseReturnCr as (SELECT		siccm.Inventory_COA_Code					AS 'Account Code (COA)'
								   ,siccm.Inventory_COA_Title							AS 'Account Title'
								   ,scm1.Category_Name									AS 'COMMENT -1'
								   ,scm.Category_Name									AS 'COMMENT -2'
								   ,IM.Transaction_ID									AS 'COMMENT -3'
								   , sscm.Supplier_COA_Code +' - ' + ssm.Supplier_Name	AS 'Description'
								   ,CASE WHEN rm.InvoiceNo = '' OR rm.InvoiceNo IS NULL 
									THEN rm.DeliveryChallanNo 
									ELSE ISNULL(rm.InvoiceNo,rm.DeliveryChallanNo) END  AS 'Transaction Reference'
								  , DATEDIFF(month,@StartDate , rm.Receipt_Date) + 1    AS 'Period'
								   ,@Employee_ID										AS 'Journal Source'
								   ,'PurchaseReturn'								AS 'Journal Type'
								   ,-SUM(ISNULL((ID.Quantity * ID.UnitPrice),0)) AS  'Base Amount'
								   ,format(rm.invoicedate,'dd/MM/yyyy')					AS 'Invoice Date'
								   ,format(rm.receipt_date,'dd/MM/yyyy')				AS 'Transaction Date'
								    ,1													AS Ordering
						from ISSUE_MASTER IM
						INNER JOIN ISSUE_DETAIL ID						ON IM.Transaction_ID  = ID.Transaction_ID
						INNER JOIN RECEIPT_MASTER rm					ON       rm.Transaction_ID = im.Receipt_Transaction_ID
						INNER JOIN RECEIPT_DETAIL rd on rd.Receipt_Master_ID = rm.Receipt_Master_ID and id.item_id = rd.item_id
						INNER join  INVENTORY_setup_item_master inv		ON inv.Item_ID=  rd.item_ID
						INNER JOIN SETUP_CATEGORY_MASTER scm				ON scm.Category_ID = inv.Category_ID
						INNER JOIN SETUP_CATEGORY_MASTER scm1			ON scm1.Category_ID=  scm.Root_Category_ID
						INNER JOIN Setup_Supplier_Master ssm				ON SSm.supplier_id = rm.Origin_ID and rm.Origin_Type = 'S'
						LEFT JOIN SETUP_ITEM_CATEGORY_COA_MAPPING siccm ON siccm.Item_Group_Category_ID = scm.Category_ID and siccm.Branch_ID = @Property_ID
						INNER JOIN SETUP_SUPPLIER_COA_MAPPING sscm		ON sscm.Supplier_ID  = rm.Origin_ID and sscm.Branch_ID =@Property_ID
						WHERE 1=1
						and rm.transaction_id in (SELECT iTrunsaction_ID FROM @Trunsaction_ID)
						and rm.Is_Active= 1
						and (im.Checked_By is not null and im.Checked_By <> '')
						and im.Is_Active = 1
						and im.Branch_ID=  @Property_ID
						and im.Document_ID=  7
						GROUP BY scm1.Category_Name,scm.Category_Name,rm.Transaction_ID,ssm.Supplier_Name
						,rm.InvoiceNo,rm.DeliveryChallanNo,IM.Transaction_ID,rm.invoicedate,rm.receipt_date,siccm.Inventory_COA_Code,siccm.Inventory_COA_Title,sscm.Supplier_COA_Code)


		,FinalQuery as (	 SELECT *
							 FROM GetReceiptData dd
							 UNION ALL
							 SELECT *
							 FROM GetGSTValues
							 UNION ALL
							 SELECT *
							 FROM GetPurchaseReturnDR
							 UNION ALL
							 SELECT *
							 FROM GetSupplierDetailForINV
							 UNION ALL
							 SELECT *
							 FROM GetSupplierDetailForGST
							 UNION ALL
							 SELECT *
							 FROM GetPurchaseReturnCr)

					 select [Account Code (COA)],[Account Title],[COMMENT -1],[COMMENT -2],[COMMENT -3]
					 ,[Description],[Transaction Reference]
					 ,		CASE WHEN LEN(Period) = 1
								THEN @Year+'/'+ '00' + convert(Nvarchar(100),Period)
								ELSE @Year+'/'+ '0' + convert(Nvarchar(100),Period) END as Period 
					 
					 ,[Journal Source],[Journal Type],[Base Amount]
					 ,[Invoice Date],[Transaction Date],Ordering
					 into #FinalQuery
					 from FinalQuery
					 Group by [Account Code (COA)],[Account Title],[COMMENT -1],[COMMENT -2],[COMMENT -3]
					 ,[Description],[Transaction Reference],Period,[Journal Source],[Journal Type],[Base Amount],Ordering
					 ,[Invoice Date],[Transaction Date]
					-- Order by [COMMENT -3],[Journal Type]
					 
					 
					 select [Account Code (COA)],[Account Title],[COMMENT -1],[COMMENT -2],[COMMENT -3]
					 ,[Description],[Transaction Reference]
					 ,		CASE WHEN LEN(Period) = 1
								THEN @Year+'/'+ '00' + convert(Nvarchar(100),Period)
								ELSE @Year+'/'+ '0' + convert(Nvarchar(100),Period) END as Period 
					 
					 ,[Journal Source],[Journal Type],[Base Amount]
					 ,[Invoice Date],[Transaction Date]
					 from #FinalQuery
					 Order by [COMMENT -3],[Journal Type],Ordering

					 UPDATE RECEIPT_MASTER
					 SET Posted_In_GL= 1,posting_by = @Employee_ID,posting_date = getdate()
					 WHERE 1=1
					 AND transaction_id in (SELECT distinct [COMMENT -3] FROM #FinalQuery)

					 DROP TABLE #FinalQuery
					 
END