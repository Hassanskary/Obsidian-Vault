### Computer System Structure 
هنبدأ نشوف ايه ال Communication الي بيحصل بين ال Devices بتاعت ال Hardware الي هما ال CPU & I/O Devices & Memory 
![[Pasted image 20260128071759.png]]

ال CPU هو الي مسئول عن ال Execution Concurrently لل apps 
	ال CPU & Memory & I/O ال 3 مابينهم مجموعة من ال Buses عشان يحصل بينهم Communication
وال 3 دول بيتنقل مابينهم ال data فوارد ان ال CPU & I/O واكثر من Device اخر كلهم في نفس الوقت عايزين ي Access Memory سواء بقا بي store data or restore 
ف ال CPU وال I/O هما ال 2 مثلا عايزين يعملوا W/R في نفس اللحظة علي مستوي ال Hardware ف ال Memory هتشتغل مع مين في ال 2 طيب ف عشان كدا كنا محتاجين نحط Layer زيادة مابين ال Main Memory (RAM) ومابين ال CPU & I/O Devices فهي ال __Memory Management Unit or Memory Controller__ ف مسئوليتة انه هينظم مرور ال data سواء عن طريق ال CPU Or I/O الي رايحين لل Memory 

![[Pasted image 20260128073619.png]]

الحقيقة ان المفروض يبقي في Communication بين ال CPU & I/O Devices بس لما نكلم علي ال I/O في معلومة ناقصة شوية ليه لان احنا بنقول كدا في Channels or Buses هتمشي فيها ال data من ال I/O device او العكس طب السؤال هما اصلا مجرد مجموعة من ال hardware مش physically attach for Computer 
يعني ال Mouse & Keyboard & Printer فانا ممكن اشيلهم ف اي لحظة صح لانهم I/O مش في ال Motherboard فاهمني ف الحقيقة بقا انهم اصلا مش بيكلموا بشكل مباشر مع ال CPU او ال RAM فبردو في layer في النص مابين ال CPU من نحيه ومابين ال I/O واسمها __device Control__ فهي Hardware واقف ك Interface مابين ال I/O Devices من ناحيه ومابين ال Memory & CPU من ناحية ف ممكن يكون ايه بردو بشكل Physically ممكن السوكيت بتاعت ال Keyboard or mouse الي انت بتحط فيها ال USB بتاع ال Mouse او ال Keyboard or any فدي تسمي Device Controller فهو واقف في النص مابين ال CPU & I/O Devices فبالتالي اي Data رايحة او جاية من ال I/O لل Memory او العكس ف هتعدي علي ال Device Controller 

- ال Memory management هي عبارة عن hardware Physically موجود ها مش حاجة Software غهي layer موجودة مابين ال RAM من ناحيه و CPU & I/O من ناحية اخري 
حتي كمان ال I/O زي ال WIFI & Bluetooth الي هما مش حاجة Physical اهو ولكن بردو بيرتبطوا ب Device Controller ك Hardware هو Device فعلا attach بال motherboard or hardware فهو دايما حاجة Physical 
فلازم اي I/O Device مهما كان هو حاجة Physical ولا لا لازم يبقالوا Device Controller بتاعة واقف في النص مابين ال I/O الخارجي ده و ال Computer System من الناحية الاخري الي هما ال CPU & RAM 
حتي ال Second storage نعتبرها I/O Device ف اكيد بردو هيبقالها Device Controller 

![[Pasted image 20260131131335.png]]

