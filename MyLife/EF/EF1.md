EF => An Object-Relational Mapper (ORM) for .NET
هو احد انواع ال ORM  فهو بيقدر يعملي ال Tables الي هي Db يعملها mapping ل Class ككود والعكس صحيح ف هما DB First و Class First ف عندي ال EF بقا هي layer في النص كدا تقدر تعملي map مابين ال 2 
وهو بيحل مشاكل الي كانت موجدة في ال ADO 

هو Framework بيخليك تتعامل مع الـ Database باستخدام   **C# Objects + LINQ**  
بدل ما تكتب SQL مباشرة.
# ليه EF اتعملت أصلاً؟
المشكلة قبل EF كانت:
- بتكتب SQL يدويًا
- بتفتح Connection
- بتتعامل مع ADO.NET
- بتملى Data Reader
- بتحول الصفوف إلى Objects يدويًا
ده كان:

- Code كتير
- Error-prone
- مش maintainable
- مفيش abstraction واضح
ف Microsoft قررت توفر:  > Abstraction Layer بين الـ Application والـ Database 
وهنا ظهر مفهوم:
### ORM (Object Relational Mapper)
# الفرق بين LINQ to SQL و EF 
### LINQ to SQL

- Simple
- SQL Server فقط
- Lightweight
- Direct mapping
### EF
- أكثر مرونة
- Database-agnostic (SQL Server, Oracle, PostgreSQL…)
- Supports complex mapping
- Advanced features

وفي 2010 تقريبًا  Microsoft أعلنت إن:  EF هو الـ Strategic Data Access Technology
وبالتالي تم إيقاف تطوير LINQ to SQL
# طيب EF بتشتغل إزاي؟

%% Database (Tables)
↓
Mapping
↓
Classes (Entities)
↓
DbContext
↓
LINQ %%

ال Class بتمثل Table في DB

`public class Course`  
`{`  
    `public int Id { get; set; }`  
    `public string Name { get; set; }`  
`}`

# فين Dapper بقى؟

Dapper:
- Micro-ORM
- Very Fast
- Minimal abstraction
- SQL-first
EF:
- Full ORM
- Change Tracking
- Rich features
- More abstraction

> EF Core is Microsoft’s modern ORM that translates LINQ expression trees into optimized SQL and maps relational data to strongly typed .NET objects with change tracking support.


ال EF هي هستاعدنا اننا نستخدم ال LINQ في اننا ن Access data in DB 
- اولا كان في حاجة اسمها LINQ to object وده كان بيساعدنا اننا ن Access data in Memory 
- وظهر LINQ To SQL وديه اكيد عشان ن Access data in DB  فقط والتعامل مع SQL Server only 
- وظهر بردو LINQ to XML وده اكيد عشان ا Access data in XML File 
ظهر Technology اسمها EF ودي عشان ت Access data in DB 
فبقي في طريقتين عشان ن Access data in DB وهي LINQ To SQL & EF وال 2 فيهم اوجه شبه كتير ببعض وكان ال 2 شغالين وقعدوا فترة شغالين وانت ك Developer كان ليك الحرية في انك تقدر تشتغل باي حاجة منهم عادي لغاية لما Microsoft قررت انها هتوقف Support for LINQ to SQL وهيكملوا مع EF 

