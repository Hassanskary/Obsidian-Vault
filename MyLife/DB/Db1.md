اولا كدا ايه الفرق بين ال Data و ال information 
ال data هي عبارة عن مجوعة البيانات الي احنا بنتعامل معاها زي ايه 
اسماء عنواين و تواريخ ميلاد الحاجات دي ك value مالهاش معني في حد ذاتها 
يعني مثلا انا قولت لحد شارع خير الله ده عنوان بس ما عبرش بنسبالي ك value باي معملومة صح يعني لما اقولك كدا بس هل فهمت حاجة استفدت حاجة لا اكيد  
بردو زي اما اقولك سيد عبدالسلام محمد هل بردو عبر عن اي معلومة مفيدة بنسبالك ؟ 
يبقي ال data هي ايه بردو 
![[Pasted image 20261001095854.png]]

> ال **Raw facts** — حقائق أو قيم خام تم جمعها، قبل ما نعمل عليها processing أو analysis. 

والـ Data ممكن تكون: Numbers و Textو Dates وBoolean values و Images وAudio
### مثال بسيط جدًا
تخيل عندك:
```
Hassan
24
Assiut
3.32
2025
```
دي كلها **Data**.  لكن لو بصينا على: 24 لوحدها إحنا مش عارفين:  > 24 إيه؟ 
هل:
Age = 24
ولا:  ``Number of Students = 24 ``  إذن القيمة `24` في حد ذاتها **Data**، لكن محتاجة **Context** عشان نفهم معناها. 
ف ال data في حد ذاتها لا تمثل اي معني وال قيمة بنسبالي فهي مجرد بيان بس ف امتي بقا يبقي ده ليه قيمة لما يحصل عليها processing عشان اطلع منها بمعلومة مفيدة ركز ها 
data -> is lowest level of knowledge and information is the second level 
ف مثلا من خلال ال data الي هي تاريخ ميلادك اقدر اطرحها من تاريخ اليوم عشان اعرف السن بتاعك كام كدا وصلت اهو لمعلومة ال age بتاعك من خلال ال processing بتاعت عملية الطرح دي 
يبقي ال data في حد ذاتها بردو هي not significant ولكن ال Information is significant by itself 
significant = > هام او مهمة او ذو مخزي او فايدة 
طب بحصل ازاي علي ال data عن طريق اني بلاحظ حاجة وابدأ اسجلها ي اما ابدأ اسجل انا شوية بيانات 
observation = > ملاحظة 
recording = > تسجيل 
obtain data  = > الحصول علي البيانات 
يبقي بعمل recording او observation عشان احصل علي ال data 
ولكن بقا بعمل analysis او processing عشان احصل بقا علي information 
processing => معالجة او يعالج 
بحصل علي ال information بعد - Processing او  Organizing او  Analyzing او Combining
بحيث تصبح **meaningful and useful**. ذات معني او مفيدة 
> **Information = Data + Context/Meaning**

> **The average GPA of the students is 3.106**
  فإحنا أخذنا Data موجودة في الـ Database وعملنا عليها **processing** للحصول على معلومة مفيدة.
![[Pasted image 20261001102158.png]]

context => سياق 
وال information انا بستخرجها من data ها 
زمان كنت بتعامل مع ال data ازاي او بحتفظ بيها ازاي في file word مثلا في note bad في Excel وكنت ممكن عادي اعمل برنامج C or C++ عشان يقدر ي process علي ال data دي 
ف ال file based system كان مكون من جزئين اني ب keep track فيه علي data بتاعتي وبسجل فيه ال data بتاعت ال app , ال app الناحية الثانية ي access ال file ده بيقرا او يكتب فيه ال data 
# يعني إيه File System؟

ببساطة، **File System** هو أسلوب تخزين البيانات في ملفات على الـ Storage. او ال hard disk 
![[Pasted image 20261006140210.png]]

مثلًا عندك شركة صغيرة، وبدل Database، ممكن يكون عندك:

```
Company/
│
├── Employees.txt
├── Customers.txt
├── Products.txt
├── Orders.txt
└── Payments.txt
```

وممكن `Employees.txt` يكون:

```
1,Hassan,Backend Developer,10000
2,Ahmed,Frontend Developer,9000
3,Mohamed,Accountant,8000
```

