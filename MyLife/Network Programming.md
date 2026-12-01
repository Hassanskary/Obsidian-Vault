> **Network Programming is the process of writing software that enables two or more devices to communicate and exchange data over a computer network using network protocols.**

**Network Programming** هي عملية كتابة برامج تخلي جهازين أو أكثر يقدروا يتبادلوا البيانات مع بعض عن طريق الشبكة (Network)، باستخدام مجموعة من القواعد اسمها **Protocols**.
بدل ما البرنامج يشتغل على نفس الجهاز فقط، أنت بتخليه يقدر يكلم برنامج تاني موجود على جهاز تاني مهما كانت المسافة بينهم.
## مثال بسيط جدا
تخيل عندك: Laptop و Mobile
وعامل تطبيق Chat.
لما تبعت رسالة من اللاب للموبايل
فالرسالة دي لازم تمشي في الطريق ده:

```
Laptop App
      │
      │
   Network
      │
      │
Mobile App
```

يبقى برنامجك احتاج يعرف:
- يبعت البيانات
- يستقبل البيانات
- يعرف الجهاز التاني فين
- يعرف ازاي البيانات تمشي بأمان
وده بالظبط هو **Network Programming**.

network => interconnect group or system 
الي هو اي ما هو متصل بال internet وليس Web 
Network Address = > special => URL , Email 
               logical  => IP 
               Process => Port Number 
               Physical => Mac address 
Program = > Executable File in hard disk and can program generate multi Process 
Process => Running Program an it Instance of program 
الي هو ازاي نعمل app يخلي في جهازين او اكثر يحصل بينهم communication over the Network  يعني اكن app علي device واخر علي device اخر او app اخر ويحصل بينهم communication 
فانا دلوقتي لو عندي two devices وعايز يحصل بينهم communication ففي اكثر من طريقة او protocol ينفع اننا نكلم بيه الي هو عايز اوصل معلومة من هنا لهناك ف بستخدم protocol منهم علي حسب الي يناسبني طبعا 
من انواع ال Protocols 
TCP , HTTP , UDP , FTP ,- SMTP , DNS , SSH
الـ Protocol عبارة عن مجموعة قواعد (Rules) بتحدد: 
- البيانات هتتبعت إزاي
- هتوصل إزاي
- لو ضاعت يحصل إيه
- هل لازم أتأكد إنها وصلت ولا لأ
- سرعة الإرسال
يعني البروتوكول هو "لغة التفاهم" بين الجهازين. 
لو الجهاز الأول بيتكلم بطريقة والجهاز الثاني بطريقة مختلفة ف مش هيفهموا بعض. ف الprotocol لازم يبقي نفس اللغة ال Syntax وال Semantics 


احنا هنتكلم علي ال TCP ويسمي Socket Programming 
# ما هو Socket Programming؟

ال Socket Programming **ليس بروتوكولًا**.
> **Socket Programming is a programming technique used to build network applications by using sockets, often over TCP or UDP.**

يعني: Socket Programming  هو أسلوب برمجة يخليك تستخدم Socket علشان تتواصل عبر الشبكة باستخدام بروتوكول مثل TCP أو UDP.
A socket is one endpoint of a two-way communication link between two programs running on a network. 
هو نقطة اتصال (Communication Endpoint) بين برنامجين على الشبكة.
تخيل فيشة الكهرباء. 🔌 لو عندك جهازين.و كل واحد فيهم فيه Socket. ولما الاتنين يتوصلوا يبقى فيه Communication.

```
Computer A

Socket  ========= Socket

Computer B
```
يعني Socket ليست هي الشبكة وليست البروتوكول. هي مجرد نقطة الاتصال التي يستخدمها البرنامج.

طب ايه المطلوب عشان عشان الجهازين دول يحصل بينهم ال communication بلغتنا كدا لازم يكونوا شايفين بعض يعني ايه ؟ ياما ال 2 علي نفس ال network 
### Same Local Network (LAN)
الجهازين على نفس الراوتر.
```
192.168.1.5

192.168.1.8
```
ياما لو مش مع بعض بقا في نفس ال Network يبقي هنتعامل Server & Client فكدا ال server هيبقي هو فيه real IP او ال Public IP يعني عشان الجهاز الناحية التانية يشوفة ويتعامل معاه وده هيبقي علي ال internet 
الجهازين في أماكن مختلفة.
مثلاً
واحد في القاهرة. والثاني في أسوان. أو واحد في مصر والثاني في ألمانيا.
هنا غالبًا هيكون فيه:
```
Client
↓
Internet
↓
Server
```
كل العملاء يتصلون بالسيرفر.
والسيرفر هو الذي ينسق التواصل بينهم.

وفي نوعين من ال Communication ياما peer to peer or Client \Server 
كل جهاز علي الشبكة بيبقي معاه IP Address ف لازم عشان يحصل communication يبقي علي الاقل في جهاز من ال 2 معاه ال IP Address بتاع التاني 
ففرضا ان في واحد Client والاخر هيبقي ال Server ف اول واحد هيبدأ ال communication هو ال Client او initial ال communication فلازم طبعا اول خطوة انه يبقي عارف ال IP بتاع هذا ال Server 
عشان connect من اي جهاز لجهاز اخر معرفتي لل IP address  كل جهاز يبقى معروف مكانه. 
بس ماتكفيش لازم كمان يبقي معايا حاجة اسمها Port number يعني كل برنامج يبقى معروف.  ايه هو ال Port number ده  وهنا نقطة مهمة جدًا.
وده لأن الجهاز الواحد ممكن يكون شغال عليه عشرات البرامج.  
Chrome,  Visual Studio , SQL Server ,  Discord  , Spotify 
كلهم على نفس الجهاز. طيب لما تبعت Data...
___تروح لمين؟___
لإجابة: عن طريق

