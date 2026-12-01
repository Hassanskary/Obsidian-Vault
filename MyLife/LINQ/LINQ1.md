**Language Integrated Query** 
> **LINQ is a set of technologies that integrates query capabilities directly into the C# language.** 
> Query is an expression that retrieves data from data source طريقة استعلام برجع بيها الداتا من مصدر معين 
> عبارة عن مجموعة من التقنيات التي تدمج إمكانيات الاستعلام مباشرة في لغة C#  , مش library خارجية ولا syntax غريبة. فتقدر انك تفلتر او ترتب او تحول البيانات او اي حاجة بـ **نفس syntax**  مهما كان مصدر البيانات وهنا هي بتوحد ال Query الي هتتكتب حتي لو هتتعامل مع Data Sources مختلفة نفس ال Query مع اي نوع Data source وانت كمان بتستخدم C# Object العادية الي هي ال Syntax العادية عادي الي متعود عليها في كتابة ال queries 
> والطريقة الي هن Query بيها بقت جزء من لغة C# خلاص يعني مش Library خارجية تستخدمها لا دي بقت كود اساسي في اللغة خلاص 
> > **Same query syntax –> different data sources** 

![[Pasted image 20260128010523.png]]
يعني اقدر اكتب query واحدة فقط وتقرأ البيانات من SQL DB or XML OR Any مدام LINQ بت Support هذا 
The Variables in Query Expression are all _Strongly Type_
	وال LINQ بتقدملي طريقتين في الاستعلام او كتابة ال Query وهما ال Query Syntax & Method_ Syntax Using Extension Method 
ومن ناحية ال Performance او ال Semantic هما ال 2 واحد لان في الاخر انت بكتب ال 2 ب two different form ولكن ال Compiler في الاخر بيترجمهم لنفس ال Syntax الي بيتعامل مع ال data source 
Semantic => المفردات او الدلالت 
وبيقولك كمان اين في بعض ال queries الي زي ال Count & Max بتقدر تكتبها فقط في ال Query Method ألي بتستخدم فيها ال Extension Method 
وممكن في نفس ال Query نفسها اخلط بالطريقتين في الكتابة عادي 
___________

كان في مشكلة ازلية بتقابلنا من زمان الا وهي اختلاف ال data Sources الي احنا بنشتغل عليها في نفس ال app 
مثال احنا علي مستوي نفس ال application بنتعامل مع data فممكن تكون جاية من ال Memory او من Db او XML or JSON ف المهم الي عايز اوصله اني في ال app الواحد معرض اني access data موجودة في ال data Sources المختلفة دي 
فكانت المشكلة في ايه بقا ان مع اختلاف ال data source الي جاية منه ال data بيختلف نوع ال Code الي بنكتبة مافيش حاجة  وكان بيختلف مجموعة ال Libraries الي بنستخدمها 
- التعامل مع In-memory data كان يتم باستخدام loops و conditions
- التعامل مع Databases كان يتم باستخدام SQL و ADO.NET
- التعامل مع XML كان يتم باستخدام XPath أو DOM
يعني كنت لما اعوز access data in Memory كنت بستخدم ال DS المختلفة زي List Or dictionary or Enumerable كدا بقا لو عيز access data in Date base كنت بستخدم ال ADO وهكذا بقا 
يبقي كان data sources مختلفة اذا يؤدي الي Libraries وكود مختلف فده كمان مش متعب في ال Implementation فقط لا ده افرض حبيت اغير ال data source يعني مثلا عايز اغيره من memory ل DB غالبا هتغير الكود كله اصلا يعني هتغير معظم الكود اصلا 
هذا الاختلاف أدى إلى:
- عدم وجود **Unified Query Model** نموذج استعلام موحد 
- كود صعب القراءة والصيانة
- ضعف **Type Safety** لأن كثير من الاستعلامات كانت تعتمد على strings
- صعوبة إعادة استخدام أو تركيب (Compose) منطق الاستعلامات
- صعوبة تغيير مصدر البيانات، حيث أن تغيير الـ Data Source غالبًا كان يتطلب إعادة كتابة جزء كبير من الكود
ف عشان كل بقا الاسباب دي ظهرلنا عشان يحل المشاكل دي كلها ال LINQ 
وبذلك أصبح بالإمكان استخدام **نفس أسلوب الاستعلام (Query Syntax)** للتعامل مع مصادر بيانات مختلفة داخل نفس التطبيق.

