ال programming ما هو الا محاكاة او simulation لحل المشاكل , ان بدل ما نحل المشاكل بايدينا هنستعيد بل computer عشان يحللنا المشاكل من اول اني اجمع رقمين لغاية ما اعمل game حتي,  يعني هو بيترجم افكارك لكود هيتنفذوا 
ف بدي ال computer شوية instruction من خلالها يقدر يحللي المشاكل دي 
ال code الي بكتبة هو بيعبر عن خطواط حل المشكلة الي عايز احلها او mapping لافكاري بردو عشان احل المشكلة 
#### في بقا مجموعة من ال paradigms او طرق التفكير في البرمجة افكر بانهو طريقة يعني عشان احل اي مشكلة  , ازاي افكر باستخدام الكود 

#EX 
1. Functional Programming 
2. Procedural Programming 
ده كان اي app فيه الوحدة الاساسية المكونة ليه هي ال fun  يعني ال app مكون من مجموعة من ال funs وكل fun بقا ب call another fun وهكذا 
![[Pasted image 20250824031349.png]]

functions => block of code مكتوب فيه مجموعة من الكود 
عشان تنفذ action معين والاحسن انها تنفذ action واحد بس 

3. Object Oriented Programming 
هنا بقا بدأنا اننا الاول نخلي المخ بتاعك يبقي فاهم يعني ايه الحاجة او المشكلة الاول اصلا الي عايز تحلها مش تبدأ تكتبلها كود وخلاص قبل ماتبقي فاهم هي عبارة عن ايه اصلا  يعني لازم عشان اقدر احل اي مشكلة اصلا ابقي عارف مين هما اطارف المشكلة دي ونبدأ نحط وصف لكل مشكلة منهم عبارة عن ايه 
يبقي هو بقا زي مابنفكر ف الدنيا بقينا نفكر بنفس الطريقة ف ال programming  ده الي عمله _OOP_  
لما اقولك اوصفلي اي حاجة ف الدنيا هتوصفها ازاي ؟ هتلاقي نفسك بتكلم عن _صفات وافعال_
شبة اوصفلي الانسان => بيتحرك بينام بيذاكر بياكل بيشرب بيموت دول ايه افعال او actions 
له اسم و سن وطول ووزن => دول ايه بقا صفات له 
## OOP (Object Oriented Programming) 
### عبارة عن programming paradigm او اسلوب او طريقة لكتابة الكود يعتمد علي ال Object 
to represent data and methods to manipulate that data. وطرق معالجة هذه الباينات 
____________________________
## Main Concept 
1. Abstraction 
2. Encapsulation 
3. Inheritance 
4. Polymorphism 
#### اي حاجة بيبقي ليها وصف  او description او اقدر اوصفها ب Properties و Actions ف يسمي _Class_ او هي ال Blueprint الرسمة يعني 
وهي تعتبر الوحدة الاساسية المكونة لل app بتاعي الي بتحركني وهنا انا بكلم in general or logical حاجة ف دماغي يعني 
### Class => _New Datatype_ , Container Consist => _Methods(Fun) , Fields(variables)_  , Logical representation in OOP  يعني مفهوم ف دماغنا وبس حاجة مانقدرش نتعامل معاها  , Blueprint  يتم من خلاله انشاء ال _Objects_ 
```
#### تعريفها =>   
namespace OOP1 {
public class Employee {
  fields & methods 
}
}
```

![[Pasted image 20250824034545.png]]

## Abstraction => Hiding complex implementation details and showing only essential features
بيخفي التفاصيل المعقدة ويظهر المعلومات المهمة فقط وده يسهل التعامل مع الكود وبيقلل التعقيد وهنا انا ببص علي الموضوع من فوق مش بعمل زووم علي الحاجة 
انا بحدد او بقرر اضيف الحاجة دي في السيستم بتاعي او الكلاس بتاعي ولا لا اني بقرر هحط ال variables دي وال methods دي بال datatypes دي 
و مفهوم بتعمق اكثر ان نفس ال class او اسمه يعني في system معين له خصائص واكشن معينة وفي system او project اخر له صفات و اكشن اخري مختلفة ليه بقا _عشان كل system بيختلف الخصائص بتاعتة والاكشن علي حسب ال business logic_ 
وده بيحصل لما يختلف الوصف او ال design او blueprint علي حسب ال system 

_____
## Object => instance from Class يعني مثال منه , contains data(Fields or Attributes) and behavior (methods)  
بياخذ كل صفاته وافعاله كلها ولكن بيحط values او data خاصة بيه هي دي الي بتفرقة عن Object اخر من نفس ال Class 
#### Physical representation in OOP  طالع من اللوجيكل الي هو ال class 
يعني حاجة فعلا اقدر اتعامل معاها لانها physical 
اول ما يتحطلة data او values هو اصبح object خلاص ويأخذ صفات وactions ال class ويبقي physical مش logical وده الي احنا فعليا بنتعامل معاه الي هو ال physical 
وكل object من نفس ال class بيطلع معاه نفس الميزات و الصفات وال actions اختلاف values فقط مش اكثر 
مادام حاجة اقدر اتعامل معاها واقدر احدد القيم بتاعتها وال actions بتاعتها يبقي هنا هي object ومش معني انه physical يبقي حاجة ملموسة ف ايدي لا عادي ممكن مايبقاش حاجة مادية زي مثلا لما اكلم علي كورس معين واديله صفات general له زي مثلا له عدد ساعات واسمه ايه وله instructor فكدا هو class و logical الان طب اول مادي لل properties دي قيم اصبح object فهنا اصبح physical 

            `Employee emp=new Employee( );// emp reference take or store address object in heap & new Employee( ) this is create obj.`

اي حاجة بقا داخل ال class تسمي _member_ ف منهم انواع _member variables & member methods_ اتعامل معاهم ازاي بقا في بردو انوع _من داخل ال class ومن خارجها_ 

 ______

