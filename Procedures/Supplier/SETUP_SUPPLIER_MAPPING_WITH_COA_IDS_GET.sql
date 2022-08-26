IF OBJECTPROPERTY(OBJECT_ID('SETUP_SUPPLIER_MAPPING_WITH_COA_IDS_GET'), N'IsProcedure') = 1
DROP PROCEDURE SETUP_SUPPLIER_MAPPING_WITH_COA_IDS_GET
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- To Get COA IDS Codes of Suppliers.

ZA = ZUHAIR ALI

<ChangeLog>

Change No:   Date:				Author:		Description:                          
_________    ___________		_______		_____________________________________
  001       15-07-2022			ZA			Created.

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SETUP_SUPPLIER_MAPPING_WITH_COA_IDS_GET]--1,1 
(
	@Supplier_ID INT
) 
AS 
  BEGIN 
      SELECT DISTINCT SSM.supplier_name, 
                      ISNULL(SSM.COA_ID,'') AS Supplier_COA_Code,
					  SSM.Supplier_ID
      FROM   setup_supplier_master SSM    
	  WHERE	 1=1
	  AND	 IsActive = 1
	  AND	 (User_ID IS NOT NULL OR User_ID <> '')
	  AND	 (SSM.Supplier_ID = @Supplier_ID OR @Supplier_ID = -1)
      ORDER  BY SSm.supplier_name 
  END 