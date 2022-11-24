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

@Supplier_Request_Master_ID bigint

AS

BEGIN

	SELECT 
	SDM.Distributor_ID,
	SSM.Supplier_Name AS Distributor_Name,
	SSM.Mobile_No AS Phone,	
	SSM.Contact_Person,
	SSM.Address1 AS [Address],
	SDM.Is_Active
	FROM SUPPLIER_REQUEST_DISTRIBUTOR_MAPPING AS SDM
	INNER JOIN Supplier_Request_Master SSM ON SSM.Supplier_Request_Master_ID = SDM.Distributor_ID
	WHERE SDM.Supplier_Request_Master_ID = @Supplier_Request_Master_ID


	SELECT
	Supplier_Request_Master_ID
,	Supplier_Name
	FROM Supplier_Request_Master
	WHERE 1=1
	AND Supplier_Request_Master_ID <> @Supplier_Request_Master_ID
	AND IsActive = 1
	AND User_ID IS NOT NULL
	and IsSupplierApproved = 1 --only get the approved suppliers in the list
	ORDER BY Supplier_Name

	SELECT 
	
	STRING_AGG(SDM.Distributor_ID,',') AS Distributor_ID

	FROM SUPPLIER_REQUEST_DISTRIBUTOR_MAPPING AS SDM
	INNER JOIN Supplier_Request_Master SSM ON SSM.Supplier_Request_Master_ID = SDM.Distributor_ID
	WHERE SDM.Supplier_Request_Master_ID = @Supplier_Request_Master_ID
END