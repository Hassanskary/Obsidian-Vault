يعني ايه System اصلا  ؟ في اي حاجة حتي بعيدا عن ال Computer اصلا 
هو عبارة عن مجموعة من ال Component المختلفة  او المنفصلة كل واحدة فيهم بتنفذ task او وظيفة صغيرة فاحنا بنخلي يحصل بينهم integration او Communication عشان نحقق او نوصل لهدف معين اكبر 
زي الحكومة وال Human Body 

طب ال OS هو بردو عبارة عن مجموعة من Components وهعمل مابينهم Integration عشان في الاخر بردو انفذ او اوصل لهدف معين وال OS هو ال Intermediate Layer الي بين ال Hardware ومابين ال User أو ال app program الي عايز ي Run ومادام في   Intermediate Layer يبقي ال 2 layer الاخرين مش عارفين يتواصلوا مع بعض 

طب ليه احتاجنا ال Software في حياتنا او ال Programming في حياتنا لاننا بدانا نفكر بدل مانحل مشاكلنا بالورقة والقلم تحل ده بشكل automation ونستعين بال Hardware او ال Computer بانه يحللنا المشاكل بدالنا 
ف ال Program في الاخر هو عبارة عن Steps يعني وصف خطواط حل المشكلة الي عايز تحلها عشان ال Computer يعرف يفهم البرنامج دة والمشكلة دي تتحل ازاي ويحلها مكاني والخطواط دي في  الاخر تترجم الي مجموعة من ال Instructions الي المفروض ال CPU او Computer ينفذها 
- اول حاجة فكرنا فيها احنا ك Developers ازاي ال app او ال program الي عايز ال Computer يفهمة ويشغلة عنده ازاي هيبدأ يتواصل معاه اصلا ف شوية ال Instructions ازاي هنديهم لل Computer عشان يقدر ينفذهم بشكل سليم عشان يحل المشكلة بدالنا 
- يعني بمعني اخر ايه الحاجة الي بيفهما ال Hardware ده عشان يبدا يشتغل عليها يعني ايه اللغة الي بقدر اتواصل بيها مع ال Hardware فهي signals الكهربا يعني زي اي hardware Device مش بيفهموا غير signals الكهربا ف عرفنا ان ال Computer هو بنبعتلة اشارات كهربا low & high voltage  فعشان كدا قولنا ن represent ال high & low voltage ب digit لرقم ف مثلناهم ب 1 & 0 Voltage 
- في مشكلة وانا بكتب ال app او ال software الي عايز اعمله Run علي ال Computer لازم ابقي فاهم وعارف نوع ال Hardware ده ايه وفاهمه ونوع ال Signals دي ايه الي هو بيفهمها ال hardware ده عشان بعد كدا يقدر ي Execute Instructions الي انا كاتبها في ال app فبالتالي لو في app انا عامله كان بي target hardware معين وشغال عليه وبعد كدا عايز اشغل ال app ده علي Computer مختلف يبقي اكيد لازم اغير في ال app عشان يقدر يشتغل علي ال Hardware الجديد ده 
- **ده اول model ان ال app بيكلم ال hardware بشكل Direct بيكلمة ب Signals الي بيفهما ال Computer وكل Hardware مختلف ليه Signals مختلفة بيفهمها فدي مشكلة كبيرة ان كل ما اعوذ اشغل اي برنامج او app علي hardware مختلف لازم اغير في ال app عشان يقدر يشتغل عليه لان كل hardware بيفهم اشارات كهربا مختلفة واصلا اني ك Developer وبكلم ال Hardware بشكل direct يعني بكتبله Signals عشان يفهمني دي مشكلة اخري كودي كله عبارة عن 0s & 1s ** 
 => فعشان كدا  جية بقا ال Layer الي ف النص الي هو ال OS ك Interface بين ال app وال Hardware عشان يسهل علي ال Developers التعامل مع ال Hardware ومايشلش هم هو ال hardware ده بيفهم اشارات ايه او مكون من ايه والحاجات دي 
 ف حرفيا الي كان لازم يكتب اي app كان لازم يكون مهندس عشان يبقي فاهم ال Signals الي بيفهما اي Hardware فدلوقتي مع وجود ال OS بقا مش لازم ابقي عارف اي تفاصيل عن ال Hardware الي بتعامل معاه 


![[Pasted image 20260101181958.png]]

OS => interface between computer hardware and the user.
ال Hardware من ساعة ما تنشأ هو عبارة عن Electronic Circle مابتفهمش حاجة غير كهربا او Voltage الي بنقول عليها اصفار ووحايد ف احنا عبرنا علي الكهربا ب high voltage و low voltage دول الي بيستخدمها ال devices جوا ال hardware او الmotherboard الكيسة يعني وعلي حسب كمية الكهربا الي بدهالو ال Devices دي بتشتغل فاذا كل ال application Program الي بنشغلها هي ف الاخر عبارة عن مجموعة من ال 0 &1 الي هي كهربا يعني  الي بردو ال 0s & 1s دي بردو تترجم ل مجموعة من ال Instructions الي ال hardware بيعملها Execution واي حاجة بقا رايحة جاية بين ال Hardware وال app program لازم تعدي الاول علي ال OS  فانا مش لازم اشيل هم انا هوصل للحاجة الي ف ال hardware دي ازاي او اشغل دي ازاي او دي هتتنفذ ازاي ال OS هيقوم هو بالدور ده عشان ال OS هو الي عارف تفاصيل ال hardware الي بيتعامل معاه اي I/O بين ال Storage او ال memory او اي حاجة بقا حرفيا لازم تعدي علي OS 
والحلو ف الموضوع ان لما يكون في interface في النص الي هو OS الطرفين الاخرين لما يتغيروا هيفضلوا عادي قادرين انهم يتواصلوا مع بعض مدام هم الاتنين قادرين يتواصلوا مع ال Interface ده يعني مهما غيرت في ال Hardware او ال app هيفضلوا قادرين انهم يتواصلوا وال Hardware بي Execute ال app ده عادي من غير اي مشاكل 
المشكلة الاخري اننا دايما بنفترض اننا عايزين نشغل app واحد بس علي ال Hardware او ال CPU فكدا الوضع ده مش كويس احنا اصلا حااليا مش بنعمل كدا خالص انا ببقي عايز اشغل اكثر من حاجة في نفس الوقت 
فكدا بقا عندي اكثر من app عايزين يستخدموا ال Resources بتاعت ال Computer ده سواء في نفس الوقت او لا والمشكلة ف ان اكيد ال resources الي املكها هتبقي Limited مش هتقدر تواكب او تقدر انها تشغل كل ال app الي عايزة ت Run ف لو مافيش OS كان هيحصل خناقة بين ال app وبعض ومين ياخد ال Control علي ال Resources دي او ال CPU وي run 
- ف من اهم الوظائف الي بيعملها ال OS انه بي Manage استخدام ال Resources مابين ال app المختلفة  الي عايزة ت run 
- ال OS مش مسئول عن ال Execution بتاع ال app ها هو بس بيوفر environment الي عن طريقها ال app بيحصلوا Execution يعني يحجز لل app مكان في ال memory يدي Control ل app معين انه يشتغل الان مثلا علي ال CPU وبردو هو الي بيطلع Process معينة ويجيب غيرها تشتغل فهو الي بي manage كل ده عشان ال app يشتغل وهو مرتاح من غير اي مشاكل 

