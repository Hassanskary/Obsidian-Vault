#### Types Datatypes
1. Value Type -> Enum & Struct 
اي variable نوعة Value type فهو شايل ال data علطول بشكل مباشر في ال Memory يعني هو في ال memory قيمتة ب 5 او Hassan كدا بقا 
- ال int وال double وال bool ومعظم ال datatypes يعني هي struct عشان كدا هي value type 
#EX 
`int x=10;`
- كدا X في ال Memory ال content بتاعة او ال Value هي عبارة عن ال 10 مباشرة 
![[Pasted image 20250825034327.png]]
- وماينفعش يبقي حاجة Value type يبقي ال value بتاعتها null ليه لان لازم يبقي لها Value هيديني Compilation error لو حطتلها Value ب Null 
- وايضا لما ابعت المتغير ده من fun to another ف by default هتتبعت by value يعني هيتعمل من ال data بتاعتة copy الي هي ال Value فقط الي هتبعت يعني يتعمل منها نسخة لكن طبعا بقا لو عايز ابعتة by ref ففي بقا keywords ارجعلها في ال session الي فاتت ينجم 👀

2. Ref Type -> Class 
يعني ايه بقا ref هو عبارة عن variable محتواه او ال value بتاعتة في ال Memory هي عبارة عن Address ل Object في ال Heap 

![[Pasted image 20250825035232.png]]
مش هقدر اعمل علي ال reference اي **Arithmetic Operator** 
![[Pasted image 20251006075112.png]]
اهو بص عشان ده ref 
- في ال C# ال Object دايما موجود في ال Heap ها ودايما ال Creation بتاعة هيتعمل بال Keyword New 
            Person p; // this is ref from class Person only 
يعني ايه ref من class Person يعني متغير محتواه او ال value بتاعتة هتبقي عنوان ل Object من class Person او اي حاجة child منه فقط 
ال object الي بيتعمل في ال Heap بيبقي مالهوش اسم ها هو بس ببقي عامل لل ref الي شايل عنوانة في ال stack اسم 
 ف ال ref هو شايل عنوان ال object وال object هو الي شايل ال data 
اقدر اغمل لل ref type initialize ب null بس ما اقدرش اعمل دة من data value type زي ما قولنا 
- اي local variable ممكن يكون ref او value  
- ولما بنعمل copy بيتنسخ العنوان، يعني أكتر من متغير ممكن يشاوروا على نفس object ف ال data في الحالة دي هتتاثر لما اغير فيها من fun اخري لاني ببعت ال address بتاع variable او ال object 
![[Pasted image 20251006080604.png]]
دي طبعا غلط وهيديني في ال Runtime Exception طب ليه لان ال ref مش بيشاور علي object اصلا 
ف خلي بالك في ال Runtime بنشوف بقا ال ref ده بيشاور علي object ولا لا ونوعة ايوا وكدا 
طب لو عملت كدا 
![[Pasted image 20251006081613.png]]
 - هل هذا يجوز طبعا يجوز طب معناه ايه بقا 
 معناه ان p ساب ال object الي كان بيشاور عليه وبقا بيشاور علي ال object الي بيشاور عليه p2 وهما ال 2 بقوا بيشاوروا علي نفس ال object طب في الحالة دي هيحصل ايه يعني كدا ال object الي كان بيشاور عليه p محدش بيشاور عليه وبقا unreachable ف عمك وعمي Garbage Collector ه detect ده ويروح مسحهولك ومنضفهولك من ال heap ويموتة يعم  
 - ملحوظة مهمة مقدرش ابعت ال Object نفسه بين fun ل fun دايما ببعت ref بس اخري 
 - خلي بالك من نقطة مهمة وهي اني لو عملت كدا 
 - `static void test (ref Person p)`
`{`

`}`
كدا ال p هنا هي مش ref جديد خلي بالك هتبقي واخدة عنوان ال ref الي ابعتلها من اي مكان مثلا ال main ف كدا هو هو ال reference لكن من غير Keyword ref فهتبقي P هي ref جديد وال2 هيبقوا ف اللحظة دي بيشاوروا علي نفس ال Object 
 __________
 > ال **Alias** = اسم بديل (alternative name) لمتغير أو نوع (variable or type). 

