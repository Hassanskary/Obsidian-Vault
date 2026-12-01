## Delegate Equal Pointer to Fun 

> **A delegate is a type-safe function pointer**

يعني:

- الـ **Delegate** هو **نوع (type)**
    
- بيشاور على **method / methods**
    
- بنفس **signature** (return type + parameters)
    

📌 delegate = _reference to method(s)_
فهو Pointer شايل عنوان Fun 

في حاجة عندي بقت موجودة في اي Collection وهي _Collection Initializer_ شبة كدا ال Object Initializer ف دي بتخليني في ال List او اي Collection اني اعمل Initialization لاكثر من index في ال List مثلا بدل مابعمل object من ال list في سطر وبعدين استدعي ال fun add وافضل اضيف قيم اولية كدا فقدر من ال Collection Initializer اعمل ده وده مثال علي ذلك 
![[Pasted image 20251202062959.png]]

فرضا دلوقتي عايز اعمل Fun ت display الارقام ال Positive بس في ال List الي قدامك في الصورة دي ف هعمل ايه يلا بينا  
-  ف اولا كدا هحتاج ل fun عشان ت check هل الرقم ده Positive ولا لا وهحتاج ال fun الاساسية الي بتطبعلي الارقام ال Positive بس ط بعد شوية وقت احتجت اني check او اطبع الارقام ال even بس هلاقي نفسي محتاج 2 function كمان بردو بس مش بس هضيف function ت check for even لا انا هعمل بردو Copy & Paste للكود الي كتبتة بتاع Display Positive Number عشان اغير فيه اخلي يبقي في Function اخري ل Display Even Number 
- طب بردو احتجت اني عايز function تت Check علي ال Prime Number هتضر بردو اعمل نفس الكلام 
فكدا هتضر بردو اعمل ISEven & IsPrime & ISPositive و غير اني هكرر بردو Fun Filter الي بتطبع الارقام علي حسب عايز اطبع ارقام نوعها ايه Prime or Even or Positive فده طبعا مش Clean Code خالص مع ان اختلف ال business ولكن انا مضطر اعمل كدا ف عايز حل اني مش كل ما اختلف ال business اضطر copy & paste الكود واغير فيه شوية عشان انفذ فيه حاجة مختلفة بسيطة ف اعمل ايه بقا وخلي بالك بردو ده مشكلة الكبيرة ايه اني لو ال business Logic بتاعي اتغير بدل ما اغيرة في مكان واحد او Function واحدة يعني هضطر اني اغيرة في اكثر من مكان 
- فحل المشكلة دي باننا عايزين نستخدم ال Function دي مرة واحدة نكتب كود ال Filteration بتاع ال Fun مرة واحدة الي زي ده
![[Pasted image 20251202065910.png]]

فانا عايز الكود ده اكتبة مرة واحدة بس لكل انواع ال Filter الي هعملها واقدر استخدم ال fun دي مع كل الانواع 
فانا عايزها تبقي موجودة مرة واحدة بس وتبقي اسمها Filter بس مثلا ومرة انده عليها عشان ت Filter Positive ومرة عشان Even ومرة عشان Prime وهكذا بقا 
### الحلول بقا الممكنة لتطبيق ده 
-  اني اعمل input parameter اخر مثلا يبقي Enum واباصي فيه نوع ال Filter الي انا عايز اعمله داخل ال Fun فف الحالة دي هضطر بداخل ال Fun Filter اعمل if condation كتير عشان Check علي النوع عشان انفذه فكدا بقا في مشكلتين في الحل ده اولا هي اني هكبر الكود بتاع ال Fun Filter بال IF & Else الكتير الي هعملهم وايضا اني في كل مرة عايز اضيف Filter جديد هضطر اني اغير في ال Enum واغير في كود ال Filter Fun فده اول حل مع مشاكلة 
- اني اعمل interface عشان Generization Action وضامن ان كل مرة ال Input عبارة عن integer والي راجع bool بس مع اختلاف ال Logic ايه 
فده الي هيحصل 
![[Pasted image 20251202071525.png]]

