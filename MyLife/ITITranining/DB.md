# DB => is an organized collection of data, stored and managed so it can be easily accessed, updated, and retrieved efficiently , A collection of related data
هي مكان منظم لتخزين ال data عشان يبقي سهل تديرها و السرش و ال update واسترجاعها بكفاءة 
### why DB ?
- Organize data => البيانات مرتبة في جداول واعمدة 
- Easy access => - تقدر تبحث عن أي معلومة بسرعة باستخدام استعلام (query) بدل ما تدور يدويًا.
- Quick updates => - لو البيانات اتغيرت، تعدلها في مكان واحد بدل ما تعدل نسخ متعددة.
- Security & control => - تقدر تحدد مين يقدر يشوف أو يعدل البيانات.
- Avoid duplication => البيانات تبقي ف مكان واحد فقط وتتربط بالجداول الاخري الي ليها علاقة بيها 
Database Management System (DBMS): => software package , system to facilitate the creation and maintenace of computerized database.  هو نظام بيسهل انشاء قاعدة البيانات وصيانتها 
وهي الي بقدر بيها manage ال DB 
DB System =>  DBالي ب انشأ بيها ال  tool عبارة عن ال , software + DB => لغة 
زي SQL , MYSQL كدا بقا 
### Entity Relationship Diagram (ERD)=> identifies information required by the business by displaying the relevant entities and the relationships between them
بتحدد المعلومات الي بتتطلب business مش خلال بقا اني اقدر احدد ال entities وال relationships الي بينهم 
#### DB Administrator 
ده بيشوف ال db محتاجة resources قد ايه زي ram و security و processors 
__________________
#### Entity => اي شئ اقدر احفظ عنه بيانات , thing or object distinguishable from others اقدر اميزة عن الاخرين 

#EX Person , student , department 
وال entity بتبقي بتحتوي علي properties , attributes 
##### types for entity 
1. strong => can exist independently , has its own unique identifier (Primary Key). ,(_sufficient_)
لا يعتمد علي entity اخري عشان يبقي موجود وبيبقي له PK خاص به هو بيميزه 
2. Weak => An entity that cannot exist without being related to a strong entity; Therefore, it depends on a strong entity to create a unique identifier  _(_no sufficient_)
مش بيقدر ال entity ده بمفرده انه ينشأ pk ف بيعتمد علي entity strong عشان ينشأ pk 
وبيبقي لها Partial key وهي عبارة عن set of attributes بترتبط ب PK الخاص بال owner entity 