> **LINQ was created to unify querying across heterogeneous data sources using a strongly typed, language-integrated model.** 
> تم إنشاء LINQ لتوحيد الاستعلام عبر مصادر البيانات غير المتجانسة باستخدام نموذج مكتوب بقوة ومتكامل مع اللغة.

فبقا الكود الي هتكتبة او ال Query عشان ت Access data in memory تقريبا بقا واحد لو هت Access data in DB 
فلو اختلف ال Data Source بعد كدا مش هحتاج اغير الكود وايضا مش هحتاج اتعلم اكثر من tool عشان اقدر اتعامل مع ال Data sources المختلقة لا هي حاجة واحدة اقدر بيها access any type for data
وطبعا ال Concepts الي اتعلمناها قبل ده زي ال Extension Methods هي الي مبني عليها ال LINQ اصلا 

تعالي بقا نخش علي ال Implementation شوية ونشوف بنعمل ال LINQ ازاي في الكود 
هنستحدم Fun Filter الي كنا عاملينها قبل كدا والي عبارة الان عن Extension Method 

![[Pasted image 20260125041336.png]]
فلو عاملنا كدا ال Query دي معانا اهي بس طبعا عارفين انها مش هتتنفذ دلوقتي غير لما ابدأ Iterate عليها 
ولما بقا عملت عليها Iteration ده ال Output اهو طبعلي عدد الساعات الي اكبر من 18 فقط 

![[Pasted image 20260125041758.png]]
وطبعا هنا بيطبع ايه كل Course اسمه ايه و عدد سعاتة قد ايه 
هتلاقي في الكود ده في مشكلة مكلمين عنها الا وهي ان انا هنا لو عايز بس مثلا اعرض ال Name & ID بس كمثال لل Course ف الفكرة اني ب select كله بردو مش ال 2 بس وبيبقوا في ال Memory كل Object من Course هو جواة كل ال data يعني كل ال property or columns فانا بعدها بختار حاجتين او 3 منهم اعرضهم ف ده مش كويس انا ليه اصلا اجيب ال object فيه كل ل data مدام انا مش هعرضهم كلهم عايز بس الي يتجاب الي هعرضة بس او الي هشتغل عليه بس 

![[Pasted image 20260125082650.png]]
فهنا انا في كل iterate معايا object كامل من Course فانا مش عايز كدا 
ف تعالي نبدأ باننا نعمل Method تساعدنا علي ده اننا اجيب فقط ال data الي محتاجها بس مش كله ويبقي طبعا في Flexibility 
دلوقتي هنعمل Fun Choose دي بتاخد او بديها List of Courses وهي بترجعلي List of names لل Courses دي ف ال datatype or return بتاعها هيكون string اكيد 
ومرة اخري عايز اديها list of Dept وترجعلي list of ID وهكذا يعني الموضوع فعلا يكون Flexibility ف اكيد مش هثبت return type لهذه ال Fun وهيكون generic 
وغير كدا ال Fun دي هتشتغل علي 2 data type واحد هدهوله واخر هيرجعلي ف اشوف انهو من ال delegate الجاهزة بيعمل ده فهو FUNC اول data type بيبقي ال return والباقي ال input parameters فطبعا هنا هيبقي في واحد بس input 
واحنا هنسمي ال data types ال generics الي هنشتغل عليهم ال input نخليه اسمه لT source وال output T Result دي اسامي عاديه ممكن اغير فيهم عادي بس ف الاخر دي تاخد input ودي output وعشان ممكن يكونوا مختلفين ف مغير ف الاسامي لكن لو كله واحد اخليه T وخلاص 
> 	**آخر type parameter في Func هو return type، والباقي inputs**

> في الحالة دي، أثناء الـ iteration بيكون معايا object كامل من نوع `Course`، وده أحيانًا بيكون أكتر من اللي محتاجه.  
> فبدل ما أتعامل مع object كامل، أنا محتاج آلية تساعدني أختار (extract) جزء معين من البيانات فقط، مع الحفاظ على المرونة (Flexibility).