![[Pasted image 20260101184336.png]]

- فلما اغير في ال app  ال OS هو الي هيبقي مسئول عن انه يغير طريقة ال request الي بيكلم بيها  ال hardware فانا مش هبقي شايل هم اني اغير حاجة عندي 


## OS Objective 
- هو عبارة عن Environment الي من خلالها اقدر execute كل ال User Programs فهو بردو الي يخليك تفتح الحاجة دي بال Extension بتاعها يعني word ب word وهكذا ده دور ال OS فمثلا بردو انا شغال علي word وعملت save ف مين الي هياخد ال file ده من ال memory ويحطة ويحتفظ بيه في hard disk هو بردو ال OS يبقي هو ال Environment الي عن طريقة بيحصل Execution لل App Program ف اي Application program عشان يحصله Run لازم عن طريق ال OS من غيره يستحيل Execute اي حاجة لكن مش هو الي مسئول عن ال Execution بردو ها 

- من اهدافة الاخري انه بيحل او ي solve its Problems يحل مشاكل ال user 
  مثلا لما يحصل تهنيج او lag في app ف بستعين بال task manager وهو app موفرهولي ال OS عشان يحللي مشاكل باني مثلا End task ل app مسبب Lag للكمبيوتر وبردو بيساعدني اني monitoring ال apps المختلفة الي شغالة علي الكمبيوتر واقدر Control ال apps دي بردو 

- Uses HW in an Efficient manner 
بستخدم الاجهزة او Hardware بطريقة فعاله 
انه بيعملي حاجة اسمها De fragmentation دي معناها انه بينقل الاماكن الفاضية الي في ال memory او hard disk الي بعيدة عن بعض فلو جمعتهم series ورا بعض هقدر اني اخزن حاجات اخري مكنتش قادر اني اخزنها من قبل عشان المساحات الفاضية دي ماكنتش ورا بعض ف ال OS هو ال هيقدر ي detect ده ان في spaces فاضية fragmented يعني متقطعة او متجزأة مش Series ف هيخليهم Series ورا بعض او defragmented فكدا ال OS بيخلني اني استغل ال Hardware افضل استغلال 
- وبردو ال OS بيساعدني اني اخلي ال CPU is Busy يبقي مشغول طول الوقت لان لو ال CPU زاد وقت انه مش مشغول او بيعمل حاجة هتقل ال Performance هتقل والعكس صحيح ف ال Hardware كل ما يتطور ف ال Developers  بيطورا ال OS عشان يستغل ال Hardware افضل استغلال عشان كمان يبقي في balance مابينهم 

- Makes User Life _Easier_ 
يخلي حياة ال End Users او ال app اسهل 

#notes  
المسئول عن تنفيذ اي Program هو ال CPU او ال Processor 
وال OS هو المسئول عن التعامل بقا مع ال CPU وايضا ال Memory 
- ال OS هو ال __Virtual Machine & Resource Manager__ وهنعرف ليه بيتقال عليه كدا 
- الحاجات الي بنقول عليها Physical Resource هي ال CPU & RAM وهكذا 
- عشان اقدر اشغل Programs كتير في نفس الوقت وانا مثلا Single Core ومعايا Memory واحدة ف ال OS دوره هنا انه هيقسم ال _Physical Resources_ ل مجموعة من ال Virtual ويبقي متهيألي انهم شغالين سوا لكن ف الاصل لا عشان كدا بنقول علي ال OS انه __V.M__ 

ال Datatype هي بتعرفني ال Size وال Representation وال Operations الي اقدر اعملها علي Variable ده 
- What a happen when Program Run ? 
![[Pasted image 20260103202138.png]]

يبقي الي بيحصل ال CPU بي _Fetch_ ال Instructions او ال Program من ال Memory او Hard disk لل Ram وطبعا ده بمساعدة ال OS وبعد كدا يعمل لل Instructions دي _Decode_ عشان يفهمها ويعرف ينفذها ازاي عشان يبعتها لل CPU ثم بقا _Execute_  ال Instructions دي عن طريق ال CPU  وبعد كدا ال CPU يروح لل Next Instructions 
وال OS دورة بقا 
1.Making it easy to run programs

2.Allowing programs to share memory 
يعني memory واحدة عادي يبقي فيها اكثر من Process 
3.Enabling programs to interact with devices

فاحنا بنقول ان ال OS هو Intermediary layer بين ال hardware وال User ولما نقول User بيبقي يا 
- Real User (People)
- Application Program 
- Another Machine External 

### Computer Hardware 
بيتكون من 3 حاجات اساسية اي Hardware 
1. Central Processing Unit (CPU) العقل 
وهو المكان الي بيتنفذ فيه ال Instruction بتاع ال Program او ال Process 
ايه طيب انواع ال Instructions دي الي بتبقي موجودة ف اي app مهما كان عامل ازاي من معقد لبسيط 
Types for Instructions 
     1. Arithmetic Operations 
     2. Logical Operations اكبر واصغر ومقارنة يعني
       `AND, OR, XOR, NOT` 
      
     3.  Read / write from memory (Control Operations) 
ف عشان كدا ال CPU من جوا لازم يكون قادر انه ينفذ دول عشان كدا مكون من مجموعة من ال Component الاخري الي زي 
- ALU (Arithmetic And Logic Unit) => 
فهي المسئولة عن تنفيذ ال Instructions بتاعت ال Arithmetic Operations & Logical 
- ال **Data path**: المكان اللي _البيانات_ بتتحرك وتتحسب فيه → هنا يعيش **ALU**
  ال ALU ك Hardware عبارة عن 
       **Logic Gates**  (AND, OR, XOR, NOT) 
       Adders (half & full)
       - **Multiplexers (MUX)**  
    لاختيار العملية المطلوبة , > مفيش "كود" جواها — كله **Signals وكهرباء**