![[Pasted image 20250812020033.png]]
3. Associative Entity => An entity used to represent a many-to-many relationship between two entities. 
___________
#### Types of Attributes => the properties or fields that define an entity هو الي بيوصف ال entity 
1. Simple => له قيمة واحدة مجردة بدون تفاصيل , EX : gender , SSN 
2. Composite => يتكون من كذا واحد اخر وممكن استخرج منه تفاصيل اخري من قيمة ATT.  هو عبارة عن
EX : name = firstname + lastname  , Address = city + street + country
Can be divided into smaller meaningful parts
![[Pasted image 20250812062706.png]]
3. Multi-valued => ممكن يبقي له اكثر من قيمة عادي للشخص الواحد
EX : Color , Phone 
![[Pasted image 20250812063052.png]]
ده خلي بالك بقا بعد كدا بتفصله في table لوجده وتربطة بال entity الاساسي 
4. Derived => it’s calculated in run time , يعني بعرف قيمتة من قيم اخري موجودة 
EX: age , Birthdayبمعلومية ال 
![[Pasted image 20250812063553.png]]
وده مش بيتم فيه طلب قيمتة من ال user 
5. Complex => Composite + multivalued Ex (customer may have more address and address is composite from city and street
   ![[Pasted image 20250812063806.png]]
____________
#note
Attribute = Filed = Column => هو البيانات التي تخزن يعني 
Rectangles => Entities sets , Diamonds => Relationship sets , Ellipses => attributes 
خلي بالك بيبقي في attribute بيتحط علي ال relation لما يكون مقدرش احطة في entity معينة زي ايه كدا 
درجة طالب في كورس معين ف مقدرش احطها في entity student ولا في course لنها موجودة في ال 2 فبحطها في ال _Relationship_ الي بينهم 
ممكن يبقي نفس ال 2 entity يبقي ليهم اكثر من علاقة او __Relationship__ ازاي ده 
Employee manage Department , and work in Department 
______________
### Relationships => is an association among several entities 
#EX  Employee Hassan _works on_ the Department => work is Relationship between two entities 
#### Types of Relationships 
Degree of Relationships 
1. Unary , Recursive , EX موظف بيدير الموظفين الاخرين 
فتلاحظ هنا ان الموظف هو في نفس الوقت بيبقي manager ف كدا علاقتة تبقي _Unary_ 
between two instances of one entity types Ex:(person is married to person) 

![[Pasted image 20250812065252.png]]
2. Binary => between two instances of two entity types Ex:(employees work in department)
علاقة تربط بين 2 entity مختلفين 
![[Pasted image 20250812065407.png]]

3. Ternary=> among the instances of three entity types Ex:(hospital and penitent and medicine have shared relationship may be time) 
علاقة ثلاثية يعني تربط بين 3 entities مختلفين زي بردو كدا اما اقول _المورد يورد قطعة الغيار للمشروع_ ف المورد عبارة عن entity و قطعة الغيار entity و المشروع entity 
![[Pasted image 20250812065816.png]]
_____________________
### Cardinality of Relationship => how many instances of one entity will or must be connected to a single instance from the other entities
يعني انا في entity  فبسأل الشخص او الحاجة الواحدة الي في ال entity الي انا فيها دي ممكن ينفذ العلاقة الي بينة وبين ال entity الاخري كام مرة هل مرة ولا اكثر وبسأل من النحيتين خلي بالك 
1. One -To -One => each record in one table is associated with exactly one record in another table 
   يعني واحد فقط من entity يقدر يتعامل مع واحد فقط من ال entity الاخري وال entity الاخري واحد منه بردو يقدر يتعامل مع واحد فقط من ال entity الاولاني  
#EX  manger mange department and department have only one manger 
المدير بيدير قسم واحد والقسم الواحد بيديرة واحد فقط  
2. One - To - Many (1:N , 1:M )=> one record in the first table can be associated with many records in the second table, but each record in the second table is associated with only one record in the first table 
#EX القسم يدير عدة مشروعات والمشروع الواحد يديرة قسم واحد فقط 
Ex:(employee work in only one department and each department has many employees)

3. Many-to-Many(N : M) => : Many records in the first table can be associated with Many records in the second table and vice versa 
يعني الواحد من entity يقدر يتعامل مع مع اكثر من واحد من entity الاخري وال entity الاخر يقدر يتعامل مع اكثر من واحد من ال entity 
#EX worker work in Many projects and project have many workers 
والعلاقة دي بقا ينجم بتنتج _Bridge Entity_ بتحتوي علي 2 PK لكل entity 
______________
#### Participation => defines whether all entities in a particular entity set are required to participate in a relationship set
الي هو يعني هل كل ال entity هيشاركوا في العلاقة ولا لا 
1. Total =>Every entity in the entity set must participate in the relationship #EX All employee must be work for a department 
2. Partial => Not every entity in the entity set is required to participate in the relationship #EX Only some employee manage department 
![[Pasted image 20250812072406.png]]
كده الاحظ حاجة ان Weak entity لازم تكون _Total_ 
________________
في مرحلة تسبق اختيار ال PK بشوف فيها ال attribute الي لازم يبقي له قيمة ومايبقاش ب null وايضا يكون unique ف ده يسمي _Candidate key_ هو ممكن اختاره يبقي هو ال PK في ال entity وممكن لا 
#EX Email , SSN , ID => those Not null & unique value =_Candidate key_
can potentially be a primary key
_Alternate Key_ => candidate key that is **not** chosen as the primary key. 
هو مرشح لكني ما اخترتهوش يبقي PK 

لو انا بشوف مالقتش ولا واحد _Candidate key_ خالص يبقي كدا هختار اكثر من attribute مع بعض 2 او اكثر عشان يبقوا PK ففي الحالة دي هيبقي اسمهم _Composite Key_ لو معرفتش بقا اعمل ده ف اخترع attribute الي هو ID احطة وخلاص 
## Foreign Key => An attribute that refers to the primary key in another table , establish a link or relationship between data in two tables. هو بيربط جدول بجدول اخر وبيعرفني يعني ان الجدولين دول مربوطين ببعض 

Surrogate or identity key =>Pk ده بحطة لو معنديش اي حاجة خالص عايز اخليها 
مالقتش composite ولا candidate 
PK=> uniquely identifies value can’t repeated and can’t be null  
_______________
## Database Normalization => The process of structuring data to minimize duplication and inconsistencies. 
هو بيتعمل علي table هي موجودة بالفعل بس فيها بعض المشاكل ف بحاول احلها او اعملها normalize يعني ف بعمل اعادة هيكلة لل DB عشان اوصل لل correct 
Target => _breaking general table to two or more table_ بس في بينهم علاقة طبعا 

Types of functional dependency:
1. Full Functional Dependency: Attribute is fully Functional Dependency on a PK if its value is determined by the whole PK  
2. Partial Functional Dependency: Attribute if has a Partially Functional Dependency on a PK if its value is determined by part of the PK (Composite Key)
3. Transitive Functional Dependency: Attribute is Transitively Functional Dependency on a table if its value is determined by anther non-key attribute which itself determined by PK

**High Cardinality** = قيم مختلفة كثيرة جدًا (زي أرقام الهويات أو الإيميلات). 
> **Low Cardinality** = قيم قليلة مكررة كثير (زي النوع أو الحالة).
 ## **مثال:**

لو عندك جدول فيه مليون مستخدم:

- عمود **UserID**: كل قيمة مختلفة → **High Cardinality** (قيم فريدة جدًا).
    
- عمود **Gender**: قيمتين فقط ("Male", "Female") → **Low Cardinality** (قيم قليلة ومتكررة).
__________
#Question 
1. Which key uniquely identifies a record in a database table?

- A) Foreign Key
- B) Alternate Key
- **C) Primary Key**
- D) Composite Key
2. What is the role of a foreign key in a database?