وبقي ال EF هي الطريقة ال Standard الي بنشتغل بيها عشان ن Access data in DB وطبعا ليها مجموعة من ال Versions 
وظهر ايضا بردو EF core وهي الافضل في الاستخدام طبعا حاليا 
وال EF هو بيساعدنا في اننا نعمل عملية Mapping من ال Db الي هي عبارة عن Relational tables الي بقا Classes بتمثل هذا ال Tables 
ال EF EF بيعمل Mapping بين: Relational Database Tables و C# Classes (Entities) 
وبيستخدم:  - DbContext لإدارة الاتصال و - DbSet لتمثيل الجداول و - Change Tracking لمتابعة التعديلات و  LINQ لترجمة الاستعلامات إلى SQL 
ال EF Core هي ال Standard حاليا ها 
ال  EF هو اللي بيترجم الـ Expression Tree إلى SQL.
__________
في ثلاث طرق عشان نربط App بيشتغلEF مع Db 
- Code First 
- Design First 
- DB First 
الطريقة الي هنكمل بيها في شغلك عامة وكل حاجة وهي ال Code First 
Enables .NET developers to work with a database using .NET objects.
هي تمكن ال Developers انهم يتعاملوا مع ال Database باستخدام ال Objects 
Eliminates the need for most of the data-access code that typically needs to be written.
**ال EF بيلغي احتياجك لكتابة معظم كود الوصول للبيانات اللي كنت بتكتبه بإيدك زمان.**
فكنت بكتب اكواد كتير جدا عشان اقدر اوصل لل data زمان في ال database 
ال  EF بتوفر عليك كتابة معظم الكود الممل والمتكرر الخاص بالتعامل المباشر مع قاعدة البيانات.
فهي يعني بتخليك تركز على الـ Business Logic بدل ما تكتب كود التعامل اليدوي مع Database.
EF Core supports many database engines, see [Database Providers](https://learn.microsoft.com/en-us/ef/core/providers/) for details. 

# أولاً: يعني إيه Model في EF؟

الـ **Model** هو:

> مجموعة الـ Classes (Entities) + العلاقات بينهم  
> اللي بتمثل شكل الـ Database داخل الكود.

يعني هو الصورة الـ Object-Oriented من الجداول يعني لما اجي اكتب Code first وامثل ال DB بتاعتي علي هيئة OOP 
# ال EF بيدعم 3 طرق لبناء الـ Model 
## 1️⃣ Generate a model from an existing database 
وهذه هي Database first يعني عندك Database جاهزة بالفعل وفيها Tables و Relationships

## 2️⃣ Hand-code a model to match the database
(اسمها Code First – لكن مع DB موجودة)  يعني إنت تكتب الـ Classes بإيدك: OOP يعني بردو 
وبعدها تخلي EF تربطهم بقاعدة بيانات موجودة لكن من غير ما تولّد الكود تلقائيًا.
## 3️⃣ Create database from model using Migrations 

(ده Code First الكامل) دي بقا اصلا الي احنا بنشتغل عليها 
إنت تبدأ بالكود فقط فمفيش Database أصلاً وتبدأ بقا تعمل بعدها 
Add-Migration  
Update-Database
ف ال EF بعدها هتعمل ايه 
- توليد SQL
- إنشاء Database
- إنشاء Tables
Migrations allow evolving the database as the model changes. 
كل ما تعدل في الـ Classes  
تقدر تخلي قاعدة البيانات تتحدث تلقائيًا لتعكس التعديل ده ف تطور الـ Database تدريجيًا من غير ما تضيع البيانات و وتحتفظ بتاريخ التعديلات
ف ال Migration هي  نظام Versioning للـ Database Schema 
considerations => اعتبارات 

_________

لما اجي اولا كدا نشتغل علي EF اولا بنحمل Packages معينة مهمة 
- Use the following .NET CLI command from the operating system's command line to install or update the EF Core SQL Server provider:
    
    .NET CLI
    
    ```
    dotnet add package Microsoft.EntityFrameworkCore.SqlServer
    ```
وممكن احمل دي بردو من ال    [NuGet packages](https://www.nuget.org/).  من ال Browse بتاعها واحدد ال version الي عايزو وقتها طبعا 
بوصل ازاي ليها عن طريق فوق ب Click علي tools ثم يقا الي ف الصورة دة 

![[Pasted image 20260224213942.png]]

- To install or update the SQL Server provider, select the `Microsoft.EntityFrameworkCore.SqlServer` package, and confirm.
EF Core Tools هي:

> أدوات Command-line بتساعدك تنفذ مهام خاصة بالـ Database Schema

يعني مش بتستخدمها داخل الكود C#  
لكن بتشغلها من Terminal أو من Visual Studio.
#  بتقول Microsoft إن في مجموعتين من الأدوات
## 1️⃣ .NET CLI Tools
دي أدوات بتشتغل باستخدام:  `dotnet ef`  ودي تقدر تستخدمها مع Win , Linux , MacOS يعني Cross-platform. 
## Package Manager Console (PMC) Tools

دي بتشتغل جوه:
> Visual Studio فقط (Windows)

في Package Manager Console.
الأوامر هنا بتبدأ بفعل مباشر:

Add-Migration  
Update-Database  
Remove-Migration

### 1️⃣ Add Migration

ينشئ ملف Migration يمثل التغييرات في الـ Model ولكن مش بيطبق التغيرات بالفعل علي SQL او ال DB 

---

### 2️⃣ Update Database

ينفذ الـ Migrations ويحدث الـ Databaseو ويطبق بقا فعلا علي DB بتاعتك وفي SQL اكيد 

---

### 3️⃣ Remove Migration
يحذف آخر فايل Migration.

---
### 4️⃣ Scaffold Database

ينشئ Model من Database موجودة (Database First).
# الحزمة الأساسية 
Microsoft.EntityFrameworkCore 
دي الـ Core Library و بيقي فيها `DbContext` و `DbSet` و `ChangeTracking` و `Linq Provider` و `Migrations Infrastructure` دي الأساس… من غيرها مفيش EF. 
ف ال DB Provider انت لازم تختار نوع من ال Db ف هتختار ايه مثلا SQL طب حمل بقا ال Package دي 
 `Microsoft.EntityFrameworkCore.SqlServer`
 ده Provider خاص بـ SQL Server مسئول عن - ترجمة LINQ إلى SQL Server dialect و  الاتصال بـ SQL Server و  الاتصال بـ SQL Server طب لو هتستخدم DB اخري 
 - PostgreSQL → `Npgsql.EntityFrameworkCore.PostgreSQL`
    
- SQLite → `Microsoft.EntityFrameworkCore.Sqlite`
طب عشان بقا اقدر استخدم اوامر ال Migration 
Migrations & Design-time Support
`Microsoft.EntityFrameworkCore.Design`
فهي مهمة لو هستخدم هذه الاوامر 
- Add-Migration
- Update-Database
- Scaffold-DbContext
و بتوفر: 
- Design-time services
- Code generation
- Migration scaffolding
وده الكلام بتاع Microsoft 
- To update the tools, use the `dotnet tool update` command.
- Install the latest `Microsoft.EntityFrameworkCore.Design` package.
### Get the Package Manager Console tools

To get the Package Manager Console tools for EF Core, install the `Microsoft.EntityFrameworkCore.Tools` package. 
ال package دي بقا مهمة عشان  Package Manager Console (Visual Studio) لو هتستخدم `Add-Migration` من PMC لازمها الي انا بستخدمها يعني في مشروعي 
# ملاحظة مهمة من Microsoft

- لازم تكون نسخ كل الـ packages متوافقة مع نفس إصدار EF Core.
- ال Provider version لازم يساوي Version الـ Core.

ال Entity framework زي ما ه generate مجموعة Classes بت Mapp علي tables جاية من DB هيعمل ايه كمان 
ه Generate class اخر وهو ورارث من Class اسمه __`DbContext`__ وده هو هيمثل حلقة الوصل مابين ال App بتاعك وبين ال DB يعني هو ال Layer بين ال app بتاعي وال Db يعني اي Transaction رايح او جي من ال DB 
هيكون عن طريق ال `DbContext`  
ف ال Class ألي بيتعمل اسمه اسم ال Db بتاعتك + Entities تمام وبيبقي بقا وارث من ال `DbContext`  
الي بيحصل بقا ال Class الي بيبقي معمول ده بيبقي في properties من Class اسمه `DbSet` وبيقي `DbSet` of Department مثلا او Of Employee وهكذا 
زي كدا 
![[Pasted image 20260226232326.png]]

ف طبعا بقا في ال program class اقدر اعمل منه Object ووقتها اقدر Access ال Properties دي صح ولا ايه زي كدا وهو المشهور في اسمه اننا بنسمية _Context_

![[Pasted image 20260226232734.png]]

ولقينا ان `DbSet` ده بيورث او بي Implement I Enumerable اقفش وبردو `IQueryable`   
فمعني ده ان ده Collection واني اقدر Iterate عليه صح 
يعني ممكن اعمل كدا 

![[Pasted image 20260226233448.png]]

وفي كل لفة او Iteration معايا object من Department صح جدا 
ف اقدر طبعا بقا اطبع اسم ال Department او ال ID اي حاجة بقا مانا بتعامل مع Object من Class Department او row يعني في ال Table Department 
واضح اوي ان بناء علي الكلام ده ان في Connection حصل مع ال DB وقرأ ال Data from Db وجابها وحطهالي في مجموعة Objects من Departments وانا خدتهم وعملت عليهم Iteration وعرضتهم طب كل ده بقا حصل ازاي تعالي نفهم 
اتفقنا ان ال `CompanyEntities`  الي وارث من `DbContext` ده هو ال Layer الي ف النص ف اولا هو عرف منين ال Db الي احنا هنشتغل معاها ال Object الي عملناه من ال Class `CompanyEntities` الي سمناه context ف اولا هو وراث من Db context صح ف احنا عارفين من زمان ان انت لما تيجي تعمل object من ال Child بيتعملك واحد من ال Parent ف ال Db context عنده Constructor الي هو base بياخد Parameter 
ايه ؟ Connection String 
فكنت المفروض اكتبها بداخل ال base هنا 

![[Pasted image 20260226234326.png]]

يعني لو كنا شيلنا الكلام الي مكتوب ده هنا وكتبنا ال Connection string صح عادي بردو فكان هيؤدي لنفس النتيجة 
ف لما اخش علي `app.config` هلاقي ال connection string ك element 
![[Pasted image 20260227223445.png]]
ف انا بس قولتلو ان اسم ال element هو Company Entities عشان تعرف ال Connection string وتروح ت Connect بيها مع ال Db بتاعتها بقا 
ال `DbSet` بيمثل Table في ال DB 
`DbSet<T>` implements:
`IQueryable<T>`  
`IEnumerable<T>`  
`IAsyncEnumerable<T>`
`الأهم هو: <IQueryable<T>`  لأن ده اللي بيخلي LINQ يتحول لـ SQL. 
Materialization => تجسيد لشئ 
ال `DbContext`بيبقي جواه Properties بعدد ال Tables الي عندك في ال Db وكل ال Properties دي بتبقي من نوع ال `DbSet` ف بيبقي عندي بقا عدد Collection من ال `DbSet`علي قد عدد ال tables الي ف ال Db الي ب Connect معاها 
ال Connection string بتبقي في file اسمه `app.config`  وهو XML File وهي بيبقي فيها اسم ال DB في  ال Connection string ف اكيد كدا بقيت عارف اسم ال DB الي شغال عليها ف عشان كدا قدرت ا Connect عليها وبقا عارفها ال class ألي بيورث من `DbContext` الي عملت منه object باسم context 
كل الكلام الي فوق ده واحنا بنكلم علي EF 6 ,ايضا  Db Design ها مش Code first يعني الكلام ده بس للفهم مش اكتر مش هنستخدمه كل implementation بعد كدا خلي بالك 
فتعالي نكمل 
دلوقتي بقا لما انا iterate علي اي object من اي Collection عندي من ال `DbSet` من خلال ال Object context ف ال `DbContext` هيفتح Connection مع ال Db وهيروح ي Query و ي Select ال Data الي انت عايزها مثلا اسامي ال Department  وتبقي data table el ويحولها لمجموعة من ال object كل object طبعا بيمثل row من ال table ال Department وتقدر بقا تتعامل مع ال data دي براحتك زي مانت عايز تطبعها او اي حاجة اخري 
الي حصل هنا هو __Connected mode__ 
انا لما كتبت Code ال for each الي من خلاله عايز iterate علي ال data ف هو ه ي Select * from department بس ال data هتكون موجودة فين هتبقي في ال SQL Provider وتباعا مع كل لفه هيروح ي Fetch data الي عليها الدور وحطها في object from department ويرجها لحضرتك عشان تستخدمها 
بما ان ال Department الي عبارة عن `dbset` هو بي implement I Enumerable يبقي كدا كل ال Fun بتاعت ال LINQ هقدر استخدمها صح ولا ايه من خلال طبعا ال object context 
فممكن عادي اعمل كدا 

![[Pasted image 20260227224456.png]]
فهل كتبت اي SQL لا انا كتبت LINQ فلترت بيه ال Data 
واكيد الكود اتحول من LINQ لحاجة اخري عشان يقدر يجبلي ال data من ال DB صح اكيد ده حصل 
ال Where الي استخدمناها هنا دي مش هي ال Extension Method الي انت كنت بتشتغل عليها ولا هي الي بت implement ال I enumerable ولكن بقا where دي هي نسخة جديدة من ال Fun where وشغالة علي I Queryable و حتي لو روحت ل `DbSet` ختلاقيها زي ما بت implement `IEnumerable` فهي بردو بت Implement `IQueryable`  طب لو روحنا بصينا علي ال `IQueryable` هنلاقيه بي Implement هو كمان ال `IEnumerable` وال `IQueryable` هو عبارة عن Interface وهنلاقي جواه ال data دي 

![[Pasted image 20260227225643.png]]
انت عشان تجيب data من Db محتاج تكتب Query SQL عشان ده الي بيفهمه ال Provider بتاعتك بتاع ال DB عشان يقدر يفهمك ويجلك ال data الي انت عايزها صح طيب ف احنا عايزين نخليك انت تكتب كود C# كود LINQ عشان تبقي في الاول والاخر انت بتتعامل مع كود C# فقط لكن في مرحله من المراحل عايزين بقا نترجم الكود الي هتكتبة ب C# ده من مجموعة من ال SQL Queries ف هنعمل ده ازاي ففكرنا وقولنا زي ما في Extension Method اسمها Where هتشتغل مع حاجة من `IEnumerable` احنا هنعمل fun تانية ل Where وهكذا اكيد لباقي ال Fun تشتغل بقا مع حاجة من نوع `Queryable` وهو interface فلما ت implement ال interface ده هيخليك يبقي عندك اولا Property من نوع Expression اسمها Expression ايه بقا ده عبارة عن ايه فهو الليلة كلها حرفيا 
بنسمي الجزء ده ب Expression tree وهي عبارة عن مجموعة من ال lambda Expression الي تحت بعض وبيكونوا في الاخر Tree ولو دخلت بقا غلي ال Expression tree ده اشوف ال Class بتاعته فيها ايه يعني هلاقي ان ال object الي هيبقي معانا من Expression tree ده هيحتوي علي مجموعة من Lambda Expression وجواه ايضا Fun نقدر من خلالها نحول مجموعة ال Lambda Expression الي SQL Queries 
بمعني انك لما حضرتك تكتب كدا 
![[Pasted image 20260227230712.png]]
دي عبارة عن Lambda Expression جوا Body ال Where صح ف هيتحط جوا object من النوع Expression
ولما حضرتك تبدأ ت Iterate علي ال Query بتاعك هناخد ال object بتاع Expression ده وناخد ال Lambda Expression الي جواه تتحول الحاجات الي جواه دي الي SQL Queries وتروح ت Run علي ال DB وترجعلك مرة تانية بقا بال data ف دي خطة زيادة بقت بتحصل بتتعمل عشان تجبلي ال data وتبقي عندي ف ال memory وباقي الخطواط بقا زي الي كان بيحصل عادي مع ال where القديمة ان اول ما iterate هينده علي Move next وال Cycle القديمة الي عارفنها من Where هتبدأ تشتغل عادي ف الخطو دي بتحصل عشان اقدر اجيب ال data من ال Db عشان اقدر Move next , Current عليها ف عشان بقا نقدر نعمل ده عملوا Extensions Methods اخري زي الي فاتوا بالظب ولكن بيعملوا الخطة الزيادة الي قولنا عليها دي وبردو مش متعرفين بداخل `IEnumerable` لا هما متعرفين بداخل `IQueryable` 

![[Pasted image 20260227231502.png]]
وهلاقي اختلاف بردو في ال Parameter بتاعت Where زمان كانت بتاخد FunC الان بقت Expression of FunC
لان قولنا ان ال object الواحد من ال Expression هيبقي جواه مجموعة من ال Lambda Expression 

![[Pasted image 20260227231627.png]]
وليه عملنا الخطوة الزايدة دي عشان ال Object from Expression الي انت هتعمله مكتوبله كود جواه يحول كل ال Lambda Expression الي جواه لمجموعة من SQL Queries 
فكدا الكود الي بكتبة ده بقا دلوقتي نوعة ايه __Deferred Execution__ غصب عني 
معني كدا بردو ان ال Query مش هيروح يتنفذ علي ال Db غير لما ابدأ Iterate عليه بردو او انك تحوله من Deferred ل Eager من ال Funs الي بتعمل كدا زي To List وهكذا 

> مع كل لفة في foreach بيروح يجيب row من الـ DB
دي مش دقيقة.

## اللي بيحصل فعليًا (حسب Microsoft):

عند أول Enumeration: EF يبني SQL كام و يفتح Connection و ينفذ الـ Query و يرجع Result Set و يبدأ يقرأ من `DataReader`
هو مش بيروح يعمل Query جديدة لكل لفة.
لكن القراءة من الـ `DataReader` بتكون Streaming row by row غالبًا.
يعني:  SQL اتنفذت مرة واحدة مش كل `MoveNext` يعمل roundtrip للـ DB 
ال `IQueryable` هو اللي بيسمح ببناء Expression Tree بدل تنفيذ الكود فورًا.
## LINQ to Objects

`IEnumerable<T>.Where(Func<T, bool>)`
دي بتنفذ مباشرة على الذاكرة.
## LINQ to Entities (Queryable)

`IQueryable<T>.Where(Expression<Func<T, bool>>)`
لاحظ الفرق:
مش `Func`  `لكن Expression<Func<...>>`  وده الفرق الجوهري.
بدل ما Lambda تتحول لـ Delegate يتنفذ فورًا،  هي بتتحول لـ:  Expression Tree يعني:  Structure شجرية بتمثل الكود نفسه كـ Data.
![[Pasted image 20260227233420.png]]
الي بيحول ال Expression Tree الي SQL هو ال > Query Provider وهو موجود في `IQueryable.Provider` الـ Provider (في حالتنا SQL Server provider):
- يستقبل Expression Tree
- يحللها
- يحولها لـ SQL
- ينفذها
لما تكتب كدا : 
`var query = context.Departments  
`.Where(d => d.Id > 5);`
ف اتبني Expression Tree ولكن لم يتم تنفيذ اي SQL حتي الان لما Iterate بقا 
`foreach(var d in query)`
- ال Query Provider يستقبل Expression
- يحوله SQL
- يفتح Connection
- ينفذ SQL
- يحصل `DataReader`
- يبدأ Materialization
- يرجع objects
- يعمل Tracking
# Materialization يعني إيه؟

دي خطوة أنت ذكرتها ضمنيًا.
هي: تحويل row من DB إلى Object في C#
مش Expression class نفسه اللي فيه كود يحول SQL
لكن:
ال EF Core Query Provider هو اللي بيفهم Expression Tree ويترجمه SQL
ف ملخصا انا بكتب كدا وبيحصل ايه ؟؟؟ 

![[Pasted image 20260227234634.png]]


> LINQ queries against `IQueryable` are translated into database-specific queries by the query provider before execution.

انا دلوقتي من ال app بتاعي عملت Generate لل Query لما هبدأ iterate ايه الي هيحصل ال Context الوسيط هياخد ال object بتاع Expression جوا ال `Queryable`وهيحوله ل SQL Query يروح ينفذ ال SQL ده علي ال DB ف ال Result بتاعت بقا ال Query هتتحط temporary عند ال Provider ,في كل لفه هيحصل ايه هيروح جايب Result يرجعالك ال For each تشتغل عليها وتقول Move next هيروح يجيب data اخري من ال Db ويرجعلك تاني وهكذا وده بال deferred Execution مش Eager لو eager هجبلي ال Data مرة واحدة من ال Db ويبعتها لل App  وتبقي في ال memory 

![[Pasted image 20260228000720.png]]

![[Pasted image 20260228001058.png]]

لو حد كتب كدا ايه نوع ال Query 
![[Pasted image 20260228001211.png]]
I Enumerable 
مش `Queryable` ليه لاني عملت الاول to list وجبت ال data كلها عندك الاول في ال Memory ف اشتغلت عليها ب Filter وهي في ال Memory ب where ف كدا Where هنا هي من Enumerable 
وده يفرق في حاجات كتير اكيد وPerformance كمان وحاجات كتير ساعدتك 
ال Fun Where بتاعت Queryable هي بت generate SQL Query الي رايح لل DB معني كدا في كل لفه في ال For each انا مش بروح انفذ ال Where زي ما كان بيحصل زمان 
فانت بتكتب كدا
![[Pasted image 20260228001900.png]]
وهو بيحولهولك كدا في ال Run time 
![[Pasted image 20260228001911.png]]
فده شكل ال Query الي رايح ل Db فانت بتكتب C# او LINQ لكن في الاخر الكلام ده بيترجم او بيتحول ل SQL Queries 
وطبعا اقدر اكتب الكلام ده ب Query Expression لو عايز عادي زي كدا 

![[Pasted image 20260228030136.png]]
وانت هنا بت Query ال Models مش ال Db 
اكيد بردو في عيوب زي ان اكيد مش كل ال Datatypes الي في ال C# هلاقيها بردو Supported في ال SQL 
يعني ممكن اكتب كود يبقي Valid ك C# وال Compiler يعديها عادي ولكن مايبقاش ليها مقابل في ال SQL ف هنا اكيد هيحصل Exception في ال Runtime 
يعني مثلا انا عايز اعمل كدا واعمل Parsing علي ال ID باني احوله ل String مثلا 

![[Pasted image 20260228030852.png]]
غلط ف حاجة ك C# فلا 
ولكن لو عملت Run هيشتمني ويرمي Exception في وشي 

![[Pasted image 20260228030951.png]]
ف ال Fun الي انت بتستخدمها في C# هي مالهاش مقابل في ال SQL فهو مش عارف يترجمها ل Query 


A `DbContext` instance represents a session with the database. 

> `DbContext` represents a unit of work and session with the database, coordinating entity tracking, querying, and saving changes.
يعني هو:  Session بين التطبيق وقاعدة البيانات  المسؤول عن تنفيذ الاستعلامات  تتبع التغييرات حفظ التعديلات إدارة الاتصال فكر فيه كـ:   “مدير التعامل مع قاعدة البيانات”

![[Pasted image 20260227061902.png]]

## أهم مسؤوليات `DbContext` 

##  Querying
هو اللي يحول LINQ إلى SQL.

`var courses = context.Courses`  
    `.Where(c => c.Hours > 20)`  
    `.ToList();`
اللي بيحصل داخليًا:
- يبني Expression Tree
- يبعته للـ Provider
- يتولد SQL
- يتنفذ
- النتائج تتحول إلى Objects
- تتحط في Change Tracker

## Change Tracking

لو عدلت في object: كدا  `course.Name = "Advanced C#";`
ال `DbContext` يسجل:   الحالة Modified وعند ال `context.SaveChanges();` يولد بقا ال Query 
![[Pasted image 20260228031824.png]]

## Saving Data

ال `DbContext` بيجمع كل العمليات:
- Added
- Modified
- Deleted
وينفذهم في Transaction واحدة غالبًا. فده ك Performance اكيد كويس جدا 
وال `DbContext`

- Lightweight
- Not thread-safe
- Intended to be short-lived
يعني
✔ استخدمه لكل Request  
❌ متخليش instance واحدة تعيش طول التطبيق  
❌ متستخدمهوش في Multiple threads
> DbContext represents a unit of work and session with the database, coordinating entity tracking, querying, and saving changes.

### إزاي الـ DbContext يعرف الداتابيز اللي شغال عليها؟ (الاتصال)

الـ DbContext **ما يعرفش** الداتابيز لوحده أبدًا. هو بياخد المعلومات دي من مكان واحد فقط: **DbContextOptions**
الطريقة الصحيحة (اللي بنستخدمها في 99% من المشاريع):

C#

```
// في Program.cs أو Startup.cs
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));
```

- ال UseSqlServer() → بيخبر EF Core إن الـ provider هو SQL Server
- الـ connection string → هي اللي بتحدد أنهو سيرفر، أنهو داتابيز، أي صلاحيات

لما تعمل new AppDbContext() أو يجي من الـ DI، الـ options بتكون محملة جواه، فهو يعرف يفتح connection للداتابيز الصحيحة.

###  لما أعمل ctx.Departments إزاي بيحولها لمجموعة من الـ objects (كل object = row)؟

ده سحر EF Core الجميل، وهو بيحصل في مراحل:

C#

```
using var ctx = new AppDbContext(...);

