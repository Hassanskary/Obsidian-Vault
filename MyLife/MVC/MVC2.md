اولا عارفين ان ماينفعش اكتب اي كود C# كدا غير اما يكون جوا Class لازم لان ال C# Fully OOP 
فهل معني كدا ان الكود الي انا بكتبة في ال View بيحصل معاه auto generate for Class   فقالك ايوا ده الي بيحصل فعلا وعشان كمان يبقي ليهم نفس ال Behavior هنعمل Parent يروثوا كلهم عشان كلهم يبقي يعتبر شبة بعض ف هيبقي في base class لكل ال Views الي انت هتعملها Creation ف كل ال Views الي انت هتعملها هن create a ليها Class و كلهم هيرثوا من ال Base Class الي هو هيبقي ___Razor Page___
فهي طبعا فيها حاجة مهمة هي بتورثهالي وهي ال @Model ال Property 
طب اصلا هل هي محددة ال type بتعاها في ال Class Base لا اكيد ف اكيد عملاها Generic ف انت at least عندك حاجة Generic يبقي ال class كله هيبقي Generic 
فكدا هيبقي Razor Page of T 
![[Pasted image 20260320065540.png]]
لما اجي اورث من base وانا Child ف هيبقي عندي Two سيناريو وهما اني مش عارف لما اورث نوعي هيبقي ايه ف هبقي Generic بردو او اني عارف ف هحدد ده في ال compile time 
ف تعالي نتخيل السيناريو السوأ الا وهو اني مش عارف احدد النوع بتاع ال modal ف انا وارث من T ف انا بردو هبقي T 
![[Pasted image 20260320070057.png]]
ف اولا كدا مين الي بي Create object from this Class اكيد مش انا وانت صح 
هو لما اجي اعمل run واقول للaction رجعلي ال view المعين فهي تروح م Create ليا ال Object 
ف اكيد بقا وانا ب  create ال Object اقرر بقا النوع اية بقا دلوقتي فانت بت Create object لازم تحدد بقا النوع دلوقتي ينجم 
![[Pasted image 20260320071320.png]]
مينفعش طبعا تبقي كاتب كدا 
ف تخيل معايا ان Microsoft وهي بتنشأ Object من ال View مش عارفة نوع ال Model ايه فبتالي مش هتعرف ت Create object 
فعشان تحل الموضوع ده عملت ايه قالت لما تيجي تورث لو انت محددتش النوع انا هحددلك ولما جات تحدد قالت هورث من Razor Page of dynamic 
فكدا ال child مابقاش Generic لانه بقا Dynamic ف by default لو انت محددتش انا هورثك من ال Razor Page تبقي dynamic 
![[Pasted image 20260321074246.png]]
فف الحالة دي بنقول اننا عملنا View ال public Property model الي فيها نوعها dynamic يعني تشيل اي حاجة ف ال View دي بيبقي اسمها lossly type view 
![[Pasted image 20260321074627.png]]
حتي بص ياض 
![[Pasted image 20260321074702.png]]
بس ده طبعا مش افضل حاجة لان انت عارف مشاكل ال Dynamic ف الافضل تشتغل Strongly Typed 
يعني وانا بورث اقولو انا عايز ال type يبقي ايه فانت لما تكتب في HTML Page @modal + Type هو بقا بدل ال dynamic هيخليه بال Type الي انت كتبتة بعد ال modal 
وده بيكتب مرة واحدة فقط علي مستوي ال View ها 

![[Pasted image 20260321075308.png]]
وهنا بقا مابقتش lossly لا بقيت Strongly 
حتي بص الي حصل 
![[Pasted image 20260321075502.png]]

دي انواع الطرق الي اقدر ا connect بيها مع database في ال C# 

![[Pasted image 20260321080010.png]]