- A) To uniquely identify each record.
- **B) To link two tables together.**
- C) To create a composite key.
- D) To ensure high cardinality.
3. What does high cardinality mean in the context of a database column?

- A) The column has many duplicate values.
- **B) The column has many unique values.**
- C) The column is used as a foreign key.
- D) The column can have null values.
4. Which type of participation ensures that every instance of an entity is involved in a relationship?

- A) Partial Participation
- **B) Total Participation**
- C) High Cardinality
- D) Composite Key
5. What is a composite key?

- A) A key that uniquely identifies a record with a single attribute.
- **B) A combination of two or more attributes that uniquely identify a record.**
- C) A foreign key in another table.
- D) A key with only unique values.

6. In database relationships, what does a one-to-many cardinality indicate?
- A) One record in one table is associated with exactly one record in another table.
- **B) One record in one table can be associated with multiple records in another table.**
- C) Multiple records in one table are associated with one record in another table.
- D) Multiple records in one table are associated with multiple records in another table.

7. What is an alternate key?
- A) A key that is always chosen as the primary key.
- **B) A candidate key that was not chosen as the primary key.**
- C) A key that ensures referential integrity.
- D) A key that consists of multiple attributes.
8.  What type of participation is indicated when not all instances of an entity need to be involved in a relationship?

- A) Total Participation
- **B) Partial Participation**
- C) High Cardinality
- D) Unique Key
What is the difference between a primary key and a candidate key?

- A) A primary key is a unique identifier for a record in a table, while a candidate key is any column or set of columns that can uniquely identify records.
- B) A primary key is a column that can contain null values, while a candidate key cannot.
- C) A primary key can be used to join tables, while a candidate key cannot.
- **D) A primary key is always selected from the candidate keys, while a candidate key is a potential primary key that is not necessarily selected.**
________________________________________
# SQL
> ** (Structured Query Language) is a standard language used to store, manage, and retrieve data from relational databases.

Transaction SQL => DDL, DML , DQL , DCL , TCL 
1. DDL => create , view , fun , drop , alter , select 
2. DML=> insert , delete , update ,merge 
3. DQL => Display data , select +aggregation fun , union , grouping , join , sub Query
4. DCL => Security & Performance  , grant , deny , revoke
5. TCL =>begin transaction , trigger & procedure , commit , rollback 
___________
### DDL 
1. how to create DB => `CREATE DATABASE NameDB;` 
2. how to create table 
Create table TableName (
Name att.  datatype constrain ,
);
اخر ATT مش بحط بعدية _,_  
#EX 
`-- create table with constraints`
`CREATE TABLE Students (`
  `StudentID INT PRIMARY KEY,`
  `FullName  VARCHAR(100) NOT NULL,`
  `Email     VARCHAR(150) UNIQUE,` // not duplicate but allow null كده هيبقي column واحد فقط في الحالة دي هو الي ب null والباقي لا عشان كدا مش هيبقي unique 
  `BirthDate DATE` 
