# 🟢 S – Single Responsibility Principle (SRP)

- **بالعربي:**  
    الكلاس أو الموديول يبقى ليه **مسؤولية واحدة بس**. يعني ماينفعش كلاس يعمل أكتر من وظيفة.  
    مثال: كلاس `Invoice` مسؤوليته حساب الفاتورة. ماينفعش نفس الكلاس يتولى كمان موضوع الـ Email.
    
- **English:**  
    A class should have **only one reason to change** (one responsibility).
    
- 🎯 **جملة تحفظها:** "One class, one job."
    

---

# 🟠 O – Open/Closed Principle (OCP)

- **بالعربي:**  
    الكود يبقى **مفتوح للإضافة** لكن **مقفول للتعديل**.  
    يعني لو عايز تزود Feature جديد، تضيف كود جديد من غير ما تعدل في القديم.  
    مثال: تعمل Interface للحسابات وتضيف كلاس جديد للـ Discount بدل ما تعدل الكود القديم.
    
- **English:**  
    Software entities should be **open for extension** but **closed for modification**.
    
- 🎯 **جملة تحفظها:** "Add new, don’t change old."
    

---

# 🔵 L – Liskov Substitution Principle (LSP)

- **بالعربي:**  
    أي كلاس وارث (Child) ينفع يتبدل مكان الكلاس الأب (Parent) من غير ما الكود يبوظ.  
    مثال: لو عندك `Bird` وفيه `fly()`, لازم كل الطيور اللي تورّث منه تقدر تطير. لو عملت `Penguin : Bird` ومش بيطير → كسرت المبدأ.
    
- **English:**  
    Subclasses should be **substitutable** for their base classes.
    
- 🎯 **جملة تحفظها:** "Child should work anywhere parent works."
    

---

# 🟣 I – Interface Segregation Principle (ISP)

- **بالعربي:**  
    متعملش Interface كبيرة جدًا وتخلي الكلاسات اللي تورّثها مضطرّة تنفذ حاجات مش محتاجاها.  
    قسم الـ Interface لكذا Interface صغيرة.  
    مثال: بدل ما تعمل `IWorker` فيه `Work()` و`Eat()`، اعمل `IWorkable` و `IEatable`.
    
- **English:**  
    Clients should not be forced to depend on interfaces they don’t use.
    
- 🎯 **جملة تحفظها:** "Small, specific interfaces."
    

---

# 🟤 D – Dependency Inversion Principle (DIP)

- **بالعربي:**  
    الكود العالي (High-level modules) مايعتمدش على الكود الواطي (Low-level modules) مباشرة، لكن يعتمدوا سوا على Abstraction (Interface).  
    مثال: بدل ما `Invoice` يعتمد على `MySqlDB` مباشرة، يعتمد على `IDatabase`.
    
- **English:**  
    High-level modules should not depend on low-level modules. Both should depend on abstractions.
    
- 🎯 **جملة تحفظها:** "Depend on abstractions, not implementations."
    

---

## ✨ ملخص سريع (تحفظه للإنترفيو):

- **S:** One class, one job.
    
- **O:** Add new, don’t change old.
    
- **L:** Child works anywhere parent works.
    
- **I:** Small, specific interfaces.
    
- **D:** Depend on abstractions, not implementations.
    

---

# 🟢 1- **Single Responsibility Principle (SRP)**

## ✅ الفكرة بالعامية:

- أي **كلاس** يكون ليه **وظيفة واحدة بس**.
    
- لو الكلاس بيعمل أكتر من حاجة → هيبقى صعب صيانته وتغييره.
    
- يعني: لو عندي كلاس مسؤول عن **الحسابات**، ماينفعش يبقى مسؤول عن **إرسال الإيميلات** كمان.


# 2- **Liskov Substitution Principle (LSP)**

## ✅ الفكرة بالعامية:

- أي كلاس **ابن (Child)** لازم ينفع يتبدل مكان الأب (Parent) من غير ما الكود يبوظ.
    
- يعني لو عندك `Bird` فيها `Fly()`, لازم أي طائر يرث منها يقدر يطير.
    
- لو عملت `Penguin : Bird` ومش بيطير → كسرت المبدأ.
    

---

## ❌ مثال غلط:

`public class Bird {     public virtual void Fly()     {         Console.WriteLine("I can fly");     } }  public class Penguin : Bird {     public override void Fly()     {         throw new NotImplementedException(); // البطريق مابيطرش!     } }`

💡 هنا لو الكود متوقع أي "Bird" يطير، ولقي "Penguin" → هيبوظ.

---

## ✅ مثال صح (تطبيق LSP):

`public abstract class Bird {     public abstract void Move(); }  public class Sparrow : Bird {     public override void Move()     {         Console.WriteLine("I fly in the sky");     } }  public class Penguin : Bird {     public override void Move()     {         Console.WriteLine("I swim in the water");     } }`

💡 هنا:

- كل الطيور عندها `Move()` بس كل واحد بطريقته.
    
- العصفور بيطير 🐦، البطريق بيعوم 🐧.
    
- الكود اللي بيتعامل مع `Bird` مش فارق معاه إنت جبت عصفور ولا بطريق → كده احترمنا LSP.
    

---

## ✨ جملة تحفظها للإنترفيو:

- **SRP:** "One class, one job."
    
- **LSP:** "Any child should fully replace its parent without breaking the code."
    

---

تحب أزودلك كمان مثال عملي على **SRP و LSP مع API Controller في ASP.NET Core** عشان يبان إزاي المبادئ دي بتتطبق في الشغل الحقيقي؟