- CU (Control Unit) 
الي عن طريقة بطلع اوامر ال Read & write لل memory يعني بينفذلي ال Instructions بتاعت ال Control Operations 
ال  **Control**: العقل اللي يقول _إمتى وإزاي_ كل حاجة تشتغل → هنا يعيش **CU**
هي **المايسترو** 🎼  
مش بتحسب، لكنها:
- تفهم التعليمة
- توجّه باقي الوحدات
- تقول لكل جزء يشتغل إمتى وإزاي
- **Fetch** التعليمة من الذاكرة
- **Decode** التعليمة
- إصدار **Control Signals**  و   Read / Write registers   و  اختيار عملية ALU و  Memory read/write Jump / branch
- إدارة الـ pipeline
- التعامل مع interrupts & exceptions


2. Main Memory (RAM) 
هي المكان الي لازم يبقي فيه ال Process او ال Program الي مكون من مجموعة من ال Instructions عشان ال CPU يعملهم Fetch عنده عشان يقدر يعملهم Execution ف ال Ram بيقي فيها data بتاعت Process & Instructions بتاعت ال Process الي هتشتغل علي ال Data دي 

و ال RAM هي الي ال CPU يقدر يشتغل معاها بشكل Direct معني كدا ان ال CPU يقدر يشتغل علي انواع اخري من ال Memory ف اه زي ال Cache وزي ال Register ولازم عشان اي application يحصله Execution لازم ال app ده يبقي في ال Memory الي هي ال RAM الي هي main memory يعني شرط اي app عشان يشتغل لازم الاول يتعمله load من ال hard disk لل Ram 
يعني لما انا Double click علي ال app الي في ال Desktop مثلا ف الاول ال OS هي Load ال app ده في ال Memory عشان يقدر يحصله Execution عن طريق ال CPU وياخد بقا instruction ا instruction وينفذها 
وال CPU مايقدرش يتعامل او يكلم اي app موجود علي ال Hard disk فعشان كدا ال OS بي load ال app ده في ال Memory او ال RAM عشان يقدر ال CPU يتعامل معاه 
وال CPU بيقدر ينفذ one instruction at a time في اللحظة الواحدة 

3.  I/O devices 
    Input => Keyboard , Mouse 
    Output => Screen 
عشان ن input , output (data) زي ما احنا عايزين 
وبيبقي بقا في Communications Lines بين ال CPU & RAM & I/O وبنسميها Paths عشان ال data تقدر انها تنتقل مابينهم 
![[Pasted image 20260116183316.png]]


- في حاجة اخري بقا اسمها Secondary Storage (optional)
 هل لازم يبقي في hard disk عشان ال Computer يشتغل 
الاجابة لا اكيد فمعني كدا اقدر Run OS من غير مايبقي عندي Hard disk عادي 
ال OS من ال  Version Win كان محطوط علي Dis cat ف هو اهم حاجة يحصله Load في ال Memory ف once انه حصله كدا اقدر استغني عن ال Storage خلاص فاحنا بنسخدم ال Storage عشان ن safe & Save ال data لو مش عايز ده ممكن استغني عنها خلي بالك ال hard disk يصنف Secondary Storage لكن ال Ram هي ال Main 
تاني حاجة علطول بيحصلها Load في ال Memory هي ال OS فممكن اصلا استغني عادي بعدها علي ال Disk عشان خلاص ال OS اكنه اتعمله Copy عندي في ال Ram ويقدر يشغل ال Computer دلوقتي بس ده لو هو حصله Load مرة واحدة مش Frame by frame وطبعا اكيد ال OS مش كله بيحصله load في ال memory لا هو بيتقسم لمجموعة من ال Component واهم ال features الي تشغل ال Computer والي من خلالها يقدر ال OS يقوم بدورة والباقي هيكون في ال Hard disk وبعدين وانا شغال كل ما احتاج Component من الي في ال hard disk هيتعملها load في ال Ram واشتغل عليها شوية وبعدين ارجعها تاني ف اهم ال Component دي جمعناها وسميناها _Kernel_ 
- اي حاجة بت save او بتعمل auto Save معني ده اني ب Copy الي معايا حاليا واحطة النسخة دي في ال Storage ف once اني احتجت جزء من ال app ده في ال Hard disk ومالقتش ال hard disk ف اكيد ال app هي Crash 
- الحاجات الي موجودة في ال Ram بمجرد قطع هنا الكهربا كلها بتروح فلما بكون ضفت حاجات جديدة مثلا علي word فهي في ال Ram ف عشان احتفظ بيها باخد نسخة منها واحفظها في ال Storage 
- عادة مافيش اي app بي load مرة واحدة في ال RAM يعني كل حاجة فيه بي load الي انا محتاجة دلوقتي وممكن شوية حاجات زيادة كمان بسيطة ف الي بي load اهم ال Features او ال Features الي هستخدمها ف الوقت الحالي بس الي هي Minimum Feature الي تخليك ت Run ال app ده 

ال OS بردو دلوقتي لما اقفل app معين كنت شغال عليه بيقفلي ال Interface فعلا لكن بيبقي لسه محتفظلي بال app ده في ال Memory لعل اني احتاجة تاني مرة اخري وما يلودش تاني ال app من ال Hard disk فهتقولي طب ده وحش واخد مساحة ع الفاضي في ال Memory ف الوقت ده هقولك اه بس بردو هو من نفسه لو لقي انه محتاج Space عشان يشغل حاجة او app اخر هو من نفسه ه terminate ال app ده من ال Memory خلاص 

Acts as => يعمل ك 
OS It Control and Coordinates the use of the Hardware among the various apps for the various users
يقوم بالتحكم في استخدام الأجهزة وتنسيقها بين التطبيقات المختلفة لمختلف المستخدمين
- it manages and allocates resources 
- هيبقي مسئول عن اي transaction بين ال App وال I/O devices يعني ب control ده لان ال I/O devices تصنف ك Hardware 
- **Kernel (Main Components in OS or Core  )=> the one program running at all times**
دي اهم ال Component بتاعت ال OS الي مقدرش استغني عنها ابدا ولازم طول الوقت معملوها load في ال Memory (Ram) زي مثلا انه جوا ال Kernel فيه الكود الي من خلاله ال OS يقدر يقول هشيل ال app ده من Memory وهحط ده او ده من ال CPU واحط ده بداله وهكذا يعني فيه الكود ال بي Manage Memory & CPU دول لازم طول الوقت يكونوا موجودين وشغالين وال Kernel دي ثاني حاجة بيحصلها load in memory 
- يعني البرنامج الوحيد الي بيشتغل في اي وقت  من اول ما اعمل ل Computer start لحد Shut down 
والجزء الوحيد الي مش بيروح ال Main Memory ويرجع هو ال Kernel 

