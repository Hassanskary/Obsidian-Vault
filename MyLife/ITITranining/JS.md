- `var`: قديم، له scope أوسع (function scope) وبيعمل hoisting.
بيتعملها hosting 
اقدر استخدم المتغير برا ال scope الي هو فيه عادي عشان كدا اسمها function scope دي عادي ليها re assignment اني اغير في ال value عادي 
في حاجة اخري بقا اسمها ايه re decalration يعني مثلا انا معرف a=10 ف عايز اعمل ده تاني بس بقيمة مختلفة انا بعرفة مرة كمان مش بغير ال value ها 
    
- `let`: حديث، block scope، ممكن يتغير.
مش بيتعملها hosting خالص دي عبارة عن block scope ماقدرش استخدمها برا ال block of code الي هي فيه او ال fun الي هي متعرفه فيه يعني دي بردو زي ال var اني اقدر اغير في ال value بتاعتها 
    
- `const`: حديث، block scope، لكن ما بيتغيرش.
دي بيتعملها Hosting بس بحدود يعني دي بردو block scope شبة ال let ولكن بقا مقدرش اغير ال value الي وخداها 
### 2. What is hoisting?

**العربي:** رفع تعريف المتغيرات والدوال لأعلى الـ scope قبل التنفيذ، لكن القيم تفضل undefined لحد ما نوصل للسطر.  
**English:** Hoisting is moving declarations (variables/functions) to the top of their scope before execution.
هرفع المتغيرات  الي ب var بس وال fun  بيرفعهم لل level عالي خالص باتني اقدر استدعيهم او اعملهم call قبل ما اعرفهم اصلا يعني ممكن اطبع x اصلا من قبل ما اعرفه 
يعني اصلا ممكن اكتب print x واصلا x مش متعرف غير تحت ونفس الكلام اعمل call ل fun في سطر 3 مثلا وهي وتعريفها وال scope بتاعها اصلا تحت سطر 3 ف ده دور ال hosting بقا وخلي بالك في arrow fun  مش بيتعملها Hosting 
ده بيحصل ازاي الاول ال compiler بيعدي علي ال program كله ثم يشوف ايه الي هيعمله hosting وايه لا ثم بقا يبدأ من الاول تاني ويعمل execution  
### 3. Difference between `==` and `===`?

**العربي:**

- `==`: بيقارن مع التحويل التلقائي للنوع (type coercion). يعني بيركز علي data الي مخزنة فقط زي مثلا 5 و '5' طب دي char ودي int لا مانا بركز علي ال data مش ال type
    
- `===`: بيقارن من غير تحويل (strict equality). هنا بقا بيقارن ال value مع ال type 



**English:**

- `==`: compares with type conversion.
    
- `===`: compares without type conversion (strict).


- `undefined`: متغير اتعرف لكن ماخدش قيمة.
    
- `null`: قيمة مقصودة فاضية (nothing).
    

**English:**

- `undefined`: variable declared but not assigned.
- `null`: intentional empty value.

### 4. What is closure?
**العربي:** دالة بتحتفظ بالـ scope بتاعها حتى بعد انتهاء تنفيذ الدالة الأب.
even after the outer function has finished.
تخيل معايا:

- عندك دالة كبيرة (الأب). جواها في متغير اسمه `x`.
    
- جواها كمان دالة صغيرة (الابن).
    
- الطبيعي لما الدالة الكبيرة تخلص، المتغير `x` يختفي.
    

لكن لما الدالة الصغيرة "الابن" تستخدم المتغير `x`، **JavaScript مش بينساه**.  
هو بيحتفظ بيه مخصوص عشان الدالة الصغيرة تعرف توصله حتى بعد ما الكبيرة خلصت.

---

📌 مثال صغير:

`function parent() {` 
`let x = 10;`    
`function child() {`
`console.log(x); // يقدر يشوف x` 
`}`  
`return child;`
`}`  
`let fn = parent();`
`fn(); // هيطبع 10`

### 6. What is the difference between synchronous and asynchronous in JS?
**العربي:**

- synchronous: الكود بيتنفذ سطر ورا التاني.
    
- asynchronous: ممكن يستنى (callbacks, promises, async/await) من غير ما يوقف الباقي.
    

**English:**

- synchronous: executes line by line.
    
- asynchronous: allows waiting tasks (callbacks, promises, async/await) without blocking

## 1️⃣ يعني إيه **Synchronous**؟

