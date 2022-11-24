IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_SUPPLIER_UPDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_SUPPLIER_UPDATE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Supplier 

AA = Azhar Ayub

ZA = Zuhair Ali

HA = Hussain Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       04-08-2022       ZA			  Created.                  
   002       14-10-2022       HA			  Updated. for revision table 
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SETUP_SUPPLIER_UPDATE]
(	 	 
	@Modified_By_ID 				NVARCHAR(20) = NULL
,	@p_IsSaveMode					BIT

,	@p_Approved1ByID				NVARCHAR(60) = NULL
,	@p_Approved1Date				DATETIME = NULL
,	@p_IsApproved1Approved			BIT = NULL

,	@p_Approved2ByID				NVARCHAR(60) = NULL
,	@p_Approved2Date				DATETIME = NULL
,	@p_IsApproved2Approved			BIT = NULL

,	@p_Approved3ByID				NVARCHAR(60) = NULL
,	@p_Approved3Date				DATETIME = NULL
,	@p_IsApproved3Approved			BIT = NULL

,	@p_Approved4ByID				NVARCHAR(60) = NULL
,	@p_Approved4Date				DATETIME = NULL
,	@p_IsApproved4Approved			BIT = NULL

,	@p_Approved5ByID				NVARCHAR(60) = NULL
,	@p_Approved5Date				DATETIME = NULL
,	@p_IsApproved5Approved			BIT = NULL

,	@p_Approved6ByID				NVARCHAR(60) = NULL
,	@p_Approved6Date				DATETIME = NULL
,	@p_IsApproved6Approved			BIT = NULL

,	@p_TransactionID				NVARCHAR(55)
,	@p_Supplier_Request_Master_ID					INT

)
 AS
BEGIN --1
		SET NOCOUNT ON

		DECLARE     @tState NVARCHAR(MAX)

		BEGIN TRY
		BEGIN

		    BEGIN TRANSACTION

						UPDATE [Supplier_Request_Master]
						SET
										
							[Edit_By]						=		@Modified_By_ID
						,	[Edit_Date]						=		GETDATE()
						
						,	[Approved1_By]					=		@p_Approved1ByID		
						,	[Approved1_Date]				=		@p_Approved1Date
						,	[IsApproved_1]					=		@p_IsApproved1Approved
						
						,	[Approved2_By]					=		@p_Approved2ByID
						,	[Approved2_Date]				=		@p_Approved2Date
						,	[IsApproved_2]					=		@p_IsApproved2Approved
						
						,	[Approved3_By]					=		@p_Approved3ByID
						,	[Approved3_Date]				=		@p_Approved3Date
						,	[IsApproved_3]					=		@p_IsApproved3Approved

						,	[Approved4_By]					=		@p_Approved4ByID
						,	[Approved4_Date]				=		@p_Approved4Date
						,	[IsApproved_4]					=		@p_IsApproved4Approved

						,	[Approved5_By]					=		@p_Approved5ByID
						,	[Approved5_Date]				=		@p_Approved5Date
						,	[IsApproved_5]					=		@p_IsApproved5Approved

						,	[Approved6_By]					=		@p_Approved6ByID
						,	[Approved6_Date]				=		@p_Approved6Date
						,	[IsApproved_6]					=		@p_IsApproved6Approved

						,	[IsSafeMode]					=		@p_IsSaveMode	
						,	[IsDraftMode]					=		0

							WHERE 1=1
							AND	Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID		
			   
			COMMIT TRANSACTION

		END	
		END TRY
		BEGIN CATCH
				SET @tState = ERROR_MESSAGE()
				SELECT @tState		
				ROLLBACK TRANSACTION
		END CATCH
END --1
