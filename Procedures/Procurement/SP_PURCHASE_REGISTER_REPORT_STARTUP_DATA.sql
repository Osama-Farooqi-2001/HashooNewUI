USE [PSL]
GO

/****** Object:  StoredProcedure [dbo].[SP_PURCHASE_REGISTER_REPORT_STARTUP_DATA]    Script Date: 9/13/2024 3:17:39 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Reshma Adil>
-- Create date: <Create Date,to get purchase register startup data,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[SP_PURCHASE_REGISTER_REPORT_STARTUP_DATA]
	-- Add the parameters for the stored procedure here
	@UserID NVARCHAR(100)
AS
BEGIN
		SELECT DISTINCT SSM.Supplier_ID, SSM.Supplier_Name 
		FROM setup_supplier_master SSM
		INNER JOIN PURCHASE_ORDER_MASTER POM ON POM.Supplier_ID = SSM.Supplier_ID
		WHERE SSM.IsActive = 1
		ORDER BY SSM.Supplier_Name

		SELECT '01/' + CONVERT(VARCHAR(4) , MONTH(GETDATE())) + '/' + CONVERT(VARCHAR(4) ,YEAR(GETDATE())) AS From_Date, CONVERT(VARCHAR(10), GETDATE(), 103) AS To_Date

		select swm.Warehouse_ID, swm.Warehouse_Name
		from  setup_warehouse_master swm  
		where swm.IsActive=1

		SELECT DISTINCT SBM.Branch_ID AS BranchId, SBM.Branch_Name AS BranchName
		FROM PURCHASE_ORDER_MASTER POM		
		INNER JOIN	SETUP_BRANCH_MASTER							SBM				ON SBM.Branch_ID = POM.Branch_ID
		WHERE 1=1		
		ORDER BY SBM.Branch_Name
END
GO


