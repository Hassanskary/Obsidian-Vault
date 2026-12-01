#### قبل وجود ال index هو database object معمول بيحسن او بيسرع عملية السرش واسترجاع ال data  ومن الحاجات الي بيخليها اسرع select & where & order by & join 

- لو عندك جدول فيه مليون صف، والـ DB محتاجة تقرأ الصفوف كلها (Full Table Scan) عشان تلاقي اللي إنت عايزه فده طبعا بياخد time complexity كبير جدا 
- في قواعد البيانات، الـ Index بيخلي عمليات البحث (SELECT) أسرع جدًا، لأنه بيخزن نسخة منظمة من العمود (أو الأعمدة) اللي بتعمل عليها بحث كتير. 
- الـ DB بتشوف الفهرس (زي شجرة مرتبة أو B-Tree)، وتوصل بسرعة للقيمة اللي بتدور عليها.
 يعني: Index = **سرعة أكبر في SELECT / WHERE / JOIN/ Order by** 
 ## 🟣 3. أنواع الـ Index (ببساطة)

1. **Clustered Index**
    
    - هو الـ "ترتيب الفعلي" للبيانات في الجدول.
        
    - كل جدول ممكن يكون له **واحد بس**.
        
    - مثال: الـ Primary Key غالبًا بيتحول Clustered Index.
        
2. **Non-Clustered Index**
    
    - زي فهرس إضافي، بيتخزن منفصل عن البيانات.
        
    - ممكن تعمل أكتر من واحد في نفس الجدول.
        
    - بيخزن قيمة العمود + pointer (إشارة) للصف الأصلي.
## 🟡 4. إزاي نكتب Index؟

### إنشاء Index عادي:

`CREATE INDEX idx_student_name ON Students(Name);`

- هنا عملت Index على عمود **Name** في جدول **Students**.
    
- أي Query فيها `WHERE Name = 'Ali'` هتبقى أسرع.

### إنشاء Clustered Index:

(بيكون غالبًا على الـ Primary Key)

`CREATE CLUSTERED INDEX idx_student_id ON Students(StudentID);`

---

### إنشاء Non-Clustered Index على عمودين:

`CREATE NONCLUSTERED INDEX idx_student_city_age ON Students(City, Age);`

- ده مفيد لو بتعمل استعلام زي:
    

`SELECT * FROM Students WHERE City = 'Cairo' AND Age = 20;`


- لكن: بيبطّأ شوية في الـ INSERT, UPDATE, DELETE (لأن لازم يحدّث الفهرس مع البيانات).
    
- عشان كدا: **استخدم Index على الأعمدة اللي بتتكرر في البحث أو الشرط (WHERE / JOIN)** مش أي عمود وخلاص.
- بيحل مشكلة الـ Full Table Scan ويخلي البحث أسرع. 

- إنت بتعمل Index مرّة واحدة.
    
- بعد كده أي Query فيها العمود ده (WHERE / JOIN / ORDER BY) هتستفيد منه أوتوماتيك.
    
- مش محتاج تنادي عليه بالاسم.

### 🟣 2. مثال عملي

إنت عملت:

`CREATE INDEX idx_student_name ON Students(Name);`

دلوقتي لو كتبت:

`SELECT * FROM Students WHERE Name = 'Ali';`

الـ DB بدل ما تعمل **Full Table Scan**، هتستخدم الـ Index `idx_student_name` وتوصل أسرع للصفوف اللي فيها Name = 'Ali'.
### 🟡 3. استخدامات تانية للـ Index

- مع **WHERE**:
    

`SELECT StudentID FROM Students WHERE Name LIKE 'A%';`

- مع **ORDER BY** (لو نفس العمود متـرتب بالـ Index):
    

`SELECT * FROM Students ORDER BY Name;`

- مع **JOIN** (لو العمود معمول عليه Index):
    

`SELECT s.Name, c.CourseName FROM Students s JOIN Courses c ON s.Name = c.StudentName;`
_____________
#### View => virtual table based on the result of a stored SQL query  هو ما بيخزنش البيانات بنفسه 

## 🔵 2. ليه معمول الـ View؟ بيحل مشكلة إيه؟

1. **إعادة الاستخدام (Reusability):**  
    بدل ما تكتب Query طويلة ومعقدة كل مرة، تحفظها كـ View وتستدعيها بسهولة.
    
2. **تبسيط Queries:**  
    تعرض بيانات من جداول كتيرة كأنها جدول واحد.
    
3. **الأمان (Security):**  
    تخلي المستخدم يشوف أعمدة معينة من الجدول، وتخفي الباقي.
    
