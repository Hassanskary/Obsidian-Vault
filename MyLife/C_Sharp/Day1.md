#note 
-  في حاجة اسمها Large Scale دي ان ال server بيستقبل Requests كتير لان المشروع كبير جدا وهو قابل لل Scalability التوسيع يعني ف يقدر يكبر عن كدا اكثر كمان 
##### C# ايه هي ? 
- is a programming language developed by Microsoft هي لفة برمجة من ميكروسوفت 
- - مبنية على فكرة **OOP (Object-Oriented Programming)** يعني كل حاجة فيها بتتمحور حوالين الـ _كائنات (Objects)_.  , everything revolves around **objects**.  
- بتشتغل على بيئة اسمها **.NET**، ودي framework بتوفرلك أدوات جاهزة للتعامل مع files, network databases, web applications, and more 
- C# is powerful because it is: قوية ليه ؟ 
1. **High-level language** (قريبة من الإنسان أكتر من لغة الآلة).
2. **Strongly typed** (لازم تحدد نوع البيانات).
3. **Multi-purpose** (تقدر تعمل بيها Web apps, Desktop apps, Mobile apps, Games بالـ Unity, وحتى Cloud apps).
_______
زمان كنت لما اجي اكتب كود مثلا باللغة ال C كنت بيبقي معايا file .c بكتب في الكود وعايز اطلعة او اخليه يبقي executable file by machine code or language وكنت بعدي علي مرحلتين ايه هما ؟ 
مرحلة الاولي هي ال __Compilation__ , __Link__ وال exe الي طالع الي بيبقي ب Machine code ده بيبقي بي Target Environment معينة او OS معين فمثلا عايز اطلع exe يشتغل علي Win يبقي لازم استخدم compiler يبقي بيشتغل علي win وهكذا يعني من الاخر كان ال exe يشتغل علي نوع واحد من ال OS 
- ففي عيب دلوقتي ان ال APP الي بيطلع في الاخر الي هو executable file ده بي Target حاجة واحدة بس او بيئة واحدة بس يشتغل عليها ونوع app واحد بس سواء web او mobile كدا بقا 
فكان لو عايز اشغل ال app بتاعي في الاخر علي كل ال OS لازم كنت اخد ال source code بتاعي واعمله compile علي ال Linux و علي Mac و علي Win عشان يقدر يشتغل علي ال 3 
- فمعني كدا ان مع اختلاف ال Target environment كنت بضطر اني اعمل compile كل مرة لل app بتاعي 
________
###### Now in C# 
C# -> Compiler -> _Intermediate language_ 
ال IL دي مش لغة C# ولا هي Machine language فكدا مش هقدر طبعا اعملها Run عند ال Client 

![[WhatsApp Image 2025-09-29 at 18.02.27_74e65162.jpg]]
- كدا ال Developer هيCompile ال app مرة واحدة خلي بالك فوفرنا كتير جدا لحد الان 
دلوقتي بقا هنروح عند ال _Client_  فهو عل حسب ال OS الي عند بي Install ال software الي هيعمل لل IL يخليها Native ف انت مثلا Win هت Install ال app او ال software ده مرة واحدة بس عندك يعم عشان تقدر ت run اي حاجة مكتوبة بال IL 
_IL_  -->>  Software(CLR -> From .NET Framework )  -->>  _Native Code_  
ال _Native code_ الي بيطلع بيختلف علي حسب ال OS الي هيشتغل عليه 
- عملية التحويل او ال convert من IL ل Native code بتحل امتي في ال _Run time_ فكل مرة هشغل البرنامج هيحصل _Translation_ من اول وجديد من IL ل Native اo اول ما ادوس علي زرار ال Run هيحصل التحويل ده في ال Run time 
- ف ده طبعا هيفرق في سرعة ال App يعني كدا بال C# بقت ابطئ من ال C او ال C++ ليه لان ال C ال exe بتاعه هو Native علطول لكن عكس ال C# 
- الفايدة لحد الان ان ال Developer بقا بيعمل compile لل app مرة واحدة ويسيبة بقا لل client يحمل بقا هو ال software الي ف النص ده علي حسب ال OS بتاعه نوعة ايه 
- ال software الي ف النص ده لبتوع java اسمه JVM من حاجة بردو اسمها JDK 
- لكن بقا لل C# ايه ال software هو ال CLR الي هو جزء من ال _.NET Frame work_ ف الان بقت هي Cross Platform App يعني App تكتبة مرة واحدة وتطلع exe واحد وتقدر تشغلة علي اي OS وبقت Open Source يعني مش closed 
- خل بالك في بعض الاحيان اقدر اطلع من ال C# كود Native علطول مش كل حاجة IL يعني ففي الحالة دي مش هحتاج framework في النص ف بعمل ده لو عايز ال app يبقي اسرع او اطبق الي عايزاه apple في انها تشترط ان لو عايز تعمل app Mobile IOS لازم يبقي Native 
![[WhatsApp Image 2025-09-29 at 18.38.43_9b0c7b4d.jpg]]
___________
CLR -> هي جزء من -> .NET framework -> هي جزء من حاجة اكبر -> .NET Platform 
#### .NET Platform Contain -> VS .NET this-> Ide develop all app for .NET & .NET Enterprise servers & .NET framework & .NET building block services & OS 
اهم حاجة بقا في ال components بتاعت ال .NET Platform هي ال .NET framework عايزين بقا نعرف هي مكونة من ايه 
##### .NET framework 
![[Pasted image 20250930195956.png]]

