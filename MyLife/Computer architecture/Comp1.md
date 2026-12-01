يعني ايه اصلا Computer من اسمة يعني بعمل Compilation يعني ب Compute حاجة يعني بجمع او بحسب حاجة فانا ليه بعمل اصلا Computation حساب يعني عشان انا عايز ف الاخر Result صح 
- عملية ال Computation من غير Storage ماتمش اصلا حتي لو ال Storage دي عقلك عشان العملية بتبقي محتاجة مجموعة من الخطواط بترتيب وكل خطوة لازم اعملها علي حدا وكل خطوة كانت بتطلعلي output محتاج اخزنة في مكان ما عشان اقدر بعدها اشتغل عليه ف الخطواط الجاية 
![[Pasted image 20260104172604.png]]

الاجزاء الي بلاحمر دي بعتبرها ال machine بتاعتي هي ال data الي هتتخزن المفروض في Storage 
في نوع من ال Machine بنسمية mechanical Computer دي تقدر ت Compute حاجة واحدة وبتبقي Single purpose وببقي مقدرش اعدل في ال Configuration بتاعها ف الشكل ده من ال machine كان موجود طوال القرن ال 19 
### آلة الفرق (Difference Engine)

- دي أول آلة صمّمها.
    
- كانت **ميكانيكية بالكامل** (تروس، مسننات، أذرع).
    
- هدفها تحسب **جداول رياضية** (زي اللوغاريتمات) من غير أخطاء بشرية.
    
- بتشتغل بطريقة التكرار والفرق بين الأرقام.
    
- ما كانتش قابلة للبرمجة، يعني بتعمل نوع واحد من الحسابات بس.
### لآلة التحليلية (Analytical Engine) – الأهم ده كان اسم ال machine 

دي العبقرية الحقيقية 👇  
تصميمها قريب جدًا من الكمبيوتر الحديث.
![[Pasted image 20260112235627.png]]
ليس حساب شئ محدد فقط 

![[Pasted image 20260112235711.png]]

#### مكونات التصميم:

- **الـ Mill (المطحنة)**  
    👉 زي الـ CPU دلوقتي، مسؤولة عن العمليات الحسابية (جمع، طرح، ضرب، قسمة).
    
- **الـ Store (المخزن)**  
    👉 زي الذاكرة (RAM)، بتخزن الأرقام والنتايج.
    
- **Punch Cards (كروت مثقوبة)**  
    👉 مستوحاها من أنوال النسيج، ودي كانت وسيلة **البرمجة**.
    
- **وحدة تحكم**  
    👉 تنظم ترتيب تنفيذ العمليات.
    
- **وحدة إخراج**  
    👉 تطبع النتيجة على ورق.

### ليه ما اتنفّذش؟

- التكنولوجيا وقتها ما كانتش دقيقة كفاية.
- التمويل وقف.
- التعقيد الميكانيكي كان ضخم جدًا.
### مين Ada Lovelace؟
- كانت عالِمة رياضيات.
- اشتغلت مع تشارلز باباج.
- تُعتبر **أول مبرمِجة في التاريخ**.
### عملت إيه بالظبط؟
- كتبت **أول خوارزمية (Algorithm)** تتنفّذ على آلة.
- الخوارزمية كانت لحساب **أعداد برنولي**.
- كتبتها على شكل خطوات تتنفّذ باستخدام **Punch Cards**.

![[Pasted image 20260104183956.png]]

مشكلة طبعا الشغل ال Mechanical انه بطئ وفي Power وجهد وطاقة وهي اصلا بطيئة بشكل عام ف عشان كدا في الاربعينات بدأنت فترة ال Electronic Mechanical بس بردو كل ال Machine في ف وقت الاربعينات كانت Single purpose يعني موجودة بتعمل غرض واحد 
- اشهر machine اتعملت لعالم Alan Turing  
الـ **Relay** هو:
- مفتاح كهربا **كهروميكانيكي**
- بيشتغل بـ ON / OFF  يعني حالتين بس:  ✔️ شغال  ❌ مش شغال
- ![[Pasted image 20260104184951.png]]

قفلة الدايرة دي تعبر عن Instruction 

![[Pasted image 20260104185007.png]]

### الـ Relay في آلة Bombe
تورينج اشتغل في الحرب العالمية التانية على كسر شفرة **Enigma**.
- آلة **Bombe**:
    - كانت بتستخدم آلاف الـ Relays
    - كل Relay بيمثل احتمال (صح / غلط)
    - الآلة تجرب احتمالات كتير بسرعة كبيرة
 لما Relay يفتح أو يقفل → قرار منطقي   ال Relay = قرار  ,  مجموعة Relays = تفكير منطقي
ال **Relay** = الأساس الفيزيائي للـ 0 و 1

![[Pasted image 20260104193714.png]]


______________

## Transistor (1947) 
من اهم الاكتشافات الي ف البشرية 
الـ **Transistor** مش مجرد قطعة إلكترونية…  
ده **أهم اختراع في تاريخ البشر بعد النار والكهربا**.
بدونه:
- ❌ مفيش Computer
- ❌ مفيش Smartphone
- ❌ مفيش Internet
- ❌ مفيش AI
- ❌ مفيش CPU / RAM / GPU