- ال Hardware بردو اكيد بيفهم ال OS مهو بيتعامل معاه ازاي ف اكيد بيفهموا بعض 

- اي app عشان يشتغل طبعا هيشتغل بواسطة ال OS او ال Kernel لانة اصلا الي بي load ال app الي عايز يشتغل ده في ال Ram وهو بردو الي بيقرر انه هيروح للCPU عشان يحصلة Running 

- The purpose of an operating system is to provide an environment in which a user can execute programs conveniently and efficiently.  تشغيل البرامج بسهولة وكفاءة 

  other programs, including application programs, run on top of the operating system.
- OS => assigns resources such as memory, processors, and input/output devices to processes that need them. The assignment of resources has to be fair and secure. 
 ويجب أن يكون تخصيص الموارد عادلاً وآمناً.
 
 ![[Pasted image 20260104052713.png]]

- The hardware includes CPU, ALU, memory, I/O devices, peripheral devices and storage devices.
دي من انواع البرامج ال Physical وفي الاخر دول اجهزة طرفية و اجهزة تخزين 
- The system programs => include compilers, loaders, editors and the OS itself.
- The application programs are user-level software that perform specific tasks. 
فهي برامج مخصصة للمستخدم، وتؤدي مهامًا محددة. 
وال app programs زي Compilers & Web Browsers & Spread sheets Word Processors 
واي apps من دول عايز يشتغل بيحصل load في Ram وهو بيبقي عبارة عن حاجتين _Instructions (code) and Data_ ال Instruction هي ال Commands او الاوامر الي ال CPU هيعملها Execution وال data عبارة عن ايه هي اماكن في ال Memory زي ل Variables مثلا عشان لو store او restore اي values مثلا 
	وال OS هيقول لل CPU نفذ ال Instruction فلما يخلصها هو ال CPU نفسه هيبقي عارف عنوان ال Instruction الي بعدها ف يجيبها بعد ما يخلص الاولي وينفذها وهكذا وممكن ال Instruction تقوله حط ده في ال data في ال ram او هات كذا من ال ram 

- وانواع ال User الي بيستخدموال app دي بقا زي People (End User بيتعامل مع ال OS علطول بشكل مباشر ) & Machine and Other Computers  ممكن ثلاتة او غسالة بردو عادي 
وممكن يكون ال user ده هو app بيستخدم او يكلم ال OS 

### Main Frame Systems  (Batch system)

كان عبارة عن جهاز كمبيوتر عملاق حجمة كبير ويطلب اجهزة وانظمة تبريد كبيرة عشان ال Devices الي فيه كانت بتسخن بسرعة وامكانياتة اكيد كانت محدودة ويؤدي عدد من المهام او ال Operations المحدودة 
- طب ازاي كنت بكتب البرنامج ويتحول لاشارات كهربا بعمل ده ازاي 
كان ف الاول Switch Operator 
كان ال Developers يكتب الكود بتاعة عبارة عن 0s &1s علي ورقة وال Switch Operator ي match ده بتوصيلوا ال switches ويشغل بقا ال app علي الجهاز فهو الي كان مسئول عن تشغل ال app بتاعك بناء علي توصيل ال Switches فكان في شخص بيعمل ده بكشل Manual فكان طبعا تعب جدا بنسباله والفكرة ان لما يجي app مختلف ف هيغير في تركيب ال Switches تاني وهكذا بقا ف عشان كدا تم اختراع اول حاجة حاجة كدا اسمها Patching System 
انه بقا يجمع ال apps الي شبة بعض في توصيل ال Switches ويرتبهم تحت بعض عشان يوفرله مجهود ووقت والوقت ده بردو مكنش لسه موجود ال OS كان ال app بيكلم ال Hardware علطول او ال CPU علطول 
وكان بردو ال app ده ليه Full control علي ال Hardware الي موجود من حقة يعمل اي حاجة 

اتعمل بعد كدا Punch Card الكروت المثقبة عبارة عن كروت بيكتب عليها ال app يعني ب represent ال 0s & 1s بمجموعة من الثقوب دي ويعدي مكنة كدا او Reader تقرأ الثقوب دي وتعرف ال Instruction الي مكتوبة 
وكنت بقا تسيب ال app بتاعك اسبوع او اكثر عشان ال Result تكون طلعت وبردو ال Result كانت بتطلع عبارة عن مجموعة من ال Punch Card فكان بقا ال Developer او ال Programmer يفهم بقا ال result ويترجمها يعني عشان يفهمها 

وبعد كدا الموضوع تحول الي electric  بقا وظهر ال OS في الوقت ده عشان يبقي Interface بين ال User و ال Hardware 
وبدأ بانه كان دورة في الاول ياخد ال app ويشغلة وينام بعدها ثم ال app يخلص ف يشوف مين الي عليه الدور ويشيل القديم ويحط الجديد ف من الاخر بانه عمل Automation ل دور الراجل ال Switch Operator 
فبقا في automatic job Sequencing هو ده كان دور ال OS وفتها 

![[Pasted image 20260117224717.png]]

فده كان شكل Memory في ال Batch system 
وال OS بردو كان بيحمي ال apps المختلفة من بعض يعني ايه يعني مثلا app عايز ي access مكان في ال memory مش تبعة تبع app اخر ف ال OS هنا هيمنعه فده دور مهم بردو 
ف زمان ال OS مكنش يقدر يعمل ده لانه ماكنش ليه Full Control ولا علي ال CPU ولا apps 
ومن عيوب بردو ال Batch system هي انه مالهوش Control علي ال Resources 
فكان بيبقي ال OS في ال Memory ومعاه واحد app بس فقط عشان يشغله ولما يخلص يطلعة ويجيب غيره 
فرضا ان ال app اراد انه يعمل Input / output device ف ال CPU سرعتة مقارنة بينه وبين ال I/O device كبيرة جدا ف المشكلة ان ال app عشان يقدر يعمل I/O  Operation زي انه يقرأ حاجة من ال Keyboard مثلا  ففي وقت مهدر علي ال CPU لان ال CPU قاعد مستني لغاية ما ال app يرجع لغاية ما ال I/O Operation يخلصوا بتوع ال app ده - فكدا ال app الي هيبقي في ال CPU هيفضل موجود سواء بيتعمله Execution من ال CPU او لا لما يكون مستني I/O 
ف عشان بقا كل المشاكل الي بناقشها دي قررنا نكبر دور ال OS اكتر فقولنا ايه بدل ما ن Load app واحد بي في ال memory فلا احنا ه load Multi App at the same time جوا ال Memory بس مازال بردو ال CPU بيقدر ينفذ One Instruction في الوقت الواحد يعني بيشغل app واحد بس بردو طب ايه بقا لازمة ان يبقي في apps اخري في ال Memory ومش بيعملوا حاجة 

