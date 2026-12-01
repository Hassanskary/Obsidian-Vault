## Implicitly Type Local Variable (VAR) 
وانا بعرف ال variable ماحطتلهوش datatype وخليت ال Compiler  بشكل Implicitly ي detect ال type بتاع ال variable ده

احنا عارفين ان ال C# هي Strongly Type Language يعني ال Compiler لازم في ال Compile time يضمن ان ال Value الي انت حاططها او Literal لل variable هي من نفس ال datatype بتاعتة ف ال Compiler عنده القدرة انه يعرف كل Literal نوعة ايه ف ال compiler يقدر ي detect ال datatype for any variable بشكل Implicit 
وده بردو بيقوم بيه ال CLR في Runtime وهو جواه Software اسمة Type Checker بيتاكد هل ال datatype من نفس النوع ايضا ولا لا 

![[Pasted image 20260115032034.png]]
فليه مثلا مش بيسمح بحاجة زي دي لانه عارف ان ال Literal الي علي النحية اليمين هو datatype double وانا معرف ال variable ع الشمال بانة Integer ف عشان كدا ال Compiler جاب ايرور 
ف هنستغل امكانيات ال Compiler ف عمل الاتي بما انه بيعرف ال datatype بتاعت ال Literal الي هو ال value بتاعت اي Variable 
- فبدل مانا explicit بايدي ال datatype بتاعت ال variable هخلي ال Compiler هو ال ي Detect نوع ال datatype من خلال ال value بتاعتة او __Literal__ بتاعة وهستخدم بدل ال Datatype Keyword اسمها __`Var`__ 
ف ال Var هي Keyword عشان تقول لل Compiler يعمي بدل مانا احددلك ال datatype بايدي روح انت Detect ده عن طريق ال initialization بتاعت ال variable او Literal او ال value بتاعة اي حاجة سميها زي مانت عايز يعم 
مافيش حاجة ف الدنيا اسمها X نوعة Var ها 
![[Pasted image 20260115033017.png]]
- ف اكيد مش هيبقي مسموح انك تكتب كدا لان ال X هي integer وهتظل integer احناStrongly Type Language ينجم 
- وممكن بردو تعمل كدا عادي هذا يجوز 
![[Pasted image 20260118040412.png]]
كدا هنا Y عبارة عن Integer بردو 

طب ايه لازمتها طيب هي الحقيقة لها فايديتين واحدة ثانوية ومش هنستخدمها كتير واخري اساسية 
- الثانوية هي اني استخدمها بدل اني اكتب datatype كبير ازاي يعني زي كدا 
- ![[Pasted image 20260115033502.png]]
فبدل ما اكتب كل ده اقدر اختصره ف كدا وهي هي 

![[Pasted image 20260115033558.png]]

علي مستوي ال Readability كان ده مش افضل حاجة وحتي لغاية من سنتين طلعولنا حاجة افضل بدل ما نستخدم Var في الحالة دي ممكن نعمل كدا افضل 

![[Pasted image 20260115033922.png]]
ف ديه افضل علي مستوي ال Readability عشان انت اول حاجة بتجي عينك عليها هي ال datatype ع الشمال ف عشان ماتظنش ان ممكن ال datatype نوعة Var يعني 
ف بردو ممكن اعمل كدا في ال foreach استخدم Var بس ده بردو علي مستوي ال Readability مش افضل حاجة بس اكتبة بردو عادي يعني 
- ف الفوايد الي قولناها دي لحد الان فهي مش افضل حاجة علي مستوي ال Readability والافضل اكتب اسم ال datatype عادي حتي لو كبير 
قبل ما نتعرف علي السبب الاساسي من عمل Keyword Var في شوية قواعد كدا نحكي عنها 
- اولا ال Variable الي هيتعرف من خلال ال Keyword Var لازم اكون مديله طبعا initialization لانه اصلا بي detect ال datatype من ال initialization الي بتحطة لل variable او Literal 
- الحاجات الي هتتعرف عن طريق Var لازم تكون Local Variable  يعني مثلا ماتنفعش تعمل Member Variable في ال Class باستخدام ال VAR وماينفعش طبعا تقول ه Return Var من Fun مثلا او ال Input parameter بتاع ال Fun نوعة Var كل ده غلط ينجم ها يعني من الاخر هنستخدمها جوا Fun فقط سواء Main او اخري لانها Local وهي مش datatype فركز 
حتي اهو في class Program نفسه مقدرتش اعرف Member Var فيه لانها local 

