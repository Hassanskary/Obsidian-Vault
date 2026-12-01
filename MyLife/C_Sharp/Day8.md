## Sequence 
> **An ordered collection of elements that can be enumerated.**
عناصر مرتبة قابلة للتكرار (Iterable / Enumerable) 

في البداية كدا لو عملت Fun بترجع List ف اولا لو بدل list خليتها I Enumerable الي ال List بتعملها Implement ف عادي اكيد 
زي كدا 

![[Pasted image 20260118182609.png]]

ف بنسبالي دلوقتي ال Fun Sequence دي هي تعتبر ال data source بتاعي المصدر يعني الي بجيب منه ال data فف ال main 
![[Pasted image 20260118182747.png]]
علي مستوي ال Memory بقا ايه الي حصل 
![[Pasted image 20260118182930.png]]

ال Fun seq عملت هي Object من Class List وجهزتة وحطت فيه ال data زي ما حصل ككودينج داخل ال Fun ولما انت بقا عملت calling لل Fun Sequence ف رجعلك ايه ref ل هذه ال data وهو من I Enumerable   فانت استخدمت ال ref ده عشان توصل لل data وتبدأ ت Iterate عليها وتشتغل عليها صح تمام 
ف الي حصل يعني ان ال data اتعملها load كلها مرة واحدة ليك من Data source Sequence فانت بقا بدات تشتغل عليها 
- انا دلوقتي عايز اغير حاجة في ال Fun Sequence عايز اعمل كدا وهنعرف ليه 
![[Pasted image 20260118183623.png]]
طبعا ال Compiler بيشتمني دلوقتي ليه عشان ال Fun المفروض بترجع Enumerable of integer وانا هنا برجع integer بس والسبب الثاني ان ازاي ب return اكثر من حاجة في ال Fun مانا بعد اول return هرجع ومش هاجي تاني وهيبقي ال Fun خلصت كدا 
بس انا هحل كل ده الان باستخدام __Keyword Yield__ 

![[Pasted image 20260118184107.png]]

وال Compiler مش معترض اهو بالي اكتب ده طب ليه بقا 
ولو عملت run هلاقي ال result راجعة تمام 
![[Pasted image 20260118184302.png]]

- فدلوقتي عايزين نعرف ازاي method بترجع Enumerable رجعت integer at a time و ازاي fun بترجع اكثر من return 
تعالي نستغرب اكثر كمان دلوقتي لو عملت comment لل for each وعملت فقط Call لل Fun Sequence

![[Pasted image 20260118184725.png]]

كدا ف المفروض ايه الي يحصل ان ال Fun Sequence فقط لو فيها Print ده بس الي هيطبع زي كدا 

![[Pasted image 20260118184812.png]]

لكن بص لما اعمل Run 
![[Pasted image 20260118184836.png]]
ولا اي بتنجان ماطبعش حاجة اصلا هو كدا اكنة مادخلش جوا ال Fun اصلا ايه العبط ده بقا 
تعالي بقا نفس كل ده بيحصل ليه 
اولا من زمان ال Fun لما كان اسمها Routine كانت بتندرج تحت حاجتين __Sub Routine__ ودي الي Fun العادية الي علطول بنستخدمها فكانت كل ما اعملها Call بتتنفذ فيها ال Fun من الاول واول Return بتقابلها تنهي بيها ال Fun 
و في نوع اخر بقا اسمه _Co - Routine_ ف ده اول مرة بتعمل فيه Calling لل Fun يبدأ من الاول عادي وفي مثلا سطر 4 روحت عامل return فلما اجي Call fun again مش هيبدأ execution من الاول لا هيبدأ من اخر حاجة انت وقفت عندها الي هي في المثال ده سطر 4 يعني 

![[Pasted image 20260118202702.png]]