لما تعمل **ref variable**، بيبقى هو مجرد **اسم تاني** لنفس المتغير الأصلي في الذاكرة. 
`int x = 10;`
`ref int y = ref x;` 
- هنا `y` مش متغير جديد، لكنه **اسم بديل** لنفس المكان في الذاكرة اللي فيه `x`.
    
- أي تغيير في `y` بيأثر على `x` والعكس.
    
- وده اللي بنسميه **alias variable**.
## Type Alias (اسم بديل للنوع)

وده النوع اللي الناس تقصده غالبًا لما تقول "alias" في C#.  
بيتم باستخدام **`using` keyword** في أعلى الملف.
`using ProjectList = System.Collections.Generic.List<string>;` 
ف بدل ما اكتب كل شوية ال datatype الكبير ده ف ممكن اعمله alias بهنا ب Project List 
__________
### Enum 
في مشكلة ان لما مثلا عندي variable Gender فقبل وجود ال enum مثلا كنت هعمل ايه 
كنت ممكن استخدم bool مثلا طب دي علي مستوي ال Readability في زمة الله ليه طيب لان الي هيقرأ الكود مثلا هيلاقي Gender = False ايوا ده ايه male  ولا female حتي لو خليته Integer واستخدمت 0 , 1 بردو اش عرفني انت مخلي كل واحدة ايه عندك 
بردو لو خليتها string هيبقي في مشكلة في ال _Validation_ اني اش ضمني الي هيدخل القيمة يدخلها صح ومايغلطش في حرف او بدل ما يدخل الكلمة small يدخلها capital وموال سيادتك
ف هي المشكلة الاساسية في ال readability وايضا لو حد قرأ ال class بتاعك وانت عمله integer او bool هو مش عارف كل نوع المفروض ال Value بتاعتة بكام انت عاملها 
- ف هنا بقا جيه حل ال `Enum`  فهي عبارة عن Datatype لمجموعة من ال Constant Values 
ف تعريفة هو list of constant values  
يعني انا لو كتبت كدا ده معناه ايه 
`enum Gender`
`{`
`}`
اني ب Create datatype new نوعة Gender 
طب عايز بقا احط فيها ال list of values ال constant ف هعمل كدا 
`enum Gender`
`{`
    `male,`
    `female,`
`}`
دي معناها اني عندي constant variables اسمه male و female و by default لو ما ادتهمش value هو بيدي لل male =0 وال female هتبقي ب 1 ولو في اخر هيبقي ب 2 وهذا لكن عادي انا ممكن اديهم Value 
![[Pasted image 20251006133655.png]]
يعني اهو ممكن اعمل كدا في الحالة دي by default ايضا ال female هيبقي ب 11 الا بقا لو انا اديتة قيمة اخري بأيدي 
'طب عايز اعمل بقا variable من Gender ده 
    `Gender g;`
- ف g هنا مش معناها ان g تجتوي علي كل ال values الي في gender لا هي هتبقي ليها value واحدة منهم بس لحد الان هي مالهاش 
- ![[Pasted image 20251006134216.png]]
كدا بقا حليت مشكلة ال readability وال g الان يعتبر ب 1 وفي ال memory في الاخر ب represent ده في الاخر ب integer الي هي ب 1 ف ده بيحصله convert في ال Runtime 
ف الميزة اني بتعامل مع اسماء ال constant وال Value بتبقي integer 
وال Values الي بحطها للاسماء المتغيرات داخل ال enum لازم تكون integer فقط ها 
ممكن اعمل Check علي ال enum عادي جدا 
الميزة الحلوة كمان لما اعمل كدا             `Console.WriteLine(p.type`); اني بطبع ال type الي من نوع enum هيطبع اسم ال variable مش ال value ال 0 او 1 مثلا في دي بردو readability في ال Console لل Enduser طب لو عايزها تتطبع int هعمل casting بقا 
-             `Gender g3 = (Gender)16;`
في الكود ده انا ب add value بس هي مش موجودة في ال enum اصلا فهل ده هيعدي اه هيعدي عادي 
طب ليه عدا بقا ولكن بقا لما اجي اطبع g3 دي هيطبع 16 عشان مالقاش قيمة مقابلة ليها اصلا 
- طب هو ليه اصلا قبل ان ال value دي تتحزن وايضا كمان اتخزنت في ال memory عادي ك Physically عشان قولنا ان ال enum بت  represent ب integer واهو هي 15 
- طب logically ليه بقا 
لأن ببساطة:

- الـ `enum` مبني على **int** (زي ما قلنا).
    
- فـ `(Gender)16` معناها: “خد الرقم 16 واعتبره كأنه من نوع `Gender`”.
    
- والـ compiler يسمح بده لأن التحويل (cast) من **int → enum** **مسموح صراحةً (explicit cast)**.
تعالي نروح في حتة تانية اخري بقا شوية وهي ايه ؟ 
اني مثلا ساعات ك business احتاج اني يبقي ليه 2 values من ال Enumeration مش value واحدة او 3 كمان زي ايه كدا 
`enum Weather{`
    `normal =1,`
    `sunny=2,`
    `Windy=4,`
    `rainy=8`
`}` 
ممكن اليوم انهارة اقول عليه هو rainy & windy صح ؟ مش لازم value واحدو وغيرو بقا من الامثلة 
ف هل نقدر تعمل ده في ال Enumeration اه عادي طب ازاي بقا 
طب ازاي اقدر اخلي ال Variable الي هعملة من ال Enumeration يقدر يشيل 2 state او اكثر 
ك Implementation اعمل ده ازاي باستخدام _|_  
            `Weather todayWeather = Weather.Windy  |  Weather.rainy;`
- كل logic كدا الان ال `todayWeather` ده Windy & Rainy  ولما اجي اطبعة علي ال Console هيطبع 12 عشان جمع بين الرقمين
ال | ال _bit wise or_ بتعمل ايه اولا بتحول ال values الي عايز تعمل بينهم combine وتحولهم ل binary ثم تعمل بينهم or لكل digit 
- وخلي بالك بردو من اسباب انه قبل ايضا رقم مش موجود داخل ال Enumeration زي ال 16 عشان جايز ال value دي تبقي ناتج ل 2 state او اكثر في ال Enumeration 
#EX 
`if(todayWeather == Weather.Windy)`
`{`
    `Console.WriteLine("yes");`
`}`
طبعا لو عملت حاجة زي كدا اني check علي ال value ب Windy ولا لا اكيد مش هيخش داخل ال if لان ال value مش windy بس وغير كدا قولنا ان ده بي Map علي integer وهي ب 12 اصلا ف مش Value داخل ال Enumeration دي ناتج ل 2 state 
- خلي بالك في مشكلة بقا في موضوع ال Combine ده وهو ايه ان مثلا انا افرض عندي value اخري ب 12 اسمها Cloudy ومديها 12 المشكلة هنا بردو ان ناتج ال | هيبقي 12 بردو ف لما اجي اطبع ال value هيقولي ب Cloudy وهو مش كدا ف معني كدا لازم اخد بالي جدا وانا بحط ال Values واركز في ال Combine كمان الي بينهم عشان مايحصلش اي Confilict 
- والمشكلة ما اقدرش اهندل ده ليه لان ممكن ك logic عندي في ال business ان لو حصل combine بين مثلا 2 state الناتج هيبقي حاجة اخري موجودة بالفعل في ال Enumeration 
- طب اضمن ازاي ان مهما اعمل Combine الرقم مش هياخد value موجودة في Enumeration 
في طريقة اني اختار رقم يبقي اكبر من مجموع الارقام الي قبليه او اني اختار رقم يبقي فيه digit واحدة بس هي الي ب 1 زي ايه ال 1 و 2 و 4 و8 و16و32 و64 وهكذا بقا دي افضل ارقام اختارها 
فخلي بقا في المثال اخدناه ب 16 لل Cloudy 
- هل في طريقة اقدر اخلية بدل ما يتبعلي رقم int لل Combine بين اكثر من value يتبع ال value ك string مش رقم ف عشان اقدر اعمل ده استخدم ال _Attribute_  الي هو ايه بقا [Flags]  ده هكتبة فوق ال Enumeration زي كدا 
   `[Flags]`
   `enum Weather{`
       `normal=1,`
       `sunny=2,`
       `}`  
