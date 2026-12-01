قولنا معاومة ان اي delegate بنعمله هو بيكون وارث من class اسمه Delegate ولكن ده مش بشكل مباشر يعني ايه بردو بمعني ان اولا ال classes الي بنعملها الي زي My Delegate هي وارثة من البدابة من Class اسمه _Multi Cast Delegate_ الي هو ده 
![[Pasted image 20251231192551.png]]
وهو بقا وارث من Delegate Class 
ايه الي زاد يعني من الي اتعمل ده => ان بدل ما ال Delegate الي بتعمله مخليه يشاور علي Fun واحدة نقدر نخليه يشاور علي اكثر من Fun 
ولما بنيجي ن Execute بن Execute كل ال Funs الي هو بيشاور عليها 
![[Pasted image 20251231193429.png]]
الي هيحصل هنا هو ان بدل ما كان بيشاور علي IS Even هيشاور علي IS even لكن الجديد بقا ايه اني ممكن اخليه يشاور علي ال2 نفس الوقت ازاي باني اعمل كدا احط ال pls 
![[Pasted image 20251231193626.png]]

في الحالة دي بقا ال `dellll` بقا بيشاور علي 2 Fun والي هيحصل ان IS even هتتنفذ الاول ثم ال Is positive 
طب ده بيتم ازاي بسبب اني عندي داخل ال Delegate حاجة اسمها Invocation List فدي list بتشيل كل ال Fun الي بيشاور عليها او مشتركين معاه ولما تعمل invoke بيعمل Execute لل Fun دي بترتيب الاضافة يعني الي اضاف الاول يتنفذ الاول وهكذا 
طب لو عايز اشيل Fun منهم اعمل ده ازاي ب Operator minus 
![[Pasted image 20251231195715.png]]
طب لو انا عملت كدا ال Result الي راجعة هتبقي ايه 
![[Pasted image 20251231195848.png]]
دايما هتكون لاخر Fun في ال Invocation List يعني في ال Case دي هتبقي تبع ال IS Positive 
طب السؤال هنا طب ايه لازمة ده مادام هي بت return اخر Result بس ف الحقيقة ان Multi cast Delegate هنستخدمة مع Funs مش برتجع حاجة 
- يعني مالهوش لازمة اني استخدم Multi Cast Delegate مع Funs بترجع حاجة 
وطبعا مش محتاج اقولك ان لازم في Multi Cast Delegate لازم يبقي كل ال Funs Same Signature 

you can pass method references using delegates. This is useful when you want to write flexible code where different methods can be "plugged in" to provide different behaviors.
Plugged in => توصيل 

For example, imagine you have a calculator that can perform operations on two numbers. Instead of hard-coding addition, subtraction, multiplication, and division into separate methods, you could use delegates to represent any operation that takes two numbers and returns a result.
ولانهم Same Signature 

C#

```
// Define a simple delegate that can point to methods taking two integers and returning an integer
public delegate int Calculator(int x, int y);
```

This `Calculator` delegate can hold references to any method that takes two `int` parameters and returns an `int`. 
فهي الان ممكن تكون Ref لاي Signature بياخد two input integer وبيرجع integer 

## Invoke =>استدعاء

# 🔷 ما هو Multicast Delegate؟
> **A multicast delegate is a delegate that can reference more than one method.**

#  ليه اتعمل Multicast Delegate؟ (المشكلة الأصلية)

### قبل وجوده:

لو عايز:

- تنفذ أكتر من method
    
- بنفس الترتيب
    
- لنفس الحدث أو العملية
    

كنت محتاج:

- Loop يدوي
    
- أو كود معقد
    
- أو tight coupling بين الكلاسات
    

❌ كود مش مرن  
❌ صعب التوسعة  
❌ مخالف لمبدأ **Open/Closed Principle**

# الحل: Multicast Delegate

Microsoft صممته علشان:

- Method واحدة تنفذ
    
- لكن **تنادي أكتر من subscriber**
- بدون ما تعرف هما مين
> **All delegates in C# derive from `System.MulticastDelegate`**
يعني:

- حتى لو انت مستخدم method واحدة
    
- هو داخليًا multicast
كل Delegate في C# أصلاً Multicast

## Invocation List

لما تكتب:

`Action a = Method1;`
`a += Method2;`
`a += Method3;`

الـ delegate `a` بيحتوي:

`[ Method1, Method2, Method3 ]`

ودي اسمها:

> **Invocation List**

---

## 3️⃣ التنفيذ

`a();`
يحصل:

1. Method1
2. Method2
3. Method3

 **بالترتيب**
 ده داخليا لل + وال - 
 `Delegate.Combine()`
`Delegate.Remove()`
> ال Multicast Delegate **غير مناسب للـ business logic اللي بيعتمد على return value**

