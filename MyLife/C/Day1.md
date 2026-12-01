ال C موجودة من اواخر الستينات كدا فهي اكيد لغة قديمة 
- الميزة في التعلم ال C انك تتعلم ال concepts الاساسية في ال programming وال basics الي موجودة في ال C هي هي موجودة في اي لغة اخري 
- في حاجات في C لما تتعلمها كويس هتبقي عارف C# كويس مثلا في ال C في Pointer لكن في C# موجود اه بس مابقاش مستخدم ف ليه بقا وبقا مستخدم حاجة بديله له ف ليه بردو هنعرف بقا ده كويس 

- هي مش من اللغات الميتة لا بالعكس لحد الان هي من top 10 rating في اللغات المستخدمة حول العالم 
#### Programming 
هو عملية Simulation بتحصل فبدل ما بأيدي احل مشكلة معينة ف انت بتعتمد علي ال Computer عشان يحللك المشكلة دي 
#### ال Programs بقا هو مجموعة من ال instructions بديها لجهاز ال computer عشان هو الي يفهمها ويحل المشكلة بدالي بدل ما انا احلها طب ايه هي اللغة الوحيدة الي اقدر اتواصل بيها مع جهاز الكمبيوتر عشان يحللي اي مشكلة ويفهم اي instruction مدهاله ف كانت هي ال signals الكهربا رايحة وجاية في حتة الحديدة الي تسمي كمبيوتر يعني في الاخر الكود او ال instructions الي بديها لل computer هتتحول ف الاخر ل signals الي هي كهربا يعني , عشان يقدر يفهمها ال computer 

ف احنا ك developers مش هينفع نبص علي ال instructions انها مجموعة من ال signals الي هي تتكون من high voltage و low voltage ف هنمثلهم ب __1 , 0__  ف بينا ك developers بدل ما هنقول اننا هنتعامل مع ال signals لا هنقول 0 , 1 
يبقي البرنامج عبارة عن كود هو مجموعة من ال _Instructions_ تمثل ك developer الي _0 ,1_ لكن في النهاية الكلام ده يتحول لمجموعة من ال signals الكهربا عشان الكمبيوتر يقدر يشتغل ويفهمها صح ويحل المشكلة الي عايزها . 
- اللغة الوحيدة الي بيفهما الكمبيوتر اطلقنا عليها __Machine Language__ وهي عبارة عن 0 , 1 وساعات بيقولوا بردو _Native code_ 
- وانا بقيت ك developer عشان اقدر اعمل app عشان اقدر اشغلة علي computer لازم يكون من 0 , 1 عشان يقدر يشتغل علي ال computer وده كان موجود في الاول خلي بالك اننا فعلا كنا بنكتب ال instructions ب 0 و 1 ونشغلها علي computer 
- ولما المشاكل بدأت تزيد واستخدامك للكمبيوتر لحل مشاكل كترت هيكتر الكود وهيبقي في صعوبة في كتابتة وانا بكتب 0 ,1 لما اكتب اكواد كتير جدا وهيبقي في صعوبة في فهمة وحل الايرورز والتعديل علي الكود وكتابة ال app 
- ف عشان كدا قرروا اختراع لغة جديدة في كتابة الكود وتكون اقرب لينا في القراية والفهم وسهله في الكتابة بس بردو لازم في الاخر تتحول ل 0 ,1 او Signals كهربا عشان يفهما الكمبيوتر ف اول لغة اتعملت كانت ال __ِAssembly__ ,وهي Low level language 
- يعني بدل ما تكتب أرقام ثنائية طويلة وصعبة، بتكتب **تعليمات مختصرة (mnemonics)** قريبة من لغة البشر، والـ Assembler يحولها لـ Machine Code. 
### 🔹 طيب ليه اتعملت أصلاً؟

1. **لتسهيل الكتابة والفهم**: بدل ما تكتب أوامر ثنائية (01001011...)، بتكتب أوامر أقرب للبشر زي `MOV`, `ADD`.
    
2. **تحكم كامل بالهاردوير**: زي التعامل المباشر مع الـ CPU, Memory, Registers.
    
3. **السرعة والأداء العالي**: كانت زمان أساسية لكتابة أنظمة التشغيل والبرامج اللي محتاجة أداء عالي.