ال result هتطبع كدا في ال Console 
`Windy, rainy`  
ال Flags بتبعت معلومة لل Console Write Line ان خلي بالك ممكن يحصل or بين 2 Value مثلا ف بتبعتلة كل ال values فهو بي map ل string بقا مش ارقام 
طب لو انا عايز check علي Variable بيحتوي علي اكثر من Value هعمل كدا 
    `if (todayWeather == (Weather.rainy | Weather.Windy))` 
 - بس في حاجة انا هنا ب check هل بيحتوي علي القيمتين مع بعض ولا لا طب لو انا بقا عايز check هل هو فيه Rainy بس او Windy بس اعمل ايه 
لو استخدمنا الطريقة الي عملناها في وضع ال values هيبقي في حل اني لو عملت & مع ال todayWeather هيطلع الي بعمل معاها ال & اديني مثال 
 `if ((todayWeather & Weather.rainy) == Weather.rainy)`
   `{`
       `Console.WriteLine("yess");`
   `}`
هتطلع 0 لو ال value مش موجودة وانا ب check عليها يعني 
- لو عايز اغير ال datatype بتاعت ال Enumeration بدل integer عايز حاجة من مشتقاتها يعني تبقي Long مثلا هعمل ايه كدا 🤙
    `enum Color : long`

ف ال Enum مهمة اوي خلي بالك ها هتحتاج تستخدمها كتير جدا بشكل اساسي في برنامجك وال app بتاعك 

Tip -> نصيحة 
Trim -> تقليم 
___________________

الـ **Access Modifiers** من أهم المفاهيم في الـ C# لأنها بتتحكم في **نطاق الوصول (Accessibility Scope)** لأي **class, method, property, field, constructor... إلخ** 
## ثانياً: أنواع الـ Access Modifiers في C#

| Modifier               | الوصول من داخل نفس الـ Class | الوصول من نفس الـ Assembly | الوصول من Class مشتقة (Derived) | الوصول من أي مكان (Outside) |
| ---------------------- | ---------------------------- | -------------------------- | ------------------------------- | --------------------------- |
| **private**            | ✅                            | ❌                          | ❌                               | ❌                           |
| **protected**          | ✅                            | ❌                          | ✅                               | ❌                           |
| **internal**           | ✅                            | ✅                          | ✅ (لو داخل نفس الـ Assembly)    | ❌                           |
| **protected internal** | ✅                            | ✅                          | ✅                               | ❌                           |
| **private protected**  | ✅                            | ❌                          | ✅ (بس في نفس الـ Assembly)      | ❌                           |
| **public**             | ✅                            | ✅                          | ✅                               | ✅                           |
###  `internal`

- معناه إن العنصر متاح **لكل الكلاسات داخل نفس الـ assembly** (يعني نفس المشروع).
    
- لكن مش متاح في مشروع تاني (لو عملت reference للـ DLL مثلًا).

> `protected` = متاح للوريث فقط، حتى لو في Assembly تاني. 
`protected` = الوريث فقط
`protected internal` = الوريث + أي كود في نفس المشروع يعني ممكن في كلاس اخر مش وارث اصلا وياخد اوبجيكت من الكلاس ويشوف الداتا عادي وهو اصلا مش وارث منه 


## `private protected`