![[Pasted image 20260131131410.png]]
كل نوع من ال Device Controller مسئول عن نوع من انواع ال Devices 
فهنا مش قصدنا انه مثلا السوكيت بتاع ال USB الي في ال Motherboard يبقي مسئول علي Keyboard بس مثلا لا هو كدا مسئول عن اي device خارجي بيشتغل بال USB سواء بقا فلاشة او Mouse or Keyboard وهكذا 
بردو من ضمن مسئوليات ال Device controller انه بيعمل ايه هياخذ ال data من ال Input device ,يحطها في ال memory و هياخد data من ال RAM و يبعتها لل input device فعشان كدا اي Device Controller في الدنيا محتاج يبقي فيه مساحة تخزنية صغيرة يخزن فيها الdata دي الي بياخدها عشان ينقلها من مكان لمكان وبنقول عليها Local Buffer فدي مساحة تخزنية مؤقتة 
  I/O Device    <==>    Device Controller (Local Buffer)  <==>   data  <==>  RAM 
  طب ليه ماوصلناش علطول ومحتاجين ال Local buffer ده عشان افرض انت عايز تنقل data لل memory وحد بالفعل بيعمل ده دلوقتي في نفس الوقت الي انت عايز ت Write فيها ف ال RAM هتقولك استني اكيد لا مش Logic هتتخزن في ال Local Buffer لغاية ما تبقي فاضية ال RAM وتاخد ال Data 
  
  
  ![[Pasted image 20260131133005.png]]
  ثم الي ال I/O device الي برا سواء هو كان بي Read or Write data من ال Local buffer الي هو بداخل ال Device Controller الي جايبلك ال data لساعدتك من ال RAM 
  هل ال OS شغال طول الوقت مدام هو الي بيوفرك ال Environment الي تشتغل عليها و دايما ال Kernel في ال memory وبتاع فهل هو شغال طوال الوقت فعلا ولا بيجي عليه وقت مش شغال طوال مانا فاتح الجهاز 
  لو انا عندي Single core فرضا ف اتفقنا ان ال CPU مش هيقدر ينفذ اكثر من Instruction واحدة at a time ده معناه ان مافيش غير process واحدة هي الي شغالة في ال CPU at a time في اللحظة دي طب ال Process دي ي User Process يعني app او System process (OS) 
  فلو مشينا علي الفرضية انه دايما شغال ودي معناها ان علطول علي ال CPU وبينفذ Instructions مش انه في ال Memory وخلاص ف كدا ال CPU مش هيقدر Execute اي حاجة تاني من ال User Process or  apps الي انت عايز تشغلها علي الجهاز 
  ف ك Logic مستحيل يبقي ال OS دايما شغال فالبشكل ده مافيش حاجة اسمها ال OS شغال علطول ها لانه لو شغال علطول كدا مش هيبقي في حد غيره شغال ومش هقدر اشغل اي حاجة اخري غيرو ها ف ركز ينجم
   
  - _ف الفيصل في الموضوع لو مافيش اي app شغال ال CPU مش هيبقي شغال اصلا_ ف اعتبرة زي العقل لو مش لاقي حاجة تفكر فيها ف هتقف مش هتعمل حاجة بس ال CPU مش بيفكر من نفسه انت الي بتقولو يفكر ازاي او يشتغل ازاي ها 
  ممكن يبقي في apps شغالة في ال Background مالهاش interface زي البرامج بتاعت الفيروسات مثلا كدا 
  فف الحالة دي اكيد ال CPU هيبقي شغال 