دي طريقة عادية جدًا لتخزين البيانات.
طب فين المشاكل تعالي نشوف
اولا انت ب keep track علي مثلا Excel sheet اولا كدا لو ال data بس كبيرة حبتين ال Excel sheet نفسه اصلا مش بيفتح ف اكيد ال performance في ذمة الله وصعوبة ال sharing بين اكثر من user ممكن حد ال data تشتغل عنده عادي واخر يحصل فيها مشكلة 
طب ايه تاني ال doublication for data او ال Data Redundancy 
مثلاً عندنا:

```
Customers.txt
1,Hassan,Assiut,01000000000
```
وعندنا: ``` Orders.txt
```
1001,Hassan,Assiut,01000000000,Laptop
```
```
وعندنا 
Payments.txt
```
5001,Hassan,Assiut,01000000000,50000
لاحظ إن:
Hassan
Assiut
01000000000

اتكرر أكثر من مرة أي وجود نفس البيانات أكثر من مرة بدون حاجة حقيقية. فده الي اسمه __Data Redundancy__
فثلا لو حسن ده ليه رقم تليفون وعايز يغيره الفكرة كدا هغير في كل فايل الرقم التليفون فهل هذا منطقي وده اسمه   Data Inconsistency يعني نفس الـ entity عندها قيم مختلفة في أماكن مختلفة.
وممكن اصلا كمان update في مكان وانسي اعدل في File اخر شوف بقا ده ممكن يسبب مشكلة عامله ازاي 
ونفس الكلام عايز insert ل data جديدة ف لازم اضيفها اكثر من مرة مع اختلاف فقط في column ولا اكثر في اكثر من file انت شايف العبث 
وده اصلا بقا بيبقي بسبب ان في isolation for data يعني مش مربوطين ببعض كل واحد او كل department عنده data او نسخة منفصلة وفيها تكرار لل data 
في نقطة اخري بقا وهي 
ال __Dependency__ لو انا دلوقتي مسجل ال data في Excel sheet يبقي ال data دي معتمدة علي ال app ده فقط الي هو ال Excel sheet انه يفتحها ماقدرش افتح ال data دي او show بدون هذا ال app وبردو لو عامل app related بهذه ال data بيقرا ويكتب في ال data دي الي في ال excel sheet لو حصل اي تغير في ال data هضطر اني لازم اغير في الapp عشان يواكب التغير الي حصل والعكس 
مشكلة اخري ايه ؟ 
ال _incompatible for format_  غير متوافق يعني انا مثلا شغال علي نسخة ل excel sheet 2007 وانت شغال علي نسخة 2010 ف هيحصل مشاكل لما افتح ال data هنا وهنا وممكن اصلا كمان يختلف ال app اصلا انت بتستخدم app اخر ف هتلاقي صعوبة في عرض الdata او التعامل معاها اصلا لو انت بتستخدم app اخر غير الي اتعملت بيه مثلا ف عملية ال sharing مش هتبقي موجودة نتيجة اننا شغالين علي file format مختلفة 
 Data Inconsistency =>   عدم اتساق البيانات
 مشكلة اخري  __Difficult Data Access__
  > عايز كل العملاء اللي اشتروا أكتر من 50,000 جنيه خلال آخر 6 شهور.
  > لو البيانات موزعة في:

```
Customers.txt
Orders.txt
Payments.txt
```

أنت محتاج تعمل برنامج يقرأ الملفات، ويربط البيانات ببعض، ويعمل filtering وaggregation.
لكن Database تقدر تعمل:
```
SELECT ...
FROM ...
JOIN ...
WHERE ...
GROUP BY ...
```
وده أحد الأسباب الرئيسية لقوة قواعد البيانات.
ومشكلة اخري ايضا وهي __Integrity Problems__
> **الحفاظ على صحة واتساق البيانات.** مش موجود ليه طيب 

عملت مثلا operation علي
StudentId = 10
وهو اصلا مش موجود هل مسموح نعمل:  Enrollment يعني تسجيل لطالب ده في file بتاع ال Course مثلا اكيد لا لكن ده مدام شغال علي files هيتعمل عادي للاسف وممكن ملاحظش المشكلة دي لكن في Database نقدر نستخدم **Constraints** تمنع أخطاء كثيرة من النوع ده 
وطبعا مافيش Security بربع جنية اخرك تعمل permissions علي مستوي ال OS فقط 
permissions => اذونات او اذن للشخص ده انه له access 
طب ايه بقا الحل لكل ده ظهر بقا مفهوم ايه ال  __DBMS__
## Database Management System
> **Software that allows us to create, store, manage, retrieve, update, and protect data in databases.**
  يعني بدل ما application بتاعك يتعامل مباشرة مع ملفات عشوائية: فلا يتعامل معDBMS وهو حاجة وسيطة كدا في النص تسهل عليك التعامل مع ال database بقا  

#EX 
┌─────────────────────────┐
│     ASP.NET Core        │
│      Application        │
└───────────┬─────────────┘
            │
            ▼
┌─────────────────────────┐
│       EF Core           │
│     ORM / Data Access   │
└───────────┬─────────────┘
            │
            ▼
┌─────────────────────────┐
│      SQL Server         │
│         DBMS            │
└───────────┬─────────────┘
            │
            ▼
┌─────────────────────────┐
│       Database          │
│                         │
│ Users                   │
│ Tamams                  │
│ Vehicles                │
│ Compounds               │
└─────────────────────────┘
ف هنا ال  SQL Server هي هو **DBMS / Database Management System** ولكن ال ### Database هي هي قاعدة البيانات نفسها وبيبقي جواها table بقا ف مهم جدا ال  Database ≠ DBMS ال Database = البيانات DarMisr Database بداخلها بقا table زي user و  Vehicles وهكذا اما بقا  DBMS = البرنامج الذي يدير هذه البيانات شبة بقا SQL Server و ```PostgreSQL وهكذا بردو 
        DBMS
   ┌─────────────┐
   │   Manager   │
   └──────┬──────┘
          │
          ▼
      DATABASE
   ┌─────────────┐
   │    Data     │
   └─────────────┘```
### Database البيانات نفسها.

### DBMS البرنامج الذي يدير البيانات.

### SQL اللغة التي نستخدمها للتعامل مع الـ Relational Database.
___________
طب يعني ايه بقا database اصلا 
ال Database هي ببساطة بردو مجموعة من البيانات بس هتتنظم بشكل معين واهم مايميز البيانات دي انها Related data في علاقات بين ال data مع بعض هنقدر نربط ال data ببعض يعني ف انت اكيد خدت بالك اننا حلينا بعض المشاكل ب relationship دي 
### DB => is an organized collection of data, stored and managed so it can be easily accessed, updated, and retrieved efficiently , A collection of related data
هي مكان منظم لتخزين ال data عشان يبقي سهل تديرها و السرش و ال update واسترجاعها بكفاءة 
why DB ?
- Organize data => البيانات مرتبة في جداول واعمدة 
- Easy access => - تقدر تبحث عن أي معلومة بسرعة باستخدام استعلام (query) بدل ما تدور يدويًا.
- Quick updates => - لو البيانات اتغيرت، تعدلها في مكان واحد بدل ما تعدل نسخ متعددة.
- Security & control => - تقدر تحدد مين يقدر يشوف أو يعدل البيانات.
- Avoid duplication => البيانات تبقي ف مكان واحد فقط وتتربط بالجداول الاخري الي ليها علاقة بيها
ف اكيد بردو ان كل المشاكل الي اتناقشناها فوق موجودة في ال file system مابقتش موجود بوجود ال database system وده level اعلي شوية الي هو ال _database system_ ليه علي مستوي ال database احنا بناقش البيانات نفسها وازاي ننظمها ونوصل لبيانات معينة وازاي نربط ال data ببعض وكل الكلام الحلو ده 
لكن بقا علي مستوي ال database system دايما بيبقي في حاجتين 
![[Pasted image 20261006152525.png]]

في database , و app بي handle ال database دي طب ايه الي فرق بينه وبين ال file system يعني 
مبردو نفس الي كان موجود في file , و app بيتعامل مع ال data دي زي ماقولنا لما نعمل app ب C مثلا 
الي فرق اولا علي مستوي ال data الي موجودة في ال file دي انا هقدر related ال data دي ببعض 
وده علي مستوي ال file بتاع ال database هقدر اقول ان entity الفلاني له علاقة بال entity العلاني 
زمان كان عندنا ال app هو الي بيتعامل مع ال data و ب access file and read & write عن طريق ال app ده دلوقتي لما نيجي نتكلم علي ال software ف بنكلم علي نوعين من ال software 
ال __app Program__ الي هو احنا ك end users في الاخر بنتعامل معاه عشان ن access data دي ونشتغل عليها 
ال __DBMS__ وهو زي ماقولنا فوق هو software موجود ك layer مابين ال app program وال database ف افتكر دايما ما دام في حاجة واقفة ك Layer or interface مابين حاجتين يبقي تعرف من ده حاجتين ان ال 2 دول عايزين يكلموا بعض ومش فاهمين بعض وانك تقدر تغير في اي واحد فيهم من غير ماتغير في التاني خالص شوفت حلت مشكلة كانت موجودة في ال file system اتناقشنا فيها فوق 
وطبعا بناءا علي الكلام الحلو ده ان كدا اي transaction رايح او جي بين ال app وال database لازم يعدي الاول علي ال DBMS 
فمثال عايز اقرأ حاجة من ال database ف ال app هيبعت Request لل DBMS وهو بقا الي يروح لل database عشان ينفذلك ال request ده ويرجعلك بيه فده فايدته اني اصلا ممكن اغير ال app خالص اعمل فيه الي عايزو و ال database بتاعتي مش هتتاثر خالص والعكس صحيح اني اقدر اغير في ال Structure بتاعت ال DB من غير ما يتاثر ال app خالص فزي ماموجود حاليا اني اقدر اعمل desktop or mobile app or web كذا interface اهو وال database واحدة لانهم مش بي access ال database او ال files دي بشكل مباشر لا بيعملوا ده عن طريق ال DBMS 

![[Pasted image 20261006155945.png]]

ايه ال functions او الخدمات الي هيقدمهالي ال DBMS ان كل مايخص التعامل ع ال database بكل الطرق هتم من خلاله زي ايه 
- defining or create DB 
- Constructing DB #EX  create tables and relationship between for those tables 
- Manipulating DB  Manipulating => معالجة او صيانة #EX  add or remove or edit or retrieve 
- data independence 
ان حصل Isolation بين ال app وال database في اي تغير هنا او هنا مش هياثر علي التاني 
- data Security & integrity سلامة البيانات الي داخلة 
اني هبقي ضامن ان ال data دي فعلا موجودة واربطها ب حاجة اخري عادي وتكون اصلا هذه ال data غلط ففرصة اني ادخل data غلط كان كبير جدا دولقتي اقدر اعمل restrictions او validations بده اني امنع حاجة زي دي تحصل  وبقا مافيش ايضا ان اي حد يقدر ي access ال data دي او انه يقدر يعمل عليها عمليات كل واحد ليه authorization او صالحيات معينة في التحكم في الdata وكان ده مش موجود بمجرد انك وصلت لل data زمان تقدر تعمل فيها الي انت عايزو 
في نقطة اخري بقا مهمة تم حلها وهي ان بقا في Concurrency 
زمان كان بيبقي معاك فايل واحد وفي process واحدة بس هي الي بتشتغل عليه وبالتالي ماكنش مسموح لاكثر من User أنه يشتغل علي نفس ال data في نفس الوقت 
لكن الان ينفع عن طريق ال DBMS تقدر تعمل ده بسهوله واكثر من app كمان مختلفين يشتغلوا علي نفس ال DB في نفس الوقت هل ده في ما معناه ان ال OS بقا يسمح ان اكثر من Process يعني تقدر تشتغل في نفس الوقت علي ال CPU اكيد لا بس ال DBMS هو الي بيقوم بده هو الي بيتعامل مع ال Resource ده 
وميزة اخري بقت موجودة هي ال Backup or recovery ان لو حصل مثلا ان ال data راحت ممكن يبقي فيه Backup ليها في مكان اخر ف ال DBMS هيقدر يعملي ده بشكل automatic مثلا كل يوم يحتفظ بنسخة اخيرة لل DB في الساعة المعينة عشان لو حصل اي مشكلة ارجع لاخر نسخة مثلا من ال Data دي 
ونقطة مهمة اخري وهي ال Data Dictionary or Meta Data 
Data about data or Description for data 
فهي بنسبة لل DBMS هي الطريقة الي هيستخدمها ال DBMS عشان يوصف ال data بتاعتة واكيد هتختلف من DBMS واخر وهذه هي السر الاعظم لاي DBMS موجود لان هي الي بتحدد بشكل كبير جدا مدي كفاءة ومميزات ال DBMS ده ف بيفرق في التنظيم لل data بطريقة معينة عشان يبقي في سرعة في الوصول اليها ف بيختلف ده بقا من DBMS لاخر
كل مانت قدرت توصف ال data بشكل افضل طول مانت قدرت تتعامل بكل الطرق مع ال data دي بشكل افضل خلي بالك البيانات دي في الاخر بتبقي عبارة عن 0s or 1s علي ال hard disk فشطارة بقا كل DBMS مختلف انه هي represent ال Data دي ازاي علي ال hard disk وهو هيوصف لنفسه ازاي الطريقة الي مثل بيها ال data دي عشان يقدر يوصلها فكل ما قدر بقا انه ي represent data and describe date بشكل افضل اكيد ال performance هتبقي افضل وده الي بيفرق بين DBMS واخر ودي بردو اكتر حاجة بتفرق في ال quality بين ال DBMSs 
ودي ال Cycle الي بتحصل 
![[Pasted image 20261006180858.png]]

ال meta data هي Description لل DB عشان اقدر اوصلها في ال hard disk فمثلا بقول ال table employee بيبدأ من ال section الفلاني للعلاني علي ال hard disk ف اكني عامل منفيستو عشان اقدر اوصل لاي data بطريقة معينة ف اي معملومة بتحصل اي table بيضاف اي record اي column اي حاجة بتحصل لازم يبقي ليها record اكيد في meta data يوصف ال data دي متخزنة ازاي وال representation  بتاعها ازاي علي ال hard disk عشان اقدر اوصلها فمهم تبقي موجودة طبعا 

| Feature               | File System       | Database / DBMS |
| --------------------- | ----------------- | --------------- |
| Data Storage          | ✅                 | ✅               |
| Querying              | محدود             | قوي             |
| Relationships         | صعبة              | مدعومة          |
| Data Integrity        | محدودة            | Constraints     |
| Security              | محدودة            | متقدمة          |
| Concurrent Access     | أصعب              | مدعوم           |
| Transactions          | محدودة            | ✅               |
| Backup/Recovery       | تحتاج حلول إضافية | مدعومة          |
| Large structured data | صعب مع النمو      | مناسب           |
| Complex Queries       | صعبة              | SQL             |
لو سألتك في Interview:

> **Why do we use a DBMS instead of storing data directly in files?**

ممكن تقول:

> **A DBMS provides efficient data storage and retrieval, maintains data integrity and security, supports concurrent access and transactions, and reduces problems such as data redundancy and inconsistency.**

> نستخدم الـ DBMS لأنه بيوفر طريقة منظمة وفعالة لتخزين واسترجاع البيانات، ويحافظ على الـ integrity والـ security، ويدعم الـ concurrent access والـ transactions، ويقلل مشاكل الـ redundancy والـ inconsistency.

_________
Database Properties خصائص 
ميزة اي database انها بتوصف نفسها self describing طب ازاي عن طريق ال meta data الي معاها ف سبحان الله ف ال data اصلا من غير ال meta data ولا ليها اي لازمة ف محدش هيقدر يتعامل مع ال data دي الا بوجود ال meta data طيب 
advanced database 
- قل جدا ال Redundancy شايف بقول قل يعني ممكن عادي في ال database يبقي موجود 
- صحة البيانات او سلامتها الي بتدخل ف دي قلت جدا ف بردو لازم انت اصلا تبقي عامل validation لل data دي فانت لو مش عامل اكيد هيحصل ايه ان ممكن data غلط تخش عادي 
disadvantages database 
- اولا محتاجين خبرة للتعامل معاها و Use which is Expensive وطريقتك لل Query بتختلف جدا وبتفرق في ال Performance ف مش بس انت محتاج تتعلم انك ت Query وخلاص انت محتاج تتعلم ازاي تكتب Query باحسن طريقة ممكنة ويبقي عندك خبرة في ال DB 
- DBMS itself is Expensive 
- 
![[Pasted image 20261006192103.png]]
يعني انا مثلا عملت ال Database ب SQL وقولت لا عايز اغير واستخدم ال DBMS بتاع Oracle هل الموضوع سهل اوي كدا لا مستحيل ليه عشان ال Meta data مختلفة وبردو اني اعمل مثلا Migration مش سهل خالص 
فهل كدا مانقدرش ن Migrate مثلا لا نقدر بس بطريقة مثلا اني احول ال Data ل XML او JSON ف دي طرق غير مباشرة لل Migrate اني ادمج ها 
_________
## Database Architecture 
يوجد three levels من ال Architecture 
ايه هما External and Conceptual and Internal 
اولا كدا ال External هو بيمثل ال Interface الي شايفة ال user قدامة الي هو __what the user sees__
يبقي ال user بيبقي بيتعامل مع ال app الي بدوره هو بيتعامل مع ال DB و ال User بيبقي شايف فقط ال UI 
بتاع ال app طب انا ك User في ال case دي اقدر detect شكل ال Structure بتاع ال DB معموله ازاي ؟ 
طبعا لا ودي ميزة اني بيديني انا ك developer اقدر اغير في الDB زي مانا عايز بدون ما ال End user يحس باي تغير خالص 
النوع التاني بقا هو ال 
	Conceptual => logical Model 
ازاي احنا ك developer بن represent ال DB بنشوف ده 
ف ال Level ده بن Design ال DB ونشوف بقا الشكل بتاعها عامل ازاي والعلاقات ازاي وكل حاجة والمفروض مكونة من كام جدول فف ال level ده بناخد ال Requirement ومن خلالها بقا نعمل design ل DB 
ال Level الاخير 
وده هو ال Internal او ال Physical ف هي بقا الي بتعرفك ازاي ال data دي هتتخزن في ال hard disk 
وده الي بيهتموا بيه مين ال DBMS 


- mapping => تحويل 
بيحصل بقا عملية mapping بين ال levels المختلفة دي بمعني انت دلوقتي developer بت design app فهتكتبة ب C# مثلا لازم بعدها تتواصل مع ال DBMS عشان ينفذلك الي انت عايزو في الDB  فهلاقي من ناحية انا بكتب C# and treat with OOP و Classes و كدا ومن ناحية اخري هلاقي اني بتعامل مع SQL فيها Tables وكدا فلازم في ال case دي يحصل عملية mapping من الشكل الي بتعامل بيه انا ك Developer والشكل الي بيتعامل معاه الDBMS وبيتعامل معاه طب مين الي مسئول عن عملية ال mapping دي انا ك Developer الي هكتب عملية ال Mapping دي ففي ال C# مثلا كنا ك Developer بنعمل ده باستخدام ال EF 
وانت علطول بتعمل ال mapping سواء Request or response رايح جي بتعملها يعني ليه لا انت بتكتب كود OOP يعتبر بتبقي عايز data هي الناحية التانية عبارة عن ايه Tables وال data الي هتجيلك هتبقي جاية علي هيئة ايه Tables بردو ف انت عايز تتعامل معاها بطريقة اخري فلازم ال Mapping يحصل رايح جي 
يبقي زي ماقولنا انا ك app ليا طريقة بكلم بيها ف عشان ابعت لل DBMS محتاج اني اعمل mapping 
وهكذا لما يرد عليا مين ال DBMS عشان طريقتي لعرض ال data مختلفة طب انا دلوقتي ك app بعت لل DBMS جبلي data من الجدول الفلاني ف ال DBMS هياخد الطلب ده يبعتة لمين لل database الي فيها الجدول الي هو فعليا بقا فين في ال hard disk واتفقنا عشان ال DBMS يعرف هيجيب ال data منين من ال hard disk لازم يعدي علي meta data الاول صح اذا ال DBMS نفسه هياخد منك الطلب الي بتقول فيه روح هاتلي الحاجة الفلانية من الجدول الفلاني وهيترجم ده لطلب لل OS ليه لان ده software عايز ي access hard disk فلازم يعدي علي  OS ف ال OS هياخد منك الطلب ي DBMS علي شكل جدول بس مش هيروح لل OS يقوله روح جبلي ال data الفلانية من الجدول الفلاني لا اكيد هيقوله روح جبلي ال data الفلانية من ال sector الفلاني او ال section من ال hard disk اذا في عملية بردو mapping حصلت هنا من ال logical level to physical level من ال DBMS لل OS عشان يكلم ال physical الي هو ال hard disk والعكس بردو ال OS هيرد عليك ب Data عبارة عن 0s and 1s لازم انا احولها لايه شكل tables or rows 

![[Pasted image 20261008150522.png]]

ف الي خدنا بالنا منه ان بيحصل عمليتين mapping بين ال 3 levels من ال app حتي ال hard disk 
فلو رايح جي ف بيحصل 4 mapping 

في حاجة بقا اسمها ايه Distributed System  وهما مربوطين ببعض over network or internet وهما sharing كذا حاجة مع بعض فممكن تكون الحاجة الي share مابينهم تكون DB هي موجودة علي Server وكل الاجزة بت Access ال DB الي موجودة علي ال Server الفلاني 
Debate => مناظرة او مناقشة او حوار او جدال 
عندنا layer for data دي انا بتعامل معاه ك developer عشان اسجل فيها ال data يعني 

![[Pasted image 20261009144444.png]]

وفي layer اخري خاصة بقا بال business logic بتاع ال app زي ماينفعش الموظف مثلا يبقي مرتبة اكثر من 1000 تلاف ماينفعش تبقي موظف غير اما تكون جايب جيد علي الاقل وهكذا بقا 
ف كل ده تحت ال Layer business logic 
وال layer الاخيرة هي ال interface الي بيشوفه ال User بقا قدامه وبيبقي بقا اسمه View or presentation كدا وده دايما بيبقي ال Client الي بيتعامل معاه ال End User في الاخر وال tow layer الاخري دول بيبقوا هما ال server or backend ومش دايما layer ال business يبقي في ال Server ممكن عادي يبقي في ال Client علي حسب بقا business case الي شغال عليها يعني لو field مثلا Required يبقي اكيد الي هيvalidate عليه ال Client لو مثلا check علي الايميل ده موجود فعلا عشان ي Login ولا لا اكيد هروح في ال case دي لمين لل server وهكذا علي حسب ال Case 
وممكن كمان احط ال business في Server ولحدو و ال data في Server ولوحدو 
ده More Secure بس اكثرهم Cost 
ال Developer هو الي بيكتب ال app تمام ولكن الي بي Access DB هو ال DBMS ها 
المفروض المراحل الي نعدي عليا بعد ما نقعد مع ال Client وعرفت هو عايز يعمل ايه وال Requirement بتاعتة ايه ف تحلل ده بطريقة Logic يفهما ال Developer يعني تصيغ كلامة ب حاجة تتنفذ فعليا بعدها تبدأ تشوف بقا الDatabase المناسبة لل Requirements دي او ال system ده وتبدأ بعدها ت Design ال DB المناسبة والعلاقات ايه بينهم وكل ده وبعدها بقا بتحدد ال Permissions المناسبة لكل type من ال Users الي هو ال authorize كل واحد يبقي يقدر يعمل ايه في الموقع او ال System ده 
عندنا اكثر من Model علي مستوي ال Logic نقدر بيه نمثل ال data بتاعتنا في بقا 
**Database models** هي طرق مختلفة لتنظيم وتمثيل البيانات والعلاقات بينها.

- Relational DB 
زي 
	- Microsoft SQL Server
	- Oracle Database
	- MySQL
	- PostgreSQL
	في Database theory مرتبطة بفكرة تمثيل البيانات في **relations**، والتي تظهر عمليًا في الـ Relational Database كـ **tables**. 
	 Relationships => is an association among several entities 
#EX  Employee Hassan _works on_ the Department => work is Relationship between two entities


- Network 
```
A ───── B
│ ╲   ╱ │
│  ╲ ╱  │
C ───── D
```

يعني الـ entities ممكن يكون بينها **multiple relationships**.

مثال:```
Student
   │
   ├──── Course A
   │
   ├──── Course B
   │
   └──── Course C


- Hierarchical
البيانات بتكون منظمة في شكل **Tree**. وده مثال عليه في ال File System 
- Object-Oriented Database
- No SQL DB or No 
وكل طريقة ليها استخدام وليها عيوب ومميزات ومافيش اكيد طريقة افضل من التانية بردو وكل طريقة ليها Case بردو وساعات هتلاقي ان في نفس ال app محتاح تعمل ال 2 مع بعض 

دي مدرسة مختلفة عن الـ Relational Model.

NoSQL غالبًا تُستخدم مع data models غير relational، خصوصًا لما يكون عندنا:

- Huge scale
- Flexible schema
- Distributed systems
- High-throughput workloads
- Unstructured / semi-structured data
لكن مهم جدًا:
> **NoSQL لا تعني "لا تستخدم SQL" حرفيًا في كل السياقات.**
  المصطلح تاريخيًا مرتبط بـ: **Not Only SQL**
____________
_______
[[DB2]]


