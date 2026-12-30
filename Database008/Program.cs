USE Hospital;
Go
----------------------------------------
Create table PatientIndexDemo (
Patient_Id int ,
Patient_Name varchar (50) ,
DOB date ,
Ward_Id int 
)


insert into PatientIndexDemo 
select P.Id , P.Name , P.DOB , P.WardId
from Patients as p



Create Clustered index IX_PatientIndexDemo_Patient_Id
on PatientIndexDemo (Patient_Id )


Go--1
----------------------------------------