## Encapsulation => Process combing data member and methods in single unit called _class_ ,restricting direct access to some components. 
بيجمع ال data كلها في حاجة واحدة الي هي ال class واقدر اتحكم في الوصول الي ال data دي زي ما  انا عايز , انا بخفي عنك حاجات ماتشفهاش او امنعك انك ت access هذه لاسباب زي security او انها تفاصيل مش مهم تعرفها 
## الحاجات الي قررتها خلاص هي موجودة بالفعل الان ال actions & fields بس بقرر بقا هنا هعمل ل ايه hidden منهم وكل واحدة فيهم تظهر لمين و ال access modifer هيبقي ايه هل 

 Public Or Private Or Protected Or ----- etc. 
 ف من خلال دول بقا بظهر في ال main الي انا عايزو وعلي حسب بردو نوع ال user لاني انا صاحب ال class ب control علي _Visibility_ بتاعت ال class او ال members الي ف ال class يعني لما حد يجي يعمل object من هذا ال class ايه الحاجات الي مسمحوله يشوفها ويتعامل معاها وايه الي لا عشان بقا اقدر اصلا access member in class في ال main يعني خارجها اولا 
 1. لازم يبقي معايا objectمن ال class دي 
 2. لازم تكون الحاجة الي عايز اكسيسها تكون public 
### لو ما كتبتش حاجة قبل ال _Variables او Methods_ ف هتكون ال By default for Access Modifer => _Private_ وفي حالة اني بعمل حاجة او variable private ف هنا في الاغلب بعمل Get & Set 
لاني بردو مثلا variable معين لازم يبقي ليه قيم تدخل من ال User بس القيم دي انا عايز احددلها شرط معين مثلا انها تكون اكبر من 1000 فلو خليت ال field ده public مش هقدر اتحكم ف ده لان اي حد هيعمل object هيقدر بشكل مباشر ي access ال variable ويحط اي قيم هو عايزها حتي لو اقل من 1000 ف عايز حل بقا لده ف اول حاجة عشان اقدر control ال variable ده زي مانا عايز 
1. اخليه private بس في الحالة دي مش هقدر احط فيه قيمة اصلا ف الحل الثاني ايه بقا ف الهدف من ال private مش اني امنعك توصله خالص لا انا عايز بس يبقي ليا control علي ال variable انك مش اي قيمة تقدر تدخلها فيه يعني 
2. اعمل fun تاخد القيمة دي او set يعني اقدر من خلالها احط قيمة لل variable ده بطريقة غير مباشرة ومن خلالها بقا اقدر check علي القيمة دي و اقبلها ولا لا 
3. واوفرك معاها fun get عشان تقدر ت return القيمة او تطبعها يعني 
- يبقي بعمل get و set مش لاي variable معمول private لا لما اكون عايز اوفر طريقة ان حد يقدر ي access variable برا ب object  لكن ممكن عادي ال variable ده مش عايز حد يوصله خالص ف الموضوع باختصار بيعتمد اكثر علي _business logic_ 

______________

اي app لما يجي يشتغل لازم الاول يتجاب من ال hard disk ويتعمله load في ال ram الي بيحصل ف الاول جزء ال instructions عشان يجي عليها الدور في التنفيذ في ال CPU ويقدر وقتها ي process ال instructions دي وينفذها بقا وال app بي load في مكانين جزء بيبقي فيه ال data وجزء اخر ال code او instructions 
1. ال data بردو بتاعتي بتتخزن في مكانين في ال memory واحد اسمة stack واخر heap وعلي حسب ال data متخزنة فين بتفرق ففترة وجودها قد ايه هتعيش قد ايه يعني 
2. يخزن في ال stack اي local variable  او اي input parameter خاص بال fun الي هو اي variable داخل function حتي لو ال main 
ال variables الي بتبقي في ال stack بتفضل عايشة طول ما ال fun بيحصلها execution اول ما تخلص بيتعملها pop من ال stack من اخر واحد حصلة creation 
- الحاجات بقا الي تخزن في ال heap بنطلق عليها هي dynamic allocation بتبقي مساحة زيادة عايز ازودها 

#### كل ال datatypes سواء انا الي انشأتها زي ال class او هي موجودة built in في اللغة يندرجوا تحت نوعين ايه هما 
1. Value type => struct , enum بيشيل قيم بشكل مباشر او الداتا 
`int num = 4 ;` هنا كدا اهو شايل القيمة 4 بشكل مباشر 
![[Pasted image 20250825034327.png]]

2. reference type => class  مش بيشيل قيم او داتا 
`car c;` here this ref from class car 
ف ال ref type هو مش بيشيل قيم هو بيشيل address زي address ل object  موجود في ال mem فلو عملت كدا `car c = new car();` كدا c دي شايلة عنوان ال object لانها ref اولا بقا ال object الي بيتعمل من أي class بيبقي ليس له اسم فهو بيبقي له عنوان في ال memory ال ref c بقا هو بيبقي شايلة او دي بتبقي قيمتة 
![[Pasted image 20250825035232.png]]
يبقي لازم عشان اقدر اوصل لل object او اعمل عليه اي access لازم يبقي معايا عنوانة وعنوانة هيبقي متخزن في ref ف ال ref هو شايل عنوان ال object وال object هو الي شايل ال data 
اقدر اغمل لل ref type initialize ب null بس ما اقدرش اعمل دة من data type value 

- اي local variable ممكن يكون ref او value 

- في الـ **Value Type** (زي `int`, `struct`) القيمة نفسها بتتخزن في **stack**، ولما بنعمل copy بيتنسخ data مستقلة.  
- أما في الـ **Reference Type** (زي `class`, `array`) المتغير بيخزن **reference (address)** في **stack** والكائن نفسه في **heap**، ولما بنعمل copy بيتنسخ العنوان، يعني أكتر من متغير ممكن يشاوروا على نفس object

