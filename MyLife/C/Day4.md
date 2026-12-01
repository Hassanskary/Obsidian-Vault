لو عايز اخد input string في ال C و اطبع ال String ده وكدا اعمل ايه 
`char name [20];`
    `scanf("%s",&name);`
    `printf("%s\n",name);`
هنا اكني بتعامل مع string عادي جدا 
- عندي مشكلة الان عايزين نناقشها وهي اني لو عندي مجموعة Students وكل واحد فيهم ليه Id و Name و Age ف ايه الحل الي اعمله عشان اخزن ال data دي افضل حل هتقلهولي وهو اني اعمل array ب Ids واخر لل Names واخر لل Ages ماشي هبقي معاك بس مشكلة الطريقة دي ايه ان ال data متنطورة او متبعترة او منتشرة في ال Memory لكل طالب ال data بتاعت كل طالب مش متجمعة كدا في مكان واحد اقدر اوصل لاي data لاي طالب علطول كدا في ال memory بسهوله مع ان ال data دي related ل Student واحد لكن بتاعمل معاهم في ال memory او حتي غير ال Memory بشكل منفصل 

فاني اجمع data بتاعت Student واحد هقعد الف علي كذا array عشان اقدر اوصل لل data بتاعتة ف ده مش حل best طبعا 
ف انا عايز وبحلك اني الاقي variable اقدر فيه اخزن فيه كل ال data ال related بال student الواحد في ال variable ده في مكان واحد 
فانا عايز نوع من ال variable يبقي جواه variables اخري زي ما انا عايز وده الي اسمه __Struct__ فهي بت Create نوع جديد من ال variable 
لما اكتب كدا `int x ` ده معناه اني بعمل Variable X من النوع ال datatype _integer_  فانا بستخدم اي datatype هو built in عشان اقدر اعمل منه Variable  لكن بقا انا مش ال Keyword Struct هعمل ايه ه Create نوع جديد من ال datatype عشان اقدر اعمل منه variable عشان اقدر ف الاخر اعمل حاجة زي كدا 
`Student s ; `

`struct Student {`

`};`

كدا انا هنا ب define ال Struct ولكن لسه ماحطتلهوش وصف الصفات بقا الي هدهاله فقط هنا في ال C هتبقي فقط هي مجموعة من ال Variables وهي صفات زي طول عرض سن كدا لكن مافيش اي افعال او Actions هنا في ال C 
فمما يتكون هذا ال student ف اهو ينجم  
`struct Student {`
 `int ID,Age;`
 `char Name[20];`
`};`
ففي مشكلة لما يكون ال datatype User defined انت الي عامله بايدك يعني ف بيقولك ان مش الطبيعي انك تكتب كدا علطول في ال main 
    Student S;
مش صح لازم تكتب قبلها keyword _struct_ قبل student فدي مش حاجة حلو هو كل مرة اما اجي عايز اعرف variable جديد من ال student هكتب كلمة struct قبل student ف ايه الحل دي حاجة سخيفة جدا 
مقدرش اعمل ده ب Define ها غلط طب اعمله بايه 
ف الحل هنا ب Keyword اسمها _typedef_ 
`typedef struct Student Student;`
عشان دي بتقبل Space علي غير ال Define حافظ مش فاهم او مايشوف space هيعتبرها بعدها ع طول هي ال Value 
ف دي شبة ال define ولكن هي بقا لل datatypes 
- ال __Typedef__ تستخدم فقط مع ال Datatypes ها  
ازاي بقا اعمل Initlization  لل variables او ال Data الي في  S الي نوعة Student ده ازاي ؟ في كذا طريقة اولهم اعمل كدا 
    `Student S = {10 , 23 , "Hassan"};`
بس لازم احط ال Data بالترتيب ها 
طب لو عايز احط لبعض ال data مش كلها اعملها Initilzation اعمل كدا 
    `Student S = {.Age=23 ,.Name = "Hassan"};`
وال Id هنا ما اخدش قيمة Garbage خلي بالك لا هو اخد قيمة Default ب 0 
وال String بياخد قيمة Default ايه طيب ب Space 
ف ال dot operator فايدتها اني بقدر اعمل access لل members الي داخل اي Struct ازاي مثلا 
    `S.Name ="Hassan Khaled";`

وعادي اني اقدر اعمل array من ال struct الي اسمه Student عادي جدا 
    `Student Stu[10];`
ممكن اخلي struct جوا Struct عادي يعني اعمل Struct اخر واستخدمة في Struct اخر عادي جدا هذا يجوز 
`struct Date {`
 `int Day ,Month ,Year;`
`};`

`struct Student {`
 `int ID,Age;`
 `char Name[20];`
 `Date Birthday;`
`};`

واما استخدمة في ال main هعمل كدا فقط باختصار 
   `S.Birthday.Day =20;` 

_________________
### Function => Block of Code (Reusability)
ما اقدرش اولا انشأ fun بداخل another fun يعني كل fun ال Body بتاعها منفصل عن الاخري  
- How to create New Function 
datatype + Fun(Name) ( input parameter if Exist  ) {  //  open care braces 
     // body or Implementation
  }  //  close care braces 

