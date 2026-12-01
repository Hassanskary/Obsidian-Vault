Employee e1 =default ;  _Equal_  Employee e1 = null ; 
معانا في ال Constructor لاي Class ال ref _this_ الي هو بيشاور علي Current object وهو hidden input parameter بيبعت مع كل call لاي member fun في ال class 
` Height = 20; // == this.Height =20; in Constructor
معروفة طبعا لو فيه Business logic معين عايز انفذه علطول اول ما create object ف انسب مكان هو ال Constructor زي رسالة ترحيب مثلا 
- ففي مشكلة هنا اني لو عندي اكثر من constructor هضطر اني اكتب الكود ده في كل Constructor يعني لو عندي 5 هكتب نفس الكود في ال 5 ف هل ده منطقي 
ف الحل الي عايز اعمله اني عايز الكود ده في constructor واحد ولو ال user عمل call ل constructors غيره هما يعملوله call عشان ينفذوا الكود ده ف كده وفرت كتابة كود وبقا الموضع كا clean code افضل ف ازاي اعمل ده بقا 
هو اولا طريقة بس ال calling لل another Constructor ماينفعش تبقي بداخل ال Constructor  عشان لو كدا هسمح لاي method في ال class تعمل call لل Constructor بردو فهل ده يجوز طبعا لا يجوز 
فبيبقي ازاي طيب كدا 
  `public Creature() : this(45)`
  `{`
  `}`
  `public Creature (int W)`
  `{`
      `Height = 20;`
      `weight = W;`
      `Age = 18;`
      `Console.WriteLine("Creature is Here");`
  `}`
  وده يبقي اسمه Constructor Chain يعني علي مستوي نفس ال class بقدر اني اعمل Constructor ي Call another Constructor عشان يبقي فيه Reusability وتقليل كتابة الكود عشان بيبقي في تكرار 
  - يعني الي بيحصل ايه ان انا برا في ال main لما اجي اعمل object ب call one Constructor بس ممكن بقا عادي ال Constructor ده ي Call Another __فهل ده معناه اني بعمل اكثر من Object ف طبعا لا__ لان اصلا ال Constructor مش هو الي بيعمل ال Object صح ولا ايه 
  والي بيحصل اني مثلا عملت Object من Constructor معين ف هو بي call another Constructor ف الي هيحصل ان ال Constructor الي بيعمله Calling الاول هو الي هيتنفذ ثم ال Constructor الي عامل منه ال Object 
  والفايدة من ده بردو اني بقيت ضامن ان كل ال Business في مكان واحد فوقت ما اعوز اعدل هعدل في مكان واحد وهبقي ضامن مهما ال user عمل call لاي Constructor فهو اكيد هينفذ Constructor معين انا حاطط فيه ال Business Logic  
  يبقي اختصارا كدا 
  ال **Constructor chaining** معناها إن **constructor يستدعي constructor تاني**  
في **نفس الكلاس** (أو حتى من الكلاس الأب `base class`) علشان **يعيد استخدام الكود بدل ما تكرره**.
`: this(...)`
`: base(...)`

#### Inheritance 
اولا كدا ال Inheritance كله Public ده ال Default ومقدرش اغيرة كمان 
معني ده ايه ان الحاجة الي public في ال Base هتنزل لل Child ب Public وال Private هتنزل Private وهكذا 
ثانيا طب ازاي اعمل Implementation لل Inheritance 
    `internal class Human : Creature`
قولنا في ال Polymorphism ممكن نعمل كدا 
            `Creature C2 = new Human();`
اننا يبقي معانا Object من ال Child بنشاور عليه ب Ref من ال Parent  
اقدر اشوف بس الحاجات الي وارثها Human من Creature يعني حاجات Creature بس 
لو عندك  object من Human بنشاور عليه ب ref من Human فتقدر في ال main تشوف كل ال Public من Creature وايضا معاه كل ال Member في Human 
- لو عملت Fun بنفس ال Signature عندك في ال Child وفي زيها في ال Parent و Implementation مختلف انت كدا مش بتعمل Override وغير كدا لو عملت Object من Human يشاور عليه Ref from Human اذا هتعمل call لل Fun الي في Human طب لو ref from Creature يبقي ال Fun الي في Creature فكدا العبرة هنا بال Ref مش ال Object
- طب عشان اقدر اعمل call ل fun Move in Human عن طريق ref من Creature ايه الحل بقا 
فلازم Class Creature هو الي يسمحلنا بده طب ازاي ب virtual Fun 
`public virtual void Move()`
`{`
    `Console.WriteLine("Creature is Moving .....");`
`}`
لكن مش بس كدا كدا ال Parent هو سامح انك تغير في ال Implementation بتاعت ال Fun لل Childs لكن لازم ال Child بردو يقول انا هغير طب ازاي انه يكتب override في ال Fun في ال child عشان ال Compiler لو لقاها هينفذ بتاعت ال Child لو مالقهاش هينفذ بتاعت ال Parent 
In Child 
`public override void Move()`
`{`
    `Console.WriteLine("Human is Moving .....");`
`}`
وطبعا لو ال Parent مش عامل ال fun Virtual فبتباعية مقدرش اكتب Override في ال Child اصلا 
طب لو انا عايز اعمل Call ل Fun في ال Parent داخل Fun في ال Child اعمل ايه هستخدم Keyword _Base_ 
هكذا 
`public override void Move()`
`{`
    `base.Eat();`
    `Console.WriteLine("Human is Moving .....");`
`}`
ومش لازم تبقي Override عشان اعمل ده عادي ب ref base اقدر اوصل لاي Member في ال Parent 
واتفقنا ان لما اعمل object من Child بيتعمل واحد لل Parent داخل ال Child شايل عنوانة ال base ref وby Default هو بي implement Default Constructor بتاع ال parent طب انا عايزو ي call constructor اخر في ال Parent لما يعمل Object من ال child اعمل ده ازاي 
`public Human() : base(19)`
`{`
`}`
وبكتب base فهو معروف انه ال Child ده هو ليه base واحد علي عكس ال C++ كان تقدر تورث من اكثر من Class ف كان بيخليك تكتب اسم ال Class بدل base لان في ال C# في __Multiple Level Inheritance__ 
لكن مافيش اني يبقي ليها اكثر من Parent في نفس الوقت ومالهش علاقة ببعض ده الي اسمه __Multiple Inheritance__ كان في C++
ف الحاجة المهمة ان Keyword Override مهمة عشان اصلا ممكن انا في ال Child اعمل Fun باسم Test مثلا وهي مش موجودة في ال Parent ف للصدفة بعد فترة اتعمل method بنفس الاسم Test فهل كدا هي نفس ال Logic اكيد لا وقررت كمان اعملها Virtual ف كدا لو كان مافيش Keyword Override كان هتنفذ الي ف ال child لما يبقي معايا Ref من ال parent فده طبعا غلط ف عشان كدا اتعملت Override 
- في ال Override انت بتعمل ايه بت Extend Action مش Replace يعني مش اكنك بتشيل كل حاجة في ال Parent وببدله ب حاجة عندي لا لو هتعمل كدا يعم اعمل Action خاص بيك وخلاص فانت بردو في حالة اخري بتعمل فيها Replace وهي لما تكون ال Method عند ال Parent هي ايه Abstract او لما ت Implement Interface 
###### New Keyword 
- في حل بقا بردو عشان اشيل اللبس يعني اني لو ماكتبتش Override عند ال Child ل Method بنفس الاسم عند ال Parent فهو بيعتبرها Method مختلفة عن ال Parent ف ممكن بردو اكتب قبل ال Method دي عند ال Child قبلها Keyword New دي زيها زي ما اكتبش بس ك Readability افضل 
- فكدا في الحالتين سواء كتبت  new او ماكتبتش اي حاجة فهي ب ت Hide الي في ال Parent اصلا فلازم بقا عشان اقدر اطبع الي في ال Child اعمل ref & object من ال Child لان ال Method مالهاش اي علاقة بال Parent اصلا لكن لما كنت بعمل override كان بتتنفذ بتاعت ال child وانا معايا ref من ال Parent يشاور علي object من ال Child 
-  ماقدرش اكتب نفس الاسم ال Fun واحدة ب New واخري ب Override ده عبط 

#### Multi Level Inheritance 
`// first can Create Object from Employee & point this Object`
`// ref from (Creature Or Human or Employee )`
`Employee e1 = new Employee();`
`Human h1 = new Employee();`
`Creature c1 = new Employee();`
طب دلوقتي لو عندي Function في ال Creature وعاملها Override في ال Human وهي مش موجودة في ال Employee بس معايا ref من Employee وعايز انفذها فف الحالة دي بينفذ الاقرب ليه الي هو ال Human يعني كدا هينفذ ال method الخاصة بال Human 
وحتي لو عامل Ref من Creature بس بيشاور علي Object من Employee ف بردو هينفذ ال Method الي عاملها Override ال Human اهو بص 
![[Pasted image 20251016110514.png]]
- عشان مافيش Method Eat in Employee ولكن موجودة ومعمولها Override في Human من ال Creature 
يعني الموضوع اكنة بيشتغل من تحت لفوق كدا وملحوظة لو method Eat اتعملها Implementation في ال employee و عمل Override ف هيتنفذ بتاع ال Employee لو ماعملش Override لازم يكون Ref من Employee عشان ينفذ بتاعه طب لو ref من Creature هشوف اقرب واحد عامل  Override ف هينفذ بتاع Human وكذا بقا اكيد وصلت 
- طب افرض دلوقتي ان Human الي هو Parent ل Employee عمل علي Eat دي انها New ف كدا انا مقدرش اعمل Override علي Eat في ال Employee ليه بقا لان ال Override يتعمل لل Parent بس الي فوقية بس مش جدة او Grandparent 
طب دلوقتي انا عايز اورث بتاعت Human الي هي New ايه الحل عشان بردو اقدر اعمل عليها Override 
اعمل كدا عند Human 