`);`
  `CREATE TABLE Enrollment (`  // this case for _composite key_ 
  `StudentID INT,`
  `CourseID  INT,`
  `PRIMARY KEY (StudentID, CourseID)` // this composite key 
`);`

`CREATE TABLE Enrollment ( // _FOREIGN KEY_  // وخلي بالك لازم الاول اكون create student table` 
  `StudentID INT,`
  `CourseID  INT,`
  `FOREIGN KEY (StudentID) REFERENCES Students(StudentID)`
`);`

`create table Studentt (`
`Id int primary key,`
`name varchar(50) not null,`
`gpa decimal(10,3) not null,`
`Adderess varchar(100) default 'Cairo'`
`);`

`create table Course (`
 `C_id int primary key,`
 `c_name  varchar(30) ,`
 `s_Id int not null,`
 `Foreign key (s_Id) references Studentt(Id)`
`);`

  `Price DECIMAL(10,2) CHECK (Price > 0) // بحط condition` 
  
  `OrderDate DATE DEFAULT GETDATE()  بيحط قيمة default` 
  ## **Identity / Auto Increment**
  `CREATE TABLE Students (`
  `StudentID INT IDENTITY(1,1) PRIMARY KEY,` 
  `Name VARCHAR(100)`
`);`
3. how to drop DB 
`DROP DATABASE db_name;`
`DROP DATABASE IF EXISTS db_name;`
4. how to drop table 
`DROP TABLE table_name;`
`DROP TABLE IF EXISTS table_name;`
`DROP TABLE table1, table2; => بيحذف اكثر من واحد مرة واحجة` 


5. how to alter ? 
add new column 
`ALTER TABLE table_name`
`ADD column_name data_type;`
#EX 
`ALTER TABLE Students`
`ADD Email VARCHAR(100);`
add multi column 
`ALTER TABLE table_name`
`ADD (`
    `col1 data_type,`
    `col2 data_type`
`);`
delete column 
`ALTER TABLE table_name`
`DROP COLUMN column_name;`
rename table 
`ALTER TABLE old_table_name`
`RENAME TO new_table_name;`

change datatype 
`alter table emp alter column gender varchar(30);`

خلي بالك بقا كدا ينجم ان insert مافهاش where ها او اي شرط يعني هو معمول فقط لاضافة rows جديدة 

- **DROP**: يحذف الجدول بالكامل.
deletes the whole table structure.
-  **TRUNCATE**: يفرغ البيانات لكن يحتفظ بالهيكل.
removes all rows, keeps structure.
-  **DELETE**: يحذف بيانات بناءً على شرط، والهيكل يظل موجود.
removes specific rows with condition 

___________________
![[Pasted image 20250814165223.png]]

How to insert data ?
`INSERT INTO Students (ID, Name, Age)`
`VALUES` 
`(2, 'Mona', 21),`
`(3, 'Ali', 22);`
insert default value 
`INSERT INTO Students DEFAULT VALUES;`
 insert data form another table 
 `INSERT INTO Graduates (ID, Name, Age)`
`SELECT ID, Name, Age`
`FROM Students`
`WHERE Age > 21;`
partial column 
`INSERT INTO Students (Name, Age)`
`VALUES ('Sara', 19);`
another ex 
`INSERT INTO Students`
`VALUES (1, 'Ahmed', 20);`
______________
How to update column ?
`UPDATE table_name`
`SET column1 = value1, column2 = value2`
`WHERE condition;`
#EX 
 `Update emp set gender =1 where emp.E_Id =77;`
 - **`WHERE`** علشان تحدد الصفوف اللي هتتعدل (لو شيلتها، هيتعدل كل الجدول). 
 update multi column 
  `Update emp set gender =1 ,E_Salary =6000 where emp.E_Id =7;`
change all rows => دي خطر لو مش قاصدها ها 
`UPDATE Employees`
`SET Bonus = 1000;`
#Another_EX 
 `Update emp set gender =1 ,E_Salary =6100 where emp.E_Id =7 And emp.E_Salary >4000;`

