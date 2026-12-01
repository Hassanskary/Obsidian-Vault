ال Data Structure كعلم هي بتهتم بايه بتنظيم البيانات او ال data في ال memory الي هو يعني ازاي ا Represent ال data دي في ال Memory وباشكالها المختلفة وبعد كدا بقا هبدأ ازاي اسرش جوا ال structures المختلفة الي انا هبنيها وازاي بردو sort , هي طريقة تخزين البيانات.  
فخلال الكورس وتعلم ال data structure هنتعلم structures مختلفة نقدر ن represent بيها ال data جوا ال Memory وكل واحد بقا بمميزاته وعيوبه 

>DS => A way of organizing, storing, and managing data efficiently so that operations can be performed effectively.
>هي **طريقة لتنظيم وتخزين وإدارة البيانات** بشكل يخلي التعامل معاها أسرع وأسهل وأكثر كفاءة.

يبقي بيبقي عندي بيانات او data عايز اخزنها في ال memory ف عايز ارتبها بترتيب منظم وكويس في ال memory ف ده اسمه Structure 
# الهدف الأساسي من الـ Data Structures
## تحسين السرعة — Performance

- Search أسرع
- Insert أسرع
- Delete أسرع
## تقليل استهلاك الـ Memory
الـ RAM محدودة.
فلازم نستخدم Structures مناسبة عشان:
- منستهلكش Memory زيادة
- نشتغل Efficiently
## تنظيم التفكير البرمجي
الـ Data Structure مش مجرد كود.
دي طريقة تفكير.
لأن كل مشكلة ليها Structure مناسب.
ودي نقطة مهمة جدًا.

لو عندك كتب: دي data 
- الدولاب = Data Structure 
- طريقة البحث عن كتاب = Algorithm
ال data structure كعلم هي مش معتمدة نهائي علي لغة معينة 
تعالي نخش بقا علي التقيل 
ابسط انواع ال structure الي بنتعامل معاها علطول في تخزين data و represent data دي في ال memory هو ال Variable وطبعا علي حسب ال data type الي انت عامله ف بيبقي ليه حجم مختلف في ال memory 

# أنواع الـ Data Structures

# 1. Linear Data Structures
يعني البيانات ماشية خط ورا بعض.
زي:

- Array
- Linked List
- Stack
- Queue
# 2. Non-Linear Data Structures
البيانات فيها Hierarchy أو Connections.
زي:

- Trees
- Graphs
هنبدأ اولا ب linear ونبدأ بال array 
> An Array is a collection of elements stored in contiguous memory locations.
> الـ Array عبارة عن مجموعة عناصر متخزنة جنب بعض في الذاكرة (Memory) بشكل متتالي. 

كل خانة اسمها: Element و وكل Element ليه رقم اسمه: Index 

  ال array هي *homogeneous*  ==بيانات برمجية تُخزن مجموعة من العناصر التي تنتمي جميعها إلى **نفس نوع البيانات**==  يعني لو ال array ال data type بتاعها هو integer ف اقدر اخزن فيها numbers integer only ماقدرش حتي اخزن double  ودي ميزة في ال array انها تكون *homogeneous* لانها لو مش كدا ال retrieve date هيبقي صعب جدا لاني بقا كل Index شايل data type مختلف فانا بقا هقعد اخمن اقول ال index ده ال data type بتاعتها كذا لو غلط هعمل ايه ولما ابعت ال array دي لحد يستخدمها هيدعي عليا اصلا  
 
من عيوبها  انها static يعني ال size الي حددته في الاول خالص هو ده الي هستخدمة طول البرنامج ماقدرش اقلله ولا ازوده بعد ما حجزتة وده اكبر عيب في Structure Array 

مميزات ال array 
اني اقدر access اي element في ال array  بشكل مباشر  الي هو easy access for element وده باني بكتب اسمها واحط ال رقم الindex بتاعها وبقدر اوصل لل element وفي ال case دي انت بردو مش محتاج تعدي علي كل ال elements الي قبله هتوصله علطول والميزة دي موجودة عشان ال elements متخزينين ورا بعض في ال Memory ويسمي هذا بردو ب > Random Access ف الزمن بتاع الوصول لاي element في ال array هو O(1)  > Constant Time مهما كان حجم الـ Array. 

# العمليات الأساسية في الـ Array

|العملية|Time Complexity|
|---|---|
|Access|O(1)|
|Search|O(n)|
|Insert|O(n)|
|Delete|O(n)|
نكلم عن عملية ال insert هنا عشان بتلغبط هي بتم ازاي اني مثلا عندي array مكونة من 10 عناصر وعايز اضيف عنصر مثلا في النص بس خلي بالك انت already حاجز المكان دة في ال memory من الاول مش لسه هتجز مكان جديد لعنصر جديد عايز تزوده لان ده مش متاح في ال array زي مافهمنا فوق انك ماتقدرش تغير اصلا في ال size بتاع ال array ف المهم لما تيجي بقا تضيف مثلا العنصر ده في ال index رقم 5 ف لازم هيعدي الاول علي ال indexes الي قبله عشان يضيف العنصر لانه بيعمل shift لل elements الي بعدية 
و ال delete كذلك لما تحذف عنصر لازم باقي العناصر ت shift عشان تصد الفراغ 

# أهم استخدامات الـ Array
## . تخزين بيانات متسلسلة
زي:
- درجات الطلاب
- أسعار
- ال IDs
## . الصور Images
الصورة عبارة عن Matrix من Pixels.


