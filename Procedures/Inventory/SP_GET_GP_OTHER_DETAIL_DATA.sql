IF OBJECTPROPERTY(OBJECT_ID('SP_GET_GP_OTHER_DETAIL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_GP_OTHER_DETAIL_DATA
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

CREATE PROCEDURE [dbo].[SP_GET_GP_OTHER_DETAIL_DATA]
	@Property_ID		int,
	@Gatepass_Other_Detail		nvarchar(50)=''
AS
BEGIN
DECLARE @tState nvarchar(Max)

BEGIN TRY
		
			SELECT DISTINCT
			Gatepass_Other_Detail_ID
		,	Gatepass_Other_Detail
		,	Property_ID
		,	CASE WHEN Is_Active = 1 THEN 'Yes' ELSE 'No' END AS Active
		,	GPOD.Created_By_ID
		,	GPOD.Created_Date
		,	GPOD.Modified_By_ID
		,	GPOD.Modified_Date
			FROM SETUP_GATEPASS_OTHER_DETAIL_MASTER GPOD
			WHERE 1=1
			AND GPOD.Property_ID = @Property_ID
			AND (GPOD.Gatepass_Other_Detail like '%'+@Gatepass_Other_Detail+'%' or @Gatepass_Other_Detail ='')
			ORDER BY Gatepass_Other_Detail
END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1