> 🔹 هو مزيج من `private` + `protected` (تمت إضافته في C# 7.2).

يعني:

- متاح في **الكلاس نفسه** ✅
    
- ومتاحة في **الكلاسات الوريثة** ✅
    
- **لكن فقط داخل نفس الـ Assembly** ❌ (مش لو الوريث في مشروع تاني)

- `protected internal` = مفتوح شوي أكتر (الوريث + أي كود في نفس المشروع)
    
- `private protected` = أضيق (الوريث بس، وداخل نفس المشروع فقط)  



ازاي ابقي معرف variable مش static و constant واقدر استخدمة داخل ال static main -> _سيرش_
اولا لو انا عايز استخدم متغير عادي داخل ال static main لازم اولا اعمل object from class program عشان اقدر اوصل لل variable ده داخل static method 
 `Program p = new Program();`
`p.l =10;`
طب لو عايزه يخص الكلاس كله مش object معين:   تخلي المتغير static فهتعرفة برا ال method main ب static وتقدر بقا تتعامل معاة بشكل direct في ال main من غير بقا ولا تعمل object والكلام ده 

طب لما اعمله Constant  ايه الي بيحصل ؟ 
**كل `const` في C# بيُعتبر ضمنيًا `static`** حتى لو ما كتبتهاش بنفسك.  
بمعنى آخر، الـ compiler بيتعامل معاها كأنك كتبت:

`static const int mm = 10;`

لكنك مش محتاج تكتب `static` لأن C# بيضيفها تلقائيًا لأي `const` في مستوى الكلاس.

### Struct 
الـ `struct` في C# هي **Value Type**  
يعني بتتخزن في الـ **stack** مش في الـ **heap**
وماينفعش فيه Inheritance يعني مقدرش اورث من Struct اخر 
 نقطة مهمة لأن **Value Types دايمًا بيكون ليها Default Initialization** لما تتعمل **بأي شكل**.
 بقا مسموح عادي انك تدي قيم لل Variable بداخل ال struct 
 ###  من C# 10 وما بعدها ✅

بقى مسموح تعمل كده تمامًا 👌

مثال صحيح الآن:

`struct Complex {     public int Real = 10;     public int Img = 5; }`

لأن الـ CLR هيعمل التالي:

1. يعمل **zero-initialize** لكل الأعضاء (`Real = 0`, `Img = 0`).
    
2. بعد كده يطبّق **initializers اللي انت كاتبها في struct** → `Img = 10`.
    
3. بعدين ينفّذ الـ constructor بتاعك:
    


How to create or Declare variable from Struct 
        `Complex c1;` 
وحصلة Create فين في ال Stack عشان هو local variable في fun main 
مثلا انا الان عملت variable من struct وهو فيه شوية variable عايز استخدمهم اهم حاجة لازم عشان اقدر اعمل console ليهم او ابعتهم من fun ل fun لازم يبقي واخدين initial variable 
`internal struct Complex`
`{`
    `public int Real;`
    `public int Img;`

`}`
دول لازم في ال main يكون واخدين values عشان اقدر استخدمهم والا ال compiler هيعترض ويطلعلي Syntax error 
- طب ال Complex ده الي فوق ال Struct هل له Constructor اجل له يعني لو انا ماعملتش Constructor ال Compiler بيعملي واحد Default الي هو Parameterless Constructor ف الاجابة نعم ف الي بيحصل ان انا لو وانا بعرف ال Variable الي من Struct معين لو ماعملتش اي call ل constructor ف هيبقي مسئوليتي انا اني اعمل initialization لكل ال members بتاعت ال Struct ده طب تعالي بقا في الي هيلغبطك 
- لو عملت كدا      =>       `Complex c1 =new Complex();` دي يجوز اه يجوز عادي طب الجملة دي في ال struct معناها ايه هي اولا غير ال class خالص ها  
اولا تعالي نمسك واحدة واحدة دي معناها ايه         `Complex c1;`   اني عملت في ال Stack عشان ده Local عملت Variable من نوع ال Struct Complex اسمه c1 ويحتوي علي 2 variable اخرين الي هما real & Img وال 2 حتي الان مش  initialization تمام يا ناس طب بقا دي `Complex c1 =new Complex();` معناها بردو كل حاجة زي الي فات بالظبط ولكن زيادة عليها انهم بقوا initialization ليه عشان وانا ب create ال variable c1 بقولو استخدم ال parameterless Constructor  وده بيعمل ايه بي set كل ال Fields الي جوا ال Struct بالقيم ال default بتاعتهم يعني حرفيا ده الي Compiler بيعملهولي بالظبط لما Call ال default constructor  
`public Complex() {`
    `Real = default;`
    `Img = default;`
`}`
- ف الاختلاف فقط هو واحد بي create Variable بيبقي ال members الي فيه مافهاش Values ف بضطر عشان اقدر استخدم ال variable الي جوا ال struct ده اعملهم initialization في ال main وواحد اخر الي بي call بقا ال constructor ال default الي بيعملهولي ال compiler بيبقي فيه بيحط initialization لكل ال members الي في ال struct ب default value 
- لو انا قررت اني هعمل My own Constructor وهو ده الي هستخدمة بدل ال Default واانا بعرف variable من ال struct في الحالة دي لازم اعمل initialization لكل ال Members الي في ال Struct داخل هذا ال Constructor ولو ماعملتش كدا طبعا ال Compiler هيعترض ده لا عادي لان بردو ببقي قادر اعرف ال variable بال struct باي طريقة يعني في ال class كان بيحصل ايه ان لو عملت my own constructor كان بيشيل او يعمل override علي ال default دلوفتي لا ال 2 بيبقوا موجودين عادي 
- في ملاحظة مهمة جدا لاحظتها من التجربة وهي هذه 
## 🧠 دلوقتي نشوف كودك:

`internal struct Complex {
    `public int Real;` 
    `public int Img;`
    `public Complex(int R)     {`
    `Real = R;`  
`}`
`}`

وبعدين:

`Complex c1 = new Complex(10);
`Console.WriteLine($"Real is : {c1.Real} Img is : {c1.Img}");`