![[Pasted image 20251016111502.png]]
وابقي كاتب كدا في Employee 
`public override void Eat()`
`{`
    `Console.WriteLine("Empolyee Eating");`
`}`
وعادي اصلا كمان ممكن ماكتبش New دي الي في Human في ال Method Eat بس هي ك Readability مش اكثر 
ف حاليا دلوقتي Creature اكنة عنده Eat خاصة بيه هو وال Human نفس الكلام وال Employee بي Override بتاع ال Human يعني لو عملت كدا اكيد دي نتيجة منطقية صح 
![[Pasted image 20251016112058.png]]
احنا قولنا ان العبرة في ايه ؟ 
في ال __Reference__ مش ال Object 
لو في Method مش عارف اديها Implementation يبقي كدا هخليها Abstract method وفي الحالة دي لازم بردو اخلي ال Class يبقي Abstract عشان ماينفعش يبقي في Abstract method داخل Class عادي وفي الحالة دي ال Abstract هو بردو في نفس الوقت يعتبر Virtual من غير ما اكتب ال Keyword يعني ف اي حد يقدر يعمل Override ليها بقا و يحطلها Implementation 
- لو [حاجة واحدة بس في ال Class Abstract يبقي ال Class كله لازم يبقي Abstract ولازم اكتبها ]

