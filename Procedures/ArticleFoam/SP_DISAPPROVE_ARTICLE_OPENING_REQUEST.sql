IF OBJECTPROPERTY(OBJECT_ID('SP_DISAPPROVE_ARTICLE_OPENING_REQUEST'), N'IsProcedure') = 1
DROP PROCEDURE SP_DISAPPROVE_ARTICLE_OPENING_REQUEST
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for disapprove Article Opening Data.

MO = MUHAMMAD OWAIS


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        04-03-2019       MO	Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_DISAPPROVE_ARTICLE_OPENING_REQUEST]

	@Article_Request_ID				INT
,   @Approval1                      INT
,   @Approval2                      INT = NULL
,   @Approval3                      INT = NULL
,   @Approval4                      INT = NULL
,   @IsApproval1                    INT = NULL
,   @IsApproval2                    INT = NULL
,   @IsApproval3                    INT = NULL
,   @IsApproval4                    INT = NULL
,	@Approval1Date					DATETIME = NULL
,	@Approval2Date					DATETIME = NULL
,	@Approval3Date					DATETIME = NULL
,	@Approval4Date					DATETIME = NULL
,	@ModifiedBy_ID					INT
--,	@User_ID						NVARCHAR(50)
--,	@Form_ID						INT
--, @Activity_Type_ID				INT
--,	@Reason_ID						INT
--,	@Sent_To						INT
--,	@Sent_To_Type					NVARCHAR(5)
--,	@Article_Opening_Detail			ARTICLE_OPENING_DETAIL readonly
AS

	BEGIN --1

		SET NOCOUNT ON
			DECLARE @tState NVARCHAR(Max)
			
		BEGIN TRY
		 BEGIN
		  BEGIN Transaction

			  BEGIN 

					UPDATE [ARTICLE_OPENING_MASTER]
					SET
					Approved1_By = @Approval1, 
                    Approved1_Date = @Approval1Date,
                    IsApproved_1 = @IsApproval1,
                    Approved2_By = @Approval2,
                    Approved2_Date = @Approval2Date,
                    IsApproved_2 = @IsApproval2,
                    Approved3_By = @Approval3,
                    Approved3_Date = @Approval3Date,
                    IsApproved_3 = @IsApproval3,
                    Approved4_By = @Approval4,
                    Approved4_Date = @Approval4Date,
                    IsApproved_4 = @IsApproval4,
					IsActive = 0,
					Modified_By = @ModifiedBy_ID,
					Modified_Date = GETDATE()
				    WHERE Article_Request_ID = @Article_Request_ID
			  END

			  --BEGIN
				 --  INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER
				 --  (
				 --   Transaction_ID
				 --  ,User_ID
				 --  ,Form_ID
				 --  ,ActivityType_ID
				 --  ,Activity_Date
				 --  ,Reason_ID
				 --  ,Sent_To
				 --  ,Sent_Comments
				 --  ,Send_Date
				 --  ,Sent_To_Type
				 --  )
				 --  VALUES
					--(
					-- @TransactionID
					--,@User_ID
					--,@Form_ID
					--,@Activity_Type_ID
					--,GETDATE()
					--,@Reason_ID
					--,@Sent_To
					--,'For Disapproval'
					--,GETDATE()
					--,@Sent_To_Type
					--)
				
			  --END

			Commit Transaction
			END	
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
END CATCH
END --1