علشان نحقق ده، بنفكر نعمل method تستقبل collection من نوع معين (زي `List<Course>`) وترجع collection من نوع تاني (زي `List<string>` تمثل أسماء الكورسات فقط).

ومرة تانية ممكن:
- أديها `List<Department>`
- وترجع `List<int>` تمثل IDs  
    وهكذا.

علشان كده:
- مش هينفع نثبت نوع الـ return
- ولا نوع الـ input  
    فالحل الطبيعي هو استخدام **Generics**.

بما إن الـ method بتتعامل مع **نوعين مختلفين**:
- نوع للدخل (Input)
- ونوع للخروج (Output)
بنستخدم:
- `TSource` لتمثيل نوع البيانات الداخلة
- `TResult` لتمثيل نوع البيانات الخارجة
وبما إن في delegate جاهز بيمثل function:
- بتاخد input
- وترجع output
فالأنسب هو استخدام **Func**، حيث:
- كل الـ type parameters ما عدا الأخير = input parameters
- وآخر type parameter = return type
وتسمية `TSource` و `TResult` هي مجرد convention شائعة، ويمكن تغييرها، لكن الهدف منها توضيح الفرق بين نوع البيانات الداخلة ونوع البيانات الناتجة.  
أما لو النوع واحد، فممكن الاكتفاء باستخدام `T` فقط.



![[Pasted image 20260125084224.png]]

فهنا اهو عشان نعرف ليه اتكتب كدا 
![[Pasted image 20260125084424.png]]
هنا مثلا ال Source هيبقي input from list of Course وعشان كدا ال return بتاع ال Fun هيبقي مختلف ممكن ونسمة لT Result 
![[Pasted image 20260125084537.png]]

> في الحالة دي، الـ method `Choose` بتستقبل `List` أو `IEnumerable` من نوع `TSource`، وبتُرجع `IEnumerable` من نوع `TResult`.  
> لكن `Choose` نفسها مش قادرة تحدد إزاي التحويل من `TSource` إلى `TResult` يتم، لأنها مش عارفة منطق الاختيار أو التحويل.

علشان كده، `Choose` بتعتمد على إن المستخدم يبعث لها **Delegate** بيشاور على function:
- بتاخد عنصر من نوع `TSource`
- وترجع قيمة من نوع `TResult`

داخل `Choose`، يتم استخدام الـ delegate لتنفيذ هذه الـ function على كل عنصر من عناصر الـ source.  
والقيمة الناتجة من تنفيذ الـ function (عن طريق الـ delegate) هي اللي يتم إرجاعها باستخدام `yield return`.
بالتالي:

- `Choose` دورها الأساسي هو **iteration**
- والـ delegate دوره هو **تحديد منطق التحويل**
    
- و`yield return` هو الآلية اللي بترجع النتائج واحدة واحدة أثناء الـ enumeration
- بالتحديد الي راجعلها من ال Fun او ال delegate مانت هتستخدم ال delegate في Execute ال fun الي بيشاور عليها ف الي راجع بقا هت Yield return 

تعالي بقا نعمل Implementation Choose 
![[Pasted image 20260125090610.png]]

خليت Choose تاخد ال Fun اهي عشان ال delegate يشاور عليها ف كل مرة بقا جوا Fun Choose هت Call ال Fun Get name وترجعلك name من كل object والي بيشاور علي ال Fun Get name هو delegate chooser ففكل iterate in For Each هي Execute ال Fun get name وي Yield Return ال Name في المثال ده يعني وفي ال main ياخد ال result الي راجعة من Choose ويطبعها في ال For each الي ف ال main والي هي اصلا مع كل Iterate بت Execute Choose 
واهو عملت Run و الدنيا تمام 

![[Pasted image 20260125090913.png]]

وكنت ممكن اعمل كدا في Fun Choose lambda Expression لو مش معايا Fun Get Name 
ف given Course & Return Course Name 
ال Delegate بياخد اسم ال Fun بس الي هيشاور عليها ها ركز 