وبعد شوية وقت لقينا ان ال assembly بردو مش احسن حاجة ليه لان بردو ال requirement كترت وال app الي بنتعامل معاة كبر ايضا وبردو هنلاقي صعوبة في فهم وتعديل وكتابة الكود 
فبدأنا بقا ننطلق ونكتب لغة اقرب لينا للفهم والقراية وكل لغة والتانية بتختلف الامكانيات الي تدهالي اللغة فمثلا ايه الي يفرق لغة X عن Y مثلا ان لفة بتخليني اكتب 10 instruction مثلا عشان print حاجة علي الشاشة لكن لفة اخري تخليني اكتب 5 بس وهكذا ف دي من الامكانيات وفي امكانيات اخري في ال performance سرعة تشغيل الكود او تحويلة ل 0 , 1 وهكذا بقا 
- ف عشان كدا اللغات تقسم الي قسمين اساسين وهما Low level language و High level language 
ال low بتبقي اقرب اكثر لل Machine code زي ال assembly 
وكل ما طلعت بال levels لفوق فكل ما قل عدد ال instructions قل عشان تنفذ حاجة والعكس صحيح  
- في ال high level الاوامر مش تسمي instructions ولكن تسمي Statements وفي ال low تسمي _instructions_ طب ايه الفرق يعم 
- ال Statements الواحدة بتبقي عبارة عن مجموعة من ال instructions لما تتحول ل Native code 
من اوائل اللغات ال FORTRAN و بسكال و Basic , Queue basic , C
وكل لغة منهم بتفرق عن التانية في الامكانيات الي ناقشناها و ال Syntax بتاع اللغة فكل لغة بها مفردات مختلفة و قواعد ايضا مختلفة 
من نقاط القوة ايضا في ال C ان في لغات كتير جات بعدها تأثرت بطريقة الكتابة او ال syntax يعني بتاعها مشابة ليها زي ال C++ و java  
->> كترتيب اللغات ف ال C الاول ثم ال C++ ثم ال java ثم ال C# 
- من الحاجات بردو الي بتفرق لغة عن الاخري هي paradigm التفكير او طريقة التفكير داخل اللغة او نمط او طريقة في التفكير فكل لغة برمجة بتستخدم طريقة تفكير بتحاول بيه تعكس تفكير البشر وكل لغة ممكن ت support Paradigm او اكثر وهي شغالة 

- ال C هي Procedural Programming language 
- ال C++ بت support ال procedural Programming language  ,ايضا ال OOP 
- ال C# بت Support ال OOP وال Functional Programming Language 
مش معني انها اسمها Functional Programming يبقي بنكتب فيها fun لا ما كله بكتب فيه fun حتي ال OOP بس هنعرف ليه بقا كل واحدة سميت كدا 

________
تعالي نروح حتة كدا ليه اصلا اختارنا ال 0 , 1 ليمثلوا ال low & high Voltage  لل Computer  
- الكمبيوتر من جوه مبني على **دوائر كهربائية** (transistors, logic gates). 
- - الترانزستور أساس عمله إنه **يفتح أو يقفل**:
    
 -  حالة _مغلق_ = مرور تيار قليل جدًا ≈ 0 → نمثلها بـ **0 (Low)**.

- حالة _مفتوح_ = مرور تيار كبير نسبيًا ≈ 1 → نمثلها بـ **1 (High)**.

إذن طبيعة الترانزستور الثنائية (on/off) هي اللي فرضت نظام الـ **Binary**

- التعامل مع جهد موجب وسالب يتطلب تغذية كهربائية مزدوجة (Dual Power Supply).
    
- ده معناه زيادة تكلفة وتعقيد الهاردوير.
الترانزستور أسرع بكتير لما يتعامل مع جهد موجب واحد بدل موجب وسالب 
لما استخدم ايضا 1 , 0 بتجنب مشكلة ال  **الضوضاء (Noise Margin)** 
- أي سلك بيحمل إشارة بيكون معرض للتشويش الكهرومغناطيسي (Electromagnetic Noise). 

__________________
##### Life Cycle for any application 
عشان اوصل ال app انه يبقي ال executable لازم اولا ال instructions بتاعتة في الاخر هتتحول ل 0 & 1 
اولا عشان اقدر اكتب اي لغة برمجة زي C مثلا لازم يبقي عندي Editor او Ide أكتب فيه ال Statements بتاعت اللغة وال Extension بتاع ال file هيكون .C في الاخر 
ال Notepad بتخزن ال Text زي ماهو مالهاش علاقة باي style او format ولا لون ولا اي حاجة من دول ف الحاجت دي تندرج تحت Word Express وال 2 تحت ال plan text editor 
الي بيترجملي الكلام او الكود الي بكتبة بلغة ال C ل machine code 0 & 1   هو ال __Compiler__ هو Software مين ال يبعمل ال software ده الي اخترع اللغة 
- ال Compiler لما يجي ي check علي ال app ويعمله عملية ال Compile هيبص علي حاجتين 
1. هل ال Syntax صح ؟ 
2.  ال Semantic هل انت مكون الجملة صح يبقي انت عديت من مرحلة ال Syntax الي هي تسمي Scanner وعايز تشوف بقا ال Syntax الصح الي انت كاتبة ده هل مكون فيه الجملة صح  
كل لغة بيبقي ليها ال compiler الخاص بيها خلي بالك مختلف عن اللغات الاخري 

