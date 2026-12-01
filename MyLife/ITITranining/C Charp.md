#### Property => special type of function  
هي بتحسن ال readability 
بتبان داخل ال class علي انها function اقدر اكتب فيها الي انا عايزو واعمل اي validation او busniess logic علي ال variable ده وخارج الclass بتبان عليانها Variable عادي اقدر اكسسه بشكل direct 
علي المستوي ال logic ساعات بتلاقي ان في functionality مش اساسة داخا class معين زي مثلا set & get salary هل دي حاجة اساسية ك logic لا فان مثلا الاهم اني الاقي function attend او الغياب كدا بقا بمعني اكثر لو انا مش عامل اي busniess logic ورا ال variable salary ده او validation يعني هل كنت عملت ال method get or set او كان هيبقي ليهم وجود الاجابة اكيد لا ففي ساعات زي ماقولت يبقي في variables مش مشضظر اعملهم method get & set لانهم مش بيعبروا عن functionality علي مستوي ال logic related لل class employee انت بس اضطريت تحطها عشان تقدر ت access ال private variable فالمفروض اصلا انا متوقع الاقي لل salary دي variable مش functions 
ف جماعة Microsoft لقو حل لده انهم يعملوا حاجة تبان لل user خارج ال class field or variable عادي ويقدر ياكسيسها بشكل direct وتبان لل developer داخل ال class علي انها function يقدر يكتب فيها ويعمل علي ال variable ده اي busniess logic او validation  وهي بديل لل function get & set الي كنت بعملهم لل private variable ف بداخلها هكتب keyword set & get والكود الي عايز اكتبة هيبقي within ال two keywords دول والكود الي هيبقي داخل keyword get هينفذ واكتبة في حالة اني عايز اعمل get لل variable ده ونفس الكلام في ال keyword set 

 `Employee e =new Employee(10);`
 `e.Salary = 1000;// here compiler excute` 
 `//  property داخل ال set الجزء بتاع ال` 
 وزيها بردو في ال get ال compiler هيروح ي execute  الجزء بتاع ال get بدل ال property 
 وعادي في ال property ما اعملش get او set يعني ممكن اعمل get بس وممكن اعمل set بس وممكن ماعملش ال 2 وممكن اصلا كمان اخلي ال get وال set الي بداخل ال property تكون private لاي واحدة منهم مثلا 
 - لو عندي بقا variable مش عليه اي restriction او قيود يعني ففي رأي هيقول اني اخليه public  فكده الحالة دي هقدر اعمله اكسيس من اي حتة في بشكل مباشر 
 والرأي الاخر بقا هيقول ايه اني اعمله property بت set & get فقط بدون اي business logic 
 اني اكتبلة الكود ده يعني 
 `public int Salary`
 `{`
     `get`
     `{`
         `return salary;`
     `}`
     `set`
     `{`
         `salary = value;`
     `}`
 `}`
 ف الافضل طبعا اني اعمل ال property لان ممكن بعد كده يحصل اي restriction علي variable ده وابقي عايز اعمله private واعمله set & get 
 ف اتعمل بعد كدا حاجة اسمها auto implemented property يعني ال compiler هيعملها implementation نيابة عنك ازاي يعني 
 اولا مش عايزك تعمل ويعم ال backend filed  وتستخدة داخل ال property يعم 
 ف تعريفها بدل  مكان شبة الشكل المعقد الي فوق ده بقا كدا 
         `public int salary {  get; set; }`     auto implemented property 
         يعني ال compiler هيعملها auto implementation 
         يبقي هي بس معمولة لما يكون ال filed ده مش محتاج اعمله set & get حاليا ومش عليه اي restriction حاليا واول بقا ما ابقي عايز اعمل عليه business logic او validation ف همسح ال  auto implemented property دي واول الي كانت معمولة واعمل ال private field بايدي وكل حاجة بايدي بقا ومن هنا ورايح هنعمل ايه  _auto implemented property
         