```
Port Number
```
# ما هو الـ Port Number؟
> A port is a logical communication endpoint that identifies a specific application or service running on a device.
هو رقم يحدد البرنامج الذي ستذهب إليه البيانات داخل الجهاز. 
   IP Address = عنوان العمارة 
   لكن العمارة فيها 100 شقة.إزاي ساعي البريد يعرف يطلع لأي شقة؟

هنا يأتي دور: Port Number والي هو هيحددلي انهو شقة بالظبط رقم كام 
يبقى الجهاز ممكن يكون عنوانه واحد
لكن عليه آلاف البرامج. والـ Port هو اللي يحدد البرنامج المقصود. 
بعدين بقا لازم يحصل ايه بردو 
الاتنين يتفقوا على Protocol. او لغة تواصل بينهم عشان يفهموا بعض 
مثلاً
```
TCP
```
أو
```
UDP
```
وبعدين 
يبقى فيه برنامج بيرسل.
وبرنامج بيستقبل.
## مثال واقعي 
تخيل إنك عايز تبعت جواب لصاحبك.
لازم تعرف:
- عنوان البيت (IP Address)
- رقم الشقة (Port Number)
- شركة الشحن (Protocol)
فالجواب نفسه هو الـ Data. 

![[Pasted image 20260718233955.png]]

دلوقتي الجهاز الي انت فاتحة بيبعتلك منه من مجموعة من ال apps notification مثلا من face من chrome و
Whats app 
طب ال notification دي لما ال app تبعتهالك بتبعتهالك ازاي عن طريق ال  IP بتاعك صح ف الاخر بقا انا ك OS ليه استقبلت ال Messages دي عشان كلها مبعوتة علي IP بتاعك طب حلو جدا طب هعرف منين بقا ان message دي الفلانية هتروح علي جهاز ك notification علي app Facebook و الاخري علي chrome وهكذا هفرق ازاي بين ال messages فده بقا دور ال Port number عشان انا ك OS لما يجيلي Message ابقي عارف من خلال ال Port number اعملها Direct علي انهو app الي مستني يشتغل علي ال message دي 
وال Port number هو رقم integer بيبقي unique علي مستوي ال system الي انت شغال عليه او ال app فلما face book يبعتلي ال message اصلا علي جهازي مش هيبقي بيبعت ال Message علي ال IP الفلاني بس عشان توصل لجهازي لا هيبعت معاها بردو ال Port number كذا عشان تروح لل app ال Face علي جهازي ف ال OS هيبقي عارف عن طريق ال Port number ال message دي رايحة فين علي الجهاز 
فكدا اي message سواء رايحة او جاية لازم ابقي محدد ال IP & Port number الي رايحلهم 
عشان كدا ال IP & Port مع بعض بنسميهم __Socket__   
Socket  (Communication Endpoint)، ويتم تعريفها عمليًا بواسطة IP Address + Port Number + Protocol (مثل TCP أو UDP).
إذن وظيفة الـ Operating System هنا تشبه موظف الاستقبال في شركة كبيرة؛ يستقبل كل الرسائل ثم يوجه كل رسالة إلى القسم المناسب اعتمادًا على رقم الـ Port.
هل كل رسالة تحتوي على IP فقط؟ لا.
وهذه نقطة مهمة جدًا.
أي Packet يتم إرسالها عبر TCP أو UDP تحتوي - ضمن معلوماتها - على:

```
Source IP // - من أين جاءت؟
Destination IP  // - إلى أين ستذهب؟

Source Port  // - من أي برنامج خرجت؟
Destination Port // - إلى أي برنامج ستصل؟
```
خلي بالك 
 نفس الـ Port يمكن استخدامه مع TCP وUDP في الوقت نفسه دون تعارض.
 #EX 
 
192.168.1.10:8080 (TCP)
192.168.1.10:8080 (UDP)
الاتنين مختلفين رغم أن رقم الـ Port نفسه.

مين الي بيحدد ال port number هو ال Developer الي بيكتب ال app ولازم يبقي unique علي مستوي الجهاز يعني لو علمت app اخر واديته نفس ال port ل app اخر ال OS هيعترض اصلا وهيطلعلك Exception يقولك ان ال port this used ف لازم اغيره طيب هل هينفع اخد اي رقم وخلاص مدام هو Integer & unique 
فلا الرقام من اول 0 حتي 1023 فهي reserved  يعني محجوزة ماينفعش ال app بتاعك ياخد منهم حاجة 
طب ليه اصلا في ارقام محجوزة عشان فيه مجموعة من ال services الي لازم نكون مثبتلها رقم port معين نشتغل بيه يعني ايه بردو 
اولا قولنا ان اول شرط عشان ال client ينشأ connection with server لازم يبقي عارف ال IP بتاع ال Web Server صح عشان اقدر انشأ connection معاه 
مش منطقي بتغير ال Web server يتغير ال IP or port number ليه عشان انا اش عرفني انت بتستخدم ايه IIS ولا Apachi فمش عارف ف هو هيبقي port number واحد انا مالي انا ليا اني بكلم app علي device وهطلب منك Request عايز تجبلهولي سواء بقا انت كنت ايه ف مش منطقي خالص ان ال Port number يتغير كل شوية او من Developer ل Developer كان لازم يتثبت ف عشان كدا ف بالتالي قولنا ي browser انت لو هتكلم دلوقتي ال web server هتكلمة علي protocol ايه ال _http_ يبقي تعالي نثبت ان ال port number بتاع ال protocol ده 80 فبقا معروف ان اي web server هيشتغل علي الجهاز بتاعك مهما كان نوعة ايه هيبقي ال port number بتاعة هو 80 ولازم يشتغل عليه عشان كل ال Browsers الي هتكلمك بعد كدا تبقي عارفة هتكلمك علي ايه 

![[Pasted image 20260719182837.png]]