- جوا نفس اللغة خلي بالك هحتاج اكثر من Compiler ليه عشان علي حسب ال OS الي انت هتشتغل عليه بيبقي ليه Compiler مختلف لان كل OS له Systems Calls مختلفة عن ال OS الاخر ف بالتالي ال compiler هيختلف باختلاف ال OS وكل Compiler ل OS معين بردو بيبقي له Versions يعني كل ما حاجة جديدة تطلع في اللغة او اي updates اكيد هعمل بردو Update لل Compiler بتاعها ف عشان كدا بقا ليه Versions  ففي c99 , c11 , c17 c19  
#### ايه الفرق بين ال Compiler وال Interpreter

- ايه اصلا ال Interpreter هو بردو مترجم بيلف علي الكود ويحولو في الاخر الي 0 & 1 عشان ال computer يفهمة لكن ال Interpreter بيترجم سطر سطر يعني لو فيه مشكلة في سطر بيعمله skip ويروح للي بعده 
- -ال **Interpreter**: برنامج بيقرأ الكود سطر بسطر (أو تعليمة بتعليمة) وينفذها مباشرة بدون ما يولّد ملف تنفيذي مستقل. 
- ال **Compiler**: برنامج بيترجم الكود المكتوب بلغة عالية المستوى (High-level language) مرة واحدة إلى **كود منخفض المستوى** (عادة Machine Code أو Bytecode). 
ف ال compiler بقا لا لو في مشكلة في سطر معين مش هيروح للي بعده غير لما تحل السطر الكود الي فيه المشكلة ده 

## الأداء (Performance)

- ال **Compiler** أسرع في التشغيل لأن الترجمة بتتم مرة واحدة فقط → الكود بيتحول لـ Machine Code جاهز.
    
- ال **Interpreter** أبطأ لأنه بيترجم وينفذ "في نفس اللحظة" سطر بسطر.
- ال **Interpreter** مناسب للتجربة والتطوير السريع (Rapid Prototyping) → تعدل الكود وتشغله فورًا.
    
- ال **Compiler** مناسب للبرامج الكبيرة اللي محتاجة كفاءة وسرعة عالية (أنظمة تشغيل، ألعاب، برامج ضخمة).
- **Compiled Languages**: C, C++, Rust, Go. 
- **Interpreted Languages**: Python, JavaScript, Ruby , HTML . 
- **Hybrid (وسط بين الاثنين)**:
    
    - Java → يتكمبيل أولًا إلى **Bytecode** (ملف `.class`)، بعدين يتفسّر أو يُترجم وقت التشغيل (JVM + JIT).

 - C# → نفس الفكرة باستخدام CLR. 

طب تعالي نعرف يعني ايه Compiler باختصار كدا ومكون من ايه وبتاع 
## Compiler is a Software Translate one language to another 
another this is ML Or Native code 
اول Compiler اتعمل علي لغة ال FORTRAN 
في حاجة كدا اسمها Lineker ايه هو ودورة ايه 
الـ **Linker** هو برنامج بيشتغل بعد الـ **Compiler** في عملية بناء البرنامج (Build Process).  
وظيفته: **ربط (Link) الأجزاء المترجمة مع بعض** عشان يطلع ملف تنفيذي واحد متكامل. 
فهو بيعمل merge لل library المسنخدمة في الكود مع الكود الاصلي 
ال Compiler بقا مكون من مجموعة من ال Phases ايه هي 
1. Scanner (Lexel analysis) -> input (Source code)  -> Output -> Tokens 
2. Parser (Syntax analysis) -> input (Tokens)  -> Output -> parse tree or syntax tree 
3. Semantic Analyzer -> input (parse tree or syntax tree ) -> Output (Annotated tree) 
4. Source Code Optimizer -> input (Annotated tree)  -> Output -> (Intermediate Code) 
5. Code Generator -> Input (Intermediate Code) -> Output -> (Target Code) 
6. Target Code Optimizer -> Input (Target Code) -> Output (Target Code Optimizer) Improve for Target code 
### Compiler-based (مثال: C, C++):

1. الكود يمر بمراحل:
    
    - **Lexical Analysis** (تحويل النص لتوكنز).
        
    - **Syntax Analysis** (بناء شجرة قواعد – Parse Tree).
        
    - **Semantic Analysis** (تأكد المعاني صح: أنواع البيانات، المتغيرات...).
        
    - **Optimization** (تحسين الأداء والذاكرة).
        
    - **Code Generation** (إنتاج Machine Code).
        
    - Target Code Optimizer 

###  Interpreter-based (مثال: Python, JavaScript):

1. الـ Interpreter يقرأ الكود مباشرة.
    
2. يعمل **Parsing** بسيط → ينفذ السطر.
    