تخيل عندك **طابور عيش** 🍞:

- كل واحد لازم يستنى اللي قبله يخلص وياخد عيشه.
    
- مفيش حد بيتجاوز.
    
- لو في واحد واقف بياخد وقت طويل، الطابور كله واقف وراه.
    

📌 في الكود:

`console.log("1"); console.log("2"); console.log("3");`

النتيجة:

`1 2 3`
يعني كدا  كل fun او line من الكود بيتسني ال قبلة يخلص عشان هو يتنفذ وهكذا 

## يعني إيه **Asynchronous**؟

تخيل عندك **مطعم** 🍔:

- إنت طلبت بيتزا.
    
- الشيف قالك: "تمام، استنى 20 دقيقة".
    
- هل هتفضل واقف مش بتعمل حاجة؟ لا، هتروح تقعد على الطربيزة، تشرب عصير، تكلم صاحبك…
    
- لما البيتزا تخلص، الجرسون يندهلك ويجيبها.
    

📌 في الكود:

`console.log("Start");  
`setTimeout(() => {`   
`console.log("Pizza ready!");`
`}, 2000);`

`console.log("End");`

النتيجة:

`Start End Pizza ready!` 
لاحظ: "End" ظهر قبل "Pizza ready"  
ليه؟ لإن الـ JS قال: "أوكي، خليني أسيب البيتزا تتحضر في الخلفية، وأكمل باقي الكود".
- JavaScript عندها **Main Thread** (الطابور الأساسي). 
- - لو لقت حاجة تقيلة أو بتاخد وقت (زي طلب API أو setTimeout)، تديها للـ Browser أو Node (كأنها شيف تاني). 
- - ولما المهمة تخلص، تتحط في **طابور الانتظار (Queue)**.
    
- الـ Event Loop يفضل يبص: "يا ترى الطابور الأساسي فاضي؟"
    
    - لو فاضي → يدخل المهمة الجاهزة.
        
    - لو مش فاضي → يستنى.
- **Callbacks:** لما تدّي دالة تتنفذ بعد ما الحاجة تخلص. 
- **Promises:** طريقة أوضح تقولك العملية خلصت بنجاح أو فشل.
`لما اكتب هنا كلمة   let data = await response.json();` 
فهو بيوقف تنفيذ باقي ال fun وتقف عند السطر ده لغاية ما تنفذ او تاخد القمية الي عايزاها لكن برا بقا ال بعى دي في اكواد عادي بتتنفذ 
- `await fetch(...)`: هنا بيوقف الدالة دي **بس** (مش كل البرنامج) لحد ما يجيب البيانات.
-  باقي الكود برا الدالة شغال عادي. 

### 7. What are promises?

**العربي:** object بيمثل عملية غير متزامنة (async) ممكن ترجع نتيجة في المستقبل (success أو error).  
**English:** A Promise is an object representing an async operation that may complete with success or failure
- الإيصال ده هو **الوعد – Promise**: ورقة بتقولك “لسّه مفيش بيتزا دلوقتي، بس هتيجي”.
    
- للـ Promise تلات حالات:
    
    1. **pending**: لسه مخلّصتش (البيتزا في الفرن).
        
    2. **fulfilled (resolved)**: خلصت بنجاح (البيتزا جاهزة). then 
        
    3. **rejected**: حصلت مشكلة (الفرن عطلان).  catch 
        

المهم: **الحالة بعد ما تستقر (fulfilled/rejected) بتبقى نهائية**.

## ليه بنستخدم Promise؟

- عشان نهرب من **Callback Hell** (تشابك كولباكات جوّه بعض).
    
- نركّب عمليات غير متزامنة فوق بعض بسهولة (سلاسل then، أو async/await).
    
- إدارة الأخطاء بشكل واضح بـ `.catch()` أو `try/catch` مع `async/await`.
    

---

## إزاي ترد باختصار في الإنترفيو (عربي + إنجليزي)

**العربي (سريع ودقيق):**

- الـ **Promise** كائن بيمثل عملية غير متزامنة ليها حالات: `pending → fulfilled/rejected`.
    
- بيسهّل تركيب الـ async operations وتجنّب callback hell.
    
- بنتعامل مع النتيجة بـ `.then/.catch/.finally` أو `async/await`.
    
- Callbacks بتت schedule في **microtask queue** فبتتنفّذ أسرع من الـ timers.
    

**English (crisp):**

- A **Promise** is an object representing an async operation with states: `pending → fulfilled/rejected`.
    
- It avoids callback hell and enables composition.
    
- Consume with `.then/.catch/.finally` or `async/await`.
    
- Promise callbacks run in the **microtask queue** (before macrotasks like `setTimeout`).


## Callback يعني إيه؟
هي fun ببصيها كبراميتر ل fun اخري ف ال fun الاخري بتتنفذ لما الاولي تخلص او يحصل event معين 
ببساطة:

- **Callback** = "دالة بتتبعت كـ باراميتر لدالة تانية، ولما المهمة تخلص، بتنادي عليها."
    
- زي لما تقول لصحابك: "لما تخلص الامتحان، كلمني" → المكالمة هنا هي الـ callback.
    `function greet(name, callback) {`
  `console.log("Hello " + name);`
  `callback(); // ← ده الكولباك بيتنفذ بعد ما الـ greet تخلص`
`}`

`greet("Hassan", function() {`
  `console.log("This is a callback!");`
`});`

## طب إيه هو Callback Hell؟

ده بيحصل لما يكون عندك **عمليات غير متزامنة كتيرة (async)** محتاجين يتنفذوا واحد ورا التاني.  
فتلاقي نفسك عامل **كولباك جوّه كولباك جوّه كولباك...** والكود شكله زي **هرم/سلم متعكّب** صعب يتقرأ ويتصان و الموضوع هيخش ف cycle كدا 

`getUser(function(user) {`
  `getPosts(user.id, function(posts) {`
    `getComments(posts[0].id, function(comments) {`
      `console.log("Done!", comments);`
    `});`
  `});`
`});`
شايف التداخل؟ 👀 ده اسمه **Callback Hell** (الناس بتسميه "Pyramid of Doom").
## 📌 إمتى بيحصل؟

- لما عندك تسلسل طويل من المهام **async** (زي API calls، قراءة ملفات، أو setTimeout).
    
- وكل مهمة معتمدة على نتيجة اللي قبلها.
    
- وانت كاتبهم كلهم بكولباكات متداخلة.
## 📌 إزاي تجاوب في الإنترفيو (قصير ومباشر):
- الكولباك = دالة بتمررها لدالة تانية عشان تتنفذ بعد ما المهمة تخلص.
-  A callback is a function passed to another function to be executed later.
-  الكولباك هيل = لما يبقى عندنا كولباكات كتيرة متداخلة بشكل يخلي الكود معقّد وصعب الصيانة.
-  Callback hell happens when many async callbacks are nested, making the code hard to read/maintain.
-  Solution: use Promises or Async/Await. 

`task1(function(result1) {`
  `task2(result1, function(result2) {`
    `task3(result2, function(result3) {`
      `task4(result3, function(final) {`
        `console.log("Done:", final);`
      `});`
    `});`
  `});`
`});`
الكود متداخل و nested و الي هو بقا ايه fun تاخد fun ك براميتر تنفذها وبتاع 
## ✅ إزاي الـ Promise بيحلها؟

- الـ **Promise** بيسمحلك تكتب نفس العمليات بس **سطر ورا سطر** بدل ما تعشّش دوال.
    
- بتستخدم `.then()` عشان تمشي خطوة بخطوة، و`.catch()` للأخطاء.
    
`task1()`
  `.then(result1 => task2(result1))`
  `.then(result2 => task3(result2))`
  `.then(result3 => task4(result3))`
  `.then(final => console.log("Done:", final))`
  `.catch(err => console.error("Error:", err));`
## ✅ طب والـ async/await؟
- بيخلي الكود شكله **شبه الكود العادي (synchronous)** بس هو في الحقيقة async.
- `async function runTasks() {`
  `try {`
    `const result1 = await task1();`
    `const result2 = await task2(result1);`
    `const result3 = await task3(result2);`
    `const final = await task4(result3);`
    `console.log("Done:", final);`
  `} catch (err) {`
    `console.error("Error:", err);`
  `}`
`}`

`runTasks();`
ده أسهل للقراءة، وكأنه خطوات عادية:

1. استنى `task1` → خزن النتيجة.
    
2. ابعتها لـ `task2`.
    
3. وهكذا...
- الـ Promise بتحل مشكلة Callback Hell عن طريق chaining بـ `.then` و `.catch`.
- - الـ async/await هي طريقة أبسط وأوضح مبنية فوق الـ Promise، بتخلي الكود شكله متسلسل زي الكود العادي.


## 🌀 الأول: إيه الفرق بين **var / let / const**؟

1. **var** (القديم):
    
    - بيتعرّف في **function scope** (مش block).
        
    - ممكن تعرّفه أكتر من مرة.
        
    - بيعمل **hoisting** (يتشال لفوق).
        
    - عشان كده بقينا نادرًا نستخدمه دلوقتي.
        
2. **let** (الجديد):
    
    - بيتعرّف في **block scope** (يعني جواه أقواس `{ }`).
        
    - ينفع تغيّر قيمته بعد التعريف.
        
    - هو الأكثر استخدامًا لو القيمة هتتغير.
        
3. **const** (الثابت):
    
    - زي **let** في الـ block scope.
        
    - بس لازم **تدي قيمة أول ما تعرّفه**.
        
    - وما ينفعش تغيّر المرجع (reference).
        

📌 مثال صغير:

`let age = 20; age = 21; // ✅ ينفع  const name = "Hassan"; name = "Ali"; // ❌ Error`

لكن خد بالك 👀: لو الـ `const` بيمسك **object أو array**، ينفع تغيّر اللي جواه، مش نفس المرجع:

`const person = { name: "Hassan" }; person.name = "Ali"; // ✅ ينفع person = { name: "Omar" }; // ❌ Error (تغيير المرجع)`

---

## 🎯 إجابة الإنترفيو (قصيرة ومرتبة):

**العربي:**

- زمان كنا بنستخدم `var`، لكن دلوقتي بنستخدم `let` و `const`.
    
- `let` للقيم اللي ممكن تتغير.
    
- `const` للقيم الثابتة أو المراجع اللي مش هتتغير.
    
- الأفضل تبدأ بـ `const`، ولو هتغير القيمة تستخدم `let`.
    

**English:**

- `var` is function-scoped and outdated.
    
- `let` is block-scoped and allows reassignment.
    
- `const` is also block-scoped but cannot be reassigned (though object contents can change).
    
- Best practice: use `const` by default, use `let` only when you need to reassign.
    

---

### 8. What is the event loop in JS?
**العربي:** آلية بتخلي JS يتعامل مع العمليات غير المتزامنة (async) زي timers و API calls.  
**English:** The event loop manages async operations in JS, handling callbacks, promises, and tasks

فهو بعتبرة Manager كدا بياخد اي حاجة sync يبعتها ل loop api  وهو بياخد القيمة من ال call stack والكود مكمل عادي واول ما ال loop api يخلص ف القيمة الراجعة دي هتتخزن في ال queue اول بقا ما ال event loop يلاقي ال call stcak فاضي ياخد القيم الراجعة دي من ال queue ويرميها لل call stack 
ف بحتصار هو manager كدا ينظم العمليات ياخد الحاجة الي بتاخد وقت ف التنفيذ يديها لل بينفذها ويكمل باقي الكود عادي وهي تتحزن ف مكان موقت الي هو ال queue عادي لغاية ما الحاجة دي تتنفذ ويرجعها عشان تكمل تنفيذ في ال call stack 
## بطريقة عامية:

تخيّل معايا إن **JavaScript** زي _مطعم فيه شيف واحد بس_ (single-threaded).

- عنده **قائمة طلبات** (الكود بتاعك).
    
- الشيف بيشتغل بالترتيب: طبق ورا التاني (ده الـ **Call Stack**).
    
- لكن في طلبات بتاخد وقت طويل (زي تسوية لحم أو انتظار دليفري = عمليات async).
    

لو الشيف وقف يستنى اللحمة تستوي → باقي الزباين هيمشوا (ده اسمه **blocking**).  
فـ المطعم عنده **مساعد (Web APIs)** يقول للشيف:  
"سيب اللحمة عندي، ولما تستوي هندهالك."

لما اللحمة تجهز → المساعد يحطها في **طابور (Callback Queue)**.  
وبعدين **الـ Event Loop** بيلف ويسأل:  
"يا شيف، خلصت اللي في إيدك؟"

- لو آه → يديك الطلب الجاهز من الطابور.
    
- لو لأ → يستنى لحد ما تفضى
`console.log("1");`

`setTimeout(() => {`
  `console.log("2");`
`}, 1000);`

`console.log("3");`
### إيه اللي هيحصل؟

1. الشيف يطبع `1`.
    
2. يشوف `setTimeout` → يقول للمساعد (Web API): "جهزلي ده بعد ثانية".
    
3. الشيف يكمل ويطبع `3`.
    
4. بعد ثانية، المساعد يحط الكولباك في الطابور.
    
5. الـ Event Loop يلاقي الشيف خلص، يديه الكولباك.
    
6. في الآخر يطبع `2`.
    
- الـ Event Loop هو الآلية اللي بتخلي JavaScript (مع إنها single-threaded) تعرف تتعامل مع العمليات غير المتزامنة.
    
- بيشتغل إنه ينفذ الكود العادي الأول (call stack)، وبعد ما يفضى يجيب الكولباكات الجاهزة من الطابور (callback queue) وينفذها.

### 9. Difference between `call`, `apply`, and `bind`?



الثلاثة (call, apply, bind) بيعملوا حاجة شبه بعض:

- بيخلوك **تغير الـ this** جوه الفنكشن.
    
- وتقدر تمرر arguments (برامترز) للفنكشن.
    

لكن الفرق بينهم في **إزاي بيتعاملوا مع البرامترز** و **إمتى بيتنفذوا**.

### 1. **call**

- بيشغّل الفنكشن **على طول**.
    
- بتمرر البرامترز **واحد واحد**.
- `function greet(greeting, name) {`
  `console.log(greeting + " " + name);`
`}`

`greet.call(null, "Hello", "Hassan");` 
`// Hello Hassan`

### 2. **apply**

- شبه **call** بالظبط.
    
- الفرق: البرامترز بتتبعت في **Array**.
- `greet.apply(null, ["Hi", "Omar"]);` 
`// Hi Omar`

### 3. **bind**

- مش بيشغّل الفنكشن على طول.
    
- بيرجعلك **نسخة جديدة من الفنكشن** مربوطه بالـ this اللي إنت اخترته.
    
- بعدين إنت تنادي عليها وقت ما تحب.
- `const sayHello = greet.bind(null, "Hey");`
`sayHello("Ali");` 
`// Hey Ali`


- `call`: بينادي الفنكشن فورًا ببرامترز منفصلة.
    
- `apply`: زي call لكن بياخد البرامترز كـ array.
    
- `bind`: بيرجع نسخة جديدة من الفنكشن بالـ this أو البرامترز اللي تحددها، من غير ما يشغلها على طول.

### 10. What is `this` in JS?

**العربي:** بيعتمد على السياق: في object بيمثل الـ object نفسه، في global بيمثل window، في class methods بيرجع الكائن.  
**English:** `this` depends on context: in objects → the object, in global → window, in class → the instance
يعني **this** معناها بيتغير حسب _المكان/الكونتكست_ اللي بتتقال فيه. 
- لو بتتكلم في بيتك → "أنا" = حسن.
    
- لو في الشغل → "أنا" = الـ Manager.
    
- لو في الجيم → "أنا" = المتدرب.
## الحالات الأساسية:

1. **في Global scope (browser):**
    

`console.log(this);  // window (في المتصفح)`

2. **جوا Object method:**
    

`const user = {   name: "Hassan",   sayName: function () {     console.log(this.name);   }, }; user.sayName(); // Hassan`

هنا `this` = الـ object اللي نادى على الميثود (`user`).

3. **جوا Function عادية:**
    

`function test() {   console.log(this); } test();  // في strict mode → undefined // من غير strict → window`

4. **Arrow function:**
    

- الـ arrow function **متورثه this** من المكان اللي اتكتبت فيه.
    

`const user = {   name: "Ali",   say: () => {     console.log(this.name);   }, }; user.say(); // undefined (لأنها واخدة this من برة الأوبجكت)`

5. **مع call / apply / bind:**
    

`function greet() {   console.log(this.name); }  greet.call({ name: "Omar" }); // Omar`

---

## 🎯 إجابة إنترفيو قصيرة:

**العربي:**

- `this` مش ثابت، بيتغير حسب الـ context اللي الفنكشن اتنادِت فيه.
    
- في object methods → بيرمز للأوبجكت.
    
- في global → window (أو undefined في strict mode).
    
- في arrow functions → بيورّث من اللي حواليه.
    
- نقدر نتحكم فيه بـ call, apply, bind.
    

**English:**

- `this` refers to the execution context.
    
- In object methods → it refers to the object.
    
- In global scope → window (or undefined in strict mode).
    
- In arrow functions → it’s lexically inherited.
    
- You can explicitly set it using call, apply, or bind.
    

---