## 💡 المفاجأة هنا:

رغم إنك **ما عيّنتش قيمة لـ `Img`** في الـ constructor،  
البرنامج اشتغل عادي و**ما طلعش Error** — و**`Img` كانت قيمتها 0**.

ليه؟ 🤔

## ✅ السبب العلمي:

C# compiler لما تكتب:

`new Complex(10);`

بيعمل الآتي تحت الغطا:

1. أولًا بيعمل **default initialization** لكل الحقول (fields) — يعني:
    
    `Real = 0; Img = 0;`
    
2. بعد كده **ينفذ الـ constructor اللي انت عرفته** ويغير اللي انت عيّنت له قيمة.  
    يعني بعد الخطوة دي:
    
    `Real = 10;  // من الـ constructor
    `Img = 0;    // من default initialization`

- ال - `new` بتعمل **تهيئة (initialization)** لكل الـ fields للقيم الافتراضية (0, false, null...) 
### ✅ اللي بيحصل فعلًا خطوة بخطوة لما تكتب:

`Complex c1 = new Complex(10);`

1. **كلمة `new`** → بتقول للـ CLR:  
    "احجز مساحة كافية في الـ **stack** (لأن `Complex` struct) لكل الـ fields بتاعتي، وابدأ حط القيم الافتراضية لكل member."
    
    - يعني `Real = 0`
        
    - و `Img = 0`
        
2. بعد كده، **الـ CLR بيشوف إن فيه constructor مخصص** (`Complex(int R)`)، فيناديه.
    
3. جوا الـ constructor، بيتنفذ الكود:
    
    `Real = R;`
    فالقيمة بتتغير من 0 إلى 10  
    أما `Img` محدش لمسها، فبتفضل على **القيمة الافتراضية اللي الـ CLR حطها (0)**.
    
4. بالتالي لما تطبع:
    
    `Console.WriteLine($"Real: {c1.Real}, Img: {c1.Img}");`
    
    النتيجة هتبقى:
    `Real: 10, Img: 0`
    

### ⚙️ لكن خُد بالك:

- الـ CLR **ما بيعملش call صريح** للـ default constructor.
    
- اللي بيعمله هو **تهيئة (zero-initialization)** قبل تنفيذ الـ constructor بتاعك.
    