- ![[Pasted image 20251016113821.png]]
فلازم اعمل كدا عشان احل المشكلة دي 
    `internal abstract class  Creature`
وفي الحالة دي طبعا مقدرش اعمل Object من Creature ولكن عادي يبقي معايا ref يشاور علي اي child 
من Creature 
وخلي بالك لازم لو انا child اعمل ل Method الي عند ال parent اعملها Override واحطلها Implementation طب مش هعمل ده يبقي انت كمان تبقي abstract بقا واخلي ال method عندي abstract يعني لازم احطها كدا كدا 
![[Pasted image 20251016114502.png]]
عشان انا Is a فلازم ابقي زي ال Parent مش Parent الا حتة ممكن اه ازود حاجات عن ال parent لكن معايا كل حاجة منه 

- ال Struct وال Enum وارثين من Class اسمه Value Type وهو وارث من class Object الي هو وارث منه كل حاجة في اللغة اصلا 
ف اصلا لازم كل ال datatypes الي في لغة ال C# سواء Keyword او Built In او انا عملتها ف الاخر بيورثوا من Base Class واحد في اللغة الي هو __Object__ 
طب ليه اصلا اتعمل كدا 
- ف اولا عشان لقوا ان اي data type مهما كانت ايه عملت منها Variable لازم يبقي في بعض ال Functionality الي لازم اكيد هتستخدمها ف ممنوع عليا انا اني اقدر اورث Struct من اي حاجة لكن ده بيحصل عادي عشان ال Struct بيورث اصلا من ال Class Object 
ف اقدر اعمل كدا دلوقتي 
        `Object obj = new Human();` 
فهل هذا يجوز طبعا يجوز 
طبعا اكيد class Object مش Abstract 
- في حاجة كدا اسمها partial Class دي عبارة عن ايه اني اقدر اقسم تعريف ال class علي اكثر من Physical File طب ليه ممكن اعمل كدا عشان ال class كبير عايز اعمل تنظيم للكود ف الاحسن افصلهم يعني وبعمل ده ازاي بكتب في كل file فيهم ال Keyword partial 
- زي كدا بالظبط 
    `internal partial class Creature`
	طب ايه بقا ال Functionality الي موجودة في class Object 
	اولا fun Equals دي بتعمل ايه بقا  اكيد بتقارن 2 Object ببعض 
        `public virtual bool Equals(object? obj)`
