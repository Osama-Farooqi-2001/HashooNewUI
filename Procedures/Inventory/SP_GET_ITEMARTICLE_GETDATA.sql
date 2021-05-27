IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEMARTICLE_GETDATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEMARTICLE_GETDATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get Item Article Get Details
ZA = Zuhair Ali
MO = Muhammad Owais

<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        13-12-2017       ZA	Created.                  
_________    ___________    _______ _____________________________________
  002        12-04-2019       MO    Update and add store item check      
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEMARTICLE_GETDATA]
	@ItemId		varchar(100)
AS
BEGIN

	SELECT 
	
	I.ItemPic_url
,	I.Item_Mode
,	Is_Active
,	I.Item_Location
,	I.Category_ID
,	I.Item_Id 'ID'
,	I.name 'Name' 
,	I.Description
,	I.Part_No 
,	I.Item_Type
,	ISNULL(I.Minimum_Level,0) AS Minimum_Level
,	ISNULL(I.Maximum_Level,0) AS Maximum_Level
,	ISNULL(I.Reorder_Level,0) AS Reorder_Level
,	I.Measurement_Type 
,	I.Last_Price
,	I.Standard_Price 
,	I.Warehouse_ID
,	Is_Active
,	Is_Serialized
,	Ungerer_Name
,	COA_Code
,	I.Expenditure_Type_ID
,	I.Asset_Code
,	I.Employee_Tagging
,	I.Financial_Head_ID
,	i.Technical_Assessment_Required 
,	I.IsPerishable
,	I.MostFrequentItems
,	I.Is_Store_Item
	
	FROM Inventory_setup_Item_master I 
	
	WHERE Item_ID = @ItemId

END