4. **التحكم في الصلاحيات:**  
    ممكن تدي صلاحية على الـ View من غير ما تدي صلاحية مباشرة على الجدول الأصلي.

## 🟣 3. أنواع الـ Views

1. **Simple View:**  
    مبني على جدول واحد فقط.
    
2. **Complex View:**  
    مبني على أكتر من جدول + joins + aggregate functions.
    
3. **Indexed / Materialized View (في بعض الأنظمة):**  
    بتتخزن فعليًا في الـ DB وتسرّع الأداء (لكن مش في كل أنظمة قواعد البيانات).

## 🟡 4. إزاي نكتب View؟

### إنشاء View بسيط:

`CREATE VIEW vStudentNames AS SELECT StudentID, Name FROM Students;`

### استخدام الـ View:

`SELECT * FROM vStudentNames;`

🔹 النتيجة = نفس نتيجة:

`SELECT StudentID, Name FROM Students;`

يعني هيطبع جدول افتراضي فيه **عمودين بس**:

- `StudentID`
    
- `Name`
    

حتى لو جدول **Students** فيه أعمدة تانية (زي Age, City, Gender...) مش هتظهر، لأن الـ View بيعرض اللي إنت محدده بس.

### View مع Join:

`CREATE VIEW vStudentCourses AS SELECT s.Name, c.CourseName FROM Students s JOIN Courses c ON s.StudentID = c.StudentID;`

الاستعلام:

`SELECT * FROM vStudentCourses WHERE Name = 'Ali';`


## 🔴 5. إزاي بيشتغل الـ View بعد إنشاؤه؟

- لما تعمل `SELECT` من الـ View، الـ DB بتنادي جواها الـ Query الأصلية وتجيبلك النتيجة.
    
- يعني هو مش بيخزن البيانات، هو **اختصار (Shortcut) لاستعلام محفوظ**.
    
- لكن في حالة **Materialized View** (زي في Oracle أو SQL Server Indexed View): بيتخزن فعليًا في الـ DB، وساعتها بيبقى أسرع في الـ SELECT.
__________

- الـ View = جدول وهمي مبني على Query.
    
- بيحل مشكلة التكرار، التعقيد، والأمان.
- استخدم **View** لما تحتاج تعرض بيانات بطريقة أبسط أو تحمي الجدول الأصلي.
    
- استخدم **Stored Procedure** لما تحتاج تنفّذ عمليات (Actions) أو منطق معقد بمرونة.

- **View:**  
    جدول وهمي (Virtual Table) مبني على Query محفوظة.  
    بيتعامل معاه كأنه جدول (SELECT بس في العادي).
    
- **Stored Procedure:**  
    عبارة عن مجموعة أوامر SQL (ممكن يكون فيها SELECT, INSERT, UPDATE, DELETE, IF, LOOP …) متخزنة في قاعدة البيانات وتتستدعى بالاسم.
    

---

## 🔵 2. الاستخدام

- **View:**
    
    - لتبسيط Queries.
        
    - للقراءة (Read-Only) غالبًا.
        
    - لتأمين البيانات (إظهار أعمدة معينة بس).
        
- **Procedure:**
    
    - للتنفيذ (Execute) مش للعرض فقط.
        
    - ممكن يعمل أكتر من عملية (إضافة، تعديل، حذف، منطق شرطي).
        
    - ممكن يستقبل **Parameters** ويرجع نتايج مختلفة.

_______________
#### Stored **Procedure** 
ف الاول كدا تعالي نروح لمعلومة مهمة وهي طريقة تشغيل ال query ازاي يعني ايه المراحل الي بتعدي عليها ال query في كل مرة عشان تشتغل 
##### Parsing(Syntax) => دي اول مرحلة بنشوف فيها ان كتابة صح 
##### Optimize(metadata) مرحلة التانية
بنتاكد ان اسماء ال tables او attributes مكتوبة بردو بشكل سليم ودي بنقول عليها metadata 

##### Query tree => مرحلة الثالثة 
تنفيذ بقا ال query نفسه اشوف بقا ايه الي هيتنفذ الاول فهو اكيد مش بيتنفذ بنفس الطريقة الي بيكتب بيها يعني ايه الي بيتعمله execution الاول وكدا ف يعني بيبقي في Optimizer بيشوف افضل performance لتنفيذ ال query ويطبقها 
##### Execution plan => أخر مرحلة 
دي بقا يروح ال memory ويبدأ ينفذ ال query فعليا بانه يوديها لل memory بقا عشان يبدأ ينفذها 