لما تدوس علي اسم البروجيكت بتاعك هتلاقية مكتوب ال version بتاعت ال project كام 
لما تلاقي في ال package ان في حاجة انت عملتها عليها علامة تعجب كدا انها ignore كدا انها package زيادة مالهاش لازمة يعني هي مش support في المشروع بتاعك 
الشركات برا في ال model class مش بيعملوها في folder add classes or models or Db اي حاجة منهم 
بيحطوها برا تبقي في بروجيكت جديد DLL عشان بيبقوا كتير جدا ف بيبقي عبارة عن class library وبيعملوله بقا add reference ويبقي مربوط بقا ببروجيكت 
لما احط علي property question mark يبقي كدا هو بي allow null 
لازم ال class يبقي فيه id عشان لو ماحطلهوش id ال migration هيزعل منك ومش هيعمل  
خلي بالك ان  اول ما تكتب object in class ال compiler هينشالك من خلاله foriegn key باسم ال class + Id 
يعني مثلا في class employee عندي object من Department ف اول مايشوفه يروح نشألك Department Id ك property فانت بقا تروح تقول هضيف انا ال id  بايدي تروح مسمية Dept Id مثلا فكدا اكن هيتنشا 2 
ولكن اصلا بردو هيعمل ال key علي الي هو انشا الي هو الي كتبة `DepartmentId` 
طب انا عايز اخلي الي انا كتبتة هو الي ال Foreign Key اكتب بقا ال Attribute دي 

![[Pasted image 20260329073616.png]]
وممكن طبعا انا التزم بالاسم الي هو بيعمل علي اساسة ال Foreign Key بس برضو حتي لو التزمت اكتب ال Attribute 
الافضل اني اعمل لاي class Dbset عشان اقدر اعمله access واوصل لل data الي فيه بلاش تعتمد علي العلاقات او ال Fluent API اعمله `Dbset` و الاسم الي هتسمية في ال context لل Class هو ده الي هيبقي اسم ال Table يعتبر وهتتعامل معاه بلاسم ده 
طب دلوقتي ال classes الي عملتها و حطتطلها properties وعملت العلاقات مابينهم وعملتلهم `Dbset` في ال context المفروض بقا هيتحطوا في ال Db طب هيحصل ده ازاي 
لو انت مثلا دلوقتي عايز تفتح ال Db او سؤال هتسأله انت حاططها اصلا اولا علي انهو DMS 
زي Oracale or SQL Or MySql انهو واحد ينجم طب يعم هفتح بتاع ال SQL يبقي بعدها طيب ال SQL ده هيبقي فيه اكثر من Server اصلا يبقي لازم ابقي عارف اسم ال Server طب بعدها لازم ابقي عارف ايه نوع ال Authentication  في ال Server ده لان ممكن يكون فيه اكثر من user عادي 
يبقي كدا لحد دلوقتي Three steps عشان اقدر اوصل لل DB الي عايزها عشان اعمل عليها Connect مثلا 
بعد بقا ما تعمل Connect علي ال 3 دول هيلاقي بقا كذا Db فانت بقا عايز انهو واحدو طبعا هتوصل بلاسم بتاعها زي كدا 
![[Pasted image 20260329090556.png]]

DMS => Server Name = > Authentication & type of user = > Db Name 

فلازم بقا الخطواط دي اعرفها للبروجيكت بتاعي انه يروح فين عشان ينشألي ال Db الي كتبت ال Classes بتاعته وعملتلها `Dbset` في ال Context وكل حاجة 
ف الحاجات دي بقا بنبعتها فين في البروجيكت او نكتبها في اي __Connection String__ 
ف microsoft عاملانا ايه بقا يسهل علينا اننا نفتح ال Db في ال VS نفسه ونشوف ال Tables و ال Data وكل حاجة اكننا فاتحين بالظبط SQL Server وهذه ال Tools اسمها _Server Explorer_ 
بس ده بي يستعرض Db بعينها هي واحدة تعمل عليها connect وهو بقا يستعرضهالك 
اوصل لل tool دي ازاي 
View = > Server Explorer 
لما ادوس عليه هلاقي كدا 
![[Pasted image 20260329091759.png]]
دول Dbs قدام كنت connect بيهم زمان قبل كدا ومابقتش ب Operations عليهم 
طب عايز اعمل Connect جديد يعم بت click يمين علي ال Data Connections هتلاقي 
![[Pasted image 20260329091956.png]]
فبعدها هتدوس ايه اكيد add connection 
هيفتحلك الصفحة دي 
![[Pasted image 20260329092325.png]]