![[Pasted image 20251202125903.png]]
وهخلي اني اخد input من class بي implement ال Interface ده وانا عارف ان الي جايلي ده بي implement أل interface ده ف جواه اكيد ال fun Check علي ال input او ال Number ألي جايلي ف استخدم بقا ال Check الي انا عايزو معاه ولازم كدا من برا يبعت object من class بي implement ال interface checkable ويقولي انه عايز يفلتر ازاي بانه في ال class دي هيبقي عامل ال Implementation بتاع ال Function Check عشان يفلتر بالطريقة الي هو عايزها 
وادي يعم ال Class الي هعملها وبت Implement ال Interface 
![[Pasted image 20251202131216.png]]

وابعت ال Object لل Fun كدا في ال Main 

![[Pasted image 20251202131321.png]]

الطريقة دي عيبها انك كل ما هتعوز تعمل filter بطريقة مختلفة هتضر انك تعمل class جديد ي implement ال Interface وتعمل Implementation لل Fun بالطريقة الي انت عايز ت filter بيها 
- بس الفايدة بردو اني الي عمل fun Filter عملها مرة واحدة بس ومش هيغير فيها خالص 
ف العيب في الطريقة دي زي ماقولنا انه كل مرة هعوز اعمل filter بطرقة مختلفة هعمل class جديد ف ده مكلف جدا طبعا ومش Clean Code اكيد في طريقة افضل 
- ف افضل حل بقا ايه => 
انا المشكلة في ايه اصلا في ال Fun بتاعت ال Filter هي في اني لما الطريقة بتاعت ال Filter بتتغير ال Fun الي بي Check بيها بتتغير صح ؟ 
فلو عرفت ابعت اسم ال Fun الي هستخدمها في ال Filter المشكلة هتتحل 
تاني عايز ابعت اسم ال Fun الي انا عايز Filter بيها ك parameter فكدا الموضوع هيتحل 
فانا عايز اعمل ايه Variable شايل عنوان ال Fun ومعلومات عنها ونقدر من خلال ال Variable ده اننا نعمل Execute ال Fun ف Welcome to Delegate 
ال Delegate هو Variable شايل عنوان Fun واقدر من خلاله اني اعمل Execution لل Fun 
وهو Object من class هيتعمل ويقدر يشيل معلومات عن ال Fun دي ويعملها كمان Execution 
فهو Variable Object هيشيل معلومات عن Function معينة عشان اقدر عن طريقة اني Execution ال Fun دي 
طب بقا هعمل الكلام ده ازاي 
انا دلوقتي عايز اعمل نوع من انواع ال Variable فلازم اكيد يبقي عندي Datatype عشان يبقي اعمل منه هذا ال Variable ف الحقيقة اننا عندنا Class اسمه ايه Delegate بس في مشكلة اني مش هعرف اعمل Object من ال Class ده ليه عشان هو Abstract Class طب ليه هو Abstract اصلا 
لان هل ال signature  بتاع كل ال Fun واحد اكيد لا ف ازاي هعمل object من ال Delegate ويبقي محددله    signature معين فده السبب يعني اني ماينفعش اعمل object من class Delegate 
- ف المنطقي والطبيعي اني لما ابقي عايز اشاور علي fun يعني اعمل حاجة تبقي شايله عنوان ال Fun ابقي عارف شكلها ايه ال Fun دي يعني بتاخذ كام Parameter وبترجع ايه وهكذا ف لازم ابقي محدد ال Delegate الي هعمله ده هيبقي شكله ايه عشان يبقي شايل ال Fun المناسبة علي حسب هو عامل ازاي 
- يبقي لازم وانا ب Create Delegate ابقي محدد شكل ال Fun الي هيشاور او يشيل ال address بتاعها وبما ان شكل ال fun مختلف يبقي هنحتاج انواع مختلفة من ال Delegate عشان نستخدمها وكل نوع هنستخدمة عشان يشاور علي fun ب Signature معين 
- ف الاول ه Declare نوع ال delegate عشان اخليه يشار علي Fun ب signature معين ف معني كدا حتي الان ان كل ما هيختلف ال signature بتاع ال Fun ه Create او Declare Delegate جديد 
طب ازاي بقا نعمل Delegate ب signature ل fun معينة عشان ناخد منه object يشاور علي ال Fun او اي Fun بنفس ال signature 
هنكتب كدا وهنشرح بالتفصيل كل حاجة عبارة عن ايه 
![[Pasted image 20251212232812.png]]