![[Pasted image 20260125091523.png]]

وعادي اني الي استقبلتة في ال Filter ألي هو كان Enumerable of Course بعد ما عملت عليه Filtration ف ال result بعدها استخدمها واعمل عليها Fun Choose عادي جدا 
فانا مثلا عملت Filter علي ال Courses ان يجبلي ال Courses الي عدد ساعتها اكبر من 18 فكدا لما اعمل ال choose هيبقي باختار اسماء Courses الي عدد ساعتها اكبر من 18 والحلو اني ممكن اعمل ده في one Line Code بدل 2 زي نا كنت عامل يعني 
يبقي بعمل ايه ب Choose ال Courses الي عدد ساعاتها اكثر من 18 ف هتلاقي ال Result مختلفة اكيد 

![[Pasted image 20260125092541.png]]

ده لما اعمله علي line واحد 
![[Pasted image 20260125092819.png]]

اكنة شغال pipeline الي هو الي راجع هو input لل Fun الي بعدها 
دلوقتي بقا في Fun Choose بدل مانا بختار ال names بس واعرضها لا مثلا انا عايز اختار ال name & hours مع بعض ف ده بيكتب ازاي ال Implementation بتاعه ازاي يعني 
اولا اكيد مش هفكر باني اخلي ال Fun يتاعت Choose انها مثلا تاخد Input ل delegate اخر يشاوؤ علي Fun اخري عشان ال data الجديدة الي عايز ارجعها لا انا عايز نفس ال Signature بتاع ال Fun Choose واقدر فيها ارجع ال data الي انا عايزها سواء بقا اكثر من property في نفس الوقت ID & name & salary مثلا وكمان يبقي الموضوع Flexible يعني مهما اغير ماتتاثرش ال Fun 
ف اول حل فكرنا فيه اننا مثلا لو ال delegate الي موجود في Fun Choose ده خليناه يشاور علي Fun ال Fun دي بتاخد input من Class Course مثلا وبدل ما ترجع Value واحدة لا ترجع Object من Class Or Struct انا عامله عشان يبقي جوا ال object ده اكثر من data او Property بس الحل ده مش افضل حاجة ليه لاني هضطر كل ما ازود data افتح ال Class or Struct وازود Property وايضا هضطر كدا اني ممكن اصلا اعمل اكثر من Fun كل واحدة ترجع data مختلفة واحدة مثلا ID & Name واخري Salary & Name لا دانا كمان لو ال data اختلفت خالص ممكن اضطر اني اصلا اغير ال Class واعمل اكثر من Class ف افضل حل هنا اننا نستقبل الي راجع من Fun Choose نستقبلها في _anonymous Object_ 
ف الافضل اني Return Anonymous Object في ال Fun الي هعملها ويشاور عليها ال delegate الي في Fun Choose ف خلي ال Compiler يعملي ده وCreate object on the fly 
فمثال مثلا علي ال Implementation بتاع ال Fun الي هترجع Anonymous object 

![[Pasted image 20260126030016.png]]

كنت هعمل كدا بس الفكرة اني يعتبر برجع حاجة من نوع Object ف مش هقدر access data دي بردو تحت 
ف عشان كدا احنا هنعمل نفس الكلام بس من غير ما نعمل ده جوا Fun طب ازاي تعالي نشوف 

![[Pasted image 20260126030430.png]]

فهعمل كدا ايه الجمال ده هنا انا غصب عني لحد الان مقدرش اكتب اي حاجة استقبل فيها ال data ألي راجعه غير ال Var وهنا طبعا انا ببعت لل delegate الي في Fun Choose ببعتله lambda fun بتاخد object from course وترجع Anonymous object يحتوي علي Name & hours بس بتاعت ال Course وفي ال Memory هيبقي بيخزن دول بس مش جايب object كامل من ال Course يحتوي علي كل ال data فده مميز في كذا حاجة اهو زي مانت شايف ينجم 
وانت مش عارف الحاجة الي راجعة ايه اصلا ف طبعا هتستقبلها في Var وتخلي ال Compiler بقا هو الي ي detect datatype بتاعت ال Class دي لانه اصلا هو الي بي Create ال Anonymous Class دي 
والي ببعتها بردو ل Fun Choose دي اسمها Anonymous Fun وترجع Anonymous object من Anonymous Class الي عملهولي ال Compiler 
وخلي بالك بردو في الحالة دي ال Fun Choose هي بترجعلك بردو I Enumerable of Anonymous 

