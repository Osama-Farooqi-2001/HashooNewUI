Insert into SECURITY_FORMS ( Form_ID, Form_Name, Module_ID, Created_By_ID, Created_Date,IsActive) values (357,'Setup Item Group Mapping with COA',1,'azhar.ayoub',Getdate(),1)
Insert into SECURITY_FORMS ( Form_ID, Form_Name, Module_ID, Created_By_ID, Created_Date,IsActive) values (353,'Setup Department Mapping with COA',1,'azhar.ayoub',Getdate(),1)
Insert into SECURITY_FORMS ( Form_ID, Form_Name, Module_ID, Created_By_ID, Created_Date,IsActive) values (354,'Setup Supplier Mapping with COA',1,'azhar.ayoub',Getdate(),1)
Insert into SECURITY_FORMS ( Form_ID, Form_Name, Module_ID, Created_By_ID, Created_Date,IsActive) values (355,'Setup Tax Mapping with COA',1,'azhar.ayoub',Getdate(),1)
Insert into SECURITY_FORMS ( Form_ID, Form_Name, Module_ID, Created_By_ID, Created_Date,IsActive) values (356,'Setup Purchase Jv Posting',1,'azhar.ayoub',Getdate(),1)
 
Insert into SECURITY_MODULES_DETAIL
Values(357,1)
Insert into SECURITY_MODULES_DETAIL
Values(353,1)

Insert into SECURITY_MODULES_DETAIL
Values(354,1)

Insert into SECURITY_MODULES_DETAIL
Values(355,1)
Insert into SECURITY_MODULES_DETAIL
Values(356,1)

 




INSERT INTO Com_Config(Config_Value,Config_Paramater,From_Date,To_Date,Created_Date,Created_By,Is_Active)
values('FBINV','Purchase',Getdate(),Getdate(),Getdate(),1,1) 


INSERT INTO Com_Config(Config_Value,Config_Paramater,From_Date,To_Date,Created_Date,Created_By,Is_Active)
values('TGST','Tax',Getdate(),Getdate(),Getdate(),1,1) 


INSERT INTO Com_Config(Config_Value,Config_Paramater,From_Date,To_Date,Created_Date,Created_By,Is_Active)
values('FBINV','Supplier',Getdate(),Getdate(),Getdate(),1,1) 

Alter table Com_Config
Alter column Config_Value Nvarchar (100)




INSERT INTO Com_Config(Config_Value,Config_Paramater,From_Date,To_Date,Created_By,Created_Date,Is_Active)
values('FBCON','Consumption',getdate(),getdate(),1,getdate(),1)


INSERT INTO Com_Config(Config_Value,Config_Paramater,From_Date,To_Date,Created_By,Created_Date,Is_Active)
values('FBTRF','ConsumptionTrans',getdate(),getdate(),1,getdate(),1)


INSERT INTO Com_Config(Config_Value,Config_Paramater,From_Date,To_Date,Created_By,Created_Date,Is_Active)
values('FBTRN','ConsumptionEG',getdate(),getdate(),1,getdate(),1)


select *
from SECURITY_FORMS

insert into SECURITY_FORMS(Form_ID, Form_Name, Module_ID, Created_By_ID, Created_Date,IsActive)
values (361,'Setup Consumption Jv Posting',1,'azhar.ayoub',GETDATE(),1)
insert into SECURITY_FORMS(Form_ID, Form_Name, Module_ID, Created_By_ID, Created_Date,IsActive)
values (358,'Setup Item Group Mapping with COA Report',1,'azhar.ayoub',GETDATE(),1)
insert into SECURITY_FORMS(Form_ID, Form_Name, Module_ID, Created_By_ID, Created_Date,IsActive)
values (359,'Setup Supplier Mapping with COA Report',1,'azhar.ayoub',GETDATE(),1)
insert into SECURITY_FORMS(Form_ID, Form_Name, Module_ID, Created_By_ID, Created_Date,IsActive)
values (360,'Setup Department Mapping with COA Report',1,'azhar.ayoub',GETDATE(),1)


--select *
--from SECURITY_MODULES_DETAIL

INSERT INTO SECURITY_MODULES_DETAIL
Values(361,1)

INSERT INTO SECURITY_MODULES_DETAIL
Values(358,1)

INSERT INTO SECURITY_MODULES_DETAIL
Values(359,1)

INSERT INTO SECURITY_MODULES_DETAIL
Values(360,1)

INSERT INTO SETUP_PAGING_MASTER
Values(360,100)
 
 
INSERT INTO SETUP_PAGING_MASTER
Values(359,100)

INSERT INTO SETUP_PAGING_MASTER
Values(358,100)