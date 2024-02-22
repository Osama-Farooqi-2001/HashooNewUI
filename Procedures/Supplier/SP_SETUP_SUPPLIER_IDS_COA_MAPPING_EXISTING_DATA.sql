IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_SUPPLIER_IDS_COA_MAPPING_EXISTING_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_SUPPLIER_IDS_COA_MAPPING_EXISTING_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- For created category master data

ZA = ZUHAIR ALI

<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001       111-09-2022       ZA			Created.

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SETUP_SUPPLIER_IDS_COA_MAPPING_EXISTING_DATA]
( 
	@Supplier_ID		INT,
	@Supplier_COA_Code	NVARCHAR(100)
) 
	AS
	SET NOCOUNT ON


	SELECT Supplier_Name + ' - ' + COA_ID FROM setup_supplier_master 
	WHERE 1=1
	AND COA_ID = @Supplier_COA_Code
	AND Supplier_ID <> @Supplier_ID
	AND IsActive = 1