![[Pasted image 20260119034315.png]]

ف ال OS مثلا هيختار app job1 انه يشتغل علي ال CPU وهسيبك شغال تعمل ال Operations بتاعتك لحد ما حضرتك تقرر تعمل I/O Operations وده قولنا انه بيضيع وقت كبير جدا مقارنة ب ال Processor ف عشان كدا اول ما تطلب تعمل I/O Operation  هطلعك من ال CPU وادخل app اخر هو الي يشتغل علي ال CPU مكانك عشان استغل الوقت المهدر ده بفايدة وماسبش ال CPU فاضي لفترة وده اسمه _Multi Programming Systems_
يبقي اهم الحاجات في النظام ده اننا بنعظم استخدامنا لل CPU ونخلي ال CPU علطول مشغول 
ف job 1 ادخلها في احتاجت انها تعمل  I/O Operations  تمام ف الوقت ده هدخل مثلا job 3 بدالها ف اول ما تخلص بقا job1 ارجعها تاني في ال CPU علطول خلي بالك تنفذ باقي ال Instructions 

![[Pasted image 20260119035140.png]]
فدلوقتي مسئوليات ال OS زادت ليه لانه دلوقتي هيبقي عنده List بال Programs الي طالبين I/O Device ويفضل ي Keep track بقا علي ال Programs دول كلهم عشان يشوف مين خلص ومين لسه ولو حد واخد  I/O Device معينة ف لو حد طالبها هي هي ف يخليه يستني وهكذا بقا 
- الحاجة الاخري ال OS هيبقي واخد باله منها ال Memory Management ف دايما دلوقتي ال Memory هنبقي متقسمة مابين اكثر من app ف طبعا هنسأل السؤال ان ال app ده بقا هياخد مساحة قد ايه والمساحة دي فين  ولما يجي new app عايز يخش في ال memory احطة ف انهو مساحة فاضية بالظبط 
  ولما تخلص خالص ال job دي ف اشيلها من ال Memory 
ف ال OS بدرو هي keep track علي الاماكن المشغولة والفاضية في ال Memory عشان اقدر بعد كدا اعمل allocate لاي app في ال Memory 
وبردو من الحاجات المهمة الي هحتاج ال OS فيها دي 

![[Pasted image 20260119035924.png]]

ان ال OS لما ال CPU يفضي ف هو الي هيقرر ويختار app من ال apps ألي ready في ال Memory عشان ت Run in CPU واكيد في _معايير وسياسات بيختار فيها app مش عشوائي اكيد_ ودي اسمها CPU sheduling 
ده من ال Algorithms الي بتخلي ال OS يختار انهو Process يختارها 
ومن الاسباب الي تخلي ال app انه يهنج او lag انه alive in memory ولكن مش بيحصله Assign في ال CPU 
فكون ال app موجود في ال Memory فده مش معناه انه شغال هو بيبدأ يشتغل لما يروح لل CPU وي Execute Instruction 
برغم ان النظام ده كويس الا انه هياثر بشكل كبير علي ال Response يعني هل هيبقي في interaction بين ال End User & OS ليه بقا عشان ال Process هتفضل شغالة لغاية ما يبقي في  I/O Operations  فقط ف تطلع ونشغل غيرها او لو قعدت حتي سنة تعمل Processing هتفضل لغاية ماتخلص خالص ف دي اكيد مشكلة 
فكان ال OS يقدر يطلع ال Process في حالتين فقط ياما تعمل I/O او لما تخلص 
ان ممكن يحصل ايه في عندي مثلا 4 process في ال Memory ف انا اخدت Process 1 تشتغل علي ال CPU بعدها هي طلبت I/O Device ف هطلع Process 1 وادخل Process 2 مثلا ف Process 2 اخدت وقت كبير في ال Execution ومش عايزة تطلع من ال CPU في الحالة دي كل ال Process هيفضلوا في ال Memory مش عارفين يشتغلوا لان Process 2 واخده هي ال Control بتاع ال CPU ولحد بقا ماهي الي تقرر انها تطلع وباقي ال Process هي مستنية وقاعدة ومهنجة او lags بالنسبة لل End User عشان مش شغالين ف ده طبعا مش افضل حل انا اه عايز اعظم الوقت بتاع ال CPU لكن مش لدرجة ان ممكن Process واحدة تاخد Control لفترة كبيرة علي ال CPU ف ال OS قال لا انا عايز يبقي في Interaction مابين ال End User & Multi Process Or Apps يعني يبان لل User انه بيقدر يشغل اكثر من Program في نفس الوقت مش يبقي ظاهرية ان هو Process واحدة شغالة والباقي مهنج ف عشان كدا ال OS فكر وقال احنا الان بنطلع ال Process من ال CPU لما تيجي تعمل I/O Operation ف لا احنا كمان هنضيف شرط كمان ممكن تطلع فيه ال Process من ال CPU

- الي هو انا ك OS هعمل حاجة من اهم ال Concepts وهي ال __Time Sharing__ يعني هوزع الوقت بتاع ال CPU مابين ال Process المختلفة الي موجودة في ال Memory f باني بحدد time Slot لكل Process فمثلا قررت اني ادي لكل process 10 ms لكل Process تشتغل في ال CPU وال 10 ms بالنسبة لل CPU دول كتير اوي خلي بالك فكدا انا في الثانية الواحدة اقدر اشغل 100 Process صح ولا ايه معني كدا اني لو عندي 100 process في ال Memory يبقي في ثانية واحدة اقدر اشغل ال 100 عادي ولو اقل ف كدا حلو في الثانية هلف عليهم اكثر من مرة 