![[Pasted image 20260126031238.png]]

واقدر طبعا Iterate علي ال data عشان انفذ ال Fun Choose وترجعلي ال data في كل iteration بالطريقة دي وطبعا بردو لازم اكتب جوا ال For Each Var عشان مش عارف طبعا ال datatype ايه 

![[Pasted image 20260126031457.png]]

ف الحل ده حل مشكلة اننا مش كل مرة هن choose data مختلفة نعملها Fun مختلفة وغير مشكلة ان لو عملت Fun بالفعل هضطر اني ارجع ال anonymous object ب datatype object ومش هقدر اوصل لل data كدا 
طب لو عملت كدا بقا 
![[Pasted image 20260126033358.png]]
ترتيب ال Execution بتاع ال Funs هيبقي ايه اولا كدا لو كاتب كل Fun دي ف سطر لوحدها هل كانت هتتنفذ ال Query فلا فبالتالي الي راجع مش ال Result يعني كدا ال object ال Anonymous ده الي في الصورة الي اسمه Data Course هو طبعا مش شايل ال Result الي راجعة لان ولا Fun من ال 2 دول اتنفذوا بعد السطر ده 
ف التفيذ هيحصل امتي اول ما Iterate علي ال object بقا الي راجع ده الي هو عبارة عن I Enumerable of Anonymous object فتعالي ن debug ونشوف بيحصل ايه 
لما جينا نعمل Debug لقينا ان اول Fun بتتنفذ في الاول خالص هي Choose مش Filter طب ليه لان اصلا ال object الي اسمه data course الي بستقبل فيه ال data ده ال Result الي راجعة من choose وانا ب iterate علي ايه في ال For Each علي `DataCourse`
بص حتي اهو اول ماعملت Debug راح علي Method choose واهو ال Delegate Chooser بيشاور علي anonymous object 
![[Pasted image 20260126035019.png]]

اولا ال Fun Filter هتروح عشان تتنفذ ف ايه الي بيحصل الاول اولا باخد iterator من ال I Enumerator الي جواه Move next & Current Property ولكن انا قبل ما Iterate علي ال Data الي راجعة انا عملت Call اخر ل Fun Choose ف بصيت ال I Enumerable الي Fun Choose يعني ال I Enumerable الي راجع من Fun Filter هو الي اتباصي ل Fun Choose فراحت ال Fun Choose اخدت ال I Enumerable بتاع Fun Filter قبل ما تIterate عليه Fun Filter هنا عندها 
![[Pasted image 20260126040228.png]]
فراحت جوا Fun Choose عملت عليه Iteration فكدا الي حصل ايه ال Fun Choose هي استخدمت ال Iterator بتاع Fun Filter اصلا وهي الي هتقوله ي iterator يالي بتاع Fun Filter move next & Current ال Fun Choose من جواها وال Fun Choose من جواها راحت عامله Yield Return ل Result 

![[Pasted image 20260126040524.png]]
ف هي جواه بردو ال Fun Choose ايه Iterator اخر وده بردو جواه Move Next & Current ف الي هيرجع ف ال main هو I Enumerable جواه ال Iterator بتاع Choose الي هيرجع هنا يعني 
![[Pasted image 20260126040856.png]]
فانا عملت عليه ايه في ال main عملت علي هذا ال Iterator الي هو بتاع Fun Choose عملت عليه For each يعني ب Iterate عليه  ف ال For Each الي برا في ال Main هتروح تقول لل Iterator بتاع ال Choose ا Move next يمعلم فيروح ال Iterator بتاع choose يقولها ايه استني معرفش 

![[WhatsApp Image 2026-01-26 at 4.48.40 AM.jpeg]]