السطر ده عمل Creation ل Class جديد اسمه My Delegate بيورث من ال Class الاساسي Delegate هقدر اعمل Object من ال Class ده عشان يقدر يشيل عنوان ل Fun بتاخد input integer وترجع bool وال Compiler بالاختصار الي كاتبة ده هو بيعملي ده حتي اصلا ال Class ده فداخله Fun هو بردو الي عملهالي و هنستخدمها بعد شوية وعاملي Constructor وليله ساعدتك 

![[Pasted image 20251212233947.png]]
عملي  Constructor اهو ساعدتك وايضا وال Constructor ده يبيقولي انا ب Target حاجة معينة ايه هي امي عايز تبعتلي سيادتك ال Fun الي انت عايز تشاور عليها الي هي نوعها Bool يعني ب return bool وتاخد input parameter Integer فهو عايز هنا ايه اسم ال Fun بس يعني لو عملت كدا انا خلصت ال Defenation 
![[Pasted image 20251212234341.png]]

فانا هنا ماعملتش Calling لل Fun انا يادوب بس بعتلها اسمها ف بعد السطر ده دلوقتي بقا معايا object من My delegate جواه معلومات عن ال Fun IsPositive  ومن خلال ال Object ألي اتعمل ده اقدر من خلاله Execute ال Fun فانت السطر ده ماعملتش Execute لل Fun بردو ها انت يادوب باصتله ال Fun الي عايزو يشاور عليها مش اكثر من ذلك
ففي Fun بقا في ال Class ده هقدر اندها من ال Object الي عملته الي اسمه del1 ده اسمها _Invoke_ عشان ال Is positive الي عملتها هي بتاخد integer عشان اقدر بقا ابصاي ال integer ده ازاي وانا عايز اعمل calling لل fun من خلال ال Object ف ال Compiler بيعملي ال Fun Invoke دي اول ما اباصية لل Constructor تبقي بنفس ال Signature بتاع ال Fun بالظبط وانا كمان مش بعت اصلا اسم ال Fun لل Constructor ف اقدر وانا جوا Fun Invoke ايضا اكتب كود ي Execute ال Fun ألي هي هنا في المثال بتاعنا Is Positive 
![[Pasted image 20251213004631.png]]

فده الي هيحصل بقا اني في Invoke هستدعي او اعمل Calling لل Fun IS Positive عشان انفذها ياعني واديها ال item الي انا واخدة طبعا والي راجع منها هرجعهولك انا من هى invoke 
Delegate => مفضوض بوكله نيابة عني عشان يعمل كل حاجة 
يبقي لما اعوز انده ال Fun is positive كل الي هعمله اني هعمل Call ل Invoke وانا بقا جوا invoke هنده ال Fun Is Positive 
- يبقي قدرت عن طريق ال delegate اني اشاور علي fun معينة واقدر بعد كدا execute ال fun دي باني اعمل call لل Invoke الي بداخل ال object الي من ال class الي عملته وراث من ال Base Delegate 
ده Syntax Sugar يعني اختصار لكتابة معينة 
![[Pasted image 20251214134342.png]]
الشكلين دول واحد لو كتبت بالي تحت ال Compiler بيحوله للشكل الي فوق وكانك بتستخدم اسم ال Delegate اكنة اسم ال fun بتاعتك 
هلاقي بداخد del1 بردو في property اسمها method ودي بتبقي شايلة ال Defenation بتاع ال Fun الي هو بيشاور عليها 
![[Pasted image 20251214135011.png]]
فبناء علي ده بقا اقدر اعمل ايه دلوقتي اني اخلي ال Fun Filter بقا تاخد حاجة من النوع هنا في المثال الي شاغلين بيه من نوع My Delegate 