var depts = await ctx.Departments.ToListAsync();   // ← هنا السحر
```

-  أل ctx.Departments → `ده مش List، ده **DbSet<Department>**` وهو نوع من `**IQueryable<Department>**` (يعني استعلام مؤجل – deferred execution) 

- لما تكتب .ToListAsync() أو .FirstOrDefaultAsync() أو حتى foreach → EF Core بيبدأ يشتغل:
    - ياخد الـ LINQ expression (مثلاً Where(d => d.IsActive))
    - يترجمه لـ **SQL** حقيقي باستخدام الـ Model اللي عملناه في OnModelCreating
    - يفتح connection للداتابيز باستخدام الـ connection string
    - ينفذ الـ SQL (SELECT * FROM Departments WHERE ...)
    - يقرأ الـ rows من الـ DataReader
    - ال **Materialization**: يحول كل row لكائن او object Department جديد: 
        - يعمل new Department()
        - يملأ الـ properties حسب أسماء الأعمدة (أو الـ Column attributes أو Fluent API)
        - يستخدم Value Converters لو موجودة (مثلاً enum → string)
    - يحط الكائن ده في الـ **Change Tracker** (عشان يتابعه لو غيرته بعدين) عشان مايعملش Query جديدة كل مرة 
3. في الآخر ترجع `List<Department>` عادي جدًا، وتقدر تتعامل معاها زي أي List في C#:
    
    C#
    ```
    foreach (var dept in depts)
    {
        Console.WriteLine($"{dept.Id} - {dept.Name} - {dept.Manager}");
    }
    ```
    
**ملاحظة مهمة:**

- لو عملت ctx.Departments بس من غير .ToListAsync() أو أي execution method → **ما بيروحش للداتابيز أصلًا** (ده الـ deferred execution). 

الـ Connection String هي سلسلة نصية واحدة بتحتوي على كل المعلومات المطلوبة عشان يفتح اتصال بالداتابيز.
**مثال كامل حديث (EF Core 10 + SQL Server 2022):**

JSON
```
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=CompanyDb;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;MultipleActiveResultSets=True;Max Pool Size=100;"
  }
}
```


**شرح كل جزء بالتفصيل:**

|الجزء|المعنى|قيمة شائعة في التطوير|ملاحظات|
|---|---|---|---|
|Server أو Data Source|اسم السيرفر أو IP + port|localhost أو .\SQLEXPRESS أو localhost,1433|لو Azure: myserver.database.windows.net|
|Database أو Initial Catalog|اسم الداتابيز اللي عايز تتصل بيها|CompanyDb|لازم تكون موجودة أو هيعملها لو استخدمت migrations|
|Trusted_Connection=True|استخدم Windows Authentication (مش هتحتاج username/password)|True|الأفضل في التطوير على الجهاز|
|TrustServerCertificate=True|يثق في الشهادة بدون التحقق (مهم جدًا في التطوير)|True|في الإنتاج غيرها لـ False|
|Encrypt=False|هل يشفر الاتصال أم لا (في SQL 2022+ أصبحت default true في بعض الحالات)|False في dev|في Azure لازم Encrypt=True|
|MultipleActiveResultSets=True|يسمح بأكتر من استعلام نشط على نفس الـ connection (MARS)|True|مهم جدًا في Web Apps|
|Max Pool Size=100|أقصى عدد اتصالات في الـ Connection Pool|100 أو 200|يحسن الأداء كتير|
|User ID + Password|لو مش مستخدم Windows Auth (SQL Authentication)|-|استخدمها في Azure أو Production|

**ملاحظة:** في EF Core 8+ و10 تقدر تستخدم UseSqlServer مع SqlServerConnectionStringBuilder عشان تكتبها بشكل أنظف، لكن الطريقة النصية هي الأكثر شيوعًا. 


ال EF بردو هتعبرك عن العلاقة بين اي Tables بتعملها ب ال Classes عن طريق ال Navigation Properties 
ف Navigation properties هي عبارة عن مجموعة properties الي بتربط ال Classes ببعض 
يبقي هي Property بتسمحلك تمشي (navigate) من Entity للتانية عن طريق العلاقة بينهم.
يعني بدل ما تتعامل مع Foreign Key رقم بس  
تتعامل مع Object كامل.
اهميتها 
لو مفيش Navigation Property…  
كنت هتجيب الـ Customer بتاع Order إزاي؟

كنت هتعمل Join يدوي كل مرة.

لكن مع Navigation Property تقدر تعمل:

`var order = context.Orders`  
    `.Include(o => o.Customer)`  
    `.First();`

وهنا EF Core بيعمل الـ Join لوحده.

ال  EF Core بيستخدمها عشان:

1. يبني Relationship في الـ Model
    
2. يعمل Tracking للعلاقات
    
3. يولد الـ SQL المناسب
    
4. يدعم Lazy / Eager / Explicit Loading
ف اكيد وانا ف Class Department هحط Collection من Employees عشان اقول ان ال Department الفلاني بيشتغل فيه الموظفين دول 

![[Pasted image 20260228035221.png]]
والعكس بقا الناحية الثانية من Employee هنحط object من Department يعرفك ان ال Employee ده له علاقة بال Department الفلاني بدل ما تبقي عارف بال ID فقط لا انت معاك object كامل فيه كل معلومات ال Department الي بيشتغل فيه ال Employee 

![[Pasted image 20260228035420.png]]

الاصل عندنا في الربط هي ال Navigation property يعني ينفع عادي نستغني عن ال Foreign Key 
بس في ناس بتحب انه يكون موجود مع ال Object مايبقاش object بس يعني بس انا بفضل انه يبقي موجود وهنعرف ليه 
ايه الي هستفاده بقا من ال Navigation Property اني اقدر اكتب كدا 
هنا مش هيعمل join عشان ال department ID موجود 

![[Pasted image 20260228040243.png]]
 وكنت بردو تقدر تكتب كدا لو عامل Include ل ID بتاع ال Department 
 
 ![[Pasted image 20260228040526.png]]
لكن بقا لو عايز يعرضلي الي Department بتاعه مثلا اسمه SD كدا هنا هي join 

One-To-Many
- ال Customer عنده Orders كتير
- ال Order ليه Customer واحد
`class Customer`
`{`
    `public int Id { get; set; }`
    `public List<Order> Orders { get; set; }  // Collection Navigation`
`}`

`class Order`
`{`
    `public int Id { get; set; }`
    `public int CustomerId { get; set; }      // FK`
    `public Customer Customer { get; set; }   // Reference Navigation`
`}`

## هنا في نوعين Navigation:

- ال  Collection Navigation (من الـ One للـ Many)
- ال Reference Navigation (من الـ Many للـ One)
# One-To-One

مثال:
- User
- Profile
`class User`  
`{`  
    `public int Id { get; set; }`  
    `public Profile Profile { get; set; }`  
`}`  
  
`class Profile`  
`{`  
    `public int Id { get; set; }`  
    `public int UserId { get; set; }`  
    `public User User { get; set; }`  
`}`
هنا عندك Reference Navigation في الاتجاهين.  
لكن هنا سؤال مهم:
إزاي EF يعرف مين هو الـ Principal ومين Dependent؟  
(دي نقطة متقدمة شوية)

# Many-To-Many

من أول EF Core 5 بقى في Skip Navigation
مثال:

- Student
- Course
`class Student`
`{`
    `public int Id { get; set; }`
    `public List<Course> Courses { get; set; }`
`}`

`class Course`
`{`
    `public int Id { get; set; }`
    `public List<Student> Students { get; set; }`
`}`

في حاجة اسمها Lazy Loading دي بتشتغل لما ابقي كاتب في ال Collection الي بيربط ال Classes ببعض قبلها ال keyword Virtual وهنا لما اجي استخدم ال data دي او iterate عليها بيعملي loading لل Collection فرضا معايا Department وعايز اعرض ال data بتاعته ف طبعا هو فيه Collection من ال Employee ف افضل طبعا اني ماجبش ال Collection بتاع ال Employee دي غير لو عوزتة او لما iterate عليه ف اعملهم Load بقا في ال memory ولو مافيش ال keyword Virtual دي هيجيب ال data كلها مرة واحدة بال Collection وسلملي بقا علي ال Performance بس كل الكلام ده مش هيبقي مهم في ال core خلي بالك بس معلومة تبقي عارفها وخلاص 

### في EF Core
ال Lazy Loading **مش بيشتغل تلقائي**.
لازم:
- تثبت package اسمها `Microsoft.EntityFrameworkCore.Proxies`
- وتفعلها بـ:

`options.UseLazyLoadingProxies();`
افتراضيًا EF Core بيعمل **No Lazy Loading** 
لو عملت:

`var dept = context.Departments.First();`

الـ Employees مش هيتجابوا خالص  
إلا لو استخدمت:

- `Include()` (Eager Loading)

- أو `Entry().Collection().Load()` (Explicit Loading)
ال Lazy Loading موجود في EF Core  
بس مش مفضل استخدامه في تطبيقات Production كتير  
عشان بيعمل Queries كتير (N+1 Problem)

ال **Navigation Properties** (خصائص التنقل) هي خصائص خاصة في إطار عمل Entity Framework (وكذلك في EF Core) تُعرّف على الكيانات (Entities) لتمثيل العلاقات بينها في قاعدة البيانات [](https://learn.microsoft.com/ar-sa/dotnet/framework/data/adonet/navigation-property).

تخيل أنك تتعامل مع كائنات في لغة C#، وتريد الوصول إلى البيانات المرتبطة بكل كائن بطريقة طبيعية وسهلة. هذا بالضبط ما توفره Navigation Properties.
### تعريف بسيط

هي **جسر يربط الكيانات ببعضها**، مما يتيح لك التنقل من كيان إلى الكيان المرتبط به مباشرة عبر خصائص في الكود، دون الحاجة لكتابة استعلامات JOIN معقدة [](https://cloud.tencent.cn/developer/information/%E5%8F%AF%E4%BB%A5%E5%AD%98%E5%82%A8%E6%9D%A5%E8%87%AA%E4%B8%A4%E4%B8%AA%E4%B8%8D%E5%90%8C%E8%A1%A8%E7%9A%84%E5%A4%96%E9%94%AE%E7%9A%84%E5%AD%97%E6%AE%B5%E7%9A%84%E5%AE%9E%E4%BD%93%E6%A1%86%E6%9E%B6%E5%AF%BC%E8%88%AA%E5%B1%9E%E6%80%A7-salon). 

// بدون Navigation Properties - الطريقة التقليدية
`var orders = db.Orders.Where(o => o.CustomerId == 5).ToList();`

`// مع Navigation Properties - الأسلوب الأنيق`
`var customer = db.Customers.Find(5);`
`var orders = customer.Orders; // مباشرة! 🎯`
***مهمة جدا ها*** 
![[Pasted image 20260301034141.png]]
هنا انا بقولو جبلي ال Department الي ال ID بتاعة او ال Primary Key بتاعة 3 
ف ال Fun Find حافظ انه بيشتغل علي ال Primary Key ها فمش محتاج Condition احطه يعني هو بي Generate ال Condition بداخل ال Fun Find 

## الأول: `Find()` بتعمل إيه باختصار؟

- بتجيب Entity عن طريق **Primary Key فقط**
    
- الأول بتدور في الـ Change Tracker (الذاكرة)
    
- لو ملقتهوش → تضرب Query على الداتابيز
    
- لو لسه ملقتهوش → ترجع `null`
يبقى هي عندها ميزة مش موجودة في LINQ العادي.

### `Find()`

`context.Users.Find(1);`
 تستخدم مع Primary Key فقط    و بتستفيد من Tracking  و أسرع لو الـ Entity متحمّلة قبل كده   و بترجع null لو مش موجود
### 🔹 `Single()`

`context.Users.Single(u => u.Id == 1);`

✔ تقدر تستخدم أي شرط  
❌ بتضرب Query كل مرة  
❌ بترمي Exception لو مفيش نتيجة  
❌ بترمي Exception لو في أكتر من نتيجة
### استخدم `Find()` لما:

- بتجيب بالـ Primary Key  و شغال في نفس DbContext و عايز تستفيد من Tracking
ال Single مش مستخدمة كتير ها المهم ال First Or deFault وال Async Version بقا كمان  

ازاي نعمل update في ال EF 
يعني إيه Update في EF Core؟ 
في EF Core مفيش حاجة اسمها:   UPDATE Table SET ...  بشكل مباشر منك. 
اللي بيحصل فعليًا : EF بيعمل **Tracking** للـ Entity  و يقارن القيم القديمة بالجديدة و يولد SQL Update فيه الأعمدة اللي اتغيرت بس ها الي اتغيرت بس و ينفذ `SaveChanges()` يعني EF بيشتغل بأسلوب اسمه:
Change Tracking Based Update
ال EF Core بيعتمد على:
- `DbContext` = Unit Of Work
- Change Tracker = Object Graph Tracker
- `SaveChanges() = Commit`

يعني انت بتعدل في Object  
مش في Database مباشرة.
#EX 
`var user = context.Users.Find(1);`
`user.Name = "Hassan";`
`await context.SaveChangesAsync();`

1. ال`Find()` جاب Entity او Object 
2. الEF سجل نسخة Original Values
3. لما غيرت في ال Name ال EF  علّم  علي property دي Modified
4. ال `SaveChanges()` ولد:   `UPDATE Users SET Name = 'Hassan' WHERE Id = 1;` يعني اول ما بكتب Save Changes ال Query بتتعمل وتروح تتنفذ علي SQL ها يعني قبل كدا هو لسه ما اتغيرش حاجة بعد سطر ال Save Changes و يظهر بقا التغير و بيحدث الأعمدة اللي اتغيرت بس  و أفضل سيناريو Performance   ده الـ Recommended Way

# الأفضل في Disconnected Scenario & API

## الطريقة الاحترافية:

`var user = new User { Id = dto.Id };`  
`context.Users.Attach(user);`  
  
`context.Entry(user).Property(x => x.Name).IsModified = true;`  
  
`await context.SaveChangesAsync();`

✔ بيحدث عمود محدد فقط  
✔ أفضل في APIs كبيرة  
✔ يمنع Overposting
- API DTO → Attach + Property.IsModified
- آلاف السجلات → ExecuteUpdate

## Tracked Update

DB → Entity → Modify → ChangeTracker → SaveChanges → SQL

## ExecuteUpdate

LINQ → Direct SQL → DB
دي الافضل لما اعوز اعدل في الاف ال row في نفس الوقت 

`await context.Employees`  
    `.ExecuteUpdateAsync(s => s`  
        `.SetProperty(e => e.Salary, e => e.Salary + 1000));`

✔ Query واحدة  
✔ أسرع بكتير  
✔ Production Grade

طبعا لو كتبت كدا 

![[Pasted image 20260301043209.png]]
التغير ماسمعش اكيد لسه في ال DB هو فقط سمع في ال Memory بتاعتي الي ف ال Ram يعني فقط ها 
لما اكتب بقا كدا 
مهم جداً:  
ال EF Core بيشتغل بنظام اسمه **Unit of Work pattern**  
يعني بيجمع كل التغييرات وبعدين يبعتها دفعة واحدة عند SaveChanges.

![[Pasted image 20260301043325.png]]
هنا بقا تم التغير وسمعت في ال DB الي هي SQL يعني عندي طب ده حصل ازاي محتجين اننا نكلم عن حاجة اسمها Change Tracker  عشان نفهم 
الـ **Change Tracker** هو مكون داخلي داخل `DbContext` مسؤول عن:
- تتبع كل Entity جت من الـ context
- معرفة حالتها (اتغيرت؟ اتحذفت؟ جديدة؟)
- تجهيز SQL المناسب عند `SaveChanges()`
ايه بقا دي حاجة هي بتت Tracker علي ايه الي بيحصل علي مستوي ال objects الي ال Context هيجبهالي من ال DB 
	ال Context بتاعامل مع object جاية من Departments & Employees الي يبيحصل بقا لما بت Query عن طريق ال Context بتاعك ال Context يروح لل Db يجيب منها ال data علي شكل Rows ويرجعها لحضرتك في ال app بتاعك في شكل object of Department & Employees  وهكذا طب ال Default Action الي بيعمله ال Context ان اي object هيجي عن طريقه بيعمله Tracking يعني بيراقبه ازاي ؟ زي مانت معاك Reference لهذا ال object بتشتغل بيه ال Context بيحتفظ عنده ايضا ب Reference لهذا ال object 
	يبقي اي object هيوصل لل memory عن طريق هذا ال Context ال Context by default هيعمل عليه tracking ازاي يعم بانه بيحتفظ عنده ب ref من هذا ال object طب بيحتفظ بيه فين ؟ 
	عامل Class مخصوص لهذا الموضوع واسمه Entry وكل بقا Row هيجي من ال Db زي مابيعملك ليه مكافأ object مثلا من Department ويدهولك هو بقا عنده هيعمل object من Entry ويحتفظ بمجموعة من المعلومات عن هذا ال object الي ادهولك 
	الـ `EntityEntry` ده بيحتوي على:

- Current Values
- Original Values
- State
- Metadata
- Property tracking info

  يعني هو مش مجرد reference،  
  هو object غني بالمعلومات.
	طب فايدة ده ايه ان حضرتك علي مستوي ال memory لما تغير في حاجة من الحاجات الي موجودة في هذا ال object ف هنحط flag جوا هذا ال object من Entry عشان نقول ان ال object ده تم تعديله او حصل فيه كذا ولما بقا نقول Save changes هيروح يبص عنده علي ال List الي من ال Entry 
	فين يعم ال objects الي تم تعديلها فيروح بعدها يعملها update علي ال Db وده مهم عشان يعدل بس الحاجات الي اتعدلت فعلا واخر حاجات كمان مايعدلش كله او حاجة عدلتها اكثر من مرة واستقريت علي حاجة ف يعدل علي اخر value فقط بعد مايشوف ال Save changes 
	هل الكلام ده هياثر علي ال Performance اه طبعا لان كدا كل object هيبقي جاي من ال Db هيتعمله object قصاده من الناحية الثانية من Entry صح بيحتفظ جواه بمجموعة من المعلومات عنك 
	عشان عايز احط مثلا معلومة انك اتعدلت احط ده فين مهو مش موجود داخل Class Department ف بعمل class اخر عشان يحط معلومة دي وهو هيبقي بيحتوي علي ref منك + شوية معلومات زيادة اخري هحطها 
	ف معظم الاوقات ال Tracking ده بيبقي مالهوش لازمة واقدر اقولو اني مش عايز ا Track عادي بطريقة معينه هنعرفها عشان طبعا ال Performance هتبقي في ذمه الله كدا 
	ال Entry جواه property اسمها State فهي بتعبر عن ال Status بتاع هذا ال object 
وال State ده Enum وفيه مجموعة من ال Values من ضمنها Modefid فحضرتك لما تيجي تغير في ال Department ال Name بتاعته ف ال State ألي جوا ال entry بتاعت object هذا ال Dapartment هتتغير وتبقي Modefid وبناء علي هذا لما ت Call Save changes ال Fun هتعمل حاجة من جواها اسمها Detect Changes يعني بتروح تلف علي كل ال Entry الي مع ال Context وتبدأ تشوف ايه الي من ال State دول Modefid فهل نقدر نوصل لل State دي يعني ونغير فيها ف اه طبعا 

![[Pasted image 20260301221222.png]]
هنا انا بقولو هاتلي ال object بتاعت ال entry الي خاص بهذا ال Department 

![[Pasted image 20260301221336.png]]

وادي بقا ال options الي موجودين 

![[Pasted image 20260301221409.png]]
امتي Added 
لما ده يبقي object جديد بالنسبة لل Context واكنك بتعمله insert 
طب Deleted يعني اتمسح من ال Context بس لسه موجود في ال Db 
طب Modified يعني اتغير حصله Update 
وطبعا لا يستحسن انك تلعب فيها بايدك اصلا انا بس بوريهالك عشان تبقي عارفها مش اكثر 
في ال Design Pattern ممكن نغيرها لما نتكلم عن حاجة اسمها Repository 

**في طريقتين عشان نقول لل Context مالكش دعوة ماتعملش Track سواء ال data دي object واحد او اكثر من object***   
- ![[Pasted image 20260301222144.png]]
دي معناها ان ال object الي معمول من Department ده الي عدلته حاليا اهو انا فصلتة خالص عن ال Context لما كتبت __Detached__ بقا معنديش object تبعة في ال Entry 
يعني بقولو ال entry بتاعت ال object ده الي عندك شيلها مش عايزها 

- طب افرض انا بيجب data كتير اصلا مش object واحد يعني عملت query جابتلي list من object وممكن مش من Class او table واحد لا ده من اكثر من Class مثلا 
فمثلا انا ب read only علي ال data ومش بعمل عليها اي تغير ولا Update or Delete ف مالهوش لازة اني اعملهم object مقابله في ال Entry ويبهدلي ال performance علي الفاضي 
فانا ب select data بمجرد بس هخدها واعرضها او اديها لل Client يشوفها زي Website كدا Form مثلا هيشوفها 
فانا عارف مسبقا ان ال Query ده راجع منه data Read only بس ف ازاي اقولو كدا واقولو بلاش تعمل Tracking ف عندي Fun جاهزة اسمها `AsNoTracking` 

![[Pasted image 20260301222917.png]]
معناها يعم ال Context ال objects الي جاية دي مالكش دعوة بيها هي Read Only ف مش هيعمل objects مقابله ليها في ال Entry طب عوزت اخليه ي Track بعد ما خليتهم No Tracking 
من ناحية ال object اقدر اعمل ده ب Fun Attach بداخل ال Collection Department 

![[Pasted image 20260301223226.png]]

وبعد السطر ده هيبقي ال State بتاعتة Unchanged لغاية بقا لو عدلت مثلا او مسحته ف يتم تغير ال State بعدها فهو هيبقي طبعا عاملو object مقابله في ال Entry 

## `SaveChanges بتعمل DetectChanges"`

🟢 صح لكن فيه نقطة أحدث لازم تعرفها.

افتراضياً:  `SaveChanges()`  بيستدعي داخليًا:  `ChangeTracker.DetectChanges()`

لكن تقدر تتحكم في ده:   `context.ChangeTracker.AutoDetectChangesEnabled = false;`
 وده بيستخدم في High-performance scenarios

## هل ده بيأثر على Performance؟" نعم جداً.
كل Entity tracked =  
زيادة Memory + CPU overhead
عشان كده في الـ Read-only scenarios نستخدم: `AsNoTracking()`

التغيير اليدوي للـ State بيستخدم في:

- Repository Pattern
- Detached Scenarios
- Web APIs
في EF Core 5+ ظهر كمان:

`AsNoTrackingWithIdentityResolution()`
وده بيحل مشكلة تكرار نفس الـ entity في joins.


## The DbContext lifetime

The lifetime of a `DbContext` begins when the instance is created and ends when the instance is [disposed](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/unmanaged). A `DbContext` instance is designed to be used for a _single_ [unit-of-work](https://www.martinfowler.com/eaaCatalog/unitOfWork.html). This means that the lifetime of a `DbContext` instance is usually very short.
يبقي بيبدا بأنشاءة وينتهي لما تتخلص من ال Object وهو يستخدم لوحدة عمل واحدة يعني عمرة ف الاغلب بيبقي قصير 
"A Unit of Work keeps track of everything you do during a business transaction that can affect the database. When you're done, it figures out everything that needs to be done to alter the database as a result of your work." 

"تقوم وحدة العمل بتتبع كل ما تفعله أثناء معاملة تجارية يمكن أن تؤثر على قاعدة البيانات. وعندما تنتهي، فإنها تكتشف كل ما يجب القيام به لتغيير قاعدة البيانات نتيجة لعملك."
يعني تفضل تتحتفظ بكل تغير او Action بتعمله واول ما تقوله Save Changes يغير كله مره واحدة عشان مايفضلش رايح جي علي ال DB 

# Entity Types
Including a DbSet of a type on your context means that it is included in EF Core's model; we usually refer to such a type as an _entity_. EF Core can read and write entity instances from/to the database, and if you're using a relational database, EF Core can create tables for your entities via migrations.
## Including types in the model

By convention, types that are exposed in DbSet properties on your context are included in the model as entities. Entity types that are specified in the `OnModelCreating` method are also included, as are any types that are found by recursively exploring the navigation properties of other discovered entity types.

In the code sample below, all types are included:

- `Blog` is included because it's exposed in a DbSet property on the context.
- `Post` is included because it's discovered via the `Blog.Posts` navigation property.
- `AuditEntry` because it is specified in `OnModelCreating`.
بحسب الـ **Convention** (القواعد الافتراضية في EF Core):
أي Type يتم تعريفه داخل `DbSet` في الـ `DbContext` يتم إدراجه تلقائيًا داخل الـ Model على أنه **Entity**. او Table يعني في ال DB 
- أي Entity Type يتم تحديده صراحة داخل `OnModelCreating` يتم إدراجه أيضًا. انه Entity 
- وأيضًا أي Type يتم اكتشافه أثناء الاستكشاف التلقائي (recursively) للـ **Navigation Properties** الخاصة بالـ Entity Types التي تم اكتشافها بالفعل. ده لما يكون العلاقة M: N ف هو بيعملك bridge من نفسه لو انت ماعملتهوش 
### في المثال التالي، جميع الأنواع يتم إدراجها في الـ Model:

- ال`Blog` تم إدراجه لأنه مُعرّف داخل `DbSet` في الـ Context.
    
- ال `Post` تم إدراجه لأنه تم اكتشافه من خلال الـ Navigation Property المسماة `Blog.Posts`.
    
- ال `AuditEntry` تم إدراجه لأنه تم تحديده صراحة داخل `OnModelCreating`.
- 
```
internal class MyContext : DbContext
{
    public DbSet<Blog> Blogs { get; set; } // This Entity 

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditEntry>(); // This Entity also
    }
}

public class Blog
{
    public int BlogId { get; set; }
    public string Url { get; set; }

    public List<Post> Posts { get; set; }
}

public class Post
{
    public int PostId { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }

    public Blog Blog { get; set; }
}

public class AuditEntry
{
    public int AuditEntryId { get; set; }
    public string Username { get; set; }
    public string Action { get; set; }
}
```

الـ Model هو:
الخريطة اللي EF بيستخدمها عشان يعرف إيه الجداول ,  إيه الأعمدة , إيه العلاقات 
ال EF يعرف إزاي إن Class معينة تعتبر Entity ويتعامل معاها كجدول في الداتابيز؟
في 3 طرق أساسية 👇
- ال `DbSet` = تصريح مباشر
#EX 
`public DbSet<Blog> Blogs { get; set; }`
يبقي آه ده Entity رسمي وداخل في الـ Model. 
# Navigation Property = اكتشاف غير مباشر
لو عندك:
`public class Blog`  
`{`  
    `public List<Post> Posts { get; set; }`  
`}`

حتى لو معندكش:  `DbSet<Post>`   ال EF هيمشي ورا الـ Navigation Property  
ويقول:  طيب الـ Post ده كمان لازم يبقى Entity   لأنه مرتبط بكيان موجود بالفعل.
وده اسمه:  **Recursive Model Discovery**  يعني اكتشاف متسلسل عبر العلاقات.

# OnModelCreating = تصريح يدوي

`protected override void OnModelCreating(ModelBuilder modelBuilder)`  
`{`  
    `modelBuilder.Entity<AuditEntry>();`  
`}`
حتى لو مش موجود `DbSet`  ال EF هيضيفه في الـ Model. 
لو عندك Class مش:
- في `DbSet`
- ولا في Navigation
- ولا في `OnModelCreating`
ال  EF مش هيعتبرها Entity  
→ مش هيتعملها Table  
→ مش هتدخل في Migration

## Excluding types from the model
ال EF مش هيعتبر الـ Class دي Entity أصلًا.  ولا جدول  ولا علاقة  ولا Migration  ولا Query كأنها مش موجودة.
[NotMapped]
يبقى EF يقول:  دي Class مساعدة، مش Entity.

If you don't want a type to be included in the model, you can exclude it:
إذا كنت لا تريد أن يتم إدراج نوع (Type) معين داخل الـ Model، يمكنك استبعاده باستخدام: 
- [Data Annotations](https://learn.microsoft.com/en-us/ef/core/modeling/entity-types?tabs=data-annotations#tabpanel_1_data-annotations)
- [Fluent API](https://learn.microsoft.com/en-us/ef/core/modeling/entity-types?tabs=data-annotations#tabpanel_1_fluent-api)
C#
```
[NotMapped]
public class BlogMetadata
{
    public DateTime LoadedFromDatabase { get; set; }
}
```
استخدام `[NotMapped]` يعني أن هذا الـ Type لن يتم تضمينه في الـ Model، وبالتالي لن يتم اعتباره Entity، ولن يتم إنشاء جدول له في قاعدة البيانات. وكذلك في ال Attribute or property 

Excluding from migrations
### الاستبعاد من الـ Migrations فقط
الـ Entity تفضل موجودة  
لكن الـ Migration ميعملش جدول ليها.
يعني:
✔ تقدر تعمل Query عليها  
✔ تدخل في Relationships  
✔ تتعامل معاها عادي
#EX 
في مشاريع كتير:
- عندك نظام Identity
- والـ Tables موجودة أصلًا في Database
مش عايز Migration تعملهم تاني.
فبتقول:  `t => t.ExcludeFromMigrations()`
كأنك بتقول لـ EF:
 الجدول موجود ومتدبر حاله  انت بس استخدمه. 

أحيانًا يكون من المفيد أن يتم ربط نفس الـ Entity Type بأكثر من `DbContext`.

هذا شائع جدًا عند استخدام **Bounded Contexts** (مفهوم من Domain-Driven Design)، حيث يكون لكل Context `DbContext` خاص به.
`protected override void OnModelCreating(ModelBuilder modelBuilder)`
`{`
    `modelBuilder.Entity<IdentityUser>()`
        `.ToTable("AspNetUsers", t => t.ExcludeFromMigrations());`
`}`

بهذا الإعداد:
- لن تقوم الـ Migrations بإنشاء جدول `AspNetUsers`.
- ولكن `IdentityUser` يظل موجودًا داخل الـ Model.
- ويمكن استخدامه بشكل طبيعي في Queries و Relationships.
إذا أردت لاحقًا أن تعود لإدارة الجدول باستخدام Migrations:
- تقوم بإنشاء Migration جديدة
- بدون استخدام `ExcludeFromMigrations()`
وسوف تحتوي الـ Migration التالية على أي تغييرات تمت على الجدول.

![[Pasted image 20260301214030.png]]


## Table name

By convention, each entity type will be set up to map to a database table with the same name as the DbSet property that exposes the entity. If no DbSet exists for the given entity, the class name is used.

You can manually configure the table name:

- [Data Annotations](https://learn.microsoft.com/en-us/ef/core/modeling/entity-types?tabs=data-annotations#tabpanel_2_data-annotations)
- [Fluent API](https://learn.microsoft.com/en-us/ef/core/modeling/entity-types?tabs=data-annotations#tabpanel_2_fluent-api)

C#

```
[Table("blogs")]
public class Blog
{
    public int BlogId { get; set; }
    public string Url { get; set; }
}
```

C#

```
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Blog>()
        .ToTable("blogs");
}
```

### اسم الجدول

بحسب الـ **Convention** في EF Core:

كل Entity Type يتم ربطه بجدول في قاعدة البيانات يحمل نفس اسم الـ `DbSet` الذي يعرّف هذا الـ Entity داخل الـ `DbContext`.
إذا لم يكن هناك `DbSet` لهذا النوع، يتم استخدام اسم الـ Class كاسم للجدول. 
### يمكن تعديل اسم الجدول يدويًا باستخدام:

- **Data Annotations**
- **Fluent API**

مثال باستخدام Data Annotation:  اما اكتب كدا فوق اسم الكلاس [Table("blogs")] ال Attribute ده 
هنا سيتم إنشاء جدول اسمه `blogs` بدلًا من الاسم الافتراضي.
واقدر اعمل ده عن طريق ال Fluent زي ما معمول فوق بردو في الكود كدا 

# Table Schema

### الـ Schema
عند استخدام قاعدة بيانات Relational:
بشكل افتراضي يتم إنشاء الجداول داخل الـ Default Schema الخاص بقاعدة البيانات.
مثال:
- في Microsoft SQL Server → الـ Default Schema هو `dbo`
- في SQLite → لا يوجد دعم للـ Schemas 
يمكن تحديد Schema معين كالتالي:

[Table("blogs", Schema = "blogging")]  

`public class Blog`  
`{`  
    `public int BlogId { get; set; }`  
    `public string Url { get; set; }`  
`}`

بدلًا من تحديد الـ Schema لكل جدول، يمكن تعيين Default Schema على مستوى الـ Model بالكامل:

`protected override void OnModelCreating(ModelBuilder modelBuilder)`  
`{`  
    `modelBuilder.HasDefaultSchema("blogging");`  
`}`

# ثانيًا: يعني إيه Schema؟

الـ Schema زي Folder داخل قاعدة البيانات.

في SQL Server:

`dbo.Blogs`  
`sales.Orders`  
`hr.Employees`
`dbo` هنا مش Database  
ده Namespace جوه الداتابيز.
## ليه أستخدم Schema مختلف؟

- فصل منطقي بين Modules
    
- تنظيم Microservices
    
- فصل Domain معين
    

مثال:

`modelBuilder.HasDefaultSchema("blogging");`

كأنك بتقول:  > كل الجداول هتبقى تحت blogging.* 

_______
## في حاجة بقا مهمة جدا 

وهي عملية ال Bulk Loading وهي مشكلة من مشاكل ال EF 
يعني مثلا انا عايز load كل الموظفين وازود ال Salary بتاعهم كلهم 10 في الميه ف هعمل Update كنا علي مستوي ال SQL كنا Update كذا , Set Salary + 10 *100 / 100 وخلاض* صح دلوقتي في ال C# وال EF علي مستوي ال Context ف لا ف الحل للاسف انك ت Load ال data كلها عندك بتاعت كل الموظفين وتعملهم Update وبعدين يحصلهم Tracking وبعدين تعمل Save changes ف ده للاسف حاجة سيئة جدا 
ف هي Bulk Operation فيها مشكلة وفلقوا لها مجموعة من الحلول ل bulk Operation زي ال update او insert or delete ب Stored procedure بس حاسس دي مش حل كويس 

فده حل زمان ها 
لو عايز تعمل:  Update لكل الموظفين وتزود 10%
كنت بتعمل: وطبعا ده ك Performance في ذمة الله 

`var employees = context.Employees.ToList();`  
  
`foreach (var emp in employees)`  
`{`  
    `emp.Salary += emp.Salary * 0.1m;`  
`}`  
`context.SaveChanges();`

- كل البيانات تتحمل في الذاكرة
- الChange Tracking يشتغل على كل row
- ال `SaveChanges` تبعت Update statement لكل موظف
يعني لو عندك 10,000 موظف  
هيتبعت 10,000 Update Query 😵‍💫
دي اسمها:  Row-by-row update  -> مش Bulk Update حقيقي
 ده كان __Performance Killer.__ 

[ExecuteUpdate](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.relationalqueryableextensions.executeupdate) and [ExecuteDelete](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.relationalqueryableextensions.executedelete) are a way to save data to the database without using EF's traditional change tracking and [SaveChanges()](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbcontext.savechanges#microsoft-entityframeworkcore-dbcontext-savechanges) method. 
`ExecuteUpdate` و `ExecuteDelete` هما طريقتان لحفظ التغييرات في قاعدة البيانات بدون استخدام آلية **Change Tracking التقليدية** في EF وبدون الاعتماد على `SaveChanges()`.

من EF Core 7 Microsoft قدمت: 🔥 `ExecuteUpdate` و `ExecuteDelete` 
وده الحل الرسمي من Microsoft  
ومن غير ما تعمل Load للبيانات.
المصدر الرسمي:  
Microsoft Learn – EF Core 7 – `ExecuteUpdate`  
[https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete)

# الفكرة الجديدة
بدل ما تحمل البيانات  فتخلي EF يولد SQL مباشر زي:

`UPDATE Employees`  
`SET Salary = Salary * 1.1`

من غير ما يعمل Tracking  
ومن غير `SaveChanges`  
ومن غير ما يحمل Rows في Memory. 
#EX 

`await context.Employees`
    `.ExecuteUpdateAsync(e =>`
        `e.SetProperty(`
            `emp => emp.Salary,`
            `emp => emp.Salary * 1.10m`
        `));`

ال EF يولد SQL واحد فقط:

UPDATE Employees  
SET Salary = Salary * 1.10

ف ده  بقا __Bulk Update حقيقي.__
# ليه ده أفضل؟
- مفيش Loading في Memory
- مفيش Tracking
- مفيش `SaveChanges`
- وQuery واحدة بس
- ال Performance عالي جدًا

# طيب Bulk Insert؟

ال EF لسه مفيهوش InsertBulk رسمي بنفس الطريقة  
لكن: AddRange أسرع من Add
- أو تستخدم Libraries زي:  `EFCore.BulkExtensions` (مش Microsoft رسمي) 
# نقطة مهمة جدًا

ال `ExecuteUpdate`:
- مش بيعمل Change Tracking
- مش بيشغل Validation
- مش بيشغل Business Logic
هو SQL مباشر.

## ExecuteDelete

افترض إنك محتاج تمسح كل الـ Blogs اللي تقييمها أقل من رقم معين.
### باستخدام الأسلوب التقليدي (SaveChanges):

c#

```
await foreach (var blog in context.Blogs.Where(b => b.Rating < 3).AsAsyncEnumerable())
{
    context.Blogs.Remove(blog);
}

await context.SaveChangesAsync();
```

الطريقة دي غير فعالة للأسباب التالية:

1. بنعمل Query يجيب كل الـ Blogs اللي تنطبق عليها الشروط.
    
2. ال EF يقوم بتحميل (materialize) كل Blog في الذاكرة كـ object.
    
3. يبدأ يعمل لها Tracking داخل Change Tracker.
    
4. نبلغ EF إن كل Blog منهم لازم يتم حذفه.
    
5. عند `SaveChanges()`، EF يولد **DELETE statement لكل Blog على حدة**.
لو عدد الـ Blogs كبير → الأداء هيكون سيئ جدًا.

Here is the same task performed via the [ExecuteDelete](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.relationalqueryableextensions.executedelete) API:
c#
```
await context.Blogs.Where(b => b.Rating < 3).ExecuteDeleteAsync();
```
This uses the familiar LINQ operators to determine which Blogs should be affected - just as if we were querying them - and then tells EF to execute a SQL `DELETE` against the database:

- نستخدم نفس LINQ operators لتحديد البيانات المطلوبة.
- لكن بدل ما نجيب البيانات في الذاكرة،
- ال EF يترجم الـ LINQ مباشرة إلى SQL DELETE statement ويتم تنفيذه في قاعدة البيانات
الـ SQL الناتج:

DELETE FROM [b]  
FROM [Blogs] AS [b]  
WHERE [b].[Rating] < 3

مميزات الطريقة دي لا يتم تحميل أي بيانات في الذاكرة.
- لا يتم استخدام Change Tracker.
- يتم تنفيذ العملية بالكامل داخل قاعدة البيانات.
- الأداء أعلى بكثير.
- تقدر تستخدم أي تعبير LINQ معقد لتحديد الصفوف المطلوب حذفها، وهيتم ترجمته إلى SQL.
Set-based persistence => ده اسم ال Concept 
الطريقة القديمة:
زي ما تقول للعامل:  
"امسح كل كرسي لوحده وروح رجعلي بعد كل واحد"
الطريقة الجديدة:
"امسح كل الكراسي اللي لونها أحمر مرة واحدة"
فرق ضخم.

## ExecuteUpdate

Rather than deleting these Blogs, what if we wanted to change a property to indicate that they should be hidden instead? [ExecuteUpdate](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.relationalqueryableextensions.executeupdate) provides a similar way to express a SQL `UPDATE` statement:
بدل ما نحذف الـ Blogs اللي تقييمها أقل من 3،  
ماذا لو أردنا تعديل خاصية معينة — مثل جعلها غير مرئية (`IsVisible = false`)؟

ال `ExecuteUpdate` توفر طريقة للتعبير عن SQL UPDATE مباشرة باستخدام LINQ، بدون استخدام Change Tracking وبدون `SaveChanges`. 

```
await context.Blogs
    .Where(b => b.Rating < 3)
    .ExecuteUpdateAsync(setters => setters.SetProperty(b => b.IsVisible, false))
```

1. نستخدم LINQ لتحديد الصفوف المطلوبة.
2. نستخدم `SetProperty` لتحديد:
    - الخاصية المراد تعديلها (`IsVisible`)
        
    - والقيمة الجديدة (`false`)
الـ SQL الناتج:

UPDATE [b]  
SET [b].[IsVisible] = CAST(0 AS bit)  
FROM [Blogs] AS [b]  
WHERE [b].[Rating] < 3
# تحديث أكثر من خاصية
يمكنك تحديث عدة أعمدة في نفس العملية:

c#

```
await context.Blogs
    .Where(b => b.Rating < 3)
    .ExecuteUpdateAsync(setters => setters
        .SetProperty(b => b.IsVisible, false)
        .SetProperty(b => b.Rating, 0));
```

This executes the following SQL:

SQL

```
UPDATE [b]
SET [b].[Rating] = 0,
    [b].[IsVisible] = CAST(0 AS bit)
FROM [Blogs] AS [b]
WHERE [b].[Rating] < 3
```
يعني SQL UPDATE واحدة فقط — مهما كان عدد الصفوف.

_______________
لـ **DbContext** بيعمل نوع من الـ **Caching** للـ entities اللي اتحملت قبل كده، وده اسمه  **First-Level Cache** أو الـ **Change Tracker**. 
أي Entity جت من الـ Database عن طريق الـ Context، بيتم تخزينها جوه الذاكرة بتاعته.  
فلو طلبتها تاني بنفس المفتاح، مش لازم يروح للـ DB مرة تانية.

ال Where بترجع List من الي بيحقق الشرط الي كاتبة فيها ولكن Single هي بترجع value واحدة 
ولو لقت ان الشرط الي انت كاتبة في ال Single بيطابق اكثر من item هترجعلك exception 

انهو افضل ال Find ولا ال Single 
![[Pasted image 20260304214604.png]]
ساعات Find بتبقي اسرع وساعات Single بتبقي اسرع طب ليه ؟ 
ف Find الاول هتدور في ال Cache بتاع ال Context لو لقيت ال Item الي انت عايزو هرتجعهولك علطول من غير ما تروح ال DB ف كدا بقت سريعة طبعا 
فلو ال object موجود معاك ف Find اكيد هتبقي اسرع ليه عشان Single بتروح تجيبة من ال Db علطول من غير ما تروح لل Cache
فلو ال object مش موجود ال Single هتبقي اسرع لانها هتروح Direct ع طول علي ال Db لكن Find هتمشي خطوطين عشان تروح 
فده دور ال Cache الي ف ال Context انه بيخرن فيه object عملت عليه query قبل كدا ف يسبهولك في ال Cache عشان لو عملت عليه تاني فتروح لل Cache تجيبة علطول بدل ما تروح تجيبه تاني من ال Db 
ال `Single` مش بتبص في الـ Cache الأول.  
هي بتبني Query وتروح تنفذها مباشرة على الـ Database. يعني حتى لو الـ Entity كان متحمل قبل كده،  
هي برضه هتروح تسأل الـ DB.
ال `Find` تشتغل فقط بالـ **Primary Key**.  
لكن `Single` تقدر تستخدم أي شرط.
في مشكلة بردو بتحصل في موضوع ال Caching ده ان مثلا انا جبت object عندي في ال Cache عند ال Context وحد غير ف ال database علي ال object ده في ال Db نفسها ف انها اروح اعمل query تاني عليه ب method زي Find تجبهولي من ال Cache وهو اصلا النسخة القديمة ماشفش التغير الي حصل عليه ف دي مشكلة اخري اخد بالي منها وانا شغال عليها 
___________
# Insert 
![[Pasted image 20260304215839.png]]
عادي هعمل object جديد اهو واحط ال Data بتاعتة واعمله Insert in Db باستخدام Fun Add عشان ال Department دي Collection اكيد فيها Fun Add بس طبعا لغاية الخطوة دي ماحصلش حاجة هو فقط ال State اتغيرت وبقت Added ليس الا لكن لسه ماسمعتش في ال Db 
فلازم طبعا اعمل Save Changes 
![[Pasted image 20260304220044.png]]
وال Add بتاخد object واحد ها 
لو عايز ت insert اكثر من object في نفس الوقت تستخدم ال _Fun add Range_ 

`الـ INSERT بيحصل فقط عند: await context.SaveChangesAsync()` 
ال `Add` بتضيف **Entity واحدة** للـ `DbContext` بحالة `EntityState.Added`. 
`var blog = new Blog`
`{`
    `Url = "https://myblog.com"`
`};`

`context.Blogs.Add(blog);`

`await context.SaveChangesAsync();`
### اللي حصل داخليًا:
1. الـ blog اتحط في Change Tracker.
2. حالته بقت `Added`.
3. عند `SaveChanges` اتولد SQL:
`INSERT INTO Blogs (Url)`  
`VALUES ('https://myblog.com');`
ال `AddRange` بتضيف **مجموعة Entities مرة واحدة**.
#EX 

`var blogs = new List<Blog>`
`{`
    `new Blog { Url = "https://blog1.com" },`
    `new Blog { Url = "https://blog2.com" },`
    `new Blog { Url = "https://blog3.com" }`
`};`

`context.Blogs.AddRange(blogs);`
`await context.SaveChangesAsync();`
كلهم بيتعلموا `EntityState.Added`. 
# إمتى تستخدم AddRange؟
 لما عندك مجموعة جاهزة  
 لتحسين readability  
 عشان الكود يبقى أنضف
الحلو في الموضوع كمان ايه اني لما اعمل كدا 

![[Pasted image 20260305060106.png]]

هلاقي ال Employee فعلا اضاف في ال Db 
انت اه هنا عامل add ل object من Department بس ايوا وانت بتعمل Save Changes هيبص جواه هيلاقي في 2 جواه object من employees فانا كدا ك Context هفهم ان اه ه Add ال object بتاع ال Department ولكن بردو لقيت جواه 2 object from Employee جداد ف هضيفهم بردو في ال Db واعملهم insert 
ف الاول طبعا هيعمل insert ل object ال department ثم 

![[Pasted image 20260305060624.png]]
ثم هيعمل Select لاخر Id لل department بما انه identity ف هجيب اخر ID اضاف عشان اضيف ال Employees في ال ID بتاع ال Department ده 

وممكن عادي اعمل العكس باني اضيف الاول ال Employee ثم ال Department 

![[Pasted image 20260305062115.png]]

كدا لما اعمل الراجل هيطلع محترم بزيادة ويضيف ال Department الاول عشان لازم طبعا هو الي يضاف الاول ثم كدا بقا في ID لل Department ده ف هحط ال Employee ده في ال Department ده ف هيضيف ال employee بعدها بقا 
طب لو كنت عملت كدا 
![[Pasted image 20260305062450.png]]
كان هيضيف Department وال Employee اكيد لا لانه بيبص علي ال object الي بيتعمله Add هل مليان ب ال Employees ف لا ف مش هيضيفة اكيد مهو مش هيخمن كمان ف طبعا هي insert ال Department بس هنا ها 
_______
## Delete 
هجيب ال object عندي الاول 
![[Pasted image 20260305062755.png]]

ف عايز اعمله Delete مافيش مشكلة انك تعمل كدا وت Call Fun remove وتحذف بيها ال object 

![[Pasted image 20260305062929.png]]
ال Save Changes بتعمل كل الحاجات الي قبلها في transaction واحد يعني ايه 
يعني انا لو قبل Save Changes عامل عشروميت insert & update & Delete وبعد كل دول روحت عملت Call واحدة ل Save changes 
ف يستحسن اني ا Call ال Save changes مرة واحدة في الاخر وهي بقا هتروح ت reflect كل الي انت عامله ده مرة واحدة في transaction واحد يعني يا كله ي Approve يفشل ويحصله Rolle back 
___________

ممكن Call Stord procedure في ال C# عادي بس ده مش شائع مش لازم نعرف ال implementation بتاع ده ازاي المهم نعرف بس الحالات الي ممكن نعمل فيها حاجة زي دي 
## Business Logic معقد جدًا على مستوى الداتا
مثال:
- عمليات مالية
- خصم رصيد + إضافة رصيد
- تحديث أكتر من جدول مع بعض
- حسابات Aggregation تقيلة جدًا
ليه هنا SP مناسبة؟
لأن التنفيذ بيحصل جوه السيرفر مباشرة:  أسرع و أقرب للداتا  و أقل Network round trips

## Performance Critical Systems

لو عندك:
- ملايين الصفوف
    
- Reporting تقيل جدًا
- Analytics
- ETL jobs

أحيانًا SP optimized يدويًا أفضل من LINQ.
##  Legacy Systems

لو الشركة عندها DB قديمة فيها 200 Stored Procedure  
أنت مش هتعيد كتابة كل حاجة بـ EF.
هتستهلكهم زي ما هما.

_________

تعالي بقا في Case كدا عايزين نكلم عليها شوية 
قولنا معلومة ان ال Context بي cache ال data الي جيالو من ال Db صح 
بمعني انك لما ت query لو ال Result دي عنده هيجبهالك من ال memory بتاعتة بدل ما يجبها من ال Db وده ك performance اكيد كويس جدا 
ولكن بقا في مشكلة ممكن تحصل تعالي نتخيل ان في 2 شغالين علي نفس ال Db يعني شباكين في حجز نذاكر قطر  انت وقفت في شباك وانا وقفت في شباك والشباكين بتوع ال 2 موظفين بيشتغلوا علي نفس ال Db فانت قولت لل شباك 1 انا عايز احجز تذكرة ف شباك 1 عمل query وقالو فين يعم الاماكن الفاضية فرد عليه ب object بيحتوي علي ال Data بتاعت الاماكن الفاضية فقالو  المكان الفاضي هو كرسي 42 ف الراجل الي ف شباك 1 لسه ما حجزش ف التاني الي علي شباك 2 قالو يعم  شوفلي تذكرة فعمل query بردو وقالو كرسي 42 الي فاضي ف اذن علي مستوي ال app بتاعي  فكل واحد واقف علي شباك معاه معلومة ان كرسي 42 فاضي تمام فراح الراجل الاولاني قالو احجزلي الكرسي يعم فعمل query في ال Db عشان يغير ال State بتاعت الكرسي 42 بدل مايبقي فاضي تبقي محجوز تمام كدا هل في مشاكل هل انا بقا في الشباك التاني او ال app التاني انا دريان بالي حصل ده النسخة الي معايا  ف ال object الي معايا بتقولي ان الكرسي فاضي ف هقولو احجزهولي هيروح يعمل نفس ال query عشان يغير نفس ال query بدل ما فاضي تبقي محجوز ف مبروك انت حجزت الكرسي مرتين 

![[Pasted image 20260305065540.png]]

ف افتكر كل واحد علي جهاز لوحدة ها انت معاك Context وانا معايا Context اخر احنا مش مع بعض 
فبعض الاحيان ساعات ببقي محتاج ان اول واحد يعمل update ال update الاولاني يتاخد والباقي مايعملش اي update خالص ف دي Case 
عارفين فيلم كده رضا صح 
افرض اننا في شباكين في بنك ان كل واحد راح علي شباك قالو ف اول واحد قالوا انا رصيدي كام يعم قالو 5000 والتاني علي الشباك التاني انا رصيدي كام يعم قالوا 5000 ففي مشاكل 
ومش لازم توأم واحد بيسحب من البنك وواحد من ال ATM 
الراجل الاولاني هيسحب 1000 جنية والتاني هيسحب بردو 2000 جنية 
ف الشباك الاول قال balance نقصوا ب 1000 فكدا ال Balance بتاعي علي مستوي هذا ال app الاولاني بقا ب 4000 
ف الراجل ده قالوا الي هو ف شباك 2 قالوا هسحب 2000 ف علي مستوي ال app ده بقا معاه كام 3000 وهيروح ي update ب 3000 فده غلط اكيد غلط المفروض يبقي 2000 

اول حالة  بتاعت التذاكر المفروض اعترض اصلا واقولو انت ماينفعش اصلا ت update لكن  ف الحالة الاخري انا هسمحله ب ال update ولكن عشان يعمل ده لازم ياخد اخر نسخة الاول ي update بيها 
عشان بقا نعمل ده لازم نعمل حاجة اسمها ***Concurrency Check*** 
احنا معانا جهازين والجهازين رحلهم ال Salary ب 5000 ف الراجل الاولاني هيقول ال Salary - 1000 فبقا ب 4000 وهيروح ي update علي ده في ال Db ويخلي ال Salary ب 4000 ف عشان بقا الراجل التاني مايعملش update غلط فهو هينقص ال Salary عنده هيبقي ب 3000 وهو المفروض هيحاول ي update ال Salary ده ويخليه ب 3000 لكن بقا عشان الشباك التاني يكتشف ان في مشكلة حصلت وانه هي update غلط لازم يعمل ايه واصلا هعرف ازاي ان في مشكلة حصلت وانا رايح already Update ال Salary ويبقي ب 3000 وهو المفروض يبقي 2000

![[Pasted image 20260305071611.png]]

ف ازاي اعرف ان في حد قبلي عمل update عشان اكتشف ان في مشكلة حصلت وطبعا مش Check علي ال State انا في جهاز تاني مش دريان ايه الي حصل اصلا 
ف الرابط الوحيد الي بيني وبين الجهاز الاخر او الشباك الاخر هو ال Db ف عشان اقدر اعرف المشكلة هعرفها ك logic من ال Db 
ف عشان تكتشف وال Context الي عندك يعمل ده مظبوط لازم ماتروحش بال 3000 بس 
بمعني لازم ال context يحتفظ بالقيمة الجديدة  لل Salary والقيمة القديمة لل Salary ف القيمة القديمة كانت ب 5000 دي الي هو جي بيها لل Db والجدية ب 3000 فانت هتروح تقوله اعمل Update ب 3000 بس قبل ما update هيروح يشوف الاول هل القيمة ب 5000 فعلا ف هيلاقيها ب 4000 وانا اصلا جي بيها ب 5000 يبقي كدا في مشكلة ينجم امسك 
ف الشباك الاول انا هاخد ال 5000 من ال Db ف هنقص 1000 بقوا 4000 ف هروح Update ب ال 4000 وانا معايا ال 5000 اقارن بالي موجود هلاقي ان هي ب 5000 فعلا ف ه Update ب 4000 عادي بدون مشاكل لكن في الشباك التاني هلاقي مشكلة ف مش update لاني هقارن هلاقي الي معايا ب 5000 والي ف ال Db ب 4000 اصلا 
فهل ده ال Default action الي بيحصل لا للاسف ف هنجرب ده ازاي باناا هنعمل 2 object من Class Context ومعني ده انهم مالهمش علاقة ببعض ها يعني اكن ده جهاز وده جهاز او ده شباك وده شباك 

![[Pasted image 20260305073437.png]]

هنلاقي ان هنا في مشكلة لان ده مش ال default action انه بي Check الاول علي الي موجود والقديم 
فهنلاقي انه نقص هنا 2000 بس مش 3000 
 طب اولا ليه ال Default action بتاع ال EF اصلا انه بيعمل كدا لان الخاصية الي عايز تعملها عايز تحتفظ بالقيمة القديمة والجديدة ف الموضوع علي مستوي ال memory و performance مكلف انت متخيل يعني ايه كل object هعمل منه نسختين نسخة فيها ال data القديمة ونسخة فيها ال data الجديدة ف الموضوع مكلف ف ال EF قال يجماعة انا هعمل عبيط ماليش دعوة طب لو انت مش عايزو يعمل عبيط عايزو يراقب ال data ف نقدر نعمل ده نعمله ازاي طيب ف عشان بردو الموضوع مابيقاش مكلف اوي مش هقولو راقب ال data كلها بتاعك ال object انا مشكلتي في ال Salary فهقولو راقب ال Salary بس عشان اوفر memory و performance  فبدل مايحتفظ بنسخة بكل ال data لا انا هقولو يحتفظ بنسخة بال data الي هقولو عليها فقط
 هقولو علي ال Property بتاعت ال Salary هقول Concurrency Mode راقبلي ال Salary ينجم 
 ف لما اجي اكتب الكود ده واطبقة في الحالة التانية او الشباك التاني هيكتشف ان في مشكلة ف هيرميلك exception 
 
المشكلة دي اسمها: Lost Update Problem
وبيتحل عن طريق:  Optimistic Concurrency Control
## السيناريو

عندنا جهازين (أو شباكين)،  
كل جهاز عنده `DbContext` مستقل.  
كل واحد فيهم بيشتغل في Memory لوحده.
الـ `DbContext` بيعمل First-Level Cache للبيانات اللي اتحملت.
لكن ⚠️  
الـ Cache ده **محلي فقط** داخل نفس الـ Context.  
مش Shared بين الأجهزة.
## سيناريو الكرسي 42
1. الشباك 1 يعمل Query → الكرسي 42 فاضي
2. الشباك 2 يعمل Query → الكرسي 42 فاضي
3. الشباك 1 يحجز → الكرسي بقى محجوز
4. الشباك 2 لسه شايفه فاضي في الـ Memory
5. الشباك 2 يعمل Update → يحصل تضارب

الـ Default behavior في  **Entity Framework Core**
لا يعمل Concurrency Check تلقائيًا.
هو فعلاً "بيعمل عبيط" زي ما قلت 😄  
لأن الاحتفاظ بنسخة قديمة من كل Property مكلف جدًا في الذاكرة.
# الحل الصحيح: Optimistic Concurrence
الفكرة:
بدل ما نعمل Update كده:

`UPDATE Accounts`  
`SET Balance = 3000`  
`WHERE Id = 1`
نعملها كده:

`UPDATE Accounts`  
`SET Balance = 3000`  
`WHERE Id = 1 AND Balance = 5000`

أفضل حل احترافي في MVC / API
في الكلاس:

`public class Account`  
`{`  
    `public int Id { get; set; }`  
    `public decimal Balance { get; set; }`  
  
    `[Timestamp]`  
    `public byte[] RowVersion { get; set; }`  
`}`

أو Fluent API:
`modelBuilder.Entity<Account>()`  
    `.Property(a => a.RowVersion)`  
    `.IsRowVersion();`

# ماذا يحدث الآن؟

`EF هيولد SQL كالتالي:`

`UPDATE Accounts`  
`SET Balance = 3000`  
`WHERE Id = 1 AND RowVersion = @originalVersion`

لو حد عدل قبلك → `RowVersion` اتغير  
→ ال UPDATE يأثر على 0 صف  
→ ال EF يرمي:  `DbUpdateConcurrencyException`
# هل الحالة دي ممكن تحصل فعلاً؟
✅ نعم جدًا
وافضل حل الي احنا عملناه ده 

![[ChatGPT Image Mar 5, 2026, 08_06_35 AM.png]]

_______________
______
[[EF2]]
