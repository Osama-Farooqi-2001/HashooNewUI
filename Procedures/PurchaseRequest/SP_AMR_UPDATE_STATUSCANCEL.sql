IF OBJECTPROPERTY(object_id('SP_AMR_UPDATE_STATUSCANCEL'), N'IsProcedure') = 1
DROP PROCEDURE [SP_AMR_UPDATE_STATUSCANCEL]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Cancel Status.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       15-02-2018      ZA			  Created.                
     
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_AMR_UPDATE_STATUSCANCEL] 
	(@User_Id varchar(25)
,	@Administrative_Material_Requisition_ID int
,   @Approved1_By_ID						varchar(50) = NULL,
	@Approved1_Date							DATETIME = NULL,
	@Approved1_Comment						varchar(255) = NULL,

	@Is_CatalogItem							bit = NULL,
	@IsApproved1Approved					bit = NULL,
	@AMR_Type_ID							int = null,

	@Approved2_By_ID						varchar(50) = NULL,
	@Approved2_Date							DATETIME = NULL,
	@Approved2_Comment						varchar(255) = NULL,
	@IsApproved2Approved					bit = NULL,

	@Approved3_By_ID						varchar(50) = NULL,
	@Approved3_Date							DATETIME = NULL,
	@Approved3_Comment						varchar(255) = NULL,
	@IsApproved3Approved					bit = NULL,

	@Approved4_By_ID						varchar(50) = NULL,
	@Approved4_Date							DATETIME = NULL,
	@Approved4_Comment						varchar(255) = NULL,
	@IsApproved4Approved					bit = NULL,

	@Approved5_By_ID						varchar(50) = NULL,
	@Approved5_Date							DATETIME = NULL,
	@Approved5_Comment						varchar(255) = NULL,
	@IsApproved5Approved					bit = NULL,

	@Approved6_By_ID						varchar(50) = NULL,
	@Approved6_Date							DATETIME = NULL,
	@Approved6_Comment						varchar(255) = NULL,
	@IsApproved6Approved					bit = NULL,

	@Approved7_By_ID						varchar(50) = NULL,
	@Approved7_Date							DATETIME = NULL,
	@Approved7_Comment						varchar(255) = NULL,
	@IsApproved7Approved					bit = NULL,
	
	@Approved8_By_ID						varchar(50) = NULL,
	@Approved8_Date							DATETIME = NULL,
	@Approved8_Comment						varchar(255) = NULL,
	@IsApproved8Approved                    bit = null,

	@Approved9_By_ID						varchar(50) = NULL,
	@Approved9_Date							DATETIME = NULL,
	@Approved9_Comment						varchar(255) = NULL,
	@IsApproved9Approved                    bit = null,

	@Approved10_By_ID						varchar(50) = NULL,
	@Approved10_Date						DATETIME = NULL,
	@Approved10_Comment						varchar(255) = NULL,
	@IsApproved10Approved                   bit = null,

	@Approved11_By_ID						VARCHAR(50) = NULL,
	@Approved11_Date						DATETIME = NULL,
	@IsApproved11Approved                   BIT = NULL,

	@Approved12_By_ID						VARCHAR(50) = NULL,
	@Approved12_Date						DATETIME = NULL,
	@IsApproved12Approved                   BIT = NULL,

	@Sent_Comments							NVARCHAR(255))
AS
DECLARE @Employee_ID int

BEGIN
		SELECT @Employee_ID = Employee_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		where  user_id  = @User_Id
    	
	UPDATE ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER
	SET Status_ID = 3
	,	Modified_By_ID	=	@User_Id
	,	Modified_Date	=	GETDATE()
	,[Approved1_By_ID] = @Approved1_By_ID,
	[Approved1_Date] = @Approved1_Date,
	[Approved1_Comment] = @Approved1_Comment,
	[IsApproved1] = @IsApproved1Approved,

	[Approved2_By_ID] = @Approved2_By_ID,
	[Approved2_Date] = @Approved2_Date,
	[Approved2_Comment] = @Approved2_Comment,
	[IsApproved2] = @IsApproved2Approved,

	[Approved3_By_ID] = @Approved3_By_ID,
	[Approved3_Date] = @Approved3_Date,
	[Approved3_Comment] = @Approved3_Comment,
	[IsApproved3] = @IsApproved3Approved,	
							
	[Approved4_By_ID] = @Approved4_By_ID,
	[Approved4_Date] = @Approved4_Date,
	[Approved4_Comment] = @Approved4_Comment,
	[IsApproved4] = @IsApproved4Approved,	

	[Approved5_By_ID] = @Approved5_By_ID,
	[Approved5_Date] = @Approved5_Date,
	[Approved5_Comment] = @Approved5_Comment,
	[IsApproved5] = @IsApproved5Approved,	

	[Approved6_By_ID] = @Approved6_By_ID,
	[Approved6_Date] = @Approved6_Date,
	[Approved6_Comment] = @Approved6_Comment,
	[IsApproved6] = @IsApproved6Approved,	
																			
	[Approved7_By_ID] = @Approved7_By_ID,
	[Approved7_Date] = @Approved7_Date,
	[Approved7_Comment] = @Approved7_Comment,
	[IsApproved7] = @IsApproved7Approved,	

	[Approved8_By_ID] = @Approved8_By_ID,
	[Approved8_Date] = @Approved8_Date,
	[Approved8_Comment] = @Approved8_Comment,
	[IsApproved8] = @IsApproved8Approved,

	[Approved9_By_ID] = @Approved9_By_ID,
	[Approved9_Date] = @Approved9_Date,
	[Approved9_Comment] = @Approved9_Comment,
	[IsApproved9]			= @IsApproved9Approved,

	[Approved10_By_ID]		= @Approved10_By_ID,
	[Approved10_Date]		= @Approved10_Date,
	[Approved10_Comment]	= @Approved10_Comment,
	[IsApproved10]			= @IsApproved10Approved,

	[Approved11_By_ID]		= @Approved11_By_ID,
	[Approved11_Date]		= @Approved11_Date,	
	[IsApproved11]			= @IsApproved11Approved,

	[Approved12_By_ID]		= @Approved12_By_ID,
	[Approved12_Date]		= @Approved12_Date,	
	[IsApproved12]			= @IsApproved12Approved

	WHERE 1=1
	AND Administrative_Material_Requisition_ID = @Administrative_Material_Requisition_ID

	INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR
	(
				User_ID
			,	Transaction_ID
			,	Form_ID
			,	ActivityType_ID
			,	Activity_Date
			,	Sent_To
			,	Send_Date
			,	Sent_Comments
			,	Reason_ID
			,	Sent_To_Type
	)

	VALUES( 
				@User_Id
			,	@Administrative_Material_Requisition_ID
			,	102
			,	21
			,	GETDATE()
			,	@Employee_ID
			,	GETDATE()
			,	@Sent_Comments
			,	9
			,	'E'
		  )

		   END
		    