![[Pasted image 20251214135304.png]]

بالشكل ده بقا الي هيعمل call ل Filter لازم يبعت معاها Object من My Delegate وعلي حسب بقا ال Object ده بقا بيشاور علي انهو Fun بس اهم حاجة يبقي نفس ال Signature هيعمل Execute لل Fun الي بيشاور عليها  
لو بقا ال Object بيشاور علي IS Positive يبقي الكود الي فيه IF ده هي Execute ال Fun IS positive لو غيرها هي Execute غيرها وهكذا بقا 
وبعد شوية وقت اقدر اغير ال IS Positive واخليها IS Even كدا 
![[Pasted image 20251226170453.png]]

وانا بس ب Call ال Filter هبعت ال Del 2 بدل 1 عشان هو الي بيشاور علي IS Even  
ف ال Result حتي هتبقي كدا 
![[Pasted image 20251226170627.png]]

فانا كانت مشكلتي اني بكرر ال Fun Filter مع كل تغير لل Busines في الطريقة الي عايز ا Filter بيها ف دلوقتي بقت هي Fun واحدة بس بعمل Del يشاور علي ال Fun الي انا عايز يفلتر بيها بطريقة الي عايزها 
ولكن لحد الان انا بعمل ال Funs ال IS even & Is positive وهكذا 
##### useless => بلا فائدة 
- هل ممكن نشاور علي Fun in another Class في مكان اخر يعني اه اقدر اعمل ده طب ازاي تعالي نشوف 
لو عملت ال Class دي 
![[Pasted image 20251226195651.png]]

وعندي Method static واخري Non Static ال Static عادي هعملها Calling بالطريقة دي 
![[Pasted image 20251226195802.png]]
وتحت هبعت لل Filter ال Del 3 وتتنفذ عادي زي الباقي 
لكن بقا لل Non Static لازم اعمل Object عشان اقدر ابعت ال Fun او اعملها calling صح 
![[Pasted image 20251226195920.png]]
بالطريقة دي ,  طب ايه الفرق بين ال Object الاولاني والاخر حاسس عادي يعني مش هتفرق انا بعت بانهو او عملت calling بانهو ال 2 واحد ويطلعوا نفس ال Result ومش لازم يعني احدد لده Id مختلف عادي 
لا هو في فرق طبعا لاني طبعا ببقي عايز اعرف مين ال عمل calling وكدا واصلا انا لما بعمل object ببعت ال Object ده ل Invoke عشان تعمل بيه Calling لل Fun بداخلها لكن لو ماكنتش بعمل ده كانت بقا هتعمل New object مالهوش علاقة بال object الي انا عملها Create الي كل واحد فيهم ليه State خاصة بيه بقا انا محتاجها اصلا 
![[Pasted image 20251226200732.png]]
ده معناها اني ماسجلتش بس معلومية انا هنده او اعمل Calling لانهو Fun لا كمان مسجل في ال Target انا هنده ال Fun دي ب object ايه وال ID بتاعه ايه كمان يعني بقا معايا ref من ال Class هستخدمة عشان اقدر Execute Fun وليه بعمل كدا لاني جايز جوا ال Fun دي انا بستخدم ال data بتاعت ال object المعين ده ف حاجة زي ال ID المختلف لكل object او Name أو اي Data اخري بقا ف ممكن بكون بستخدم ال data دي وانا Execute ال Fun فماتجيش تقولي ان ال object مش بيختلف يعم في Execute ال Fun 
![[Pasted image 20251226201403.png]]
عملية ال Debugging 
يبقي ال Property Method بعرف منها انا ه Execute انهو Fun وعن طريق ال Target بانهو Object ه Execute ال Fun دي ودول موجودين في ال Class My Delegate ال Compiler بيعملهملي 
طب واحدة بقا Syntax Sugar ممكن اكتب كدا بدل السطر الي فوق 
![[Pasted image 20251226215531.png]]
بس انت بتكتب كدا وهو بينفذ زي الي فوق ها 
في Syntax Sugar ممكن اصلا ما اعملش object يشاور علي ال Fun الي عايزو ينفذها اصلا يعني ممكن ما اكتبش كدا مثلا 
![[Pasted image 20251226220031.png]]
واعمل كدا علطول 
![[Pasted image 20251226220051.png]]
ابعتلة اسم ال fun الي عايزو ينفذها علطول وال Compiler مشكورا هو هيلاقي في ال Filter فوق انها بتاخد Input parameter ref from My Delegate ف هيتاكد الاول هل ال Fun is Positive الي مباصيها دي نفس ال Signature لو اه فهو من نفسه هي Create Object من ال My Delegate يشاور علي ال Fun IS Positive ويبعته لل Filter عشان تتنفذ 
![[Pasted image 20251226220408.png]]
الي تحت بيترجم للي فوق في ال Back ground 
لو ال object الي انا بعمله من delegate هستخدم كذا مرة في كذا حاجة ف هروح اعمله ده اكيد مش هستخدم الطريقة المختصرة ولكن لو هو بستخدمة مرة واحدة في اني اشاور علي fun وابعته ل fun أخري عشان يحصل لل fun دي Execution يبقي اعمل الطريقة المختصرة اسهل اكيد 