# استخدامه الحقيقي في C#

## Events (أهم استخدام)

`public event Action OnCompleted;`
- كل `+=` = Subscriber جديد
- كلهم يتنادوا عند الحدث
_________________
_________
### String 
اولا كدا هي Ref Type 
يعني لما اكتب كدا هي اصلا الي فوق اصلا 
![[Pasted image 20251231214830.png]]
ف طبعا الي فوق ده Syntax sugar بيخليني اكتبها كدا بدل الي تحت 
فانا كدا عملت object من Class string واستقبلته في ref اسمه name او name2 
طب لو انا عايز بقا اصلا اعمل Concatenate مابين ال Two object او بين اتنين string يعني فانا بكل بساطة بكتب كدا 
![[Pasted image 20251231215317.png]]
وخلاص مش عارف ايه الي بيحصل وراء الكواليس بقا ف تعالي نعرف 
ال String ده من ال datatypes الي بنقول عليهم __Immutable datatype__ d يعني ماينفعش تعدل عليه 
Once Created never Changed => بمجرد انشأها ماينفعش تغيرها 
Immutable=> غير قابل للتغيير 
ال String Implemented Using Array of Char 
فلما اعورز ازود مثلا حروف مش هقدر اغير المساحة لاني هبقي عايز مساحة زيادة في ال Byte الي بعد كدا في ال Memory ف الحل بقا اني ارمي ال object بالمساحة الي موجودة واعمل object جديد بالمساحة الجديدة ويبقي ال object الجديد دة بقا هيبقي بيشاور علي ال value الجدية الي هي دي مثلا Hassan Khaled
![[Pasted image 20251231221124.png]]
 ولكن ال ref هيبقي نفس الاسم ال هو name ولكن تم انشاء object جديد 
 فيعمل object جديد يحط فيه ال value القديمة مع الجدية الي مزودها ويخلي ال ref الي هو Name بدل ما بيشاور علي ال object القديم يشاور علي الجديد 
 ![[Pasted image 20251231221344.png]]

وال immutable datatype دي خلت ال string يعامل معامله ال Value type 
باني مثلا لو عملت ال Fun دي 
![[Pasted image 20251231221715.png]]
وبعت ال String name ليها ف ال `msg` دي الان هي ref جديد وتشاور علي object جديد مالهوش علاقة بالي تحت خالص ف مش هيتاثر ال name خالص اصلا 
ايه الي بيحصل لو عملت كدا 
![[Pasted image 20251231222204.png]]
Physically 
ال hello بتتخزن مرة واحدة بس في ال Memory وال 2 ref يشاوره عليه وطبعا ال compiler هو الي بيعمل كدا لما يلاقي ان 2 value بنفس القيمة يخزنهم مرة واحدة بس في ال Memory 

![[Pasted image 20251231223307.png]]

برغم انه ref type ولكن بي Check علي value هنا مش ال object وهيرجع True عادي لان هو عامل Operator overloading لل Equal equal خلي بالك لو input بتاع ال string اول ال value ل two string مثلا جاين من ال user في ال run time حتي لو هما نفس ال value ال two ref هيشاور علي مكانين مختلفين في ال memory طبعا لكن لو في ال Compile time هيبقي مكان واحد 

ف طبعا في عيب كبير كدا مثلا لو انا في loop وعندي string وكل شوية بغير فيها فكل مرة هفضل اعمل object جديد وارمي القديم ف لازم حل لمشكلة دي عشان كدا عملولنا ال _String Builder_ 

## What is StringBuilder?

**StringBuilder** هو **class mutable** موجود في:

`System.Text.StringBuilder`

وهو مصمم للتعامل مع **string modifications** (التعديل المتكرر على النصوص) **بكفاءة أعلى** من `string`.

📌 تعريف Microsoft (بالمعنى):

> Represents a mutable string of characters.  
> This class is useful when you need to modify a string repeatedly.

Why StringBuilder Exists ?
### المشكلة قبل StringBuilder

في C#:

`string s = "Hello";     s += " World";    `

❗ **string is immutable**

يعني:

- كل تعديل = إنشاء **string object جديد**
    
- القديم يترمي في الـ GC
    
- ده يسبب:
    
    - Memory allocation كتير
    - GC pressure
    - Performance ضعيف جدًا في loops

### مثال المشكلة