فانت عند المستطيل ده عملت Return لما تيجي ت Call Fun تاني هيبدأ من تحتها الخط الازرق ده 
ف اول حاجة عملتهلنا ال _Yield Return_ انها حولت ال Fun من Sub-Routine ل Co-Routine فف كل مرة انت هتنده فيه ال _Yield Return_ هتبدأ مع اخر مكان انت وقفت فيه 
والي عملته تاني _Yield Return_ انها خلت ال Fun ماتبقاش عادية لا دي تسببت في new Concept اسمه _Sequence_ فبقا في ال Concept ده ال Data source الي بيجهزلك ال data ويبعتهالك واحدة واحدة مش بيبعتهالك مرة واحدة ك Package كدا فلا هي بتقسمها بقا  وده اسمه ايه بردو Connected Mode  دي ال Co-Routine و Disconnected Mode هي ال Sub  

- اولا كدا ال Yield لازم تشتغل مع Return type ل Fun برتجع I Enumerable وتكون Of أي Datatype بقا انت بتعملها Return يعني انا بعمل _Yield Return ل 1 & 2 & 3 يبقي ال Enumerable هتبقي of integer_ 
كان في ال Enumerable بيبقي معاك Enumerator وده هو المسئول عن عملية ال Iteration وكان هو بردو بيقدر عن طريق ال Fun move next وال Property current كان بيقدر انه يجيب ال item الي عليه الدور وتشتغل عليه في ال For each وانت لو بتعمل ده بايدك كنت عادي تقدر تتحكم في ال Counter بانه مايزدش ب 1 عادي وممكن يزيد ب 2 او 3 ف الي بيكتب ال  Enumerator هو الي بيقرر ازاي هي iterate ف ايه الي هيحصل بقا 
لما تكتب كدا 
![[Pasted image 20260118204940.png]]
ال Compiler بيفهم علطول انك عايز تحول ال Data بتاعتك ل Sequence ترجع واحدة واحدة وبناء عليه ال Compiler هيعمل ايه 
اولا ال Compiler هيCreate new class اسمه ايه معرفش بس المهم ان ال Class ده هيكون بي implement `IEnumerable` ومدام بيعمل ده اكيد هيبقي جوا ال Class ده Get Enumerator Method طب ال Method `GetEnumerator` بترجعلك object من I Enumerator ال Class الوسيط الي انت هتستخدمة عشان ت iterate 
بس كدا لا ده هيعملك بردو Class اخر بي Implement `IEnumrator` وبما انه الي هيعمل ال Class ده يبقي هو الي هيعمل بردو Fun Move Next وال Property Current ولحد الان احنا مش عارفين هو هي implement Move next ازاي كان زمان بزود ال Current ومعايا access علي ال array وبقدر return وكدا يبقي لحد الان ده الي هيعمله ال Compiler اول ما يلاقيك كاتب Yield 
وال Compiler هيتفق معانا اتفاق هيقولك لما انت ينجم تعمل Calling لل Fun انا مش ه Execute ال Fun امال هتعمل هرجعلك _Object من ال Class الي مش عارفين اسمه ده الي بي Implement `IEnumerable`_ وقولنا ان ال For Each كانت اختصار لده  

![[Pasted image 20260118210318.png]]
يعني لما اكتب For each هي اصلها كدا صح 
طب دلوقتي انا خدت ال Object من ال Class ألي انت عملتهولي تمام في ref data و عملت Call لل Class الوسيط Enumerator عشان اقدر انفذ ال Move Next انت بقا يعم ال Compiler بتعمل ايه جوا Fun Move Next 
جوا ال Move Next بقا انا هروح Physically بقا اعمل Calling for Fun Sequence 
ف الي هيحصل هيرجعلي اولا object من ال Class الي بي implement I Enumerable ثم هيخش بقا في ال While هيلاقي move next ف هروح منفذ ال Fun Sequence ثم ترجعلي 1 وبعدين يروح لفة اخري Move next يرجع 2 وبعيدن 3 وف كل مرة طبعا بيطبع ال Current الي هو return from Method Sequence ثم هيروح طالع بقا من ال while loop فالي بيحصل انه كل مرة ي Call ال move next فيروح منفذ ال Fun Sequence لو لقي رجعت حاجة يبقي True ف يطبع ال Current الي راجع وقبلها طبعا يكون دخل جوا ال While loop لغاية رابع مرة هيجي ي Call move next مش هيلاقي ان راجع من Sequence حاجة فيروح مرجع False ف مايخشش في ال While loop ويطلع منها 