- عشان كده حتى لو **مافيش constructor افتراضي أصلاً**، الكود شغال عادي جدًا.
- ## لكن السؤال المهم:

> "هل ينفع أكتب `new` لوحدها من غير Constructor بعديها؟"

الإجابة ❌ **لا، ما ينفعش**. 
## طيب إيه اللي بيخليني محتاج أكتب `new` أصلًا؟

لو ما كتبتش `new` (زي المثال ده 👇):

`Complex c2; Console.WriteLine(c2.Real);`

هيدّيك **Compile-time error**:

> ❌ Use of unassigned local variable 'c2'

لأن الـ CLR **مش بيهيّئ المتغيرات اللي على الـ stack تلقائيًا**  
غير لما تطلب منه بكلمة `new`.
`Complex c2 = new();  Equal Or == Complex c2 = new Complex();` 
###  1. الصيغة `new()` دي ظهرت في C# 9.0

ودي اسمها **"Target-typed new expressions"**  
يعني الـ compiler بيقدر **يستنتج نوع الـ object** من النوع اللي على الشمال (left side of the assignment).
- سواء عملت My own Constructor او لا هيفضل ال Default موجود عادي لاني اصلا اقدر اعمل Variable من ال Struct بدون اصلا ما call اي Constructor 
- ال struct معمول في اللغة باني استخدمة عشان ال Numeric Values عشان كدا ال integer وال double & float الحاجات دي كلها معموله struct  وزي بردو ال fraction وال Complex و ال date time والحاجات الي ببقي عايز لما ابعتهالك ابعتها by value مش address لما ابعت الحاجة By value ف بتاخد delay وبتبقي سيئة علي مستوي ال Performance 
- تقدر تعمل عادي My own Parameterless Constructor لكن مش مفضل انك تعمل ده يعني 
 `Complex c1 =new Complex(10);`
 `Complex c2 = default;`
 `c1 = c2;`
 هنا بيحصل copy ل كل ال Values الي في c2 تروح تتحط ل c1 ب bit wise copy ولكن بعد السطر الاخير ال 2 مالهمش علاقة ببعض ويكملوا بشكل منفصل لكن بقا لو عملت كدا 
 ![[Pasted image 20251011223113.png]]
 بقارن بينهم بعد ما ساويتهم ببعض ف المفروض عادي ال compiler ما يعترضش ولكن اعترض وهبقي مضطر اعمل operator overloading 
 - ال access modifer ال default لاي member سواء في Struct or Class هو _Private_ 
 لو عايز الان اعمل operator overloading علي ال + اعمله ازاي لازم اعمل Fun Static 
 وبقا اي حاجة مهما كانت static لازم عشان اعملها call لازم يبقي باسم ال datatype سواء بقا اسم Struct or Class 
 طب ال Implementation ازاي تعالي نشوف 
 this in main 
 `  Complex c3 =c1 + c2; // Equal Complex.operator+(c1,c2) 
 why this line now correct because implement this code in Struct Complex to Execute Operator Overloading
 this Static Fun for add two Complex Struct 
 `public static Complex operator + (Complex a , Complex b)`
`{`
    `Complex res;`
    `res.Real = a.Real+ b.Real;`
    `res.Img = a.Img+ b.Img;`
    `return res;`
`}`
 - سيرش عن ازاي اعمل Implicit casting ل int لحاجة Struct لل complex مثلا الي شغال عليه 
 `public static implicit operator Complex (int num)`
`{`
  `return new Complex(num);`
`}`
ف الكود ده بيخليني اعمل ايه اقدر اكتب السطر الكود ده عادي جدا             `Complex c4 = 10;` عشان هيحصل implicit casting للرقم 10 ل complex عشان ال Operator overloading الي كاتبة في ال Struct 
ف بتباعية لو عملت كدا 
        `Complex c5 = 17 + c3;` 
هلاقية شغال عادي مع اني ماعملتش fun static بتاخد 2 input parameter من integer & Complex عشان تعمل بينهم addition بس ال Compiler هيلاحظ ان في implicit casting من integer ل Complex فف ال Runtime هيحصل الاتي ان هيحصل casting لل 17 ل complex الاول ثم هيلاقي ان في addition معمولة بين two Complex فيروح عاملها ف الكود يشتغل عادي 

-  في بقا قاعدة بقا في ال C# مهمة جدا وهي لما اجي اعمل Operator overloading علي اي logical Operator زي == او اكبر من لازم لما اعمل لحاجة منهم اعمل لعكسها في نفس الوقت ماينفعش يعني اعمل __لل == بس وماعملش لل !=__ ال Compiler هيعترض علطول 
   لان ك logic اكيد مدام موفرلي طريقة مثلا لل == يبقي اكيد موفرلي طريقة لعكسها وهكذا في باقي ال logical operator  
- طب عايز اعمل Operator overloading لل postfix & prefix اعمل ده ازاي كان زمان بعمل لكل حاجة حاجة لوحدها الان لو عملت كدا اكني عملت لل 2 عادي 
`public static Complex operator ++ (Complex c)`
`{`
    `c.Real++;`
    `c.Img++;`
    `return c;`
`}`
ازاي بقا ده يقدر يشغل ال 2 في نفس الوقت -> _Search_  

#### class 
اي object من اي class هيتعمل باستخدام اي constructor حتي لو فاضي مش بيعمل حاجة ولا جواة implementation ولا ايه بياخد inputs parameters ف جميع ال members الي في ال class _هتاخد ال default values بتاعتها_ اتفقنا ان مش ال constructor اصلا الي بيعمل creation لل object ف هو بيحصل create ب keyword new وهيتحط ف ال memory وال members بتوعة هياخدوا قيم ال default قبل ما اصلا يحصل call لل constructor 
![[WhatsApp Image 2025-10-13 at 19.33.24_7143b0f3.jpg]]

لو عملت parameters constructor مش لازم اعمل initialize  لاي member عادي لان بردو ال new تعتبر هي بتحطلي default values لكل ال member قبل اصلا ما call اي constructor 
- لما تخلص ال fun وهي فيها reference بيشاور علي object هتموت بعد ما ال fun تخلص execution 

- مافيش حاجة اسمها ان عشان انا نوعي ref type يبقي هبقي ف ال heap ولو value يبقي في ال stack لا ما ref لاي class جوا ال main بيبقي local variable فهو هيبقي في ال stack عادي وال object بيبقي هو والي جواه في ال heap مع اني بيبقي جواه حاجات integer وكدا طب ما اهو دول value type بس عشان هما داخل object ف عشان كدا ف ال heap 
- ال default بتاع اي ref type هو ب null سواء بقا string or any type for class 
 اقدر بردو ادي قيم لل members الي في ال class زي ما انا عايز ك value default غير الي بيدهالي ال compiler فمثلا كدا  هذا يجوز 
 ![[Pasted image 20251013194458.png]]
 طب هنا هو ماعترضش خالص اصلا في هذا 
 ![[Pasted image 20251013195109.png]]
 ليه بقا علي عكس ال Struct ألي كنت لازم اعمل operator overloading عشان ال compiler مايتعرضش عشان باختصار هنا هو بيقارن ref ب ref وليس object ب object فهنا هو بيسال هل ال 2 بيشاورا علي نفس العنوان فلو اه عادي هيخش جوا ال if اصلا بس هو في المثال ده لا 
 فطبعا لو عايز اغير ده اني اغير ال default الي بيخليه يقارن ref ب ref وابدله ب object ب object عشان يقارن ال data الي جوا ال objects هعمل بردو _Operator Overloading_ 
 وبردو هنا بيجبرني لما اعمل علي Operator Equal عايزني اعمل لل not equal 
 
 ![[Pasted image 20251013195814.png]]
 وهنا بقا make sense اوي ليه بقا عشان هنا زي ما ال default implementation لل == هي مقارنة ref ب ref ف اكيد ال != هتبقي كدا ف زي ما هغير ال == يبقي اجباري لازم ال compiler يجبرني علي تغير ال != 
 ___________________________
 [[Day3]] 
 




 