`string s = "";
`for(int i = 0; i < 10000; i++) {  
`s += i; 
`}`

🔴 ده كارثي من ناحية الأداء.
What Problem Does StringBuilder Solve
StringBuilder جه علشان:

✅ يسمح بـ **modifying characters without creating new objects**  
✅ يقلل memory allocations  
✅ يحسن performance في:

- loops
    
- concatenation المتكرر
    
- building large strings

### StringBuilder

- Mutable
- Internally uses a **buffer (char[])**
- التعديل بيحصل في نفس الذاكرة
## Internal Implementation (ببساطة)

StringBuilder داخليًا:

- بيخزن characters في **char array**
    
- عند الامتلاء:
    - يعمل resize
    - ينسخ البيانات
- لكن ده بيحصل **نادرًا** مقارنة بإنشاء string جديد كل مرة

## How to Use StringBuilder (Implementation)

### Basic Example

`using System.Text;` 
`StringBuilder sb = new StringBuilder();`
`sb.Append("Hello");`
`sb.Append(" ");`
`sb.Append("World");` 
`string result = sb.ToString();`

✔ لا تم إنشاء string جديد في كل Append  
✔ string واحد فقط بيتعمل في `ToString()`

---

## Most Common Methods (الأشهر استخدامًا)

### Append

`sb.Append("Text");`

### AppendLine

`sb.AppendLine("Line");`

### Insert

`sb.Insert(0, "Start ");`

### Remove

`sb.Remove(0, 5);`

### Replace

`sb.Replace("World", "C#");`

## When NOT to Use StringBuilder?

❌ لو:

- تعديل واحد أو اتنين
- string صغيرة
    
- ال readability أهم من performance

`string s = "Hello " + name;`

![[Pasted image 20251231225304.png]]

غلط اني اكتب كدا خلي بالك 
![[Pasted image 20251231225328.png]]

![[Pasted image 20251231225453.png]]
ال Remove بتاخد Start & End بس لل Length 
______________

عندي Class معين زي Animal مثلا وclass اخر هو Zoo وال Zoo عندها List من ال Animal ف العلاقة هنا هي Aggregation ف الي بيحصل اني عايز لما مثلا يحصل Die ل Animal ال Zoo تبقي عارفه عشان ت Remove ال Animal ده ف ال Zoo هي interested ب Action معين من ال Class الاخر الي اسمه Animal 
والحاجة دي بقا بتندرج تحت Concept اسمه __Event__ 
ف عندي Class ده الي بيحصل عنده الحدث او ال Action ده هسميه _Publisher_ 
وال Class الاخر هيبقي interested بالEvent أو الAction الي هيحصل في الClass الاخر وهنسميه _Subscriber_ ![[Pasted image 20260101143327.png]]

زي مثلا انت عندك Page او قناة معينة عملتلها Subscribe فانت هنا Subscriber عشان ان Interested باي event يحصل في القناة او ال Page تعرفه وال Page اكيد هي الي هتبقي ال Publisher  
الي هيحصل عنده الحدث هو ال Publisher ليه يسمي كدا لانه المفروض لما يحصل عنده الحدث او ال Event يعمل Publish للحدث ده يعني هيبعت للناس الي regist عندة او Subscribe عندة notification ان ال event ده حدث عندة شبة اني ببقي interested ان في page معينة حصل علي ال Button Click ف بعمل حاجة اسمها on Click فكدا انا Subscriber 

- يبقي هيبقي في حل Standard لل Problem دي وهي اننا اولا هنحتاج Two Classes واحد ي Act as Publisher والاخر ي Act as Subscriber 
تعالي نشوف سيناريو كدا اننا عندنا Club نادي اي حاجة الاهلي يعم و النادي ده بيحصل عنده كل شوية اخبار زي لعيب مشي لعيب جية لعيب اتصاب كدا بقا فبنسبالنا ال Club هيبقي هو ال __Publisher__ والناحية التانية هيبقي في Journalists هيبقوا Interested بال Events دي عشان ينشروها فدول هيبقوا المفروض ال  __Subscriber__ 
احنا دلوقتي هنعمل implementation لل Two Classes دول اهو زي كدا 
![[Pasted image 20260103193537.png]]

ف ده في ال program 

![[Pasted image 20260103193610.png]]

ف ال Journalist دلوقتي هو interested بان لو حصل حاجة عند الاهلي يتبعتله Notification ف عشان ده يحصل بقا هنعمل ده ازاي هنحتاج مجموعة من الخطواط 
1. اولا ال Journalist يسجل نفسه في ال Sport Club يقولو لو حصل الخبر عندك قولي ينجم يعني يبقي عندي list من journalists في class Sport Club وعايز بقا لما يحصل اي event في Club ابعت Notification لكلهم يعني ه loop عليهم زي كدا صح 
![[Pasted image 20260105213655.png]]
طب السؤال وانا ببعت ال Event لكل ال journalists ه Call انهو Function طيب هنده علي fun اسمها ايه ده اول سؤال 
- المشكلة الاعمق بقا هل اصلا journalists بس هما الي هيبقوا Interested بال Event الي هيحصل في ال Club مافيش اعلانات مثلا او وكلات انباء او رعاة هيبقي في مشجعين Interested بالخبر صح كدا يبقي القصد من هنا ايه اني هنا انا مش عندي Subscriber واحد لا عندي كتير يعني عندي انواع من ال Classes الكتير هيبقوا Interested بالخبر الي هيحدث في Class Club وده تفكير منطفي by logic ده الي بيحصل غ الواقع اكيد طب عايز بقا اطبق ده صح اعمل ايه 
- ف اولا كدا غلط اني اعمل اصلا list من journalists لاني زي ماعملت كدا هضطر اني اعمل لاي Subscriber List صح وحلني بقا علي الكود الكتير وعدم ال Readability وال Clean Code ودنيا ساعدتك لا المشكلة كمان ايه كل ما يجيلي datatype جديد من Subscriber هضطر افتح ال Class واعمل list جديدة 
=>> طب نتصرف ازاي انا عايز دلوقتي Generalize Action معين انا عايز Publish event للناس كلها والناس دي انا معرفهمش الي هما Subscribers وايضا هما مش related ببعض لنفس ال Domain يبقي اول حل هفكر فيه هو ال _Interface_ 
صاحب ال Class هو الي بيقرر تعمل ايه عشان ت Subscribe عنده ف عادي يخليكت ت implement Interface عشان كدا زي ده 
![[Pasted image 20260105220610.png]]

فبتباعية هعمل كدا 
![[Pasted image 20260105221109.png]]
في class Club يبقي عندي List من ال Subscribers بس طبعا يكونوا عاملين implement for Interface الي فوق ده ثم في ال Program main اقدر لما يبقي في Subscriber جديد اضيفة بالطريقة دي 
![[Pasted image 20260105221228.png]]
وطبعا ده من خلال ال Fun الي هعملها في ال Club الي بضيف Subscriber جديد 

![[Pasted image 20260105221314.png]]

طب الحل ده مظبوط اه حل مظبوط جدا وحتي Java اخدوه ونفذوه بالطريقة دي فهو حل Valid جدا طبعا 
بس الناس بتوع Microsoft كان ليهم راي اخر تعالي نشوف 
تعالي نشوف الحل الاول وبعدين نشوف هما عملوا كد ليه وغيروا طريقة الحل 

اولا هل انت يهمك اسم ال Class الي هيبقي Subscriber عندك ايه اكيد لا  , وايضا علي مستوي ال Logic هل يهمك اسم ال Fun الي انت هتندها عنده ايه زي Notify كدا فبردو لا  , انت بس كل الي يهمك ال Fun الي هتندها عنده دي تاخد ايه وبترجع ايه ده المهم اكيد عشان تقدر تبعتلة ال Notification بطريقة مظبوطة يعني من الاخر كل الي يهمك ال Signature بتاع ال Fun يعني مش لازم عشان اعرف ابعت لل Subscriber Notification لازم تبقي عنده Fun اسمها Notify اكيد ده مش Logic الصح يبقي اسم ال Fun اي حاجة عادي كل Subscriber و مزاجه بقا بس الي يهمني وانا بب publish أل event يبقي ال Subscriber عنده Fun ال Signature بتاعها معين عشان اقدر ابعتها صح للاي Subscriber 
فبناء عليه انا عايز طريقة عندي في ال Publisher اسجا فيها مجموعة ال Subscribers من غير ما اعرف نوعهم ايه اصلا ولا اساميهم ولا عايز اعرف اسماء ال Fun الي عندهم كل الي عايز اعرفه ال Fun الي انا بشاور عليها بتاخد ايه وترجع ايه يعني ال Signature بس وده ال __Multi Cast Delegate__ يعني Delegate يشاور علي اكثر من Fun 
فهعمل كدا 
![[Pasted image 20260106001752.png]]
وهيبقي ال Player Added هو الوسيلة الي الناس فيها بت Register فيها معايا 
كدا انا هنا في ال main Program هقول لعم الاهلي انت عندك delegate ممكن يشاور علي اكثر من Fun فذود ده معاك مع ال Subscriber الجديد ده في ال Invocation List الي عندك لانه اهو نفس ال Signature 

![[Pasted image 20260106004026.png]]
وكدا لما ال Event يحصل هروح جوال Add Player اعمل Invoke لكل ال Funs الي بيشاور عليها ال Delegate
وكدا كل ال Register معايا هيحصلهم Notification 

الـ delegate محتاج:

> ✅ **Reference للـ method**

|`MethodName`|reference|
|`MethodName()`|execution|
- ال delegate دايمًا ياخد **reference** مش **result**

ف وصلنا للغرض الي كنا عايزين نطبقة اهو  ال `PlayerAdded` الي هو Multi Cast Delegate بقا بيشاور علي اكثر من Method في نفس الوقت الي هما اصلا في Classes مختلفة واسامي طبعا مختلفة مش فارقلي الاسم اصلا وال Methods الي بشاور عليها حتي اساميها مختلفة بس الشرط الوحدي انهم كلهم نفس ال Signature

![[Pasted image 20260106010717.png]]
this is Sport Club 

![[Pasted image 20260106010738.png]]

![[Pasted image 20260106011436.png]]

وده ال Output اهو وممكن احسن ده طبعا بالطريقة الي انا عايزها  

![[Pasted image 20260106011404.png]]

وال Subscribe هنا او ال Register بقا في اني اخلي ال Delegate بتاعي يشاور علي Fun في Class عايز ي Subscribe معايا عشان انفذله ال Fun دي لما event معين يحصل 
- طب لو مافيش اي Subscriber هيحصل ايه 
- ![[Pasted image 20260106145841.png]]

ليه بقا لان ال Delegate بيشاور علي null الان يبقي لازم Check الاول هل هو ب Null ولا لا قبل ما اعمل invoke 
![[Pasted image 20260106150213.png]]
عشان لو مافيش حد Register مش هيحصل Notification لاي حد خالص 
عشان كدا قولنا ان ال Multi cast Delegate بيشتغل مع ال Fun ألي مش بت Return حاجة اصل انا ك Publisher لما ابعتلك Notification هستني منك ايه ؟ مافيش صح 
يبقي اصلا هو Notification بتتبعتلك بطريقة معينة انا ك Publisher ألي بقرر ابعتها ازاي لل Subscribers وهما بقا ينزلوها عندهم بطريقة الي عايزينها لكن ف الاول انا الي بقرر الرسالة تروح ازاي لكله زي بعضهم نفس الرسالة هي هي وده الصح لاني انا صاحب ال Class وانا اقرر الحاجة تتبعت ازاي 
طب لو عملت كدا ايه الي هيحصل 
![[Pasted image 20260106164533.png]]
كل سنة وانت طيب كل الناس الي كانت عامله Register دي بخ وانا بس اخر واحد الي بقيت Subscriber 
وحد سئ النية اكثر يروح مساويها ب null والي هو ماحدش هي Register هنا ي بشر 
ف نعمل ايه عشان نحل المشكلة دي ونمنع ده في حلين الاول اني اخلي ال Delegate ده private واخلي الي عايز ي Subscribe ي call Fun معينة 
والحل الي اخدتة Microsoft هو ان ال Delegate ده مش delegate عادي ف لازم ازود معاه Keyword وهي ال _event_ ف ال Delegate يبقي قبله Keyword event 
![[Pasted image 20260106165120.png]]
طب ده هينتج عنه ايه ان ال Compiler لما يشوف ال Special type of Delegate ده هو Event ف هيخلي التعامل معاه من برا ال Class محدود 
وهتلاقية بيعترض كدا لما تعمل ده 
![[Pasted image 20260106165326.png]]

بقا ياتستخدم ال _=- او =+ فقط_ 
## Event 
An event is a mechanism for enabling a class to notify other classes or objects when something of interest occurs.  
هو بيبعت notification لاي Class Subscriber معاه لما يحدث اي حدث هما interested بيه 
دي المشكلة الي كانت بتحدث قبل وجود ال Event 
`club.PlayerAdded = null;        // ❌ يمسح كل subscribers`
`club.PlayerAdded();             // ❌ ينفذ event من بره`
`club.PlayerAdded = someMethod;  // ❌ يستبدل كل اللي قبله`