فبعد ما ال For each تقول لل Iterator بتاع ال Choose هل Move next فيرد عليها لا هسأل ال Iterator بتاع ال Filter ليه لان اصلا ال Fun Choose هت Iterate جواه في ال For each علي ال Iterator بتاع ال Filter ف ال Move Next بتاعت ال Choose هتروح سأله ال Move Next بتاعت Filter تروح ال Move next بتاعت ال filter تروح جايبة اول Item من ال data source الي هي عندي هنا هي Sample Data . Course والي هيشوف اول Item ده هل بي Match ال Condition لو اه ف ال Move Next ترجع True ف تحطة في ال Current Property بتاع ال Filter ف يروح مديه لل Current بتاع ال Choose عشان تتعامل معاه ال For each بتاعت ال Main وده طبعا بردو لما تكون ال Move Next بتاعت ال Iterator choose رجع true هو كمان وال Foreach بتاعت ال Main واخدة ال Current بتاع ال Iterator Choose 
![[Pasted image 20260126045949.png]]

ويجي اللفة الاخري يحصل نفس الكلام ال For each in main يقول لل iterator بتاع ال Choose هل ا Move next تروح ال Move next ساله ال Move next بتاعت ال filter فيروح حاصل filter علي ال element التاني الي في ال Data source تروح مرجعاه لل Current بتاع Filter يروح مرجعة لل Current بتاع Choose يورح راجع لل For each بتاعت ال Main وتستخدمة فتفضل اللفة دي شغالة لغاية ما ال data source يخلص ال Move Next بتاعت Filter ترجع False و Move Next بتاعت ال Choose مرجعة لل For each False بتاعت ال main ف ال Iteration يخلص 
معني كدا ايه ان مع كل لفة في ال for each بتاعت ال main هتروح ت execute اللفة الي عليها الدور في ال Choose والي بدورها هتروح ت Execute اللفة الي عليها الدور في Filter 
فمعني كدا ال data بيحصلها Filter واحدة واحدة 

ده تعديل لمخلصي من الشات 
ال **IEnumerable** بيرجع **Iterator (Enumerator)** 
ال **Enumerator الخاص بـ Choose هو اللي بيعمل iteration**
في البداية، **ولا `Filter` ولا `Choose` بيتنفذوا فعليًا**. اللي بيحصل فقط: 
- ال`Filter` بيرجع `IEnumerable`
    
- ال`Choose` بياخد الـ `IEnumerable` الراجع من `Filter`
    
- ال`Choose` بيرجع `IEnumerable` جديد 
يعني لحد هنا:
> **No iteration – No data processing**
دي بداية التنفيذ الفعلي` foreach (var cou in DataCourse)`

الـ `foreach` بيطلب:

- ال`GetEnumerator()` من الـ `IEnumerable` الراجع من `Choose`
فكده:  بيتنشأ **Enumerator خاص بـ Choose**
### 🔹 كل لفة في foreach (Main)

1️⃣ ال`foreach` في `Main` ينادي:

- ال`MoveNext()` على **Enumerator بتاع Choose**
    

2️⃣ ال`MoveNext()` بتاع `Choose`:

- ينادي `MoveNext()` على **Enumerator بتاع Filter**  
    (لأنه أصلًا بيشتغل فوقه)


3️⃣ ال`MoveNext()` بتاع `Filter`:

- يقرأ عنصر من الـ data source (`SampleData.Courses`)
- يطبق شرط `Hours > 18`
- لو الشرط اتحقق:
    - يحط العنصر في `Current` بتاع Filter
    - ويرجع `true`     

4️⃣ ال `Choose`:  يستقبل `Current` بتاع Filter
    
- ينفذ الـ delegate (`c => new { c.Name, c.Hours }`)
- يحط النتيجة في `Current` بتاعه
- ويرجع `true` ل `foreach` في `Main`:

-  ف ال For Each بتاع ال main يقرأ `Current` من Enumerator بتاع Choose
- يستخدمه في `Console.WriteLine` 
### 🔹 تكرار العملية

- كل لفة في `foreach` بتاعة `Main`  
    → تشغّل لفة واحدة في `Choose`  
    → اللي بدورها تشغّل لفة واحدة في `Filter`  
    → اللي بدورها تقرأ عنصر واحد فقط من الـ data source