- ف المشكلة الي موجودة بقا ايه ان لو في query معينة بنفذها اكثر من مرة ف للاسف هي هتمر بكل المراحل دي كل ما اعوز انفذها او ادوس علي button تاني او علي run يعني ف كل مرة بيبدأ من الاول 
![[Pasted image 20250906091112.png]]
ف ده ك _Performance_ هو سئ جدا 
وبردو ك Network Wise ده بردو سئ جدا لما ال query تكون كبيرة ف ده بياثر علي ال _Traffic_ 
- ف حل المشكلة دي بقا بايه ب _Object Stored Procedure_ هو حاجة شبة ال function 
ف اولا هو شبة ال fun كدا بياخد parameters واقدر اكتب في اي block of code اي query عايز انفذها يعني 
ولما اعوز انفذه هو يادوب هكتب اسمه وقت ما اعوز اعمله call يعني ولو بياخد parameters هديله الي هو عايزو وهو بيتكب فيه خلي بالك كل انواع ال queries علي عكس ال view or function كنت بكتب select بس  
-  اولا هو ك _Security wise_ هو مفيد جدا عشان مش باين انت بتعمل انهو query هنا يعني ببقي خافي ال behavior وبيبقي مش باين في ال _Network_ 
- ك _Network Wise_  عدد ال char قل ف ده هيحسن طبعا ال Network Traffic 
- طب في ال _Execution_ مع ال First call for Stored   بيعدي بمراحل كلها في تنفيذ اي query 
فلما ينفذ المراحل دي بيجي عند مرحلة ال _Query tree_ الي هي بيشوف افضل طريقة لتنفيذ ال query وي save ده في ال DB يعني بيحفظ ال Query tree دي في ال Sql عنده فلما بقا اجي اعمل call مرة اخري لل sored Procedure هيروح واخد ال Query tree الي محتفظ بيها ويروح يعملها execution فكده طبعا حسن ال performance جدا 
- خلي بالك اصلا ممكن استخدم ال view او ال fun داخل ال stored Procedure 
- لما اجي اتعامل مع الApp لازم اكون مقسم ال DB بتاعتي الي مجموعة من Stored Procedure 
- لو حصل error وانا بعمل اي DML الي هما Insert or delete or update ف ال error بيسبب مشكلة في ال app فف ال stored Procedure بيحللي المشكلة بتاعت ال errors دي بقا اصلا باني اقدر قبل ما insert مثلا او اعمل أي DML اعمل check علي ال data قبل ما انفذ اي DML Query وبردو لو اكتشفت ان ال data غلط بيخلي الموضوع readability باني ببعت كمان لل User رسالة ايرور عشان يبقي عارف انه بعت data غلط  فهي بقت بتمنع ال errors انها تحصل اصلا علي ال server 
###### Types of Stored Procedure 
1. Built in 
2. User Define 
3. Trigger => Special type for Stored Procedure 


_____________
#### Trigger => Special Type from Stored Procedure 
ماقدرش اعملها Call ولا اقدر ابعت لها Parameters 
وهو عبارة عن implicit code بيتنفذ بعد event معين بيقي في ال server 
في بقا انواع من ال Triggers 
#### Triggers On Table 
يعني بتستني action معين يحدث علي ال Table عشان تتنفذ زي ايه 
1. Update => after , Instead of => دي معناه انك ما تنفذش ال Query دي 
2. Delete => after , Instead of
3. Insert => after , Instead of
ف ال trigger لاحظت الان انه ممكن يعمل permission علي query ال delete مثلا ف يمنع اي user انه يقدر يعمل delete اصلا وممكن يمنع اي query DML اصلا بردو يخلي ال table read only 
- ال Trigger بيتعمله call لو اثرت في _Rows Or not_  
-  ال Trigger لو عملتلة alter عشان تعدل فيه يعني هيجبلك ايرور عشان هو بياخد بعد ما يتنفذ اسم ال object automatic او ال schema الي هو اسم ال table مثلا 
اقدر بدل ما اعمل drop for trigger اني اعمله Enable or Disable 
- ال Trigger كمان بيقدر يعمل Auditing علي الشخص الي حاول يعمل Query معينة تتبع يعني ليه او مراقبة الهدف إنك تعرف "مين عدل إيه؟ إمتى؟ وإزاي؟" — عشان الأمان، المراجعة، أو تتبع الأخطاء.
- فانا اقدر استخدم ال Trigger ك History يعني يبقي متخزن فيه ال data الي حزفتها مثلا او ال data الي غيرتها القيمة القديمة والجديدة كدا بقا 