وهي fun مهمة هحتاجها كتير جدا 
ازاي بتقارن بين  2 Object بيهم ازاي   `h1.Equals(h2)` فانت كدا بتقارن هنا ايه ref ب ref  وهي طبعا اهي زي مانت شايف مش abstract وهي virtual  فقدر اعملها override واغير ال ref ب ref ده او اعمل اي حاجة زي مانا عايز 
![[Pasted image 20251024192304.png]]
طب انا هنا مش عارف اصلا اقارن this age ب obj age ليه عشان هنا obj عبارة عن object ف مش شايف غير Object بس مش شايف age بتاعت human طب الحل ايه بقا اني اعمل Casting 
ازاي اني اعمل كدا 
`Human h = (Human)obj;`
`return this.age == h.age;`
- وانا مقدرش اغير ال object اخليها human مثلا الي في ال input parameter عشان ده signature لازم احافظ عليه وانا بعمل override 
ممكن يحصل مشكلة بدل مثلا ما ابعت لل fun Equals ابعتلها object بعت 100 هل ال Compiler هيعترض لا اكيد طب ليه عشان ال int وارث من class Object الكبير ولكن في ال runtime هيضرب في وشي 
ف حل ده اصلا اني اعمل ايه بقا في 3 حلول اول حل اني handle ال Exception وده مش افضل حل علي مستوي ال Performance يعني 
طب ايه الحلين الاخرين الكويسين هما 2 operator هستخدمهم واحد اسمه _as_ والاخر _is_ 
        `Human h = obj as Human;` 
ف السطر ده بيحاول فيه يعمل عمليه casting ل obj ل Human فلو عملية ال Casting فشلت مش بيرمي Exception في دي ميزة كويسة يعني طب هيعمل ايه هيخلي ال ref الي هو h ب null ف مش يضرب معاك لو عملية ال Casting فشلت ينجم ف طبعا بردو بعد السطر ده لازم  check اني اقول هل ال h مش بتساوي null 
طب الطريقة الثانية ايه بقا اني استخدم ال is 
 `if (obj is Human) {` 
     `Human h = (Human)obj;`
     `return this.age == h.age;`   
 `}`
 `return false;`
- فانا ب check الاول هل هو Human ولا لا وبعدين بقا لو اه اعمل casting وبعدين اقارن 
عملية ال casting ممكن تتتعمل ازاي بطريقتين دول 
-      `Human h = (Human)obj;` 
-      `Human h = obj as Human;` 
والتانية هي الطريقة الافضل خلي بالك 
في بقا طريقة افضل من دول اني اعمل casting & Check في نفس الوقت في سطر واحد وبعرف ال Variable بتاع ال Casting وانا معدي كدا في ال Runtime 
ازاي ده ي اخي 
`if(obj is Human h)`
`{`
    `return this.age == h.age;`
`}`

`if(obj is Human h)` === `if (obj is Human) {` 
                     `Human h = (Human)obj;`
الاكثر استخدام هي ال Fun Equals عن ال operator == الي بقارن بيه بردو فهي ال Standard 
ف مثلا بقا انا عامل override علي == وبردو علي fun Equals وال2 مخليهم يقارنوا data مش ref ب ref طب ايه الحل لو عايز حاجة اخري تخليني اقدر اقارن ref ب ref بدل data ب data ف Microsoft مشكورة عملتلك يعم 2 static fun يقارنو ref ب ref 
## أولًا: دالة `ReferenceEquals()`

`public static bool ReferenceEquals(object? objA, object? objB) {     return objA == objB; }`

###  المعنى:

- بتقارن **العنوان في الذاكرة (memory reference)** بين الكائنين.
    
- لو الاتنين بيشاوروا على نفس الكائن → ترجع `true`.
    
- حتى لو الكائنين **قيمهم متطابقة** لكن في مكانين مختلفين في الذاكرة → ترجع `false`.
 يعني باختصار > `ReferenceEquals()` = "هل الاتنين نفس **المكان في الذاكرة**؟" بس كدا 

##  ثانيًا: دالة `Equals()`