3. مفيش ملف تنفيذي مستقل؛ الكود محتاج Interpreter في كل مرة
_____________________
ال Compiler اه بيطلع فايل فيه 0 & 1 ولكن مش بردو exe بيبقي __Object file__ والكود الي مكتوب جواه برغم انه 0 & 1 بنسميه بردو Object Code يعني برغم انه 0 & 1 لكن غير مؤهل انك تعمله execution ليه بقا عشان لو كذا حد بيتشغل علي نفس ال app في عملية ال integration تكون سهله لان كل واحدة هيطلع علي جهازه Object File ف ازاي بقا نعمل integration لكل دول مع بعض عشان يبقي ال app exe ويشتغل هنحتاج هنا بقا software اخر دوره انه يجمع او merge ال Object file المختلفة في app واحد قابل للتنفيذ او exe 
هو ال __Linker__ ودي المرحلة الاخري الي بعد ال compiler وده الي بيتم لاني وانا شغال بستعين ب library ف ال library دي في another file من object file ف الي بيعملها merge مع كودك الي كاتبة ويطلعلك ف الاخر exe قابل للتنفيذ او التشغيل هو ال linker 

- حتي لو شغال لوحدي ايضا بردو ال file بيطلع obj ثم يعدي علي ال Linker طب ليه ؟ وكون انه بيعدي علي ال linker اكيد بيعمل merge لمجموعة من الكود في كودك 

- يعني ايه Library اصلا هي مجموعة من الاكواد انت بتستخدمها في كودك جاهزة بتستخدمها بشكل مباشر وبدون ما تكتبها اكثر من مرة وهي عبارة عن مجموعة من ال Systems calls بتساعدك تنفذ حاجة في كودك زي مثلا انك تطبع حاجة علي ال console فالي اخترع بردو اللغة قالك يعم هريحك مش هخليك تكتب ال systems calls دي انا كاتبهالك ما عليك بس الا انك تستدعيها في كودك ف كدا بقا الكود الي انت كاتبة وال library الي انت ايضا مستدعيها فيها اكواد لازم ال 2 في النهاية يحصلهم merge مع بعض ف ده دور مين ال __Linker__ عشان انت اصلا في الكود يادوب بت reference عليهم لكن هما مش موجودين بالفعل وال compiler مش دوره انه يجبهم ويعملهملك merge مع كودك

- فبدل بقا ماتعمل كل المراحل دي بنفسك اتوفرك بردو مجموعة من ال tools او ال apps تعملك كل المراحل دي بضغطة زرار ال =>  compile  edit وال link وال run وال debug كمان ,وتسمي  IDES اختصار ل integrated Development environment .
- عملية ال build هي _compile + link_ مع بعض 
_________________________________

 #### - ال  Procedural Programming language البرنامج في ال C بيبقي داخل مجموعة من ال blocks وكل block بنطلق عليه fun ف ال Fun هي ايه هي block of codes وبتنفذ حاجة معينة ف عشان كدا الوحدة الاساسية لل C هي ال Fun ف عشان كدا سميت Procedural 
 ال app او اي Project بيبدأ Execution منين ففي Standard واحد كله بيمشي عليه بيتم فيه بدأ البرنامج 
 ف تم توحيد ال entry point for app او المكان الي هنبدأ فيه Execution لل app وهي ال __Main Fun__ وال care braces هي تحدد بداية ونهاية ال block of code for any fun  

- عشان اطبع حاجة علي الشاشة بستخدم fun جاهزة يادوب بس بستدعيها او اعملها calling وهي ال `printf` اختصار Print format 
- ال C تكون case-sensitive language يعني بتفرق بين الحرف اذا كان Capital او small يعني لو كتبت متغير كدا X غير x  
- وقاعدة اخري عشان تعرف ال compiler ان ال statement دي خلصت وروح للي بعدها لازم بعد كل statement احط semi colon _;_ 

- في حاجة الاول بيعملها ال compiler وهي Preprocessing directive or instructions دي عبارة عن ايه 
- ال compiler بيعمل المرحلة دي قبل ما ي compile ال app ويخش علي ال statements وكدا 
فهي بتبقي مكتبات او library خارجية موجودة علي ال Hard disk فيها اكواد اخري 
في الاول وانا في مرحلة ال compilation اصلا ال compiler مش هيبقي فاهم يعني ايه printf دي اصلا ليه لان كودا بجيبة في مرحلة ال linker مش صح طب ايه الحل ف بطمنة بحاجة بعملها اني بقولو يعم ماتقلقش الكود بتاعها هيجي في مرحلة ال linking وهتفهمها باني ب include __header file__ خلي بالك ال header file ده مش جواه كود ال fun بتاعت print مثلا لا اكواد ال fun بتبقي موجودة في file ال extension بتاعها lib 

- يبقي الكود بتاع اي fun انت بتستخدمها بيبقي مش موجود بداخل ال header file ها الي هو بعد # طب ال header بيبقي مكتوب فيه ايه بيبقي فيه ال prototype بتاع ال fun يعني تعريفها بس او description بوصف ليه ال fun لل compiler عشان يطمن ان ال fun دي موجودة وكودها هيجيلي بعدين في مرحلة ال linking 
- وارد ان بعد مرحلة ال compilation يحصل linking error لما ال linker يجي ال link ال code بتاعك مع ال library يلاقي مشكلة حصلت ومايقدرش يطلع file exe 