فاحنا الان عايزين نتغلب علي اكبر مشكلة في ال array الي هي اني ماقدرش اكبر او اصغر ال size بتاع ال array ماقدرش اتحكم خالص في الحجم بتاعها 
ف عشان كدا فكرنا في نوع او structure اقدر اني اكبر في حجمة او اقلله في اي وقت بدون مشاكل 
ف عشان اقدر اعمل ده لازم استغني عن ال feature الاساسية الي في ال array لانها هي الي مسببة اكبر عيب فيها بتاع ال size وهي اني مخزنش ال data ورا بعض في ال memory 
ف اولا فكرنا اننا هنحجز الاماكن دي في اماكن مختلفة في ال memory و بطريقة معينة نربط ال elements دول ببعض ففي الحالة دي انا غيرت ال features الاساسية بتاعت ال array فهينتج عن ده ايه ان اكبر عيب في ال array كان موجود هيتحول في ال structure ده انه يبقي ميزة كبيرة جدا بمعني ان انت لو احتجت مثلا تزود element في ال structure ده تقدر تحجزه في اي حتة في ال memory وبعدين تربطة بال elements القديمة بتاعت ال structure ده وهكذا بقا كل ماتحتاج elements جديد تضيفة تعمل نفس السيناريو طب بردو قررت تشيل ال elements ده بردو بسيطة تقدر تشيلة من ال memory وتربط الي قبله بالي بعده وبس كدا 
قبقي معانا structure نقدر من خلاله نقلل ونزود فيه elements زي ما احنا عايزين 
بس خد بالك مش اي حاجة بيبقي كلها مميزات زي ما كان ان الاماكن متخزنة ورا بعض في ال array فده كان فيه ميزة انه يقدر يخليك توصل علطول لاي element من خلال ال Index بتاعة علطول بقا دلوقتي في ال structure ده متقدرش تعمل ده لانهم متخزنين في اماكن متفرقة في ال memory فبتالي متقدرش توصل لاي element من خلال ال index وهنعرف مع بعض ممكن نوصل لاي element ازاي طيب في ال structure ده 
ف ال structure ده الي بنكلم عنه اسمه __Linked List__ من اسمه هو بيكون من مجموعة من ال elements تسمي nodes الي موجودة في اماكن مختلفة في ال memory ولكن في links مابينهم برتبط كل node بالي وراها والي بعدها  Linked Together  ف اكبر ميزة فيها انها حجمها غير ثابت فتقدر تزود في ال size بتاعها وتقلل زي مانت عايز 
واكبر عيب هو انك ماتقدرش توصل لاي elements فيها عن طريق Random Access باستخدام ال index 
انت لازم تعدي علي كل ال nodes عشان تقدر توصل لل node او ال elements الي انت عايزو وانت وحظك بقا ال element ده في الاول ولا النص ولا في الاخر وكل ده طبعا بيفرق في ال performance 

> A Linked List is a linear data structure where elements are connected using pointers.

هي Data Structure العناصر فيها مرتبطة ببعض باستخدام:
- Pointers  
أو
- References
في انواع بقا من ال linked list ايه هما 
#### 1. Singly Linked List
تسمي ايضا بال one way ففي النوع ده كل node connect مع الي بعدها فقط بمعني اكثر اني لو انا في ال node الاولي وعايز اوصل للاخيرة فمحتاج اعدي علي كل ال nodes الي في النص 
والمشكلة الاكبر بقا اني مثلا لو انا موجود في ال node مثلا ال 5 فمقدرش ارجع خطوة واوصل لل node رقم 4 وده عشان قولنا ان كل node مرتبطة بالي بعدها فقط 
```
10 -> 20 -> 30 -> NULL
```
#### 2. Doubly Linked List

في النوع ده بقا يسمي two ways linked list ف من اسمها ان كل node فيها بقا بتبقي connect مع ال node الي بعدها والي قبلها 
```
10 <-> 20 <-> 30
```
تتحرك:
- Forward
- Backward
ف المشكلة الي كنا بنكلم فيها في ال Singly هنا مش هتبقي مشكلة 
#### 3. Circular Linked List
آخر Node تشاور على أول Node. 
```
10 -> 20 -> 30^ 
||____________|
```

اول node في ال اي linked list تسمي __head__ واخر node تسمي __tail__ 
فزي ماكان اسم ال array هو pointer لاول مكان لل array وكنت من خلالة تقدر توصل لاي عنصر بقا في ال array زي ما هنا بقا في ال linked list عشان توصل لاي node فانت هتبقي محتاج يبقي معاك ال head او ال tail في حالة انها double عشان منهم تقدر بقا تتحرك وتشوف باقي ال nodes الي موجودة 

الوحدة الاساسية المكونة عندي لل Linked list its __Node__ طب ال node اصلا عبارة عن ايه 
# الـ Node بتتكون من جزئين

## 1. Data  القيمة نفسها.
اي نوع بقا من ال data هخزنها سواء بقا integer او string وهكذا 

