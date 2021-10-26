IF OBJECTPROPERTY(OBJECT_ID('SP_GET_DISTRIBUTOR_DETAILS_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_DISTRIBUTOR_DETAILS_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create Procedure To GET DISTRIBUTOR DETAILS DATA.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________              
   001		 26-05-2021		  ZA			Script Created.

</ChangeLog>

*******************************************************************************

*/

CREATE PROC [dbo].[SP_GET_DISTRIBUTOR_DETAILS_DATA]

@Supplier_ID bigint

AS

BEGIN

	SELECT 
	SDM.Distributor_ID,
	SSM.Supplier_Name AS Distributor_Name,
	SSM.Mobile_No AS Phone,	
	SSM.Contact_Person,
	SSM.Address1 AS [Address],
	SDM.Is_Active
	FROM SUPPLIER_DISTRIBUTOR_MAPPING AS SDM
	INNER JOIN setup_supplier_master SSM ON SSM.Supplier_ID = SDM.Distributor_ID
	WHERE SDM.Supplier_ID = @Supplier_ID


	SELECT
	Supplier_ID
,	Supplier_Name
	FROM setup_supplier_master
	WHERE 1=1
	AND Supplier_ID <> @Supplier_ID
	AND IsActive = 1

	SELECT 
	
	STRING_AGG(SDM.Distributor_ID,',') AS Distributor_ID

	FROM SUPPLIER_DISTRIBUTOR_MAPPING AS SDM
	INNER JOIN setup_supplier_master SSM ON SSM.Supplier_ID = SDM.Distributor_ID
	WHERE SDM.Supplier_ID = @Supplier_ID
END