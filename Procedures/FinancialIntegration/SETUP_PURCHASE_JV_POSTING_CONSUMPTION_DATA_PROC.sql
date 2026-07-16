IF OBJECTPROPERTY(OBJECT_ID('SETUP_PURCHASE_JV_POSTING_CONSUMPTION_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SETUP_PURCHASE_JV_POSTING_CONSUMPTION_DATA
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
CREATE PROCEDURE [dbo].[SETUP_PURCHASE_JV_POSTING_CONSUMPTION_DATA]
(
	@Transaction_ID AS NVARCHAR(MAX),
	@Employee_ID	AS INT
)
AS
BEGIN
DECLARE --@Year					as Varchar(5)
 		@Month					as Varchar(5)
,		@CurrentMonth			as Varchar(5)
,		@Period					as Varchar(50)
,       @Purchase_Journal_Types Varchar(50)
,       @Tax_Journal_Types		Varchar(50)
,	    @Supplier_Journal_Types Varchar(50)
,       @Property_ID			int
,       @LENGTH					INT,      
        @StartDate				Datetime
,       @Property_Code		Nvarchar(100),@tState varchar(max)
,       @Prefix             NVarchar(100)
	BEGIN TRY
		 BEGIN
		   BEGIN TRANSACTION


  DECLARE @Trunsaction_ID Table
				(
						 iSNo               int IDENTITY(1,1)
					,    iTrunsaction_ID    Nvarchar(250)
					 
				)

				SELECT @Property_ID=  Branch_Id
				FROM SETUP_EMPLOYEE_PERSONAL_MASTER
				where Employee_ID=  @Employee_ID

				select @Property_Code = COA_ID,@Prefix = Prefix
				from SETUP_BRANCH_MASTER
				where Branch_ID= @Property_ID

				
			 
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


					--SELECT @Year =Max(Year(start_date))  
					--FROM SETUP_FINANCIAL_YEAR_MASTER 
					
					--SELECT @Month =Max(month(start_date))  
					--FROM SETUP_FINANCIAL_YEAR_MASTER 

-- For Receipt CateogryWise Debit Data
  
;With GetReceiptData as (	
   
								SELECT DISTINCT
							
								RM.Transaction_ID																	AS 'DocumentNumber'
							
							,	ROW_NUMBER () OVER(Partition by rm.Transaction_ID ORDER BY SCM.Category_ID ASC)									AS 'DocumentSerial'							
							,	CASE WHEN (RM.DocumentTR_ID	='Department Transfer'  OR RM.DocumentTR_ID	='Store Return')
										THEN 'Issue Return' 
										ELSE 'Receipt' END 															AS 'DocumentType'
																						
							,	FORMAT(rm.receipt_date,N'yyyy-MM-dd')														AS 'DocumentDate'
							,	1																					AS 'IsItemRecord'
							,	0																					AS 'IsTaxRecord'
							,	ISNULL(ssm.COA_ID,map.Supplier_COA_Code)											AS 'SupplierCode'
							,	FORMAT(GETDATE(),N'yyyyMM')															AS 'INVCCYYMM'
						    ,	Case WhEn RM.InvoiceNo = '' OR RM.InvoiceNo IS NULL
							   Then  rm.DeliveryChallanNo ELSE RM.InvoiceNo END										AS 'BillNumber'
							,	ISNULL(FORMAT(RM.InvoiceDate,N'yyyy-MM-dd'),'')										AS 'BillDate'
							,	''																					AS 'StoreCode'
							,	scm.Category_Code																	AS 'ItemCode'
							,	''																					AS 'SubCode'
							,	scm.Category_Name																	AS 'ItemName'							
							,	''																					AS 'HSNCode'
							,	scm.Category_Code																	AS 'ItemGroup'
							,	scm.Category_Name																	AS 'ItemGroupName'

							,	''																					AS 'CostCenterCode'
							,	FORMAT(rm.receipt_date,'yyyy-MM-dd')												AS 'GRNDate'
							,	RM.Transaction_ID																	AS 'GRNNumber'
							,   ''																					AS 'BatchNumber'
							,   ''																					AS 'ExpiryDate'
							,   STUFF((
											SELECT top 1 ','+ POM.Transaction_ID
											FROM  RECEIPT_SOURCE_DETAIL rsd
											LEFT JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = rsd.PO_ID															
											WHERE 1=1
											AND rsd.Receipt_Master_ID = rm.Receipt_Master_ID
											AND POM.Status_ID <> 3
											ORDER BY POM.Transaction_ID
											FOR XML PATH('')
											),1,1,'')																AS 'PONumber'
							, ''																					AS 'POSerial'
							,	1																					AS 'INVQuantity'
							,	Convert(Decimal(18,3),SUM(RD.Quantity * RD.Unit_Price))													AS 'Rate'
							,	Convert(Decimal(18,3),SUM(RD.Quantity * RD.Unit_Price))													AS 'ItemValue'
							,	''																					AS 'TaxStructure'
							,	'PKR'																				AS 'TransactionCurrency'
							,	1																					AS 'TransactionExchangeRate'
							,	Convert(Decimal(18,3),SUM(RD.Quantity * RD.Unit_Price))													AS 'TransactionRate'
							,	Convert(Decimal(18,3),SUM(RD.Quantity * RD.Unit_Price))													AS 'TransactionValue'
							,   ''																					AS 'ITCApplicable'
							,	CASE WHEN SE.Expenditure_Type_ID = 1
								THEN 1
								ELSE 0
								END																					AS 'IsCaptialGoods'
							,	'0'																					AS 'TaxCode'
							,	0.00																				AS 'TaxableAmount'
							,	0																					AS 'CalculationType'
							,	0.00																				AS 'TaxPercentage'
							,	0.00																				AS 'TransactionTaxAmount'
							,	''																			        AS 'TaxType'
							,	1																					AS 'IsExempted'
							,	'Regular'																			AS 'PJVType' 
							,   0 orderby 
								FROM RECEIPT_MASTER rm
								INNER JOIN RECEIPT_DETAIL rd						ON rm.Receipt_Master_ID			=		rd.Receipt_Master_ID
								INNER JOIN INVENTORY_setup_item_master inv			ON inv.Item_ID					=		rd.item_ID
								INNER JOIN SETUP_CATEGORY_MASTER scm				ON scm.Category_ID				=		inv.Category_ID	
								
								INNER JOIN SETUP_EXPENDITURE_TYPE SE				ON SE.Expenditure_Type_ID		=		inv.Expenditure_Type_ID
								LEFT join setup_supplier_master ssm on             ssm.Supplier_ID					= rm.Origin_ID and Origin_Type= 'S'
								LEFT JOIN SETUP_ONE_TIME_SUPPLIER_COA_MAPPING map on map.Supplier_ID = rm.Origin_ID and rm.Branch_ID= map.branch_id
								WHERE 1=1
							  	and rm.Transaction_ID in (select iTrunsaction_ID from @Trunsaction_ID)
								and (rm.Is_IDs_Posted IS NULL OR rm.Is_IDs_Posted = 0)
				                and rm.Is_Active = 1
								GROUP BY  
										rm.Transaction_ID
									,	RM.DocumentTR_ID
									,	ssm.COA_ID
									,	rm.InvoiceNo
									,	rm.InvoiceDate
									,	scm.Category_Code
									,	scm.Category_Name
									,	rm.Receipt_Date
									,	RM.Receipt_Master_ID
									,	SE.Expenditure_Type_ID
									,	SCM.Category_ID
									,   rm.DeliveryChallanNo,map.Supplier_COA_Code
							)

, GetPurchaseReturnValues as (
								Select DISTINCT
							
								RM.Transaction_ID																	AS 'DocumentNumber'
							
							,	ROW_NUMBER () OVER(Partition by rm.Transaction_ID ORDER BY SCM.Category_ID ASC)									AS 'DocumentSerial'							
							,	'Receipt Return'																AS 'DocumentType'
																						
							,	FORMAT(rm.receipt_date,N'yyyy-MM-dd')														AS 'DocumentDate'
							,	1																					AS 'IsItemRecord'
							,	0																					AS 'IsTaxRecord'
							,	ISNULL(ssm.COA_ID,map.Supplier_COA_Code)																AS 'SupplierCode'
							,	FORMAT(GETDATE(),N'yyyyMM')															AS 'INVCCYYMM'
						    ,	Case WhEn RM.InvoiceNo = '' OR RM.InvoiceNo IS NULL
							   Then  rm.DeliveryChallanNo ELSE RM.InvoiceNo END										AS 'BillNumber'
							,	ISNULL(FORMAT(RM.InvoiceDate,N'yyyy-MM-dd'),'')										AS 'BillDate'
							,	''																					AS 'StoreCode'
							,	scm.Category_Code																	AS 'ItemCode'
							,	''																					AS 'SubCode'
							,	scm.Category_Name																	AS 'ItemName'							
							,	''																					AS 'HSNCode'
							,	scm.Category_Code																	AS 'ItemGroup'
							,	scm.Category_Name																	AS 'ItemGroupName'

							,	''																					AS 'CostCenterCode'
							,	FORMAT(rm.receipt_date,'yyyy-MM-dd')												AS 'GRNDate'
							,	RM.Transaction_ID																	AS 'GRNNumber'
							,   ''																					AS 'BatchNumber'
							,   ''																					AS 'ExpiryDate'
							,   STUFF((
											SELECT top 1 ','+ POM.Transaction_ID
											FROM  RECEIPT_SOURCE_DETAIL rsd
											LEFT JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = rsd.PO_ID															
											WHERE 1=1
											AND rsd.Receipt_Master_ID = rm.Receipt_Master_ID
											AND POM.Status_ID <> 3
											ORDER BY POM.Transaction_ID
											FOR XML PATH('')
											),1,1,'')																AS 'PONumber'
							, ''																					AS 'POSerial'
							,	1																					AS 'INVQuantity'
							,	Convert(Decimal(18,3),SUM(id.Quantity * id.UnitPrice))													AS 'Rate'
							,	Convert(Decimal(18,3),SUM(id.Quantity * id.UnitPrice))													AS 'ItemValue'
							,	''																					AS 'TaxStructure'
							,	'PKR'																				AS 'TransactionCurrency'
							,	1																					AS 'TransactionExchangeRate'
							,	Convert(Decimal(18,3),SUM(id.Quantity * id.UnitPrice))													AS 'TransactionRate'
							,	Convert(Decimal(18,3),SUM(id.Quantity * id.UnitPrice))													AS 'TransactionValue'
							,   ''																					AS 'ITCApplicable'
							,	CASE WHEN SE.Expenditure_Type_ID = 1
								THEN 1
								ELSE 0
								END																					AS 'IsCaptialGoods'
							,	'0'																					AS 'TaxCode'
							,	0.00																				AS 'TaxableAmount'
							,	0																					AS 'CalculationType'
							,	0.00																				AS 'TaxPercentage'
							,	0.00																				AS 'TransactionTaxAmount'
							,	''																			        AS 'TaxType'
							,	1																					AS 'IsExempted'
							,	'Regular'																			AS 'PJVType' 
							,   0 orderby 
								from RECEIPT_MASTER rm
								inner join RECEIPT_DETAIL rd on rm.Receipt_Master_ID= rd.Receipt_Master_ID
								INNER JOIN INVENTORY_setup_item_master inv			ON inv.Item_ID					=		rd.item_ID
								INNER JOIN SETUP_CATEGORY_MASTER scm				ON scm.Category_ID				=		inv.Category_ID	
								
								INNER JOIN SETUP_EXPENDITURE_TYPE SE				ON SE.Expenditure_Type_ID		=		inv.Expenditure_Type_ID
								LEFT join setup_supplier_master ssm on             ssm.Supplier_ID					= rm.Origin_ID and Origin_Type= 'S'
								LEFT JOIN SETUP_ONE_TIME_SUPPLIER_COA_MAPPING map on map.Supplier_ID = rm.Origin_ID and rm.Branch_ID= map.branch_id
								INNER JOIN ISSUE_MASTER im ON im.Receipt_Transaction_ID = rm.Transaction_ID
								inner join ISSUE_DETAIL id on id.Transaction_ID = im.Transaction_ID and id.Item_ID = rd.Item_ID
								WHERE 1=1
							  	and rm.Transaction_ID in (select iTrunsaction_ID from @Trunsaction_ID)
								and (rm.Is_IDs_Posted IS NULL OR rm.Is_IDs_Posted = 0)
				                and rm.Is_Active = 1
								GROUP BY  
										rm.Transaction_ID
									,	RM.DocumentTR_ID
									,	ssm.COA_ID
									,	rm.InvoiceNo
									,	rm.InvoiceDate
									,	scm.Category_Code
									,	scm.Category_Name
									,	rm.Receipt_Date
									,	RM.Receipt_Master_ID
									,	SE.Expenditure_Type_ID
									,	SCM.Category_ID
									,   rm.DeliveryChallanNo,map.Supplier_COA_Code
								)


,	GetReceiptGSTValue AS
					(
								SELECT
							 	rm.Transaction_ID																	AS 'DocumentNumber'
							--,	ROW_NUMBER () OVER(PARTITION BY RM.Transaction_ID ORDER BY RM.Transaction_ID ASC)	AS 'DocumentSerial'							
							,	ROW_NUMBER () OVER(Partition by rm.Transaction_ID  ORDER BY SCM.Category_ID ASC)									AS 'DocumentSerial'							
							,	CASE WHEN RM.DocumentTR_ID	='Department Transfer'  OR RM.DocumentTR_ID	='Store Return'
										THEN 'Issue Return' 
										ELSE 'Receipt' END 															AS 'DocumentType'
							,	FORMAT(rm.receipt_date,N'yyyy-MM-dd')														AS 'DocumentDate'
							,	0																					AS 'IsItemRecord'
							,	1																					AS 'IsTaxRecord'
							,	ISNULL(ssm.COA_ID,map.Supplier_COA_Code)											AS 'SupplierCode'
							,	FORMAT(GETDATE(),N'yyyyMM')															AS 'INVCCYYMM'
						   ,	Case WhEn RM.InvoiceNo = '' OR RM.InvoiceNo IS NULL
							   Then  rm.DeliveryChallanNo ELSE RM.InvoiceNo END										AS 'BillNumber'
							,	ISNULL(FORMAT(RM.InvoiceDate,N'yyyy-MM-dd'),'')										AS 'BillDate'
							,	''																					AS 'StoreCode'
							,	SCM.Category_Code																	AS 'ItemCode'
							,	''																					AS 'SubCode'
							,	SCM.Category_Name																	AS 'ItemName'							
							,	''																					AS 'HSNCode'
							,	SCM.Category_Code																	AS 'ItemGroup'
							,	SCM.Category_Name																	AS 'ItemGroupName'
							,	''																				AS 'CostCenterCode'
							,	FORMAT(RM.Receipt_Date,N'yyyy-MM-dd')													AS 'GRNDate'
							,	RM.Transaction_ID																	AS 'GRNNumber'
							,   ''																					AS 'BatchNumber'
							,   ''																					AS 'ExpiryDate'
							,   STUFF((
											SELECT top 1 ','+  POM.Transaction_ID
											FROM  RECEIPT_SOURCE_DETAIL RSD
											LEFT JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = RSD.PO_ID															
											WHERE 1=1
											AND RSD.Receipt_Master_ID = rm.Receipt_Master_ID
											AND Status_ID <> 3
											ORDER BY POM.Transaction_ID
											FOR XML PATH('')
											),1,1,'')																AS 'PONumber'
							, ''																					AS 'POSerial'
							,	1																					AS 'INVQuantity'
							,	Convert(Decimal(18,3),SUM(RD.Quantity * RD.Unit_Price))													AS 'Rate'
							,	Convert(Decimal(18,3),SUM(RD.Quantity * RD.Unit_Price))													AS 'ItemValue'
							,	''																					AS 'TaxStructure'
							,	'PKR'																				AS 'TransactionCurrency'
							,	1																					AS 'TransactionExchangeRate'
							,	SUM(RD.Quantity * RD.Unit_Price)													AS 'TransactionRate'
							,	SUM(RD.Quantity * RD.Unit_Price)													AS 'TransactionValue'
							,   ''																					AS 'ITCApplicable'
							,	CASE WHEN ISM.Expenditure_Type_ID = 1
								THEN 1
								ELSE 0
								END																					AS 'IsCaptialGoods' 
							,	'GST'																				AS 'TaxCode'
							,	CASE WHEN ISNULL(RD.GstTax,0) <> 0
								THEN SUM(RD.Quantity * RD.Unit_Price) END											AS 'TaxableAmount'
							,	0																					AS 'CalculationType'
							,	ISNULL(RD.GstTax,0.00)																AS 'TaxPercentage'
							,	CASE WHEN ISNULL(RD.GstTax,0) <> 0  THEN
								SUM(rd.Quantity * rd.Unit_Price) * ISNULL(RD.GstTax,0) / 100	END					AS 'TransactionTaxAmount'
							,	'Sales Tax'																			AS 'TaxType'
							,	1																					AS 'IsExempted'
							,	'Regular'																			AS 'PJVType' 
							 ,   0 orderby
								FROM RECEIPT_MASTER RM
								INNER JOIN RECEIPT_DETAIL RD									ON rm.Receipt_Master_ID			=		RD.Receipt_Master_ID 
								INNER JOIN SETUP_TAX_COA_MAPPING STCA							ON STCA.Tax_Rate				=		RD.GstTax and STCA.Branch_ID=  @Property_ID					 								
								--LEFT JOIN SETUP_SUPPLIER_COA_MAPPING sscm						ON sscm.Supplier_ID				=		rm.Origin_ID	 and sscm.Branch_ID=  @Property_ID AND rm.Origin_Type = 'S'			 
								INNER JOIN INVENTORY_setup_item_master ISM						ON ISM.Item_ID					=		RD.Item_ID
								INNER JOIN SETUP_CATEGORY_MASTER SCM							ON SCM.Category_ID				=		ISM.Category_ID			
								LEFT join setup_supplier_master ssm on             ssm.Supplier_ID					= rm.Origin_ID and Origin_Type= 'S'
								LEFT JOIN SETUP_ONE_TIME_SUPPLIER_COA_MAPPING map on map.Supplier_ID = rm.Origin_ID and rm.Branch_ID= map.branch_id
								--LEFT	join SETUP_DEPARTMENT_COA_MAPPING sdcm      ON sdcm.Department_ID           =       rm.Origin_ID and rm.Origin_Type = 'D'  		 and sscm.Branch_ID=  @Property_ID		
								WHERE 1=1
								and rm.Is_Active =1
								and rm.Transaction_ID in (select iTrunsaction_ID from @Trunsaction_ID)
								and (rm.Is_IDs_Posted IS NULL OR rm.Is_IDs_Posted = 0)
								GROUP BY 
								RM.Transaction_ID							
							,	RM.InvoiceNo
							,	RM.DeliveryChallanNo
							,	RM.InvoiceDate
							,	RM.Receipt_Date
							,	ssm.COA_ID
							,	stca.Tax_COA_Code							 
							,	RM.DocumentTR_ID
							,	RM.Make_Date
							,	SCM.Category_Code
							,	SCM.Category_Name
							,	RM.Receipt_Date
							,	RM.Receipt_Master_ID
							,	ISM.Expenditure_Type_ID 
							,	RD.GstTax
							,	SCM.Category_ID,map.Supplier_COA_Code
						 
					)
,	GetIssueNoteValues AS
					(
								SELECT 
								
								IM.Transaction_ID									AS 'DocumentNumber'							
							,	ROW_NUMBER () OVER(Partition by im.Transaction_ID ORDER BY SCM.Category_ID ASC)    AS 'DocumentSerial'							
							,	CASE WHEN IFM.Name	= 'Department Transfer' OR 	IFM.Name = 'Issue'  
							    THEN 'Issue'
								ELSE 'Receipt Return' END                           AS 'DocumentType'
																
							,	ISNULL(FORMAT(im.Issue_Date,N'yyyy-MM-dd'),'')			AS 'DocumentDate'
							,	1													AS 'IsItemRecord'
							,	0													AS 'IsTaxRecord'
							,	''													AS 'SupplierCode'
							,	ISNULL(FORMAT(GETDATE(),N'yyyyMM'),'')				AS 'INVCCYYMM'
							,	''													AS 'BillNumber'
							,	''													AS 'BillDate'
							,	''													AS 'StoreCode'
							,	scm.Category_Code									AS 'ItemCode'
							,	''													AS 'SubCode'
							,	scm.Category_Name									AS 'ItemName'							
							,	''													AS 'HSNCode'
							,	scm.Category_Code									AS 'ItemGroup'
							,	scm.Category_Name									AS 'ItemGroupName'
							,	ISNULL(sdm.DeptCode,'')								AS 'CostCenterCode'
							,	ISNULL(FORMAT(im.Issue_Date,N'yyyy-MM-dd'),'')		AS 'GRNDate'
							,	''													AS 'GRNNumber'
							,   ''													AS 'BatchNumber'
							,   ''													AS 'ExpiryDate'
							,	''													AS 'PONumber'
							,   ''													AS 'POSerial'
							,	1													AS 'INVQuantity'
							,	Convert(Decimal(18,3),SUM(ID.Quantity * ID.UnitPrice))						AS 'Rate'
							,	Convert(Decimal(18,3),SUM(ID.Quantity * ID.UnitPrice))						AS 'ItemValue'
							,	''													AS 'TaxStructure'
							,	'PKR'												AS 'TransactionCurrency'
							,	1													AS 'TransactionExchangeRate'
							,	Convert(Decimal(18,3),SUM(ID.Quantity * ID.UnitPrice))						AS 'TransactionRate'
							,	Convert(Decimal(18,3),SUM(ID.Quantity * ID.UnitPrice))						AS 'TransactionValue'
							,   ''													AS 'ITCApplicable'
							,	CASE WHEN SE.Expenditure_Type_ID = 1
								THEN 1
								ELSE 0
								END													AS 'IsCaptialGoods'
							,	'0'													AS 'TaxCode'
							,	0.00												AS 'TaxableAmount'
							,	0													AS 'CalculationType'
							,	0.00												AS 'TaxPercentage'
							,	0.00												AS 'TransactionTaxAmount'
							,	''													AS 'TaxType'
							,	1													AS 'IsExempted'
							,	'Regular'											AS 'PJVType'
							 ,   1 orderby								
								FROM ISSUE_MASTER IM
								INNER JOIN ISSUE_DETAIL ID							ON IM.Transaction_ID			=		ID.Transaction_ID
								INNER JOIN INVENTORY_setup_item_master inv			ON inv.Item_ID					=		ID.Item_ID
								INNER JOIN SETUP_CATEGORY_MASTER scm				ON scm.Category_ID				=		inv.Category_ID																
								LEFT JOIN SETUP_DEPARTMENT_MASTER sdm 				ON sdm.Department_ID			=		IM.Issue_ID				AND IM.Issue_Type	=	'D'							
								INNER JOIN SETUP_EXPENDITURE_TYPE SE				ON SE.Expenditure_Type_ID		=		inv.Expenditure_Type_ID																
								INNER JOIN INVENTORY_setup_form_master IFM			ON IFM.Form_ID					=		IM.Document_ID
								
								WHERE 1=1
								and im.Transaction_ID  in (select iTrunsaction_ID from @Trunsaction_ID)
								and (im.Is_IDs_Posted IS NULL OR im.Is_IDs_Posted  = 0)
								and im.Is_Active =  1
								GROUP BY 
								scm.Category_Name
							,	IM.Transaction_ID
							,	IM.Issue_Date							
							,	IFM.Name
							,	SE.Expenditure_Type_ID
							,	scm.Category_Code
							,   SCM.Category_ID ,sdm.DeptCode

					)
	   ,GetStoreReturn as (
						SELECT 
								
								IM.Transaction_ID									AS 'DocumentNumber'							
							,	ROW_NUMBER () OVER(Partition by im.Transaction_ID ORDER BY SCM.Category_ID ASC)    AS 'DocumentSerial'							
							,	'Issue Return'                         AS 'DocumentType'
																
							,	ISNULL(FORMAT(im.Issue_Date,N'yyyy-MM-dd'),'')			AS 'DocumentDate'
							,	1													AS 'IsItemRecord'
							,	0													AS 'IsTaxRecord'
							,	''													AS 'SupplierCode'
							,	ISNULL(FORMAT(GETDATE(),N'yyyyMM'),'')				AS 'INVCCYYMM'
							,	''													AS 'BillNumber'
							,	''													AS 'BillDate'
							,	''													AS 'StoreCode'
							,	scm.Category_Code									AS 'ItemCode'
							,	''													AS 'SubCode'
							,	scm.Category_Name									AS 'ItemName'							
							,	''													AS 'HSNCode'
							,	scm.Category_Code									AS 'ItemGroup'
							,	scm.Category_Name									AS 'ItemGroupName'
							,	ISNULL(sdm.DeptCode,'')								AS 'CostCenterCode'
							,	ISNULL(FORMAT(im.Issue_Date,N'yyyy-MM-dd'),'')		AS 'GRNDate'
							,	''													AS 'GRNNumber'
							,   ''													AS 'BatchNumber'
							,   ''													AS 'ExpiryDate'
							,	''													AS 'PONumber'
							,   ''													AS 'POSerial'
							,	1													AS 'INVQuantity'
							,	Convert(Decimal(18,3),SUM(rd.Quantity * rd.Unit_Price))						AS 'Rate'
							,	Convert(Decimal(18,3),SUM(rd.Quantity * rd.Unit_Price))						AS 'ItemValue'
							,	''													AS 'TaxStructure'
							,	'PKR'												AS 'TransactionCurrency'
							,	1													AS 'TransactionExchangeRate'
							,	Convert(Decimal(18,3),SUM(rd.Quantity * rd.Unit_Price))						AS 'TransactionRate'
							,	Convert(Decimal(18,3),SUM(rd.Quantity * rd.Unit_Price))						AS 'TransactionValue'
							,   ''													AS 'ITCApplicable'
							,	CASE WHEN SE.Expenditure_Type_ID = 1
								THEN 1
								ELSE 0
								END													AS 'IsCaptialGoods'
							,	'0'													AS 'TaxCode'
							,	0.00												AS 'TaxableAmount'
							,	0													AS 'CalculationType'
							,	0.00												AS 'TaxPercentage'
							,	0.00												AS 'TransactionTaxAmount'
							,	''													AS 'TaxType'
							,	1													AS 'IsExempted'
							,	'Regular'											AS 'PJVType'
							 ,   1 orderby								
								FROM ISSUE_MASTER IM
								INNER JOIN ISSUE_DETAIL ID							ON IM.Transaction_ID			=		ID.Transaction_ID
								INNER JOIN INVENTORY_setup_item_master inv			ON inv.Item_ID					=		ID.Item_ID
								INNER JOIN SETUP_CATEGORY_MASTER scm				ON scm.Category_ID				=		inv.Category_ID																
								LEFT JOIN SETUP_DEPARTMENT_MASTER sdm 				ON sdm.Department_ID			=		IM.Issue_ID				AND IM.Issue_Type	=	'D'							
								INNER JOIN SETUP_EXPENDITURE_TYPE SE				ON SE.Expenditure_Type_ID		=		inv.Expenditure_Type_ID																
								INNER JOIN INVENTORY_setup_form_master IFM			ON IFM.Form_ID					=		IM.Document_ID
								INNER JOIN RECEIPT_MASTER rm						on rm.Issue_Note_Transaction_ID = im.Transaction_ID
								inner join RECEIPT_DETAIL rd on rd.Receipt_Master_ID =  rm.Receipt_Master_ID and rd.item_id = id.Item_ID
								WHERE 1=1
								and im.Transaction_ID  in (select iTrunsaction_ID from @Trunsaction_ID)
								and (im.Is_IDs_Posted IS NULL OR im.Is_IDs_Posted  = 0)
								and im.Is_Active =  1
								GROUP BY 
								scm.Category_Name
							,	IM.Transaction_ID
							,	IM.Issue_Date							
							,	IFM.Name
							,	SE.Expenditure_Type_ID
							,	scm.Category_Code
							,   SCM.Category_ID ,sdm.DeptCode
	   
							)
				,FinalQuery AS (	
				
							   
								SELECT *
								FROM GetReceiptData dd
								UNION ALL
								select *
								from GetPurchaseReturnValues
								UNION ALL
								SELECT *
								FROM GetReceiptGSTValue rgst
								UNION ALL
								SELECT *
								FROM GetIssueNoteValues inv
								 UNION ALL
								 SELECT *
								 FROM GetStoreReturn
						)
						

							 SELECT 
							 		DocumentNumber
							 ,		DocumentSerial
							 ,		DocumentType
							 ,		DocumentDate as DocumentDate
							 ,		IsItemRecord
							 ,		IsTaxRecord
							 ,		SupplierCode
							 ,		INVCCYYMM
							 ,		BillNumber
							 ,		BillDate as BillDate
							 ,		StoreCode
							 ,		'''' + ItemCode as ItemCode
							 ,		SubCode
							 ,		ItemName
							 ,		HSNCode
							 ,		'''' + ItemGroup  as ItemGroup
							 ,		ItemGroupName
							 ,		CostCenterCode
							 ,		GRNDate as GRNDate
							 ,		GRNNumber
							 ,      BatchNumber
							 ,      ExpiryDate
							 ,      PONumber
							 ,		POSerial
							 ,		INVQuantity
							 ,      Rate
							 ,      ItemValue
							 ,		TaxStructure
							 ,		TransactionCurrency
							 ,		TransactionExchangeRate
							 ,      TransactionRate
							 ,		TransactionValue
							 ,      ITCApplicable
							 ,      IsCaptialGoods
							 ,		TaxCode
							 ,		TaxableAmount
							 ,		CalculationType
							 ,		TaxPercentage
							 ,		TransactionTaxAmount
							 ,		TaxType
							 ,		IsExempted
							 ,		PJVType
							 ,      orderby
							      into #FinalQuery
							 FROM FinalQuery
							 where 1=1
							 and TaxCode is not null
							 ORDER BY orderby,DocumentNumber,IsTaxRecord


							 select DocumentNumber
							 ,		DocumentSerial
							 ,		DocumentType
							 ,		DocumentDate as DocumentDate
							 ,		IsItemRecord
							 ,		IsTaxRecord
							 ,		SupplierCode
							 ,		INVCCYYMM
							 ,		BillNumber
							 ,		BillDate as BillDate
							 ,		StoreCode
							 ,		'' + ItemCode as ItemCode
							 ,		SubCode
							 ,		ItemName
							 ,		HSNCode
							 ,		'' + ItemGroup  as ItemGroup
							 ,		ItemGroupName
							 ,		CostCenterCode
							 ,		GRNDate as GRNDate
							 ,		GRNNumber
							 ,      BatchNumber
							 ,      ExpiryDate
							 ,      PONumber
							 ,		POSerial
							 ,		INVQuantity
							 ,      Convert(Decimal(18,2), Rate) Rate
							 ,      Convert(Decimal(18,2), ItemValue) ItemValue 
							 ,		TaxStructure
							 ,		TransactionCurrency
							 ,		TransactionExchangeRate
							 ,      Convert(Decimal(18,2), TransactionRate)  as TransactionRate
							 ,		Convert(Decimal(18,2), TransactionValue)as TransactionValue
							 ,      ITCApplicable
							 ,      IsCaptialGoods
							 ,		TaxCode
							 ,		TaxableAmount
							 ,		CalculationType
							 ,		TaxPercentage
							 ,		Convert(Decimal(18,2), TransactionTaxAmount)as TransactionTaxAmount 
							 ,		TaxType
							 ,		IsExempted
							 ,		PJVType
							 from #FinalQuery
							 ORDER BY orderby,DocumentNumber,DocumentSerial,IsTaxRecord

							 select  'PmsCustCode'  'DocumentNumber'
						     ,		 @Property_Code      DocumentSerial       
						     ,	''	'DocumentType'
							 ,	''	'DocumentDate'
							 ,	''	'IsItemRecord'
							 ,	''	'IsTaxRecord'
							 ,	''	'SupplierCode'
							 ,	''	'INVCCYYMM'
							 ,	''	'BillNumber'
							 ,	''	'BillDate'
							 ,	''	'StoreCode'
							 ,	''	'ItemCode'
							 ,	''	'SubCode'
							 ,	''	'ItemName'
							 ,	''	'HSNCode'
							 ,	''	'ItemGroup'
							 ,	''	'ItemGroupName'
							 ,	''	'CostCenterCode'
							 ,	''	'GRNDate'
							 ,	''	'GRNNumber'
							 ,	''  'BatchNumber'
							 ,  ''  'ExpiryDate'
							 ,	''  'PONumber'
							 ,	''	'POSerial'
							 ,	''	'INVQuantity'
							 ,	''  'Rate'
							 ,	''  'ItemValue'
							 ,	''	'TaxStructure'
							 ,	''	'TransactionCurrency'
							 ,	''	'TransactionExchangeRate'
							 ,  ''  'TransactionRate'
							 ,	''	'TransactionValue'
							 ,	''  'ITCApplicable'
							 , ''   'IsCaptialGoods'
							 ,	''	'TaxCode'
							 ,	''	'TaxableAmount'
							 ,	''	'CalculationType'
							 ,	''	'TaxPercentage'
							 ,	''  'TransactionTaxAmount'
							 ,	''	'TaxType'
							 ,	''	'IsExempted'
							 ,''	'PJVType',0 orderby

							 select @Prefix as Prefix
							 update ISSUE_MASTER
							 set IDs_Posted_By= @Employee_ID ,IDs_Posted_Date= Getdate(),Is_IDs_Posted  =1
							 where Transaction_ID in (select distinct DocumentNumber from #FinalQuery)

							 update RECEIPT_MASTER
							 set IDs_Posted_By= @Employee_ID ,IDs_Posted_Date= Getdate(),Is_IDs_Posted  =1
							 where Transaction_ID in (select distinct DocumentNumber from #FinalQuery)

							 DROP TABLE #FinalQuery
							 Commit transaction
	 END	
	
		END TRY
	
	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
			ROLLBACK TRANSACTION
	END CATCH
	END