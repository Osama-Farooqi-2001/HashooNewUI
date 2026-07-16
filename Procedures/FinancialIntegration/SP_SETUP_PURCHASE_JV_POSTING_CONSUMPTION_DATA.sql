IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_PURCHASE_JV_POSTING_CONSUMPTION_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_PURCHASE_JV_POSTING_CONSUMPTION_DATA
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

CREATE PROCEDURE [dbo].[SP_SETUP_PURCHASE_JV_POSTING_CONSUMPTION_DATA] 
(
	@CurrentDate AS Datetime,
	@PropertyID	AS INT
)
AS
BEGIN
DECLARE --@Year					as Varchar(5)
 		 
		@CurrentMonth			as Varchar(5)
,		@Period					as Varchar(50)
,       @Purchase_Journal_Types Varchar(50)
,       @Tax_Journal_Types		Varchar(50)
,	    @Supplier_Journal_Types Varchar(50)
,       @Property_ID			int = @PropertyID
,       @LENGTH					INT,      
        @StartDate				Datetime
,       @Property_Code		Nvarchar(100),@tState varchar(max)
,       @Prefix             NVarchar(100)
 
 
 BEGIN 

-- For Receipt CateogryWise Debit Data
  
;With GetReceiptData as (	
   
								SELECT DISTINCT
							
								RM.Transaction_ID																	AS 'DocumentNumber'
							
							,	ROW_NUMBER () OVER(Partition by rm.Transaction_ID ORDER BY SCM.Category_ID ASC)									AS 'DocumentSerial'							
							,	CASE WHEN (RM.DocumentTR_ID	='Department Transfer'  OR RM.DocumentTR_ID	='Store Return')
										THEN 'Issue Return' 
										ELSE 'Receipt' END 															AS 'DocumentType'
																						
							,	FORMAT(rm.receipt_date,N'yyyy-MM-dd')												AS 'DocumentDate'
							,	1																					AS 'IsItemRecord'
							,	0																					AS 'IsTaxRecord'
							,	LTRIM(ISNULL(ssm.COA_ID,''))														AS 'SupplierCode'
							,	FORMAT(GETDATE(),N'yyyyMM')															AS 'INVCCYYMM'
						    ,   Case WhEn RM.InvoiceNo = '' OR RM.InvoiceNo IS NULL
							    Then Substring(rm.DeliveryChallanNo,1,30) ELSE Substring(RM.InvoiceNo,1,30) END	AS 'BillNumber'
							,	ISNULL(FORMAT(RM.InvoiceDate,N'yyyy-MM-dd'),'')										AS 'BillDate'
							,	''																					AS 'StoreCode'
							,	scm.Category_Code																	AS 'ItemCode'
							,	'1'																					AS 'SubCode'
							,	scm.Category_Name																	AS 'ItemName'							
							,	''																					AS 'HSNCode'
							, Substring(inv.Measurement_Type,1,3)																	AS 'UOM'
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
							,	Convert(Decimal(18,3),SUM((RD.Quantity + ISNULL(Tolerance_Quantity,0)) * RD.Unit_Price))								AS 'Rate'
							,	Convert(Decimal(18,3),SUM((RD.Quantity + ISNULL(Tolerance_Quantity,0)) * RD.Unit_Price))								AS 'ItemValue'
							,	'0'																					AS 'TaxStructure'
							,	'PKR'																				AS 'TransactionCurrency'
							,	1																					AS 'TransactionExchangeRate'
							,	Convert(Decimal(18,3),SUM((RD.Quantity + ISNULL(Tolerance_Quantity,0)) * RD.Unit_Price))								AS 'TransactionRate'
							,	Convert(Decimal(18,3),SUM((RD.Quantity + ISNULL(Tolerance_Quantity,0)) * RD.Unit_Price))								AS 'TransactionValue'
							,   '0'																					AS 'ITCApplicable'
							,	CASE WHEN SE.Expenditure_Type_ID = 1
								THEN 1
								ELSE 0
								END																					AS 'IsCaptialGoods'
							,	'0'																					AS 'TaxCode'
							,	0.00																				AS 'TaxableAmount'
							,	0																					AS 'CalculationType'
							,	0.00																				AS 'TaxPercentage'
							,	0.00																				AS 'TAXAMOUNT'
							,	''																			        AS 'TaxType'
							,	1																					AS 'IsExempted'
							,	'Regular'																			AS 'PJVType' 
							,   0 orderby 
								FROM RECEIPT_MASTER rm
								INNER JOIN RECEIPT_DETAIL rd						ON rm.Receipt_Master_ID			=		rd.Receipt_Master_ID
								INNER JOIN INVENTORY_setup_item_master inv			ON inv.Item_ID					=		rd.item_ID
								INNER JOIN SETUP_CATEGORY_MASTER scm				ON scm.Category_ID				=		inv.Category_ID	
								
								INNER JOIN SETUP_EXPENDITURE_TYPE SE				ON SE.Expenditure_Type_ID		=		inv.Expenditure_Type_ID
								inner join setup_supplier_master ssm on             ssm.Supplier_ID					= rm.Origin_ID and Origin_Type= 'S'
								WHERE 1=1
							
							    and convert(date,rm.Receipt_Date) between convert(date,@CurrentDate) and convert(date,@CurrentDate)
							--	and (rm.Is_IDs_Posted IS NULL OR rm.Is_IDs_Posted = 0)
							and (ISNULL(rm.Is_IDs_Posted,0) = 0)
								and rm.Branch_ID = @PropertyID
				                and rm.Is_Active = 1
								 and rm.DocumentTR_ID <> 'Store Return'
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
									,   rm.DeliveryChallanNo,inv.Measurement_Type
							)