## 2. Next or Pervious Pointer ( Links)
بيشاور على الـ Node اللي بعدها والي قبلها 
فكدا هبقي محتاج نوعين من ال links واحد يقولي مين ال next node والاخر يقولي مين ال Pervious node 
فانا دلوقتي عايز ابني linked list فعشان اقدر ابني linked list الاول لازم ابني ال node لازم ابقي عارف مما تتكون ال node وبما ان ال node دي متكونة من شوية حاجات يبقي انا هعرفها علي انها Struct node 
ليه عشان ال linked list هتبقي عبارة عن مجموعة من ال nodes دي ف كل node فيهم بقا هتبقي عبارة عن Struct او variable من النوع Struct node 
طب نقول اننا هنخلي ال data دي نوعها integer طب ال Link الي فيها ده هيبقي نوعة ايه فانت عايز ايه اصلا عايز variable تشاور بيه علي ال node الي بعدي والي قبلي صح ف اكيد نوع ال variable ده هيبقي Pointer طب نوعة ايه المفروض مدام هو بيشاور علي address يبقي هو بردو يبقي pointer to نفس نوع ال address ده طب اصلا هو هيشاور علي ايه علي Node اخري اصلا الي هي الي انا هعملها ب Struct واسميها Node يبقي ال Pointer هيبقي Pointer to Node فهل ده يجوز اني يبقي في Struct node جواها Pointe to node اه يجوز 
فكدا ال Variable الواحد الي من node هيبقي بداخله الdata و Address بتاع node اخري 
_________

