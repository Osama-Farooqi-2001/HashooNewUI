IF OBJECTPROPERTY(OBJECT_ID('SP_AUTO_ACCEPT_PURCHASE_ORDER'), N'IsProcedure') = 1
DROP PROCEDURE SP_AUTO_ACCEPT_PURCHASE_ORDER
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get PO Attachment Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-03-2018       ZA			  Script Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_AUTO_ACCEPT_PURCHASE_ORDER] 
 
AS
BEGIN
insert into HHL.dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO(User_ID,Transaction_ID,Form_ID,ActivityType_ID,Activity_Date,Sent_To,Send_Date,Reason_ID,Sent_To_Type)

select ssm.User_ID,pom.Purchase_Order_ID,82,4,getdate(),ssm.Supplier_ID,GETDATE(),16,'S'
from HHL.dbo.PURCHASE_ORDER_MASTER pom
inner join HHL.dbo.setup_supplier_master ssm on pom.Supplier_ID= ssm.Supplier_ID
where 1=1
and Is_last_Approval = 1
and Status_ID = 1
and IsSupplierApproved  IS NULL
and DATEDIFF(second, ISNULL(Approved2_Date,ISNULL(Approved3_Date,Approved4_Date)), Getdate()) / 3600.0 >= 48
and AMR_TYPE_ID <> 10
and Branch_ID <> 1


update HHL.dbo.PURCHASE_ORDER_MASTER
set  IsSupplierApproved = 1,IsSupplierApprovedDate = GETDATE()
where 1=1
and Is_last_Approval = 1
and Status_ID = 1
and IsSupplierApproved  IS NULL
and DATEDIFF(second, ISNULL(Approved2_Date,ISNULL(Approved3_Date,Approved4_Date)), Getdate()) / 3600.0 >= 48
and AMR_TYPE_ID <> 10
and Branch_ID <> 1



insert into PSL.DBO.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO(User_ID,Transaction_ID,Form_ID,ActivityType_ID,Activity_Date,Sent_To,Send_Date,Reason_ID,Sent_To_Type)

select ssm.User_ID,pom.Purchase_Order_ID,82,4,getdate(),ssm.Supplier_ID,GETDATE(),16,'S'
from PSL.DBO.PURCHASE_ORDER_MASTER pom
inner join setup_supplier_master ssm on pom.Supplier_ID= ssm.Supplier_ID

where 1=1
and Is_last_Approval = 1
and Status_ID = 1
and IsSupplierApproved  IS NULL
and DATEDIFF(second, ISNULL(Approved2_Date,ISNULL(Approved3_Date,Approved4_Date)), Getdate()) / 3600.0 >= 48
and AMR_TYPE_ID <> 10
and Branch_ID <> 1

update PSL.DBO.PURCHASE_ORDER_MASTER
set  IsSupplierApproved = 1,IsSupplierApprovedDate = GETDATE()
where 1=1
and Is_last_Approval = 1
and Status_ID = 1
and IsSupplierApproved  IS NULL
and DATEDIFF(second, ISNULL(Approved2_Date,ISNULL(Approved3_Date,Approved4_Date)), Getdate()) / 3600.0 >= 48
and AMR_TYPE_ID <> 10
and Branch_ID <> 1

END