- ليه السطر ده برا class Program 
![[Pasted image 20251226225902.png]]
لاني هنا انا بعمل اصلا Class جديد ف اكيد مش هيبقي داخل Class Program الا بقا هيبقي inner 

في حل ل حوار اني كل ما هغير طريقة ال Filter هعوز Create New fun زي IS Positive او Even وكدا ف في حل اسهل في الحتة دي ممكن استخدمة وهي اني استخدم Concept حلو جدا اسمه __anonymous Fun__ يعني Fun من غير Fun بس ركز ارجع للاصل ها عشان كل حاجة مختصرة هي بتترجم في الاخري للاصل وبتتنفذ زي الاصل اصلا مش بطريقة الي بتكتبها 
ال anonymous Fun هي Fun بيحصلها Creation on the fly وال Compiler بردو مشكورا هيعملك object من ال My delegate ويخليه يشاور علي ال anonymous Fun دي 
**Anonymous functions** are functions without a name.  
You can use anonymous functions to create delegates or expression tree types.  
Anonymous functions are used to encapsulate a block of code that you want to pass as an argument to a method.

## الغرض منها (Why it exists)

Microsoft بتقول إنها تُستخدم من أجل:

1️⃣ **Create delegates**  
يعني تستخدمها كقيمة تتخزن في `Delegate` 

2️⃣ **Create expression trees**  
خصوصًا في LINQ و Entity Framework

3️⃣ **Encapsulate logic temporarily**  
تغلف كود صغير وتبعته كـ parameter

> **ال Anonymous Function = دالة مؤقتة + بدون اسم + بتتبعث كقيمة**

✔️ Anonymous Functions:

- **Syntax Sugar** ✅
    
- **Clean Code tool** ✅
    
- **Not a performance feature** ✅
    
- **Compiler rewrites them** ✅
    

❌ مش:

- Feature سحرية
    
- ولا أسرع من methods
ال Implementation بتاع ال anonymous fun ازاي بقا 
الطريقة الاولي كدا 
![[Pasted image 20251227140912.png]]
ال delegate هنا دي keyword عشان اقول لل Compiler فيها ان دي anonymous fun 
الي بيحصل هنا ايه بقا ان ال Compiler هي Create fun مالهاش اسم هيلاقيها بنفس ال Signature الي مستنياه ال Fun Filter ف هيروح عامل object من ال My delegate يخليه يشاور علي ال Fun دي 
وده الاسم الي اختاره ال Compiler لل Fun 
![[Pasted image 20251227141726.png]]

في ف ال target inner class اسمه  .<>c د اسمه ايوا ماتستغربش 
![[Pasted image 20251228131342.png]]
ده inner class اتعملك واتحط جوا class program واتحط جواه ال fun ال anonymous 
يبقي تاني فايدة منه ان ال Compiler بيستخدمة عشان ي create فيه anonymous method عشان ماتبقاش ال Fun دي جوا class بتاعي تبقي في class لوحدو 
لو ال case اني هحتاج ال fun مرة واحدة بس ابعتها او استخدمها هي مرة واحدة بس وبعد كدا مش هحتاجها يبقي في الحالة دي الافضل اني استخدم ال anonymous fun 
لكن لو ال case بتاع ال Fun كبيرة يعني ال Fun كبية اكثر من سطرين او بحتاجها اكثر من مرة في الاستخدام اوعي اياك تعملها anonymous fun 