- ولما ما استخدمش ال  auto implemented property واستخدم العادية مش لازم دايما يبقي عندي backend filed 
________
##### Interface => Contract بين الي هينشأه والي هيستخدمه 

- يعني لما class او struct  يعمل implement لواجهة (interface)، هو **مجبَر يطبّق كل الدوال اللي موجودة فيها**.

ببقي عايز اطب ال Generization لما تكون ال classes not related ببعض يعني مش من نفس ال Domain 
زمان لو عايز انفذ Fun معينة علي اكثر من class مختلف كنت بطبق concept Polymorphism عشان استخدم fun واحدة تشتغل مع كله ب implementation مختلفة وده كنت اقدر اعمله امتي لو كل ال classes دي بتورث من نفس ال parent Class لكن طب لو لا وهما اصلا مالهمش دعوة ببعض اعمل ايه ف الحالة دي 
- فلما يكون بقا في كذا class مش جاين من نفس ال domain او نفس ال busniess يبقي مستحيل يورثوا من نفس ال class 
- يبقي نطلع بحاجة هنا ان مثلا الراديو بيكلم والشخص بيكلم هل كدا يعني انهم جاين من domain واحد لا بردو العربية بتتحرك والشخص بيتحرك هل كده انتوا الاتنين جاين من class واحد بردو لا 
- يبقي مش كل لما نلاقي بعض ال classes مشتركين في بعض الصفات و action نترجم ده انه علاقة inheritance 
_______________
-  الشروط الي بتبقي داخل ال Interface الي اي حد هيستخدمة او Implement ال Interface لازم ينفذها كلها بتبقي عبارة عن ايه _مجموعة من ال Methods & Properties_ ماينفعش اكتب fields يعني variable يعني و by default كل ال funs الي في ال Interface is Abstract Methods يبقي مكتوب لها ال Signature بس من غير اي body ومش بكتب قبلها كلمة Abstract لانها by default كده و by default بردو هي مالهاش body وايضا المفروض ماحطش قبلها اي access modifiers  بس ضفوها جديدة مش عارف ليه الان هنعرف قريب 
- واول ما implement Interface معين لازم ابقي كاتب كل حاجة فيه بنفذها بنفس ال Signature بالظبط يعني لو لقيت function هي public ,ومش بترجع حاجة لازم يبقي عندي نفس ال function نفس الاسم تكون public بردو نوعها void بردو انها مش بترجع حاجة يعني كل حاجة بالظبط هو الاختلاف فاني بحط بقا implementation علي مزاجي لل method دي 
- ما اقدرش اعمل object من Interface لكن ينفع اعمل object من class بي implement ال interface ده واشاور عليه ب ref من ال interface ده 
- لو في class بيورث من ال class بي implement ال interface هيبقي هو كمان بردو اكنه بي implement ال interface عادي جدا 
____________
يبقي ال Interface هو contract بين الي عمله creation وبين ال هيستخدمة او هيعمله implement 
وبلجأ لل interface لما احب اعمل generaization مابين classes مش related ببعض علي مستوي ال bussniss او مش من نفس ال domain  

____________
ايه الفرق بين ال Interface & abstract class 
- ال Interface لازم كل الmembers الي فيه abstract 
- لما Implement Interface لازم اعمل Implementation لكل حاجة فيه 
- ال abstract class مش لازمة كل ال members تكون abstract 
- ال abstract class مش لازم Implementation كل حاجة فيه عادي 
- ان بعمل ال interface لما يكون ال classes الي عايزهم ينفذوا function معينة هما مش related لنفس ال bussniss 
- لكن ال abstract class لما يكونوا كلهم وارثين منه 
____________
ال class الواحد يقدر ي implement اكثر من Interface وده مش معناه انه بديل ل multiple inheritance ليه عشان ده concept وده concept اخر 
-  ينفع Interface ي Inherit من Interface اخر اه وهنا بنسمي العلاقة دي inheritance وممكن بردو ي Inherit من اكثر من interface 
________________