- الحلو بقا في الموضوع ده انك اصلا لما تلاقي Fun Co -Routine فانت مش عارف ال data source عامله ازاي هي Dictionary ولا list ولا ايه انت بس بنسبالك من برا انت بتتعامل مع I `IEnumerable ف الميزة اني مش هاممني اعرف اصلا ال data الي راجعة دي عاملة ازاي وب iterate عليها وبعمل فيها الي عايزو بغض النظر هي نوعها ايه ولا راجعة من datatype ايه وكمان ب Iterate عليها وانا مش ملاحظ اصلا انها بتجيلي واحدة واحدة 
يبقي امتي ال Fun بتتنفذ بجد لما ت Iterate علي ال Enumerable في ال For each أو ال while زي ما عاملين فوق وده هي map علي ايه مش معني انك كتبت الquery  او عرفتها يبقي هتتنفذ هتبدأ تتنفذ لما تبدأ ت iterate علي ال data الي راجعة دي 
- ه iterate علي ال object الي من ال Class ألي عمهلولي Compiler الي هو Enumerable الي جواة Enumerator الي Enumerable هتجبلي object from Enumerator الي جواة Move next الي جوا بقا Fun move next انا ب Execute ال fun ألي فيها Yield ففكل iterate ال Move next هتلاقي في data راجعة تروح ترجع true لل For each مثلا ف ال data الي راجعة دي بقا اقدر اعمل فيها الي انا عايز اطبعا او اعمل عليها اي process ثم يزداد ال property Current ب 1 ويعمل كدا تاني لغاية ما ال Move Next تلاقي مافيش data راجعة تروح ترجع false لل For Each تروح طالع منها 

الي احنا عملناه دلوقتي باستخدام ال Sequence or Co-Routine اسمه _Deferred Execution_ معناه مؤجل يعني مش معني اني عملت Call for fun انها هتبدأ Execution ال Fun تتنفذ لما ت iterate for Enumerable بتاعها 
- Eager Execution 
يعني الحاجة بتتنفذ في لحظتها وده عكس ال deferred 

تعالي بقا نشوف فايدة ال Yield Return فعليا 
احنا دلوقتي عندنا fun filter وهي بفلتر ال list بتاعتك الي بتدهالو وترجعلك list اخري بعد ال Filteration ده فهي لحد الان شغالة بطريقة ال _eager_ او ال Sub ان انت بت call ال fun فتتنفذ ويجهز ال data كلها بتاعت ال List ويبعتهالك مرة واحدة 
تعالي بقا نشوف ازاي نخليها deferred واثر ده علي ال data الي بنتعامل معاها ايه 

![[Pasted image 20260119065853.png]]

كدا اتحولت ال Fun الي deferred Execution 
فانا هنا فعليا مش ب execute query ولكن انا هنا بعبر عن نيتي في تنفيذ ال Query او ال Fun 

![[Pasted image 20260119070029.png]]
ف هلاقي نفس ال Result بتطبع اول ما اعمل Run ففرقت في ايه بقا ما ال data كدا كدا هي معايا في ال Memory فرقت ف ايه بقا لما ترجعلي مرة واحدة من واحدة واحدة
اولا دي فايدة فعلا لو بجيب ال data من مكان تاني زي ال Db بس بردو هي ليها فايدة اخري مهمة تعالي نعرف ايه هي 

انا دلوقتي هخلي Fun Filter Eager Execution 
![[Pasted image 20260122200312.png]]
وهعمل كدا في ال Main هغير في ال List الاساسية بعد ما اطبق عليها ال Filter وبعدين هطبعها تاني 
ف ايه الي هيحصل دلوقتي وال Result هتكون ايه 

![[Pasted image 20260122200453.png]]

تاني مرة ال Output طالع زي اول مرة ليه عشان انا غيرت في ال list الاصلية وما عملتش بعدها Calling لل Filter ف المفروض مادام ماعملتش Calling لل Filter يطبعلي ان في -1 في ال List اصلا لكن طبعلي بردو نفس ال Result الي كانت فوق 
ال Fun Filter هي جهزتلك List جديدة وتحتوي علي ال Positive Number فقط ف بعد ده الي اطبق في اول مرة انا غيرت في ال data Source الاساسي فهل لو عملت Iterate علي ال Enumerable بتاع ال result الي معاك هتحس بتغير الاجابة لا مع ان ال data source الاصلي اتغير بس عشان انت جاتلك ال List كلها مرة واحدة ف اكيد ال Collection الاساسية لما تتغير اكيد مش هتحس بحاجة 
طب تعالي نعمل نفس الكلام في ال Main بس نخلي ال Fun filter تبقي deferred 

![[Pasted image 20260122201128.png]]

سبحان الله حس بالتغير في المرة دي لما حصل تغير في ال List الاصلية وعشان اول عنصر بقا ب -1 ف ماجبهوش في ال Filter اصلا وانا ب iterate وبطبع ال result 
ليه بقا ده حصل هنعرف 
لما انت عملت Call زي ما قولنا كدا ما تنفذتش Fun Filter اصلا هو رجعلك بس Object from I Enumerable ف دلوقتي عشان تتنفذ المفروض اعمل ايه استخدم ال Enumerable ده اصلا في ال Iteration فلما نفذت For each في اول مرة هو دلوقتي شايف ال data Source الاصلية وبينفذ Fun Filter وال data بترجعلك واحدة واحدة 
فانت بعدها غيرت في ال data source الاصلية وغيرت value في ال List ف جيت تاني تعمل For each فانت استخدمت نفس ال Enumerable للمرة التانية وهو دلوقتي مش شايل ال Result اصلا  فهو شايل ال Query 
فلما تعمل عليها تاني For each ف ايه الي هيحصل 
ف هو هينفذ تاني Fun Filter ف طبعا هيكون حس بالتغير ده لانه بينفذها من اول تاني وبيجيب ال List اخر نسخة منها اكيد لانه هيحاول يفلتر ال data source الاصلي مرة تانية الي هو حصله ايه اتغير وهيرجعلك بردو ال data واحدة واحدة ,وهيعملك الفلتر وهو حاسس بالتغير وبالتالي علي مستوي ال Result هتبقي حاسس بالتغير الي حصل واكيد ال Result هتكون مختلفة 

- فكدا انت عرفت ال Query مرة واحدة وكل ما تستخدمة هتبقي حاسس بالتغير الي حصل في ال Data source وامتي ال query دي تتنفذ او ال Fun لما تبدأ ت iterate for each يعني كل مرة هتنفذ For each هينفذ ال _Fun again من اول وجديد يعني واي تغير في ال data source حصل ف حضرتك هتحس بيه_ 

![[Pasted image 20260122203703.png]]
الي بالاسود ده هو ال List الاصلية ففي حالة ال Eager Execution هو بيرجعلي نسخة من ال List الي بلازرق ده عشان اعمل عليها Filter فمهما عملت loop هفضل iterate علي الي بلازرق ف بالتالي لو حصل اي تغير في ال data source الاصلية الي هي بلاسود دي مش هحس بيه اصلا ف دي طبعا مشكلة 

لكن بقا في ال deferred ايه الي هيحصل لما call fun هي مش هترجعلي data اصلا ولا نسخة من ال List الي بلازرق ده ولا الكلام ده خالص فهي هترجعلي object من Class جديد اتعمل بي implement I Enumerable 
وال Enumerable ده معاه I Enumerator الي لما تستخدم ال Enumerator ده في اي loop بقا هيبدأ يلف الي ال data source الاصلي الي بلاسود في كل مرة تعمل فيها Iteration 
زمان كان بيرجعلي لما Call method بيرجع List مثلا من object ال List جواه ال items ومعايا ref بيشاور علي علي هذا ال object فلما ال For Each تبدأ تشتغل هتقول لل list بما انك I Enumerable طب get Enumerator يروح ال ref مرجع لل For each ال iterator الي ف النص وال For Each هتستخدمة عشان ت Access data in list ولما ال for each تقول لل iterator Move Next فهو يادوب هيجيب ال Value الي عليها الدور او ال item من جوا ال List فده قبل ال Yield ها 

![[Pasted image 20260122204204.png]]

فانت الان مش ماسك ال List انت ماسك ال query ف كل مرة هقولك نفذها هتروح لل data source الاصلي الي لو حصل فيه تغير هبقي حاسس 
- هو نفس ال Enumerable بس كل مرة بقولو get Enumerator بيرجعلي واحد جديد 
فدلوقتي ايه الي بيحصل بقا لما ن debug كدا هخش علي for each اول ما اروح علي in هيروح ينفذ Fun filter لاول مرة وافتكر ان ال For Each دي هي المفروض بتلف علي ال Result بس ال Result بترجعلها واحدة واحدة ف هنروح اولا ننفذ Fun filter ف هروح علي For each بقا بتاعت ال data source واشوف هل بي match ال Condition 
![[Pasted image 20260122210616.png]]
ف اه بي Match ف ايه الي هيحصل 
ف هت yield return فهرجع لمين for each الي برا ف هتاخد الي راجع وتطبعه ف ت Move next تاني وتقولو هات ال result الي بعدها فهرجع ل Fun filter هنفذ ال For each الي جواها وتشوف ال Condition لو تمام هت yield return بردو وترجع لل for each الي ف ال main عشان تتعامل مع ال result طب لو معادتش من ال Condition هلف لفه تانية علي ال For each الي ف ال Fun filter الي بت iterate علي ال data source الاصلي يعني لازم تفرق بين ال For each الي بتلف علي ال data source لاني ممكن الف اكثر من مرة لغاية ما ال Condition يتنفذ اصلا وبعدها Yield return واكون مثلا لفيت 3 مرات مثلا ف تقابلها في ال main انه يلف لفة واحدة وياخد ال Result دي ويتعامل معاه سواء يطبعها بقا او يعمل فيها الي عايزو 

- فكل لفة في ال result ممكن يقابلها اكثر من لفة علي ال data source علي حسب بقا ال Condition او انا مقرر هرجعلك امتي 

![[Pasted image 20260122211713.png]]

ده وانا ب debug كدا وال result بترجعلي في ال main لو هي عدت من ال Condition في ال For each الي ف fun filter بعد بقا iterate واحد او اكثر هناك في fun filter علي ال data source الاصلي 
خلي بالك ماينفعش تعمل for loop علي ال list الي جاية دي عشان هي مش list هي I Enumerable ف ال Enumerable بتشتغل علي while شبة ما عملناها بطريقة معينة كدا او ال For each 
ال Eager بيعمل Iterate لاول نسخة من ال data لكن ال deferred بيعمل لاخر نسخة من ال data source يعني في اس وقت عملت Iterate فانت بتشتغل علي اخر نسخة من ال data source فلو حصل تغير هتحس بيه طبعا 
![[Pasted image 20260123073730.png]]

في ref new List ده شايل ال Enumerable الي هستخدمة عشان execute ال Fun 

![[Pasted image 20260122214505.png]]




ال Co- Routine هي علي مستوي ال syntax هي Local عادية لكن مش بتتخزن في ال Stack بتتخزن في ال data section لانها لا تعيد تعريف ال variable مرة اخري فلما بنفذ ال Fun مرة اخري بيبقي معاه قيمة ال Variable الاخيرة اخر نسخة منها 

>ال **Extension methods التي ترجع `IEnumerable<T>` لا تخزّن أي بيانات في الذاكرة**  
> هي فقط **تخزّن وصف التنفيذ (Execution logic)** وليس النتائج.

### **Data Segment / Data Section** بيحتوي:

- Global variable
- Static variables
- Initialized constants


مش عايز اقولك بقا اني اصلا اقدر بعد مانا بنفذ Fun هي Extension method وانا بستقبلها ف I Enumerable ف اقدر لما ادوس dot هلاقي اصلا extensions method موجودة بالفعل في اللغة نفسها

![[Pasted image 20260122215220.png]]

كل الي فيهم سهم لتحت دول Extensions Methods وممكن اصلا بعد ما عملت Filter استخدم هنا Filter عايز يعم ا Filter علي ال Filter انت مالك 
فلو عملت حاجة زي كدا ترتيب ال Execution هيبقي ايه تعالي نشوف 

![[Pasted image 20260122215635.png]]

## ولا سطر من الاتنين الأوائل نفّذ أي فلترة فعلية

السطرين دول **تعريف pipeline فقط**:  > **Deferred Execution** 
- ❌ مفيش iteration
- ❌ مفيش filtering
- ❌ مفيش حسابات
مجرد **وصف** هيحصل إيه _لو_ حد طلب البيانات. قولنا بردو عليها نيه علي الي هيحصل 
# طيب التنفيذ الحقيقي بيبدأ إمتى؟ 🔥
التنفيذ الحقيقي بيبدأ **أول ما يظهر Consumer**
وهنا الـ Consumer هو:

`foreach (int item in listFilter)`

 `foreach` = **Execution trigger**
### foreach ينادي:

`listFilter.GetEnumerator()`

### 2️⃣ الـ Enumerator بتاع `listFilter`:

- مربوط بالـ Source الأصلي (`list`)
    
- وفيه شرط: `x > 0`

### 3️⃣ يبدأ iteration على `list` عنصر عنصر

لكل عنصر:

`عنصر من list ↓ هل x > 0 ؟ ↓ لو true → يطلع لو false → يتعدي`
### 4️⃣ العنصر اللي عدى الشرط:

`Console.WriteLine(item);`

هو كان المفروض اكتب كدا في ال For each اصلا 
`foreach (int item in evenNum)`
`{`
    `Console.WriteLine(item);`
`}`

![[Pasted image 20260122222839.png]]

## الـ Filters دي مش بتشتغل واحد بعد التاني في Loopين

لكن:

- Enumerator واحد
- Loop واحد
- Pipeline واحد

يعني فعليًا بيحصل كده:
![[Pasted image 20260122222947.png]]

Composable => قابل للتركيب 
> **LINQ pipelines are executed only when enumerated, and only up to what you enumerate**
لا يتم تنفيذ مسارات LINQ إلا عند تعدادها، وحتى ما تقوم بتعداده فقط. يعني اعوذ Consume من الاخر 

قبل وجود ال Sequence كان ايه المشاكل 
❌ مفيش **Unified way** تتعامل بيها مع البيانات  
❌ كل Data Source ليه منطق خاص  
❌ كود مكرر + معقد
فليه لازم أغيّر طريقة الكود لمجرد إن مصدر البيانات اتغيّر؟ 
- Data من Array
- Data من List
- Data من Database
- Data من Network
- Data generated on the fly

كلها **Data** في الآخر… ليه مش أتعامل معاهم بنفس الطريقة؟
## الحل: Concept الـ Sequence ✅

Microsoft قدمت فكرة إن:

> **أي مصدر بيانات يقدر يقدّم عناصر واحد ورا التاني → فهو Sequence**
وخلّت الأساس هو:

`IEnumerable<T>`
**Something you can enumerate element by element** 
شئ ممكن تعداده او تكراره 
- أي حاجة implement `IEnumerable<T>`
    
- ينفع تمشي عليها بـ `foreach`
    
- ينفع تطبق عليها LINQ 

دي من أهم خصائص الـ Sequence
### مثال:

`var result = numbers.Where(n => n > 10);`

- ❌ مفيش أي تنفيذ حصل
- ❌ مفيش فلترة حصلت
- مجرد **تعريف pipeline**

التنفيذ الحقيقي بيبدأ لما تعمل:

`foreach (var n in result)`
📌 ده اسمه:

> **Deferred Execution**

فطريقة التفكير الصح هي 
Source → Filter → Transform → Consume
`var query =`
    `students`
        `.Where(s => s.Age > 20)`
        `.Select(s => s.Name);`

- Source: students
- Filter: Where
- Transform: Select
- Execution: foreach / ToList / First  

## امتى تستخدم Sequence بدل Collection؟

✅ لما:

- البيانات كبيرة
- مصدر البيانات unknown
- محتاج Lazy behavior
- بتشتغل LINQ

❌ متستخدمهاش لما:
- محتاج Random access
- محتاج Count سريع
- محتاج تعديل مباشر
__________________________
_______________
[[Day7]]


