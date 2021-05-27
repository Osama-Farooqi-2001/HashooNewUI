IF OBJECTPROPERTY(OBJECT_ID('SP_GET_TAX_MAPPING_RECEIPT_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_TAX_MAPPING_RECEIPT_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- For created category master data
Nj = Azhar ayoub

<ChangeLog>
Change No:   Date:          Author: Description:                          
_________    ___________    _______ _____________________________________
 001       13-02-2020       AZ  Created.
</ChangeLog>
*******************************************************************************
*/
Create  PROCEDURE [dbo].[SP_GET_TAX_MAPPING_RECEIPT_DATA] --'azhar.ayoub',1

@Branchid NVARCHAR(MAX)

AS
BEGIN

DECLARE @BranchList TABLE
						(
								 iSNo					INT IDENTITY(1,1)
							,    iBranchID				NVARCHAR(MAX)
						)

				INSERT INTO @BranchList
                (
                iBranchID
                )
				SELECT string 
                FROM Value_Split(@Branchid, ',')
				WHERE LEN (STRING) > 0
                OPTION (MAXRECURSION 0)   

Select Tax_Mapping_ID,ISNULL(Tax_Rate,0.00) as GstTax from SETUP_TAX_COA_MAPPING
where Branch_ID IN (SELECT iBranchID FROM @BranchList)

END