ال port number الي بيبقي متثبت هو الي بيبقي علي ال server مش ال Client لان الClient عادي يبقي ال port number اي حاجة مش فارق معايا طب تعالي اثبتلك مش ممكن يبقي في اكثر من browser شغالين في نفس الوقت علي نفس ال client وكل browser ياخد port number مختلف واي حاجة عادي يعني ايه اي حاجة 
يعني انا ك developer هكتبة اي حاجة اكيد لا انا ك client اصلا ماليش الحق اني اختار ال port number الي هشتغل عليه امال مين الي بيديني ال port number ال OS طب امتي لما حضرتك تشتغل طب ليه اشمعنا هنا ارجع خطوة ورا مين الي هيبدأ ال connection ال Client يبقي لازم ابقي عارف ال IP & Port الي انا رايحله 
لكن ال IP & port number بتوعي مش لازم اكون عارفهم اصلا معني كدا اني انا ك browser اصلا كل ما run ممكن اخذ port number مختلف اه ليه عشان العبرة ف مين الي هيبدأ ال connection 
فيقوم الـ OS باختيار **Ephemeral Port** (منفذ مؤقت) تلقائيًا من مدى مخصص لذلك، ويختلف من نظام تشغيل لآخر، وغالبًا يكون ضمن الأرقام العالية (مثل 49152–65535 في كثير من الأنظمة الحديثة).

![[Pasted image 20260719184917.png]]


طب تعالي نبسط الموضوع اكثر دلوقتي
#EX 
لو قولتلك في 5 تليفونات وعايزك تتصل برقم معين توصله هل هيفرق معاك انت تتصل بانهو تليفون من ال 5 ولا المهم انك توصل للرقم الي عايز تتصل بيه وخلاص فحضرتك ممكن تمسك اي تليفون منهم وتبدأ تتصل بالموبايل ده وتفتح Stream based علي انك عارف رقم الموبايل التاني الي عايز تتصل بيه لكن رقمك انت في اللحظة دي مش مهم صح 

في ال TCP انا كدا شغال في layer 4 واقدر اني ابعت واستقبل ال message الي انا عايزها 
اتفقنا ان ال Server لازم يكون مثبت رقم port ال Clients يكلموه عليه وهما عادي ياخذوا port number مختلف 
قولنا ان اول خطوة ان ال Client هيروح ي connect صح ولكن بردو لازم ال Server الناحية الاخري يكون سامح اصلا ان ال clients انهم ي connect معاه يعني اكن ال Server فاتح الباب لل connections الجديدة ولا قفل الباب خلاص 
ف الخطوة رقم واحد من ال Client انه ي connect و Once ان server قبل ال connection بتاعك كدا بقا في Stream بين الجهازين فنقدر نبعت او نستقبل الي احنا عايزينه بين الطرفين في اي وقت وفي الاخر خالص هنحتاج اننا ن Close ال connection بين ال 2 عشان ال Stream الي كان بين الجهازين 
stream = > مجري او قناة بينهم مثلا فاهمني 
يبقي الخطوات كالتالي 
قبل إرسال أي بيانات...
لا بد من إنشاء Connection أولًا.
## 1)ال Server يبدأ أولًا
يقوم بإنشاء Socket ثم يربطه بـ Port باستخدام **Bind**، ثم يبدأ **Listen**.
كلمة **Listen** تعني:
> "أنا مستعد لاستقبال اتصالات جديدة." كأنك فتحت باب الشركة ووضعت لافتة:
> "نستقبل العملاء."

## 2) ال Client ينشئ Connection
الـ Client يعرف:  Server IP و Server Port
ثم يرسل طلب اتصال باستخدام **Connect**.   
## 3) ال Server يقبل الاتصال
إذا وافق...
يستدعي **Accept**.
وهنا يتم إنشاء قناة اتصال خاصة بين هذا العميل وهذا السيرفر.
وهذه الخطوة تأتي بعد ما يسمى **TCP Three-Way Handshake** 
بعد نجاح الاتصال...
يصبح لدينا:

```
Client
══════════════════════
        TCP
══════════════════════
Server
```
هذا الاتصال يسمى: _Stream_ 

![[Pasted image 20260719184954.png]]


لفرق الجوهري بين **TCP** و**UDP**:

- ال**TCP**: ينشئ قناة اتصال (Connection/Stream) أولًا ثم يتم تبادل البيانات عبرها.
- ال **UDP**: لا ينشئ قناة، بل يرسل كل رسالة مستقلة دون اتصال دائم. 
يمكن تلخيص ما يحدث بهذا التسلسل:

```
Server
│
├── Create Socket
├── Bind(IP, Port)
├── Listen()
└── Accept()
        ▲
        │
Client  │
├── Create Socket
├── Connect(Server IP, Server Port)
├── Send()
├── Receive()
└── Close()
```

بعد نجاح **Connect** و**Accept** يصبح الطرفان قادرين على الإرسال والاستقبال في أي وقت حتى يستدعي أحدهما **Close()**، فيتم إنهاء الاتصال وتحرير الموارد. 

![[Pasted image 20260719184838.png]]


![[Pasted image 20260719182948.png]]

![[Pasted image 20260719183015.png]]
انواع ال Ports 
وتم تقسيمها إلى ثلاث فئات رئيسية:

|المدى|الاسم|الاستخدام|
|---|---|---|
|0–1023|Well-Known Ports|خدمات وبروتوكولات معروفة|
|1024–49151|Registered Ports|تطبيقات وخدمات مسجلة|
|49152–65535|Dynamic / Ephemeral Ports|منافذ مؤقتة يختارها الـ OS غالبًا للـ Clients|

|Service|Default Port|
|---|---|
|HTTP|80|
|HTTPS|443|
|FTP|21|
|SSH|22|
|SMTP|25|
|DNS|53|
وبالتالي عندما يكتب المستخدم:
```
http://example.com
```
فالـ Browser يفترض تلقائيًا أنه سيتصل على:
```
Port 80
```