- ال compiler مكان مثلا ال print f بيقول هنا انا هستدعي external library or fun عشان تتحط مكان ال statement دي وهو في مرحلة ال compilation ف عشان كدا ال library دي اصلا بيبقي معمولها compilation خلي بالك ومتحوله ل file object 
### 🔹 إيه اللي بيحصل مع `#include <stdio.h>` ؟

- الـ **Preprocessor** قبل ما يسلم الكود للـ Compiler، يروح يفتح ملف المكتبة `stdio.h`.
    
- الملف ده فيه **تصريحات (Declarations)** للدوال زي `printf`, `scanf` … إلخ.
    
- مش الكود الكامل للتنفيذ، لكن _التعريفات_ اللي بتخلي الـ Compiler يفهم:
    
    - "فيه دالة اسمها `printf`، بترجع `int`، وب تاخد `const char*` كـ parameter."
        

مثال من `stdio.h` (مبسط):

`int printf(const char *format, ...);`

---

### 🔹 طيب فين الكود الحقيقي بتاع `printf`؟

- الكود الأصلي (Implementation) موجود في **المكتبة القياسية** (Standard Library) المترجمة مسبقًا كـ Object Files (`.o`) أو مكتبات (`.lib`/`.dll` أو `.so`).
    
- بعد الـ Compilation، ييجي دور الـ **Linker**، ويقول:
    
    - "أها، البرنامج استخدم `printf`. لازم أربطه (link) بالكود الحقيقي من مكتبة `libc`."
        
- النتيجة: الكود النهائي يحتوي نسخة حقيقية من `printf`.
    

---

###  إذن: بعد `#`

- اللي بعد `#` مش بينسخ الكود الكامل لجسم الدوال زي `printf`.
    
- اللي بيحصل إنه ينسخ **التصريحات (Prototypes & Definitions)** بس.
    
- التنفيذ الحقيقي بيجي من **المكتبات اللي بيضيفها الـ Linker**.

- ## Preprocessing Directive

- دي أوامر خاصة بتبدأ بـ `#` (علامة الشباك) في لغة C/C++.
    
- **مش تعليمات للكمبيوتر**، دي أوامر للـ **Preprocessor** (مرحلة تسبق الـ Compiler).
    
- أمثلة:
    
    - `#include <stdio.h>` → إدراج ملف مكتبة قبل الترجمة.
        
    - `#define PI 3.14` → تعريف ثابت أو ماكرو.
        
    - `#ifdef` / `#endif` → يتحكم في أجزاء من الكود (Conditional Compilation).
        

💡 الهدف: تجهيز الكود قبل ما يدخل على الـ Compiler

#include `<stdio.h>` => Standard input output 



