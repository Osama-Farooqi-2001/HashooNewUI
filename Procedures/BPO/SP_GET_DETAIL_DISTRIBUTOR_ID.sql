IF OBJECTPROPERTY(OBJECT_ID('SP_GET_DETAIL_DISTRIBUTOR_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_DETAIL_DISTRIBUTOR_ID
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-05-2021       ZA			  Created.       
   
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_DETAIL_DISTRIBUTOR_ID]
(
	
	@p_DistributorsIDs			NVARCHAR(MAX)
 ,	@p_Supplier_ID				NVARCHAR(50)

)
 
AS
	BEGIN --1
	       
	
				DECLARE @DistributorIDs TABLE
						(
								 iSNo               INT IDENTITY(1,1)
							,    iDistributorID     NVARCHAR(MAX)
						)

				INSERT INTO @DistributorIDs
                (
					iDistributorID
                )
				SELECT string 
                FROM Value_Split(@p_DistributorsIDs, ',')
				WHERE LEN (STRING) > 0
                OPTION (MAXRECURSION 0)
	   
			BEGIN
					 
						SELECT					  
						Distributor_ID				= SDM.Supplier_Request_Master_ID				
					,	Distributor_Name			= SDM.Supplier_Name
					,	Phone						= SDM.Mobile_No
					,	Contact_Person				= SDM.Contact_Person
					,	[Address]					= SDM.Address1
					,	[Is_Active]					= 1
				  FROM Supplier_Request_Master SDM
				  WHERE 1=1
				  AND SDM.IsActive = 1
				  AND SDM.Supplier_Request_Master_ID IN (SELECT DISTINCT iDistributorID FROM @DistributorIDs)
				  ORDER BY SDM.Supplier_Name

              END

END --1