تعالي بقا ن implement ده علي Win forms  
هنشغل علي نفس الجهاز ال Client & server ونعمل UI بسيط كدا بال Win form اكنه chat بين ال Client & Server
هنعمل اول حاجة ال button Start في ال Server ف عايزن اولا نحدد ال IP وPort number الي هي listen عليه من ال Clients ف اولا هنجهز ال IP بتاعي عن طريق Class جاهز اسمه `IPAddress` وده موجود عادي بداخل System. net name space 
عندي اكثر من طريقة عشان اجهز ال IP بتاعي من ضمنهم استخدم fun parse الي اديها ال IP بتاعي 
ف هعمل منه اولا ref وبداخل fun parse لازم اديها بقا ال IP بتاعي ولو هشتغل علي Real server ف هحتاج اني اديله ال Public IP ولكن عشان بنشتغل local ف هنديله ال Local IP بتاع الجهاز عادي بهذا الشكل 
![[Pasted image 20260720162025.png]]
كدا جهزنا ال IP Address الي هنشتغل عليه او ال Network Interface
وقولنا ان ال Server هتكون مهمة انه هيستقبل او يستني connection for Clients
وان اول خطوة عشان نعمل ده انه يفتح الباب عشان الناس تبدا ت connect معاه طب ازاي السيرفر يعمل ده 
هنستعين ب Class اسمه TCP listener وهنعمل منه Object عشان هو الي هيبقي المسئول عن استقبال ال connections for different clients 
`TcpListener listens for incoming TCP connection requests.
تخيله كأنه موظف الاستقبال عند باب الشركة. أي عميل يأتي هو أول واحد يقابله.
ولما اعمل object منه هلاقي من ال overload الي موجودة في ال constructors انه بياخذ IP & Port number فانا عادي ادي اي port من بعد 1023 فمثلا هديله 5000 
`            TcpListener tcpListener = new TcpListener(IpAdd, 5000);`
كدا جهزنا ال IP & port number بتوع ال Server وال Server بي Listen علي ال Port 5000 الان عشان ال Clients يتواصلوا معاه من عليه فكدا ال Server بي Listen الان وفاتح ال connections علي ال IP & Port الي 
حددناه في ال TCP listener عايز اقول بقا بعدها يلا يعم ال Server ابدأ اشتغل ف هستخدم Fun Start 
![[Pasted image 20260720163233.png]]
طب Start دي عملت ايه هل كدا هستقبل connections الاجابة لا طب حتي الان انا عملت ايه ؟ 
انا بس بقول لل TCP listener شوفلي كدا ال IP & Port دول الي ادتهملك متاحين اشتغل عليهم فلو لقي اه فكدا هو بقا الان Ready انه يشتغل ويستقبل connections لو مش متاحين اي من ال IP or Port هيرمي Exception في وشك  إذن ماذا فعل Start() ؟هي لا تستقبل الاتصالات بنفسها.
بل تقوم بـ:
- إنشاء الـ Socket الخاص بالسيرفر.
- ربطه بالـ IP والـ Port (**Bind**).
- وضعه في حالة **Listening**.
بمعنى آخر...
هي تقول للنظام:
> "هذا الـ Port أصبح ملكي، وأنا جاهز لاستقبال الاتصالات."
   طب خلاص هو متاح فبقي ال server start وبقا لو اي app اخر حاول يشتغل بعدك مش هيقدر يستخدم 
   
   نفس ال port الي ال Server الي عملته شغال عليه الي هو 5000 هنا تمام 
  طب بعد ما عملنا ده عايز اقوله بقا اشتغل فعليا بقا يعم وافتح الباب وابدأ استقبل connections from Clients 
  عشان اعمل ده هقولوا يعم ال TCP listener Accept TCP Client واستني بقا connection تجيلك 

![[Pasted image 20260720164011.png]]
اول بقا ما تعمل Run وتدوس علي Start هتلاقي ايه اولا ال app server هو بدأ فعلا ي start & listen عشان ال connection تجيله بس هتلاقي نفسك انك مش قادر تتعامل مع ال interface بتاع ال form in win form بتاع ال server و ال UI blocked فكد ال fun Accept دي هي blocked fun يعني انا مش طالع من ال fun دي الا لما connection تجيلي وبالتالي انا قفلت او عملت block for main thread الي بي run فيها ال win form app بتاعي فعشان كدا مش قادر اتعامل مع الform بتاعت الserver ولا اعمل اي action خالص بعد ما دوست علي زرار ال start فيها الي هو ده 

![[Pasted image 20260720181901.png]]

لو انا ما عملتش call for fun Accept يبقي انا مش عايز استقبل connections جديدة ها 
طب نحل مشكلة ال blocked دي ازاي نعمل thread جديدة و نشغل فيها هذا الكود عشان مانعملش blocked for main thread طب نعمل ده ازاي ف الكود ده يحل المشكلة 
![[Pasted image 20260720182631.png]]
ده اول حل 
تاني حل ان الناس الله يباركلهم زي ماعملولنا  Accept TCP client عاديه ف عملونا نسخة اخري Async 
وهي هي بتخلي ال fun run in different thread ولو انت طبعا مهتم بالي راجع ف اعمل قبلها a wait 
فلما run دلوقتي هقدر اشتغل علي الapp عادي ب actions اخري لغاية ماتجيلي connection مش هبقي موقف ال app لغاية مايجيلي ال connection فاهمني 
كلمة await تعني:
> "أكمل تنفيذ البرنامج بشكل طبيعي، وعندما تنتهي العملية أبلغني بالنتيجة."ولذلك يظل الـ UI مستجيبًا طوال فترة الانتظار.

طب خلصنا من كل ده تعالي للخطوة الي بعد كدا فرضا دلوقتي وصلتلك connection المفروض بعدها بقا ايه الي يحصل ان هيبقي في channel or stream هيحصلها create بين الجهازين طيب انا ك server بالنسبالي مستني ايه من ال fun accept دي اني هي تقولي ايه مين ال client الي انا connect معاه دلوقتي صح ؟ 
شويه معلومات عن ال client الي انت connect معاه زي ايه ال IP ال port وهكذا طب يهمني ف ايه ال port لاني بعد شوية هرد عليه ب response لل request بتاعه ف اكيد هحتاج اعرف اوديه فين بالظبط مش هيكفيني ال IP زي ما فهمنا فوق ف `AcceptTcpClientAsync` بعد ماتخلص شغل هي بترجعلي object من نوع _TCP Client_ فهو عبارة عن object شايل معلومات عن ال client الي انت connect معاه حاليا ومن ضمنهم ال IP & Port  هو عباره عن الاتصال (Connection) الذي تم إنشاؤه مع هذا العميل. ومن خلاله تستطيع معرفة معلومات عن الطرف الآخر، وإرسال واستقبال البيانات. والحصول على الـ **NetworkStream** الذي سيتم إرسال واستقبال البيانات من خلاله. 
ماذا يحدث بعد نجاح الاتصال؟  يصبح لدينا اتصال TCP كامل.

```
+-----------+                               +-----------+
|  Client   |===============================|  Server   |
|           |      TCP Connection           |           |
+-----------+===============================+-----------+
```
وهنا يبدأ إنشاء شيء مهم جدًا اسمه ___Network Stream___
يمكن أن تمر داخل هذا الـ Stream:

- Text
- JSON
- Images
- Files
- أي بيانات أخرى بعد تحويلها إلى Bytes.
فده الكود لحد الان بتاع ال Server 
![[Pasted image 20260720183942.png]]

تشغيل الـ Server هو أول واحد لازم يشتغل. ليه؟ لأن العميل (Client) هيحاول يتصل بيه.ولو السيرفر مش شغال مش هيلاقي حد يرد عليه. وده زي بالظبط إنك تحاول تتصل بحد وتليفونه مقفول. 
ما هو 127.0.0.1 ؟ يسمى  **Loopback Address** أو **Localhost**
ومعناه: > "أنا أرسل البيانات لنفسي." أي أن الجهاز سيرسل البيانات لنفس الجهاز.
ولهذا نستطيع تشغيل Server و Client على نفس الكمبيوتر. 
______
تعالي بقا طيب نروح لناحية ال Client شوية 
هيبقي مطلوب مني اني connect فانا اصلا في ال Client الي هبدأ او انشأ ال connection 
طب ايه الي هيبقي مطلوب مني عشان initiate connection 
زي ما ال Server هيحتاج يبقي معاه object من TCP Client عشان يبقي عارف معلومات عنك انت بردو ك Client هيبقي معاك object من  TCP Client عشان   الـ `TcpClient` هو اللي بيستخدمه علشان **ينشئ Connection** مع الـ Server (`Connect()`).
- وبعد نجاح الاتصال، يستخدم نفس الـ Object لإرسال واستقبال البيانات.
واتفقنا انك لما تبدأ connection من عندك انت مش مسموحلك تحدد حاجتين وهما ال IP بتاعك لان انت المفروض عادي هتشتغل علي ال IP الي انت طالع منه كدا كدا ك app او من الجهاز الي انت عليه يعني وبردو ال Port number وقولنا ان ده منطقي فانت وانت بت connect اهم حاجة بنسبالك تبقي عارف الIP & Port بتوع ال server بس الي عايز ت connect معاه ده الي يهمك فعشان كدا هلاقي جوا Object TCP Client ده من ناحية ال Client هلاقي fun اسمها Connect  وفيها اكثر من overload منهم واحد تاخذ String بتحط فيه ال IP address & Port number بتوع ال Server الي عايز connect معاه 

![[Pasted image 20260720191229.png]]
ف طبيعي ال 2 في المثال الي شغالين عليه انهم يكونوا نفس ال IP عشان انت ب Test ال 2 علي نفس الجهاز 
بردو لو سيبنا الكود كده هنلاقي هيحصل لل UI blocked لنفس المبدأ الي فوق 
وبردو لو عملت run for Client first هيجبلك Exception عشان المفروض ال Server يكون شغال اصلا الاول وبي listen 
بردو حل مشكلة fun Connect من ال block اني استخدم النسخة الي منها async بشكل ده 

![[Pasted image 20260720233428.png]]
ولما قولتله connect هنا ف انا بعت الIP وال Port بتوعي يعتبر خلاص وال Port زي ما اتفقنا ال OS هيديني واحد Random كدا مش محجوز علي مزاجه بقا هو مش هاممني ف حاجة 
تعالي بقا نRun ال Server ثم ال Client نشوف هيحصل ايه 
اولا طبعا هروح لل UI او الform بتاعت ال Server الاول وادوس Start عشان اشغل ال Server ويبقي listen ومستني ال Client ثم ادوس علي زرار ال Connect عشان ال Client بقا ي connect بهذا ال Server 
تعالي نطبق ده 

![[Pasted image 20260721001244.png]]

وده النتيجة اننا دوسنا علي Start الاول ثم connect ف طلعلنا ال message box ان حصل ال connected بشكل سليم ينجم 
في ال TCP Client هنلاقي جواه object اسمه Client وجواه حاجتين حاجة اسمها Remote EndPoint فدي عبارة عن ايه عن ال Socket بتاع ال Server  طب ال Local end point ده ال Socket بتاع ال Client وهتلاقي فيه ال Port number الي اختارهولك الOS لما جيت تشتغل ي Client 

![[Pasted image 20260721005002.png]]

لحد الان انت مبروك عامل connection هنبدأ بقا ن Send & Receive 
_________
نكلم شوية كدا عن شوية معلومات مهمة قبل ما نخش علي ازاي ال Client & Server هيقدروا يبعتوا لبعض ال messages بقا 
دور الOS  انه بي Handle Details and Determine Network يعني هو المسئول عن كل التفاصيل الي بتبقي تحت في ال physical الي انت مش شايفها عشان يسهل علي ال Developer ف اختياروا بقا لل Wifi or  Network وبيحدد ال Path 
مثال علي ال Socket 
House A 🚪════════════🚪 House B 
الطريق بينهم هو: __Network__
أما الباب نفسه فهو: __Socket__
Socket => ```
IP Addres +  Port Number +Protocol 
#EX 192.168.1.5 : 5000 (TCP)```