### 🔹 نهاية التنفيذ

- لما الـ data source يخلص
- ال`MoveNext()` بتاع Filter يرجع `false`
- ال`MoveNext()` بتاع Choose يرجع `false`
- ال`foreach` في `Main` تنتهي
> مع كل لفة واحدة في `foreach` الخارجي،  
> يتم تنفيذ لفة واحدة فقط في كل operator داخل الـ LINQ chain.

وبالتالي:

> **Filtering and projection happen one element at a time (streaming)**  
> **No intermediate collections are created**
ال LINQ شغال lazy + streaming 

ال For Each بتاعت Choose جوا ال Source ده هو ال iterator بتاع ال Filter 
هنا 
![[Pasted image 20260126052217.png]]

يعني اصلا ده اولا الكود الي اتنفذ بس في ال Choose مش هيحصل Yield Return لسه هيروح ل Fun Filter تورح هي عامله ال Filter وتجيب اول item من ال data Source وتشوفة بي Match ال Condition لو اه تورح عملاله yield return لمين بقا ل Choose تروح ت choose وخداه ومختارة منه الحاجة الي انت عايزها تروح  عملاله yield return لل For each الي ف ال Main يورح مستخدمة وهكذا وخلي بالك لو في filter مثلا لقي ال item مش بي Match هتاخد الي بعدو لغاية ما حد ي match وبعديت ترجعة لل Choose يعني كدا ممكن يقابل في كل لفة من choose عادي يقابلها اكثر من لفة في ال Filter لما تروح تسأله  __معني كدا ال choose هي الي اتنفذت الاول لكن ال Filter هي ال خلصت الاول خلي بالك__  

بس خلي بالك في نقطة هنا ان لو ال data كبيرة شويتين ده هياثر علي ال Performance اكيد ف اولا عايزين نعرف الي بنعمله ده بيفدنا في ايه اصلا 
ال Deferred Execution فايدة ان لو ال Data Source نفسها اتغيرت هنحس بالتغير الي حصل ولكن لو ال data حجمها كبيرة حبتين ده مش هيبقي افضل حل اكيد فلو ال data كبيرة الافضل اعمل Filter لل data كلها مرة واحدة ثم Choose منها فهل هنقدر نعمل ده بعدين اه هنعمل كدا هنعرف بعدين 
طب لو انا عايز اعمل ده فعلا اني عايز Fun Choose قبل ما تشتغل تشتغل علي ال List الي اتعملها Filter فعلا 
فممكن اعمل كدا 
![[Pasted image 20260126064326.png]]
هنا ب جيب ال data كلها اهو وبعدين ب iterate علي ال Result مرة واحدة علطول مش ف كل Iterate بروح لل Filter أندها فف الاول بعمل Iterate علي كل ال List ثم هعمل علي ال Result فقط 
ف كدا حولت اهو ال Deferred Execution الي Eager Execution 
فين بقا ال LINQ من الي احنا بنعمله ده الحقيقة ان ده اصلا ال LINQ ف ال LINQ هو عبارة عن مجموعة من ال Extension Methods وكلهم extension من I Enumerable حتي بص كلهم او input هو this  Enumerable 

![[Pasted image 20260126065342.png]]

زي مانت حضرتك عملت Fun Filter & Choose ولاد الايه بتوع Microsoft سبقونا وعملوا Funs شبهم ف الي تكافئ Filter مثلا عملو Where و ال Choose تكافئ ال Select 
يعني الكود الي تحت زي الي فوق بالظبط 

![[Pasted image 20260126064912.png]]

ويكافئو بعض في كل حاجة هو مجرد اسماء مختلفة فقط يعني هتلاقية نفس ال implementation الي احنا عاملينة بالظبط بردو وحتي كمان هما بردو شغالين Deferred Execution ونفس اللفة الي شرحناه ونفس التنفيذ وكل حاجة بالظبط 
_______________
____________
[[LINQ2]]
جميع اهم ال Fun الي في ال LINQ 
https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.where?view=net-9.0

شرح ال LINQ IN Microsoft 
https://learn.microsoft.com/en-us/dotnet/csharp/linq/get-started/introduction-to-linq-queries