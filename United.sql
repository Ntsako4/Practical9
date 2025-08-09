Create Database United_Global_University
GO
use United_Global_University

CREATE TABLE Club
(
Club_ID int primary key identity(1,1) Not Null,
Club_Name VARCHAR(25),
Membership_fee money
)
go
insert into Club values('Blue Sky','800')
insert into Club values('Rotary','700')
insert into Club values('Red Hat','430')
insert into Club values('Spicy','560')
go

Create Table Members
(
Member_ID int Primary Key identity(1,1)NOT NULL ,
Member_FullName varchar(20),
Club_ID INT NOT NULL,
Age INT NOT NULL,
Membership_fee MONEY NOT NULL,
CONSTRAINT FK_Members_Club FOREIGN KEY (Club_ID) REFERENCES Club(Club_ID)
)
go

select * from Club
select * from Members