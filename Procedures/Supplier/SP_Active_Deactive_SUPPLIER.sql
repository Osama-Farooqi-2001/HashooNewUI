IF OBJECTPROPERTY(OBJECT_ID('SP_Active_Deactive_Supplier'), N'IsProcedure') = 1
DROP PROCEDURE SP_Active_Deactive_Supplier
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- To Activate / Deactive a Suppliers.

HA = Hussain ALI

<ChangeLog>

Change No:   Date:				Author:		Description:                          
_________    ___________		_______		_____________________________________
  001       06-10-2022			HA			Created.

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_Active_Deactive_Supplier]--1,1 
(
	@Supplier_Request_Master_ID INT
   ,@Active      BIT
) 
AS 
  BEGIN 
	    Update  supplier_request_master 
	  set IsActive=@Active    
	  WHERE	 
	  Supplier_Request_Master_ID=@Supplier_Request_Master_ID
	  --now updating in the actual table
      Update  setup_supplier_master 
	  set IsActive=@Active    
	  WHERE	 
	  Supplier_ID=(select top 1 Supplier_ID from supplier_request_master where  Supplier_Request_Master_ID=@Supplier_Request_Master_ID and Supplier_ID!=0)

  END 