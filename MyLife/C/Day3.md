# Arrays 
**الـ Array (المصفوفة)** هي **مجموعة من العناصر (values)** من **نفس نوع البيانات (same data type)**، بتتخزن في **أماكن متتالية في الذاكرة (contiguous memory locations)**، وليها **اسم واحد** بنقدر نستخدمه للوصول لأي عنصر فيها باستخدام **index (الفهرس)**.
ثانيا ليه اتعملت اصلا  
لو انا عندي مثلا مجموعة طلبة مثلا 10 ف كل طالب له اسم فكدا في الحالة دي لو مش معايا ال array هضطر اعمل ايه من وجهة نظرك اني هعمل 10 variable مختلفين وكل واحد منهم هتعامل معاه بشكل منفصل عشان اقدر اعمل processing علي كل واحد طب لو استخدمت لوب وvariable واحد طلعا هذا مش حل عملي لانه هيحتفظلي باخر اسم فقط فيهم في كل لفة ف الحالتين هما مش مثالين وفي مشكلة فعلا ف
وبردو اني قررت مثلا عايز ازود عدد الطلبة دي ل 30 هل منطقي اني اعرف 30 variable عندي واعمل 30 scan 
_عشان كدا جات ال array عشان تحل المشكلة دي بقا_ 
-  ف ال array هي Structure ونوع جديد في تنظيم البيانات في ال Memory وهي Series of elements هتتحجز ورا بعض في ال memory 
ف الميزة ان كل ال elements الي في ال array دي هقدر اعملها access باستخدام اسم واحد فقط وهو اسم ال array 
How to defination array 
dataType arrayName[size]; 
#EX 
`int numbers[3]; // مصفوفة من 3 أرقام صحيحة`
و ال 3 element دول هيبقوا ورا بعض في ال memory وثانيا لازم يكونوا من نفس ال datatype 
ف اي لغة typed Language او strongly Typed Language فهي بتتخزن فيها اي data structure لازم من نفس النوع يعني Homogeneous 
🔹 **الخلاصة:**  
الـ array في C لازم تكون **Homogeneous** لأنها مبنية على: ,وهي تشيل values من نفس ال datatype 

- تخزين متتالي في الذاكرة
    
- كفاءة وسرعة
    
- بساطة في التعامل
وبردو زي ما قولنا ان ال Variable لو ما ادتهلوش initial value هياخد قيمة Garbage ف نفس الكلام في ال array لو ما ادتش ال element الي فيها initial value هياخدوا قيمة garbage 
طب ازاي اصلا اديهم قيمة Initial ال implementation أزاي بشكل ده 
`int arr [ 4 ] = {3 , 5 , 9 , 2 , 4};` 
طب هل ينفع اني عامل مثلا array من 5 element واعمل initialization ل 2 او 3 بس اه عادي هذا يجوز طب ايه الي هيحصل للباقي ف الباقي هيكون ب اصفار 
#EX 
`int arr [ 4 ] = {3 , 5 };`  
ف باقي ال element ال value بتاعتهم هتبقي باصفار عشان كدا بنقول لما تعوز تعرق كل ال element في ال arrays ب 0 اعمل كدا `int arr [ 5 ] = {0};`  انت كدا قاصد بس تعرف اول element تديله initial value ب 0 لكن بردو خليت باقي ال element تاخد initial value ب 0 بدل ال garbage value 

![[Pasted image 20251023152411.png]]

يعني هنا انا مش ب initialize كله ب 3 هو اول واحد بس وبعدين ال compiler لما يعرف اني عملت initialize ل 1 element او اكثر بيعملي هو automatic للباقي ب 0 

طب ممكن وانا بعرف ال array ما ادهاش  initial size اه ينفع عادي بس في حالة واحدة انك لازم تعمل initialization لل array  بمعني ايه بردو 
    `int arr[ ];`  this error because must add size for array in compile time 
طب ايه الي ينفع 
    `int arr[] = {1 ,3 ,4};` this correct 
لاني ك compiler هلاقي انك بت Initialize 3 element في ال array ف بالتباعية  هخلي ال size ب 3  في ال compile time 
زمان قبل C11 كان ماينفعش تعمل كدا 
     `int x= 3;`
    `int arr[x] = {1 ,3 ,4};`