#### lifecycle for Execution for Fun 
اتفقنا زمان ان اي app عشان يحصله run لازم يتعمله load في ال Memory  فلما يتعمله load بيتحط ال Instruction بتاعتة في مكان في ال memory وال data بتاعتة بردو بتتحط في مكان اخر 
ال data بقا بتاعت ال app بتتحط فين 
1. Stack =>  Structure 
 فيها لما اعمل call ل fun فب يحصلها load في ال stack بال variables وكل حاجة جواها وبعدها لما تخلص يحصلها pop ولو حصلها load تاني او call يحصلها load تاني من اول وجديد اكنها مكنتش موجودة قبل كدا بال Variables الي فيها ومالهمش علاقة بالي كانوا قبل كدا وحصلهم pop هم نسخ جديدة من ال fun 
 ومنطقي جدا ال main ماتقدرش ت access اي variable في اي fun بعملها call في ال main ولا قبل ال calling ولا بعد لان هما بيتولدوا في ال memory لحظة ال call وينتهوا بمجرد تنفيذ ال fun 
 وبردو العكس ما اقدرش داخل اي fun برا ال main اوصل ل variables خاصة بال main عشان كدا بقا كل members خاصة باي fun او variables يسموا __Locals Variables__ فهم Variables تتعرف جوا ال fun ومش مسموح لاي fun تانية انها تتعامل او ت access ال variables دي 
2. Heap 
3. Data Section in C 

لما اكون عايز ابعت data معينة ل fun هي ت process علي ال data دي لازم الاول ال fun تكون هي سامحة بده وتكون بتاخذ input parameters وتستقبلهم في Variables عشان نقدر ت process علي ال data الي ببعتلها دي 
![[Pasted image 20251107142456.png]]
ال X , Y هنا هما input parameters ويعاملوا معاملة ال local variables عشان هما بردو خاصين بال Fun ADD بس 
الي بيبقي قبل اسم ال Fun اسمه Return type بتاع ال Fun وهو بيبقي عبارة عن Void لو مش بيرجع حاجة او datatype اخري بقا زي مانت عارف ينجم بقا 
ال Return Keyword بتعمل ايه بت Terminate ال Execution بتاع ال fun يعني لو كاتب حاجة تحت ال return فهو unreachable code مش متشاف اصلا وال return بترجع value واحدة بس لا يجوز انها ترجع اكثر من variables 
- يبقي ال Keyword Void معناها ان ال Fun دي مش بترجع اي return type او اي data عامة وال Void مش datatype 
- ال main نوعها integer وبت return 0 لمين لل OS 
- ممكن في ال void fun اكتب Return بس اني بطلع من ال fun مش اكثر واكنها بردو مش بترجع حاجة 

ازاي ال fun تستقبل array ك input parameter 
![[Pasted image 20251107165232.png]]
كدا وبديها ال array في ال main بالطريقة دي 
    `Test2(arr);`
لو بعت Struct وغيرت فيه هل هيتاثر تحت لا بردو لانه Value Type 
طب دلوقتي اهو ببعت array هل لو غيرت في اي Index في ال array هيتاثر تحت طبعا اه طب اشمعنا يعني 

- عندنا نوع من ال variable اسمه __Global Variable__ وهذا بيتعرف خارج اي fun واكيد منهم ال main 
- ![[Pasted image 20251107165810.png]]
ال number الي مش داخل اي fun ده فهو _Global Variable_ 
ميزتة انه بيتشاف علي كل ال functions فهل بالعقل كدا مكان تعريف ال number ده في ال stack هو متشاف دايما ووقت ما اعوزة بلاقية ال stack بنشوف الي في ال top وانت وحظك مين في ال top بتاع ال Stack وهو موجود في حاجة اسمها __Data Section__ وهو بيبقي موجود فيه حاجتين بس الي هما Global وال Static Variables وهي جزء من ال Memory في ال Ram لل app ده 
لو كتبت داخل اي fun بقا عملت Variable بنفس اسم ال Global ال Compiler هيفترض ان الي مكتوب هو local Variable عادي داخل fun انا عاملة ويتاعمل معاه عادي داخل ال fun 
ولكن هيبقي في مشكلة انك مش هتقدر توصل لل variable ال Global الي واخد نفس الاسم وده في ال C فقط ها 

### يعني إيه **Data Section** (أو أحيانًا بنسميها **Data Segment**)؟

هو **جزء من الذاكرة (Memory)** بيستخدمه البرنامج أثناء التشغيل علشان **يخزن فيه البيانات الثابتة أو المُهيّأة مسبقًا (Initialized Data)**.  
وده واحد من الأقسام الأساسية اللي بتتكون منها ذاكرة أي برنامج لما بيتشغّل. 

### ليه معمول أصلاً القسم ده؟

لـ **تنظيم الذاكرة** و **تحسين الأداء**، والسبب كالتالي:

1. 🔹 **الفصل بين أنواع البيانات المختلفة**  
    عشان نظام التشغيل يعرف يتعامل مع كل نوع صح (الكود، البيانات الثابتة، المتغيرة...).
    
2. 🔹 **سهولة إدارة البيانات الثابتة**  
    لأن البيانات دي بتتخصص مرة واحدة بس أثناء تشغيل البرنامج وتفضل موجودة طول عمره.
    
3. 🔹 **تحسين الأداء**  
    نظام التشغيل يقدر يحط القسم ده في مكان في الذاكرة مناسب للقراءة/الكتابة بسرعة.

____________________________________________________

[[C/Day5]]