- الطريقة الافضل والمستخدمة بقا في كتابة ال anonymous fun ال _Best practice_  اكتبها ازاي بقا او implement ازاي 
ال compiler قالك ايه في حاجات في الكود القديم وانت بت implement ال anonymous fun ممكن اعرف detect ها من غير ما تكتبها اصلا 
![[Pasted image 20251228133326.png]]
ف الي هقدر اعمله detect هنشيله تمام ينجم 
اولا كدا ال Fun Filter فوق مكتوب انها بتاخد حاجة من My Delegate فانت مش محتاج تكتبلي ان الكود ده Delegate يبقي دي اول حاجة هتتشال ال Keyword delegate لقيت بردو انه مستني Fun Signature بتاعها انها بتاخد int  يبقي انت مش محتاج بردو تكتبلي int عرفت بردو من ال Signature انها بترجع Bool يبقي مش محتاج تكتبلي return لاني عرفت ان ال `item >0` دي بت Evaluate علي bool يبقي نشيل بردو return وهي عبارة عن سطر واحد يبقي محتاج تحط care Braces  وايضا تحط semi colon هما كدا كدا سطر واحد يعني 
ومدام بردو هو input parameter واحد يبقي مش محتاج تحط القوسين 
![[Pasted image 20251228134430.png]]
وصلنا بكدا بس انا مش قادر افرق لما وصلنا لكدا بين ال input وبين ال body ف عشان نفرق بينهم هنحط مابينهم arrow ويبقي ده الشكل بتاع ال anonymous Fun 
![[Pasted image 20251228134556.png]]
ويسمي ال expression الي كتبناه ده اسمه _lambda expression_ فهي بديل لل anonymous delegate 
وعلي مستوي ال Readability هي اكيد افضل 
وهي مكونة من 3 حاجات 
1. Input parameter
2. Expression Body 
3. Expression Operator (arrow)
ف الكلام ده بيتقرأ ازاي Given input parameter الي هو علي الشمال وبعد ال Arrow return الحاجة بقا سواء كانت ايه 
وال lambda Expression دي بردو في الاخر هتتحول ل anonymous Fun ها يعني في ال Compilation هترجع للاصل 
طب لو ال Fun بتاعتي بتاخد اكثر من input parameter وقتها هحطهم في قوس بقا بالطريقة دي 
![[Pasted image 20251229002712.png]]
طب لو ال body عبارة عن اكثر من Statement في الحالة دي هيبقي لازم احط ال Care braces وايضا مع نهاية كل Statement احط ال Semi colon وايضا في اخر سطر اكتب ال Return 
بس نرجع تاني ونقول ارجوك لو ال Fun بتاعتك اكثر من Statement ارجوك اعملها Fun عادية اصلا 
بعد كدا خلي بالك حياتنا كلها هتبقي استخدامنا لل Lambda Expression 

حيلنا معظم المشاكل ولكن الان في مشكلة بقا لسه ما حلنهاش 
وهي ان كل بقا ما اغير ال Signature بتاع ال Fun الي عايز اشاور عليها عشان اقدر اعلمها implementation هعمل delegate جديد بالطريقة دي 
![[Pasted image 20251229003706.png]]
هل اقدر اعمل حاجة شبة كدا 
![[Pasted image 20251229004025.png]]
لا لاني عملت اصلا delegate بنفس ال Signature ف ده Class وده Class اخر مينفعش اكتب السطر الي كاتبة ده طبعا ف مينفعش طبعا اعمل object من ده واشاور عليه ب Ref ب class اخر 
ف ميكروسوفت الله يكرمها عملت مجموعة من ال Pre define Delegates 
الي تقريبا هتغطي كل احتيجاتك وكل ال Signature الي تتخيلها ولو يعم لقيت Signature مختلف مش موجود اعمل يعم your own Delegate بالطريقة دي 
ممكن في Fun Filter الي احنا عاملينها نعملها Generic ونخلي بردو ال Delegate Generic هذا يجوز عادي واهو 
![[Pasted image 20251229005015.png]]

