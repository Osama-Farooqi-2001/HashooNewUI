IF OBJECTPROPERTY(OBJECT_ID('SP_GATE_PASS_ITEM_DETAIL_SOURCE_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GATE_PASS_ITEM_DETAIL_SOURCE_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Gate Pass Item Detail Source Data.
AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       17-07-2018       ZA			  Created.
           
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GATE_PASS_ITEM_DETAIL_SOURCE_DATA] 
(	 
	 @Transaction_IDs varchar(max)
)
AS
	BEGIN
	    DECLARE @Trunsaction_ID Table
				(
						 iSNo               int IDENTITY(1,1)
					,    iTrunsaction_ID    Nvarchar(250)
					 
				)

        DECLARE @tState nvarchar(250)
		
   BEGIN TRY
	  BEGIN
		BEGIN Transaction
		        
		 
		        BEGIN

			         INSERT INTO @Trunsaction_ID
                         (
                            iTrunsaction_ID
						 
                         )
                        SELECT string
                            FROM Value_Split(@Transaction_IDs, ',')
                        WHERE LEN (STRING) > 0
                            OPTION (MAXRECURSION 0)    

			     END	
				 
					SELECT 
					ID.Transaction_ID
			,		ID.Item_ID
			,		ISM.Name AS Item_Name
			,		ID.Serial_No
			,		ID.Quantity
			,		ID.Quantity as IssueQuantity
			,		0.00 AS Pre_Receive_Quantity
			,		ID.Quantity as ReceivedQuantity
			,		1 as Is_IN
			,		ID.Transaction_ID as IN_ID
			,		ID.UnitPrice
			,		ISM.Description
			,		ID.Quantity AS Balance_Quantity
			,		ISM.Measurement_Type
					FROM ISSUE_DETAIL ID
					INNER JOIN INVENTORY_setup_Item_master ISM ON ID.Item_ID = ISM.Item_ID
					WHERE 1=1
					AND ID.Transaction_ID = @Transaction_IDs

				 
			COMMIT TRANSACTION
					 
			 
			END	
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END