- ال member الي بتبقي داخل اي class هي مش local variable ها وبتاخد قيمة default علي حسب نوعها automatic اول ما يتم انشاء ال object 
___________________

passing parameter by value 
ان في fun معينة هبصيلها متغير ف هيتقبل قيمتة في متغير اخر فهيستقبل ال data بس ها 
وبعد كدا كل الي في ال fun هيموت لما تخلص ال fun 
فانت هنا مابتبعش المتغير بنفسه انت بتبعت نسخة من قيمتة مش اكثر فمهما غيرت ف القيمة دي مش هتتاثر في ال main مثلا 

ال object الي بيتعمل بيتخزن في ال memory في مكان اسمه heap ده مساحة كدا سايحة ع بعض ف ال object في ال heap وفي ref بيشاور عليه شايل عنوانة في ال stack 
دايما ال object بيخزن في ال heap 


- **Dynamically allocated = memory whose size and lifetime are decided at runtime, usually on the heap.** 
بيتحدد ال حجم ال memory وعمرها هتقعد قد ايه يعني في ال runtime 

- In **stack allocation**: the size and lifetime of variables are decided at **compile time**. Example: `int x = 10;` → compiler knows exactly how much space to reserve.
ال compiler عرف المساحة التي يجب توفيرها او حجزها في ال memory 

- In **dynamic allocation (heap)**: the memory is requested while the program is running, using `new` in C++ or `new` in C#. The size can depend on user input or runtime conditions.

**Stack** is fast, automatically managed memory used for call frames, local variables, and short-lived data. It’s limited in size and each thread has its own stack.  
هي سريعة ويتم ادارتها automatic وال data فيها بتبقي قصيرة العمر ولكل thread له ال stack الخاض به 
**Heap** is larger, dynamically allocated memory used for long-lived objects. Allocation is slower, can cause fragmentation, and in C++ you must free it manually, while in C# it’s managed by the Garbage Collector.
هي اكبر حجما من ال stack وتخزن ال object ف بيبقي عمرهم طويل المدي 

> _Fragmentation happens when free memory is split into many small pieces, making it hard to allocate large objects even though the total free memory is enough._ 
> يحدث التجزئة عندما يتم تقسيم الذاكرة الحرة إلى عدة أجزاء صغيرة، مما يجعل من الصعب تخصيص كائنات كبيرة على الرغم من أن إجمالي الذاكرة الحرة كافية.


- وال data type بتتعمل من class او enum او struct 
 
تعالي ندردش ف ال Memory شوية كدا ال _Stack & Heap_  ال Function لما اجي انفذها ايه الي بيحصل فكل مرة ب Load ال Fun. دي ف تتخزن كل حاجة فيها من اول وجديد ف ال Stack يعني ايه بردو كدا معناه ان اول ما ال Fun تخلص بيتعمل لكل حاجة تبع ال Fun ديه POP من ال stack يعني بتتمسح كل حاجة تبعها وكل مرة باستدعيها او اعملها call تاني تتخزن ال data بتاعتها تاني في ال stack من اول وجديد وخلي بالك عادي ممكن يبقي في حاجات جوا ال fun تتخزن في ال heap اصلا مش كل حاجة جواها تتخزن في ال stack وهنا دول بيبقوا اسمهم _Dynamic Allocation_ وهنا في ال heap عشان اقدر اعمل pop لحاجة انشأتها او مخزنة في ال heap ف ي بيتعملوا _Explicity بايدك يعني_ او impilcity عن طريق مين بقا _Garbage Collector_  

__________
اقدر انشأ ال object بدون ref اه عادي ازاي طيب ؟ 
`New Car();    New Car().Price =1000;  // هنا مافيش حاجة بتشاور عليه ولا شايلة عنوانة في ال heap ولكن ده صح` 
![[Pasted image 20250722111827.png]]

`Car c1 = new Car( ) // c1 here store or poinet for address for obj in heap         c1 = new Car( ) // here c1 store or تشاور علي obj another and obj first now become _Unreacheable_ محدش شايل عنوانة `

 ففي الحالة دي بقا garbage collector هيشتغل وهيdetect ال object ده ويمسحه بقا من ال heap 
 Car c = null ; // this true , initialization 
 
 `c.Price =200 // ك Syntax this is true , not give me compilation error but in Runtime give _Exception_` 
 اول ما يتعمل object في ال main ال members الي هما ال variables هيتعلهم initialization ب ال default value علي حسب ال data type لكل واحد بقا ال string بس الي بيبقي ال default ب null لانها reference 


#### this => hidden  input parameter ,ref , بيشاور علي ال current object 
يعني انا لما انده fun معينة ب object بيتعمل this input parameter من نوع ال class يتباصي لل fun وبيشاور علي ال current object 
وبيبقي من نوع ال class الي بنده منها ال fun معينة جواها 
ماتقدرش تعمل Object غير لما تنفذ الي انا عايزو الاول يعني ايه يعني اول ما تعمل object في كود معين ف الاول انا عايز انفذه ف البداية خالص قبل ما تعمل اي حاجة بال object ده طب ازاي هتعمل ده ينجم 🙄 عن طريق ال __Constructor__ 

لو انا هسمحلك تعمل object عادي من ال employee تمام بس عايزك اول ماتعمل ال object يبقي اتددلك salary علطول ف انت مش مجبر انده fun set انا وابعتلها ال salary لو كان يعني هو private او حتي لو هو public مش عايزك بردو تنده وتحط القيمة  ده بردو ال constructor هيساعدني فيه 
- لازم لما انشأ object لازم execute constructor لازم ولكن ال creation بتاع ال object بيحصل ف الاول وبعدين ال execution بتاع اي constructor 
## Constructor => Special Fun , No Return type , Same name class , has Body & parameters & access modifer 
## بيتعمله call اول ما create object يعني كدا عدد مرات تنفيذ ال Constructor بيساوي عدد ال object الي هنشأها لنفس ال class 

