IF OBJECTPROPERTY(OBJECT_ID('SP_GET_GP_REASON_MASTER_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_GP_REASON_MASTER_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Gate Pass Workflow Setup Gridview Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        15-04-2020       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_GP_REASON_MASTER_DATA]
	@Property_ID		int,
	@Issue_Type		nvarchar(2)='-1',
	@Gatepass_Reason		nvarchar(50)=''
	,@isActive				int=-1
AS
BEGIN
DECLARE @tState nvarchar(Max)

BEGIN TRY
		
			SELECT DISTINCT
			Gatepass_Reason_ID
		,	Gatepass_Reason
		,	Property_ID
		,	Issue_Type
		,	CASE WHEN Issue_Type = 'O' THEN 'Other' WHEN Issue_Type = 'B' THEN 'Property' ELSE 'Supplier' END AS IssueTypeText
		,	CASE WHEN Is_Active = 1 THEN 'Yes' ELSE 'No' END AS Active
		,	GPOD.Created_By_ID
		,	GPOD.Created_Date
		,	GPOD.Modified_By_ID
		,	GPOD.Modified_Date
			FROM SETUP_GATEPASS_REASON_MASTER GPOD
			WHERE 1=1
			AND GPOD.Property_ID = @Property_ID
			AND (GPOD.Issue_Type =@Issue_Type  or @Issue_Type ='-1')
			AND (GPOD.Gatepass_Reason like '%'+@Gatepass_Reason+'%' or @Gatepass_Reason ='')
			AND (GPOD.Is_Active = @isActive or @isActive =-1)
			ORDER BY Gatepass_Reason
END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1