delete specific row how ?
`delete from emp where  emp.E_Id =2;`
make specific col all row = null 
`update emp set E_Name =null;`
_____________
How to display data ? 
`select * from Emp => this display all row an columns data in this table` 
display columns not all ? 
 `select E_Id,E_Name from emp;`  // كدا هنا انا بطبع كل ال row for name id only 
طب لو عايز بقا احدد rows معينة وايضا columns معينة ف اكيد هنا هحط _where_
 `select E_Id,E_Name from emp where emp.E_Salary >3000;` 
 - **`SELECT`** → تحدد الأعمدة اللي عايز تعرضها.
 - **`FROM`** → تحدد الجدول اللي هتجيب منه البيانات.
 use Aliases name when display data 
`SELECT FirstName AS FName, LastName AS LName`
`FROM Employees;`
Order by 
`select E_Id,E_Name as Name,E_Salary as Salary`  
 `from emp where emp.E_Salary >3000 order by Emp.E_Salary desc;`  من الكبير للصغير 
 وال default بيبقي من الصغير للكبير الي هي تساوي _keyword asc_ 
 `Select E_Fname + '  ' + E_Sname from emp ;` لازم يكونوا نفس ال datatype 

`select E_Id,E_Name as [Full name],E_Salary as Salary`    // [Full name]  دي بتخليني اقدر اطبع اسم بمسافة 
 `from emp where emp.E_Salary >3000 order by Emp.E_Salary asc ;`
Select col value is Null or is Not Null 
`select E_Id,E_Name as [Full name],E_Salary as Salary`  
 `from emp where emp.E_Salary >3000 and emp.gender is null order by Emp.E_Salary asc ; // write is null or is not null` 
ماينفش احط ال Null في equation ها 
Print Unique value only 
 `select Distinct E_name from emp ;` keyword Distinct
 دي بتطبع ال _unique value_ وايضا بتعمل ده ازاي بترتبهم الاول ثم بتحذف المتكرر 
 If write where address = 'Alex' and 'Cairo' // is Not Correct ❌ 
ليه عشان اكيد مش هلاقي  row فيه قيمتين ف نفس الوقت انه Alex و Cairo ف ده غلط 
Correct => 'Alex' or 'Cairo'  || or Use Keyword _in_ (_____,______,_____) 
and use in different Column عشان يبقي ليها معني 
#EX  `select Distinct E_name from emp` 
`where emp.E_Add='Alex' and emp.E_Salary>3000 ;`
الـ **`IN`** من أهم الـ **keywords** في SQL وبتستخدم لما تحب تقارن قيمة عمود بمجموعة قيم بدل ما تكتب شروط كتير بـ `OR` 
`SELECT column1, column2, ...`
`FROM table_name`
`WHERE column_name IN (value1, value2, value3, ...);`
#EX 
 `select E_name,E_Add from emp` 
 `where emp.E_Add in ('Alex','Cairo' ,'Assiut') ;`
Not in 
 `select E_name,E_Add from emp` 
 `where emp.E_Add not in ('Cairo' ,'Assiut') ;` 
 هنا بيجيب بقا ال emp الي محافظتهم مش Cairo or Assiut  
 Range 
 `select E_name,E_Add from emp where` 
 `emp.E_Salary >=4000 and emp.E_Salary<= 7000  ;` this not use Keyword between 
Use Between 
`select E_name,E_Add from emp where` 
  `emp.E_Salary between 4000 and 7000 ;` 
  خلي بالك هنا حط الرقم الصغير الاول عشان لو حطيت الكبير مش هيطبعلك حاجة 
  ____________________
  تعالي طيب نخش علي بعض الاسئلة علي الاجزاء الي اخدناها قبل ما نخش علي التقيل يانجم  
  What is the correct execution order of SQL clauses in a query?

- A) SELECT → WHERE → GROUP BY → ORDER BY → HAVING
- **B) FROM → WHERE → GROUP BY → HAVING → SELECT → ORDER BY**
- C) SELECT → FROM → WHERE → GROUP BY → HAVING → ORDER BY
- D) SELECT → FROM → HAVING → GROUP BY → WHERE → ORDER BY

.Given the following query, what will be the result if the DISTINCT keyword is omitted?

SELECT DISTINCT department, COUNT(employee_id)
FROM employees
GROUP BY department;

- A) The query will return all rows, including duplicates.
- `B) The query will return the same result as with DISTINCT.`
- C) The query will return an error.
- D) The query will return only unique departments without counting employees.