يبقي ال __Time sharing system__ هو توزع وقت ال CPU مابين ال Process المختلفة الي موجودة في ال Memory وكسبت ده باني في الثانية الواحدة اقدر اخدم او اشغل اكثر من Process 
واينعم بنسبة لل CPU هو بيشغل ال Process دي ورا بعض لانه ال Time عنده بيبقي سريع جدا لكن بالنسبة لل End User هيحس ان ال Process دي بتشتغل مع بعض لكن Physically ال Process مش بتشتغل Parallel لا هي بتشتغل Concurrent يعني ورا بعض بس عشان بيحصل بينهم Switching مابينهم بسرعة كبيرة جدا فانا ك end User بنحس انهم شغالين بشكل Parallel ومع بعض 
كل الي فوق دا احنا بنكلم علي افتراض ان ال Processor or CPU هو Single Core لو Multi Core طبعا اقدر بشكل Physically اشغل اكثر من Process في نفس الوقت يعني بشكل parallel 
- طبيعي طبعا لما يكثر عدد ال Process او ال apps الي معمولها Load في ال Memory طبيعي الاقي ال Performance بتاعت الجهاز قلت وده بردو لان الوقت بتاع ال CPU مثلا بدل ما كان نتوزع علي 10 Process بقا متوزع علي 20 فاكيد الجهاز ككل ال Performance هتقل 

![[Pasted image 20260120175333.png]]

وبردو مثلا انا عندي 4 Process في ال Memory ف عايز اطلع واحدة خالص اصلا يعني ارجعها ال Disk عشان عايز run اخري من ال disk 
![[Pasted image 20260122062322.png]]
ف ظهر Concept اخر اسمه ال Virtual Memory وهو ان ال OS هياخد جزء من ال hard disk ويعتبرة Extension لل Ram بتاعتة ف مثلا لو ال ram بتاعت الجهاز 4 GB وخد Virtual 2 من ال Hard disk يبقي اكني شغال علي 6 GB لكن مانحدعش ها ال CPU في الاخر بيشتغل مع مين مع ال ram بس ها فلازة ال Virtual دي انه هيعمل swap بين ال jobs كل شوية وال Performance تتحسن اكيد 
يبقي ال OS لما process جديدة تقوله عايز run ف ميلاقيش مكان في ال Memory ال RAM ف يروح واخد Virtual Memory من ال Hard disk عشان يحط فيه ال Process دي ويشوف طبعا لو هي لها اولوية ف التشغيل يروح ناقلها ال Ram وياخد Process اخري لسه ماجاش دورها تتحط هي في ال Virtual  عشان ال CPU بيقدر يتعامل مع ال Ram فقط ف عشان كدا ماقلناش علي الجزء الي اخده ال OS انه Real memory   وقولنا عليه انه Virtual Memory عشان هو جواه بيشيل Process اعشان ال CPU مش شايفة اصلا هو شايف ال Ram بس 
ال Linux بيعمل Memory management احشن بكتير من ال win 

OS a software in charge of making sure the system operates correctly and efficiently in an _easy-to-use_ manner. 
برنامج مسؤول عن ضمان تشغيل النظام بشكل صحيح وفعال وبطريقة سهلة الاستخدام. 

Operating System allows:
•Responsible for making it easy to run programs. Even allowing you to seemingly run many at the same time.
مسؤول عن تسهيل تشغيل البرامج، بل ويسمح لك بتشغيل العديد منها في نفس الوقت.
•Allowing programs to share memory.
•Enabling programs to interact with devices, etc.
•The primary way the OS does this is through a general technique that we call virtualization.
تتمثل الطريقة الأساسية التي يقوم بها نظام التشغيل بذلك في تقنية عامة نسميها المحاكاة الافتراضية.

![[Pasted image 20260119014451.png]]

Virtual CPU, Memory, … etc. a complete machine! 
Turning a single CPU (or a small set of them) into a seemingly infinite number of CPUs. 
تحويل وحدة معالجة مركزية واحدة (أو مجموعة صغيرة منها) إلى عدد لا نهائي ظاهريًا من وحدات المعالجة المركزية.

دلوقتي لو عندي Two Program عايزين ال 2 يشتغلوا في وقت واحد هما ال 2  ف ايه الي هيجب انك تشغله ايه الي هيختار علي اساسة ال OS عشان يفضل واحد عن التاني ويشغل ده قبله يعني
If two programs want to run at a particular time, which should run?
![[Pasted image 20260119015236.png]]
ف الي هيختار علي اساسة هو ال Policy هيبقي بيحدد اولوية لكل Process بطريقتة الخاصة بقا وال Mechanism ده بقا طريقة دول ال Process او البرنامج الي ال CPU هتبقي عامله ازاي 

ايه الفرق بقا مابين ال Process وال Program 
- ال Process هي عبارة عن App او Program شغال Running يعني ال app اقدر اشغله اكثر من مرة وكل مرة بيبقي عبارة عن process جديدة في ال Memory 
- لكن ال Program هو File exe في ال Hard disk لسه جواه ماحصلهوش load في ال memory 
وحتي ال Program في اول مرة تشغل هو بياخد وقت وده عشان بيحصله load في ال memory من ال hard لل Ram بعد كدا لما تيجي تشغلة مرة ثانية او ثالثة تلاقية اشتغل بسرعة اسرع من اول مرة لانه دلوقتي هو already في ال Ram و Ready انه يحصله Run 

- ال CPU هو دورة انه ينفذ ال Instructions وهي يا عمليات حسابية او Logical زي اكبر اصغر كدا فقط ده دورة 
- ما معني انه يقولك ان ال Processor ده 2.7 GH هي دي سرعتة بس يعني ايه بردو يعني انه يقدر ي Execute one instruction في 1 علي 2.7* 10^9 من الزمن اكنها نانو ثانية يعني الراجل ده يقدر في الثانية الواحدة ينفذ ملاين ال Instructions او مليار ف عشان كدا بنحس ان ال apps شغالة مع بعض لان السرعة الي بقيس بيها الزمن غير السرعة الي ال Resources دي شغالة بيها لكن فعليا ال CPU بينفذ one Process في ال Core الواحدى بس هو عشان بيعمل مابينهم Swapping بسرعة كبيرة جدا ف انا ك User مش بلاحظ ده 
- ال Concurrent هما يبانوا انهم شغالين مع بعض يعني Virtualization لكن ال Parallel هما already شغالين مع بعض 