واللي يخض أكتر؟  
👉 **كل حاجة رقمية حواليك شغالة بمليارات Transistors**  
CPU واحد ممكن فيه **+50 Billion Transistors** 😳
Transistor = Electronic Switch بيشتغل بالكهرباء 
ومن هنا اتولد ال Binary , Logic gates , Computer Architecture ,CPU , OS , All Software 

قبل الترانزستور كان فيه حاجة اسمها:

> **Vacuum Tubes** انبوبات فيكم 
  tube => انبوب 
- حجمها كبير     بتسخن جدًا   ,  بتستهلك كهربا عالية  ,  بتبوظ بسرعة ,  بطيئة نسبيًا
👈 أول كمبيوتر (ENIAC – 1945):
- كان فيه ~18,000 Vacuum Tubes 
- كان بياخد أوضة كاملة
- وكان بيقع كل شوية عشان Tube تحترق

العالم كان محتاج:     **Small – Fast – Reliable – Cheap Electronic Switch**

ومن هنا بدأ التفكير في  **Solid-State Device**  
يعني: جهاز يشتغل من غير فراغ ولا أجزاء بتسخن.

الي اخترعوا ال Transistor هما 
العلماء:

- **John Bardeen**
- **Walter Brattain**
- **William Shockley**
في معمل سنة   **1947** – Bell Labs 🇺🇸  (ATNT)
اخترعوا أول **Point-Contact Transistor**

🎖️ خدوا **Nobel Prize in Physics (1956)**

> كلمة **Transistor** جاية من:  
> **Transfer + Resistor**
> Resistor => المقاوم 

![[Pasted image 20260112212546.png]]
**الترانزستور** هو مبني علي فكرة ال Atom 
> **Atom = أصغر وحدة للمادة** 
> مكوّنة من:

- **Nucleus** (Protons + Neutrons)
- **Electrons** بتلف حوالين النواة
 المهم هنا:  
👉 **Electrons** هي اللي بتعمل **الكهربا**.
والالكترون حركة محكومة بالطاقة ها 
وال Semiconductor الي هو عندة Valence Electrons الكترونات تكافئ في اخر level له 4 في مش حرة ولا محبوسة وتسمي حتي اشباة موصلات 
فانت عندك 
Semiconductor Basics (Quick Refresh) , Silicon (Si) 
ليه Silicon؟
- مش موصل قوي (Conductor)
- مش عازل (Insulator)
- حاجة في النص → **Semiconductor**
وده اللي يخليه يتحكم في الكهربا بدل ما يسيبها تجري وخلاص.
### Doping (الكلمة السحرية) المنشطات

إحنا بنضيف شوائب محسوبة للسيليكون:
#### 🔹 N-Type

- زيادة **Electrons**
- بنضيف عناصر زي **Phosphorus**

#### 🔹 P-Type

- نقص Electrons (Holes)
- بنضيف **Boron**

من هنا اتولد:  > **PN Junction** تقاطع 

### Type of Transistor 
#### BJT (Bipolar Junction Transistor)
#### (الأهم 🔥): MOSFET  **Metal–Oxide–Semiconductor Field-Effect Transistor** (1959)
ده **قلب الكمبيوتر الحديث**.  عملة محمد عطالله وده الاساس الي اتبني عليه ال Micro Process 
#### أطرافه:

- **Gate** ايدك علي الحنفية 
    
- **Source** خزان الماية
    
- **Drain** المخرج ايل بيخرج الماء 
بقا بيتشغل بال Voltage مش ال Current وده ادي الي استهلاك طاقة اقل وتحكم ادق ومناسب انه يبقي حجمة اصغر 
AND Gate => مجموعة ترانزيستور 
## الترانزستور جوه الكمبيوتر فين؟

### CPU
- كل Instruction = ملايين عمليات ON/OFF
- ال Clock Speed = مليارات Switching في الثانية 
زمان كان الناس بتشتغل بكشل Manual عشان يشغلوا ال Program كان ال Operator هو شخص لكن الان انت خليت ال Operator هو Program او Software ف عشان كدا سمي ب Operating System 
افتكر دايما ان ال CPU مايقدرش يعمل غير وظيفة واحدة في وقت معين حتي لو الوقت ده اقل من ثانية وده الاغلب طبعا 
OS in Memory or RAM an loading  & Running all the time 
OS => manage memory & manage Priority for Programs running in CPU 
OS => Manage Hardware 

abacus => المعداد 
 ال The Astrolabe =>  مكن ال Ships من حساب خطوط العرض الي هي latitude 

> جهاز فلكي قديم  
> بيستخدم مواقع النجوم والشمس  
> علشان:
- معرفة الوقت ⏰
- تحديد الاتجاهات 🧭
- حساب خط العرض 🌍
- فهم حركة السماء ⭐

The Slide Rule (المسطرة الحسابة )=> assisting مساعدة في 
==> **multiplication &  division**
Human labour becomes abridge => يصبح العمل البشري مختصراً 

![[Pasted image 20260112234306.png]]
اول جهاز اتعمل قادر يعمل ال 4 عمليات الحسابية 

whenever a gear => كلما العتاد 


![[Pasted image 20260112234649.png]]
the first machine Could do all four of these Operations 
unfortunately => للاسف او لسوء الحظ 
approximate => تقريبي 
primitive => بدائية 
punched out to represent data  => تم تثقيبها لتمثيل البيانات 