اهم حاجة من تحت اولا هي ال _CLR_ هو ال software الي هيبقي مسئول مسئولية كاملة عن ال app من اول ما ي Run لحد ما يموت يعني اي حاجة بتحصل لازم تعدي علي ال CLR وواحدة من المهام المهمة انه بيحول ال IL ل native code في ال Runtime  
- ممكن عادي زي ما ال compiler بيقدر يحول من C# الي IL ممكن يحصل العكس عادي ف الفايدة ده هستفاد منها بايه __اني لو كتبت باللغة اخري بتتحول بردو IL فقدر امسك ال IL ده واحوله ل C# فكدا مابقتش معتمد علي لغة واحدة بداخل ال .NET لا بالعكس بعتمد علي اكثر من لغة زي ايه VB & F# & J# __& java  ال J# شبة ال java 
- الي موجود حاليا هو F# وال C# بس 
- الميزة العائدة بردو في هذا ان ممكن يبقي انا انت شغالين علي نفس البروجيكت وكل واحد فينا بيكتب لغة غير التاني 
##### Types of Projects can Write and Output is الي طلع بيبقي ايه 
1. Web 
2. Library ( DLL ) -> Dynamic linking library 
يقدر اي حد في اي بروجيكت واي لغة يستخدم ال features الي فيها عنده ف البروجيكت بتاعة 
3. Console -> exe
4. Window form -> exe (GUI)
5. Mobile 

- ميزة اخري علي مستوي ال memory كان زمان لو كتبت ب C مثلا ف كان ال library الي بستخدمها في الكود كان بيحصلها merge في الكود بتاعي الاساسي عن طريق ال linking الي كان بعد عملية ال compiler لكن الان وانا بكتب C sharp مابقاش بيحصل كدا ليه بقا لاني ال library كلها بقت في ال software الي هو .NET الي انا حملتة وانا عايز اعمل run لل app وال output بتاع ال app بتاعك بيطلع exe من غير كود ال library دي يبقي الفايدة ان لو كاتب اكثر من app مستخدمين كذا library مشتركة فهي علي مستوي ال memory هتبقي موجودة مرة واحدة بس ليه لانها موجودة في ال .NET بس وبيحصل merge لل library دي في كود ال exe يشوف هو محتاج ايه وياخدة من ال .NET في ال Runtime من CLR 
فكدا ال Library بيحصلها link مع الكود بتاعك امتي في ال runtime 
فكدا قللت حجم ال exe الي طالع لو حصل update لل DLL هيبقي مرة واحدة بس في ال .NET مش هيأثر علي اي Exe وفرت memory كتير لو كذا app بيستخدم نفس ال libraries هتبقي موجودة مرة واحدة بس الان في ال memory 
#### Framework Base Classes in .NET (BCL) => دي عبارة عن ايه 
مجموعة من ال classes الجاهزة موجدة علي شكل DLLS واي Developer تحت .Net يقدر يستخدم ال classes دي وهي عبارة عن _Libraries Standard_  
- ببساطة هي **المكتبة الأساسية** اللي بتيجي مع الـ .NET Framework أو .NET Core.
    
- يعني لما تكتب كود C#، معظم الحاجات اللي بتستخدمها يوميًا (الـ `string`, `int`, التعامل مع الملفات، الـ collections زي `List`, `Dictionary`, إلخ) كلها جاية من **BCL**. 
- - **BCL**: الأساسيات فقط (Core classes اللي كل مشروع محتاجها). 
- **FCL (Framework Class Library):** أوسع من BCL، وبيشمل كل المكتبات الجاهزة في .NET (زي ASP.NET, WPF, ADO.NET…). 
يبقي ال .NET هو سوفت وير بتحملة مرة واحدة بداخلة CLR واحد بداخلة ايضا Libraries واحدة الي داخل BCL يعني كل دول موجودين مرة واحدة بس في ال _Memory_ وبقا ال DLL مادام نفس ال Version بيحصلة load مرة واحدة بس في ال Memory 

- **CLS = Common Language Specification**.
    
