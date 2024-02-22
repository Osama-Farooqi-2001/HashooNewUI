Alter table SETUP_FUNCTIONAL_TITLE_MASTER
add [Created_By] [nvarchar](60)
Alter table SETUP_FUNCTIONAL_TITLE_MASTER
add [Created_Date] [datetime]
Alter table SETUP_FUNCTIONAL_TITLE_MASTER
add [Modified_By] [nvarchar](60)



--insert into SECURITY_FORMS (Form_ID,Form_Name,Description,Module_ID,Created_By_ID,Created_Date)
--values (416,'Setup Designation','Setup Designation',1,'azhar.ayoub',GETDATE())
--		,(417,'Change AR Routing','Change AR Routing',1,'azhar.ayoub',GETDATE())
--		,(418,'Change GP Routing','Change GP Routing',1,'azhar.ayoub',GETDATE())
--		,(419,'Change IR Routing','Change IR Routing',1,'azhar.ayoub',GETDATE())
--		,(420,'Change MC Routing','Change MC Routing',1,'azhar.ayoub',GETDATE())
--		,(421,'Change PA Routing','Change PA Routing',1,'azhar.ayoub',GETDATE())
--		,(422,'Change SUP Routing','Change SUP Routing',1,'azhar.ayoub',GETDATE())
--INSERT INTO SECURITY_MODULES_DETAIL(Form_ID,Module_ID)
--VALUES(416,1)
--	,(417,1)
--	,(418,1)
--	,(419,1)
--	,(420,1)
--	,(421,1)
--	,(422,1)