او ان x اخدها من user في ال runtime كان زمان هذا لا يجوز واصلا بقا اني كاتب x=3 دي بردو ال x بياخد القيمة دي ويتواجد في ال memory امتي في ال runtime ايضا فف الحالتين هذا لايجوز 

طب ازاي بقا اقدر اعمل access لاي element في ال array وكل element في ال array بيبقالو حاجة اسمها index رقم بيعبر عن ترتيبة في ال array والعد عندنا بيبدأ من صفر فمثلا لو كتبت كدا 
`arr[0] // access first element in array`
ف Once اني قدرت اعمل access لاي element في ال array فلو عملت كدا `arr[1] = 10`
يبقي كدا بحط فيه قيمة ولو العكس يبقي باخد قيمتة بخزنها في variable اخر وهكذا ولو ظهر في printf يبقي بطبع قيمتة لو scanf يبقي هاخد من ال User ال value بتاعتة 
طب انا بقا عايز اخد كل القيم من ال user لل elements بتاعت ال array ايه افضل حل لهذا هو اللوب عادي اكتب كدا arr[x] = 10 لو خلاص انا عملت creation لل array ب fixed number ف بعدها اقدر اعمل access لelement معين في ال array باستخدام متغير اكنه هو index لل array ف عشان كدا قدرنا اننا نعمل كدا 

    for take value 
    for(int index =0; index < 5; index++)
    {
       scanf("%d",&arr[index]);
    }
    for Print value
    
    for(int index =0; index < 5; index++)
    {
       printf("%d",arr[index]);
    }