الهدف الاساسي منه اني ببقي عايز اول ما انشأ object يحصل initialization لحاجة او يتنفذ كود معين ف الاول لانه _هو اول حاجة بتتنفذ اول ما انشأ ال object_
New => create object , new Employee() => Employee here Constructor 
فانا هنا بنشأ ال object بدلاله ال constructor ده
### ملحوظة هامة ماقدرش اعمل object بدون Constructor ولو ماعملتش واحد في ال class ف ال compiler بينشألي واحد _Default Constructor_ لكن اول ما اعمل واحد بقا انا بيتعمل execute للي انا انشأتة بقا بدل ال default واقدر طبعا اعمل اكثر من Constructor وهنا عشان هيبقوا نفس الاسم هبقي مطبق _Overloading_ ولكن طبعا لازم يكون كل واحد فيهم شكلة مختلف يعني واحد مش بياخذ parameter واحد بياخد واحد بياخد بس مختلفين او ترتيبهم مختلف كدا بقا ولكن خلي بالك انت في ال class تقدر تعمل اكثر من Constructor ولكن في ال main لما تنشأ ال object بتنشأة _بدلاله واحد منهم فقط من الي عاملهم في ال class_ 
ال Constructor هو شهادة ميلاد ال object يعني ماينفعش ال object يبقي موجود من غيرها لكن ال object بيتولد من غيرها عادي 
#### Types for Constructor 
- Default (no parameters)
- Parameterize(At least one parameter)
- Chain ( بداخل Constructor معين اقدر انادي علي Constructor اخر )
### 🔵 ما هو **Constructor Chaining** في C#؟

هو إنك تخلي **Constructor** معين يستدعي **Constructor آخر في نفس الكلاس** (أو في الـ **base class**) عشان تعيد استخدام الكود بدل ما تكرره.

- Private
- Copy
- Static
_____
## Classes Relationship 
### Association Class => _class use another class_ هي علاقة قصيرة الاجل 
EX : A **Doctor** treats a **Patient** 
- **علاقة بين كائنين (Objects) كل واحد مستقل بذاته، لكن واحد بيستخدم التاني في موقف أو وظيفة معينة.**

تشتغل ازاي دي ؟ 
تكون مثلا مربوطة ب 2 object لكلا ال 2 classes  مثلا ازاي بردو ان ref بينده داخل ال class بتاعتة عادي عشان عايز ينفذها ف بداخل ال fun دي بقا في input parameter او حتي في ال body في ref ل class اخر هينفذ كود معين وبعد كدا بقا لما ال fun دي تخلص كل object منهم هيبقي ليه life cycle اخري بقا مش مرتبيطين ببعض ف fun يعني خلاص مش هيأثروا علي بعض ف حاجة ف عشان كدا لما كانوا ف fun واحدة ال 2 ف كانوا _Association_ ببعض ف عشان كدا بردو قولنا ان هي علاقة قصيرة الاجل .
#### Code 
`class Doctor`
`{`
    `public string Name;`

    `public Doctor(string name)`
    `{`
        `Name = name;`
    `}`

    `// Association: Doctor uses Patient object temporarily`
    `public void Treat(Patient patient)`
    `{`
        `Console.WriteLine($"Dr. {Name} is treating patient {patient.Name}.");`
    `}`
_____
### Aggregation => علاقة طويلة الاجل شوية , **"has-a"** relationship 
EX => A **University** has **Students**. 
لكن بردو ال life cycle لكل object منفصله مالهمش علاقة ببعض او مش معتمدين علي بعض وكل object بيبقي عايش من غير الاخر عادي زي كدا الاتوبيس والركاب او شقة وناس قاعدة فيها مع ان اهو العلاقة طويلة شوبة لكن تنتهي بردو بعد فترة معينة وممكن طبعا ترجع تاني 
سميت _Aggregation_ لان ال object هيتنفذ داخل ال class ف فيها اكثر من action يتنفذ ف مدام هو داخل ال class ف هيقدر ينفذ كذا action ف ازاي ده بردو بيحصل 
هعمل object بتاع class اخر هيبقي member لل class دي ف كدا هيبقي شايف كل حاجة في ال class ويقدر يتنفذ ف كل حاجة فيها وكل ال _actions or methods_ زي class room وداخله object من class instructor ف ال ref بيبقي داخل ال class 

#### Coding 
`class Student`
`{`
    `public string Name;`

    `public Student(string name)`
    `{`
        `Name = name;`
    `}`

`class University`
`{`
    `public string UniName;`
    `public List<Student> Students;  // Aggregation: University HAS students`

    `public University(string uniName)`
    `{`
        `UniName = uniName;`
        `Students = new List<Student>();`
    `}`

_____
### Composition => class A consist class b  ,One class **owns** another class
EX => A **House** is composed of **Rooms**. 
- If the container (owner) object is destroyed, the contained object is also destroyed.
العلاقة هنا بقا اقوي من الي فاتوا كلهم وهتدوم لوقت اكبر زي الكتاب كدا يحتوي علي مجموعة من الصفحات ف ال creation بتاع object معين معتمد علي انشأ object من ال class الاخر يعني لو ما انشأتش object مثلا من class ال human ف مش هيتم انشاء object من class head لان الانشاء بيتم بداخل class ال human ف كدا بردو لو حد مات منهم التاني بردو هيموت 
ومش لازم يتنشأ ال object داخل ال constructor ممكن ف اي حتة داخل ال class فهو بيتم انشأ object من class اخري داخل class دي لما اعمل منها object ف التانين مكنش بيحصل كدا كان عملية الانشاء بتم خارج ال class ف عشان كدا كنا بنقول ان ال life cycle بتاعتهم مع بعض مش دايمة وقت كبير 
#EX 