Source Code (فيه #directives)
        ↓
Preprocessor
        ↓
Modified Source Code (مفيهوش directives)
        ↓
Compiler
        ↓
Object File (.o)
        ↓
Linker
        ↓
Executable (.exe / .out)
وانا بب print بيبقي في رموز معينة مش بقدر اطبعا داخل ال double quotation ف بلجأ ل Escape Sequence؟ 
- هي رموز خاصة بتبدأ بعلامة **`\` (Backslash)**. 
    
- بتقول لل compiler : "خلي بالك، اللي جاي مش نص عادي، ده رمز خاص له معنى معين."
`#include <stdio.h>`
`int main() {`
    `printf("Hello\nWorld\n");`
    `printf("Item1\tItem2\tItem3\n");`
    `printf("She said: \"Hello!\"\n");`
    `return 0;`
`}`
this is output 

Hello
World
Item1   Item2   Item3
She said: "Hello!"   
- لما اكون عايز اطبع حاجة بين  double quotation بحطها بين 2 Backslash \ 

|      |                                          |
| ---- | ---------------------------------------- |
| `\r` | Carriage Return (يرجع المؤشر لأول السطر) |

|      |                                |
| ---- | ------------------------------ |
| `\b` | Backspace (يمسح آخر حرف قبلها) |

 `// this is a one sentence comment`
 `/*`
 `this is multi statement`
 `comment`  
 `*/`  
 - ال comment ال compiler بيعمله skip يعني مش بيعمله compile هو بيبقي وصف لل code الي كاتبة مش اكثر  

- كل ال data الي بتتعامل معاها في الكود بانواعها المختلفة سواء كانت ارقام او حروف او array حتي لازم في الاخر هتمثل في ال memory ب 0 & 1 
- طب ال hardware هيتعامل مع ال data دي ازاي اولا اي نوع data يعني اي datatype لما يتحول ل 0&1 بيبقي مختلف تماما عن اي datatype اخر في ال 0 & 1 فكل datatype تحول ل 0 &1 مختلفة عن الاخر 
- وبما ان كل data طريقة تمثيلها ل 0 & 1 مختلفة عن الاخر اذا كل نوع هياخد حجم مختلف في ال memory
اي data لما يتعملها load في ال memory بيتحجزلها مكانين مكان يخزن فيه ال instructions والاخر ال data الفعلية وبتاع ال data اصلا بردو بيتقسم لحاجتين 

- كل مكان في ال memory له address مختلف عن التاني وانت وحظط بقا ف ان ال OS هيحطلك ال data بتاعتك فين في ال memory ف المفروض الي يحصل وانا ب develop ال app بتاعي اقول هات ال data دي من المكان الفلاني من ال memory و خد خزن ال data دي في المكان الفلاني ف الموضوع صعب اننا نتعامل كدا واحنا بنكتب الكود 
- ف بقينا بدل ما نقول علي ال address هات او خزن ال data دي في المكان 10 مثلا بدلنا ده برموز او مصطلحات  زي مثلا  X او المكان الي اسمه salary او المكان الي اسمه name فبدل ما كان كل مكان في ال memory بنوصله عن طريق عنوانه بقينا بنوصله عن طريقة اسمه وال compiler في الاخر يمثل ده لعنوان فعلي في ال memory خلي بالك 
- الاماكن الي في ال memory الي هستخدمها في ال app بتاعي وكل شوية بعمل عليها load & store سميت ب __Variables__  
- ف ال Variables هي مجموعة اماكن في ال memory بستخدمها عشان احط فيها data واخد منها data وعشان نقدر نوصلها بنسمي ال variables باسمامي عشان تبقي reference لينا نقدر نوصلها في ال memory الي بنقول عليهم _Identifiers_ 
- وكدا اي variable بتشتغل عليه لازم يبقي ليه _اسم ولازم يبقي له عنوان في ال Memory ولازم يبقي له Value ولازم يبقي له Type هل بقا رقم ولا رقم عشري ولا حرف ولا نص كبير_ لان ده بيفرق في طريقة ال representation في ال memory لان كل type قولنا ان له حجم مختلف في ال memory 

وكل لغة من لغات البرمجة بيبقي لها مجموعة من ال Supports datatypes وبيختلف ده عن لغة واخري ودي من الامكانيات الي بتوفرها كل لغة عن التانية ايضا 
###### Built in datatypes => يعني انواع بيانات متعرفة في اللفة نفسها محجوزة الكمبيولر عارفها 
#EX 
`int , float , char ` 
How to defination Variable ? 
`int x = 10 ;` in runtime 
هيتحجز مكان في ال memory نوعة integer واسمه x ليا انا ك developer وال value بتاعتة هي 10 
كدا انا عملت Declaration for variable و ايضا initialization  عشان حطيت فيه قيمة ابتدائية 
واقدر اغير القيمة القديمة الي هي 10 وابدلها برقم اخر زي كدا   `;x=7`  
انا اصلا معنديش datatype اسمه string هو user define هو واحد عمله وبدأنا نستخدمة عشان كدا بن include ال library بتاعتة في ال C++ لكن هو مش built in datatype 
-> في ال C مافيش datatype bool وايضا ولا string
اقدر اعرف اكثر من variable في نفس ال line لكن شرط نفس ال datatype وافصل بينهم ب colon 
    `int x, y = 4;` 

Another datatypes 
`float z = 6.9;`
`char ch = 'a';`
الحجم الي بياخده ال variable في Win غير linux حتي لو نفس ال Type خلي بالك عشان كدا لما compile حاجة علي win وعايز اشغلها علي linux في الاغلب مش بتشتغل 
- اتفقنا ان Printf هو حافظ مش فاهم بياخد الكلام الي بين ال double quotation ويطبعها زي ما هي يعني لو اديته x مش هيطبع ال Value بتاعتة لا هيطبعها زي ما هي x يبقي اي اسم variable هحطة بينت ال quotation هيطبع زي ما هو يبقي ماينفعش ال x الي عايز اطبعة اطبعة بين ال quotation هيبقي برا بس انا جوا ال quotation هقول لل print f خلي بالك في المكان ده عايز اطبع variable ف بقولها ده ازاي بقا 

**Format Specifiers**  => وهي رموز بتحدد نوع البيانات اللي هتطبعها أو هتقرأها 
% + Type Variable (char) 
وكل حرف يمثل datatype مختلفة 
1.  int or bool => %d , %i => decimal or integer 
2. float => %f 
3. decimal => %lf 
4. char => %c
5. string => %s 
الي تحت دول لو عايز استخدم ارقام integer كبيرة 
6. long => %ld
7.  long long => %lld
- `long` ≥ 32 بت، `long long` ≥ 64 بت.
    
- الطباعة: `ld%` لـ `long`، 
- و `lld%` لـ `long long`.

الترتيب بيفرق خلي بالك وانا بطبع اكثر من variable في نفس الوقت في ال print 
زي كدا 
    `printf( "the result is = %i \t second = %d \n", x , y );`
- هنا اكيد هيطبع ال x الاول ثم ال y 
ليه بقا مثلا لما يكون في متغير نوعة integer مثلا وبدل وانا في الطباعة المتغير ده اكتب %d كتبت %f  ليه مايطبعش مثلا لو هو 7 يطبع كدا 7.0000 والعكس بردو لو رقم float مثلا 6.8 ليه لو كتبت %d يطبع ب 6 فليه بيطبع ارقام غريبة غير دي 
لان بقا قولنا ان كل نوع datatype لهو تمثيل مختلف في ال memory وطريقتة انها تتمثل ل 0 & 1 وتروح لل memory كل نوع datatype مختلف ايضا ف عشان كدا مابيطلعش الرقم الي انت متوقعة 
ال char ازاي يمثل ل 0 &1 اولا في حاجة اسمها ASCII Table ده يمثل كل حروف والرموز برقم اهو 

[acii code all.pdf](file:///D:/explantion%20slides/acii%20code%20all.pdf) موجود في هذا اللينك 
ده الحروف فقط [accii code letter.pdf](file:///D:/explantion%20slides/accii%20code%20letter.pdf)
ال ASCII ده حاجة standard سواء انا بستخدم اي لغة ها 

- والارقام بقا دي من 0 ل 255 عشان كدا ال char يمثل ب 1 byte يعني اصلا الي بيحصل ال compiler يبص علي حرف ال a يلاقية في ال ASCII ب 97 فيحول ال 97 ل 0& 1 في ال memory يعني كدا 97 هي الي في ال memory ف انت لو قولتلو عايزها %d هيدهالك 97  لكن لو قولتلو عايزها %c هيدهالك a وهكذا 
- كل حاجة في الاخر علي ال hardware بتبقي ب 0 & 1 
How to take input form user by keyboard ? 
بستخدم `scanf` دي الي باخد من خلالها input من ال user وشكلها بيبقي عامل ازاي بقا 
ف لازم بردو في ال `scanf` احدد نوع ال data الي هيقراها بواسطة ايضا **Format Specifiers** و ايه المتغير ده اصلا اسمه ايه يعني الي هيخزن ال Value دي 
- تعالي كدا نتخيل ان عندي متغير X ده عنوانة ab12 تمام 
لما كنا في printf انا كنت بقوله ايه بقولو ي سيدي انا عايز اطبع في المكان ده رقم integer واقول خد اهو بعديها ال value بتاع ال x واخد بالك بقول ايه بديله ال value بتاعت ال x يحطها مكان d% مثلا تمام 
لكن في scanf بقا ايه الي هيحصل ف انا هقولو اقرأ حاجة من ال keyboard الي هتبقي ال Value وحطها في المكان ده في ال memory يبقي انا هاخد اصلا ال value من ال user واحطها في عنوان المتغير ف عشان كدا انا ببعتله عنوان المتغير عشان يخزن فيه ال value الي هيخدها في ال runtime يبقي انا ببعت عنوان x عشان scanf توصل لعنوان المتغير ده وتخزن فيه ال Value الي هتاخدها وعنوان ال X بعمله باستخدام ال _&_ 
ف عشان كدا بكتب كدا 
 `scanf("%d",&x);`  
- كدا بقا بقولو خد value نوعها integer من ال User بال keyboard حط ال Value دي في العنوان ده الي هو ab12 الي قولنا عليه فوق
في ال C لو المتغير ما ادتهوش initial value وطبعت قيمتة هيطبع __garbage value او random value__ دي يعني ايه بيبقي في مكان قبليك فيه value ف انت اتحطيت مكانة ف ال OS مش هيسمح ال Value بتاعت المتغير القديم غير لما انت تاخد value ف كدا اكنك خدت ال value بتاعت المتغير الي كان قبليك في المكان ده في ال memory وجايز جدا كل مرة run تلاقي قيمة مختلفة لان جايز جدا ال OS يحطك في مكان اخر ب value اخري ف عشان كدا ك best practice انك تحط لل variable قيمة ابتدائية 
______
1. **Arithmetic Operators**: `+ - * / %` 
#EX 
`x = x + 2; or x +=2;
`
Prefix Operator => ++X -> add 1 to Variable X 
Postfix Operator => X++ -> add 1 to Variable X also 
- هو مافيش فرق بين النوعين لو بستخدمهم لوحدهم لكن لو دخلوا في Equation او Print مثلا هيبقي في فرق طبعا وانا عارفه المفروض 
مش دايما حلي لاي مشكلة اني هقول همشي خطواط ل statements معينة لكود وخلاص كدا هتتحل لا ساعات بقف واقيم الموقف او استني action يحصل بناءا علي احدد هكمل في انهو طريق يعني ب evaluate المشكلة بعد statements معينة من الكود اقف واقرر هعمل ايه بعدها 
فانا بقف ساعات واسأل سؤال وبناء علي الاجابة اشوف انا همشي في انهو Branch ف ده يسمي __Branching__ 
فده بقا في ال Programming بعملوا ازاي عن طريق ال __If statement او ال Switch Statement__
net salary => صافي المرتب 
نتيجة ال If condation بتكون ياما True او False لو True هيتنفذ ال Body بتاعها الي بيبقي في care Braces او لا لو في line واحد يعني لو ب False هي skip ال body بتاعها ويكمل الكود عادي 
#EX 
`float Salary;`
 `printf("Enter Your Salary\n");`
 `scanf("%f",&Salary);`
 `if(Salary>5000){`
        `Salary-=(Salary*0.1); this is body for if condation`
    `printf("Net Salary is %f\n",Salary);`
 `}`
وفي ال Check in If بنستخدم ايه بقا 
 **Relational Operators**: `== != > < >= <=`  always Result is True Or False 
 - بالنسبة لل If لو رجعت 0 تبقي False أي رقم اخر غير ال 0 معناها __True__ مهمة جدا دي ها حتي لو سالب 
 Debug for App 
 اني هتفرج علي app وهو بيحصله execution خطوة بخطوة والهدف من ده ايه اكتشاف ال Bugs الي عندك 
 وهي ال Bugs الي بتبقي في ال Logical Error دي ان app مافهوش حاجة خالص وبيحصل execution عادي ولكن بقا ال result بتطلع غلط مش زي مانا عايز مثلا ف احسن طريقة لمعرفة ليه ال result بتطلع غلط واكشتف ال bugs هي اني اعمل debugging وده مهم جدا بردو في ال app الي بتكون كبيرة جدا والجأ بقا لل Debugger  
 Debug => Tracing + Watch 
 `getche()` هي **دالة لإدخال حرف واحد من لوحة المفاتيح**،  
لكن الفرق المهم إنها **بتعرض الحرف اللي كتبته على الشاشة** في نفس اللحظة يعني مش بحتاج ادوس Enter بعد ما اخد ال char من ال keyboard وايضا كمان تظهره علطول في ال Console 
تحتاج library وهي `<include <conio.h#
لكن بقا ال Getch بس دي مش بتستني انك تدوس enter عشان تحط ال char في ال variable أيضا ولكن مش بتعرضهولك بقا  في ال Console ف هتحس اكنك مادخلتش حاجة اصلا اكنك دخلت string فاضي ف عشان كدا ممكن ال Getche افضل ك Readability يعني ` 
الافضل استخدم 
##  الفرق بين `getche()` و `getch()` و `getchar()`

| الدالة        | مكانها  | هل بتعرض الحرف؟ | بتنتظر Enter؟ | ملاحظات                  |     |
| ------------- | ------- | --------------- | ------------- | ------------------------ | --- |
| **getch()**   | conio.h | ❌ لا            | ❌ لا          | تقرأ الحرف بدون ما تظهره |     |
| **getche()**  | conio.h | ✅ نعم           | ❌ لا          | تقرأ الحرف وتعرضه فورًا  |     |
| **getchar()** | stdio.h | ✅ نعم           | ✅ نعم         | بتحتاج تضغط Enter        |     |
- الافضل استخدم اي حاجة منهم في قراءة ال char لأن ال `scanf` بتعمل مشكلة في قراءة ال char _مهم_ 
- لو قريت char وراه integer هتحصل مشكلة في ال `scanf` 

- ال `getc()` بتُستخدم **لقراءة حرف واحد فقط** من **ملف** أو **stdin (يعني لوحة المفاتيح)**.
`int getc(FILE *stream);` 
#EX 
 `char c=getc(stdin);`
ال `gets()` بتقرأ **سطر كامل من النص** (string) من لوحة المفاتيح لحد ما المستخدم يضغط Enter.
يعني الميزة انها تقرأ سطر فيه مسافات واي حاجة زي مانت عايز 
#EX 
`char name[30];`
`printf("Enter your name: ");`
`gets(name);`
`printf("Hello %s", name);`
لكن ❗ **في مشكلة كبيرة جدًا مع `gets()`**:

> لأنها **ما بتتحققش من حجم المصفوفة**، فلو المستخدم كتب أكتر من 30 حرف في المثال فوق → البرنامج ممكن يعمل crash (buffer overflow).  
> علشان كده تم **إلغاؤها (deprecated)** في C11.
وده كان البديل لها الامن 
`fgets(name, sizeof(name), stdin);`

- وفي ايضا Puts و Putc زي ال get 
Else => If Condation is False or Other 
يعني كل ال cases ماتحققتش يبقي هلجأ لل Else 
**Hexa Num** ده نظام عد من 0 ل 15 
__________
_______
[[Day2]]


  
 




