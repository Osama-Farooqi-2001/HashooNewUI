IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEM_DETAIL_BY_CATALOG_N_NON_CATALOG'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEM_DETAIL_BY_CATALOG_N_NON_CATALOG
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub
HA = Hussain ALi

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.
   002       24-08-2022       HA			  Updated.   

</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEM_DETAIL_BY_CATALOG_N_NON_CATALOG]
(
    @p_PRID 				INT
   ,@p_CATALOG   			BIT
   ,@p_Category_ID          INT

)
 
AS
  BEGIN --1
            
	SELECT 
      ROW_NUMBER() OVER (ORDER BY SIM.Name) 'SNO'
	  ,AMRID.AMR_Item_Detail_ID
      ,AMRID.Administrative_Material_Requisition_ID
      ,AMRID.Item_ID
	  ,SIM.Name 'Item_Name'
      ,AMRID.Item_Description
	  ,AMRID.Quantity
      ,AMRID.Purpose_ID
	  ,SPM.Purpose_Name
      ,AMRID.Department_Detail_ID
      ,NULL as 'Dept_Name'
	  ,SEPM.User_ID
	  ,SEPM.First_Name + ' ' + ISNULL(NULLIF(SEPM.Middle_Name, '') + ' ', '') + '' + SEPM.Last_Name  AS User_Name 
	  ,	'' AS OrderForDetail --this is added new HA 
	  ,AMRID.Payment_Mode_ID
	  ,''  Payment_Mode_Name 
	  ,(Case When Estimated_Unit_Price = 0 Then SIM.Standard_Price Else Estimated_Unit_Price End) 'Estimated_Unit_Price'
	 ,Sales_Tax_Perc 'Estimated_Sales_Tax_Perc'
	 ,(Case When Estimated_Unit_Price = 0 Then ((SIM.Standard_Price * AMRID.Quantity) * Sales_Tax_Perc )/100  Else Estimated_Unit_Price * ((AMRID.Quantity) * Sales_Tax_Perc )/100 End) AS 'Estimated_Sales_Tax_Amount'
	  ,Payment_Terms	
	  ,	'' AS Available_Quantity	 --this is added new HA   
	  ,SIM.Measurement_Type
	 ,SIM.Expenditure_Type_ID 
	 ,SETM.Expenditure_Type_Name
	  ,	'0' AS PHF_Available_Quantity  --this is added new HA 
	 ,AMRID.BudgetHead_Name 
	  ,SEPM.Employee_ID
	 ,(Case When Estimated_Unit_Price = 0 Then SIM.Standard_Price * AMRID.Quantity Else Estimated_Unit_Price * AMRID.Quantity End) AS 'Total_Price'
	 ,(Case When Estimated_Unit_Price = 0 Then SIM.Standard_Price * AMRID.Quantity Else Estimated_Unit_Price * AMRID.Quantity End)
	  + (Case When Estimated_Unit_Price = 0 Then ( (SIM.Standard_Price * AMRID.Quantity) * Sales_Tax_Perc) / 100  
	  Else Estimated_Unit_Price * ((AMRID.Quantity) * Sales_Tax_Perc )/100 End) as Net_Total_Price
	 ,AMRID.[Tag_Number]
	 ,[Capex_Ref_No]
	 ,0 'PervItemID'
	 ,NULL 'PervItemName'
	 ,CONVERT(varchar,GETDATE(),105) 'DOP'
	 ,CONVERT(varchar,0) 'PervItemUnitPrice'
	 ,	AMRID.Acc_Dep   --this is added new HA 
	 ,AMRID.Book_Value 'Book_Value'
	 ,NULL 'Serial_No'
	 ,Estimated_Unit_Price as Unit_Price
	 ,AMRID.Expense_Budget_ID
	 ,scm.Category_Name as Category_Name
	 ,SIM.Category_ID
	 ,ItemType = SETM.Expenditure_Type_ID
	  ,SSM.Supplier_ID
	  ,SSM.Supplier_Name
	  ,'' AS Effective_Date
	  ,'' AS Validity_Date	
	  ,'' AS Catalog_ID
	  ,'' AS Catalog_Item_Detail_ID
	 ,'' as BudgetHead
	 ,'' as BudgetedStatus
	 ,0 as budgetedValueBefore
	 ,0 as ItemTotalPrice
	 ,0 as budgetedValueAfter
	 ,AMRID.Fix_Asset_Code
	 --following are other values, commented by new HA 
	 --,(SELECT Branch_Code FROM Setup_Employee_Personal_Master WHERE Employee_ID = SEPM.Employee_ID) as OrderForBranch
	 --,SETM.Expenditure_Type_Name as ExpenditureTypeName
	 --,(SELECT dbo.GET_ITEM_OB_PR_QUANTITY(AMRID.Item_ID, GETDATE())) AS Stock
	FROM [ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL] AMRID
    INNER JOIN  ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM  ON AMRM.Administrative_Material_Requisition_ID = AMRID.Administrative_Material_Requisition_ID   and AMRID.Administrative_Material_Requisition_ID=@p_PRID
	INNER JOIN dbo.INVENTORY_Setup_Item_Master SIM               ON SIM.Item_ID = AMRID.Item_ID
	INNER JOIN setup_amr_purpose_master SPM					     ON SPM.Purpose_ID = AMRID.Purpose_ID
	LEFT  JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM               ON SEPM.Employee_ID = AMRID.Employee_ID
	LEFT  JOIN setup_supplier_master SSM                         ON SSM.Supplier_ID = AMRID.Supplier_ID 
	INNER  JOIN SETUP_EXPENDITURE_TYPE SETM                      ON SETM.Expenditure_Type_ID = AMRM.Expenditure_Type_ID 
   LEFT JOIN setup_category_Master scm                           ON scm.Category_ID = SIM.Category_ID
   WHERE 1=1
	AND AMRID.Administrative_Material_Requisition_ID = @p_PRID
	AND Is_Catalog      = @p_CATALOG
	AND (scm.Root_Category_ID = @p_Category_ID or @p_Category_ID=0)
	ORDER By SIM.Name
			 
			 
  END --1