في مشكلة بقا ممكن تحصلي وهي اني لما حددت size معين لل array ف استخدمت ال array دي في كذا لوب بقا وكذا processes فهلاقي اني لو قررت اغير في ال size الموضوع هيبقي صعب وممكن انسي في مكان اغير size وهكذا بقا ف ايه الحل بقا 
ف عندي preprocessing Instruction  ال Compiler بينفذها زي ال Include كدا قبل ما يروح ينفذ الكود 
وهي ايه بقا تحللي المشكلة دي وهي ال Define 
فانا لو عملت كدا 
`#define size 5 ` // find & replace only  // find size & replace size 5
فبقول لل compiler في السطر ده قبل يانجم ما ت Compile ال app و الكود الي كاتبة يعني 
دور علي اي كلمة اسمها size وشيلها وحط بدالها 5 فممكن اكتب بدل size اي حلجة تانية تبقي replace عادي انا حر ف ده بيحصل قبل ال Compilation 
فلو عملت كدا حاليا 
`int arr[ size ]` 
هل size ده variable اكيد لا فانت اصلا لما تيجي تعمل compile هو مش هيبقي موجود ف هيبقي بداله ال 5 
ف بالتالي لكل ما اجي اغير ال number of size هغير علي الرقم الي جمب define وبعد size وهياثر علي app كله وانا لو عملت variable اكيد اسمه size طبعا compilation error ليه عشان قبل ما يعمل compilation هيعمل كدا int 5 ; ف ده طبعا غلط 
طب لو انا بقا خرجت عن حدود ال array يعني مثلا ال array ال size بتاعها هو 5 ورحت كاتب كدا arr[6] ايه الي هيحصل في ال case دي اولا ال compiler مش هيعترض علي ده ولا في اي لغة لانه ك syntax هو صح جدا ولكن بقا لما اعمل run في ال runtime ايه الي هيحصل لكن ده **سلوك غير مُعرّف (Undefined Behavior)** ده المفروض الي يحصل لكن ساعات بيعدي عادي ومش بيحصل مشكلة تعالي نعرف ليه 
في اللغات الحديثة (زي C#, Java, Python)  
لو عملت كده → يطلع Error: _Index out of range_  
لكن في لغة **C** الوضع مختلف 😬
###  في C: مافيش حماية حدود (No Boundary Checking)

الكمبايلر **ما بيعملش أي فحص** لحدود المصفوفة وقت التشغيل.  
هو بيثق فيك كمبرمج إنك مش هتغلط.  
فـ لما تكتب `arr[6] = 19;`، هو ببساطة بيحسب:

`address = base_address + (6 * sizeof(int))`

ويحط القيمة 19 هناك، **حتى لو المكان ده مش تابع للمصفوفة أصلاً!**
- ممكن يطبع 19 زي ما حصل عندك ان ممكن يكون ال memory الي محجوزالك اصلا اكبر من size ال array في ال ram ف ال addresses space الي مجوزلك هو اكبر من اخر مكان في ال array فف الحالة دي ال OS مش هيعترض عادي ولكن بقا المكان ده الي بعد اخر size في ال array هل هو فاضي ولا اتاخد ل variable اخر فلو فاضي يبقي عادي وهيطبع 19 ويطلع نتائج مظبوطة 
  لكن بقا لو مش فاضي وهو مخصص ل متغير اخر فانت كدا اصلا غيرت في قيمة المتغير ده 
    
- ممكن يطبع رقم غريب لاني بقا غيرت في المتغير الي فوق ده بعد السطر ده لما اجي اطبع هيطبعلي رقم غريب 
    
- ممكن يعمل Crash ويجبلك runtime error عشان ال memory ألي محجوزالك هي قد ال size ال array بالظبط لان انت مش بس طلعت برا ال boundary بتاعت ال array انت طلعت كمان برا ال addresses space بتاعتك الي في ال memory 
    
- ممكن يخرب بيانات متغيرة تانية في الذاكرة

فف ال C الدنيا سايحة لا تأمنها ينجم ف ل logically غلط اني access مكان خارج ال array ف الاحسن اخد بالي
 كون ان ال array هي **Homogeneous** فهي كلها مزايا والمفروض كل logic وك business هما كان لازم يبقوا جاين من نفس ال domain عشان احنا فوق لما قولنا عايزين نجمع ال 10 variable بتوع الطبة ف container او structure ف استخدمنا ال array فهما نفس datatype ونفس ال domain ف مش طبيعي اني اعمل ال array تاخد datatypes مختلفة هذا لا يطبق ال logic بتاع ال array اصلا واصلا كمان علي مستوي ال implementation هواجة مشاكل اني لازم ابقي عارف كل index ال datatype بتاعتة ايه عشان اقدر استرجع ال data صح 
 - يعني لو عندي 5 درجات حرارة integer و 5 طلبة لهم درجات integer بردو ف الصح اني اعمل لكل واحد فيهم array لان كل واحد فيهم له domain مختلف 
 يبقي ال array تجمع مجموعة من ال elements المنفصلة يعني درجة الطالب ده مالهاش علاقة ب درجة الطالب الاخر يعني كل index مش معتمد علي التاني هااا مهم جدا دي 
 - اسألو قبل ان تسألو 
 ___________________
 ### Tow Dimensional array 
 هي بتحل مشكلة ايه بقا ان دلوفتي مثلا عندي مجموعة درجات حرارة تبع محافظة اسيوط ف انا جمعت ف  array واحدةطب دلوقتي لقيت مجموعة درجات حرارة اخري لاسكندرية واخري للقاهرة واخري للمنيا وهكذا ايه بقا الحل ؟ ف الحل انك هتقول لكل واحدة هعمل array ف كدا كل نوع بقا همشي عليه لوب ف ده مش حل فجيه هنا بقا حل ال   _Tow Dimensional array_  ف هجمع بقا كل ال arrays في array واحدة 
 
 ![[Pasted image 20251105174744.png]]
 
التعريف ازاي 
    `int arr2d[3][4];`
طب عايز اعمل initialization 
    `int arr2d [3] [4] = { {1,2,3,4}, {5,6,7,8}, {9,10,11,12} };`

كل care Brace عبارة عن row في ال  Tow Dimensional array  
- وبردو نفس القاعدة موجودة اني لو سبت row من غير ما اعمله initialization او Index حتي هيبقوا او يبقي بصفر 
- واقدر بردو ما اكتبش ال Size وانا ك Compiler اقدر detect او اعد ال element قد ايه واعرف ال size قد ايه 
ال Iteration بقا فيه ازاي من حقي اني امشي Row by row او Column by Column وده علي حسب ال Logic بتاعي انا براحتي انا حر وانا بردو الي حر ابقي مقرر ال row تمثل ايه وال Column عندي تمثل ايه 
- مافيش حاجة في ال C اسمها Dynamic Array 

 `for (int indR=0; indR <rows; indR++){`
        `for(int indC=0; indC<cols; indC++){`
            `printf("%d ",arr2d[indR][indC]);`
        `}`
         `printf("\n");`
    `}`


Debugging 
![[Pasted image 20251105190951.png]]

[[C/Day4]]