![[Pasted image 20260118040911.png]]

### Anonymous Object 
> **Anonymous types** enable you to create objects without explicitly defining a class.  
> The compiler generates a class name automatically.

يعني  **Object بيتعمل من غير ما تكتب Class** و  ليه **Properties فقط** و  **Immutable (Read-only)** بعد الإنشاء ,   نوعه معروف للـ compiler لكن **مش ليك بالاسم**
مينفعش اغير ف ال value بعد ما ضفتها وانا بنشأ ال Object ال Anonymous

`person.Name = "Ali"; ❌ Compile-time error`


يعني اقدر اعمل Object من غير مايبقي عندي class او ال Compiler هيعملي Class Anonymous  
ايه ال keyword  الي بت create object هي ال new فدي الي هستخدمه فعلا في Create Anonymous Object 
![[Pasted image 20260117051738.png]]

حصل creation for object from anonymous type  فعملت object من class مالهوش اسم بالنسبة لحضرتك ولكن فعليا الي بيحصل ان ال Compiler هيروح ي create لك class ويديله اسم معين ويروح عاملك object منه كمان وهيعمل ال properties بناء علي ال Initialization الي انت عامله طبعا شبة مافي الصورة كدا 
بس هتقابلني مشكلة دلوقتي انا عملت object من هذا ال class فلازم يبقي معايا ref عشان اشاور علي هذا ال object فدلوقتي في اليمين بقا هو هيبقي نوعة ايه عشان اعمل variable من النوع بتاعة فهل انا عارف اسم ال class الي اتعمل منه ال Object فالي يعرف مين ال Compiler 
- فهقوله انا يعم مش عارف اسم ال datatype ايه ف انت detect اسم ال datatype دي وابدا عرفلي هذا ال ref فهقدر اعمل دا ازاي ب __Keyword Var__  

 ![[Pasted image 20260117052704.png]]
بنفس الطريقة دي
- يبقي الحالة الاكيدة الي انا لازم استخدم بيها ال Var هي لما اعمل object from Anonymous Type لما احتاج اعمل ده يعني لما اكون مش عارف نوع ال datatype الي راجع او هنعرف سبب تاني افضل تحت 