هذا يمثل Socket معين.
ولو غيرت البروتوكول إلى UDP يصبح Socket مختلفًا.

```
Socket socket = new Socket(
    AddressFamily.InterNetwork,
    SocketType.Stream,
    ProtocolType.Tcp);
```
لاحظ أنها تتكون من ثلاثة أجزاء رئيسية:
1) AddressFamily
يحدد Communication Domain مثل  - **Communication Domain (AddressFamily)**: يحدد نوع عناوين الشبكة المستخدمة (مثل IPv4 أو IPv6). 
```
InterNetwork

↓

IPv4
```
2. ال  - **Communication Type (SocketType)**: يحدد طريقة تبادل البيانات (Stream أو Datagram).

3) ProtocolType
يحدد TCP أو UDP
# ما الفرق بين TCP و UDP؟

|TCP|UDP|
|---|---|
|Connection-Oriented|Connectionless|
|Reliable|Unreliable|
|يحافظ على ترتيب البيانات|لا يضمن الترتيب|
|يعيد إرسال البيانات المفقودة|لا يعيد الإرسال|
|أبطأ|أسرع|
|يستخدم Stream|يستخدم Datagram|
# سؤال مهم جدًا

> هل السيرفر كل Client جديد يعيد Start و Bind و Listen؟ الإجابة:
**لا.**
  يحدث مرة واحدة فقط:

```
Create Socket

↓

Bind

↓

Listen
```
يبقى السيرفر جالسًا في مرحلة: Accept  كلما جاء Client جديد يحدث فقط:

```
Accept

↓

TcpClient جديد
```
ثم يعود مرة أخرى إلى: Accept  ثم ينتظر العميل التالي وهكذا 
while (true) { Accept(); التعامل مع Client } 
لو كتبت:

```
while(true)
{
    TcpClient client =
        await listener.AcceptTcpClientAsync();

    // التعامل مع العميل
}
```
فالسيرفر يستطيع استقبال أكثر من Client **لكن بالتتابع** (Sequentially).
إذا أردت أن يخدم عشرات العملاء في نفس الوقت
فعادةً بعد `Accept()` تنشئ **Task** أو **Thread** للتعامل مع هذا العميل، ثم تعود مباشرة إلى `Accept()` لاستقبال العميل التالي. 
أي يصبح التسلسل المنطقي:

```
Start

↓

Bind

↓

Listen

↓

while(true)
{
    Accept()

        │
        ├── Task(Client 1)

    Accept()

        │
        ├── Task(Client 2)

    Accept()

        │
        ├── Task(Client 3)
}
```

وده هو الأسلوب المستخدم في أغلب السيرفرات الحقيقية. 
عمليه ال bind بتعمل ايه بالظبط 
Bind is the process of associating a socket with a specific local IP address and port number.
ربط (Associate) الـ Socket بعنوان IP ورقم Port معين على الجهاز. 
يعني أنت بتقول لنظام التشغيل:
> "الـ Socket ده هيشتغل على الـ IP ده والـ Port ده."
# لماذا يأتي Bind قبل Listen؟
لأن Listen معناها: "ابدأ استقبال Clients." طب استقبلهم على **أنهي Port**؟
لو لم تعمل Bind أولًا. فالـ Listen لا تعرف أين تستقبل الاتصالات. 
ال Bind بتفول ده عنواني بالتفصيل اهو ال Listen يلا انا فتحت الباب وجاهز استقبل ال connections 
خيل إنك افتتحت مطعمًا. **Bind:**
> سجلت عنوان المطعم ورقمه في خرائط Google.
الناس بقت تعرف مكانك. 
**Listen:**
> فتحت باب المطعم وقلت "إحنا شغالين، اتفضلوا."

بدون **Bind** لا أحد يعرف أين المطعم.
وبدون **Listen** الناس تعرف عنوانه، لكن الباب مقفول ولا يقبل زبائن.
لذلك يمكن اعتبار **Bind** هو **تحديد عنوان الـ Socket**، بينما **Listen** هو **وضع هذا الـ Socket في حالة انتظار واستقبال اتصالات TCP الجديدة**.

ال IP Address معناها انا هشتغل علي انهو type لل IPV 4 ولا 6 
ال IP Endpoint عبارة IP + Port يعمي بحدد ال IP وال Port number الي هشتغل عليهم طب زودت وحددت كمان نوع الProtocol يبقي كدا حددنا ال Socket خلاص او عملنا Creation لل Socket يعني 
## Type of IP
### 1) Loopback Address — 127.0.0.1
المعنى: "ابعت البيانات لنفسي." 
- تجربة Server و Client على نفس الجهاز.
- اختبار التطبيق بدون شبكة حقيقية.
#EX 

```
IPAddress.Parse("127.0.0.1")
```

أي اتصال على `127.0.0.1` لا يخرج أصلًا إلى الشبكة 
### 2) Any Address — 0.0.0.0

وده من أهم الأنواع في السيرفرات. المعنى:  "اسمع على كل الـ Network Interfaces الموجودة على الجهاز."
لو جهازك عنده:
- `127.0.0.1`
- `192.168.1.10`
- `10.0.0.5`
فعند استخدام:

```
IPAddress.Any
```
فالسيرفر هيقبل الاتصالات القادمة إلى أي واحد منهم. عمليًا:

```
TcpListener listener =
    new TcpListener(IPAddress.Any, 5000);
```

