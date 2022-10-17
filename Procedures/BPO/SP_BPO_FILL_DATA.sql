IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_FILL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_FILL_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get BPO Data.

AA = Azhar Ayub
ZA = Zuhair Ali
HA = Hussain Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       16-04-2021       ZA			  Created.                  
   002       13-10-2022       HA			  Update for Distributor.    
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_FILL_DATA]

@BPO_ID INT,
@User_Type VARCHAR(1),
@User_ID NVARCHAR(50)

AS

BEGIN
		  DECLARE	@Branch_ID INT = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID)
		  ,			@Transaction_ID NVARCHAR(50) = (SELECT Transaction_ID FROM BLANKET_PURCHASE_ORDER_MASTER WHERE 1=1 AND BPO_ID = @BPO_ID)
		  ,			@DistributorAllowed INT = (SELECT ISNULL(Is_Distributor_Allowed,0) FROM BLANKET_PURCHASE_ORDER_MASTER WHERE BPO_ID = @BPO_ID)
		  ,			@SumGrandTotal DECIMAL(18,2) = (SELECT SUM(Quantity * Unit_Price) FROM BLANKET_PURCHASE_ORDER_ITEM_DETAIL WHERE BPO_ID = @BPO_ID)
		  ,			@CountItems INT = (SELECT COUNT(Item_ID) FROM BLANKET_PURCHASE_ORDER_ITEM_DETAIL WHERE BPO_ID = @BPO_ID)

		  DECLARE
		  			@Supplier_ID INT = (SELECT DISTINCT Supplier_ID FROM SUPPLIER_DISTRIBUTOR_MAPPING WHERE 1=1 AND Supplier_ID IN (SELECT Supplier_ID FROM BLANKET_PURCHASE_ORDER_MASTER WHERE Transaction_ID = @Transaction_ID))
		  
		  --Table 0
		  SELECT 
		  BPO.BPO_ID,
		  BPO.Transaction_ID,
		  Branch_ID,		  
		  OverGroup_Category_ID,
		  CreditTermID,		
		  Delivery_Terms_ID,
		  Competitive_Bidding_ID,
		  BPO.Supplier_ID,
		  Expiry_Alert,
		  [Subject],
		  [Effective_Date],
		  BPO.Validity_Date,
		  BPO.RFQ_Date,
		  BPO.RFQType_ID,
		  [Payment_Terms_Description],
		  [Delivery_Terms_Description],
		  [RFQ_No],
		  [BPO_One_Time],
		  [Parent_BPO_Ref],
		  [Reason_BPO_One_Time],
		  Created_By_Employee = (
									SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = Created_By
								),
		  Created_By,
		  Created_Date,		 
		  ISNULL([Version],0) AS Version,
		  Supplier_Details = (SELECT 'Contact Person: ' + SSM.Contact_Person + CHAR(10) + 'Contact Number: ' + SSM.Mobile_No + CHAR(10) + 'Email: ' + SSM.Email + CHAR(10)),
		  Designation_Approval_1 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.User_ID = BPO.Approved1_By ),
		  Designation_Approval_2 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.User_ID = BPO.Approved2_By ),
		  Designation_Approval_3 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.User_ID = BPO.Approved3_By ),
		  Designation_Approval_4 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.User_ID = BPO.Approved4_By ),
		  BPO.Approved1_By,
		  Approved1_By_Date,
		  ISNULL(Is_Approved1,0) AS Is_Approved1,
		  BPO.Approved2_By,
		  Approved2_By_Date,
		  ISNULL(Is_Approved2,0) AS Is_Approved2,
		  BPO.Approved3_By,
		  Approved3_By_Date,
		  ISNULL(Is_Approved3,0) AS Is_Approved3,
		  BPO.Approved4_By,
		  Approved4_By_Date,
		  ISNULL(Is_Approved4,0) AS Is_Approved4,
		  ISNULL(Is_Distributor_Allowed,0) AS Is_Distributor_Allowed,
		  [Version],
		  [Is_Active],
		  [Date_Revision],
		  ISNULL(BPO.[Is_Last_Approved],0) AS Is_Last_Approved,

		  Approval1Name = (SELECT	User_ID 
									FROM SETUP_EMPLOYEE_PERSONAL_MASTER
									WHERE User_ID = BPO.Approved1_By  
						  ),
		  Approval2Name = (SELECT	User_ID 
									FROM SETUP_EMPLOYEE_PERSONAL_MASTER
									WHERE User_ID = BPO.Approved2_By  
						  ),
		  Approval3Name = (SELECT	User_ID 
									FROM SETUP_EMPLOYEE_PERSONAL_MASTER
									WHERE User_ID = BPO.Approved3_By  
						  ),
		  Approval4Name = (SELECT	User_ID 
									FROM SETUP_EMPLOYEE_PERSONAL_MASTER
									WHERE User_ID = BPO.Approved4_By  
						  ),
		ISNULL(BPO.[Version],0) AS [Version]

		FROM BLANKET_PURCHASE_ORDER_MASTER BPO
		--INNER JOIN BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = BPO.Supplier_ID
		INNER JOIN setup_supplier_master SSM ON SSM.Supplier_ID = BPO.Supplier_ID
		WHERE BPO.BPO_ID = @BPO_ID

		--Table 1
		SELECT
		ROW_NUMBER() OVER(ORDER BY ISIM.Item_ID) AS SNO,
		BPOID.BPO_Detail_ID,
		ISIM.Item_ID,
		Name AS Item_Name,
		ISIM.Measurement_Type,
		BPOID.Description,
		SETT.Expenditure_Type_Name AS Expenditure_Type,
		CASE WHEN ISIM.Is_Store_Item = 1 THEN 'Stock' ELSE 'Direct' END AS Stock_Item,
		CASE WHEN ISIM.IsPerishable = 1 THEN 'Yes' ELSE 'No' END AS Is_Perishable,
		CASE WHEN ISIM.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END AS Is_Serialized,
		CAST(BPOID.Quantity AS DECIMAL(18,2)) AS Quantity,
		CAST(BPOID.Unit_Price AS DECIMAL(18,2)) AS Unit_Price,
		CAST(BPOID.Quantity * BPOID.Unit_Price AS DECIMAL(18,2)) AS Total_Price,
		BPOID.TAT_Days,
		CASE WHEN BPOID.Is_Active = 1 THEN 'Yes' ELSE 'No' END AS Is_Active,
		@SumGrandTotal AS GrandTotal,
		'UP' AS Flag,
		@CountItems AS ItemsCount
		FROM BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOID
		INNER JOIN INVENTORY_setup_item_master ISIM ON ISIM.Item_ID = BPOID.Item_ID
		INNER JOIN SETUP_EXPENDITURE_TYPE SETT ON SETT.Expenditure_Type_ID = ISIM.Expenditure_Type_ID
		WHERE BPO_ID = @BPO_ID