لو عملت ده بال object مش هعرف access الي ID & Name بعد كدا وايضا مش هبقي عارف اعمل casting علي ايه اصلا علي عكس لما اكتب Var ف خليت ال Compiler هو ي detect النوع ف هو خلاص already عرف نوع ال ref او ال object ايه ف هقدر بعدها access data  عشان انا شايفك دلوقتي من نوع Object وال Class ده مافهوش Property ID & Name 
ال compiler بيرمز باي حاجة Anonymous علي انها` a``


- طب لو انا جيت عملت object اخر بس زودت property ايه الي هيحصل زي كدا يعني 

 ![[Pasted image 20260117053743.png]]
هيعمل tow object from tow Classes different امتي طيب يعمل اتنين object Anonymous من نفس ال Class لو نفس اسماء ال Property ونفس ال datatype بتاعهم وعددهم  ونفس الترتيب يعني مايباش في واحد زيادة زي الي فيه Salary ده 
- ال Class الي بيعمله ال Compiler عملنا معاه مشكورا override for fun to string 
ف حتي لما اجي اطبع ال ref مش هلاقة بي print name of namespace & .Class لا هيطبعلي كدا 

![[Pasted image 20260117181726.png]]

 السؤال بقا دلوقتي ليه اصلا ممكن اعمل حاجة زي كدا اني اعمل Anonymous Object 
 مثلا عندي Employee فيه 10 Column فانا عايز مثلا Select two column only ف ه Map ده ازاي هل في الاول اصلا اخزن الباقي ب Null ولا اعمل ايه ومثلا في Form معينة عايز اعرض فيها حاجتين بس او 3 من data ال Employee فهضطر هنا اني Select كل ال Columns وانقي منهم بقا الي عايزو واعرضة وانا اصلا ال data دي لحظية هحتاجها فترة صغيرة وخلاص وبعدين هرميها 
 
 ففوجود ال Anonymous Object ممكن يخليني اعمل Collection Anonymous Objects استخدمهم كل List تشيل data من مجموعة من ال Employees ودول ابقي واخد بس ال ID & Name only مش كل ال Properties قبل وجود ال Anonymous Object كنت هتضطر اني عشان get list from employees هضطر اني اعمل List for object and copy all properties من ال Employee وانا اصلا بس عايز ال ID & Name 
 - فعادي يبقي معانا Collection or list من ال Anonymous Object 
بص طيب لو عملت كدا 
![[Pasted image 20260118070739.png]]
دي كدا List of object لان ال Compiler بص علي ال بعد ال = علي اليمين لقي ايه Object ف اكيد ه detect ال list علي انها object ف حتي ال data الي انا ماليها دي مش هقدر اشوفها لو عملت list of zero لاني شايف ال object ده علي انه object وهو لا يحتوي علي Properties ID or Name t ف الحل ايه هنشوف بعدين بقا 

 فايدة ال Anonymous Object هتبان اكثر لما نبدأ في ال LINQ ان شاء الله 
 
_____________
Debate => مناظرة 

هل ينفع ارجع من Fun Anonymous type ? اه ينفع بس ال return بقا هنا هيكون ايه Object فقط طب الي هيستقبلة هيعمل ايه مش هيعرف يعمل منه حاجة لانه Object مش هيقدر ي access اي data جواه للاسف 
- ف هل ينفع طيب بطريقة معينة اني access ال data من ال Object اه ينفع بطريقتين طريقة اسمها Reflection ودي صعبة وهنستخدمها كتير واخري مش هنستخدمها كتير اسمها Dynamics 
انا بقا ك Fun Filter هنا 

![[Pasted image 20260118002304.png]]

انا مالي اني اعرض ال Items او انفذ الحاجة الي انت عايزها بداخل ال Fun فانا هرجعلك list بال Filter الي انا عملتهالك وانت بقا تستقبلها ب List وتشوف عايز تعمل ايه بقا في ال items دي سواء تعرضها او اي حاجة 
- لاني اش عرفني نتيجة ال Filtration انت عايز تعمل فيها ايه ف هرجعلك بقا انا بردو I Enumerable 
ف اخلي Fun Filter تبقي عامله كدا بقا 

![[Pasted image 20260118003045.png]]

واعمل كدا في ال Main 
![[Pasted image 20260118003232.png]]
فالناس فكروا وقالو علي انه من الافضل انهم يكتبوا كدا شبة السطر التاني افضل من السطر الاولاني
علي مستوي ال Readability يعني ف عارف ان ال object الي بعمل عليه Filtration هو ال List 

![[Pasted image 20260118003524.png]]

بس المشكلة دلوقتي ايه ان هل Fun Filter هي member Fun جوا Class List ف الاجابة لا وهل اقدر افتح Class List واكتب فيها ال Fun دي بردو لا ف احنا عايزين حل لده 
- فالي عايزين نعمله ان اكتب Fun زي Filter هي ف مكان معين اين كان فين بس تبان بقا للناس انها جوا او Member fun in Class List وهي بالفعل مش كدا 
وال Concept بقا ده بنقول عليه 
### Extension Method امتداد 
> **Extension methods enable you to "add" methods to existing types without creating a new derived type, recompiling, or otherwise modifying the original type.**

من غير ما تكسر الكود القديم ولا تعدل ال Class ألاصلي 
هي Extension ل Class معين ف Fun هتتكتب في Class بتاعك بس هيبان من الناس من برا انها موجودة جوا Class اخر او Member منه يعني 
ف عشان بقا نخلي السطر التاني الي كتبناه ده Valid محتاجين نحول ال Fun دي الي Extension Method 
في ناس هتقولك طب يعم ما تعمل My own Class يورث من Class List وتضيف Fun Filter اولا هتخسر كذا حاجة هنا اولا ال Standardization كدا هيبقي الطريقة الوحيدة عشان الناس تشتغل علي fun filter انهم يعملوا بقا object من ال Class بتاعك فده منطقي او logic اكيد لا وكمان كل ال libraries الي بتستخدم fun list مش هتقدر تستفاد من ال Functionality دي 
وثانيا في Classes مش هتقدر ت inherit منها لانها اخر Class في السلسة بتاعتها زي ال string فهي تسمي __Class Sealed__  ف هنا > _عايز أزود Behavior على Type موجود ومقفول_ 

- ف وجود Concept Extension Method هيفتح باب انك تقدر لاي Classes زي string او غيرة انك تضفلهم Functionality زيادة عندهم   من برا ويبان انك member وانت مش كدا فعلا 

ف عشان بقا نخلي اي Fun زي Filter تكون Extension Method لازم نعمل شوية حاجات , مجموعة من القواعد 
- اولا لازم تكون Static Fun 
- لازم تكون متعرفة داخل Static Class وهو بيشيل جواة Members static only 
- لازم ال datatype الي انت عايزو يكون extensions ليه يبقي اول parameter في fun 

![[Pasted image 20260118012715.png]]
وده تمام صح عشان ال List هي بت Implement I Enumerable ف يعتبر كدا تمام صح اول input في ال Fun هو يعتبر من نفس نوع ال List 

- الشرط الاخير ان ال member الاولاني او ال input parameter الاولاني لازم يكون قبليه Keyword this عشان اكني بقول يعني ال Fun دي عشان تتنده هيتعملها Calling من هذا ال Class الي هو I Enumerable or List عشان this هو ref من ال Current object  فنعمل كدا 

 ![[Pasted image 20260118013157.png]]

فبعد لما طبقنا الشروط ديه لما نروح نبص علي ال main هنلاقي كدا 
![[Pasted image 20260118013309.png]]
بقي اكن Fun Filter member in class list ولكن هي مش كدا 
ومش بس كدا بقا اي حد بي implement I Enumerable في الدنيا هيلاقي ال Fun دي عنده يقدر يستخدمها اكنها Member عندهم 
و this هنا مش بتشاور علي حد هي عشان تقول لل Compiler بس ان اي حد هيعمل call for this fun لازم يكون object من I Enumerable او اي datatype بي Implement ال I Enumerable 
هل بعد ما بان ان fun filter انها جوا Class List ف اقدر كدا اني اوصل لل Protected or private members ل class list بداخل Fun Filter مثلا لا اخري فقط ال Public  _ف طبعا لا_  
- تعالي بقا نشوف ميزة تانية مهمة لل Extension Method  بجد بقا 
تعالي اولا نعمل شوبة fun كدا 
- خلي بالك ك Performance استخدم String Builder ها في ال iterate واضافة وحذف كتير 

 ![[Pasted image 20260118032511.png]]

عملت انا دلوقتي ال Two funs دول عشان استخدمهم في ال main او اي حتة يعني بس عاملهم نوعهم Extension Method 
![[Pasted image 20260118033335.png]]
وبردو ال Fun دي ف دي Case يعني عايز اعملها وهي اني هديك String اعتبرها يعم PS ف هديك string اولا تخذفلي منه ال Vowels ثم بعد ما تخذفهم ت get الحرف الي ف النص ده عشان تت Check عنه هل هو Capital ولا لا وترجعلي ال Result سواء بقا true or false  فولو مافيش Extensions Methods كنت هعمل كدا عشان اقدر اوصل لل Result الي عايزها 
- القصد من ال case دي اني معايا data معينة عايز اعمل عليها اكثر من Actions ورا بعض 

# إيه اللي حصل فعليًا؟

Compiler يشوف:

`name.IsValidName();`

يحوله إلى:

`StringExtensions.IsValidName(name);`

❗ **الـ object نفسه ما اتغيرش**


![[Pasted image 20260118033629.png]]

او اخري اختصرها كدا لو هطبع يعني انه true or false only 

![[Pasted image 20260118033822.png]]

الكلام بقا ده كله مع وجود ال Extension method ولكن بدون this  اقدر اوصل لنفس ال Result دي ف سطر واحد طب ازاي كدا ينجم بس خلي بالك بدون this ماتسمهاش  Extension method  

![[Pasted image 20260118034641.png]]

ف طبعا الي فوق دول سواء الي سطر واحد او اكثر ك Readability صباح الضياع ده كدا واحنا مسهلينها مخلين ال fun تاخد one input بس 

ولكن ده بقا لما احط this واطبق ال  Extension method  صح هقدر انفذ ده بالكشل ده فطبعا حياتي بقت احسن بكتير وك Readability افضل اكيد بكتير ف دي اهمية ال  Extension method  ينجم 

![[Pasted image 20260118034236.png]]

فوصلت لنفس ال Result اهو في one line والموضوع بقا عامل زي ال Pipeline كدا الي هو Output ل Fun هو Input لاخري وكمان في ترتيب ال execution ماشي بترتيب من الشمال لليمين 
وال LINQ كله اصلا مبني علي ال Extension Method 

![[Pasted image 20260118034327.png]]

# ❌ حاجات Extension Methods مش بتعملها
    
    - Access private members
        
    - Override methods
        
    - Modify state داخلي للكلاس



Atmosphere => اجواء , غلاف جوي 

________________________
[[Day6_2]]