ConsoleKeyInfo => Struct 
- - له ثلاث خواص مهمة:

 ال `Key` → قيمة من نوع `ConsoleKey` (مثلاً `ConsoleKey.Enter`, `ConsoleKey.A`, `ConsoleKey.LeftArrow`).
 ال `KeyChar` → الحرف الناتج عن الضغطة (مثلاً `'a'`, `'\r'` للـ Enter).
ال `Modifiers` → بتعبر عن المفاتيح المرافقة (Ctrl, Alt, Shift) من نوع `ConsoleModifiers`.

    ConsoleKeyInfo k; 
كدا انا عملت Variable من ال Struct ده حلو فهو بقا جواه 3 Variable بقا الي هما `Key` نفسه هو من نوع حاجة اسمها ConsoleKey 
ف عشان كدا لما اجي Check عليه مثلا هعمل كدا 
    `if(key.Key ==ConsoleKey.Spacebar)`
فيه حرفيا حروف ال Keyboard كلها  حتي ال arrow عشان اقدر Check هل هو داس علي انهو او هو داس علي الصح الي قايلو عليه ولا لا وحتي اقدر اطبعة اصلا 
باني اعمل كدا 
    `Console.WriteLine(key.Key);`  
فمثلا ضغط علي حرف ال f فهلاقية يطبعلي حرف ال F ولو space هلاقية يقولي Spacebar ولو enter هيطبعلي enter حتي ال arrow هيطبعلي right arrow او top وهكذا 
يبقي احنا عندا اصلا Struct الي هو ConsoleKeyInfo بنعمل منعه Variable فهو جواه 3 انواع ن ال Variable اهمهم ال Key الي من نوع ConsoleKey وده enum بقا اصلا وجواه كل ال keys الي في ال Keyboard 
- في بقا جواه ايضا ال KeyChar ده  check بيه من خلال string بقا هو بي check علي حروف فقط واقدر لما اطبع اطبع حروف فقط زي ما هي capital او small لكن اي Key اخر في ال Keyboard هتطبعلي line empty 
    `if(key.KeyChar =='g')`

- فانا ه check علي ال char الي دخل زي الكود الي فوق كدا وال capital وال small تفرق هنا بقا 
- ممكن من خلاله check for enter كدا   =>    `if(key.KeyChar =='\r')`  وال space كدا 
- `if(key.KeyChar ==' ')` // Check for Space 
في بقا لو انا عايزو يضغط control + حرف او اي حاجة او alt + اي حاجة او shift + اي حاجة يبقي هنا هستخدم ايه بقا Modifiers 
`Console.WriteLine(key.Modifiers);`

`if(key.Modifiers == ConsoleModifiers.Alt)`
- فلو دوست alt هنا + اي حرف هيخش عادي 

`Console.ReadKey(bool intercept)`: 
- - الوسيط `true` يعني **ممنوع طباعة** المفتاح على الشاشة (intercept) — يعني لو ضغطت `a`، مش هتشوفه يظهر في الكونسول.
        
    - لو حطيته `false`، المفتاح بطلع على الشاشة automatiquement. 

- ال `key.Key` — استخدمها لما تهتم بنوع المفتاح (Enter, Escape, Arrow, F1..F12).
    
- ال `key.KeyChar` — لما محتاج الحرف نفسه (مثلاً إدخال نص أو رقم).
    
- ال `key.Modifiers` — لما تستخدم اختصارات مثل `Ctrl+C` أو `Shift+Tab`.
    

#EX 
`if (key.Key == ConsoleKey.Enter) { /* نفّذ أمر */ }`

`if (key.Modifiers.HasFlag(ConsoleModifiers.Control) && key.Key == ConsoleKey.C) { /* Ctrl+C */ }`




