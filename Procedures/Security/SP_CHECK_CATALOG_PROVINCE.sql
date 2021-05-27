IF OBJECTPROPERTY(object_id('SP_CHECK_CATALOG_PROVINCE'), N'IsProcedure') = 1
DROP PROCEDURE SP_CHECK_CATALOG_PROVINCE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Catalogue Province.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       13-06-2018       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_CHECK_CATALOG_PROVINCE]
@Supplier_ID int,
@Province_ID int
AS
BEGIN

SELECT CPD.Province_ID FROM SETUP_CATALOG_MASTER SCM

INNER JOIN CATALOG_PROVINCIAL_DETAILS CPD
ON CPD.Catalog_ID = SCM.Catalog_ID

WHERE SCM.Is_Active = 1 AND SCM.Supplier_ID = @Supplier_ID AND CPD.Province_ID = @Province_ID

END