يعني: "أي جهاز يقدر يوصل للجهاز ده على Port 5000، اسمح له بالاتصال."
### 3) Broadcast Address — 255.255.255.255
المعنى: "ابعت الرسالة لكل الأجهزة على الشبكة." بدل ما تبعت لجهاز واحد، تبعت للجميع.
مثال من الواقع:
تخيل أنك تصرخ في قاعة: "يا جماعة، الاجتماع بدأ!"  كل الموجودين يسمعونك.
الاستخدام:
- اكتشاف الأجهزة على الشبكة (Device Discovery).
- بعض بروتوكولات الشبكات القديمة.
- الألعاب المحلية أحيانًا.
مهم جدًا:
الـ Broadcast يُستخدم غالبًا مع UDP وليس TCP.
لأن TCP يحتاج طرفًا محددًا، بينما Broadcast معناه "إلى الجميع".
#EX 
```
udpClient.Send(data, data.Length,
    new IPEndPoint(IPAddress.Broadcast, 5000));
```

### 4 IPAddress.None

## القيمة

```
255.255.255.255
```
لكن معناها مختلف في .NET. تستخدم غالبًا كقيمة خاصة تدل على: يعني مافيش اي network خالص 

```
No Address
```
ونادرًا ما ستتعامل معها مباشرة.
### 5 IP Address . Parse 
بديله بقا هنا IP معين تبع ال network بتاعتي بقا او الي عايز Connect عليه 

تعالي بقا نرجع لايه للي وقفنا عنده وعايزين نبدأ نبعت رسايل بين ال Client &Server 
اولا احنا وصلنا لغاية ان حصل connection مابينهم صح يعني إيه حصل Connection؟ الـ TCP عمل الـ Three-Way Handshake وأصبح فيه Connection جاهز بين الجهازين وبردو  **إحنا لسه مبعتناش أي Data.** السؤال المهمدلوقتي فيه Connection...طيب البيانات هتمشي فين؟مين المسؤول عن نقلها؟هنا يظهر بطل القصة NetworkStream 
# ما هو الـ Stream أصلًا؟
قبل ما نفهم NetworkStream لازم نفهم كلمة Stream.
> **A Stream is a sequence of bytes that can be read from or written to.**
  تدفق (Flow) مستمر من الـ Bytes لاحظ قولنا  Bytes ماقلناش String ولا Image. ولا PDF ولا JSON لان كل حاجة في الاخر هتتحول ل Bytes

فال Stream هو لا يعرف: Text ولا Image ولا PDF ولا Video هو فقط ينقل: 010101010101010101 أي Bytes. فليه اصلا  اسمه Stream؟ لأن البيانات لا تنتقل كلها مرة واحدة بل تتحرك كتدفق مثلا كلمة ```
Hello
قد تنتقل هكذا 
H

↓

e

↓

l

↓

l

↓

o```
أو على هيئة أجزاء (Chunks). 
فعشان كدا  أي نوع بيانات لابد أن يتحول أولًا إلى Bytes. طب ال Network stream عبارة عن ايه 
> **NetworkStream provides the underlying stream of data for network access.**
  هو Class يمثل قناة نقل البيانات داخل Connection الخاص بالـ TCP.
يعني بعد نجاح الاتصال...
الـ .NET ينشئ لك:

```
Client

═══════════════════════

Network Stream

═══════════════════════

Server
```

ومن خلاله: تقرأ  أو تكتب الـ Connection هو العلاقة الموجودة بين الجهازين.  أما الـ Stream فهو القناة التي تتحرك داخلها البيانات. 
#EX 
تخيل عندك مكالمة تليفون المكالمة نفسها هي Connection.  أما الصوت الذي يخرج ويدخل فهو Stream.
لما تكتب:

```
TcpClient tcpClient = ...
```

فالـ TcpClient يملك داخله Socket متصل  ومن خلال هذا الـ Socket يمكن إنشاء NetworkStream ولذلك يوجد Method اسمها ```GetStream()```  
لما تكتب
```
NetworkStream stream =
    tcpClient.GetStream();
```

أنت لا تنشئ Stream جديد. بل تطلب من TcpClient:  "هاتلي الـ Stream الخاص بالاتصال الحالي." ف 
ال `GetStream`() يرجع لك Reference للـ `NetworkStream` الموجود.   
ال `NetworkStream` فهو أسهل. وأجمل. ويتوافق مع كل Classes الخاصة بالـ Streams داخل .NET. 
فالان يمكنك استخدام ال `StreamReader` او `StreamWriter ` او `BinaryReader`  كلهم يعملون مباشرة فوق `NetworkStream` خلي بالك ال `NetworkStream` يرث من Stream في .NET  يوجد Class مهم جدًا الي هو Stream وهو Abstract Class. أي أنه يحدد فكرة عامة يعني أي شيء ينقل Bytes يرث منه. 
ف هنجيب ال Stream عشان نستخدمة  فبما إن الاتصال نجح هاتلي قناة نقل البيانات الخاصة بهذا الاتصال. 
![[Pasted image 20260724083358.png]]
ف هنكتب السطر ده عند ال Server & Client فبقا كل واحد عنده Stream خاص به ولكن الاتنين يمثلان **نفس اتصال الـ TCP** يعني بردو كل برنامج عنده Object خاص به داخل الذاكرة لكن الـ Objectين يشيران إلى نفس **قناة الاتصال المنطقية** بين الطرفين. 
![[Pasted image 20260724083556.png]]
ال A و B مش نفس الـ Object لكنهم يمثلان نفس ال connection 
ماذا بقا هنفعل بال object بتاع ال `NetworkStream` الي جبنا من `GetStream`  يوجد عمليتان أساسيتان فقط Write & Read هما two fun بداخل ال object و كل شيء في الـ Networking يرجع لهاتين العمليتين سواء: Chat , فيديو ,  لعبة Online  ,   إرسال ملفات  , HTTP ,   FTP ,  SMTP وده من جمال تصميم مكتبة .NET، لأنها بتخليك تتعامل مع أنواع مختلفة من مصادر البيانات بنفس الواجهة (Interface) تقريبًا.
اولا بقا عشان نقدر نستخدم ال Write & Read الي ف ال object لازم نبقي عارفين اننا اي message سواء كان نوعها ايه لازم في الاخر تتحول ل bytes فلو هكتب الكود ده مثلا `await stream.WriteAsync(...);`  فهسأل نفسي > **هو WriteAsync بيبعت إيه أصلًا؟**  هل بيبعت String؟ هل بيبعت Char؟ هل بيبعت Object؟ الاجابة لكل دول لا فهو بيبعت Bytes فمثلا عايز ابعت string msg = "Hello";  إحنا كبشر فاهمين إنها:  H e l l o لكن الكمبيوتر لا هو بيفهم 0 & 1 بس زي ما عارفين الـ String في C# هو مجموعة من Characters بس ال Network  لا تفهم Characters أيضًا إذن لازم تتحول إلى Bytes وده لان ال CPU والـ Memory والـ Network Card كلهم يتعاملون مع Bytes طب ازاي بقا احول اي حاجة ل Bytes فمثال ده من String ل Bytes فهنا يظهر بطل جديد Encoding 
Encoding converts characters into bytes and bytes back into characters. 
في ال Send & Receive ف كلمة Hello الـ UTF8 يحولها إلى 48 65 6C 6C 6F بالهيكس او 72 101 108 108 111 كديسمل أو