عشان بقا ن create node هنعمل variable منها طب بقا عايزين نربط ال nodes دي ببعض عن طريق ال Pointers الي فيها فيكونولي ال Linked List ففي كل مرة هن create node ثم نربطها بال Linked list 
تعالي بقا ن create linked list ونعمل ال Implementation واحدة واحدة ونفضل ن refine عليه 
اتفقنا اننا بن manage ال linked list عن طريق ال Head الي هي اول Node و ال Tail الي اخر Node في ال Linked list فف الاول خالص انت بتفكر ازاي تبني ال node وتدخل فيها ال Data وبعدها ازاي تربطها بلباقي 
ف اولا ف البداية اصلا خالص انت مش معاك اي حاجة خالص مافيش لسه linked list فمعايا data دلوقتي و عايز احطها في linked list فانا اصلا مش معايا linked list صح ف المفروض جالي دلوقتي data ب 5 اول node دي هتبقي عامله ازاي هتبقي عبارة عن data = 5 و ال next Pointer مش بيشاور علي حاجة وال Pervious بردو نفس الكلام عشان مافيش غيري فاحنا قولنا ان اول node دي هنسميها head ومحتاجين نشاور عليها ب pointer هنسمية head عشان اقدر في اي وقت اوصل لل linked list الي انا عايزها وبردو بنفس الطريقة هحتاج Pointer اخر ال Tail عشان يشاور بيه علي اخر node وعن طريق بقا ال two pointer دول اقدر ابقي ماسك ال Linked list بايدي 
`Node *head , *tail ;` 
 بعد كدا عايزين نعمل Fun Add بضيف من خلالها ال data بتاعت كل element or node 
 اولا كدا ال fun Add دي هي مش هترجع حاجة صح ف ال datatype بتاعها هيبقي Void وبعدين هتبقي بتاخد input parameter integer لل value الي عايز اضيفها 
 فدلوقتي انا جتلي ال data المفروض اعمل بيها ايه داخل fun Add المفروض هنشأ node جديدة واضيف فيها ال data دي صح 
 كدا 
 `int Add (int data){
    `Node NewNode ;`
    `NewNode.Data= data;`
`}`
فانا دلوقتي بقا معايا في ال memory variable اسمه new node من ال datatype Node 
فلحد الان انا مش عارف ال next & Previous بيشاوروا علي ايه ف هعمل كدا موقتا الان 
`    NewNode.Next = NewNode.Prev = NULL;
`
فكدا بعد السطر ده ال next & previous هما الاتنين بيشاوروا علي null 
طب بعد ما اخلص وضفت عنصر لما ارجع هل كدا في linked list اصلا فلا انا ماربطش اصلا ال node الي اضافت حاليا بال head & tail ولو في Nodes موجودة من قبل كدا المفروض link مابينهم فلسه ماحصلش ده 
هو طبعا مدام اصلا هيبقي عندي funs كتير هستخدمها و هبقي محتاج فيهم كلهم ال pointer Head & Tail ف طبعا الصح اني اخليهم Global فليه عشان يبقوا متشافين علي مستوي كل ال funs 
فدلوقتي هنعمل ايه هنخلي ال head بيشاور علي اول node اتعملت دي بقا في fun add 
`    head = &NewNode;`
كدا ال head ك pointer بيشاور او شايل عنوان ال new node 
هيبقي في مشكلة بقا دلوقتي ايه بقا ان ال pointer head الي هو بيشاور علي ال Node الي في ال fun Add لما ال fun دي تخلص كل ال nodes الي فيها هتموت لان ال nodes دي كلها متخزنة في ال Stack 
فبقا ال Pointer بيشاور علي مكان كان محجوزلي فاحنا عايزين حل ان ال node دي تفضل معانا حتي بعد ما ال fun تموت يبقي ال Life Cycle بتاعت ال node مش عايزينها تبقي محصورة في ال fun add only اذا يبقي ماينفعش تبقي متخزنة في ال Stack ولازم تكون موجودة في ال heap فعشان كدا هنغير بعض الحاجات في الكود بتاع Fun Add تعالي نشوف هنعمل ايه 
اولا لما نخزن ال node دي اصلا في ال heap لازم يبقي في pointer بيشاور عليها في ال stack عشان اقدر اوصلها ف اولا هنخلي ال new node ده pointer 
و هعمل ال Creation بتاع ال node عن طريق ال malloc عشان تتخزن في ال heap 
    `Node *NewNode = (Node*)malloc(sizeof(Node)) ;`
كدا هنا عملت pointer بشاور علي ال node الي عملتلها creation في ال heap عن طريق ال Malloc وقبل ال malloc ده بس عامل Casting مش اكثر وهتفضل ال node دي موجودة لحد مانا اعملها delete بنفسي 
وبما ان دي اول node انت لسه عاملها في linked list يبقي بردو المفروض ال Tail بردو يشاور عليها لانها الان هي اول واخر node موجودة عندي 
وهغير باقي السطور تبقي كدا 
    `NewNode->Data= data;`
    `NewNode->Next = NewNode->Prev = NULL;`
    `head = tail = NewNode;`
فلحد الان هنلاقي اننا تم انشاء node واحدة فيها مثلا 5 ال data بتاعتها وال Previous بتاعها و ال next بيشاورا علي null وال heap & tail بيشاورا هما ال 2 علي ال node دي 
تعالي بقا طيب نشوف لو عملنا add مرة اخري ل node اخري ال data بتاعتها ب 7 هيحصل ايه فكر معايا كدا اولا هيتم انشاء node اخري في ال memory اين كان فين وال new node هتبقي بتشاور علي ال node دي و ال data ب 7 و ال next وال previous بتوع ال node دي هيبقوا بيشاورا ايضا علي null و ال head وال tail هيسيبوا ال node القديمة ويبقوا هما ال 2 بيشاورا علي ال node الي لسه معمولها Creation فهل بقا ده اصلا صح اكيد لا ليه عشان ال Linked List اكنها بقت ال node دي بس الي لسه منشأها وال node القديمة كل سنة وانت طيب مش هتعرف توصلها اصلا تاني كدا ف المفروض ال 2 node دول يبقوا link ببعض 
ف المفروض ايه الي يحصل فكر معايا كدا اولا المفروض اول ما ال node التانية دي ننشأها اولا هي المفروض هتبقي اخر Node ف ال tail يسيب ال node الاولانيه ثم يروح يشاور علي ال Node الجديدة دي عشان هي اخر Node دلوقتي ثم ايه تاني المفروض بقا ال Next بتاع ال node القديمة الي هي اول node تم انشأها تشاور بقا علي ال node الجديدة وال pervious بتاع اول Node مش هيشاور علي حاجة عشان مافيش node قبلها ف هتظل ب null وال previous بقا بتاع ال Node الجديدة هيبقي بيشاور علي ال node الي قبلها الي اول node 
وال next بتاعها هيبقي بيشاور علي null عشان مافيش Node بعدها 

![[Pasted image 20260528124426.png]]

يبقي كدا في نقطة ان انت في حالة بضيف اول node بس هتعمل الكود الي احنا كنا كاتبينه فوق لكن في حالة اي Node اخري هنغير الكود 
اذا انا محتاج check ان دي اول node بضيفها في ال linked List ولا لا طب هت check علي ده ازاي عن 
طريق ال head ولو هو بيشاور علي null يبقي لسه ال linked list فاضية اذا نعمل ال code الي قولنا عليه 
 يبقي اول ما ابدأ البرناج بتاعي ف انشاء ال linked List اساوي ال head & tail ب Null 
طب لو ال head مش ب null يبقي في nodes موجودة واحنا دايما هنا في ال linked list بنضيف من الاخر من ناحية ال tail ال head مش بيتأثر 
طب ايه الخطواط الي تتعمل لو ال Linked list مش فاضي 
- ال next بتاع اول node يشاور علي ال node الجديدة 
- ال pervious بتاع ال node الجديدة يشاور ال Node الاولي الي هي قبلها 
- ال tail بدل ماكان بيشاور علي ال node الاولي يشاور علي ال node الي لسه مضافة 
فانت اولا كانت ال Newnode بتشاور علي اول node بقت دلوقتي لما ضفت node جديدة بقت بتشاور علي الجديدة فدلوقتي انا عايز اخلي ال next بتاع اول node يشاور علي الجديدة الي لسه مضافة ف معايا two pointer اصلا بيشاورا علي ال node دي ال head & tail ف ال head نسيبه زي ماهو ال tail الي هيتحرك فهو دلوقتي بيشاور علي ال node الاولي وجواه next ف هخلي ال next بتاعته تشاور علي ال node الي لسه مضافة فكدا اكني عملت اول خطوة 
        `tail->Next = NewNode;` 
فدي اول خطوة ال next الي جوا ال node الي ال tail بتشاور عليها بقت بتشاور علي ال new node الي لسه مضافة 
تعالي خطوة رقم 2 طيب هتتعمل ازاي 
        `NewNode->Prev = tail;` 
        
فبعد الخطوة دي ال Previous بتاع ال new node بقا جواه نفس ال address بتاع ال tail الي هو كان شايل عنوان اول Node وهنا خليناه tail ليه عشان افرض ان كان في اكثر من node ف انت هنا تضمن ان دايما ال node الجديدة ال previous بتاعها هيشاور علي الي قبلها علي طول الي كان بيشاور عليها ال tail 
كدا هيبقي فاضل اخر خطوة اني احرك ال Tail بدل ما كان بيشاور علي ال node الاولي هيشاور علي الجديدة الي لسه مضافة ف الكود هيبقي كدا الان 
    `else {`
        `tail->Next = NewNode;` 
        `NewNode->Prev = tail;` 
        `tail = NewNode ;` 
    `}`
فكدا ال tail بقا بيشاور علي الحاجة الي بيشاور عليها ال new node فكدا بقا بيشاور علي اخر Node اضافت 
تعالي بردو ايه نفهم الدنيا حصلت ازاي بالتفصيل عشان نبقي فاهمين جدا 
دلوقتي انا ضفت اول node خالص ال data بتاعتها ب5 وعرفت ازاي انها اول node عشان عملت check علي ال head لقيته انه ب null فعملت ايه انشأت node جديدة في ال heap عن طريق ال Malloc وعملت pointer بيشاور علي ال node دي اسمه new node وخليت ال data بتاعت ال node دي تبقي ب 5 صح كدا تمام وبما ان ان دي اول node فهنخلي ال next & Previous بتاعها بيشاورا علي Null و هنخلي ال head & tail هما ال 2 يشاورا علي ال new node دي وهنفترض ان ال address بتاع اول node دي هو ب 1000 فكدا ال head & tail ال value بتاعتهم هي 1000 عنوان اول node 
فدلوقتي عايز اضيف node اخري ف اولا بردو هنشأ ال node دي في ال heap عن طريق malloc وهخلي ال Pointer New node يشاور عليها وهنفترض ان عنوانها هو 3000 ف وال data بتاعتها ب7 ف دلوقتي ايه الي معمول في ال memory ان في node ال data بتاعتها هي 5 عنوانها ب1000 شايل عنوانها ده الtail & head 
و node اخري ب 7 عنوانها ب 3000 شايل عنوانها ال new node عايزين نربطهم ببعض بقا 
فدلوقتي لما بقا اكتب اول سطر ده ايه الي هيحصل   `tail->Next = NewNode;`  هنا ايه الي حصل 
بقولو هات ال pointer الي اسمه next الي جوا ال node الي بيشاور عليها ال Pointer Tail فكدا ال pointer الي اسمه next الي في ال node الي ال data بتاعتها ب 5 هيبقي شايل ال 3000 عنوان ال node الي لسه مضافة فكدا next بتاع اول node بقا بيشاور علي ال node الي ال value بتاعتها 7 الي لسه ضايفها 
ف الجملة معناها هات ال variable الي اسمه next الي هو pointer اصلا من جوا ال node الي ال Tail بيشاور عليها 
طب السطر ده بقا  `NewNode->Prev = tail;`  معناها بردو روح هات ال variable الي اسمه Prev من ال node الي قيمتها 7 الي بيشاور عليها بقا ال pointer new Node فكدا ال previous بتاع ال node الي لسه مضافة الي عنوانها 3000 ف ال previous الي فيها هيساوي ال tail الي هو 1000 يعني كدا هيبقي ال previous  بتاع ال node الي لسه مضافة شايل عنوان ال node الي قبله او الي ال data بتاعتها ب 5 ف المثال الي بنكلم عليه 
اخر سطر كود بقا   `tail = NewNode ;`  اننا هنخلي ال tail يساوي ال New Node الي هي ب 3000 ف ال tail هيحذف من عنده ال 1000 الي كان شايلها وهيبقي ب 3000 اذا بقا ال pointer tail مشاور علي ال Node الجديدة الي لسه مضافة 
كدا احنا خلصنا عملية ال Add خلاص 
وده الكود الكامل بتاع ال Process Add 
`struct Node {`
  `int Data;`
  `Node *Next , *Prev;`
`};`

`Node *head =NULL , *tail=NULL ;` 

`int Add (int data){`
    `Node *NewNode = (Node*)malloc(sizeof(Node)) ;`
    `NewNode->Data= data;`
    `NewNode->Next = NewNode->Prev = NULL;`
    `if (head==NULL){`
    `head = tail = NewNode;`
    `}`
    `else {`
        `tail->Next = NewNode;` 
        `NewNode->Prev = tail;` 
        `tail = NewNode ;` 
    `}`
`}`

تعالي بقا نروح ل Fun ال Display نشوف ال implementation بتاعها عامله ازاي 
تعالي نتخيلها انت لما تيجي ت iterate علي ال list هتبدأ من ال head وتفضل ماشي لل node الي بعدها وكل node بقا بت print ال data بتاعتها لحد ما تخلص وبما اني مش عارف عدد ال nodes الي عندي يبقي هعمل while مش for ها زي ما عارفين ليه 
وبما اني بردو هحتاج اني اتنقل بين node لاخري مش عايز اعمل ده بال head عشان انا عايزو زي ماهو يبقي بي ref علي اول node عشان بشكل ده هفقد اني ابقي عارف ان دي بداية ال Linked list ف عشان كدا هنحتاج temp Pointer يبقي اساوية ب head وهو الي اتنقل بيه لغاية اخر ال list وهو هيكون بيعبر علي ال current node الي محتاج اني اطبعها 
لما اجي اتنقل انا دلوقتي في ال head هطبع اولا ايه ال data ثم بعدين عايز اروح لل Node الي بعدها اورح ازاي باني عارف ان ال next بتاع ال node الحالية هو بيشاور علي الي بعدها ف الحل الافضل اني اخلي ال current temp ده يبقي بيشاور علي ال current - > next وهكذا مع كل iterate وهفضل اعمل ده لغاية ما ال current تبقي ب NULL و هنا هوقف ال iteration بتاع ال while loop 
مش هينفع هنا اننا نستخدم ال do while عشان في ال case بتاعت ان ممكن تكون ال linked list اصلا فاضية هيبقي هنا في مشكلة اني بقولو اطبعلي ال null ->data وساعتها ال app هيضرب 
يبقي اولا خليت ال current pointer يساوي ال head فبقا ال 2 بيشاورا علي نفس الحاجة بعدين عملت ايه بقولو ال current خليه يساوي ال current -> next يعني ايه يعني روح هاتلي ال value بتاعت ال pointer next الي موجود جوا ال node الي بيشاور عليها ال current حاليا فكدا هيجبلي ال value بتاعت ال next الي هو بيشاور او شايل عنوان ال node الي بعد كدا ف انا ساويتهم ببعض فكدا خليت ال current بقت تشاور علي ال node الي بعد كدا ف اكني عملت current ++ وانا ماقدرش اعمل كدا عشان هما مش محجوزين ورا بعض في ال memory زي ما كان في ال array  

ده الكود الكامل حاليا 
`#include <stdio.h>`
`#include <stdlib.h>`
`typedef struct Node Node;`
`struct Node {`
 `int Data;`
  `Node *Next , *Prev;`