, GetPurchaseReturnValues as (
								Select DISTINCT
							
								RM.Transaction_ID																	AS 'DocumentNumber'
							
							,	ROW_NUMBER () OVER(Partition by rm.Transaction_ID ORDER BY SCM.Category_ID ASC)									AS 'DocumentSerial'							
							,	'Receipt Return'																AS 'DocumentType'
																						
							,	FORMAT(rm.receipt_date,N'yyyy-MM-dd')														AS 'DocumentDate'
							,	1																					AS 'IsItemRecord'
							,	0																					AS 'IsTaxRecord'
							,	LTRIM(ISNULL(ssm.COA_ID,''))																AS 'SupplierCode'
							,	FORMAT(GETDATE(),N'yyyyMM')															AS 'INVCCYYMM'
						    ,	Case WhEn RM.InvoiceNo = '' OR RM.InvoiceNo IS NULL
							   Then  Substring(rm.DeliveryChallanNo,1,30) ELSE Substring(RM.InvoiceNo,1,30)   END										AS 'BillNumber'
							,	ISNULL(FORMAT(RM.InvoiceDate,N'yyyy-MM-dd'),'')										AS 'BillDate'
							,	''																					AS 'StoreCode'
							,	scm.Category_Code																	AS 'ItemCode'
							,	'1'																					AS 'SubCode'
							,	scm.Category_Name																	AS 'ItemName'							
							,	''																					AS 'HSNCode'
							, Substring(inv.Measurement_Type,1,3)																	AS 'UOM'
							,	scm.Category_Code																	AS 'ItemGroup'
							,	scm.Category_Name																	AS 'ItemGroupName'

							,	'-1'																					AS 'CostCenterCode'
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
							,	Convert(Decimal(18,3),SUM(id.Quantity * id.UnitPrice))								AS 'Rate'
							,	Convert(Decimal(18,3),SUM(id.Quantity * id.UnitPrice))								AS 'ItemValue'
							,	'0'																					AS 'TaxStructure'
							,	'PKR'																				AS 'TransactionCurrency'
							,	1																					AS 'TransactionExchangeRate'
							,	Convert(Decimal(18,3),SUM(id.Quantity * id.UnitPrice))								AS 'TransactionRate'
							,	Convert(Decimal(18,3),SUM(id.Quantity * id.UnitPrice))								AS 'TransactionValue'
							,   '0'																					AS 'ITCApplicable'
							,	CASE WHEN SE.Expenditure_Type_ID = 1
								THEN 1
								ELSE 0
								END																					AS 'IsCaptialGoods'
							,	'0'																					AS 'TaxCode'
							,	0.00																				AS 'TaxableAmount'
							,	0																					AS 'CalculationType'
							,	0.00																				AS 'TaxPercentage'
							,	0.00																				AS 'TAXAMOUNT'
							,	''																			        AS 'TaxType'
							,	1																					AS 'IsExempted'
							,	'Regular'																			AS 'PJVType' 
							,   0 orderby 
								from RECEIPT_MASTER rm
								inner join RECEIPT_DETAIL rd on rm.Receipt_Master_ID= rd.Receipt_Master_ID
								INNER JOIN INVENTORY_setup_item_master inv			ON inv.Item_ID					=		rd.item_ID
								INNER JOIN SETUP_CATEGORY_MASTER scm				ON scm.Category_ID				=		inv.Category_ID	
								
								INNER JOIN SETUP_EXPENDITURE_TYPE SE				ON SE.Expenditure_Type_ID		=		inv.Expenditure_Type_ID
								inner join setup_supplier_master ssm on             ssm.Supplier_ID					= rm.Origin_ID and Origin_Type= 'S'
								INNER JOIN ISSUE_MASTER im ON im.Receipt_Transaction_ID = rm.Transaction_ID
								inner join ISSUE_DETAIL id on id.Transaction_ID = im.Transaction_ID and id.Item_ID = rd.Item_ID  AND RD.ID = ID.Receipt_Item_Detail_ID
								WHERE 1=1
							  	and convert(date,rm.Receipt_Date) between @CurrentDate and @CurrentDate
								and (ISNULL(rm.Is_IDs_Posted,0) = 0)
								and rm.Branch_ID = @PropertyID
				                and rm.Is_Active = 1
								and im.Document_ID = 7
								--and rm.IDs_Posted_By <> 'Service'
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
									,   rm.DeliveryChallanNo,inv.Measurement_Type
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
							,	LTRIM(ISNULL(ssm.COA_ID,''))																AS 'SupplierCode'
							,	FORMAT(GETDATE(),N'yyyyMM')															AS 'INVCCYYMM'
						   ,	Case WhEn RM.InvoiceNo = '' OR RM.InvoiceNo IS NULL
							   Then Substring(rm.DeliveryChallanNo,1,30) ELSE Substring(RM.InvoiceNo,1,30)   END	AS 'BillNumber'
							,	ISNULL(FORMAT(RM.InvoiceDate,N'yyyy-MM-dd'),'')										AS 'BillDate'
							,	''																					AS 'StoreCode'
							,	SCM.Category_Code																	AS 'ItemCode'
							,	'1'																					AS 'SubCode'
							,	SCM.Category_Name																	AS 'ItemName'							
							,	''																					AS 'HSNCode'
							, Substring(ISM.Measurement_Type,1,3)																	AS 'UOM'
							,	SCM.Category_Code																	AS 'ItemGroup'
							,	SCM.Category_Name																	AS 'ItemGroupName'
							,	'-1'																				AS 'CostCenterCode'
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
							,	Convert(Decimal(18,3),SUM((RD.Quantity + ISNULL(Tolerance_Quantity,0)) * RD.Unit_Price))													AS 'Rate'
							,	Convert(Decimal(18,3),SUM((RD.Quantity + ISNULL(Tolerance_Quantity,0)) * RD.Unit_Price))													AS 'ItemValue'
							,	'0'																					AS 'TaxStructure'
							,	'PKR'																				AS 'TransactionCurrency'
							,	1																					AS 'TransactionExchangeRate'
							,	SUM((RD.Quantity + ISNULL(Tolerance_Quantity,0)) * RD.Unit_Price)													AS 'TransactionRate'
							,	SUM((RD.Quantity + ISNULL(Tolerance_Quantity,0)) * RD.Unit_Price)													AS 'TransactionValue'
							,   '0'																					AS 'ITCApplicable'
							,	CASE WHEN ISM.Expenditure_Type_ID = 1
								THEN 1
								ELSE 0
								END																					AS 'IsCaptialGoods' 
							,	'GST'																				AS 'TaxCode'
							,	CASE WHEN ISNULL(RD.GstTax,0) <> 0
								THEN Convert(decimal(18,2),SUM((RD.Quantity + ISNULL(Tolerance_Quantity,0)) * RD.Unit_Price)) END											AS 'TaxableAmount'
							,	0																					AS 'CalculationType'
							,	ISNULL(RD.GstTax,0.00)																AS 'TaxPercentage'
							,	CASE WHEN ISNULL(RD.GstTax,0) <> 0  THEN
								SUM((RD.Quantity + ISNULL(Tolerance_Quantity,0)) * rd.Unit_Price) * ISNULL(RD.GstTax,0) / 100	END					AS 'TAXAMOUNT'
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
								inner join setup_supplier_master ssm on             ssm.Supplier_ID					= rm.Origin_ID and Origin_Type= 'S'
								--LEFT	join SETUP_DEPARTMENT_COA_MAPPING sdcm      ON sdcm.Department_ID           =       rm.Origin_ID and rm.Origin_Type = 'D'  		 and sscm.Branch_ID=  @Property_ID		
								WHERE 1=1
								and rm.Is_Active =1
								and convert(date,rm.Receipt_Date) between convert(date,@CurrentDate) and convert(date,@CurrentDate)
								and (ISNULL(rm.Is_IDs_Posted,0) = 0)
								and rm.Branch_ID = @PropertyID
								and rm.DocumentTR_ID <> 'Store Return'
								--and rm.IDs_Posted_By <> 'Service'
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
							,	SCM.Category_ID,ISM.Measurement_Type
						 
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
							,	'1'													AS 'SubCode'
							,	scm.Category_Name									AS 'ItemName'							
							,	''													AS 'HSNCode'
							, Substring(inv.Measurement_Type,1,3)					AS 'UOM'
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
							,	'0'													AS 'TaxStructure'
							,	'PKR'												AS 'TransactionCurrency'
							,	1													AS 'TransactionExchangeRate'
							,	Convert(Decimal(18,3),SUM(ID.Quantity * ID.UnitPrice))						AS 'TransactionRate'
							,	Convert(Decimal(18,3),SUM(ID.Quantity * ID.UnitPrice))						AS 'TransactionValue'
							,   '0'													AS 'ITCApplicable'
							,	CASE WHEN SE.Expenditure_Type_ID = 1
								THEN 1
								ELSE 0
								END													AS 'IsCaptialGoods'
							,	'0'													AS 'TaxCode'
							,	0.00												AS 'TaxableAmount'
							,	0													AS 'CalculationType'
							,	0.00												AS 'TaxPercentage'
							,	0.00												AS 'TAXAMOUNT'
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
								and convert(date,im.Issue_Date) between convert(date,@CurrentDate) and convert(date,@CurrentDate)
								and (ISNULL(IM.Is_IDs_Posted,0) = 0)
								and IM.Branch_ID = @PropertyID
								--and IM.IDs_Posted_By <> 'Service'
								and im.Is_Active =  1
								and im.Document_ID <> 7
								GROUP BY 
								scm.Category_Name
							,	IM.Transaction_ID
							,	IM.Issue_Date							
							,	IFM.Name
							,	SE.Expenditure_Type_ID
							,	scm.Category_Code
							,   SCM.Category_ID ,sdm.DeptCode,inv.Measurement_Type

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
							,	'1'													AS 'SubCode'
							,	scm.Category_Name									AS 'ItemName'							
							,	''													AS 'HSNCode'
							, Substring(inv.Measurement_Type,1,3)					AS 'UOM'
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
							,	Convert(Decimal(18,3),SUM((RD.Quantity + ISNULL(Tolerance_Quantity,0)) * rd.Unit_Price))						AS 'Rate'
							,	Convert(Decimal(18,3),SUM((RD.Quantity + ISNULL(Tolerance_Quantity,0)) * rd.Unit_Price))						AS 'ItemValue'
							,	'0'													AS 'TaxStructure'
							,	'PKR'												AS 'TransactionCurrency'
							,	1													AS 'TransactionExchangeRate'
							,	Convert(Decimal(18,3),SUM((RD.Quantity + ISNULL(Tolerance_Quantity,0)) * rd.Unit_Price))						AS 'TransactionRate'
							,	Convert(Decimal(18,3),SUM((RD.Quantity + ISNULL(Tolerance_Quantity,0)) * rd.Unit_Price))						AS 'TransactionValue'
							,   '0'													AS 'ITCApplicable'
							,	CASE WHEN SE.Expenditure_Type_ID = 1
								THEN 1
								ELSE 0
								END													AS 'IsCaptialGoods'
							,	'0'													AS 'TaxCode'
							,	0.00												AS 'TaxableAmount'
							,	0													AS 'CalculationType'
							,	0.00												AS 'TaxPercentage'
							,	0.00												AS 'TAXAMOUNT'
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
								and convert(date,im.Issue_Date) between convert(date,@CurrentDate) and convert(date,@CurrentDate)
								and (ISNULL(IM.Is_IDs_Posted,0) = 0)
								and IM.Branch_ID = @PropertyID
								and rm.DocumentTR_ID= 'Store Return'
								and im.Is_Active =  1
								and rm.Is_Active= 1
								GROUP BY 
								scm.Category_Name
							,	IM.Transaction_ID
							,	IM.Issue_Date							
							,	IFM.Name
							,	SE.Expenditure_Type_ID
							,	scm.Category_Code
							,   SCM.Category_ID ,sdm.DeptCode,inv.Measurement_Type
	   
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
							 ,		'' + ItemCode as ItemCode
							 ,		SubCode
							 ,		ItemName
							 ,		HSNCode
							 ,      UOM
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
							 ,		TAXAMOUNT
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
							 ,      UOM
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
							 ,		Convert(Decimal(18,2), TAXAMOUNT)as TransactionTaxAmount 
							 ,		TaxType
							 ,		IsExempted
							 ,		PJVType
							 from #FinalQuery
							 ORDER BY orderby,DocumentNumber,DocumentSerial,IsTaxRecord

							 

							 DROP TABLE #FinalQuery
							 
	 END	
	
		 
	END