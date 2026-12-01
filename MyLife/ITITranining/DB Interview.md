### What is the difference between **SQL** and **NoSQL**?

**العربي:**

- SQL = structured, جداول وعلاقات، زي MySQL, PostgreSQL.
    
- NoSQL = مرن أكتر (documents, key-value, graph) زي MongoDB.
    

**English:**

- SQL: structured, relational, table-based.
    
- NoSQL: flexible, non-relational, document/key-value/graph-based.


### 2. What is the difference between **Primary Key** and **Foreign Key**?

**العربي:**

- Primary Key = يميز الصف uniquely داخل الجدول.
- يميز ال row عن بعضها ان يبقي مافيش 2 rows لهم نفس ال value 
    
- Foreign Key = يربط جدول بجدول تاني (reference).
    

**English:**

- Primary Key: uniquely identifies a row in a table.
    
- Foreign Key: establishes a relationship between two tables.

### 4. What is **Normalization**?  Normalization is the process of organizing a database to reduce redundancy and improve data integrity.

**العربي:**

- تنظيم البيانات في جداول لتقليل التكرار (1NF, 2NF, 3NF…).
    

**English:**

- Process of structuring a database to reduce redundancy and improve consistency (1NF, 2NF, 3NF…).

### 9. What are **ACID properties** in DB?

**العربي:**
- Atomicity: العملية كاملة أو تفشل.
    
- Consistency: يحافظ على القوانين.
    
- Isolation: العمليات مستقلة.
    
- Durability: البيانات محفوظة حتى بعد crash.
    

**English:**

- Atomicity, Consistency, Isolation, Durability → guarantees reliable transactions.
### 1. أنواع الـ Constraints وبتتكتب فين؟

**العربي:**  
الـ constraint بيتكتب جوه إنشاء الجدول (CREATE TABLE) أو بعده (ALTER).  
أنواعه:

- **PRIMARY KEY** → يميز الصف uniquely.
    
- **FOREIGN KEY** → يربط جدول بجدول تاني.
    
- **UNIQUE** → قيم غير مكررة.
    
- **NOT NULL** → لازم قيمة.
    
- **CHECK** → شرط معين.
    
- **DEFAULT** → قيمة افتراضية.

- SELF JOIN → جدول بيربط نفسه بنفسه (يقارن صفوف داخل نفس الجدول).

### 4. Query: تاني أعلى مرتب في جدول employees؟
`SELECT MAX(salary)` 
`FROM employees` 
`WHERE salary < (SELECT MAX(salary) FROM employees);`

### 5. يعني إيه View؟

**العربي:**

- View = جدول وهمي معمول من SELECT query.
    
- فائدته: تبسيط queries، أمان (تدي بيانات محددة).
    

**English:**

- View is a virtual table created from a query.
    
- Used for simplicity, security, reusability.

### 6. الـ Index؟

**العربي:**

- زي فهرس الكتاب → بيخلي البحث أسرع.
    
- لكنه بيستهلك مساحة وبيبطأ الـ insert/update شوية.
    

**English:**

- Index = structure to speed up queries.
    
- Faster reads, but extra storage & slower writes.

### 7. Query: الموظفين اللي بيقبضوا أكتر من 3000 ورتبهم تنازليًا؟

`SELECT *` 
`FROM employees` 
`WHERE salary > 3000` 
`ORDER BY salary DESC;`

### يعني إيه Stored Procedure؟

**العربي:**

- Block من الكود (SQL statements) محفوظ في الـ DB.
- يتنفذ بالطلب.

**English:**

- Stored procedure = saved SQL block executed on demand.
- A stored procedure is a prepared SQL code that can be saved and reused.

### 11. يعني إيه Trigger؟

**العربي:**

- كود يتنفذ تلقائيًا عند حدث (INSERT, UPDATE, DELETE).

**English:**

- Trigger = auto-executed code on certain events (insert/update/delete).

-  UNION vs UNION ALL vs INTERSECT:

-  UNION combines the results of two queries and removes duplicates. 
-  UNION ALL combines the results of two queries without removing duplicates.
- INTERSECT returns the records that are common between two queries

. What are Aggregate Functions?
- Aggregate functions perform a calculation on a set of values and return a single value (e.g., SUM(), COUNT(), AVG()).

- GROUP BY groups rows that have the same values into summary rows.

## LIMIT في MySQL

**بالعربي (عامية):**  
`LIMIT` بتقول لقاعدة البيانات "هاتلي عدد محدد من الصفوف" بدل ما تجيب الجدول كله.  
مفيدة لما الجدول كبير وإنت عايز أول 5 أو 10 بس.

**بالإنجليزي (Interview style):**  
`LIMIT` is used in MySQL to restrict the number of rows returned by a query.

`SELECT *` 
`FROM employees`
`LIMIT 3;`
### 👀 تجيب 3 موظفين لكن تبدأ من الصف الرابع:
`SELECT *` 
`FROM employees`
`LIMIT 3 OFFSET 3;`
- هنا **LIMIT 3** = هات 3 rows.

- **OFFSET 3** = سيب أول 3 rows، وابدأ من الرابع.

- في SQL Server بنستخدم `TOP`.  
    مثال:


`SELECT TOP 3 *  FROM employees;`


#### join 
هي بتخليني اقدر اجمع information بين 2 او اكثر من table  