`};`

`Node *head =NULL , *tail=NULL ;` 

`int Add (int data){`
    `Node *NewNode = (Node*)malloc(sizeof(Node)) ;`
    `NewNode->Data= data;`
    `NewNode->Next = NewNode->Prev = NULL;`
    `if (head==NULL){`
    `head = tail = NewNode;`
    `}`
    `else {`
        `tail->Next = NewNode;`
        `NewNode->Prev = tail;`
        `tail = NewNode ;` 
    `}`
`}`

`void Display ()`
`{`
    `Node * current_pointer= head ;` 
    `while (current_pointer!=NULL){`
        `printf ("result = %d \t", current_pointer->Data);`
        `current_pointer= current_pointer->Next;// move to next node here` 
    `}`
    `printf ("\n");`
`}`

`int main() {`
    `Add(3);`
    `Add(5);`
    `Add(9);`
    `Add(12);`
    `Display();`
    `return 0;`
`}`

في ال clean code اننا نخلي ال fun تبقي مسئولة عن action واحد فقط يعني مثلا ال fun add لازم يبقي دورها فقط انها بت add data or value وبس ف fun add in linked list هي بت add node for logic 
ف مشكلة ال fun add الي احنا عاملينها انك اصلا بتبعتلها data مش node وهي من جواها بتبقي المسئولة عن ال creation بتاع ال node طب ده مشكلة ايه ؟ 
لان افرض طريقة ال creation بتاعت ال node اتغيرت دلوقتي ف انا مالي انا ك fun add اخش جوا ال fun واقعد اغير في الكود الي فيها عشان اغير من طريقة ال creation طب انا مالي دانا ب add مالي انا بكل ده 
انا عايز ال Node جاهزة ع طول وانا اضيفها علي ال linked list 
والمشكلة الاخري ايضا انك ربط ال data الي داخلة ب datatype واحد الي هو هنا Integer يعني مثلا دلوقتي لو قولنا عايزين نشتغل علي نوع data Employee ف عشان تغير ده هتخش بردو بداخل ال fun add عشان تغير ف ال code عشان ت match التغيرات الي حصلت ونرجع بردو لنفس السؤال ال fun add مالها بكل ده ف عشان كدا هنفصل ال creation من ال add ونعمله في fun another نسميها create for node 
وهتبقي ال fun دي بترجع node وبتاخد ال data وتضيفها في ال node وتعملها ال creation ثم بعد ما تنشأ ال node ويبقي فيها ال data تبعتها لل fun add عشان تضيفها في ال linked list ف اكيد fun Add هيكون ال Input parameter الي فيها عبارة عن Pointer to Node واسمه مثلا newNode 
بردو خلي بالك لحد الان انت بردو في fun creation انت لسه بتعمل فيها two action وهما انك بت assign data & create node ف هيبقوا لحد الان اكوادهم كدا 
`Node* Create (int data){`
    `Node *NewNode = (Node*)malloc(sizeof(Node)) ;`
    `NewNode->Data= data;`
    `NewNode->Next = NewNode->Prev = NULL;`
    `return NewNode;`