ودي هتبقي ال Fun Filter 
![[Pasted image 20251229005036.png]]

اشهر ثلاث Delegate جاهزين بنستخدمهم دايما هما 
1. FUNC 
2. Predicate 
3. Action 
![[Pasted image 20251229064739.png]]
تقريبا شبة ال My Delegate بتاعنا 
فكدا في حالتنا دي هنعمل كدا 
![[Pasted image 20251229064918.png]]
وانت بتتعامل مع Predicate عادي تقدر تبعت Lambda Expression او Anonymous Fun وال Compiler مشكورا هو بقا هيعمل object من Predicate ويبعت لل Fun Filter واقدر اعمل بقا اي حاجة وابعت باي طريقة زي ماكنت بعمل مع My delegate اختار اي طريقة passing بيها ال Fun براحتي عادي 
- طب هل ينفع ابعتله object من ال My delegate اكيد __لا__ لان ده Class وده class زي ما قولنا 

ال Compiler بي Detect نوع ال T من ال Parameters المبعوتة ف انا عامل ال List من نوع integer وب Iterate بداخل Fun Filter عليها يبقي اكيد ال Object الي من Delegate بردو integer 
عشانا كدا هو قدر ي Detect عليه هنا 
![[Pasted image 20251229065920.png]]

### FUNC => له اكثر من نسخة حوالي 17 
وهو بيستخدم دايما مع Fun ال Signature بتاعها انها برتجع حاجة اي value لازم تكون بت Return حاجة مش مهم انها تاخد Input بس المهم انها بت Return Value 
![[Pasted image 20251229070428.png]]
مثلا كتبت كدا دي معناها انها مش بتاخد input اصلا ولكن بترجع Double وادي الاثبات يعم 
![[Pasted image 20251229070522.png]]
طب انا دلوقتي عايز اكتب lambda Expression مش بتاخد value وبترجع Double اكتب ده ازاي 
![[Pasted image 20251229070826.png]]
طب لو كتبت كدا دي معناها ايه 
![[Pasted image 20251229071000.png]]
دي كدا هي بتاخد Input integer وبترجع String 
يبقي قاعدة اخر __datatype بيكتب هو ال Return__ 
![[Pasted image 20251229071223.png]]
اهو بتاخد integer وبترجع string 
هيبقي بقا في نسخ اخري تاخد بقا two parameter وترجع Result وفي تلاتة واربعة لحد 16 Parameter وترجع Result اكثر من كدا اعملها انت بقا ينجم وطبعا النوع ده مش نسخ لان كله Generic بيفرق في النسخ بعدد ال Parameter وفي اول نسخة الي هي مش بتاخد حاجة وترجع Result 

طب لو انا بقا عايز اشاور علي Fun بتاخد Input ومش بترجع Result يعني بت print مثلا الي هي void استخدم ايه بقا الحاجة الثالثة الي هي 
![[Pasted image 20251229071919.png]]
اكيد مش هقدر اكتب كدا لان void مش datatype ومافهاش return 
ف عشان كدا عملولنا ال Delegate _Action_ فهو بياخد لغاية 16 parameter ومش بيرجع او Return value اكنه void ف اقدر اعمل حاجة شبة كدا 
![[Pasted image 20251229072326.png]]
وده الاثبات اهو انها بترجع Void 
![[Pasted image 20251229072407.png]]

طب بقا لو عايز اشاور علي Fun مش بتاخد Parameter وايضا مش ب return حاجة في الحالة دي استخدم ايه 
عملولنا Action non generic 
![[Pasted image 20251229072651.png]]
![[Pasted image 20251229072706.png]]
مش بياخد اي input ولا بي return اي value لانه Void 
__________________
____________
[[Day6_2]]











