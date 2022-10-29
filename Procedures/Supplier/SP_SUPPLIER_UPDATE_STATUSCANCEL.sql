IF OBJECTPROPERTY(OBJECT_ID('SP_SUPPLIER_UPDATE_STATUSCANCEL'), N'IsProcedure') = 1
DROP PROCEDURE SP_SUPPLIER_UPDATE_STATUSCANCEL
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
   001       27-07-2022      ZA			  Created.                

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].SP_SUPPLIER_UPDATE_STATUSCANCEL
	(
	@User_Id								varchar(25)
,	@Supplier_Request_Master_ID				int

,   @Approved1_By_ID						varchar(50) = NULL,
	@Approved1_Date							DATETIME = NULL,
	@IsApproved1Approved					bit = NULL,

	@Approved2_By_ID						varchar(50) = NULL,
	@Approved2_Date							DATETIME = NULL,
	@IsApproved2Approved					bit = NULL,

	@Approved3_By_ID						varchar(50) = NULL,
	@Approved3_Date							DATETIME = NULL,
	@IsApproved3Approved					bit = NULL,

	@Approved4_By_ID						varchar(50) = NULL,
	@Approved4_Date							DATETIME = NULL,
	@IsApproved4Approved					bit = NULL,

	@Approved5_By_ID						varchar(50) = NULL,
	@Approved5_Date							DATETIME = NULL,
	@IsApproved5Approved					bit = NULL,

	@Approved6_By_ID						varchar(50) = NULL,
	@Approved6_Date							DATETIME = NULL,
	@IsApproved6Approved					bit = NULL,

	@Sent_Comments							Nvarchar(255))
AS
DECLARE @Employee_ID int

BEGIN
		SELECT @Employee_ID = Employee_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		where  user_id  = @User_Id

		UPDATE Supplier_Request_Master
	SET IsActive = 0
	,	Edit_By	=	@User_Id
	,	Edit_Date	=	GETDATE()
	,[Approved1_By] = @Approved1_By_ID,
	[Approved1_Date] = @Approved1_Date,
	[IsApproved_1] = @IsApproved1Approved,

	[Approved2_By] = @Approved2_By_ID,
	[Approved2_Date] = @Approved2_Date,
	[IsApproved_2] = @IsApproved2Approved,

	[Approved3_By] = @Approved3_By_ID,
	[Approved3_Date] = @Approved3_Date,
	[IsApproved_3] = @IsApproved3Approved,	
							
	[Approved4_By] = @Approved4_By_ID,
	[Approved4_Date] = @Approved4_Date,
	[IsApproved_4] = @IsApproved4Approved,	

	[Approved5_By] = @Approved5_By_ID,
	[Approved5_Date] = @Approved5_Date,
	[IsApproved_5] = @IsApproved5Approved,	

	[Approved6_By] = @Approved6_By_ID,
	[Approved6_Date] = @Approved6_Date,
	[IsApproved_6] = @IsApproved6Approved

	WHERE 1=1
	AND Supplier_Request_Master_ID = @Supplier_Request_Master_ID
	
	    INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST
	(User_ID
	,Transaction_ID
	,Supplier_Request_Master_ID
	,Form_ID
	,ActivityType_ID
	,Activity_Date
	,Sent_To
	,Send_Date
	,Sent_Comments
	,Reason_ID
	,Sent_To_Type)

	Values( @User_Id
			,isnull((select Supplier_ID from Supplier_Request_Master where Supplier_Request_Master_ID=@Supplier_Request_Master_ID),0)
			,@Supplier_Request_Master_ID
			,25
			,21
			,GETDATE()
			,@Employee_ID
			,GETDATE()
			,@Sent_Comments
			,31
			,'E'
		  )
END
		    