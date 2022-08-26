IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_SUPPLIER_IDS_COA_MAPPING_INSERT_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_SUPPLIER_IDS_COA_MAPPING_INSERT_DATA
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
  001       14-07-2022       ZA			Created.

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SETUP_SUPPLIER_IDS_COA_MAPPING_INSERT_DATA]
( 
	@Supplier_ID		INT,
	@Supplier_COA_Code	NVARCHAR(100),
    @Prepared_By_ID		NVARCHAR(50)
) 
	AS
	SET NOCOUNT ON

	UPDATE setup_supplier_master

	SET COA_ID				=	@Supplier_COA_Code
	,	COA_ModifiedBy_ID	=	@Prepared_By_ID
	,	COA_ModifiedBy_Date	=	GETDATE()

	WHERE 1=1
	AND Supplier_ID = @Supplier_ID