`Class Human {`
`Head head;`
`public Human(){`
`head =new Head();`
`}`
`main ( ){`
`Human human =new Human();`
`}`
`}` 
// كده اول ما create object من human علطول هيتم انشاء object من Class Head 
_____
## Inheritance => Is a Relationship , Ex: BMW is a Car 
يعني يكتسب جميع صفات class parent ويزود عليها صفاتة هو 

> It supports **code reusability** and helps create hierarchical relationships. 
way for one class to inherit fields and methods from another.
- **Multiple inheritance** (C++ supports, C# doesn’t but allows multiple interfaces).

بيبقي عندي class فيه members خاصة بيه الي هما ال fields & methods  ففي بقا class اخر ياخد كل ال members دي تبقي تبعة بردو وزيادة عليهم صفات و members اخري خاصة بيه هو بقا 
ف اكني بتعامل مع parent & child 

لما يحصل create ل object من ال child ال compiler بينشألي تلقائي واحد من ال Parent بيبقي داخل class ال child وال ref الي بيشاور عليه اسمه base وهو hidden member داخل ال class child 
Implementation :
Class Human : Creature 
كده ال human هيكتسب كل الصفات وكل الحاجات الي موجودة في ال creature 
### بعض الملحوظات الهامة 😑
- اولا لو ال member معمول داخل class ال parent private اذن في الحالة دي اقدر اعمله access فقط في ال class parent لكن حتي مقدرش اكسسه في ال child ولا طبعا في ال main 
- ثانيا لو معمول protected فاقدر access داخل اي class child من ال parent هذا ولكن خارجيا يعني في ال main ماقدرش اعمل access 
- اول ما بنشأ object من class human ال compiler بينشالي ايضا object form class Creature بشكل تلقائي ولكن بيبقي _داخل class human_ وبيشاور عليه   ref (Hidden member) اسمه ايه طيب يعم ده _Base_ يعني اكن حصل بداخل class human كدا 
###### Creature base = new Creature(); 
ف عشان كدا اقدر اعمل كدا بقا داخل class human 
- `this.Name  , base.Name , Name , التلاتة واحد واي حد فيهم صح` 
مافيش في الC#  ايه Multiple Inheritance  الي هي ايه ان class معين يورث من اكثر من class مختلفين يعني يبقي له اكثر من Parent  لكن فيه _Multi level Inheritance_ الي هي ايه بقا دي 
يعني class يورث من class تاني يجي واحد ثالث يورث من التاني ده بقا ف ياخد صفات الاول والثاني وهكذا 
Creature => Human => Person =>Employee (Multi level Inheritance)

By default => create parameterless Constructor from parent 
طب لو لقي ان مافيش غير parameter بس ال compiler هيعترض 
يعني انا مثلا عامل كدا في ال parent 
  `public Creature(int id) {` 
   `this.id = id;`
  `}`
فلو كتبت كدا اني عايز اورث من ال Creature وهو مافهوش غير constructor parameter فقط 
    `internal class Human :Creature`  هيعترض ويجبلي ايرور 
    الحل ايه اني انشأ constructor for Human بهذه الطريقة 
    `public Human() :base(10) {` 
      `}`
      وطبعا لو في اكثر من constructor parameter فانا بحدد انا عايز انفذ انهو واحد ف عشان اصلا كان بيتنشأ ال object بتاع ال creature by default ب ال default Constructor لكن دلوقتي هو مش موجود لان احنا قولنا ان ال object يتعمله انشاء فهو بيتنشأ بواسطة call Constructor معين ف كده هنا انا بقولو اول ما تعمل object من Human اعمل بردو في نفس الوقت object من Creature ولكن call this Parameter Constructor 
_____
#### كلام مهم اوي بقا هنا 
لو عندي Method في ال Parent لها Signature معينة ممكن اعمل نفس الاسم بتاعها في ال child بنفس ال Signature بكل حاجة عادي اه يجوز هذا ينجم 😉 
طب لو عملت كدا في ال main 
![[Pasted image 20250722184318.png]]
انا هنا هستخدم الي في ال child وهعمل للي في ال parent hide وهستخدم ال Implementation بتاع الي في class human طب انا عايز استخدم الي في ال parent اعمل ايه ؟ 🤔
`public Human() :base(10) {`
    `base.move();`
`}`
`public override void move()`
`{`
    `Console.WriteLine("Creature is moving");`
    `base.move();`
`}`
ف اقدر انفذ ده لما استخدم base ولكن داخل class human only يعني مقدرش استخدم base وانده علي move بتاعت ال Creature في ال _main_ 🤨

_______
## Polymorphism => The ability of different objects to respond in different ways to the same method call. بنفذ نفس الداله بطرق مختلفة بكلاسيس مختلفة بتنفيذ مختلف لكل واحده منهم بردو 
اني اقدر انفذ fun معينة مثلا من مجموعة object من classes مختلفة ينفذوا نفس ال action أو ال method بس لو ال classes دي جاية من ال parent 
اي حد وراث من class parent يقدر ينفذ fun معينة بال method الي عنده هو اما اكون ال input parameter for this fun ref من ال parent ف ده عادي ال ref ال parent يقدر يشاور علي اكثر من object child وارثين منه 

يعني بدل ما تعمل functions لكل class لوحده، بتعمل function واحدة تتعامل مع الكل، وهي بقى لوحدها بتعرف كل object جاي منين و بتشغل ال function المناسبة ليه

## الميزة Flexibility and reusability in code اقدر اعيد استخدام الكود واني اقلل الكود بتاعي ويكون اسهل في الكتابة والفهم 

public virtual void move => دي الي بتتخلي ال parent 
انه يسمح لل child انه يغير في ال implementaion عشان ينفذ move الي عنده هو طب بقا عشان ال child ينفذ بقا ال fun ألي عنده ي override يعني علي ال impelementaion القديم ف بيكتب عنده keyword override وخلي بالك ماقدرش اصلا اكتب كلمة override غير اما ال fun عند ال parent مكتوب قبلها virtual 

### تعالي بقا ايه نفهم بتعمق هي عبارة عن ايه بردو مثلا انا عندي class من employee وارث من human وارث من creature ف التلاتة عندهم method eat فانا لو عملت object من employee ف اقدر من ال object الي جي من class واحد ده ابصله او اتعامل معاه انه جاي من three classes وده ك _Logic_ 

###### Implementation for this :
Creature C = new Human () ; 
كده انا عملت ايه هنا عملت object من Human ولكن بشاور عليه ب reference من Creature وطبعا ماينفعش العكس ها ف هنا انا بتعامل معاه او ببصله علي انه Creature بس كده بردو في مشكلة انه يقدر ي access ال Members الي في ال Creature فقط مع ان ال Reference اصلا شايل عنوان object for human لكن شايف data ال Creature فقط فكدا اطلع بمعلومة مهمة ان الفيصل هو ال _Reference_ وهو ك Logic مثلا انا بعمل method عند ال Human بنفس ال  Signature بكل حاجة شبة الي في Creature عشان عايز اغير ال Implementation بتاعها مش عايزو هو هو عشان مش ماشي مع ال class الي انا فيه ف عشان ده بقا يحصل اني يبقي عندي ref من ال parent ولكن انا معايا object من ال child وعايز انفذ ال methods بتاعته هو ف لازم ال parent يسمحلي بده طب ازاي ؟ 

### write in parent Before any method _Virtual_ 
كده اكنة بيقول انا عارف ان ال Implementation بتاعت ال function دي مش ههتتناسب مع الوارثين ف بسمح بتغيرها وعند اي child بقا بكتب override 
##### In parent 
public virtual void Move() {
// imp
}
##### In child 
public override void Move() {
// imp
}   
ف ال compiler اول مابيشوف virtual ف بيستني الاول يروح يشوف Method in Child لو لقي قبليها override ف هينفذ بتاعت ال Child ف طبعا ماقدرش اكتب override غير لما يبقي عندي Parent وحاطط قبل ال Method الي عايز احط قبليها override دي حاطط قبلها هو virtual 

#### Coding Important 

 `public static void MoveCratures(Creature[]arr)// array of ref from creature but now not to any obj`
 `{/// have array from different classes and different obj` 
     `// this apply because concept polymorphism`
     `for(int i=0;i<arr.Length; i++)`
     `{`
         `arr[i].move();`
     `}`
 `}`
 `static void Main(string[] args)`
 `{`
     `Creature c = new Human();// concept polymorphism`
     `c.move();`
     `Creature[] arr = new Creature[3];`
     `arr[0]=new Creature();`
     `arr[1]=new Human();`
     `arr[2] = new Animal();`
     `MoveCratures(arr);`
 `}`
___
### في حاجة كدا اسمه _Abstract Class_ ده باختصار هو class ما اقدرش اعمل منه object اصلا وايضا ال methods الي فيه ما اقدرش او مش عارف احطلها Implementation ليها اصلا  زي Creature كدا او ال Animal 
وفي ايضا _Abstract Function_ وهي Fun not have Implementation 

لما الاقي في class معينة بعد ما عملتلها methods ال methods دي مش قادر احطلها اي implementation  ف ازاي بقا اعمل ده ككود اني اقول ال fun دي مالهاش implementation 
لما اعمل كدا 
public abstract void move(); 
كدا ال keyword abstract تعرفني ان ال fun دي مالهاش اي implementation ف ال abstract fun هي fun مالهاش implementation هي محطوطة بس عشان تكمل وصفك للنوع ال class بس انت مش عارف بس هي move ازاي لكن عارف انه بي move ف ال class الي بردو ك logic ما اقدرش اعمل منه object عشان ينفذ اي حاجة داخل ال class ده من ال methods الي فيه بردو بيبقي اسمه abstract class 
##  **Abstract Class** 
- A class that **cannot be instantiated** (you can’t create objects directly from it).
##  **Abstract Method**

- A method declared inside an abstract class **without a body** (just signature).

- لأن الـ **abstract method** مافيهاش body (implementation).
    
- يعني الكلاس اللي تحتويها **لازم يكون abstract برضه** → علشان ماينفعش تعمل منه object مباشرة (لأن فيه methods ناقصة).
- **Abstract class**: ممكن يحتوي على methods عادية + abstract methods.
    
- **Abstract method**: لازم تتكتب جوا abstract class.

- الـ **abstract class** ممكن يحتوي: 

    - **abstract methods** (من غير implementation → لازم الـ subclass يـoverride).
        
    - **normal methods** (بـimplementation عادي → يقدر الـsubclass يورثها ويستخدمها على طول).

`abstract class Animal {`
    `// abstract → no body`
    `public abstract void MakeSound();`

    `// normal method → with implementation`
    `public void Eat() {`
        `Console.WriteLine("Eating...");`
    `}`
`}`

`class Dog : Animal {`
    `public override void MakeSound() {`
        `Console.WriteLine("Bark");`
    `}`
`}`

`// Usage`
`Dog d = new Dog();`
`d.MakeSound(); // Bark`
`d.Eat();       // Eating...`

بس خلي بالك عادي ال abstract class يبقي فيه كل ال methods  مش abstract عادي جدا 
ف كده بردو ال abstract method هي بردو virtual عشان اقدر احطلها implementation في ال child 

this code c++ 
`#include <iostream>`
`using namespace std;`

`class Animal {`
`public:`
    `virtual void MakeSound() = 0; // pure virtual → abstract method`

    `void Eat() {  // normal method with implementation`
        `cout << "Eating..." << endl;`
    `}`
`};`

`class Dog : public Animal {`
`public:`
    `void MakeSound() override {`
        `cout << "Bark" << endl;`
    `}`
`};`

`int main() {`
    `// Animal a; ❌ Error → abstract class can't be instantiated`
    `Dog d;`
    `d.MakeSound(); // Bark`
    `d.Eat();       // Eating...`
`}`
في ال c++ لو معنديش اي method virtual يبقي مقدرش اخلي ال class abstract ف الحل بقا لو عايز اخلي محدش يقدر ياخد object منها او انشأ object منها يعني في ال main استخدم constructor protected 

`#include <iostream>`
`using namespace std;`

`class Animal {`
`public:`
    `virtual void MakeSound() {  // virtual but has body`
        `cout << "Some animal sound" << endl;`
    `}`
`};`

`class Dog : public Animal {`
`public:`
    `void MakeSound() override { // optional override`
        `cout << "Bark" << endl;`
    `}`
`};`

`int main() {`
    `Animal a;  // ✅ allowed`
    `a.MakeSound(); // "Some animal sound"`

    `Dog d;`
    `d.MakeSound(); // "Bark"`

    `Animal* ptr = &d;`
    `ptr->MakeSound(); // "Bark" (runtime polymorphism)`
`}`

## 🔹 **Method Overloading**

- **Compile-time polymorphism** (decided at compile time).
    
- نفس اسم الدالة، لكن **اختلاف** في:
    
    - عدد الباراميترز، أو
        
    - نوع الباراميترز، أو
        
    - ترتيبهم.
        
- ممكن يحصل جوه نفس الكلاس.
## 🔹 **Method Overriding** 
- **Runtime polymorphism** (decided at runtime).
    
- يحصل بين **base class** و **derived class**.
    
- نفس اسم الدالة + نفس الباراميترز بالضبط.
    
- الدالة في الـ **derived class** بتستبدل (override) دالة الـ **base class**.
    
- لازم تستخدم **virtual** في C++ (أو `override` keyword في C#).
    
- **Overloading** = same name, different parameters (compile-time polymorphism).
-  **Overriding** = same name, same parameters, but in base vs derived (runtime polymorphism).

الmethod الي ببقي فارق معاه مين نداها يعني ال result بتختلف لما object ينادي عليها زي مثلا method display بتطبع ايه بقا  id و name بتاع employee مثلا ف كل object مختلف هي call ال method دي ال result هتكون مختلفة  لانها معتمدة علي data بتاعت ال object ألي هينادي عليها طب لو في fun معينة بقا اي object ينادي عليها ال result واحدة مش بتختلف الimplementation بتاعها مش معتمد علي data تخص object يعني اي object ينادي عليها مش هتفرق في ال imp ف كدا ال method دي مش معتدة او related علي object ف بنقول عليهم انهم related بال class نفسها فهو مرتبط بنوع ال class نفسه مش ال object ألي طالع منها فهنا بقا هخلي ال fun دي هي static fun فال behavior بتاعها مش بيعتمد علي object بعينه وهنا لما تكون ال fun static فهي بتتنده فقط ب اسم ال class لو عملت object هيمنعني اني call fun دي 
نفس الكلام بردو الموضوع هيطبق علي variables ف لو في variable معين مش related بال object وهو بال class فقط فكدا هخليه هو كمان ايه static 
يعني ايه بقا 
##### static member variable => هو variable 
بيحصلة Load في ال memory مرة واحدة بس في ال app كله وال variable ده هيبقي في ال heap وخلي بالك مش بداخل object في ال heap هو هيبقي موجود في ال heap طول ما ال app run وماتقدرش بردو مادام هو static انك ت access غير باسم ال class فقط 
فهو بيقي متغير  موجود في ال app مرة واحدة بس مش بيتكرر مع كل object ف مثلا عدد الموظفين عايزها تبقي موجودة في ال memory مرة واحدة 
ال static fun تقدر تتعامل فقط مع static member فقط يعني بس يبقي جواها static member variable وت call static member method لكن بقا مع ال non static اقدر اتعامل مع اي حاجة عادي 
- Static fun ability only call static member 
- non static ability call any member 

طب تعالي نفسر ليه ده بيحصل اصلا ف ده بيحصل لان مش ال compiler مش بيباصي اصلا hidden input parameter this او ال ref الي بيشاور علي ال current object ده ف عشان كدا اكيد وانا في ال non static بما اني مش بنده ده ب object ف مش هيبعت this اصلا 
علي مستوي ال memory بقا 
امتي بتحجز ال static member في ال memory لما اعمل load لل class يعني اول ما load ال class ده ف ال memory يعني خلصت كتابتة خلاص يبقي كدا هو ال static member ده بقا في ال memory هو كمان يعني كدا اي static member هيبقي في ال memory قبل وجود اي object في ال memory اساسا ف ال non static هيبقي موجود لما بقا اعمل ايه object 

Static class => 
هو **هو كلاس ماينفعش نعمل منه object، وكل أعضاؤه لازم تكون static. بيتخدم لما يكون عندي functions أو data مشتركة مش مرتبطة بحالة object. زي كلاس Math.**

___________________
Destructor 
same properties for Constructor but + ~(tilde) before name 
No take any parameter and not return type or void 
يعني هو بيبقي واحد فقط بس في ال class ويتنفذ اخر حاجة خالص يعني كدا هو مافهوش overloading 
delete object dynamic from memory 
يعيني هو شهادة وفاة ال object يعتبر 
ويتم استدعاه امتي لما يتقل ال scope بتاع ال main مثلا بس لو هو معرف ف حاجة اخري ال object يبقي اي قفلة scope هو فيها يتم علطول استدعاء ال destructor 
في ملحوظة بس كدا علي الماشي اني في حال اني ماكتبتش اي access Modifier هتبقي ال default Private 
في طريقة اخري في كود ال cpp  بدخل ال values لل fields في ال constructor 
	`Rectangle(int a, int b) : W(a),H(b) {` 
		
		`cout << "Welcome to Class Rectangle \n ";`
	`}`
ملحوظة مهمة جدا ان لما اجي احذف obj من ال memory او انفذ destructor بتاع obj معين بينفذ او يحذف اخر object created ثم الي قبله وهكذا يعني كدا كود اول object داخل ال destructor هيتنفذ اخر واحد وهو هيحذف من ال memory اخر واحد 
#EX 
in class 
`~Rectangle() { // delete obj from memory` 
	`cout << W << " " << H << endl;`
	`cout << "Bye Bye \n";`
`}`

`int main()`
`{`
	`Rectangle r(10, 20);// here call constructor`  
	`return 0;`
`}// here call destructor`

`Rectangle(int a, int b) :W(0),H(0) {` 
	
	`W = a, H = b;`
	`cout << "Welcome to Class Rectangle \n ";`
	`Rectangle rr;`
`}`  
هنا انا معرف object داخل constructor parameterize ف الي هيحصل انه هي call ال default constructor وينفذه ثم بعديع ع طول right care bracktes ف هنا هي call بقا الdestructor وي delete this object  from memory 8  
- ملحوظة مهمة جدا بقا اني لما اجي انشأ object داخل constructor معين مش اخليه يستدعي نفس ال constructor كدا اكني بطبق concept recursion وهي اني بنده علي نفس ال fun تاني وللكن بقا هنا مافيش base اقف عنده ف هيسبب هذا اني هدخل في infinite loop
-  ممكن اعرف fun معينة في ال class اكتب بس ال structure الخاص بيها ثم خارج ال class اكتبلها ال implementation بتاعهالا طب ده بيتم ازاي 
	`void Print(); // enter class` 
	`// here outside class` 
	`void Rectangle :: Print() {`
	`cout << "hieght = " << H << "  weight = " << W << '\n';`
`}`
واقدر اعمل الحوار ده بردو في ال constructor ايضا طب ازاي 
	`Rectangle(int a, int b);`
`outside class` 
`Rectangle::Rectangle(int a, int b) :W(0), H(0) {`

	`W = a, H = b;`
	`cout << "Welcome to Class Rectangle \n ";`
	`Rectangle rr;`
`}`

ملحوظة مهمة كدا في ال cpp ان لو خليت object يساوي Object اخر فهو بيساويه ف كل حاجة حتي الي values ولما اغير في واحد منهم في القيم بتاعتة مش هياثر في الاخر يعني لو واحد قيمتة ب Hassan , 10 والتاني خليته يساوية بقا ب Hassan , 10 ايضا ف لو غير ف الاولاني خليته ب Ahmed , 20 ف التاني عيظل عادي ب Hassan ,10 لاني هنا شم بتعامل مع address
 في ال heap او اي احجة من دول  
##### Friend Function هو بيبقي صديق ل class معين
عشان يقدر ي access ال data الي فيه الي عبارة عن private member  
ال static value بيخلص لما البرنامج بيخلص او يتعمله pop يعني بس انا بقا بعرف ال prototype بتاع ال function داخل ال class بدون Body او Implementation واكتب قبلها ال keyword _friend_ ثم بقا احطلها body عادي خارج ال class ومن هنا اقدر ابقي عامل Input parameter object from this class and can access private field in this case 
#EX 
`class Myclass {`
	`int a, b;`
`public :`
	`Myclass(int aa, int bb) {`
		`a = aa, b = bb;`
`}`
	`friend int sum(Myclass obj);`
	`void summ(int, int);`
`};int sum(Myclass obj) {  // قدرت هنا اوصل ل private fields` 
	`return obj.a + obj.b;`
`}`


Friend class => انا عشان في class اخري 
عايز اخد object منها وهي مافيش حاجة بينا ف هقولو خلينا اصدقاء واخد منك object 

__ال property__ هي خليط بين ال variable & method 
هي member في ال class بتسمحلي control علي ال variable زي مانا عايز باني احطلة validation or security وبردو تخلي ال code clean بدل ماكتب method get & set وبيظهر خارج ال class كانه متغير عادي اقدر اوصله بشكل direct 
قبل وجودها كنت عشان اقدر control علي Variable معين كنت بضطر اني اخلي variable ده private واعمل method get & set وده مكانش clean code  فهي ال property تنفذ نفس الفكرة لكن بشكل افضل و clean 
    `public string Name { get; set; }`

### الـ Indexer هو نوع خاص من الـ property بيسمح للكائن (object) نفسه إنه يتعامل كأنه array.
يعني أقدر أكتب `obj[0]` أو `obj["key"]` علشان أقرأ/أكتب قيمة جوا الكائن، من غير ما أحتاج أستدعي method زي `GetItem` أو `SetItem`. 
يبقي هو - **Indexer**: للوصول إلى مجموعة قيم جوا الكائن باستخدام index (زي `Library[0]`).

> الـ Indexer في C# هو نوع خاص من الـ property بيسمح إن الكائن نفسه يتعامل كأنه array، يعني أقدر أستخدم الأقواس `[]` للوصول أو تعديل القيم جواه، بدل ما أستدعي methods زي Get أو Set.

🔑 **الـ indexers بتحل مشكلة**:
- إنك عايز class معين يتعامل كأنه array أو collection مخصص.
    
- بتسهل الوصول للعناصر بجملة أنظف من إنك تستدعي دوال زي `GetBook(0)` أو `SetBook(1, "title")`.
- **Indexer** → للتحكم في **قائمة/مجموعة** من القيم داخل class.
- `class Library`
`{`
    `private string[] books = new string[5];`

    // Indexer
    public string this[int index]
    {
        get { return books[index]; }
        set { books[index] = value; }
    }
}
`Library lib = new Library();`
`lib[0] = "C# Basics";`
`lib[1] = "OOP Concepts";`

`Console.WriteLine(lib[0]); // C# Basics`

### Operator Overloading in OOP
باني هعمل redefine لل operator زي + - > < عشان تشتغل مع ال objects زي ما انا عايز 

________
______
