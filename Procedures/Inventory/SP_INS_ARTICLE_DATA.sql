IF OBJECTPROPERTY(OBJECT_ID('SP_INS_ARTICLE_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_INS_ARTICLE_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Insert Article Data.

ZA = Zuhair Ali
MO = Muhammad Owais

<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        11-12-2017       ZA    Created. 
_________    ___________    _______ _____________________________________
  002        12-04-2019       MO    Update and add store item check                      

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_INS_ARTICLE_DATA]

	@Category_ID					varchar(25)
,	@Name							varchar(100)
,	@Description					varchar(250)
,	@Part_No						varchar(250)
,	@Make_ID						varchar(25)
,	@Item_Id						varchar(50)
,	@Item_Type						varchar(1)
,	@Minimum_Level					varchar(25)
,	@Maximum_Level					varchar(25)
,	@Reorder_Level					varchar(25)
,	@Measurement_Type				varchar(100)
,	@Is_Active						bit
,	@Item_Location					varchar(30)
,	@Is_Serialized					bit
,	@Expenditure_Type_ID			varchar(25)
,	@ItemPic_url					varchar(150)
,	@COA_Code						varchar(50)
,	@Asset_Code						varchar(50)
,	@Employee_Tagging				bit
,	@Technical_Assessment_Required	bit
,	@IsPerishable					bit
,	@MostFrequentItems				bit
,	@StoreItem						bit
AS
BEGIN

DECLARE @tState VARCHAR(100)

BEGIN TRY
	  BEGIN
		BEGIN Transaction

	INSERT INTO INVENTORY_setup_item_master
	(
		Category_ID
	,	Item_ID
	,	Name
	,	Description
	,	Part_No
	,	Make_Id
	,	Make_Date
	,	Item_Type
	,	Minimum_Level
	,	Maximum_Level
	,	Reorder_Level
	,	Measurement_Type	
	,	Is_Active
	,	Item_Location
	,	Is_Serialized
	,	Expenditure_Type_ID
	,	ItemPic_url
	,	COA_Code
	,	Asset_Code
	,	Employee_Tagging
	,	Technical_Assessment_Required
	,	IsPerishable
	,	MostFrequentItems
	,	Is_Store_Item	
	)

	VALUES
	(
		@Category_ID
	,	@Item_Id
	,	@Name
	,	@Description
	,	@Part_No
	,	@Make_ID
	,	GETDATE()
	,	@Item_Type
	,	CAST(@Minimum_Level AS INT)
	,	CAST(@Maximum_Level AS INT)
	,	CAST(@Reorder_Level AS INT)
	,	@Measurement_Type
	,	@Is_Active
	,	@Item_Location
	,	@Is_Serialized
	,	CAST(@Expenditure_Type_ID AS INT)
	,	@ItemPic_url
	,	@COA_Code
	,	@Asset_Code
	,	@Employee_Tagging
	,	@Technical_Assessment_Required
	,	@IsPerishable
	,	@MostFrequentItems
	,	@StoreItem	
	)	

	COMMIT TRANSACTION	

END
		
END TRY
	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH


END --1