`}`

`int Add (Node *NewNode ){`
    `if (head==NULL){`
    `head = tail = NewNode;`
    `}`
    `else {`
        `tail->Next = NewNode;`
        `NewNode->Prev = tail;`
        `tail = NewNode ;` 
    `}`
`}`
تعالي بقا نعمل باقي ال fun تعالي نعمل Fun Search ببساطة هدي انا ك user ال fun دي data او value وهتسرش بقا ان ال data دي هل هي موجودة ولا لا طب في الاخر هترجعلي ايه ترجعلي Pointer for this node لو لقت فعلا ال data دي وهنا انا هرجع اول match ها حتي لو في اكثر من Data دي متكررة ف انا برجع هنا ال first matching ها ففي ال fun دي هتحتاج بردو temp pointer تساوية بال head عشان تتحرك بيه زي ما عملت بالظبط في ال Display بس هيفرق فقط في ال While انك هتت check كل iterate هل ال data دي موجودة ولا لا ولو عديت علي كل ال data ومالقتش اي حاجة خالص هرجع في الحالة دي بعد ما ال while تخلص ه Return NULL 

تعالي نروح ل Fun Delete 
ممكن ابعت ل Fun Delete ال node الي عايز اعملها Delete علطول وممكن بردو ابعتلها الdata الي عايز احذفها وفي الحالة دي بردو هيDelete first matching ها لكن الافضل طبعا اني ابعت ال node ليه ؟ 
زي ما ال fun add ك logic هي بت add node يبقي ال delete بت delete node مالهاش دعوة بقا هي لسه هت Search علي ال data هي دي مش مسئوليتها اصلا صح ولا ايه بس يبقي ابعتلها node ينجم اريد اني احذفها 
ف احنا كدا في الاول هنسرش علي ال node الي عايز احذفها دي الاول عندي في ال linked list باستخدام fun Search ثم بقا لو لقيتها انفذ Fun Delete وامسحها من ال linked list طب هعمل ده ازاي طيب ال implementation  بتاع ال Delete هيبقي عامل ازاي 
مافيش حاجة اسمها overload في لغة ال C 
واحنا بن Delete قدامنا three cases وهما ايه بقا 
اولا ال Case الاولانية هي ان انت بت Delete node وهي ال node الوحيدة الي في ال Linked list 
ف بالتالي لما اشيل ال node دي هيبقي مافيش linked list اصلا صح ولا ايه يعني كدا بردو ال head هيبقي مشاور علي null وال Tail بردو هيبقي مشاور علي Null طب اعرف ده ازاي في الكود ان دي هي ال node الوحيدة الي عندي لما الاقي ان ال Head = Tail انهم هما ال 2 شايلين نفس عنوان ال node 
طب في الحالة دي نعمل ايه هنخلي ال Head & Tail = Null وخلي بالك ال node دي المفروض يحصلها free من ال memory في الاخر بس هناجلها دولقتي ها  طب دلوقتي لو ال linked list بقا دي مش الوحيدة وفي nodes كتير تانية المفروض نعمل ايه هنحط ده في ال else  وهنشوف بقا بردو في الحالة دي عندي مجموعة من ال Cases وهما 3 ليه بردو هقولك فهل ياتري ال node الي عايز اشيلها دي ال head ولا لا جايز تكون الhead طب هل ياتري هي ال Tail ولا لا ولا هي node في النص يعني ولا هي ال head or tail 
تعالي بقا ناخد case case ممكن تتنفذ ازاي ككود او logic حتي دلوقتي لو ال node is head هشيلها ازاي هعمل ايه يعني 
اولا هنخلي ال head بدل ما كان بيشاور علي اول Node هنخليه يشاور علي ال node الي بعدها وال previous الي كان بيشاور علي اول node لا هيبقي بيشاور علي null عشان هو دلوقتي بقا الhead 
![[Pasted image 20260622165105.png]]