هيغير بس في دول 
![[Pasted image 20260329092342.png]]

و فوق هكتب ال server name انه dot 
	ال connection string دي بقا هتحطها فين في ال parent `Dbcontxt` عنده context options builder هيخزن فيه ال connection string طب باخذ ال builder ده فين قالك في مكانين اولا في ال Constructor من خلال method اسمها on configure فانا اعلمها override ليها عشان اقدر اكتب فيها ال connection string 
	هي في طريقة افضل طبعا انا عارفها ف سيبها نسيب ده كدا الافضل اصلا استخدم طريقة ال service provider 
دي الطريقة القديمة او الي مش مفضلة في كتابة ال connection string عشان يعرف ال project بتاعتك هو هيconnect علي انهو Db اصلا 

![[Pasted image 20260330134027.png]]


دي معناه انه لما يجي تحذف ال department ه delete الموظف 
![[Pasted image 20260330134806.png]]
فده مش بنسمح بيه زي بردو ما طالب له درجات فرضناه ف فهو له درجات عندنا او GPA ف هنمسحها بردو 
فده مش logic كويس الافضل لما امسح حاجة الحاجة الي مرتبطة بيها تفضل موجوده عادي 
ف الافضل اني اخليها بقا تبقي No Action 
و الافضل كمان اني اعمل ايه اصلا اني اعمل property تكون bool for is deleted ويبقي ال default بتاعها ب false ف لما امسحه تبقي ب True ويبقي موجود عندي عادي في ال Db 
 في ال Db الكبيرة كمان بلاقي ان ال entities موصلين ببعض اكنهم عملوا cycle كدا ف ال PK الي هيتمسح هيروح ماسح ال FK الي في Entity اخر وهكذا فانت ده خلت في Cycle يا نجم انا مش عارف اعمل Migration كدا 
 ف الافضل اسيبها كدا 
 ![[Pasted image 20260330135735.png]]

اول ما تعمل كدا في ال update  database تلاقي كدا 
Applying migration '20260330114244_init'.
Done.
اسجد سجدة شكر بقا ينجم 
__________
ماينفعش اسمي two migration same name 
Scafoldding this mean Code have Auto Generate 
ال default in MVC اننا بنفعل ال Lazy loading 








Framework => بيئة عمل 
![[Pasted image 20260321093316.png]]


الطريقة الصح لوضع ال attribute Foreign Key في ال Class 

![[Pasted image 20260322070226.png]]

## معناها DepartmentId مربوط بـ Department

![[Pasted image 20260908152535.png]]

ال User بيبعت Request عشان عايز page معنية مثلا ف بعتها لمين لل Server ف  ال Server بقا فعليا بيبعت ال Request ده لحجة اسمها Routing فهو بيشوف مين من ال Actions الي موجودة في ال Controllers  المسئول عن التعامل مع ال Request الي وصل ده وجوا ال controller الي هوصله فيه مجموعة من ال Actions وبعد ما اوصل لل actions ده لو في data مثلا عايز اجيبها من ال DB ف هروح fetch او select ال data دي من ال DB ف هترجعلي data فده كدا Model يعني ال DB رجعتلي Model وهيرجع مرة تانية لل Controller ولنفس ال Action وبقا في ال Action الي جوا ال Controller ال Model الي فيه ال data فهرجعها ل View وبعدين بقا ال View ده هيرجع بقا لل User عشان يشوفه وهيكون مثلا عايز يشوف تفاصيل Product 
وممكن بردو يكون ال request الي عايزو ال User يبقي عبارة عن انه عايز Form ل page فقط مش عايز خالص data ترجعله زي مثلا Form Register ف هنا انا هملي Data مش عايز Data من ال DB ففي الحالة دي مش هروح لل Data Base ال Action بتاع ال Controller هيروح علطول ي Select ال View المناسبة ويبعتها لل User  

![[Pasted image 20260908160207.png]]

ف في بعض ال Requests بروح ليها ل Data base وفي لا علي حسب ال Request 
______
الفرق بين ال Project & Solution ان ال Solution ممكن يبقي جواه اكثر من Project 
وممكن اسمي ال 2 نفس الاسم عادي 