### Desktop (Hardware)  
حجم ال Computer بقا صغير وبقا عادي انه يبقي ل Single user فبقا لكل واحد الان _Personal Computer_ 
فدايما مع تطور وتغير ال Hardware هيؤدي الي تطور وتغير ال OS 
عشان ال Resources دلوقتي بقت لها قدرات عالية ف انا عايز OS عشان اقدر استغل ال Resources دي افضل استغلال 
![[Pasted image 20260122065324.png]]
وبقا الان الهدف الاساسي لل OS هي ال _Convenience And Responsiveness_ لل User يعني راحته و استجابته بشكل سريع عشان يبقي فيه Interaction يعني 
- وال PC اقدر اعمل عليه install multiple OS في نفس الوقت زي Linux & win & Mac & UNIX 
- ال CPU سرعتة بتقل لما يقرا او يتعامل مع حاجة سرعتها اقل منه عشان كدا مش بيتعامل مع ال Hard disk 
- ال Process بتحتوي علي ايه في ال memory علي _data & Program Counter & instructions &Stack Pointer_ 
- اعطي لكل Process وقت معين اذا انا في _Concept Time Sharing_ 
- اي Process بيبقي بها three state الي هما _running & Blocked & Ready_ 

![[Pasted image 20260122072316.png]]

### Multiple Processors (Cores) or Parallel system 
اننا معانا اكثر من CPU مع بعض وشغالين مع بعض في نفس ال System 
وعندنا نوعين من دول حاجة اسمها _Tightly Coupled_ 

![[Pasted image 20260123000008.png]]

يعني عندي اكثر من Processor موجودين مع بعض في نفس المكان ال Chip or motherboard يعني ال Chip الواحدة هيبقي عليها امثر من Core أو نسخة للCPU وكل واحد ليه ال registers & ALU & CU بتاعتة 
والهدف الاساسي من حاجة زي كدا اكيد تحسين ال Performance وسرعة تنفيذ ال apps 
فهقدر من خلال ال Concept ده اني اخلي كل Core Or CPU انه ينفذ app أو Process ويتنفذوا كلهم في نفس الوقت فعليا بقا والنظام ده بي Share Memory & Clock يعني ايه يعني كلهم شايفين نفس ال Memory Or Ram يعني ممكن كدا يحصل Communications من ال process المختلفة ان واحدة تكتب مثلا والاخري تقرأ الي اتكتب 
يعني ايه طيب لنفس ال Clock بتاعت الجهاز يعني لما تشتري Processor ويقولك ان سرعتة 3 giga H دي  التردد الي هو مقلوب الزمن  يعني ثلث نانو ثانية 
اتفقنا ان الي بيفهمة الكمبيوتر هي كهربا ف المسئول ان يديله بالس كهربا هي battery في ال motherboard 
الي هي ال Clock الي هي Clock cycle هي عبارة عن الوقت الي بيتشغل فيه ال Processor ده معناه ان كل ثلث ناونو ثانية في كهربا بتروح لل CPU عشان يشتغل 
واتفقنا ان ال Instructions انواع فكل نوع منهم بياخد Clock cycle مختلف عشان يشتغل او يتنفذ 
يعني مثلا ال Processor ده عشان ينفذ عملية الجمع محتاج two clock cycle والضرب مثلا ف محتاج 5 وال Instruction R/W 10 مثلا فف حسبنا مثلا ال AVG لقينا ان ال CPU بيحسب اي instruction في three clock cycle وال Clock Cycle ألواحدة مدتها ثلث نانو ثانية يبقي By AVG ال CPU بيقدر ينفذ Instruction كل نانو ثانية يعني ال CPU By AVG يقدر ينفذ 10^9 Instruction في ال Second 
ال Hardware بيشتغل في ال كهربا تكون Up فقط بس ها 
ف يعني ايه بردو بقا اكثر من CPU موجودين علي نفس ال Chip وبيعملوا Share لل Clock يعني كلهم بيشتغلوا مع بعض وكلهم نفس السرعة اكيد او يفصلوا مع بعض في عملية ال Sync دي هيعملها في ال Case دي ال OS 
	هي Increase Throughput كمية الانجاز يعني كمية ال Instructions في وحدة الوقت الي عندي وطبعا 
	ف  ال Throughput زاد عشان بنفذ اكثر من Instruction في وحدة الوقت الي كانت عندي 
	ال Parallel System مفيد ايضا اقتصاديا _Economical_ وبردو بيزود ال Reliability عشان مثلا لو واحد من ال Cores دي حصلة حاجة فانا ماتأثرتش كتير وهيزال ال Programs والجهاز شغال عادي وده بنسمية graceful degradation 

في Overhead time بندفعة عشان ال Processors دول يكلموا بعض او يشتغلوا مع بعض يعني لو عندي Processor بينفذ Process معينة في 10 s لو جبت 10 Processor ينفذوا المهمة دي او ال Process دي عشان اقسمها عليها وتتنفذ اسرع ف المفروض تتنفذ ف ثانية لا مهي مش هتبقي ثانية بالظبط هتبقي ثانية وشوية عشان ال overhead time انك لما تخلي كذا حد يشغلوا بشكل Parallel اكيد هيجي وقت هيعوزوا هما ال 2 نفس الحاجة ف واحد هيستني التاني يخلص يعني 
ومثال اخر ان ال CPU رقم 5 هيبقي محتاج عشان يشتغل result من CPU رقم 6 فف الحالة دي 5 هيستني 6 
لحد ما يخلص 
فدور ال OS اكيد هنا انه يوزع الشغل علي ال CPUs المختلفة واكيد لازم يكون هو designed بده 

graceful degradation => تدهور رشيق 
at a time => في وقت واحد فعليا 
Throughput => ألانتاجية  

### Distributed System 
![[Pasted image 20260123035803.png]]

![[Pasted image 20260123035819.png]]
فكل Processor منفصل في مكان اخر عن ال Processors الاخري بلجهاز بتاعة وال Devices وال Hardware وال Storage وكل حاجة اكن يعني بيحصل بينهم Communication بين Computers مختلفة زي الي ف الصورة كدا وهما بقا متوصلين عبر ال network سواء بقا دي LAN OR internet فهيتربطوا ب Network ودي هتبقي Local او internet 
![[Pasted image 20260123035954.png]]
فميزة ده ايه اني اعمل Resource sharing مابينهم زي ال Printer or Scanner 
وومكن اسرع ال Computation Speed اقسم ال app لاكثر من جزء واشغل مل جزء علي جهاز لوحدة واجمع ال result ف الاخر ف ال Task الكبيرة هتتنفذ اسرع وفي بردو Reliability عشان لو واحد وقع الباقي شغال عادي 

![[Pasted image 20260123040440.png]]

ويتطلب زي ما باين كدا Infrastructure وبيتواصلوا ي ب LAN OR WAN وفي ال Model او ال System الي بنكلم فيه حاليا ممكن نشتغل Client - Server Or  Peer- to peer Models 