```
01001000
01100101
...
```
بالباينري. كلها نفس البيانات. 
## Unicode تم اختراعه ليشمل جميع لغات العالم.
العربي و الصيني و  الياباني و الروسي و الإيموجي و كل شيء. 
ال UTF8 وهو أشهر Encoding في العالم اليوم. 
تقريبًا كل:

- HTTP
- JSON
- REST API
- ASP.NET
- Linux
- Web
يعتمدون عليه أصبح Standard عالميًا ولهذا في C# غالبًا سنستخدم دائمًا `Encoding.UTF8` ازاي بقا نحول فعليا في الكود 
#EX 
string msg = "Hello Server";
لتحويلها إلى Bytes هنكتب `byte[] data = Encoding.UTF8.GetBytes(msg);` 
ال Encoding.UTF8 اختر طريقة الترميز و `GetBytes`() حول الـ String إلى Byte Array وهنا Array عشان الرسالة مش عبارة عن Byte واحدة هي مجموعة من ال Bytes ها فدلوقتي بقا عندنا message من ال Bytes نقدر دلوقتي نبعتها بقا عن طريق ال Network ولا ايه ف الآن جاء دور `NetworkStream` فلو كتبنا كدا دلوقتي 
`await stream.WriteAsync(data);`  

![[Pasted image 20260724090633.png]]
# معنى await
	ابعت البيانات أنا مش هقفّل البرنامج ولا هجمد الـ UI ولما تخلص ارجعلي وكمل من السطر اللي بعده. 
طب هل WriteAsync يضمن أن الـ Server قرأ الرسالة فلا ال WriteAsync  يعني فقط تم تسليم البيانات إلى نظام التشغيل لإرسالها عبر الاتصال أما هل وصلت للطرف الآخر وقرأها التطبيق؟ فده يعتمد على البروتوكول ومنطق برنامجك. في TCP هناك ضمان لوصول البيانات إلى الطرف الآخر أو حدوث خطأ في الاتصال، لكن ليس هناك ضمان أن التطبيق الآخر استدعى `ReadAsync()` بالفعل في تلك اللحظة 
فدلوقتي بقا المروض ال Server يعمل ايه يستقبل الرسالة دي بقا من خلال `ReadAsync()` الي موجودة في ال `NetworkStrea m` الي عنده 
![[Pasted image 20260724091201.png]]
ف اولا الـ Server هيستقبل إيه؟ أكيد مش String هيستقبل Bytes ايضا لأن الشبكة كلها مبنية على Bytes طب ال إذن ReadAsync ترجع إيه خلينا نبص على الـ Signature بتاعها
`ValueTask<int> ReadAsync(`
    `Memory<byte> buffer,`
    `CancellationToken cancellationToken = default);` 
مفيش String هو بيستقبل Bytes فقط السؤال المهم إحنا هنقرأ البيانات فين؟ مين هيخزنها؟ لازم يكون فيه مكان مؤقت في الذاكرة وده اسمه  Buffer وهو مساحة مؤقتة في الـ Memory تُستخدم لتخزين البيانات أثناء نقلها اكنه عامل شبة المخزن بيخزن البضاعة في مكان مؤقت حاليا ثم تنقل بقا البضاعة دي لمكان تاني تعمل فيها الي انت عايزو وهكذا في ال network البيانات أول ما توصل تتحط في Buffer وبعدين برنامجك يقرأها
to create buffer 
`byte[] buffer = new byte[1024];`
يعني احجز 1024 Byte في الـ RAM طب دور ReadAsync 
`int bytesRead = await stream.ReadAsync(buffer);` 
اقرأ البيانات القادمة من الشبكة وحطها في ال buffer دلوقتي طب هي ليه بنرجعها في Integer لان ال ReadAsync ترجع عدد ال Bytes وليس البيانات نفسها مثال Hello بعد UTF8 هتبقي عبارة عن 5 Bytes ف 
`bytesRead = 5;`
ممكن بردو خلي بالك استخدم `Encoding.UTF8.GetString(buffer)` بس هتلاقي في الآخر رموز غريبة أو Null Characters.
`string message = Encoding.UTF8.GetString( buffer, 0, bytesRead);`
اقرأ فقط عدد الـ Bytes اللي رجعتهم `ReadAsync`. 
![[Pasted image 20260724152238.png]]
ماذا يحدث لو مفيش بيانات؟ هيستنى لكن مش هيقف الـ UI لأنها Async.  
___________


