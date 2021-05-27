IF OBJECTPROPERTY(object_id('SP_PO_UPDATE_STATUSCANCEL'), N'IsProcedure') = 1
DROP PROCEDURE [SP_PO_UPDATE_STATUSCANCEL]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update PO Cancel Status.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       27-07-2018      ZA			  Created.                
     
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_PO_UPDATE_STATUSCANCEL] 
	@User_Id varchar(25)
,	@PO_ID int
,   @Approved1_By_ID			varchar(50) = NULL,
	@Approved1_Date				datetime = NULL,
	@Approved1_Comment			varchar(255) = NULL,
	@IsApproved1Approved		bit = NULL,
	@Approved2_By_ID			varchar(50) = NULL,
	@Approved2_Date				datetime = NULL,
	@Approved2_Commit_Date		datetime = NULL,
	@Approved2_Comment			varchar(255) = NULL,
	@IsApproved2Approved		BIT = NULL,
	@Approved3_By_ID			varchar(50) = NULL,
	@Approved3_Date				datetime = NULL,
	@Approved3_Comment			varchar(255) = NULL,
	@IsApproved3Approved		BIT = NULL,
	@Approved4_By_ID			varchar(50) = NULL,
	@Approved4_Date				datetime = NULL,
	@Approved4_Comment			varchar(255) = NULL,
	@IsApproved4Approved		BIT = NULL,
	@Approved5_By_ID			varchar(50) = NULL,
	@Approved5_Date				datetime = NULL,
	@Approved5_Comment			varchar(255) = NULL,
	@p_IsApproved5Approved		BIT = NULL ,
	@Sent_Comments              Nvarchar(255) null
AS
    	DECLARE @EmployeeID int
		,       @Pre_User_ID Nvarchar(255)
		SELECT @Pre_User_ID = Prepared_By_ID
		FROM PURCHASE_ORDER_MASTER
		WHERE 1=1
		AND Purchase_Order_ID = @PO_ID

		SELECT @EmployeeID= Employee_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		where User_ID = @User_Id

	UPDATE PURCHASE_ORDER_MASTER
	SET Status_ID = 3
	,	Modified_By_ID	=	@User_Id
	,	Modified_Date	=	GETDATE()
	,[Approved1_By_ID]		=	@Approved1_By_ID,
	[Approved1_Date]		=	@Approved1_Date,
	[Approved1_Comment]		=	@Approved1_Comment,
	[IsApproved1]			=	@IsApproved1Approved,
	[Approved2_By_ID]		=	@Approved2_By_ID,
	[Approved2_Date]		=	@Approved2_Date,
	[Approved2_Commit_Date] =	@Approved2_Commit_Date,
	[Approved2_Comment]		=	@Approved2_Comment,
	[IsApproved2]			=	@IsApproved2Approved,
	[Approved3_By_ID]		=	@Approved3_By_ID,
	[Approved3_Date]		=	@Approved3_Date,
	[Approved3_Comment]		=	@Approved3_Comment,
	[IsApproved3]			=	@IsApproved3Approved,
	[Approved4_By_ID]		=	@Approved4_By_ID,
	[Approved4_Date]		=	@Approved4_Date,
	[Approved4_Comment]		=	@Approved4_Comment, 
	[IsApproved4]			=	@IsApproved4Approved,
	[Approved5_By_ID]		=	@Approved5_By_ID,
	[Approved5_Date]		=	@Approved5_Date,
	[Approved5_Comment]		=	@Approved5_Comment, 
	[IsApproved5]			=	@p_IsApproved5Approved 
	WHERE 1=1
	AND Purchase_Order_ID = @PO_ID


	INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO(
	User_ID
	,Transaction_ID
	,Form_ID
	,ActivityType_ID
	,Activity_Date
	,Sent_To
	,Send_Date
	,Sent_Comments
	,Reason_ID
	,Sent_To_Type
	)

	Values(@User_Id,@PO_ID,82,21,GetDate(),@EmployeeID,GetDate(),@Sent_Comments,14,'E')

	 