What will be the output of the following SQL query?

SELECT name, salary
FROM employees
WHERE salary BETWEEN 3000 AND 5000
ORDER BY salary DESC;

- A) Employees with salaries between 3000 and 5000, ordered by salary ascending.
- **B) Employees with salaries between 3000 and 5000, ordered by salary descending.**
- C) All employees ordered by salary descending.
- D) All employees with salaries between 3000 and 5000, ordered by name.
_____________
## Join => this statement allows us to access information from two or more tables at once .
#### types of join 
- Cross join => - بيرجع **حاصل الضرب الديكارتي** (Cartesian Product) بين الجدولين.
- كل صف من الجدول الأول بيتجمع مع كل صف من الجدول التاني. 
Syntax 
`SELECT *`
`FROM Products`
`CROSS JOIN Categories;`

  `select E_name,Dname from emp ,Dept ;`
  #Another_EX 
    `select E_name ,Dname from emp cross join Dept ;`
هي هي الي فوق لكن بدل , كتبت cross join 
- Self join => Use in unary relationship 
`SELECT A.EmployeeName AS Emp, B.EmployeeName AS Manager`
`FROM Employees A`
`INNER JOIN Employees B`
`ON A.ManagerID = B.EmployeeID;`
هنا مثلا عايز اعرف اسم الموظف بمين المدير بتاعه فهو بردو موظف ف هيبقي كدا join مع نفس ال Table 

- Inner join => return data that have matching values in both tables  يعني بيجيب المشترك مابينهم
- ![[Pasted image 20250815070433.png]]

`select  E_name from emp E`
  `inner join Dept D on E.D_Id=D.Did;`
  #Another_EX `SELECT Orders.OrderID, Customers.CustomerName`
`FROM Orders`
`INNER JOIN Customers`
`ON Orders.CustomerID = Customers.CustomerID;`
خلي بالك لو هتستخدم _,_ يبقي معاها _where_ طب لو _inner join_ يبقي معاها _on_ 
`select  E_name from emp E`
  `, Dept D where E.E_Id=D.Did;`
  - Left Outer Join => return all records from the left table and matched records in right table 
  ![[Pasted image 20250815071814.png]]
  ### 2. **LEFT JOIN** (أو **LEFT OUTER JOIN**)
  Syntax 
  `SELECT Customers.CustomerName, Orders.OrderID`
`FROM Customers`
`LEFT JOIN Orders`
`ON Customers.CustomerID = Orders.CustomerID;`

`select  E_name from emp E`
  `left outer join Dept D on E.E_Id=D.Did;` 
  ممكن اكتب left join او left outer join ال 2 صح 
  - Right Outer Join => return all records from the right table and matched records in left table
  - بيرجع كل الصفوف من الجدول اليمين + البيانات المطابقة من الجدول اليسار. 
  ![[Pasted image 20250815072518.png]]
  `select  E_name from emp E`
  `right outer join Dept D on E.E_Id=D.Did;`

`SELECT Orders.OrderID, Customers.CustomerName`
`FROM Orders`
`RIGHT JOIN Customers`
`ON Orders.CustomerID = Customers.CustomerID;`
- Full Outer Join => return all records when there is a match in either the left table or right table 
- بيرجع كل الصفوف من الجدولين، وأي مكان مفيهوش تطابق بيكون `NULL`. 
`SELECT Customers.CustomerName, Orders.OrderID`
`FROM Customers`
`FULL JOIN Orders`
`ON Customers.CustomerID = Orders.CustomerID;`

`select  E_name from emp E`
  `full outer join Dept D on E.E_Id=D.Did;` اكني بقوله جبلي كل الموظفين والاقسام سواء بينهم اشتراك او لا 
  ![[Pasted image 20250815075710.png]]
  
`SELECT Customers.CustomerName, Orders.OrderID`
`FROM Customers`
`FULL JOIN Orders`
`ON Customers.CustomerID = Orders.CustomerID;`

