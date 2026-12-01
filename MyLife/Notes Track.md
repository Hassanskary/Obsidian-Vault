- خلي بالك من ال like عشان جيه سؤال عليها ف اعرف ال pattern كويس بتاعتها بتبقي ازاي 
- وجية سؤال علي union
- Group by + having with aggregation fun ها 
- Shallow Copy => is a copy of an object where the fields (variables) of the object are copied **as they are**, but if the object contains pointers, only the pointer addresses are copied, **not the actual memory/data** they point to 
- هو نسخة من الكائن (Object) بيتم فيها نسخ **المتغيرات كما هي**. لو فيه مؤشر (Pointer) جواه، بيتنسخ **العنوان (Address)** بس، مش البيانات اللي المؤشر بيشاور عليها 
- Copies **basic data members directly** (int, char, etc.). 
-  For pointers → just copies the **address**, so **two objects share the same memory**.
-  If one object modifies the memory via the pointer → the other sees the change.
- If one object deletes the pointer → the other object will have a **dangling pointer** → ❌ dangerous.
- Both `s1` and `s2` share the same pointer `name`.
- الـ C++ بشكل افتراضي بيعمل Shallow Copy لو انت ما عملتش Copy Constructor.
    
- مفيد في الكائنات اللي مفيهاش مؤشرات (مجرد أرقام/Strings جاهزة).
    
- لكن خطر جدًا لو عندك **ذاكرة محجوزة ديناميكيًا** → لأن كائنين هيشتركوا في نفس العنوان
______________________
_________
- لو بحاول access private field طبعا حتي لو انا وارث من ال class ده ف هيطلعلي compelation error
- local variables => end or pop from stack memory when fun end  
- Ambiguous 
In C++, **ambiguous** usually refers to a situation where the compiler cannot determine **which function, variable, or path to use** because there are multiple options that look equally valid.
في C++ كلمة **Ambiguous** معناها إن الكومبايلر مش عارف يحدد أي دالة أو متغير يقصد، عشان في أكثر من اختيار ينفع يتنفذ.
وبيظهر الخطأ ده غالبًا في:

- **زيادة التحميل (Function Overloading)** → لما يبقى في دوال شبه بعض جدًا.
    
- **الوراثة المتعددة (Multiple Inheritance)** → لما كلاس يرث نفس الدالة من كلاسـين مختلفين.
- `#include <iostream>`
`using namespace std;`

`void print(int x) {`
    `cout << "Integer: " << x << endl;`
`}`

`void print(double y) {`
    `cout << "Double: " << y << endl;`
`}`

`int main() {`
    `print(5.0f); // float -> ambiguous between int and double`
    `return 0;`
`}`
هنا الكومبايلر يحتار: هل يحول `5.0f` (float) لـ int ولا double؟  
فتظهر رسالة خطأ: **ambiguous call to overloaded function**.

`#include <iostream>`
`using namespace std;`

`class A {`
`public:`
    `void show() { cout << "From A" << endl; }`
`};`

`class B {`
`public:`
    `void show() { cout << "From B" << endl; }`
`};`

`class C : public A, public B {};`

`int main() {`
    `C obj;`
    `obj.show(); // Error: ambiguous (from A or B?)`
    `return 0;`
`}`
👉 الكومبايلر يحتار: هل يستدعي `show()` من A ولا من B؟ 



- - `strcmp()` → مقارنة نصوص or strings 
- اقل عدد خطواط او time عشان توجد اكبر تاني عدد هو → `O(N)`
- نوع ال sort الي ببدل كل 2 جمب بعض هيبقي ايه bubble sort 
- مين الي بينزل اكبر عمق  هو ال DFS 
- Dijkstra’s Algorithm ده بيحسب المسافة بين 2 node 
- مجاش اي web خالص 
- اعرف الاشكال بتاعت كل flowchart كل شكل بستخدمة في ايه 
# أهم أشكال الـ Flowchart

### 1. **Terminal (Start/End)**

- **الشكل:** بيضاوي (Oval).
    
- **الوظيفة:** بداية أو نهاية البرنامج/العملية.
    
- **مثال:** Start / End.
    

---

### 2. **Process (Operation)**

- **الشكل:** مستطيل (Rectangle).
    
- **الوظيفة:** تنفيذ عملية معينة (حسابية أو منطقية).
    
- **مثال:** `sum = a + b`.
    

---

### 3. **Decision**

- **الشكل:** معين (Diamond).
    
- **الوظيفة:** شرط (Yes/No أو True/False).
    
- **مثال:** `if (x > 0)?`.
    

---

### 4. **Input / Output**

- **الشكل:** متوازي الأضلاع (Parallelogram).
    
- **الوظيفة:** إدخال بيانات أو إخراج نتائج.
    
- **مثال:** `cin >> x;` أو `cout << result;`.
    

---

### 5. **Connector (On-page)**

- **الشكل:** دائرة صغيرة (Circle).
    
