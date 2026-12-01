ايه هو ال MVC ده اصلا 
# Model-View-Controller (Cross - platform)
is a **design pattern** used to decouple user-interface (view), data (model), and application logic (controller). This pattern helps to achieve separation of concerns.
A design pattern for achieving a clean separation of concerns 
وده أسلوب أو نمط تصميم **(Design Pattern)** بيقسم التطبيق إلى 3 أجزاء واضحة ومسؤولة عن حاجات مختلفة، بدل ما تكون كل الوظايف في جزء واحد. 
الفكرة الأساسية إنك تفصل **البيانات (Data)**، **المنطق (Logic)**، و**المظهر/التفاعل مع المستخدم (UI)** بحيث كل جزء يشتغل لوحده. دي حاجة مهمة جدًا في المشاريع الكبيرة عشان تسهل الصيانة والتطوير. 

### **Model (الموديل)**
اني ب mapping اي table في ال DB الي class  
مسؤولة عن التعامل مع البيانات (Database, Business logic). 
ال BL دي الي هي العمليات الي هتبقي الي ال Class يعني ابحث عن مثلا Instructor باسمه ف دي BL عايز Delete Instructor 
يبقي ال Classes الي ف ال model هي بت mapping علي جداول في ال DB 
ده الجزء المسؤول عن:
- البيانات نفسها (مثل الصفوف في قاعدة البيانات).
- منطق الأعمال (Business Logic) زي قواعد التحقق من البيانات.
- التعامل مع **Database** أو أي مصدر بيانات تاني.
📌 مثال بسيط: موديل يمثل مستخدم (User) فيه اسم، بريد وكلمة مرور.

 ### **View** – العرض (html & CSS & JS)
   مسؤولة عن عرض البيانات للمستخدم (UI). 
   الي بتعمله انها تدوس علي action وتحصل او تبعت data لل controller وال view ده بقا هو الي بيظهر لل end user 
   ده الجزء اللي بيشوفه المستخدم:

- العرض اللي بتقدّمه الصفحة في المتصفح (HTML + Razor في ASP.NET).
- بيركز فقط على **Presentation** (عرض وتنسيق البيانات).
📌 زي صفحة القائمة اللي بتعرض بيانات الأشخاص للمستخدم.
### **Controller** – وحدة التحكم
   Core for MVC & Bridge for view & Model 
بي get request from view and handle this request and call method in model related this request and data base set data to controller and controller set data to view and this is response
 مسؤولة عن استقبال الـ Requests من المستخدم، وتنفيذ الـ Logic المناسب، وبعدها تبعت البيانات للـ View.
 
ده الجزء اللي:
- بيستقبل **طلبات المستخدم (Requests)** من المتصفح.
- بياخد البيانات من الموديل ويحدد **أي View** يعرضها.
- بيشتغل كوسيط بين Model و View.
📌 مثال عملي: المستخدم يطلب صفحة تفاصيل شخص → Controller يستقبل الطلب → يجيب بيانات الشخص من Model → يبعتهال View علشان تظهر
________


**Separation of Concerns**: فصل مهام كل جزء في التطبيق. 
ال **Razor**: Syntax (طريقة كتابة) في ASP.NET لربط/C# مع HTML.  

ال **MVC في ASP.NET** هي طريقة Microsoft لبناء مواقع **Dynamic Websites / Web Apps** بشكل منظم. المفيد فيها:

✅ **Separation of Concerns** – يعني تفصل كل جزء من التطبيق عن الباقي عشان كل جزء لوحده واضح وسهل تغييره بدون تأثير على الباقي.  
✅ **Testability** – سهل تعمل اختبارات (Unit Testing) لكل جزء مستقلاً.  
✅ **Scalability** – لو المشروع كبير هيسهل عليك تكبيره وتعديله.  
✅ **Control over HTML/JavaScript** – تحكم أكبر في شكل الصفحات وأسلوب التفاعل.

## 🧠 ازاي Request بيتنقل في MVC؟

التدفق (Flow) في MVC بيكون عادة كده:
1. المستخدم يرسل **Request** للصفحة عبر المتصفح.
2. ال **Controller** يستقبل الطلب ويتعامل مع البيانات.
3. لو محتاج بيانات من **Model** بيجيبها.
4. يختار View ويبعتها ل Model علشان يعرض البيانات للمستخدم.
ده بيسمح بفصل المنطق عن العرض بشكل نظيف.

__________________


ايه اولا الفرق بين ال Console app او ال Desktop وال Web 
ان ال Desktop لو حصل فيه تحديث انت الي لازم تحدثة بايدك وتعرف اصلا ان نزل تحديث يعني ممكن تعرف متاخر ان في Feature زيادة اضافت مثلا لكن ال Web اكيد لو حصل تخديث هتلاقي التحديث سمع معاك علطول Automatic من غير ما تعمل اي حاجة 
هو برنامج بيتثبت (Installed) على جهاز المستخدم وبيشتغل محليًا على الـ Operating System.
ال desktop لازم يبقي معايا ال Source وانا الي اعمله Setup يعني مثلا عملت Desktop system لصيدلية يبقي لازم اروحلها وافرضله ال app عنده او اعمله Setup طب طلب مني تعديل اروح انا اعدله واشيل النسخة القديمة واديله الجديدة وهكذا 
ومثلا عملت Desktop ل كذا user قلازم هروح لكل ال users الف عليهم كلهم اديهم ال app ولو طلع فيه bug هلف بردو علي كل الاجهزة عشان اصلح ال bug فكل جهاز 
ف الموضوع Limited و ك __Security wise هو حلو جدا__
## مميزاته

- أسرع أحيانًا لأنه Local
- يقدر يشتغل بدون Internet
- ك Security-wise أحيانًا أقوى لأنه مش exposed على الإنترنت
## يعني ايه Web App؟

هو تطبيق بيشتغل على Server  
والمستخدم بيتعامل معاه عن طريق Browser.
ال Web بقا انت يادوب بتطلب ال link بتعمله Request وتلاقية هو بقا لو زاد فيه Feature او تغير في design او اي حاجة حرفيا هتلاقة مسمعة معاك انت يادوب بت request ال link بتاع ال Website ده وبس 
فانت لما تعمل Web هو مش بيفضل علي جهازك هو مش بينزل اي حاجة علي جهازك ك Client انت بتستخدمه 
- بيحصله عمليه استضافة وانت ك Client محتاج عشان تستخدم ال Website ده محتاج فقط internet و Browser 
- ال internet عشان اتواصل مع ال WWW الشبكة بتاعتة 
- ال Browser عشان ده ال software الي هينزل عندي عشان افتح ال WEB 
لما انت تخلص ال Website بتاعك  ال Creation بتاعة يعني بتعمله عملية استضافة يعني ايه ؟ 
الي هي بنقول عليها Hosting ف هتعملها فين ؟ في Web Server 
يعني ايه Web Server يعني بقدم خدمة ل Client وهي ال Web الكلمة الي قبل ال Server 
طب اي جهاز ينفع يبقي Web Server ؟ اه عادي مدام نزل فيه ال Software الي هيفهمه ازاي هيخدم علي الطلبات دي 
ايه طيب ال Software الي بينزل علي الجهاز يخليه Web Server 
هما IIS  ل Windows و ال Apache ل linux 
فجهازك اه يقدر يبقي Server بس هيبقي تعبان 😂 لان ال Server لازم طول الوقت يبقي شغال مش بيطقي هيبقي عامل شبة العربية اللاده كدا 
ال Server لازم عشان يشتغل ويبقي كويس ويقدملك Customer Experience كويسة و performance كويسة يبقي ال Resources بتاعتة امكانيتها عاليه و مهيأله ال environment بطريقة كويسة ومنزل عليه OS Server 
ف الدنيا هتبقي كويسة واسرع 
فانا بقا لما اخلص ال Website الي هعمله Creation الافضل اني بقا اشتري hosting وارفع عليه ال Web ده 
# عني ايه Hosting؟
لما تخلص الـ Web Application  
لازم تحطه على جهاز دايمًا شغال ومتصل بالإنترنت  
ده اسمه:  Web Server