`select  E_name from emp E`
`full outer join Dept D on E.E_Id=D.Did;`
____________
Like 
`SELECT column_name`
`FROM table_name`
`WHERE column_name LIKE 'pattern';`
  `select E_name from emp E where E.E_Name like 'a%'; // هنا بيجيب كل الاسامي الي تبدا بحرف ال a` 
  `'%a%' // هنا فيها حرف ال a في اي مكان` 
  `'_a%'` // اي حرف ف الاول مش مع=هم المهم الحرق التاني a 
  في patterns كتير بقا عدي علي قد ما تقدر عليهم ينجم 🤨
  وخلي بالك بردو في NOT LIKE يعني اكنه بقا هقولو جبلي الي غير هذا 
  _____________________
  #### Aggregation => هما عبارة عن fun جاهزة بستخدمها , Built in FUN 
  #EX  Count , Min , Max , Sum , Average   
    `select min(E.E_Salary) from emp E ;`
  `select sum(E.E_Salary) from emp E ;`
  `select avg(E.E_Salary) from emp E ;`
  كده في كل واحد هو بيطبع فقط رقم للاصغر مرتب ولاكبر والمجموع بتاع المرتبات كلها و المتوسط كدا فقط 
  طب انا بقا عايز يطبعلي ال min salary مع اسم الشخص الي له اقل مرتب ده 
    `select min(E.E_Salary) ,E_name from emp E ;`  // ده غلط طبعا ❌ 
    لاني عايز ادمج كذا row للاسامي كلها بتاعت الموظفين مع row واحد ل min salary ف طبعا مش منطقي ف الحل بقا هنا اننا نستخدم _Group by_ 
    يبقي معلومة لازم ابقي عارفها مادام معايا aggregation fun مع column عادي يبقي هنا هستخدم _group by_ يبقي الي بيحصل اني بقا ال rows بقسمهم لجروبات علي حسب ال column العادي ويبقي فيه كل group الناتج بتاع ال aggregation fun 
    #EX 
      `select sum(E.E_Salary) ,E_name from emp E group by E.E_Name ;`
      طب افرض بقا بعد ما مقسمهم جروبات كدا ف بردو عايز احط شرط ان يتعرضلي مثلا فقط الي مجموع مرتباتهم اكبر من 3000 مثلا فهنا غلط احط where مع group by ف الحل بنستخدم _having_
    `select sum(E.E_Salary) ,E.D_Id  from emp E`
  `group by E.D_Id having sum(E.E_Salary)>3000;`    
  لو عايز اكتب where فهي بتكتب قبل group by لكن having هي الي بتيجي بعد group by يعني having هي المسئولة عن فلترة ال groups ازاي يعني لان كل groups بيقي احتمال الاكبر هو مجموعة من ال rows ف انا في group معين مش عايزو لا يحقق الشرط بتاعي ف هظهرة خالص باستخدام ال having لكن بقا ال where هي مسئولة عن فلترة ال rows يعني بتمشي علي row row عشان تشوف مين بيحقق الشرط ومين لا 
  Code Where + Having 
  `select sum(E.E_Salary)  , E.D_Id form emp E` 
  `where E.Address like 'a%'` 
  `group by E.D_Id having sum(E.E_Salary)>10000;`  
 -  ال columns الي كاتبها في ال select مع aggregation fun دول الي بعمل بيهم group by يعني لو كات في ال select 2 columns مش داخل aggregation يبقي لازم احطهم بعد ال group by لو ماعملتش كدا هيطلع ايرور 
 -  وايضا مش لازم نفس aggregation fun هي هي الي اعمل بيها having ممكن واحدة مختلفة عادي بس المهم ال having بيبقي ب aggregation fun مش شرط عادي زي where
 ______________________________

#### Sub Query=> output of Query is input in another Query , query nested inside another SQL query 
#EX 
`select * from emp E`
  `where E.E_Salary >(select avg(E.E_Salary) from emp E );`
ال select التانية هي الي هتتنفذ الاول ثم الاولي الي ف الاول خالص عشان بيطلع منها ناتج ده يبقي بقا الف الشرط where  فهنا هو بيجيب الموظفين الي مرتبهم اعلي من المتوسط 
#Another_EX `SELECT Name,`
       `(SELECT COUNT(*)` 
        `FROM Orders` 
        `WHERE Orders.CustomerID = Customers.ID) AS OrderCount`
`FROM Customers;`
كل عميل بيظهر مع عدد الطلبات الخاصة بيه. 
____________

#### Set Operators 
1. UNION => - **وظيفته:** يدمج نتائج استعلامين أو أكثر في نتيجة واحدة، **ويشيل القيم المكررة** تلقائيًا.
شروطة بقا 
- لازم في كل select نفس عدد ال columns 
- لازم يبقوا same order 
- لازم يبقي نفس ال datatype 
#EX `select E.E_Name from emp E` 
  `Union Select D.Dname from Dept D ;`