--	GROUP BY
--	ISIM.Item_ID
--,	ISIM.Name
--,	ISIM.Measurement_Type
--,	BPOID.Description
--,	SETT.Expenditure_Type_Name
--,	ISIM.Is_Store_Item
--,	ISIM.IsPerishable
--,	ISIM.Is_Serialized
--,	BPOID.Quantity
--,	BPOID.Unit_Price
--,	BPOID.Total_Price
--,	BPOID.TAT_Days
--,	BPOID.Is_Active
--,	BPOID.BPO_Detail_ID

	IF @User_Type = 'S'
	BEGIN
			--Table 2
			SELECT
				ROW_NUMBER() OVER (ORDER BY BPOATT.BPO_Attachment_ID)  AS BPO_Attachment_ID			
			,	BPOATT.BPO_Attachment_Type_ID
			,	SATM.AMR_Attachment_Type_Name AS BPO_Attachment_Type_Name
			,	Attachment
			,	Attachment_Ref_No
			,   ISNULL(Is_Supplier_Visible,0) as Is_Supplier_Visible
			FROM BLANKET_PURCHASE_ORDER_ATTACHMENT_DETAIL BPOATT
			INNER JOIN SETUP_AMR_Attachment_TYPE_MASTER SATM ON BPOATT.BPO_Attachment_Type_ID = SATM.AMR_Attachment_Type_ID
			WHERE 1=1
			AND BPO_ID = @BPO_ID
			AND Is_Supplier_Visible = 1
	END

	ELSE
	
	BEGIN
			--Table 2
			SELECT
				ROW_NUMBER() OVER (ORDER BY BPO_Attachment_ID)  AS BPO_Attachment_ID			
			,	BPOATT.BPO_Attachment_Type_ID
			,	SATM.AMR_Attachment_Type_Name AS BPO_Attachment_Type_Name
			,	Attachment
			,	Attachment_Ref_No
			,   ISNULL(Is_Supplier_Visible,0) AS Is_Supplier_Visible
			FROM BLANKET_PURCHASE_ORDER_ATTACHMENT_DETAIL BPOATT
			INNER JOIN SETUP_AMR_Attachment_TYPE_MASTER SATM ON BPOATT.BPO_Attachment_Type_ID = SATM.AMR_Attachment_Type_ID
			WHERE 1=1
			AND BPO_ID = @BPO_ID
	END
			--Table 3
			SELECT 
			BPO_Special_Terms_Detail_ID
		,	Special_Payment_Terms
		,	1 AS Checked
		,	0 AS tEnabled
			FROM BLANKET_PURCHASE_ORDER_SPECIAL_TERMS
			WHERE BPO_ID = @BPO_ID

			--Table 4
			SELECT
			PSAM.User_ID
		,	ISNULL(SEPM.User_ID,SSM.User_ID) AS [Sent_To]
		,	CONVERT(DATETIME,[Send_Date],103) AS [Sent_Date]
		,	[Sent_Comments]
			FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO PSAM
			LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = PSAM.Sent_To AND PSAM.Sent_To_Type = 'E'
			--LEFT JOIN BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = PSAM.Sent_To AND PSAM.Sent_To_Type = 'S' AND SSM.BPO_ID = @BPO_ID
			LEFT JOIN setup_supplier_master SSM ON SSM.Supplier_ID = PSAM.Sent_To AND PSAM.Sent_To_Type = 'S'
			WHERE 1=1
			AND PSAM.[Transaction_ID] = @BPO_ID
			AND [Form_ID] = 390
			AND ActivityType_ID <> 18
			ORDER By Send_Date

			--Table 5
			SELECT 
			'Contact Person: ' + Contact_Person AS Contact_Person
			--FROM BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS SMM
			FROM setup_supplier_master SMM
			INNER JOIN BLANKET_PURCHASE_ORDER_MASTER BPO ON BPO.Supplier_ID = SMM.Supplier_ID
			WHERE 1=1
			AND BPO.BPO_ID = @BPO_ID

			--Table 6
			SELECT 
			'Phone: ' + Mobile_No AS Mobile_No
			--FROM BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS SMM
			FROM setup_supplier_master SMM
			INNER JOIN BLANKET_PURCHASE_ORDER_MASTER BPO ON BPO.Supplier_ID = SMM.Supplier_ID
			WHERE 1=1
			AND BPO.BPO_ID = @BPO_ID

			--Table 7
			SELECT 
			'Email: ' + Email AS Email
			--FROM BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS SMM
			FROM setup_supplier_master SMM
			INNER JOIN BLANKET_PURCHASE_ORDER_MASTER BPO ON BPO.Supplier_ID = SMM.Supplier_ID
			WHERE 1=1
			AND BPO.BPO_ID = @BPO_ID

			--Table 8
			SELECT ISNULL(@Branch_ID,0) AS Branch_ID

			IF @DistributorAllowed = 1
			BEGIN
				--Table 9
				SELECT 
				SDM.Distributor_ID
			,	SSM.Supplier_Name
				FROM setup_supplier_master SSM
				INNER JOIN SUPPLIER_DISTRIBUTOR_MAPPING SDM ON SSM.Supplier_ID = SDM.Distributor_ID
				WHERE 1=1
				AND SDM.Supplier_ID IN (@Supplier_ID)
			END

			--Table 10
			SELECT 
			BPOM.Transaction_ID
			
		,	SSM.Supplier_Name
			FROM BLANKET_PURCHASE_ORDER_MASTER BPOM
			--INNER JOIN BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = BPOM.Supplier_ID
			INNER JOIN setup_supplier_master SSM ON SSM.Supplier_ID = BPOM.Supplier_ID
			WHERE 1=1
			AND BPOM.Parent_BPO_Ref = @Transaction_ID
			AND BPOM.Is_Active = 1
			ORDER BY BPOM.Transaction_ID

			--Table 11
			SELECT 
			BPOIH.BPO_Detail_ID,
			ISIM.Item_ID,
			Name AS Item_Name,
			ISIM.Measurement_Type,
			BPOIH.Description,
			SETT.Expenditure_Type_Name AS Expenditure_Type,
			CASE WHEN ISIM.Is_Store_Item = 1 THEN 'Stock' ELSE 'Direct' END AS Stock_Item,
			CASE WHEN ISIM.IsPerishable = 1 THEN 'Yes' ELSE 'No' END AS Is_Perishable,
			CASE WHEN ISIM.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END AS Is_Serialized,
			CAST(BPOIH.Quantity AS DECIMAL(18,2)) AS Quantity,
			CAST(BPOIH.Unit_Price AS DECIMAL(18,2)) AS Unit_Price,
			CAST(BPOIH.Quantity * BPOIH.Unit_Price AS DECIMAL(18,2)) AS Total_Price,
			BPOIH.TAT_Days,
			BPOH.[Version] AS [Version]
			FROM BLANKET_PURCHASE_ORDER_MASTER_HISTORY BPOH
			INNER JOIN BLANKET_PURCHASE_ORDER_ITEM_DETAIL_HISTORY BPOIH ON BPOIH.BPO_History_ID = BPOH.BPO_History_ID
			INNER JOIN INVENTORY_setup_item_master ISIM ON ISIM.Item_ID = BPOIH.Item_ID
			INNER JOIN SETUP_EXPENDITURE_TYPE SETT ON SETT.Expenditure_Type_ID = ISIM.Expenditure_Type_ID
			WHERE BPOH.BPO_ID = @BPO_ID

			--Table 12 Added by HA for checking Is_Distributor_Allowed
			select ISNULL(Is_Distributor_Allowed,0) as Is_Distributor_Allowed from BLANKET_PURCHASE_ORDER_MASTER where Transaction_ID =  (select top 1 Parent_BPO_Ref from BLANKET_PURCHASE_ORDER_MASTER where BPO_ID = @BPO_ID)
END