وده اسمه > **Breaking Encapsulation** 

اهو اتفضل اباشا كنت ممكن اصلا انفذ ال Event من برا 

![[Pasted image 20260106170521.png]]

## إذًا ليه Event اتعمل؟

Microsoft عملت `event` علشان:
✅ تمنع الـ assignment المباشر  
✅ تمنع invocation من بره  
✅ تسمح فقط بـ:
- `+=` (Subscribe)
- `-=` (Unsubscribe)
📌 وتحافظ إن:   **Only the publisher can raise the event**  , الناشر وحده هو من يستطيع إثارة الحدث 
> **Event = Restricted Multicast Delegate**

##  What Happens Internally? (Behind the scenes)

`private Action<string> _playerAdded;`

`public event Action<string> PlayerAdded`
`{`
    `add { _playerAdded += value; }`
    `remove { _playerAdded -= value; }`
`}`
ده الي بيعمله الكومبيلر وانا مش شايفة 

________________
ف ثلاث اسباب يخلونا نستخدم ال delegate عن ال interface فهو مش بديل له بس لو في case معينة محتار اختار بينهم 
- اول Case اني هضطر اعمل لكل Fun interface جديد زي IS Positive لها Interface و IS Even اعملها واحد وهكذا 
- **Interface = Contract (What you are)**  
**Delegate = Behavior (What you do)**
## لما تكون محتاج **Loose Coupling + Runtime Binding**
يعني:
- مش عايز class يعتمد على implementation
- عايز تربط السلوك وقت التشغيل

