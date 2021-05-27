IF OBJECTPROPERTY(OBJECT_ID('SP_UPD_ARTICLE_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_UPD_ARTICLE_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Article Data.

ZA = Zuhair Ali
MO = Muhammad Owais

<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        15-12-2017       ZA    Created.                  
_________    ___________    _______ _____________________________________
  002        12-04-2019       MO    Update and add store item check      

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_UPD_ARTICLE_DATA]

	@Category_ID					varchar(25)
,	@Name							varchar(100)
,	@Description					varchar(250)
,	@Part_No						varchar(250)
,	@Make_ID						varchar(25)
,	@Item_Type						varchar(1)
,	@Item_Id						varchar(50)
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
DECLARE 
@tState nvarchar(Max)

BEGIN TRY
	  BEGIN
		BEGIN Transaction
	
	UPDATE INVENTORY_setup_item_master

	SET

		Category_ID								=			@Category_ID
	,	Name									=			@Name
	,	Description								=			@Description
	,	Part_No									=			@Part_No
	,	Edit_By									=			@Make_ID
	,	Edit_Date								=			GETDATE()
	,	Item_Type								=			@Item_Type
	,	Minimum_Level							=			@Minimum_Level
	,	Maximum_Level							=			@Maximum_Level
	,	Reorder_Level							=			@Reorder_Level
	,	Measurement_Type						=			@Measurement_Type
	,	Is_Active								=			@Is_Active
	,	Item_Location							=			@Item_Location
	,	Is_Serialized							=			@Is_Serialized
	,	Expenditure_Type_ID						=			@Expenditure_Type_ID
	,	ItemPic_url								=			@ItemPic_url
	,	COA_Code								=			@COA_Code
	,	Asset_Code								=			@Asset_Code
	,	Employee_Tagging						=			@Employee_Tagging
	,	Technical_Assessment_Required			=			@Technical_Assessment_Required
	,	IsPerishable							=			@IsPerishable
	,	MostFrequentItems						=			@MostFrequentItems	
	,	Is_Store_Item							=			@StoreItem
	WHERE 1=1

	AND Item_ID		=		@Item_Id

	COMMIT TRANSACTION	
							 
END
		
END TRY
	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1