وزيادة في التاكيد اخلي ال Next بتاع ال 3 الي هنا يبقي مش بيشاور علي ال 5 عشان كدا ابقي قطعت صله ال 3 بال linked list خالص 
- يبقي اول خطوة ننقل ال head 
- نخلي ال head ال جديد ال previous بتاعة ب null 
- نخلي ال next بتاع ال 3 في المثال ده تبقي مش بتشاور علي حاجة 
طب ال case بقا الي بعدها الي هي ولو ال node دي هي ال Tail هعملها ازاي ؟ 
ففي الحالة دي هحتاج انقل ال Tail اخليه يبقي في ال Node الي قبله واخلي ال next Pointer بتاعت اخر node تبقي ب null ال value بتاعتها 
ف حرفيا ككود هخلي ال tail يبقي بيساوي ال Tail ->Previous يعني يبقي بيشاور علي ال node الي قبله و ال tail -> next يبقي بيساوي null 
![[Pasted image 20260715124804.png]]

طب اخر حالة وهي اني عايز بقا اشيل node من النص يعني في المثال ده بيشيل ال 5 او ال 7 حتي لو الي قبلي head او بعدي tail مش فارقة هيبقي valid في اي case 
طب يعم تعالي نخلي حتي ال linked list كدا وعايزين نشيل ال 7 
![[Pasted image 20260715125129.png]]

اولا طيب شكل ال linked list بعد ما اشيل ال 7 المفروض يبقي عامل ازاي 
المفروض يبقي كدا صح 
![[Pasted image 20260715125258.png]]

ايه الي معايا في ايدي دلوقتي معايا pointer ref علي ال 7 فالمفروض اطلع نفسي من النص واخلي الخمسة الي قبلي تشبك في ال 9 الي بعدي ف المفروض هنا نخلي ال Next بتاع ال 5 يكون بيساوي ال 7 وال previous بتاع ال 9 يكون بيشاور او يساوي ال 5 صح كدا يبقي اذا لما نحب نشيل ال 7 نعمل ايه في ال else بقا 
ف احنا دلوقتي معانا ال p Delete دي ال current node الي عايز احذفها صح تمام يبقي هتحذفها ازاي 
هنسمي دلوقتي ال node بتاعك 5 دي انها ب A و ال 9 دي ب B تمام فدلوقتي هنعمل ايه المفروض 
ف المفروض نخلي ال A ال next بتاعتها تشاور علي ال ال B وال previous بتاع ال B تبقي تشاور او تساوي ال A ففعليا ده بقا يتنفذ ازاي ككود طيب 
طب ال A دي هنعملها Replace بايه ؟ هي عبارة عن ال previous بتاع ال P delete و ال B هي عبارة عن ايه ؟ هي عبارة عن ال P previous صح كدا يبقي الكود هيتنفذ ازاي بقا 
`pDelete->Prev -> Next = pDelete -> Next ;`// node 5 - > next = node 9
`pDelete->Next -> Prev = pDelete -> prev;` // node 9 -> previous = node 5 