- هو جزء من **.NET** معمول علشان يحدد **قواعد مشتركة** بين كل لغات .NET (زي C#, VB.NET, F#, إلخ).
    
- الهدف منه إن أي كود تكتبه بلغة من لغات .NET يقدر يتفهم ويتعامل معاه أي لغة تانية من نفس البيئة.
- تخيل إنك كتبت مكتبة (Library) بلغة **C#**، وواحد تاني هيستخدمها بلغة **VB.NET**.
    
- علشان ده يحصل بسهولة لازم الكود يلتزم بقواعد الـ **CLS**. يعني استخدم datatypes مشتركة بين كل اللغات يعني ال byte ماتنفعش مثلا بردو access modefiers  استخدم ال 3 الرئيسين بس الي موجودين في كله كدا بقا 
_____________
, semi-colons ( ; ) define the end of statements. C# identifiers are case-sensitive.  
يعني بتفرق بين الحرف اذا كان Capital او small يعني لو كتبت متغير كدا X غير x 
- C# has the same use of braces, { and } , control statements like if , else and switch , and looping constructs like for , and while .  
- C# also has a foreach statement for any collection type.  
synthesizes -> يجمع 
### Component CLR 
![[Pasted image 20251004022011.png]]

عندك اولا __Class loader__ ده هيبقي مسئول عن load ال class من ال hard disk لل memory امتي ؟ لما ابدأ استخدمة ودي ميزة خلي بالك يوفر معاك memory  يعني مثلا لما اعمل object من ال class ده 
- **JIT (Just in time) Compiler** => convert MSIL or IL to native code or 0 & 1 
- **Garbage Collector** => Manage memory 
يعني هو الي بقا مسئول عن ال Memory management فهو بي keep track علي ال memory الي بتعملها allocation عشان اول ما يلاحظ انك مابقتش تستخدم ال memory دي فهو هي detect ده ف هيعملها deallocation او free 
زي اما مثلا يبقي عندي object في ال heap بيشاور عليه reference ف اول ما ال ref ده يبقي مش بشاور علي ال object ده ف مين ف ال garbage collector هي detect unreachable data دي وينضفها بقا او يعملها free من ال heap 

__Code Manger__ => 
في ال C# في طريقتين لكتابة الكود واحدة اسمها manage code و unmanaged code 
ال _managed code_ هو كود هيبقي المسئول عن ال execution بتاعة هو ال CLR يعني هيديله الميزات بتاعت JIT وال GC وكل ده بقا 
- ال _unmanaged code_ ال CLR هيقولك انا ماليش دعوة بالكود ده بس هو بردو بيحصله manage ولكن بقا عن طريق ال OS وايضا هنا بيتحول ل Native علطول 
- ال C# فيها pointer لكن بنسبة 99 ف الميه مش هنحتاجها لكن بقا لو استخدت ال  pointer يبقي انا كدا بكتب ب unmanaged code وانا هبقي المسئول بجزء الي عملتلة allocation بال pointer انا الي اعمله deallocation طب ليه ال 1 ف الميه دي موجودة عشان هيبقي عندي المقدرة ب حاجة اسمها COM Marshaler من component ال CLR ايضا اني #integrate code C++ With C  ف هو بيخلني استخدم library في ال C++ داخل كود ال C# واحتمال ال library دي يكون فيها pointer ف عشان كدا لازم يبقي في ال 1 ف الميه دي 
- في ايضا بقا ال __Debug engine__ ده هيسهل علينا ال debug 
- في ايضا بقا ال __Security engine__  ده هيعملي ايضا security وانا في ال runtime 
__Type Checker__ => C# Strongly Typed Language 
يعني في ال compile time & runtime لازم نبقي متاكدين ان ال value الي بتتحط لل variable من نفس ال datatype ف الحاجة الزيادة ان بقا في runtime ب check علي ال data الي داخلة في ال variable سليمة ولا لا لان ممكن اعمل exeplicit casting فهو هيشوف هل ينفع ال data دي تتحول لل datatype دي في ال runtime ولا لا 
__Exception Manager__ => Handle Exception in runtime 
بدل ما كان ال app بيحصله crash 
__Base Class Library Support__ => CTS
مش مهم ال datatype عندك في لغتك اسمه ايه المهم عندي انا اسمه ايه دانا اصلا ممكن اكتب C# و CLR name عادي الي هي IL يعني مثال طيب 
#EX 
`int x =5 ;// C# name
`int32 x = 5 ; // CLR name`
`long = int64 ;`
`
- ال CLR هو حلقة الوصل بين ال APP وال OS يعني اي حاجة رايحة من ال app لل OS أو العكس لازم تعدي علي CLR 
Versions VS => 2002 -> 2003 -> 2005 -> 2008 -> 2010-> 2012 -> 2015-> 2019 -> 2022 

Versions .NET Framework in General   => 1.0 -> 1.1 -> 2.0 ->3.0 -> 3.5 -> 4.0 -> 4.5 -> 4.6 -> 4.7 -> 4.8 
الرقم الي علي اليمين لما يتغير كدا ال change مش كبير لكن لو الرقم الي علي الشمال هو الي اتغير يبقي كدا ال change كبير 
خلي بالك في فرف بين ال versions بتاعت ال .NET وال C# 
ظهر من اول 4.5 => .NET Core بالتوازي كدا وظهرت منه ايضا Versions من اشهرها 2.0 -> 3.0 -> 3.1 
وكان الهدف من ال core اننا نوصل ل Cross platform app ف وقوفوا اصدارات لل .NET frame work وايضا ال core وقالك هنعمل خلطبية بينهم كدا وهيبقي اسمهم .NET بس 
ف بقا في Version لل .NET بس وهي 
.NET 5 to -> .NET 9 
وكان في بقا updates علي ال C# اخرهم C# 13 
خلي بالك بقا يصحبي في VS 
console app 
![[Pasted image 20251005000137.png]]
اول واحد ده .NET بس الي هو خليك بين ال core وال framework الي هو احدث حاجة 
طب التاني ده الي اكلمنا عليه اول حاجة الي هو 
ال Solution الي في VS هو مكان اقدر احط فيه اكثر من Project 
يعني هو Container لاكثر من project 

ف دايما اشتغل يبني بلال LTS الي هي علي الاقل هتبقي مدعومة لمدة 3 سنين الي هي _long term support_
### 1. **Out of Support**
يعني:
> النسخة دي **انتهى دعمها الرسمي من مايكروسوفت**.
بالتالي
- مش بيصدر لها تحديثات أمان (Security Updates).
- ولا إصلاحات للأخطاء (Bug Fixes).
- ولا تحسينات في الأداء.  
    🧱 يعني استخدامها في المشاريع الجديدة خطر لأنها غير مؤمنة.


مثال:

> .NET 6 و .NET 7 مكتوب عليهم **Out of support** لأن فترة دعمهم انتهت.
### 2. **LTS (Long Term Support)**
يعني:

> النسخة دي عندها **دعم طويل المدى** — عادةً لمدة 3 سنوات من تاريخ إصدارها.

✅ تحصل على:
- تحديثات أمان منتظمة.
- إصلاحات للأخطاء.
- استقرار عالي (مناسب للمشاريع الكبيرة والإنتاجية).
مثال:

> .NET 8.0 (LTS) → مدعومة حتى **نوفمبر 2026 تقريبًا**.

---
###  3. **STS (Standard Term Support)**

وتسمى أحيانًا **Standard Support** أو **Current**.

يعني:

> دعم قصير المدى (حوالي 18 شهر فقط).

🕐 بتُستخدم لو عايز أحدث المزايا بسرعة، لكن لازم تكون مستعد تحدث إصدارك قبل ما ينتهي الدعم.

مثال:
> .NET 9.0 (STS) — دعمها هيخلص أسرع من .NET 8 LTS.

ال Solution Explorer ده الي بيبقي علي اليمين بيبقي فيه كل ال Projects بتاعتك 
اولا كدا دي ال entry point بتاعت ال app ال Main function 
 (يعني المكان اللي البرنامج بيبدأ التنفيذ منه).
`static void Main(string[] args)`
`{`
`}`  
- هنا في ال C# ماينفعش يبقي في stand alone fun لازم اي Function تكون داخل Class دي اول معلومة مهم جدا 
- ليه بقا ال main static عشان هي لو مش static ال CLR هيحتاج يعمل Object من ال class الي هي جواها عشان يعمل لل fun دي call وبيحصلها calling بشكل اتوماتيك وهي public سواء كتبت او لا وده بالنسبة لل main بس ها 
الـ **class** اللي فيها الـ **Main method** عادة بيتسمى **Program**. 
- كل fun بتبقي داخل class وكل class بيبقي داخل namespace 
- مافيش هنا في ال C# اسم program بيبعت في ال `args` يبقي كدا رقم 0 هو اول argument عادي 
- ال Console دي class جواها static method الي هي writeline() بتاخد string عشان تطبعة وهي static عشان انا بعملها calling باستخدام اسم ال class علطول 
الوحدة الاساسية بقا في ال C# هي ايه ال Class ف تقدر في ال C# ت create multiple classes 
المجموعة ال classes دي تقدر تحطهم داخل namespace 
ال Namespace هو تقسيمة logical لل classes هو بس تنظيميا لكن في ال hard disk فعليا بيبقي عندي file جواه اكثر من class الي هو اعتبرة ال namespace اصلا 
- **فهي دورها بردو الاهم اني مثلا في app كاتب 2 classes بنفس الاسم مثلا Book كتاب Book حجز وكل واحدة اصلا له  Data مختلفة وغير التاني بس ماينفعش في نفس ال namespace يبقي عندي نفس اسم ال class عشان كدا بلجأ اني احط ال class ده في namespace اخر زي اني ف نفس ال folder اعمل file اخر بنفس الاسم اخليه يبقي في folder اخر افضل** 
ف كدا كل Class هيبقي بي Related ب namespace  

###### Comment in C# 
_//_  is a single line comment. C# single line comments start with // and continue to the end of the current line. C# also supports multi-line comments. Multi-line comments start with /* and end with * / . 

الـ **Namespaces** بتستخدم لتنظيم برامج ومكتبات الـ C# بطريقة هرمية (hierarchical). 
يعني إيه؟  
يعني إن الـ **namespace** ممكن يحتوي على أنواع (types) أو **namespaces** تانية جواه.  
على سبيل المثال:  
الـ **System namespace** بيحتوي على أنواع كتير زي **Console class** اللي البرنامج استخدمها،  
وبيحتوي كمان على **namespaces** تانية زي **IO** و **Collections**.

لما تكتب **using System;** في أول الكود، ده بيسمحلك تستخدم الأنواع اللي جوا الـ **System namespace** من غير ما تكتب الاسم الكامل.  
يعني بدل ما تكتب:

`System.Console.WriteLine("Hello, World");`

تقدر تكتب بس:

`Console.WriteLine("Hello, World");`

وده بسبب وجود الـ **using directive** 

`namespace C_Day1`
`{`
    `internal class Program`
    `{`
        `static void Main(string[] args)`
        `{`
            `Console.WriteLine("Hello, World!");`
        `}`
    `}`
`}`
فكدا ال class Program ده هو related ب namespace الي اسمه C_Day1 الي هو اسم الapp اصلا 
فانا كدا لو كتبت في اي حتة في ال app كتبت `C_Day1.Program` هوصل لل class ده 
- ممكن اكتب اكثر من namespace في نفس ال file وبالتباعية اكيد هقدر اكتب اكثر من class في نفس ال namespace ونفس ال file اكيد 
- جوا نفس ال App او ال project ممكن يبقي في اكثر من class واكثر من namespace 
by default 
لما اعمل add class ف بيبقي من نفس ال namespace زي كدا اهو 
`namespace C_Day1`
`{`
    `internal class Employee`
    `{`
    `}`
 ف عادي اقدر اغير اسم ال Namespace بس كدا بداخل ال Main ال هي في namespace مختلف عن ال employee مثلا خليت ال namespace بتاع ال employee يبقي HR ف كدا لازم اكتب كدا 
 ![[Pasted image 20251005013832.png]]
 بص لما كتبت Employee بس جابلي ايرور ف الحل اعمل حاجة من ال 2 دول  
 `HR.Employee employee;`  
 او اعمل using يعني استدعاء لل namespace دي داخل ال file ده واوصله باسمه علطول 
 `using HR;`
![[Pasted image 20251005014100.png]]

ال DLL اولا مافهوش Main fun ليه لانه مش بيرن اصلا مش Executable file ولكن عادي اقدر اعمل فيه كذا classes وايضا كذا namespaces ولكن هو بس بيتعمله build وبيطلع ب IL 
- ال Namespace بقا الواحد ينفع يكون جواه classes وايضا Namespaces وال namespaces دي جواها classes اخري وجواها ايضا namespaces أخري 
- ف بوصل ل namespace اخر بداخل namespace ال parent ليه ازاي 
- `using System.IO;` 
ف ال IO ده namespace بداخل ال namespace الي هو System عشان اقدر اوصل لل classes وال Funs الي تبع ال IO 

![[WhatsApp Image 2025-10-05 at 01.53.49_a704407e.jpg]]

 في حاجة مع ال C# 7 اسمها Global Using دي بتخليني اني اصلا بيبقي اكن ال Namespace مكتوبة فوق وبستخدم ال classes الي فيها وهي فعليا مش مكتوبة زي كدا اهو 
 `namespace C_Day1`
`{`
    `internal class Program`
    `{`
        `static void Main(string[] args)`
        `{`
            `Console.WriteLine("Hello, World!");`
`}`
- ال Compiler اصلا مش معترض علي Console class مع اني مش كاتب اصلا ال Namespace بتاعتة الي هي System عاملها using فوق يعني عشان انا عاملها global في ال App 
__ال Global Using هي اني بعمل ل Namespace معينة Global في مكان واحد وبتبقي موجودة علي مستوي ال Project كله__  
خلي بالك بقا بردو ال Namespace الي انت بتعملها using في ال app بتاعك دي بقا physically لازم تبقي موجودة داخل DLL 
ف مثلا System ده by default الVS عملي ليه Integration في ال app بتاعي 

ابتداءً من **C# 14** و **.NET 10**، بقى ممكن تكتب **file-based programs**، وده بيبسط جدًا عملية إنشاء وتشغيل برامج C#.

الفكرة إنك مش لازم تعمل **project** كامل، تقدر تكتب الكود في **ملف واحد فقط** (امتداده `.cs`) وتشغله مباشرة باستخدام الأمر:

`dotnet run hello-world.cs`

وده بيشغل البرنامج اللي في الملف **hello-world.cs**. 

-  فيه **Open Source ecosystem** ضخم على **NuGet** (مخزن مكتبات C#)، بيضيف مكونات جاهزة تقدر تستخدمها في مشاريعك بسهولة.
#### Built in Datatypes in C# 

 هي الأنواع الأساسية (primitive types) اللي **الـ C# language** نفسها بتوفرها جاهزة من غير ما تحتاج تعمل تعريف أو import.  
وهي بتكون **aliases** (اختصارات) لأنواع أعمق جوا الـ **.NET Framework**.

مثلاً:

`int → System.Int32 bool → System.Boolean`

### 🔹 1. الأنواع الرقمية (Numeric Types)

#### 🔸 Integer Types (أعداد صحيحة)

|نوع البيانات|الحجم (بت)|المدى التقريبي|الـ .NET Type|
|---|---|---|---|
|byte|8-bit|0 → 255|System.Byte|
|sbyte|8-bit|-128 → 127|System.SByte|
|short|16-bit|-32,768 → 32,767|System.Int16|
|ushort|16-bit|0 → 65,535|System.UInt16|
|int|32-bit|-2,147,483,648 → 2,147,483,647|System.Int32|
|uint|32-bit|0 → 4,294,967,295|System.UInt32|
|long|64-bit|±9.22×10¹⁸|System.Int64|
|ulong|64-bit|0 → 1.84×10¹⁹|System.UInt64|

#### 🔸 Floating-Point Types (أعداد عشرية)

|نوع البيانات|الحجم|الدقة|الـ .NET Type|
|---|---|---|---|
|float|32-bit|~7 digits|System.Single|
|double|64-bit|~15-16 digits|System.Double|
|decimal|128-bit|~28-29 digits|System.Decimal|

> 💡 **ملاحظة:**

> - استخدم **float** أو **double** للعمليات العلمية.
> - استخدم **decimal** لما تحتاج دقة مالية (زي الحسابات البنكية). 
> - ال Double بيشيل ارقام اكثر خلي بالك من ال Decimal 

### 🔹 2. النوع المنطقي (Boolean Type)

| نوع البيانات | القيم الممكنة | الـ .NET Type  |
| ------------ | ------------- | -------------- |
| bool         | true / false  | System.Boolean |

### 🔹 3. الأنواع النصية (Character and String)

|نوع البيانات|المعنى|الـ .NET Type|
|---|---|---|
|char|حرف واحد فقط|System.Char|
|string|مجموعة حروف (نص كامل)|System.String|

### 🔹 4. نوع الكائن (Object Type)

| نوع البيانات | الوصف                    | الـ .NET Type |
| ------------ | ------------------------ | ------------- |
| object       | الأساس لكل الأنواع في C# | System.Object |

> أي نوع في C# بيورّث من `object`.
###  5. نوع الديناميكي (Dynamic Type)

| نوع البيانات | الوصف                                                 |
| ------------ | ----------------------------------------------------- |
| dynamic      | نوع بيتحدد أثناء التشغيل (Runtime)، مش في وقت الترجمة |

###  6. النوع الفارغ (Void Type)
- **void**: معناه إن الـ method **ما بترجعش قيمة**.
### Types for Variable is => Ref Type & Value Type
عشان اقدر Create datatype جديد في اللغة بعمله ب ثلاث طرق ايه هما 
1. Struct (Value Type)
2. Class (Ref Type)
3. Enum (Value Type)
اول قاعدة بقا وهي ان اي Local Variables لازم يحصلها assigned قبل ما استخدمها اني اطبعها بقا او استخدمها في operator كدا بقا الا هيجبلي error 
![[Pasted image 20251005074210.png]]
اهو بص عشان استخدمتها وانا مش مديها Initial value 
بس لو انا باخد ال Value ك input من ال user قبل ما استخدم ال X في operator او اطبعها ف عادي مش هيعترض ال Compiler 
زي كدا اهو 
![[Pasted image 20251005074434.png]]
- عشان مايبقاش في value للمتغير ب garbage دلوقتي او random عشان كدا بيجبروك انك لازم تدي value للمتغير قبل ما تطبعة او تستخدمة في اي حاجة 
- كل datatype وبيبقي ليها قيمة default زي مثلا ال int ب 0 و ال bool ب false وهكذا ف مثلا مش عارف اعمل ده Exiplicit لان في datatype بستخدمة ومش عارف ايه ال default value بتاعتة ف في طريقة حلوة وهي اني اعمل كدا 
#EX 
 `int x = default ; // Impilicit` 
 - وال Default مهمة جدا خلي بالك لما تتعامل مع ال generic 
 ال Compiler يقجر يتعرف علي Literal الي هي القيمة المطلقة يعني بيعرف منه نوع ال datatype 
 يعني اي بردو وضح اكتر هقولك 
 **Literal** هو **قيمة ثابتة مكتوبة مباشرة في الكود**. 
 
 `int x = 8;`
 يعني السطر ده ليه ال compiler عداه عادي وماجبش اي ايرور لانه قدر يعرف ان ال 8 دي int فقال تمام صح 
 لكن بقا لو كتبت كدا 
 ![[Pasted image 20251005075644.png]]
 ايرور يباشا علطول فهنا بقا تعالي ندردش شوية في نقطة هنا هو قدر يكتشف ان ال 8.5 دي مش رقم integer فقال ازاي ده تحطة في datatype نوعة integer ف عشان كدا جاب syntax error طب هو 8.5 دي اعتبرها ايه اعتبرها Double طب كدا في مشكلة لما يكون ال Datatype نوعة float هيجيب ايرور عشان هيقول علي ال 8.5 دي double ف الحل انك تعمل كدا انك تكتب كلمة f بعد الرقم عشان تعرفه ان ده float datatype
         `float x = 8.5f;`
طب لو decimal يعم 😲 هتكتب حرف ال m بعد الرقم زي كدا 
![[Pasted image 20251005080148.png]]
- مش معترض لاني كاتب m لو مش كاتبة هيعترض اكيد 
ف ال Compiler معتبر اي رقم عشري by default انه _double_ ويضا مافيش _impilicit conversion_  
ساعة و17 دقيقة 
##### Ways for Print Variables in Console 
1. Format Specifiers 
            `Console.WriteLine(" X is {1} \t Y is {0}", y, x);` 
دي اول طريفة باني بعمل بحجز مكان ب index 0 او 1 او 2 دول الي بعد ال string يعني المتغير الي بعد ال "" علطول ده هو ال index 0 ف هيتحط مكان {0} والي بعديه مكان {1} وهكذا بقا 
- طبعا لو كتبت مثلا {2} ومافيش متغير ثالث طبعا Exception في ال runtime 
1.             `Console.WriteLine(" X "+x +"\t y is " +y );` 
استخدم ال + يعني عادي دي معروفة ودي ماتكتبهاش ها اوعي انا قولتلك 
2. Enterpolated String => بكتب المتغير داخل ال string 
           `Console.WriteLine($" x is {x} y is {y}");` 
           ودي احسن طريفة readability فيهم واكتر طريقة اكتب بيها 
وايضا كل $ بيشيل care braces من ال Variable
How to read or take input from user ?
- `Console.ReadLine() // this Alawys take input string`
ف لازم استقبل القيمة الراجعة من ال `Readline` في datatype string طب انا يعم عايز ال user يدخلي رقم او اي datatype اخري اعمل ايه وماينفعش اعمل casting لل string لان ال representation بتاع ال string مختلف عن اي datatype ف ايه الحل  ففي بديل ليها وهي عملية ال __Parsing__  
            `int xx= int.Parse(Console.ReadLine());` 
بس في مشكلة هنا اني بعمل parsing من string ل int لو ماحطش رقم integer هيحصل مشكلة ويجيب Exception في ال Runtime 
'ass' was not in a correct format.  
-             `int l =Convert.ToInt32(s);`  
ف دي بردو بتحول من string ل integer  وممكن اكتبها بردو كدا 
            `int l =Convert.ToInt32(Console.ReadLine());` 
- وبردو نفس الكلام لو دخلت او جربت احول اي حاجة غير integer هيحصل Exception 
طب ليه بخلي اصلا اي fun داخل ال main تكون Static ولو ماكتبتهاش كدا هيجبلي ايرور لان ال main هي Static وال Static مايشوفش غير Static  
- لما البرنامج يبدأ التشغيل، **الـ CLR (Common Language Runtime)** هو اللي بينادي على الدالة `Main()`.
    
- يعني الـ CLR محتاج **يدخل للبرنامج من غير ما ينشئ object من أي class**.
    
- علشان كده لازم `Main()` تكون **static** — عشان نقدر نستدعيها **بدون ما نعمل new Program()**
- `Main()` نفسها **static**، ودي قاعدة في C#:
    
    > الدالة الـ static تقدر تستدعي فقط **دوال static تانية** مباشرة.  
    > ولو عايزة تستدعي دالة مش static → لازم تشتغل على object. 


This is Convert to all Datatypes 
## الطريقة الأولى: `Convert` class (الأسهل والأكثر استخدامًا)

دي الطريقة الرسمية والآمنة نسبيًا.

`Console.Write("Enter your age: ");
`int age = Convert.ToInt32(Console.ReadLine());`
`Console.Write("Enter your height: ");`
`double height = Convert.ToDouble(Console.ReadLine());`
`Console.Write("Are you student (true/false): ");`
`bool isStudent = Convert.ToBoolean(Console.ReadLine());`
عيبها الوحيد: لو المستخدم كتب نص بدل رقم → هتعمل **Exception**.
كل نوع بيانات تقريبا عنده دالة `Parse()` بتحول string إلى النوع ده.

`int age = int.Parse(Console.ReadLine());`
`double price = double.Parse(Console.ReadLine());`
`bool flag = bool.Parse(Console.ReadLine());`

##  الطريقة الثالثة (الأفضل والأأمن): `TryParse()`

دي الطريقة الاحترافية والأكثر أمانًا 💪  
ليه؟ لأنها **ما تعملش Exception** لو المستخدم كتب قيمة غلط،  
لكن بترجع **true/false** تقولك التحويل نجح ولا لأ. يعني بترجع Boolean 
فهي بتاخد ال متغير اوال string الي هتستقبلة من `Consol.ReadLine()` المتغير الي هتحاول تحولك في القيمة دي وتحطة فيه بس ب out بقا 
![[Pasted image 20251005233011.png]]
وممكن استخدمه علطول في if &else زي الكود الي تحت ده 
`Console.Write("Enter your age: ");
`string input = Console.ReadLine();`
`if (int.TryParse(input, out int age)) {`
`Console.WriteLine($"Your age is {age}");` 
`}`
`else {`   
`Console.WriteLine("Invalid number!");`
`}`

`double.TryParse(...)` 
`bool.TryParse(...)`
`DateTime.TryParse(...)`

**دلوقتي عشان اقدر اغير في Value فعلية لازم ابعت عنوان المتغير مش ال value او ال data بتاعتة بس ف ده بعمله ازاي ب C#** في كذا حاجة منهم ايه 
- **ref**  
#EX 
`static void Swap(ref int a, ref int b)`
`{`
    `int temp = a;`
    `a = b;`
    `b = temp;`
`}`
ومن اجل ال Readability اتعمل ايه بقا ان وانت بتستخدم ال fun تحت بردو  او بتعملها calling هتبعت جمب ال variables ال keyword ref 
    `Swap(ref a, ref b);` 
لو عندي بقا logic او سيناريو اني عايز ابعت متغير ومش لازم اعمل Initialization له ايه ال reference الي استخدمة في الحالة دي طب تعالي ناخذ سيناريو لو عايز fun ترجع 2 values اعمل ايه 
بخليها ترجع return وابعتلها variable ب ref عشان تتغير قيمتة في ال fun وتتاثر في ال main ف اكني رجعلي 2 value ف الحالة دي بقا ف انا في السيناريو ده مش لازم اعمل Initialization لل variable 
ففي keyword اخري تقدر تبعت ال variable لل fun بدون ما ال compiler يعترض عليك وهي __out__ 
#EX 
`static int Divide(int a ,int b , out int rem)`
`{`
    `rem = a % b;`
    `return a / b;`
`}`
فقدرت اهو ابعت ال variable علطول بدون ما اعمله Initialization وال compiler مايعترضش 
![[Pasted image 20251005231134.png]]
لان out اقدر ابعت فيها متغير by ref من غير ما اعمله Initialization علي عكس ال keyword _ref_ 
بس خلي بالك انا سمحتلك انك تبعت الرقم من غير ما تعمله Initialization علشان السيناريو بتاعك او ال Logic بتاعك مش عايز تعمل ده ف ال main وهتاخد ال Value بتاعتة جوا ال fun   فالبتالي ->  ال Compiler مش هيسيبك غير لما تدي value لل Variable ده داخل ال fun وجرب هتلاقي جايبلك ايرور لو ماعملتش كدا 
وممكن اعمل كدا علطول خلي بالك 
    `int result =Divide(a,b,out int rem);` 
اكنك معرف ال variable بداخل ال calling لل fun بدل ما تعرفه في سطر قبلها 

- ففي concept مهم ان لو عايز ترجع معلومتين من Fun الافضل انك تعمل ايه هتعملها return و تبعتلها ref ل variable في ال main تحطله ال value الي عايزها داخل ال fun دي ثم هتبقي معاك ال Value في ال main الي انت معرف فيها variable بعته by reference عشان ترجعلك ال Value 
- في بقا keyword أخر وهو ال _in_ هذا بردو بيبعت المتغير ل by Reference ولازم اعمله Initialization في ال main ولكن بقا ماقدرش اعمله اي assign بقيمة مختلفة غير الي هو واخدها في ال main بداخل ال fun لكن عادي ممكن استخدم ال Value بتاعت في operation لكن مقدرش اغير قيمتة داخل ال fun الي وخداه by ref 
#EX 
![[WhatsApp Image 2025-10-06 at 07.08.28_4b6324c5.jpg]]
اهو معترض عشان دي ايه _in_ 
## 📘 ما هو الـ **Discard** في C#؟

- الـ **Discard** هو **مُعرّف (Identifier)** خاص في C# يُكتب على شكل **Underscore (`_`)**.
- بيتستخدم لما **مش محتاج القيمة** اللي راجعة من عملية معينة (زي دالة، أو Deconstruction، أو Tuple، أو Pattern Matching).
- يعني ببساطة:
    > هو "مكان مؤقت" بنرمي فيه قيمة إحنا مش عايزين نستخدمها.
## أول استخدام: تجاهل القيم الراجعة من Tuple Deconstruction

### 🔹 مثال:

`(string firstName, string lastName) = ("Ahmed", "Ali");  // لو عايز تستخدم بس الاسم الأول (string name, _) = ("Ahmed", "Ali");
`Console.WriteLine(name); // Output: Ahmed`
📘 **الشرح:**

- هنا `_` معناها "فيه قيمة موجودة (Ali)، بس مش محتاجها، متخزنهاش".
    
- الـ `_` مش بتخزن القيمة فعليًا — الـ Compiler بيتجاهلها تمامًا.
انا مثلا في `int.TryParse()` هي بتاخد 2 input parameter فانا عايز بس اتشيك التحويل حصل مظبوط ولا لا مش عايز يعم اخزن القيمة في متغير معين بعد ال Out ممكن اتجاهلة بال discard ازاي طيب 
`if (int.TryParse("123", out _))`
- عشان بس انا عيز اعمل check لا اكثر 
- ممكن بردو استخدم ال concept ده في اني اصلا اتجاهل value راجعة من fun معينة 
`_ = GetUserId(); // نتجاهل القيمة الراجعة`
- هنا بنوضح للـ Compiler إننا عارفين الدالة بترجع حاجة،  
    لكن متعمدين نتجاهلها (علشان نتجنب Warnings مثل _“The result of the call is unused”_). 
ممكن في case معينة في ال Switch ايضا عايز الي هو اي case يعم فاكتب كدا 
    `case _:`
        `Console.WriteLine("Any other number");`
- يعني زي الـ `default` في الـ switch القديمة. 
- مثلا عندي tuple بيرجع اكثر من value ف انا عايز اتجاهل values معينين منه بردو هستخدم في الحالة دي ال Discard 
- **الـ `_` مش متغير حقيقي** → ما تقدرش تستخدمه لاحقًا. 
____________