ف برفع بقا عليها ال website بتاعي ف يديني Domain اديه للناس فخلاص كدا الناس كلها تقدر تستخدمة 
اكيد ال Server يقدر يستقبل اكثر من Website يترفعوا عليه وكل Web App بيبقي له Domain Name عشان يميز بينهم الي هو ال URL او ال Link 
يعني لازم كل website يبقالوا URL ولازم كمان يبقي unique اكيد 
لكن فيه فرق بين:

- Domain Name → google.com
- URL → [https://google.com/products](https://google.com/products)
  URL = Protocol + Domain + Path

طب انا ك Client عايز Request ال Url ده او اي Website استخدمه ف اعمل ده ازاي 
قالك انت ك Client لازم يبقي عندك Software عشان تقدر تستخدم او ت request علي اي Website 
ايه _ال browser_ فهو بيساعدك انك ت request علي ال website وال Web ي response عليك اكيد 
يبقي ال Client بي **Request** , وال Server بي **Response** 
وطبعا لو فيه اكثر من client هيبقي في اكثر من Request و انا ك Server هحاول اني ارد عليهم 
طب دلوقتي لو عايز اعمل تعديل علي ال website او اصلح bug حصل هعمل ده فين اكيد هعمله في ال Server  مش عند ك Client ولا اي Client اصلا وده بيحصل علي نفس ال URL وبس بقولو شيل القديم وحط الجديد 

![[Pasted image 20260302231233.png]]

Client → Request  
Server → Process  
Server → Response  
Browser → Render
# لو عايز تعدل على Website
بتعدل:  على الكود , تعمل Build ,تعمل Deploy  , ترفع النسخة الجديدة على السيرفر
والناس تشوف التحديث فورًا.

 ## مميزات ال Web 
1. أي Update يحصل → كل الناس تشوفه فورًا
2. مفيش Installation
3. سهل التوزيع (Unlimited Users)
4. سهل تصليح Bugs (بتصلح مرة واحدة على السيرفر)

![[ChatGPT Image Mar 2, 2026, 11_25_11 PM.png]]



__________

عشان بقا develop Web App في طريقتين 
- اول حاجة انك بتعمل Full Website بالباك والفرونت يعني اكنك شغال Full Stack 
  ال Back الي هو كود ال C# والفرونت الي هو ال HTML , CSS , JS 
  مين بقا ال Technology او ال Architecture ال __MVC__ في ال C# فانت بتكتب كود الباك والفرونت في بروجيكت واحد بس هنا في ال Module ده انت هتعمل Website app فقط مش هتقدر تعمل اي حاجة اخري ف النوع ده 
- ال module الاخر هو انك تعمل الباك بس بس مش بحد بفرونت يعني ايه يعني تقدر الباك الي انت عامله ده تربطة ب Client side نوعة __Web or Mobile App Or Desktop__ او اي حاجة اخري حرفيا زي مانت عايز 
  يبقي الباك ايند واحد وتعددت بقا الواجهات او ال Client Side 
  يبقي انت لما تكون مش عايز تحد نفسك بفرونت معين او Client side معين يبقي تشتغل API 
  وهتعمل ال Backend Once هي مرة واحدة فقط ونفس الباك بقا ده تقدر تستخدمة مع اكثر من Client side 
![[Pasted image 20260302233659.png]]

في بقا جزء تطور ال Web pages ده من الدقيقة 22 لغاية الدقيقة 31 
___________

طب انا عايز اعمل Web app ف ميكروسوفت قالتلك انا عملالك يعم Framework دي اسمها __ASP.NET CORE__ 
وهي Open Source يعني ايه يعني Microsoft رافعة الكود او ال Source بتاعها علي Git hub وميكروسوفت اصلا اشترتة 
وبردو بنقول علي ال Framework دي انها __Cross - platform__ يعني تنزل علي اي OS 
طب ليه اسمه Web Framework عشان بتستخدمة ب build بيه حاجتين يا اما Web app يا اما Web Services 
ال Web app بعمل Full Stack يعني باك وفرونت زي ال MVC 
طب ال Web Service يعني ال API الي هو باك بس 
طب ال ASP ده طلع كدا يعني لا اكيد هعوز استخدم ال Features الي ف ال .NET Framework زي ال Collections ال Delegates ال Runtime بتاع .net اصلا 
طب قالتلك Microsoft انت BY Default هيبقي عندك ال .Net Framework فده ماقدرش استغني عنه ده فيه ال Core Funs اصلا 
بس بدل بقا مانخلي ال .net يعمل كل حلجة ونحط فيه بردو ال Features بتاعت ال WEB 
فاحنا فوق ال .net هنبني فوقية Framework اخر عليه اكن دور اول وتاني والتاني ده هو ال Web 
و Over بقا ال ASP اقدر build حاجتين يا Services or APP وقولنا ال app هو باك وفرونت وال Service هي باك بس ها 

![[Pasted image 20260302235329.png]]
ف ب ال App اقدر اعمله عن طريق ال Template MVC Or Razor Page 
ال Service عن طريق ال API OR SIGNAL R 
- ال Signal R هي Real time يخلي ال app بتاعك Real time يظهرك الحاجة من غير ماتعمل اي refresh 
__________
ميكروسوفت بقا قالتلك عايزين نخلي الناس ال Developers انهم يتشتغلوا علي Layers عشان الكود يبقي منظم و Clean Code وكدا 
- ال Design Pattern لازم يشتغل علي OOP 
كان في مشكلة موجودة واحنا حلنها ايه هي المشكلة 
اكتشفنا اننا اما نكتب الكود كله في layer واحدة زي ال program .CS كدا الكود كله بيبقي معتمد علي بعض فولو في شوية كود عدلت فيه  الكود الي بعديه هيبوظ عشان معتمد عليه 
ف الحل اننا نقسمها Layers زي ال MVC متقسمة ثلاث Layer فلو في Layer فيها مشكلة الباقي مالهوش دعوة بيها هصلح المشكلة في ال Layer دي بس 
يبقي هنشتغل علي ASP .NET Core using MVC 
في طريقة ال Razor Pages دي مافهاش Layer بس هي طبعا مش كويسة ف انك تستخدمها 

## المشكلة كانت إيه؟

لما الكود كله يبقى في Layer واحدة:

- كل جزء بيعتمد على الجزء اللي قبله
- High Coupling (اعتمادية عالية بين الأجزاء)
    
- لو عدلت في حاجة صغيرة → ممكن تكسر حاجات كتير
- صعب تعمل Testing
- صعب تكبر المشروع (Scalability ضعيفة)
- الكود يبقى Spaghetti Code 🍝
يعني لو غيرت Logic معين  
ممكن الـ UI يبوظ  
وممكن الـ Database Calls تتأثر  
والموضوع يبقى دومينو Effect

# لحل كان إيه؟

ف Microsoft (والمجتمع البرمجي عمومًا) قالوا:  لازم نفصل المسؤوليات وده اسمه:
## Separation of Concerns

يعني كل جزء من التطبيق يبقى مسؤول عن حاجة واحدة بس.
ومن هنا ظهر تطبيق عملي قوي للفكرة دي في Web Applications وهو:  MVC Pattern
مع زيادة تعقيد التطبيقات، ظهر احتياج لتنظيم الكود باستخدام Layers و Design Patterns.  
كتابة الكود كله في Layer واحدة يسبب High Coupling ويجعل أي تعديل بسيط يؤثر على باقي أجزاء النظام.  
لذلك تم اعتماد أنماط تصميم مثل MVC في ASP.NET Core، والتي تعتمد على تقسيم التطبيق إلى Model و View و Controller لتحقيق Separation of Concerns وتحسين قابلية الصيانة والاختبار والتوسع.


احنا هنا شغالين Active Page يعني ايه ب Read / Write من ال DB 
ASP => Active Server Page 
ف Active page يعني ال website فيه Db 
انت دلوقتي فيه Method كتير هتبقي هتحصل علي اي Class عندك بيمثل Table في ال Db زي مثلا عايز Get all Student او اني Delete او update وهكذا ف هيبقي عندي حرفيا لكل Business Logic هيبقي محتاج Fun 
فانا دلوقتي عندي Table in Db عايز اعمل عليه ال operations الي ف الصورة دي بقا 

![[Pasted image 20260303003013.png]]

فدول اسمهم Business logic or Layer وهيبقوا في ال Model 
فانا بعرف في المثال الي عندي Class بيبقي فيه ال Attribute or Properties بتاعت ال Student و Class اخر فيه ال BL بيبقي فيه ال method الي هعملها علي Class Student ده 
طب دلوقتي هنقع في مشكلة

![[Pasted image 20260303003324.png]]

اني عندي دلوقتي صفحة HTML عايزة تعرض ال all Student هل اولا هي هتعرف تكلم ال Model وهي C# اصلا اكيد لا  وبردو مش هتقدر ت Detect انت عايز انهو method اصلا طب ايه الحل 
ف يجي بقا هنا دور مين بقا ال Controller 
ف نخلي ال Request يتوجه اولا لل Controller ويشوف ال View طالبة ايه ف هنا عايزة تعرض كل الطلاب ف يروح لل Model يقولها هاتيلي من عندك ال Fun الي بتعمل `GetAll`  ف تروح ال Action method دي تجيب الطلبة من ال Db وتبعتها لل Controller وهو ي handle ال data دي ويعملها render ويبعتها لل View عشان تعرضها 
يبقي ال Controller هو بي Get Request من ال View فهو بيعرف يفهمه ويشوف انسب حاجة عشان ال request ده يت handle ه call انهو Fun في ال Model ف ال Fun دي يتعملها Call ف تكلم ال Db وال Db تبعتلها List of Student ف ال Fun دي تروح باعته لل Controller يعم اهي ال List ف ال controller يروح واخد ال List يبعتها لل View  ف ال View تروح عرضاها وال end User بقا يشوف ال Data دي 
باختصار الي بيعمله ال Controller 
![[Pasted image 20260303004328.png]]
in between two salsh Call __Segment__ 
كل ما ال Segment تكثر ال Search Engine ينزلك تحت في ال Links ف الافضل يبقي ال URL صغير 
ف ال MVC كويس في الحتة ديه لانه بيعمل حاجة اسمها Routing Map يعني ايه ؟ 
ف ال mapping انك لو كتبت X ف هيتفح معاك page كذا او كتبت Y هيتفتح معاك صفحة كذا طب ال routing map ده الناس شغالة بيه اه 
Amazon , Facebook   كلهم شغالين بيه عادي 
ال URL مش هيبقي فيه Path ولا فيه extensions امال هيبقي فيه ايه هيبقي فيه mapping 
ف ال URL بتاع ال Website بتاعك هيبقي عبارة عن اسم Controller 
ال Controller بردو هيبقي Class في ال C# وال Class ده هيحتوي علي ايه طيب 
هيبقي فيه Methods or Actions ودي هتبقي تكملة ال Mapping 
ف زي كدا 
EMP / Index => Mapping => EMP == Class or Name for Controller , Index == Name Method in Controller 
يبقي ال URL في ال MVC عبارة عن اسم ال Controller و method في ال Controller 
ولو كتب اي اسم غلط هيقولك Page not found مش عارف اروح فين انا يعم 

![[Pasted image 20260303070410.png]]

من مميزات ال MVC كمان انها عندها Razor Engen 
ان ال View عشان تقدر انها ت Display List الي انت جايبها اصلا C# فقالك انت تقدر يعم تكتب في ال View C# & HTML 
بس طبعا قبل ما ارجع لل Client كل الكلام ده بيتعمله Render يعني بيتحول ل HTML 
طب كتابة ال C# صعبة في ال View فلا يعم الدنيا سهله ماتقلقش زي ما تشوف ولكن كتابة ال C# مع ال HTML بتبقي عند ال Server بس عشان مثلا عايز الف علي List اعرضها او عايز Check علي حاجة معينة 
___________
\
ازاي تحمل ال Package او ال feature بتاعت ال ASP .NET من ال VS Installer وهدوس Modify وتحمل ده 

![[Pasted image 20260303071222.png]]

____________
احنا قولنا اننا في Web app بنعتمد علي two Framework حتي لما نيجي اهو نفتح ال Dependencies هنلاقي 

![[Pasted image 20260303072033.png]]
 ال .NET & ASP 
 - ال __File Dependencies__ ده هتلاقي فيه كل ال packages او ال Libraries او DLL او ال Frameworks الي انت محتاجها عشان ال Applications بتاعك ي Run 
 
 - ال Folder بتاع ال View هيبقي فيه Files بيكتب فيها HTML & C#  حتي هتلاقي ال Extension بتاعها _CSHTML_ ال CS تعبر عن C# يعني 
  - طب Folder Properties ده عبارة عن ايه هنلاقي جواه File __launchSettings.json__ طب ده ايه يعني هو عرفنا انه كدا اكيد بيكتب فيه JSON طب فيه ايه ؟ ف ال Core ميكروسوفت قالك كل ال setting هنعملها في JSON File طب قبل ال Core كانت في XML كانت بقا طب ايه ال Launch Setting ده بيبقي فيه ايه اولا الملف ده 
  - لا يتم استخدامه في Production
-   لا يتم رفعه مع Hosting الحقيقي

    دلوقتي انا عايز run app بتاعي ف عايز يبقي فيه حاجة Local Simulation نفس ال life Cycle لما اجي اعمله Host ف عايز يبقي في حاجة في وضع ال Developer وانا ك Developer ببقي عايز اعمل Develop بس ماشلش هم دلوقتي ال Hosting مش هفضل كل ما اعمل View اعملها Host 
  - ف ميكروسوفت قالتلك هعملك host كدا وكدا يعني ايه لما تيجي تعمل Run هنعملك Hosting بس ده مش حقيقي وخليك فاكر انك بعد ما تخلص لازم ترفعة علي _real Host ها_ 
# يعني ايه Virtual Hosting؟
لما تعمل Run:
التطبيق بيشتغل على جهازك  
لكن كأنه مستضاف على Web Server.
ده اسمه:  Local Hosting  أو Development Hosting

  - وال Host ده اسمه Virtual Hosting وانت بتنزل يعم ال VS هنزلك IIS Express ده بينزل مع ال ASP ف انت لما ت Run هيعمل ال Virtual Hosting علي ال Software ال هو IIS Express وهيديك كمان URL هو مظبط ال Setting بتاعة والنوع ده طبعا بيبقي شغال وانت شغال علي OS Win 
  بيبقي معاك ال Runtime عشان تشغل فيه ال web علطول فمع ال runtime بيبقي معاك حاجة اسمها proxy Server بس هو مش Sever هو حاجة شبة بيمشي الدنيا يعني فانا بقدر بقا Run من خلال ال Proxy ده وانا في وضع ال developer طب اسمه ايه ال proxy Server ده اسمه __Kestrel__ 
### Kestrel
ده:
- Web Server حقيقي
- Cross-platform
- ب Built-in في ASP.NET Core
  هو اللي بيشغل التطبيق فعلًا
### IIS Express
- ده Lightweight version من IIS
- بيستخدم في Development فقط
- بيشتغل كـ Reverse Proxy قدام Kestrel
- IIS Express = Reverse Proxy
- Kestrel = Web Server
- Runtime = بيشغل التطبيق (CLR)

![[Pasted image 20260303075204.png]]
فانا دلوقتي ك Developer في Win عندي الرفاهية اني اشتغل او run باستخدام ال Kestrel Or IIS 
بس هو بيدي لده URL والاخر بردو URL مختلف وخلي بالك ال URLS دي هي Fake URL 
بس بيدي بقا لكل واحد Port Number يعني مثلا لو port ب 10 يبقي لل IIS لو 20 يبقي لل Kestrel 
ف ال virtual hosting بقا الي قاعدين نحطي فيه ده ميكروسوفت بتظبط ال Setting بتاعتة في ال File بتاع ال __launch Setting__ عشان تطلق او تشغله 
ده ال Proxy Server الي بيبقي مع ال runtime الي هو ال Kestrel 

![[Pasted image 20260303075810.png]]

طب لو عايز بتاع ال IIS اهو يعم 
![[Pasted image 20260303080028.png]]

ده لما Run علي ال IIS اهو ده بتعبر عن ال Server بتاعي 
![[Pasted image 20260303080122.png]]

![[Pasted image 20260303081309.png]]


- طب هل انا الملف ده بعدل فيه باي حاجة حاليا لا مافيش حاجة وال port number اوعي تغيرها ها 
ومن هنا انا الي بحدد انا عايز run بانهو واحد 
![[Pasted image 20260303080354.png]]
لما نعمل publish قولنا ان ال File ده مش بيتعمله Hosting معانا بيبقي مالهوش اي لازمة ها

وال Runtime او ال Sever الي بي listen هيبقي هو ال terminal الي بتتفتحلك من تحت ف ده تعتبر ال Server فلما اقفلها اكيد لو فاتح page وعملت اي request هلاقي not Found ويبجلك حاجة شبة كدا لان بقا مافيش Sever اصلا ف ال Terminal بتتفتحلك لل kestrel فقط ها لما يبقي HTTP مثلا 

![[Pasted image 20260303080807.png]]

لكن لو ه RUN With IIS هيظهرك ال Icon الي حطينا صورتها فوق بتاعت ال IIS بدل ال Terminal فهي ال Icon دي تعبر عن ال Server بردو ولانها tool نازله عندك 

ال __WWWROOT__ ده ايه بقا  هو الـ Root Folder بتاع Static Files 
ال Web الي مدهالي ميكروسوفت شغالة Bootstrap فلما انا اكتب في ال URL اسم ال Controller ثم Action بعدا انا هنا مش بطلب او بعمل Request واحد لا انا بعمل اي request Client side ازاي يعني فهمني اكثر حاضر ينجم 
يعني كدا هو اولا وهو بي load الصفحة هيبعت ي load ال  Bootstrap 
اهو حتي لما افتح ال network بيبان عدد ال Request لما افتح page معينة مثلا 

![[Pasted image 20260304071949.png]]

ولما يبقي في صورة في ال page دي لازم اطلب بردو Request باسمها وال Extension صح ولا ايه  
وال Request بيبقي ظاهر ال URL بتاعة كامل مقدرش اعملك عليه Routing لانه Client Side هو بيعمل لكود ال C# فقط Routing mapping ف ال Client side لازم يبقي كاتبلي كل حاجة بال Extension 
ف الصورة لازم اكتبلك اسمها وال Extension , ال  Bootstrap لازم ابقي كاتب ال URL بتاعها وهكذا 
ف لازم الحاجات بتاعت ال Client side تكتبلي فيها ال Path كامل بال Extension زي ملفات ال JS وال CSS واي Videos or Audeos or Photos طب هو بقا هيميز الحاجات ال Static الي زي دي بانه ال Server هيدور عليها في مكان واحد وهو ال __WWWROOT__ 
ف اي حاجة بقا Static لازم تبقي حاططها علي ال __WWWROOT__ عشان يقدر ي Browse عليها ف الاسم اصلا محجوز وهتلاقية عاملك عليه علامة الكرة الارضية وهو اول ما يشوف حاجات Static كدا او Extension g صورة او فيديو او صوت علطول هيروح يدور في ال __WWWROOT__ فاي  CSSو JS و  Images و Videosو Fontsو   Bootstrap
> Web Root → wwwroot 
في ASP.NET Core فيه نوعين من الملفات:

| نوع           | بيتخدم إزاي                  |
| ------------- | ---------------------------- |
| Dynamic (MVC) | يمر على Routing + Controller |
| Static Files  | يتخدم مباشرة من wwwroot      |
عدد الـ Requests بيزيد لأن:  كل Static File = Request مستقل

`app.UseStaticFiles();`

دي Middleware مسؤولة عن:  خدمة الملفات من wwwroot
من غيرها الصور مش هتفتح 👀
ال __ِapp Setting__  ده بقا بتكتب فيه Setting ولكن علي مستوي ال app كله بقا بتاع ال Web  
زي ايه الي ممكن يكتب 
في بعض المعلومات بنبقي مش عايزين نغيرها في الكود ليه عشان هي بتتغير كتير اولا وانا مش عايز كل تغير فيها ف تعملي build لل app والملف ده مش بيتحول ل DLL ها ده ملف JSON 
ف لما اغير فيه ال C# هتحس بالتغير علطول 
كل ال Files ألي ف ال Web app MVC كلهم بيتحولوا ل DLL ماعدا بس هتلاقي حاجة . EXE دي بس لل proxy Server وهتلاقي ال Terminal بيفتحلك لما ت Click عليها 
وبيقرأ في الملف ده بتاع ال app Setting ال last update 
اهم حاجة بقا هتتحط في ال app Setting هي ايه ؟ وهي ال Connection String وهي الي بتربط مع ال DB 

ال Program.CS ده بقا ال Main Function فهي طبعا ال entry point بتاعت ال app Web طب بيتحط فيها ايه 
بيبقي فيها ال behavior بتاع ال app ايه وهو بيعمل Build Web App و بيعملك له Run عشان ت Start app بتاعك ال Design pattern ده هو الي مسئول عن Build ال app بتاعك 

![[Pasted image 20260304205127.png]]

يعني جمعلي يعم كل حلجة تقدر ت Build ال Web وبعد مايجمع كل ال Setting الي انا عاملها عشان ابني ال Web بتاعي هيرجعلي object من ال Design Pattern اكيد الي انا عامله ف ايه الي هيحصل بعدها 
تعالي بقا نشوف ال Controller بيكتب فيه ايه اصلا 
هو اما انت بتكتب ال URL اصلا في ال Browser فوق بتكتب ايه ؟ بتكتب مثلا EMP / Add ف ال EMP دي اسم ال Controller وال Add دي Action او Method في ال Controller 
قالك بقا ان ال Controller بتاعك الي هتعمله لازم يكون بيدأ باي اسم لكن + Controller لازم ها يعني هخليه كدا `HomeController` يبقي Home+ Controller ها 
ازاي بقا ال Class الي هو عبارة عن ال Controller مهو Class اصلا في الاخر `HomeController` ازاي بقا ده بي Catch Request و handle Response ويبعتهولك 
قالك مش اي Class طبعا يعمل كدا هو الي فهم ال Compiler او فهمه اصلا انه يعمل كدا انه ورث من Class _Controller_ 
![[Pasted image 20260309071249.png]]
وال Class Controller ده بردو هو بيورث من Controller Base 
![[Pasted image 20260309071341.png]]

ايه بقا الحاجات الي انا وارثها من Controller Base ببقي محتاجها وبستخدمها 
من اهما حاجة اسمها `HttpContext` 
لما ال Client يبعت Request لل Server وهو يرد عليه ف ال object بتاع ال Client الي بيبقي فيه ال Request وايضا ال object الي هيكتب فيه ال Server عشان يرد عليه ال 2 دول بيبقوا في كبسوله واحدة الي هي ال `HttpContext` يعني بيبقي فيها ال Request , Response

![[Pasted image 20260309071817.png]]
حتي هو ده ال Request وال Response 
يبقي انا كدا في ال Controller بتاعي الاساسي الي بشتغل عليه وارث ال Request & Response وفيها property لل User عشان اعرف مين الي دخل او عمل Login او مين الي طلب ال request اصلا 
ال Method بقا الي في ال Controller لازم تبقي عامله ازاي 
لازم عشان ت Call من ال URL لازم يبقي عليها ثلاثة Constrain ايه هما بقا تعالي نشوف 
1. Method Public 
2. Cannot be Static 
لانه بيبقي عايز object من ال Controller عشان يندها ف انت كدا هتصعب الدنيا هيبقي ب اسم ال Class عشان اقدر انده علي ال method 
ولو خليتها Static مش هتتنده 
3. Cannot be Overload 
هي تنفع في case واحدة فقط هنعرفها بعدين 
تعالي ن implement Method 
![[Pasted image 20260309073724.png]]
عشان اقدر انده ده في ال URL انده ازاي ؟ Home/ShowMsg وهنا انا مش بعرضها في View هتبقي صفحة بيضا كدا فيها ال String ,بس واهو حرفيا 

![[Pasted image 20260309074218.png]]

ف احنا بقا عايزين نرجع Views يعم String ايه انا عايز صفحات فيها HTML & CSS والكلام الحلو ده نعمل كدا ازاي طيب 
ال Method الي في ال Controller او ال Action بترجع Datatypes ايه بقا او ال Return ايه
وميكروسوفت عملت لكل type Class 
- String -> Class Content Result
- Views --> View Result 

- JSON File --> JSON Result
- File  --> File Result
- not found status 404 --> Not Found Result
 - Un Authorize  --> Un Authorize Result 
#EX 
![[Pasted image 20260309075638.png]]

فلازم اعرف Ref وبعدين املي ال Data الي عايز اعملها Return ثم return Object 
فلازم اي حاجة هتعملها او logic تزود عليهم Declare & Initial و Return 
,وفي حالة عايز Return View هعمل كدا 

![[Pasted image 20260309080045.png]]

هعمل ref ثم اديها اسم ال view الي عايز اعمله Return ثم return ال object 
فهنا بقا لو انت في ال Action الواحد عايز ترجع حاجات مختلفة يعني مثلا ال method بتاعك هو بي Return View وانت عايز مع ال View ترجع JSON File اصلا طب ايه الحل ؟ 
المشكلة 👇
لو كتبت Action زي كده:  `public ViewResult Index()`
إنت قفلت الباب على نفسك  
مش هتقدر ترجع غير View فقط.
لكن الواقع إن الـ Action أحيانًا لازم يرجع حاجات مختلفة حسب الحالة.
#EX 
`if(product == null)`  
    `return NotFound();`  
  
`return View(product);`

هنا عندك نوعين مختلفين:

- `NotFoundResult`
- `ViewResult`
    فا (compiler) هيعترض.
ف Microsoft قالت:  خلينا نعمل **Interface** يمثل أي Response ممكن يرجع من Action.
# `IActionResult`
# الهيكل الحقيقي `IActionResult` عبارة عن:
`public interface IActionResult`  
`{`  
    `Task ExecuteResultAsync(ActionContext context);`  
`}`
يعني أي Result لازم يعرف:
كيف ينفذ نفسه ويرجع Response للـ HTTP.
ف ال interface بقا ده كل ال Types الي اتكلمنا عنهم  بيعملوله implement ف اقدر من خلاله ارجع اي type انا عايزة لما اخليه هو ال return Type بتاعتي في ال method 
فتكتب:  `public IActionResult Index()`
وبكده تقدر ترجع أي حاجة:
`public IActionResult Details(int id)`  
`{`  
    `var product = db.Products.Find(id);`  
  
    `if(product == null)`  
        `return NotFound();`  
  
    `return View(product);`  
`}`

# الفائدة الحقيقية `IActionResult` حقق 3 حاجات مهمة:

### Polymorphism
تقدر ترجع أنواع مختلفة.

### Flexibility
الـ Action ممكن يرجع أي Response.

### 3️ Clean Architecture
الـ Controller مش مربوط بنوع Response واحد.
# نقطة أعمق شوية (Microsoft Architecture)
في الحقيقة: Controller
فيه Methods جاهزة زي:

- `View()`
- `Json()`
- `Redirect()`
- `NotFound()`

كل Method بيرجع Object يطبق: `IActionResult`
مثلاً:  return View(); فترجع فعليًا: `ViewResult`
ف ال method دي تقدر انها تاخد object كمان مع الصفحة ترجعة او اي حاجة وطبعا ال return بتاعك هو I Action Result عادي 
`return View ("اسم ال View ")`
وايضا اقدر اكتب كدا Return Content (" String ")
وايضا ممكن Return JSON File وايضا Not found وكلهم بياخدو Object ليهم كذا Overload 
ف ميكروسوفت عملتهم ليه عشان تسهل بقا الكتابة بتاعت ال ال Declare & initiate & Return ف ابقي بسطر كود واحد برجع ال object عطول وفيه ال data مهمة اوي النقطة دي يعني هي جمعتهم في يعتبر fun مجمعة الكود ده بدل ما اكتب كل ده في ثلاث سطور بقا سطر واحد




`public IActionResult Index()`
دي اسمها: **Action Method**
يعني وظيفة بتنَفذ لما المستخدم يطلب URL معين.
مثلاً لو المستخدم كتب:    /Home/Index
السيرفر هيعمل:
Controller = Home  
Action = Index
السطر ده  : return View();   معناه:  => روح افتح View اسمها **Index**
المكان اللي هيدور فيه:   Views/Home/Index.cshtml
لو عندك Action كده:
`public IActionResult Details(int id)`  
`{`  
    `return View();`  
`}`
لو كتبت في الـ URL: 
`/Products/Details/5`
# أول طريقة: Route Parameter (من الـ URL Path)

دي الطريقة الأشهر.
مثال Controller:

`public IActionResult Details(int id)`  
`{`  
    `return Content($"Product Id = {id}");`  
`}`
لو المستخدم كتب:  `/Products/Details/5`
اللي يحصل:

Controller = Products  
Action = Details  
id = 5
الـ Framework يعمل **Model Binding** ويضع القيمة في `id`. 
# ثاني طريقة: Query String 
لو الـ URL كده:  `/Products/Details?id=5`
الجزء ده: `?id=5`
اسمه **Query String**.
والـ Action نفسها ممكن تفضل زي ما هي:

`public IActionResult Details(int id)`  
`{`  
    `return Content($"Product Id = {id}");`  
`}`
الـ Framework هياخد القيمة من Query String ويحطها في `id`.
لو كتبت: `/Products/Search?name=phone&price=500`
ممكن تعمل Action كده:
`public IActionResult Search(string name, int price)`  
`{`  
    `return Content($"Name = {name}, Price = {price}");`  
`}`
الـ MVC يعمل:
name = phone  
price = 500
# تمرير القيم من View
لو عندك View وفيها Link:
`<a href="/Products/Details/10">Product</a>` 
ده هنا بيعبت Id = 5

In an MVC app, the view only displays information. The controller handles and responds to user input and interaction. For example, the controller handles URL segments and query-string values, and passes these values to the model. The model might use these values to query the database. For example:

- `https://localhost:5001/Home/Privacy`: specifies the `Home` controller and the `Privacy` action.
- `https://localhost:5001/Movies/Edit/5`: is a request to edit the movie with ID=5 using the `Movies` controller and the `Edit` action, which are detailed later in the tutorial.
UI logic belongs in the view. Input logic belongs in the controller. Business logic belongs in the model. 
ال Http get بتكون هي ال Default action لو ماكتبتش اي حاجة فوق ال Action or method 

MVC invokes controller classes, and the action methods within them, depending on the incoming URL. The default [URL routing logic](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/routing?view=aspnetcore-10.0) used by MVC, uses a format like this to determine what code to 
في نمط **MVC**، يقوم الإطار باستدعاء **controller classes** والـ **action methods** الموجودة بداخلها بناءً على الـ **incoming URL** الذي يرسله المستخدم.
invoke:
`/[Controller]/[ActionName]/[Parameters]`
The routing format is set in the `Program.cs` file.
يتم تحديد هذا التنسيق في ملف **Program.cs** كما في الكود التالي:
C#

```
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
```
عند فتح التطبيق في المتصفح دون تحديد أي أجزاء إضافية في الـ URL، فإن النظام يستخدم القيم الافتراضية المحددة في الـ pattern أعلاه، حيث يتم استدعاء **Home controller** وتنفيذ **Index action method**.
الجزء الأول من الـ URL يحدد أي **controller class** سيتم تشغيله.  
#EX 
`localhost:5001/HelloWorld`
- سيؤدي إلى استدعاء **HelloWorldController**.
- الجزء الثاني من الـ URL يحدد **action method** التي سيتم تنفيذها داخل ذلك الـ controller.  
    #EX 
    `localhost:5001/HelloWorld/Index`
    سيؤدي إلى تشغيل **Index method** داخل **HelloWorldController**.
لاحظ أنه حتى لو قمت بزيارة:

localhost:5001/HelloWorld

فسيتم استدعاء **Index method** تلقائيًا، لأنها تعتبر **default action** في حال لم يتم تحديد اسم method صراحةً في الـ URL. يعني اولا هيتم استدعاء ال Action Index أول ما Run app ثم بقا اما اطلب انا بأيدي URL اخر زي الي مكتوب هيتم استدعاءه 
the default method that will be called on a controller if a method name isn't explicitly specified.
- The third part of the URL segment ( `id`) is for route data. Route data is explained later in the tutorial.
أما الجزء الثالث من الـ URL (المسمى **id**) فيستخدم لتمرير **route data** إلى التطبيق. وسيتم شرح مفهوم **route data** لاحقًا. 
خليت بقا ال Method تـبقي كدا 
C#

```
// GET: /HelloWorld/Welcome/ 
// Requires using System.Text.Encodings.Web;
public string Welcome(string name, int numTimes = 1)
{
    return HtmlEncoder.Default.Encode($"Hello {name}, NumTimes is: {numTimes}");
}
```

بتاخد parameters وهباصي ال parameters دي في ال URL في ال Query string كدا 
Modify the code to pass some parameter information from the URL to the controller. For example, `/HelloWorld/Welcome?name=Rick&numtimes=4`.
Change the `Welcome` method to include two parameters as shown in the following code.
فهلاقي طبعا لما اعمل Run واجيب ال URL ده هيجبلي كدا اكيد 

![[Pasted image 20260314173344.png]]
يستخدم `HtmlEncoder.Default.Encode` لحماية التطبيق من المدخلات الضارة **malicious input** مثل هجمات **JavaScript injection**. 
ده لحماية الموقع من: XSS Attack
يبقي الي لاحظتة ايه أن النظام يقوم تلقائيًا بأخذ القيم من **Query String** وربطها بالـ parameters الموجودة في **action method**.  
هذه العملية تتم بواسطة نظام يسمى **Model Binding** في MVC.
- ال **Model Binding**  يعني يأخذ القيم من الـ URL ويحطها في الـ parameters تلقائيًا.
#  الـ Default Routing

في **Program.cs** عندك السطر ده: `pattern: "{controller=Home}/{action=Index}/{id?}"`
ده معناه: لو المستخدم كتب بس:  https://localhost:5001
فالنظام يفترض تلقائيًا:
Controller = Home  
Action = Index
يعني يروح ينفذ:  `HomeController.Index()`
فهم اجزاء ال URL 
- The `?` (question mark) in the above URL is a separator, and the query string follows.
- The `&` character separates field-value pairs.

In the preceding URL:

- The third URL segment matched the route parameter `id`.
- The `Welcome` method contains a parameter `id` that matched the URL template in the `MapControllerRoute` method.
- The trailing `?` starts the [query string](https://wikipedia.org/wiki/Query_string).
In the preceding example:

- The third URL segment matched the route parameter `id` as defined in the routing template in the `Program.cs` file.
- The `Welcome` method contains a parameter `id` that matched the URL template in the `MapControllerRoute` method.
- The trailing `?` (in `id?`) indicates the `id` parameter is optional.


__________
لما انت بتطلب ال URL في ال browser هو بيروح يدور علي ال View الي انت طلبتها في مكانين هما ايه ؟ 
بيدور علي Folder View علي Folder باسم ال Controller ويشوف فيه بقا هل فيه files بنفس اسم ال view الي انت طلبتها في ال URL طب لو مالقاش هنا هيروح يدور في folder `Shared` الي جوا ال Views بردو 
ولما ميلاقيش ال view هتلاقيه بيجبلي ال error ده 

![[Pasted image 20260315070110.png]]

هو ينفع ال 2 Actions يرجوا نفس ال View اه عادي 
لان انت في المرة الواحدة بتبعت request واحد 
في ال Query string عادي اني ابعت capital or small for name any parameters 

____________
## View 
اقدر اني اكتب في ال view C sharp ده ازاي طيب عن طريق حاجة اسمها _Razor Engine_ 
- Have a `.cshtml` file extension. 
هو عامة انت لما تيجي تكتب اي لغة في اي View لازم اصلا تحط ال Tag الي تعرف انت بتكتب لغة ايه اصلا 
ف tag بقا بتاعت ال C sharp هي @ here write code @
Tow ways for write code 
- Block of code 
يعني هكتبة من الاول للاخر C# وده مش هيروح اصلا لل Client هيتنقذ فقط Server Side 
اكتب ال Block of Code ده ازاي طيب بالطريقة دي 
![[Pasted image 20260315142306.png]]
اي حاجة بقا بداخل ال قوسين تكون Valid C sharp 
و خلي بالك اكنك بتتعامل مع كود بجد يعني لو كتبت حاجة غلط ك Syntax هيقولك Compile Error 
- In Line Statement 
ال Scope for C sharp one line و بيتشال ويتحط القيمة بتاعتة 
يعني ايه ؟ 
![[Pasted image 20260315143039.png]]
كدا في ال page مش هيطبعلي ال X لا هو هيطبع ال Value بتاعت ال X  الي هي 10 
فهو بيشيل ال X وهيحط ال 10 بسبب ال @ الي انا حطيتها 
- Condition Statement 
تتعمل ازاي ؟ مهم بردو ان حتي لو هكتب one line لازم احط القوسين بتوع ال If 

![[Pasted image 20260315143713.png]]

- looping Statement 

![[Pasted image 20260315144048.png]]

Select the menu links **MvcMovie**, **Home**, and **Privacy**. Each page shows the same menu layout. The menu layout is implemented in the `Views/Shared/_Layout.cshtml` file.
يعني بيقولي ان هلاقي كذا صفحة فيها نفس ال Header & footer زده بسبب الPage الي هنا `Views/Shared/_Layout.cshtml` 
فهي بقا ايه 
**Layout templates** 
- تحديد **HTML container layout** الخاص بالموقع بالكامل في مكان واحد.
- تطبيق هذا التصميم على عدة صفحات مختلفة داخل الموقع.
تعالي نروح الي @RenderBody() في هذه الصفحة 
`RenderBody` is a placeholder where all the view-specific pages you create show up, _wrapped_ in the layout page. For example, if you select the **Privacy** link, the _`Views/Home/Privacy.cshtml`_ view is rendered inside the `RenderBody` method.
الدالة **RenderBody** تعمل كـ **placeholder** (مكان مخصص) يتم فيه عرض محتوى الـ **view** الخاصة بكل صفحة داخل الـ **layout page**.
على سبيل المثال: عند الضغط على رابط **Privacy**، يتم عرض الـ view الموجودة في:
`Views/Home/Privacy.cshtml`
داخل المكان المحدد بواسطة `RenderBody`. 
يعني كود الصفحة هيتحط في المكان الي فيه  ال Render Body 

![[Pasted image 20260315232619.png]]
وهيبقي بقا تحتيها الكودين الي هما بقا ال Header & Footer 
<title>@ViewData["Title"] - Movie App</title>

هنا يتم استخدام قيمة **ViewData["Title"]**   لتحديد عنوان الصفحة داخل عنصر HTML `<title>`.
<a class="navbar-brand" asp-area="" asp-controller="HelloWorld" asp-action="Index">  
    Movie App  
</a>
`<a class="navbar-brand" asp-area="" asp-controller="HelloWorld" asp-action="Index">`
    `Movie App`
`</a>`
في هذا السطر يتم استخدام **Anchor Tag Helper** من MVC لإنشاء رابط.
- ال `asp-controller` يحدد الـ Controller
- ال  `asp-action` يحدد الـ Action method
التطبيق لا يستخدم مفهوم **Areas** في MVC. في tags HTML او Tags Helper 
التغيير تم مرة واحدة داخل **Layout template** وتم تطبيقه على كل صفحات الموقع. عشان غيرت في ال `Views/Shared/_Layout.cshtml`
ايه بقا ال Folder ده ![[Pasted image 20260315233342.png]]  هلاقي فيه الكود ده 
![[Pasted image 20260315233421.png]]
بيعمل ايه بقا ده 
The `Views/_ViewStart.cshtml` file brings in the `Views/Shared/_Layout.cshtml` file to each view. The `Layout` property can be used to set a different layout view, or set it to `null` so no layout file will be used.
هذا الملف يقوم بتحديد أن كل **View** داخل المشروع ستستخدم ملف: `Views/Shared/_Layout.cshtml`
كـ **layout template** افتراضي.
يمكن تغيير خاصية **Layout** لاستخدام Layout مختلف، أو ضبطها إلى:

Layout = null
إذا كنت لا تريد استخدام أي Layout. يعني اقدر اني اعمل اكثر من Layout و استخدم بقا الي انا عايزو في اي صفحة لو مش عايز استخدم منهم حاجة بكتب انها ب null 
دي معناها اني ViewData["Title"] = "Movie List"; 
هيبقي قيمة ال Title in header HTML هيبقي  `"Movie List"`. 
![[Pasted image 20260315234146.png]]
اخد اولا الب هنا في الصفحة 
![[Pasted image 20260315234213.png]]
وبعدها حط الي في الي Layout 
![[Pasted image 20260315234245.png]]
# Layout Template  MVC قدم فكرة اسمها:
**Layout Page** وهي صفحة واحدة فيها الشكل العام للموقع.
- Navbar  
- Header  
- Footer  
- Scripts
تجعل **Layout templates** من السهل إجراء تغييرات تنعكس تلقائيًا على جميع صفحات التطبيق. 
Passing Data from the Controller to the View
Controller actions are invoked in response to an incoming URL request
يتم استدعاء **controller actions** استجابةً لطلب URL قادم من المتصفح.
تعتبر **controller class** المكان الذي يتم فيه كتابة الكود المسؤول عن معالجة طلبات المتصفح.
يقوم الـ **controller** بالآتي:
1. جلب البيانات من **data source**.
2. تحديد نوع **response** الذي سيتم إرساله إلى المتصفح.
يمكن استخدام **view templates** من داخل الـ controller لتوليد **HTML response** يتم إرساله إلى المتصفح.
The controller retrieves data from a data source and decides what type of response to send back to the browser. View templates can be used from a controller to generate and format an HTML response to the browser.
Controllers are responsible for providing the data required in order for a view template to render a response.
الـ **Controllers** مسؤولة عن توفير البيانات التي تحتاجها **View templates** لعرض الاستجابة.
View templates should **not**:

- Do business logic تنفيذ 
- Interact with a database directly. التعامل مباشرة مع
يجب أن تعمل الـ **View** فقط على البيانات التي يتم تمريرها لها من الـ **Controller**.
هذا المفهوم يسمى: **Separation of Concerns**
helps keep the code
- Clean.
- Testable.
- Maintainable.
بدلاً من قيام الـ Controller بإرجاع **string response**، سنقوم بتعديله ليستخدم **view template**.
الـ **view template** ستقوم بتوليد **dynamic response**.
ولهذا يجب تمرير البيانات من **controller** إلى **view**.
يتم ذلك باستخدام **ViewData dictionary**.
The `ViewData` dictionary is a dynamic object, which means any type can be used. The `ViewData` object has no defined properties until something is added. The [MVC model binding system](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/model-binding?view=aspnetcore-10.0) automatically maps the named parameters `name` and `numTimes` from the query string to parameters in the method. The complete `HelloWorldController`:

![[Pasted image 20260316062348.png]]

بيبقي ليها اهو Key and Value 
كائن **ViewData dictionary** يحتوي على البيانات التي سيتم تمريرها إلى الـ **View**. هقدر بقا استخدم ال data دي ازاي هتشوف دلوقتي في ال View 
اهو بالطريقة دي 
![[Pasted image 20260316062638.png]]
هستدعيها بال Key  الي ادتوهلها في ال Controller 
فلو عملت كدا https://localhost:{PORT}/HelloWorld/Welcome?name=Rick&numtimes=4 
هلاقي اني ال Result  هي كدا 
![[Pasted image 20260316062936.png]]

في هذا المثال تم استخدام **ViewData dictionary** لتمرير البيانات من **controller** إلى **view**. 
الـ **Controller** مسؤول عن:  Data و Logic   
ا الـ **View** مسؤولة عن: Display
# ممنوع على الـ View تعمل:

❌ Business Logic  
❌ Database Access
ال `ViewData` عبارة عن: `Dictionary<string, object>` عيوبة بقا ايه 
- غير Typed
- ممكن يحصل Casting Errors
- غير آمن وقت الـ Compile
علشان كده Microsoft بتفضل: **ViewModel** 


______________
## Model 


The model classes created are known as _**POCO**_ classes, from **P**lain **O**ld **C**LR **O**bjects. POCO classes don't have any dependency on EF Core. They only define the properties of the data to be stored in the database.
الكلاسات التي يتم إنشاؤها كنماذج بيانات (**model classes**) تُعرف باسم:
**POCO classes (Plain Old CLR Objects)**
 كلاس C# عادي جدًا مفيهوش أي dependency على Framework
هذه الكلاسات لا تعتمد على **EF Core** بأي شكل.
هي فقط تقوم بتعريف **properties** التي تمثل البيانات التي سيتم تخزينها داخل **database**

السطر ده: [DataType(DataType.Date)] ده **Attribute**
بيتحكم في: UI + Validation
# مثال:
بدونها:    2025-01-01 12:30:45 معها: 2025-01-01

## Scaffold movie pages

Use the scaffolding tool to produce `Create`, `Read`, `Update`, and `Delete` (CRUD) pages for the movie model.
بتتعمل ازاي كدا 
![[Pasted image 20260317063105.png]]

- In the left pane, select **Installed** > **Common** > **MVC**.
- Select **MVC Controller with views, using Entity Framework**.
- Select **Add**.
![[Pasted image 20260317063142.png]]

وبعدين اختار كدا او ال model بقا الي عايز اعمل عليه ال CRUD 

![[Pasted image 20260317063341.png]]

Scaffolding adds the following packages:

- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Tools`
- `Microsoft.VisualStudio.Web.CodeGeneration.Design`
Scaffolding creates the following 
- A movies controller: `Controllers/MoviesController.cs`
- Razor view files for **Create**, **Delete**, **Details**, **Edit**, and **Index** pages: `Views/Movies/*.cshtml`
- A database context class: `Data/MvcMovieContext.cs`

Scaffolding updates the following:

- Inserts required package references in the `MvcMovie.csproj` project file.
- Registers the database context in the `Program.cs` file.
- Adds a database connection string to the `appsettings.json` file.

migration name. Any name can be used, but by convention, a name is selected that describes the migration. 
إذا لم يتم تحديد **store type** للخاصية `Price` من النوع `decimal` داخل الكيان (**entity**) `Movie`، فقد يؤدي ذلك إلى **اقتطاع القيم (truncation)** بشكل صامت إذا لم تتناسب مع القيم الافتراضية لـ **precision** و **scale**.

لحل هذه المشكلة، يمكنك:
- تحديد نوع العمود في **SQL Server** باستخدام: `HasColumnType`
- أو تحديد **precision** و **scale** باستخدام:  `HasPrecision`
- أو استخدام: `HasConversion`
لتحويل القيم قبل تخزينها.

# لمشكلة الأساسية (decimal في EF Core)
لما تكتب:  `public decimal Price { get; set; }`
ال EF Core يحولها في SQL Server لحاجة زي: `decimal(18,2)`
# يعني إيه (18,2) ؟
ال precision = 18  → عدد الأرقام الكلي  
ال scale = 2       → عدد الأرقام بعد العلامة العشرية 
# المشكلة 😬
لو خزنت رقم زي:
1234567890123456.789
هيحصل: ❌ **Truncation (قص للأرقام)**  
والمصيبة إنه يحصل **بدون Error واضح** 
## الحل الأفضل (المستخدم فعليًا)
داخل `OnModelCreating`:

`protected override void OnModelCreating(ModelBuilder modelBuilder)`  
`{`  
    `modelBuilder.Entity<Movie>()`  
        `.Property(m => m.Price)`  
        `.HasPrecision(10, 2);`  
`}`
أو: ![[Pasted image 20260317064619.png]] 



ال Class بتاع ال Model انت يادوب بتكتب فيه بس ال properties بتاعتك الي هي بتعبر عن Attributes في ال DB يعني 
الـ **Model Class** هو مجرد كلاس في C# يحتوي على **Properties فقط**، وهذه الـ Properties تمثل الـ **Attributes (Columns)** داخل قاعدة البيانات.
بمعنى آخر:  كل Property في الـ Model = Column في الـ Database

وال Operations بقا الي هتعملها علي ال Class ده هتعملها في File لوحدو هيبقي فيه ال BL 
## Business Logic

أي عمليات أو منطق (Logic) يتم تطبيقه على البيانات مثل:
- الحسابات
- التحقق من القيم
- القواعد (Rules)
لا يتم كتابته داخل الـ Model نفسه،  
ولكن يتم وضعه في طبقة منفصلة تُسمى: **Business Logic Layer (BL)**

ال View بتستقبل  ال Object الي مبعوت في Property Model وهذه الخاصية تحتوي على Object يتم تمريره من الـ Controller.

في عندنا نوع Type or data type اسمه __dynamic__ ده بيشيل اي نوع من ال Type بس فيه عيب انه مافهوش اولا Auto complete و ثانيا انه بيظهر الايرور في Runtime only 

فميكروسوفت عملتلنا حاجة افضل الي هي _model_ دي بكتبها في ال View وبعدها اسم ال list الي عايز مثلا اجيب منها data فهي بقا بتبقي شايلة object من ال list دي 
`@model List<Movie>`  -> Strongly Typed View 
وهتساعدني تحت بقا باني اقدر اوصل لاي Property in this List وهيبقي في Auto complete 
أي أنه يعرف نوع البيانات التي يتعامل معها. 
- يدعم **Auto Complete**
- ✔️ يظهر الأخطاء وقت الـ **Compile**
- ✔️ يمكنك الوصول لأي Property بسهولة
الـ Logic بيكون في:

1. Business Layer  
2. Controller  
3. Services
____________________
_________
[[MVC2]]