`public static bool Equals(object? objA, object? objB) {  
`if (objA == objB)` 
`return true;`    
`if (objA == null || objB == null)` 
`return false;`   
`return objA.Equals(objB);` 
`}`

###  المعنى:

- بتعمل مقارنة **منطقية (Logical Equality)** مش بالضرورة نفس المرجع.
    
- يعني بتسأل: “هل الكائنين **قيمهم متساوية** حسب تعريف الكلاس؟”
    
- بتنادي على الدالة `Equals()` الخاصة بكل كائن (اللي ممكن تكون override).
يعني هي بتقارن data او ref علي حسب ال Equals معمول لها Override ولا لا 

ال Fun الاخري المهمة الي بتبقي مهمة في استخدامها في كل ال datatypes عشان كدا اتحطت في Class Object وهي ال ToString() دي بتعمل ايه وفايدتها ايه باختصار هي بتعرض Description عن اي Object من اي Class عشان اعرف ايه ال namespace الي هو فيه وايه ايضا ال Class فهي بترجع String عن Descriptin عن ال Object الي معايا وال Fun مش abstract هي لها Implementation بس تقدر تغير فيه عشان هي virtual 
ف ده بقا الي بيتعرض في ال Console لو كتبت كدا by default                `Console.WriteLine(h1.ToString());`
![[Pasted image 20251025172432.png]]
السطر ده بردو شبة ال فوق           ``  Console.WriteLine(h1);
عشان في Overload لل Writeline بتاخذ object ف ال Implementation بتاعها من جوا انه بيطبع ال obj ده بيطبع ايه فيه بينده بردو ال ToString بتاعتة 

ال Fun الاخري بقا هي Get Type وهي بترجع حاجة من النوع Class Type 
في بعض الاوقات بنحتاج نعمل حاجة مهمة جدا وهي اسمها _reverse engineering_ لل Object طب ليه او _Reflection_ العادي اننا بيبقي معانا class ونعمل منه Object ف هيحصل العكس بقا في ال Runtime معايا ال Object وهجيب ال Class الي جاي منه بمعلوماتة بقا اسمه وال Fields بتاعتة وهكذا ومين ال public ومين Private طب ال Class ده وارث من مين كدا بقا وكل ده بيحصل خلي بالك في ال Runtime 
`public extern Type GetType();`

- الكلمة `extern` معناها إن **تنفيذ الدالة موجود داخل CLR** (يعني جوّه الـ runtime نفسه مش مكتوب بـ C#).
    
- `Type` هو كلاس موجود في الـ namespace `System`،  
    بيمثل **معلومات عن نوع (type) الكائن** اللي انت بتتعامل معاه.

---
## وظيفة `GetType()`

ببساطة:

> بتجيبلك **النوع الحقيقي (runtime type)** للكائن اللي انت ماسكه.

يعني لو عندك متغير من نوع `object`، بس فعليًا جوّاه كائن من نوع `string`،  
`GetType()` هتقولك “ده String” مش “Object”.
#EX 
`int num = 10;`
`string text = "Hi";`
`double d = 5.5;`

`Console.WriteLine(num.GetType());   // System.Int32`
`Console.WriteLine(text.GetType());  // System.String`
`Console.WriteLine(d.GetType());     // System.Double`

ده مثال بسيط جدا هو بيعمل ايه لكن هو بيستخدم مع ال Objects اكثر وبطرق اعقد من كدا 
مفيدة جدًا لما تتعامل مع `object` أو مع بيانات جاية من مصادر عامة (زي ملفات أو JSON).
###  Reflection (التفتيش داخل الكائن)

تقدر بعد ما تجيب الـ Type، تعرف منه معلومات زي:

- أسماء الـ properties
    
- أسماء الـ methods
    
- الـ namespace
    
- الـ base class  
    زي كده:
    

`Type t = typeof(string);  Console.WriteLine(t.FullName);       // System.String Console.WriteLine(t.Namespace);      // System Console.WriteLine(t.IsClass);        // True`
وهي اكيد مش Virtual عشان ما اخلكش تعمل Override عليها 

اخر Fun مهمة بقا في Class Object وهي 
        `public virtual int GetHashCode()`

هي فايدتها اما اجي اتعلامل مع Collections فهي عشان ليها علاقة بال hash table وال hashing algorithm 

#### Hash Table 
- ال **Hash Table** هي بنية بيانات (data structure) تُستخدم لتخزين أزواج **(Key, Value)** بحيث تقدر تحصل على القيمة بسرعة جدًا من خلال المفتاح (key).