- **الوظيفة:** توصيل أجزاء المخطط في نفس الصفحة.
    
- **مثال:** لو الرسم كبير ومحتاج توصيلة.
    

---

### 6. **Connector (Off-page)**

- **الشكل:** شكل شبه مضلع أو سهم (Pentagon/Arrow with label).
    
- **الوظيفة:** توصيل المخطط بين **صفحات مختلفة**.
    

---

### 7. **Preparation (Initialization)**

- **الشكل:** سداسي (Hexagon).
    
- **الوظيفة:** عمليات تهيئة أو إعداد قبل التنفيذ.
    
- **مثال:** تهيئة عداد في Loop.
    

---

### 8. **Document**

- **الشكل:** مستطيل بأسفل مموج (Rectangle with wavy base).
    
- **الوظيفة:** يمثل إخراج أو إدخال في صورة **مستند مطبوع**.
    

---

### 9. **Predefined Process (Function/Procedure)**

- **الشكل:** مستطيل بداخله خطين جانبيين.
    
- **الوظيفة:** استدعاء **دالة أو إجراء جاهز**.
    
- **مثال:** Function call.
    

---

# 📊 ملخص رسومي (أشكال + معنى):

- **Oval** → Start / End
    
- **Rectangle** → Process
    
- **Diamond** → Decision
    
- **Parallelogram** → Input / Output
    
- **Circle** → Connector (داخل الصفحة)
    
- **Pentagon** → Connector (خارج الصفحة)
    
- **Hexagon** → Preparation
    
- **Wavy Rectangle** → Document
    
- **Rectangle with double-stripes** → Predefined Process
    

---

تحب أعملك صورة **Flowchart shapes cheat sheet** بحيث تبقى كلها مرسومة بأسمائها ووظائفها؟

![[S_mbolos_en_ingl_s.jpg]]


- ايه الفرق بين ال Recursion و Iterative 
## الخلاصة:

- لو الكود محتاج **clarity وسهولة في الكتابة** → استخدم **Recursion**.
    
- لو عايز **Efficiency وأداء عالي** → استخدم **Iteration**.

- سؤال do while شرط مش بيتحقق بس هنا هتخش مرة عادي  
- في لو عايز تطبع في جدول معين مع جدول تاني والجدول المعين ده عايز تطبع فيه كل حاجة حتي لو في null values ف الاجابة كانت _left join_  
- > **`NOT EXISTS`** بتستخدم عشان تتحقق إن الـ Subquery (الاستعلام الفرعي) **مفيهوش أي صفوف**، يعني ترجع نتيجة لو الشرط مش موجود. 
بتتكتب كدا ها 
- بيتعامل مع **NULL** بشكل صحيح. علي عكس Not IN - لو الـ Subquery رجع NULL → ممكن يرجّع نتائج غلط. 

# 1. **Static Variable داخل Function**

- لو عملت متغير `static` جوه دالة → المتغير **بيتخزن في الذاكرة مرة واحدة بس**، مش كل مرة تتنادي الدالة.
    
- القيمة بتفضل محفوظة بين الاستدعاءات.
    

📌 مثال:

`#include <iostream> using namespace std;  void counter() {     static int count = 0; // بيتعمل مرة واحدة بس     count++;     cout << "Count = " << count << endl; }  int main() {     counter(); // Count = 1     counter(); // Count = 2     counter(); // Count = 3 }`

static in member class
- يعني مش كل Object له نسخة خاصة بيه → لأ، كلهم بيشاركوا نفس المتغير.

`#include <iostream>`
`using namespace std;`

`class Student {`
`public:`
    `string name;`
    `static int count; // إعلان متغير static`
    `Student(string n) {`
        `name = n;`
        `count++;`
    `}`
`};`

`// تعريف خارج الكلاس`
`int Student::count = 0;`

`int main() {`
    `Student s1("Ali");`
    `Student s2("Omar");`
    `Student s3("Sara");`

    `cout << "Number of students = " << Student::count << endl; // 3`
`}`

# 🔹 4. **Static Member Function في Class**

- الدالة `static` جوه كلاس **مش مرتبطة بـ object معين**.
    
- تقدر تناديها من الكلاس نفسه من غير ما تعمل Object.
    
- جوه الدالة، تقدر تستعمل بس الـ **static members** (مش non-static).
    

📌 مثال:

`#include <iostream> using namespace std;  class Math { public:     static int square(int x) {         return x * x;     } };  int main() {     cout << Math::square(5) << endl; // 25 }`

# 🔹 5. **Static Class** (في C++/C)

- في C++: مفيش حاجة اسمها "كلاس static" غير لو كان **nested class** (جوه كلاس تاني)، وساعتها معناها إنه مش بيشوف غير أعضاء الكلاس الخارجي.
    
- في C: لو عرّفت struct أو function بـ `static` جوه ملف → نفس فكرة "file scope" اللي فوق (مش مرئية بره