وكمانطقية اكثر لو مافيش apps شغالة خالص اصلا ال OS هيروح لل CPU يشتغل عشان يعمل ايه ؟؟ هو اصلا بيشتغل عشان يساعد ال apps انها تشتغل او تعمل I/O Device يعمل switch مابينهم كدا طب دلوقتي اصلا مافيش حاجة شغالة هيروح CPU ينيل ايه ي اخي

 brunt out => العبء الأكبر 
 دانا عايز اصدمك واقولك ايه كمان ان كل ما كتر الوقت الي فيه بيشتغل ال OS علي ال CPU كل ما ادي الي Performance اقل للجهاز 
 يعني احسن system في الدنيا ان ال OS يشتغل فترة صغيرة علي ال CPU ويطلع وخلي ال apps الاخري انها تشتغل اكثر وده ك logic صح طبعا لو فكرت فيها اني لما اخلي ال OS يشتغل فترة اكبر علي ال CPU ده هيأدي الي ال apps مش شغالة وال Performance هتقل اكيد 
 لان ال OS مش هو الي بينفذ ال apps هو بيوفرك البيئة الي من خلالها تقدر تشتغل 
 انت بس عشان سرعة ال Switching بتاعت ال apps او ال Process ومنهم ال OS هو يعتبر Process اصلا ف عشان بيحصل بينهم Switching بسرعة جدا انهم يشتغلوا علي ال CPU ف بتحس ان كله شغال Parallel وال OS شغال علطول ولكن فعليا هما بيشتغلوا ورا بعض وال OS مش بيشتغل علطول بس 
 اي Process ماتقدرش تكلم اي input / Output مباشرة فلازم تكلم ال OS عشان يساعدها ف ده فكدا كدا هتعدي علي ال OS لو عوزت تعمل I/O device 
 طب دلوقتي لو الي بيحصل ان ال OS بيودي ال Process لل CPU عشان تشتغل هي عليه وهو يروح لل Memory وينام موقتا مثلا ف ايه الي يمنع ال Process دي دلوقتي انها ت Control علي ال CPU وتفضل هي الي شغالة فقط ع طول وماتشغلش اي Process اخري منهم ال OS او بردو اي الي يمنع ال Process دي انها تكلم I/O devices علطول من غير ماتستعين بال OS لانه نايم دلوقتي وبردو ايه الي يمنعك انك ماتخدش مساحه اوسع في ال Memory بالمنطق كدا الكلام تحسه صح 
 لكن الحقيقة لو حاولت تعمل كدا  اي حاجة من الي قولناهم فوق هتلاقي ال OS بيمنعك طب ازاي وهو اصلا مش شغال 
 الحقيقة عشان يقدر ال OS يعمل كدا وهو مش شغال ف مش هيعمل ده لوحدة اكيد هيستعين بحد 
 وهو ال Hardware ف هو هيستعين بيه في انه يكتشف لو في process جوا ال CPU بتعمل مشكلة وبناءً عليه يبدأ يحل المشكلة دي 
 مثلا في Process شغالة الان في ال CPU وحاولت تعمل Access لمكان في ال Memory مش بتاعها يعني حاولت ت Access مكان تبع process اخري ف مين الي هيكتشف ده هل ال OS ف لا ليه لانه نايم الان مش بيعمل حاجة طب مين الي هيكتشف ده هو ال Memory Controller or Memory management unit الي هو ال Hardware يعني هنشوف ازاي بيكتشف ده بعدين واكن المهم انه هو الي هيقدر يكتشف حاجة زي دي وهيروح يصحي ال OS عشان يبدأ يتصرف يعني يشغله طب ازاي بانه هيرسله Signal كهربا تتبعتله 
 ودي في الحالة دي بنسميها _Interrupt_ 
 ف ال Interrupt هو Signal sent to the CPU ف الي هيحصل ساعتها ان ال CPU هيوقف تنفيذ ال Process الي كانت شغالة وبتحاول تعمل حاجة غلط وهينقل ال Execution ل OS وبالخص Process معينة يعني تبع ال OS اسمها interrupt service routine يعني شوية instruction هيتنفذوا لما ال interrupt الفلاني يحصل ففي طبعا انواع كتير من ال interrupt علي حسب بقا النوع الي جي لل CPU او ال Signal لل CPU ف ال Processor هيروح ي Execute شوية كود تبع ال OS ف شوية الكود دول بنسميهم __interrupt serve routine__ 
في المجمل في نوعين من ال Interrupt وهما 
- Hardware Interrupt 
يعني في interrupt حصل عشان في Hardware هو الي بعت ال Signals فمثلا انا بحرك الماوس علي الشاشة ده اسمه ايه Hardware interrupt 
ف هيبعت Interrupt من ال Device Controller الي ال CPU عشان يصحي ال OS ويقولوا الحق ده ال End User حرك الماوس ف ساعاتها ال OS هينفذ شوية الكود الي بيخليه يمسح الماوس من المكان الي كان فيه ويبدا يرسمة في الحتة الجديدة او بقا كتابة حاجة في ال Keyboard او ركب USB في الجهاز كل دول Hardware Interrupt 
- Software Interrupt (System calls) 
زي لما تكون عايز ت Access مكان مش بتاعك في ال Memory او تعمل Invalid Arithmetic operation زي القسمة علي صفر مثلا ف ساعتها هيحصل Interrupt من ال CPU لل OS عشان يقولو الحق يعم 

![[Pasted image 20260224235558.png]]

ممكن بقا اصلا نوع اخر من ال Software interrupt يكون حاجة Valid عادي يبقي System call يعني ايه بردو يعني Request من ال app بتاعك ل OS عشان تنفذ حاجة معينة 
بشكل ده نقدر نفهم ايه ان ال OS لحد الان مش بيشتغل غير لما يحصل Interrupt بانواعة بقا فبناءً عليه هنقول علي ال OS انه 
![[Pasted image 20260224235932.png]]
يعني الي بيشغله ال interrupt 
وكل ما قل فترة شغل ال OS كل ما ده اكيد كان احسن وانه مظبطلك الدنيا علي الاخر ف نتيجة ده انت مش محتاجة ف اي حاجة 
interrupt driven => مقاطعة مدفوعة 
ف عايزك تقتنع ان ال OS هو مش بيشتغل من تلقاء نفسه لو ماطلبش منه حاجة فهو هيشتغل ليه ؟ 
طب ال Follow بقا بتاع ال interrupt بيحصل ازاي تعالي نشوف 
وقفنا عند 12 دقيقة 

___________________

  
  