Client – Server Model
## السيرفر بيعمل إيه؟
- مخزن البيانات
- بيتحكم في الصلاحيات
- بيعمل processing
- مصدر الحقيقة الوحيد (Single Source of Truth)
- ف الي بيحصل في Client بيطلب Request معين ف ال Server يعمل Processing عليه ثم يرجعله Response 
## أمثلة حقيقية
- مواقع الويب (Facebook – Google)
## العيوب

❌ **Single Point of Failure**  
❌ لو السيرفر وقع → كله يقع  
❌ ضغط عالي على السيرفر  
❌ تكلفة أعلى
# ثانيًا: Peer to Peer (P2P)
## الفكرة الأساسية
مفيش سيرفر مركزي  
كل جهاز **Client + Server في نفس الوقت**
كل واحد:
- يطلب
- يرد
- يشارك موارد

## أمثلة حقيقية

- Torrent
- بعض ألعاب الأونلاين

- Blockchain
- مشاركة ملفات قديمة (LimeWire زمان 😄)

## المميزات

✅ مفيش نقطة فشل واحدة  
✅ توزيع حمل ممتاز  
✅ أقل تكلفة  
✅ scalable طبيعي
## العيوب
❌ أمان أقل  
❌ إدارة أصعب  
❌ Data consistency صعبة  
❌ الأداء مش ثابت

__________________
### Clustered System 
هي بردو عبارة عن مجموعة اجهزة بردو منفصلة كل جهاز لوحدو بكل ال Resources كل واحد ليه Hardware خاص بيه ولكن بقا مشتركين في ال _Storage_ كلهم بيشوفوا Memory واحدة ال Memory هنا مقصود بيها ال Hard disk ها 

- كل جهاز ليه **Hardware خاص بيه** (, OS , CPU, RAM, Network)
- لكن كلهم **متوصلين على Shared Storage** وبيشتغلوا مع بعض كأنهم **System واحد** لتحقيق:

- **High Availability**
- **Fault Tolerance** تحمل الاعطال 

- أحيانًا **Load Balancing**
✅ اللي بيكون مشترك هو **Storage فقط** مش ال Ram ها 

![[Pasted image 20260123043246.png]]
كلنا في الاخر بنقرأ ونكتب في نفس ال Storage 

![[Pasted image 20260123043343.png]]

- كلهم بيقرأوا ويكتبوا على نفس الـ Disk Storage
---

## Architecture Overview

![[Pasted image 20260123045342.png]]

> Communication = Network  يعني التواصل بينهم عبر 
> Data Sharing = Storage 


وفي نوعين من ال Clustering System 
Asymmetric  : (Active / Passive) 
- Server واحد بس **Active**

- باقي الـ Servers **Passive (Standby / Backup)**
### مثال
يعني مثلا عندي 10 Server مثلا ف واحد بس الي شغال والباقي قاعد backup يعني نسخة احتياطية لل Server ال main ده يعني ال 9 هيبقوا backup لو حصلة مشكلة الاساسي واحد بس من ال 9 الي مش شغالين اصلا هو يشتغل مكان الي حصلة مشكلة ده 
![[Pasted image 20260123043932.png]]

### المميزات

✅ بسيط  
✅ Stable  
✅ سهل الإدارة
### العيوب
❌ استهلاك موارد ضعيف  
❌ أغلب الهاردوير مش مستغل


لكن بقا في ال __Symmetric__ كلهم هيشتغلوا مع بعض (Active / Active) 
- **كل Nodes شغالة في نفس الوقت**
- كلهم بيخدموا Requests
- ولو Node وقع، الباقي يشيل الحمل

![[Pasted image 20260123044016.png]]

### المميزات

✅ استغلال كامل للموارد  
✅ Performance أعلى  
✅ Scalability أفضل
### العيوب
❌ أعقد في التصميم  
❌ محتاج Synchronization دقيق

- وده ليه استخدماتة وده ليه استخدماته 

ال Clustered الي يفرقوا عن ال Distributed هو ايه انه بي Share memory ده في ال Clustered ومافيش Network مابينا احنا في ال Clustered بيحصل ال Communication By Storage 

> **Clustered Systems focus on High Availability using Shared Storage, while Distributed Systems focus on Scalability using independent nodes connected over a network.**

### Real - Time Systems 
Control device => dedicated app such Controlling scientific => مخصص لحاجة معينة 
ده عبارة عن Software بي target Hardware معين وفي الحالة دي ممكن نستغني عن وجود ال OS اصلا 
وهذا لسبب بسيط ان مافيش غير ال Software ده هيكلم ال Hardware ف ليه يبقي في وسيط في النص 

![[Pasted image 20260123141314.png]]

Distributed => موزعة 
dedicated to you => مخصص لك 

عندنا نوعين من ال System ده 
Hard real - time => عنصر الوقت فيه مهم جدا 
يعني مافيش رفاهية ان ال app ده يهنج اصلا حتي لو نانو ثانية 
وماينفعش بردو تشغله في ال time - sharing يعني ماينفعش ابقي عامل ذراع روبوت يفتح بطن عيان والاقيه يوقف لازم يفضل مكمل 
![[Pasted image 20260123142109.png]]

Soft real time 
ده بردو فيه عنصر الوقت مهم لكن ممكن اتغاضي عنه بنسبة ضئيلة وعادي انه يشتغل علي Time Sharing system ![[Pasted image 20260123142316.png]]


### Handheld System 
وده نقصد بيه ال Software الي بيشتغل علي ال Mobile device 

![[Pasted image 20260123142523.png]]
وانا دلوقتي بعمل OS يشتغل علي Mobile Device شايف ايه التحديات الي ممكن اواجها عشان Manage ال hardware الصغير ده يعني الفرق ف ايه في الكمبيوتر الي حجمة كبير وال mobile ف ايه التحديات 
اولا نوعية ال I/O devices مختلفة تماما في ال Mobile لان في Touch Screen مثلا 
ونوعية ال Processor & Ram لان حجمهم هيبقي اقل اكيد لانه في جهاز صغير 
ال Representation بتاع ال data هيختلف بردو سواء في ال Memory or Storage 
وحجم ال Device نفسه بيختلف اصلا ولما اجي استخدم كاميرا امامية او خلفية وال Battery , ال Responsive سرعة الاستجابة هتبقي عامله ازاي كل ده دور ال OS انه يهندله وبي Manage كل ده ف لازم اكون عاملة Designed مناسب لكل ده 

______________________
_____________

Self Study => 
- Virtual Memory 
- File System Interface 
- File System Implementation 
 






