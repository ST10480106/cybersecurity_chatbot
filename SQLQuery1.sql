-- creating a database called prog_tasks --
create database prog_tasks;

-- use the prog_tasks database --
use [prog_tasks];

-- creating a table --
-- columns are task_id , task_name , task_description , task_dueDate , task_status --
create table demo_tasks(
task_id int primary key identity(1,1) ,
task_name varchar(100) ,
task_description varchar(100) ,
task_dueDate varchar(20) ,
task_status varchar(20)
);

-- select all from the table demo_tasks --
select * from demo_tasks;