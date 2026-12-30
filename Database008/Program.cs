//USE Hospital;
//Go
//----------------------------------------
//Create table PatientIndexDemo (
//Patient_Id int ,
//Patient_Name varchar (50) ,
//DOB date ,
//Ward_Id int 
//)


//insert into PatientIndexDemo 
//select P.Id , P.Name , P.DOB , P.WardId
//from Patients as p



//Create Clustered index IX_PatientIndexDemo_Patient_Id
//on PatientIndexDemo (Patient_Id )


//Go--1
//----------------------------------------
//Create table ConsultantIndexDemo (
//ConsultantId int  ,
//ConsultantName varchar (50) ,
//Salary decimal (10 , 2) 
//)

//insert into ConsultantIndexDemo
//select c.Id , c.Name , c.Salary
//from Consultants as c

//Create clustered index IX_ConsultantIndexDemo_ConsultantId
//on ConsultantIndexDemo(ConsultantId)
//Go--2
//----------------------------------------
//Create nonclustered index IX_PatientIndexDemo_Ward_Id
//on PatientIndexDemo(Ward_Id)
//--3
//----------------------------------------
//Create nonclustered index IX_ConsultantIndexDemo_Salary
//on ConsultantIndexDemo(salary)
//--Q4
//----------------------------------------
//Create table DrugAdministrationsIndexDemo(
//Nurse_ID int ,
//DrugCode int ,
//Patient_Id int ,
//Dosage varchar(50) ,
//[Date] date ,
//[Time]  time(7) 
//)

//insert into DrugAdministrationsIndexDemo 
//select da.NurseId , da.DrugCode , da.PatientId , da.Dosage , da.Dosage , da.Time
//from DrugAdministrations as da 

//Create nonclustered index IX_DrugAdministrationsIndexDemo_Patient_Id_DrugCode
//ON DrugAdministrationsIndexDemo (Patient_Id, DrugCode);
//Go--Q5
//----------------------------------------
//Create nonclustered index IX_PatientIndexDemo_Ward_Id
//on PatientIndexDemo(Ward_Id)
//Include (Patient_Name , DOB) ;
//Go--6
//----------------------------------------
//Create Unique Index UQ_ConsultantIndexDemo_ConsultantName
//On ConsultantIndexDemo(ConsultantName)
//Go--7
//----------------------------------------
//Create Table PatientDrugAssignmentDemo(
//PatientId int ,
//DrugCode varchar (50) ,
//[StartDate] date 
//)
//Create unique index UQ_PatientDrugAssignmentDemo_PatientId_DrugCode
//on PatientDrugAssignmentDemo(PatientId, DrugCode) ;
//Go--8
//----------------------------------------
//insert into PatientDrugAssignmentDemo(PatientId, DrugCode, [StartDate])
//Values (12 , 'Dm23' , '2002-02-02');
//Go
//insert into  PatientDrugAssignmentDemo (PatientId, DrugCode, [StartDate])
//Values (12, 'Dm23', '2020-02-02');
//Go--9
//----------------------------------------
//EXEC sp_helpindex 'dbo.Patients';
//--10
//----------------------------------------
//SELECT OBJECT_NAME(object_id) AS TableName, name AS IndexName, type_desc AS IndexType
//FROM sys.indexes
//WHERE name IS NOT NULL
//ORDER BY TableName, IndexName;
//--11
//----------------------------------------
//drop index IX_ConsultantIndexDemo_Salary on ConsultantIndexDemo;
//--12
//----------------------------------------
//create nonclustered index  IX_Patients_WardId_DOB
//on Patients (WardId, DOB);
//--13
//----------------------------------------
Create nonclustered index IX_DrugAdministrations_PatientId_DATE
on  DrugAdministrations (PatientId, [DATE])
include (DrugCode, Dosage);
--14
----------------------------------------