هو خاص بانه بيخزن اي نوع من ال Collections زي مثلا Linked List فهو المهم يعني انه بيخزن اي Object او اي data Based علي حاجة اسمها hash code حتي هو ده الي بيسرش بيه علي اي data عايز تعملها reterive 
هو اكنه Id بسرش بيه كدا ف ده طبعا ممكن يخلي سرعة ال Search توصل ل O(1) فهو لو انت الي بيت Implement ال Hash table دي بايدك هيبقي صعب تضمن ان ال Hash code ده مايكررش وده بيعتمد علي ال Hash Algorithm الي انت مختارها 
- الفكرة: بدل ما تبحث في كل العناصر واحدًا واحدًا، تستخدم **دالة هاش (hash function)** تحول المفتاح إلى رقم (hash code) ثم تختار “bucket” بناء عليه وتخزن القيمة في هذا المكان.

لو انا عملت كدا 
           `h1.GetHashCode();`    
لو عايز اطبع ده هيطبع ال hash code بتاع ال Object h1 
بس خلي بالك لو معايا 2 ref بيشاورا علي نفس ال Object لما اجي اطبع ال GethashCode هيطبع هو هو واحد لل 2 
![[Pasted image 20251026220227.png]]
فعشان يتحط لاي data عايزة تتخزن في ال Collection لازم تعدي الاول علي ال Hash Fun عشان تعملها hash code عشان تشوف هتتخزن فين بالظبط في ال Collection وبردو ال Collection اصلا بيبقي عبارة عن مجموعة من ال Buckets وكل Bucket او Index بشاور علي Linked List 
لفهم جيد، اتخيل الجدول كـ مصفوفة (array) من “buckets”. كل bucket ممكن يكون مكان واحد أو يحتوي على قائمة (linked list) إذا حصل تصادم.
طب التصادم ده اصلا الي بينتج عنه ان 2 او اكثر من data تخزن في نفس ال Bucket 
### التصادم (Collision) كيف تُعالج؟

- ال **Separate Chaining**: كل bucket يحتوي على قائمة (أو بنية مشابهة) من العناصر التي حصل لها نفس index.
    
- ال **Open Addressing**: إذا كان الباكت مش فارغ، تبحث في مواقع أخرى (مثلاً باقية +1، +2، …) حتى تجد bucket فارغ.

### 🔹 إعادة التوزيع (Rehash / Resize)

عندما يصبح عدد العناصر كبيرًا مقارنة بعدد الباكتس (نسبة التحميل load factor) —  
مثلاً لو لديك 1000 عنصر في جدول يحتوي على 128 bucket → التصادمات ستزيد → الأداء يضعف.

فالحل: تنشئ جدول أكبر (مثلاً 256 bucket) ثم **تعيد توزيع** كل العناصر (تحسب hash و bucket جديد لكل عنصر) → هذا يسمى rehashing.

### اخر بقا Fun وهي Member Wise Clone دي بقا بتنيل ايه ؟ 
وهي بترجع نسخة طبق الاص من ال Current Object ف استخدمها ليه عشان Copy Object جديد من قديم 

        protected unsafe object MemberwiseClone()
فطبعا هي معمولة ليه اصلا عشان انا لما اكون عايز اعمل ref جديد يشاور علي object جديد ها ركز في الكلام بس يكون نسخة طبق الاصل ل object اخر هو موجود بالفعل بنفس ال data بتاعتة بكل حاجة حتي ال Fields ال private ف في كل باني اعمل بقا Object بطريقة العادية واقعد اساوي كل field فده طبعا مش Best Practice ولان اصلا كمان في data Private ف عشان كدا هي اتعملت طب هي بقا اصلا فيها مشكلة وهي ايه 
انها اصلا    _Protected_ طب هندها ازاي من برا في ال Main يعني 
- طب هي ليه Protected مش Public عشام مشكلة ال deep Copy في ال ref Type بيحصل فيهم مشاكل لو جوا ال Class في filed يعني Object ف انا بقا الي ابقي صاحب القرار اوفر الامكانية دي لبرا ولا لا 
فده الي انا هعمله وقتها لوا انا عايز اوفر ال clone من برا 
`public Human Clone()`
`{`
    `return (Human)this.MemberwiseClone();`
`}
فهنا انا بعمل Shallow Copy فقط لكن بقا لو في Ref type داخل ال class وعايز اعمل Clone وقتها بقا هعمل deep Copy وحوارات سيادتك 
ال Keyword Extern & unsafe دول بيستخدموا في ال unmanaged code 
_________________________
[[C_Sharp/Day4|Day4]]