📌 مثال:

`button.Click += OnClick;`
✔ Delegate / Event  
❌ Interface يتطلب class كامل

## لما تكون محتاج **Inline / Temporary Behavior**

سلوك:  صغير  , مستخدم مرة واحدة , ملوش هوية
📌 مثال:

`list.Sort((a, b) => a.CompareTo(b));`
❌ Interface = class زيادة  
✔ Delegate = أنسب
## لما تكون بتتعامل مع **Framework APIs**
في .NET:

- LINQ
- Events
- Async APIs
كلها مبنية على:

`Func<> Action<> Predicate<>`
✔ Delegate هو اللغة الطبيعية هنا  
❌ Interface غير متوافق

دي بقا زي ال case ألاولي بس بشرح اكثر 
## لما يكون الاختلاف فقط في **Algorithm مش State**
- نفس البيانات
- اختلاف في طريقة التنفيذ فقط
📌 مثال:

`Calculate(data, x => x * 2); 
`Calculate(data, x => x * x);`

❌ Interface محتاج class لكل algorithm  
✔ Delegate يديك Strategy بسهولة
اختر **Delegate** لو:
- سلوك بسيط  , مؤقت  ,  inline ,  runtime binding ,  multi-subscriber ,  framework-style
غير كده → فكّر في **Interface**. 

- **If you can explain the requirement as “do this” → Delegate**   افعل هذا 
- **f you must explain it as “this thing is” → Interface**   هذا الشئ هو 
ف الاغلب وانا ب fire event لازم ابعت المعلومة بتاعت الحدث فف الاغلب هيبقي ال Delegate بياخد Input Parameter يعني 
- بس في مشكلة هنا بقا افرض انا كنت مخلي ال delegate بياخد Input string وقررت بعد فترة اغيرو ل string & date time مثلا فف الحالة دي هيضطروا كل ال Subscribers انهم يغيروا بردو في ال Fun الي بيستقبلوا فيها Notification ال event فده مش حاجة كويسة دي مشكلة عايزة حل ف بدل ما ابعتلك ال Data يعم متفردة ابعتهالك علي هيئة Class يعني هيبقي ال Input parameter بتاع ال Delegate هو Class في ال data 
- ![[Pasted image 20260106180343.png]]
ميزة ده اني مهما غيرت في ال data الي هتتبعت هزودها في ال class وهو هناك ال Subscriber هيبقي معاه نفس ال type مش هيغير حاجة غير انه يغير بس يعرض الحاجات الزيادة او الاقل او الي اتغير يعني لكن كوده ماحصلهوش Break دي الاهم 

- ربطت الـ **Event contract** بشكل مباشر بالـ parameters
- أي تغيير في التوقيع = كسر لكل المستهلكين
وده مخالف لمبدأ:

> **Open / Closed Principle**


وهعمل كدا بقا 

![[Pasted image 20260106181119.png]]

![[Pasted image 20260106181138.png]]

وده هيبقي شكل ال Subscribers 

![[Pasted image 20260106181326.png]]

وكل بقا مايتغير حاجة هيغير بس في انه يضيف ال data الزيادة ليس الا من غير ما ي Break الكود 

في مشكلة بردو ان كل ما هنحتاج نعمل event جديد هنتضر نعمل delegate جديد عشان يبعت ال Event وهنتضر بردو نعمل Class جديد نبعت فيه ال data بتاعت ال event المختلف ده عشان ال data مختلفة فلازملها Class مختلف فكدا مافيش اي نوع من انواع ال standardization في الموضوع 

==> الحل بقا ايه 
Microsoft حطّت **Event Pattern موحّد** من أول .NET.
##  Standard الرسمي (من Microsoft)

`public event EventHandler<TEventArgs> EventName;`
### Delegate واحد فقط
- `EventHandler`
- `EventHandler<T>`

❌ لا تعمل Delegates خاصة  
❌ لا تغير التوقيع
If data shape differs → EventArgs differs 
> If behavior differs → Event differs


افرض ان Class Spot Club ده بقا مش مناسب انه يعبر عن كل الرياضات فقولنا نصنفهم نخلي واحد Football Club & Basketball Club وهكذا بقا ووارد اكيد كل واحد من دول يبقي ليه data مختلفة اكيد ف Fun Add Player اكيد هتبقي مختلفة فانا اخليها Virtual عشان الي تحتيها الي بيورثوا مني ي Override ال Fun 
 فانا هعمل كدا 
 ![[Pasted image 20260108222911.png]]
 عملت Override اهو عايز Fire event ف اعمل Object من `PlayerAddedEventArgs` عشان ابعت فيه ال data 
 بس قولنا ان المشكلة ان في Classes اخري مختلقة وارثة بردو من Sport Club زي Basketball Club عايزين يبعتوا data مختلفة اصلا عن Football اكيد ف الحل ايه 
 اني اعمل Class جديد يورث من `PlayerAddedEventArgs` عشان ازود فيه الحاجات المختلفة لل Football مثلا ونفس الكلام مع Basket طب الناس القديمة الي كانت بتستخدم `PlayerAddedEventArgs` هيقدروا يكملوا بده اه عادي لان Football Player الجديد الي هيتعمل عشان احط فيه ال data الزيادة المختلفة هو وراث اصلا منه ف عادي 
  ففايدة اني بعت ال data اصلا انا ك Publisher ب استخدام Class مش datatypes هكسب فيها حاجتين 
 - لو حبيت ازود معلومات لل data هقدر اعمل ده من غير ما break الكود بتاع ال Subscribers 
 - ان الي هيورث مني يقدر يعمل Class جديد يورث من ال Class الي ببعت منه ال data ويبعتله معلومات زيادة زي ماهو عايز وبردو الناس القديمة هتفضل عادي شغالة معاها الدنيا تمام ومش هي Break الكود يعني هيظل ال Class الاولاني الي كنت ببعت بيه ال data Compatible بالجديد عادي 
 يبقي عشان standardization الموضوع عملنا كدا Class عشان نبعت فيه ال Data ولو في ال Class نفسه الي هو ال Publisher له ورثة يعني في Class بت Inherit منه ف هتاخد ال Class ده 
 
 ![[Pasted image 20260108224728.png]]
 لو لقوا عايزين يبعتوا data زيادة يعملوا Class يورث منه عشان يبعتوا ال data الزيادة دي وكدا الدنيا تمام 
 - وعشان الحوار ده هيكرر كتير معانا فبقا pattern نعمله standardization ف عشان كدا جماعة Microsoft قالو اي data هتبعت من اي class هتعمله عشان تبعت فيه ال data مع ال Event زي `PlayerAddedEventArgs` هت inherit من Class اسمه Event Args 
 - ![[Pasted image 20260109162039.png]]
  وال Class ده اصلا مافهوش اي parameters بس عملنا كدا عشان standardization الموضوع 
  يبقي Standard بعد كدا لما اي Argument تتبعت لازم تكون وارثة من EventArgs 
  وال Subscribers وهو بيستقبل ال data بيستخدم ال Class الي انت بتبعت منه ال data ف ممكن يستخدم ال Class نفسه او اي حد وارث منه عشان تكون مزود ده علي ال standardization الي هنعتبرها هي الان `EventArgs` 

هل ينفع ال Subscriber ي Subscribe او يستني ال Event يعني بانه هيستخدم Class معين عشان ياخد ال data هل بقا ممكن ي عمل ده ب class واحد مع اكثر من Class من ال publisher حتي لو ال Classes دي مش related ببعض اصلا ومختلفين يعني اه ينفع عادي 
![[Pasted image 20260109170749.png]]
وال Class Website ده ال Fun الي هينده عليها عشان ي Fire فيها ال Event ويبعتوا لكل ال Subscriber هي نفس ال Signature بتاعت ال Fun الي بينده عليها Sport Club واي Subscriber بردو هيبقي عندهم نفس ال Signature بتاع ال Subscriber الي كانوا بيستنوا event او ال Notification من ال Sport Club 
فانا ك Journalist  عملت Subscribe مع ال Sport Club م=ف مافيش مانع اعمل مع website بنفس ال Class 

![[Pasted image 20260109171505.png]]
فانا عادي User عامل Subscribe لاكثر من حاجة لا وكمان بنفس الطريقة ونفس ال Class الي بستقبل بيها ال event مع ال data وال Classes دي كمان عادي ماتكونش Related ببعض خالص 
فقدرت اعمل Subscription بنفس ال Fun مع اتنين Publisher different بس بشرط ان لازم طبعا ان يكون ال Event بتاعهم بنفس ال Signature Fun 
فلما fire event الاقي دي ال Result 

![[Pasted image 20260109172129.png]]

فعادي انا ك Consumer او Subscriber ا Subscribe نفسي مع اكثر من Publisher بنفس ال Signature بتاع ال Fun 
هيظل مشكلة عندي الان ان ال Fun 
![[Pasted image 20260109174319.png]]
ههت fire مرتين وانا معنديش اي معلومة مين fire ايه يعني المفروض ابقي عارف ان اول notification من Sport Club والاخر من Website صح لكن معنديش معولمة ده اصلا نفس الرسالة اتبعت مرتين مافيش اختلاف وبما ان ال Fun دي ممكن يحصلها Calling كذا مرة وعايز اعرف معلومية مين ف كل مرة بيعملها بيتسبب ف ده من ال Publisher 
==> فاحنا محتاجين لما ن Fire event نباصي معلومة هو مين الي نده علي ال Fun واستقبلها ك Parameter في ال Fun الي بتستقبل منها ال data من ال Publisher طب المشكلة الان لو قولت مثلا ان هعمل Object من Sport Club يبقي كدا ال Fun دي مش هتقدر تستخدمها غير مع Sport Club بس مش هتقدر كدا تعرف لو Class اخر مش Related بيه هو ال Fire زي Website في المثال الي بنكلم عنه الان ف عشان نطلع من ده ك standardization ف دايما في ال Event handlers يعني ال Fun الي بتستخدمها عشان ت handle event ف ال Parameter الاولاني هيبقي ال object الي عمل Fire for event وبما انك تقدر تستخدم ال Fun مع اكثر من object من Classes مختلفة وايضا مش related ببعض يبقي ال type بتاع ال object ده هيبقي من نوع _Object_ وهنسمية Sender 
فده الشكل الي هيبقي بتاع ال Subscribers وهو بيستقبل ال Event with data 
![[Pasted image 20260109184634.png]]

ال Sender هو ال Object الي هيبقي شايل معلومة مين الي fire ال event ده وخلي ال Fun يتعملها Calling 
وال parameter الاخر ده هيبقي ال Class الي بيستقبل ال data الي جاية من ال Event الي جاية من ال Publisher يعني 
ولازم طبعا اغير في ال Signature بتاع ال Delegate 
![[Pasted image 20260109184938.png]]
واعمل كدا وانا ب Fire event 

![[Pasted image 20260109185121.png]]

هبعت This لانه ال Current Object مش هبعت new object اكيد ولا ايه 
يبقي بالشكل ده لما ي fire event هيبقي معايا Sender Object بيشاور علي مين ال Fire event فلو انا Interested بمعرفه مين الي Fire event now ف ممكن تعمل كدا مثلا 
ف الاغلب مش هيبقي مهم اعرف مين الي بعتلي والمعلومة جاية منين 

 Peek => نظرة خاطفة 
campaign => حملة اعلامية 
Compatible => متناسق 

_______________________
__________

يوم 17 ال Threading 
21 ال Sequence وفهم ال LINQ شوية 
وبعدها شرح ال Anonymous Object وال Extension Method 
فيديو 23 ال Network Programming ل 24
- ال LINQ ثم EF ثم 
C# Core
→ OOP
→ Delegates & Events
→ LINQ & Async
→ SQL
→ EF Core
→ HTTP
→ ASP.NET Core
→ Web API
→ Architecture

4. **LINQ**
    
    - deferred execution
        
    - expression trees (فهم مش تعمق)
        
    - Select / Where / GroupBy
        
5. **Extension Methods**
    
6. **Async / Await**
    
    - Task
        
    - Thread vs Task
        
    - Synchronization context
        

⚠️ Threading الخام مش ضروري دلوقتي  
Async أهم بكتير

---

## 🟡 المرحلة 3: Data & Persistence

(دي مرحلة مهمة جدًا لأي Web Dev)

7. **SQL (لازم قبل EF)**
    
    - joins
        
    - indexes
        
    - transactions
        
    - normalization
        
8. **Entity Framework Core**
    
    - DbContext
        
    - Tracking vs NoTracking
        
    - Migrations
        
    - Lazy vs Eager loading
        

---

## 🔵 المرحلة 4: Web Fundamentals (دي نقطة محورية)

❌ دي ناقصة عندك ومهمة جدًا

9. **HTTP Basics**
    
    - Request / Response
        
    - Status Codes
        
    - Headers
        
    - Cookies
        
    - Authentication vs Authorization
        
10. **REST Principles**
    

- Idempotency
    
- Stateless
    
- Resource-based URLs
    

---

## 🔵 المرحلة 5: ASP.NET Core

(هنا بتدخل عالم الشغل الحقيقي)

11. **ASP.NET Core Fundamentals**
    

- Middleware
    
- Dependency Injection
    
- Configuration
    
- Logging
    

12. **Web API**
    

- Controllers
    
- Model Binding
    
- Validation
    
- Filters
    

---

## 🟣 المرحلة 6: Architecture (دي بتفرق Junior من Mid)

13. **MVC (كمفهوم مش بس framework)**
    
14. **Clean Architecture / Onion**
    
15. **SOLID Principles**
    
16. **DTOs & Mapping**
    
17. **Error Handling Strategy**
    

---

## 🟠 المرحلة 7: UI Technologies (اختياري حسب هدفك)

18. **Blazor** ✅ لو ناوي Full .NET
    
19. ❌ **Windows Forms** (غير مفيد للويب)
    
20. ❌ **Sequence / Network Programming الخام**
________
__________
[[Day6]]