![[Pasted image 20260716153621.png]]

 ال ``pDelete->Prev`  انت هنا ماسك ف ايدك ال pointer الي بيشاور علي ال 5 فلما تقوله arrow انت عايز حاجة من جوا ال node 5 ف عايز ايه ؟ عايز ال next بتاع الnode 5 عايزها ليه يعم عشان  اخد ال next بتاعها اخليه يشاور او يبقي بيساوي  ال node 9 
 وهكذا بقا في باقي الحالات ينجم كدا لما نحذف اي Node من دول احنا حرفيا قطعنا صله ال Linked list بال node دي خالص عمرها ما هتقدر توصلها تاني ولكن بقا ال node الي حضرتك شيلتها مثلا ال 7 لسه ال next وال previous بتوعها بيشاوروا علي ال 5 و 9 مع ان هي طلعت اصلا من ال Linked list ف logically زي ما قطعت صله ال Linked List بال node عايزين بردو نقطع صله ال node بال linked list وده هنعمله في سطر واحد حرفيا وهو 
 `pDelete -> Prev = pDelete -> Next = NULL ; `
لكل ال cases بتاعت ال Delete لاي node كدا بقا مستحيل لل node دي انها توصل لل linked list مرة اخري 
انت ك fun Add هل كنت المسئول عن ال Creation بتاعت ال node لا ف بنفس المنطق بردو هنعمل كدا في ال delete ف fun delete مش هي المسئولة عن ال free بتاعت ال node تمام ف المفروض fun اخري هي الي تعمل deallocation for node فمن خلال بقا ال p search الي ف ال main اقدر من خلاله اعمل free لل node 
![[Pasted image 20260718140606.png]]

كدا فاضل بس ال insert after ال fun بتاعتها 
ده بيبقي ال defenation بتاعها 
![[Pasted image 20260718140902.png]]
ال node الي عايز اضيف وراها وال node الجديدة الي عايز اضيفها 
فمثلا معايا ال linked list دي 
![[Pasted image 20260718141039.png]]

فدي اني عايز اضيف ال Node دي ورا انهو node مش من الاخر وخلاص 
فهي ليها cases اولا لو بعتلك مثلا node new 6 وعايز اضيفها بعد ال 9 يبقي كدا انا بعتلك ال P after ب 9 
ف اكني في الحالة دي بعمل add عاديه ف call fun add وابعتلها ال p after دي اصلا ومش محتاج اكتب كود جديد اصلا فلو لقيت ان ال p after دي بتشاور علي ال tail يبقي call add fun وخلاص طب لو ال p after بتشاور علي ال 5 يبقي انت في ال case دي عايز تحط ال 6 بين ال 5 و7 ف اولا انا عايز ال next بتاع ال 6 يشاور علي 7 و ال previous بتاعها يشاور علي ال 5 صح كدا صح اه و عايز ال next ال 5 بدل ماكان بيشاور علي 7 يبقي بيشاور علي ال 6 وال previous بتاع ال 7 بدل ما كان بيشاور علي 5 يبقي بيشاور علي ال 6 
فيحصل كدا 
![[Pasted image 20260718141746.png]]

 ففي 4 خطوات المفروض تعملهم عشان تتطبق ده صح والترتيب يفرق طبعا اكيد عشان ال node تتحط بشكل مظبوط 
 لو عايز احل مشكلة اني خليت ال data بتاعتي مثلا عبارة عن employee وال employee فيه كذا data ف مثلا ف كل مرة عايز مرة اسرش بال id ومرة اخري بال name ومرة اخري ب ال age ف كدا هضطر اكرر الكود بتاع ال search علي حسب ال variable عشان اقدر انفذ ده ف المشكلة دي ممكن احلها بكود واحد فقط لل fun search عن طريق ال ___pointer to fun___ 
 
 عشان الكود بتاعك يبقي clean اكثر شيل اي input or output operation مالهاش لازمة عشان زي مثلا انا found ال data دي او لا وهكذا ليه عشان ممكن استخدم الكود ده في operations اخري ف كدا اكني اقتصرته علي حاجة واحدة فاهمني فبلاش بقا يبقي في CRUD operations في print او scan او get char والحاجات دي مش clean خالص 
ف الكلام طيب ده اكتبة فين في ال User fun الي هنا هي بنسبالنا ال main fun مش اي حاجة اخري مش ف funs نفسهم ال بيعملوا اي operations 
ف ال fun الوحيدة الي حطينا فيها I/O operation هي ال Display لانها اصلا معمولة عشان ت Display او ت print فلازم اعمل جواها output operation 
لما افهم اي concept او Structure مبني ازاي ده بيساعدني اني استخدم ال Structure ده صح بعد كدا وده يبني عندي logic اني اقدر ابني my own structure ولو اضطريت لذلك في ال system او ال business الي شغال عليه 

![[ChatGPT Image May 27, 2026, 08_49_53 AM (2).png]]


![[ChatGPT Image May 27, 2026, 08_49_52 AM (1).png]]

[[DS2]]