2. UNION ALL زيه زي الي فوق بالظبط لكن بقا _مش بيشيل القيم المتكررة_
وله نفس الشروط بردو 
#EX 
`select E.E_Name from emp E` 
  `Union all Select D.Dname from Dept D ;`
  3. INTERSECT => - **وظيفته:** بيرجع الصفوف المشتركة بين استعلامين (القيم اللي موجودة في الاثنين مع بعض).
  #EX 
  `SELECT Name FROM Customers_US`
`INTERSECT`
`SELECT Name FROM Customers_UK;`  هيرجع أسماء العملاء اللي موجودين في الجدولين معًا.
#Another_EX 
`select E.D_Id from emp E` 
  `intersect Select D.ID from Deptt D ;`
  4. EXCEPT => - **وظيفته:** بيرجع الصفوف اللي موجودة في الاستعلام الأول **ومش موجودة** في التاني.
  #EX 
  `select E.D_Id from emp E` 
  `EXCEPT Select D.Did from Dept D ;` 
  وكله لازم بيبقي مترتب وبيشيلوا المتكرر واعدا _Union all_ فقط 
  5. ANY => - **وظيفته:** بيستخدم للمقارنة مع أي قيمة من قيم الاستعلام التاني. 
  - دايمًا بيجي مع شرط زي `=`, `<`, `>`. 
  #EX 
  `SELECT Name, Salary`
`FROM Employees`
`WHERE Salary > ANY (`
    `SELECT Salary FROM Employees WHERE Department = 'HR'`
`);`
_______________
**index** in a database is a data structure that improves the speed of data retrieval operations on a table, at the cost of additional space and slower write operations

- Index is a data structure that improves query performance by enabling fast lookups.
هو بيسرع عملية السرش و واسترجاع البيانات بسرعة ولكن بيخلي بقا عملية الاضافة والتعديل ابطأ 
**استخدامه / ليه بنستعمله:**

- تسريع **عمليات البحث (SELECT)**.
    
- تحسين أداء **JOIN** و**ORDER BY**.
- لما تعمل `SELECT * FROM Students WHERE Name = 'Ali'`، هيمر على الصفوف واحد واحد لحد ما يلاقي "Ali" (بطيء). فمثلا انت عندك مليون طالب 😨
Solve => `CREATE INDEX idx_students_name ON Students(Name)`; 

- دلوقتي البحث هيتم زي البحث في كتاب له فهرس — يقفز مباشرة للمكان بدل ما يقلب الصفحات كلها.
وملحوظة هو بيشتغل بطريقتين الي هما ايه بقا 
- B-Tree Index 
- Hash Index

________________________________________
**view** in a database is a virtual table based on the result of an SQL query. It does not store data itself but displays data from one or more tables.
هو **جدول وهمي (افتراضي)** ناتج من استعلام هو ما بيخزنش البيانات بنفسه، لكن بيعرض بيانات من جدول أو أكتر حسب الاستعلام اللي اتعمل منه.
**استخدامه / ليه بنستعمله:**

- تبسيط الاستعلامات المعقدة (بدل ما تعيد نفس الـ JOIN كل مرة).
    
- إخفاء تفاصيل معينة عن المستخدم (لأغراض الأمان).
    
- تسهيل عرض بيانات معينة من جداول متعددة.
#EX 
عندك جدول `Students` وجدول `Grades`.  
بدل ما تعمل استعلام طويل كل مرة لعرض الطالب ودرجته، ممكن تعمل View:

`CREATE VIEW StudentGrades AS SELECT s.Name, g.Grade FROM Students s JOIN Grades g ON s.ID = g.StudentID;` 
بعد كده، ممكن تتعامل مع الـ View كأنه جدول عادي: 
`SELECT * FROM StudentGrades;`


25. In which scenario would you use the HAVING clause?
- A) To filter rows before grouping them.
- **B) To filter groups after aggregating them.**
- C) To specify columns to be selected.
- D) To join multiple tables.
25. What does the JOIN clause do in SQL?
- **A) Combines rows from two or more tables based on a related column.**
- B) Removes rows from one table based on another table.
- C) Orders the result set based on one or more columns.
- D) Filters rows in the result set based on a condition.
 __________________________________________
 _______________
 
  


  
  



  


  

 
























