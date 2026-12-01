## Property => special type of function  

هي بتحسن ال readability 
بتبان داخل ال class علي انها function اقدر اكتب فيها الي انا عايزو واعمل اي validation او busniess logic علي ال variable ده وخارج الclass بتبان علي انها Variable عادي اقدر اكسسه بشكل direct 
علي المستوي ال logic ساعات بتلاقي ان في functionality مش اساسية داخل class معين زي مثلا set & get salary هل دي حاجة اساسية ك logic لا فان مثلا الاهم اني الاقي function attend او الغياب كدا بقا بمعني اكثر لو انا مش عامل اي busniess logic ورا ال variable salary ده او validation يعني هل كنت عملت ال method get or set او كان هيبقي ليهم وجود الاجابة اكيد لا ففي ساعات زي ماقولت يبقي في variables مش مضظر اعملهم method get & set لانهم مش بيعبروا عن functionality علي مستوي ال logic related لل class employee انت بس اضطريت تحطها عشان تقدر ت access ال private variable فالمفروض اصلا انا متوقع الاقي لل salary دي variable مش functions 

ف جماعة Microsoft لقو حل لده انهم يعملوا حاجة تبان لل user خارج ال class field or variable عادي ويقدر ياكسيسها بشكل direct وتبان لل developer داخل ال class علي انها function يقدر يكتب فيها ويعمل علي ال variable ده اي busniess logic او validation  وهي بديل لل function get & set الي كنت بعملهم لل private variable ف بداخلها هكتب keyword set & get والكود الي عايز اكتبة هيبقي within ال two keywords دول والكود الي هيبقي داخل keyword get هينفذ واكتبة في حالة اني عايز اعمل get لل variable ده ونفس الكلام في ال keyword set 

الـ **Property** هي حاجة كده “في النص” بين **Field** (متغير عادي داخل ال class) و**Method** 
للمستخدم اللي بيستعمل الكلاس، الـ **Property** بتتصرف كأنها **Field** عادي — يعني يقدر يكتب مثلًا:  
`date.Month = 5;`
`Console.WriteLine(date.Month);`
لكن من وجهة نظر المبرمج اللي كتب الكلاس نفسه،  
الـ Property دي عبارة عن **واحد أو اثنين من الـ code blocks**:

- واحد للقراءة (اسمه **get accessor**)
- واحد للكتابة (اسمه **set accessor**)  
    أو ممكن يكون فيه **init accessor** بدل الـ set (وده جديد من C# 9) 

in Document 
A property without a `set` accessor is considered read-only. A property without a `get` accessor is considered write-only. A property that has both accessors is read-write. You can use an `init` accessor instead of a `set` accessor to enable the property to be set as part of object initialization but otherwise make it read-only.
هي مش بتتعامل معاملة ال variable ها عشان كدا 
الـ **Property** شكلها كأنها متغير، بس **هي مش Variable فعلًا**.
you can't pass a property as a ref or out parameter. 
في حاجة كدا اسمها ايه ينجم 
**immutable objects** (كائنات مش المفروض تتغير بعد ما تتعمل).
ال init property وهي اني اقدر اغير في ال field عادي بس في ال (Object Initialization) بس اعطيني مثال حاضر يعم 
    `public string Name { get; init; }`
`var p = new Person { Name = "Ali" };`
`p.Name = "Omar"; // ❌ Error — init-only property can't be assigned after initialization`

يبققي فايدتة اني اقدر بس ادي القيمة وانا بنشأ ال Object غير كدا مش هقدر اغير القيمة دي بعد كدا دي فايدتة ال Keyword Init الي بدل ال set 

##  ليه بنستخدم Properties بدل Fields عادية؟

الـ Properties ليها **مزايا قوية جدًا**:

1.  **Data Validation**  
    تقدر تتحكم في القيمة قبل ما تتخزن:

`set {`
    `if (value >= 1 && value <= 12)`
        `_month = value;`
`}`

-  **Encapsulation (التغليف)**  
    تقدر تخلي المتغير الأصلي (الـ field) private،  
    والناس تتعامل معاه بس عن طريق الـ property،  
    فلو حبيت تغيّر طريقة التخزين أو تضيف منطق إضافي بعدين، مش هتأثر على الكود اللي بيستخدم الكلاس.
    
-  **Actions on Change**  
    تقدر تنفذ أكشن كل ما القيمة تتغير — زي:
    
    - إرسال **event**
        
    - تحديث قيمة تانية
        
    - تسجيل log
        
- **Transparent Access to Other Data**  
    ممكن الـ property ترجع بيانات من مصدر خارجي (database، ملف، API...)  
    لكن المستخدم مش لازم يعرف التفاصيل — هو شايفها كأنها field عادية. 

public class Date
{
    private int _month = 7; // ده الـ backing store or Backend Field 

    public int Month
    {
        get => _month; // get accessor
        set
        {
            if (value > 0 && value < 13)
                _month = value;
        }
    }
}

- ال `_month` → ده **الـ backing field** (يعني المكان الحقيقي اللي بيخزن القيمة).
    
- ال `Month` → دي الـ **property** اللي بتتحكم في قراءة وتغيير `_month`.

##  Automatically Implemented Properties
لو مش محتاج منطق خاص (زي فحص القيم)،  
ممكن تستخدم الشكل المختصر ده:
`public int Month { get; set; }`

الCompiler  هيعمل **backing field** خفي (تلقائيًا) جوه ال class بيكون بردو اكيد Private 

## Field-Backed Properties (C# 13)

من C# 13، ممكن تستخدم كلمة `field` جوه `set` عشان تشير للـ backing field اللي ال Compiler أنشأه تلقائيًا  
وتضيف Validation بدون ما تعرّف الـ field بنفسك برا 

`public class DateExample`
`{`
    `public int Month`
    `{`
        `get;`
        `set`
        `{`
            `if (value > 0 && value < 13)`
                `field = value;  // ← ده هو الـ backing field التلقائي`  
                
        `}`
    `}`
`}`
يعني مش لازم اعمل private field الي بيبقي في الاول ده الي هو ال backend field 
ال **Backing field** = المكان اللي بيتخزن فيه القيمة فعلاً. 
## الـ `field` keyword داخل الـ property

الـ keyword الجديدة دي ظهرت في **C# 13**، وهي بتُستخدم جوه الـ property لما تعمل **field-backed property** (يعني property ليها backing field بيتخزن فيه القيمة فعليًا).

📌 **المشكلة اللي ممكن تحصل:**  
لو عندك أصلًا متغيّر اسمه `field` في الكلاس، الكلمة `field` الجديدة هتعمل **shadowing** ليه (يعني هتخفيه في النطاق ده).

🔹 الحل:  
تغيّر اسم المتغير الأصلي أو تستخدم الرمز `@` قبل الاسم: 
`@field = value;`

## الـ get accessor

هو الجزء اللي بيرجع قيمة الـ property لما نقرأها.  
يعني لما تكتب: الـ `get` بيتنفّذ. 
`Console.WriteLine(employee.Name);`
**بسيط** جدًا (يرجع قيمة مباشرة من field):
```
System.Console.Write(employee.Name); // the get accessor is invoked here
```
`public string Name => _name;`

- الـ `get` لازم **يرجع قيمة** من نفس نوع الـ property.
    
- ما ينفعش **يغيّر حالة الكائن (state)** جواه — إلا في حالات خاصة زي الـ **lazy loading** (توليد القيمة أول مرة بس).
- الـ compiler بيعمل **optimization** لو الـ get بسيط، بيخليه memory read مباشر من الـ field.
The `get` accessor must be an expression-bodied member, or end in a [return](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/jump-statements#the-return-statement) or [throw](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/exception-handling-statements#the-throw-statement) statement, and control can't flow off the accessor body.

The `get` accessor can be used to return the field value or to compute it and return it. For example:
يعني ممكن check الاول علي ال value قبل استرجاعها 

C#

```
class Manager
{
    private string _name;
    public string Name => _name != null ? _name : "NA";
}
```

In the previous example, if you don't assign a value to the `Name` property, it returns the value `NA`.

## الـ set accessor

هو الجزء اللي بيتنفّذ لما تغيّر قيمة الـ property.

🔹 بياخد **parameter implicit** اسمه `value` بيمثل القيمة الجديدة اللي بتحاول تعيينها:
`public string Name`
`{`
    `get => _name;`
    `set => _name = value;`
`}`
`student.Name = "Joe"; // the set accessor is invoked here`  

 `Employee e =new Employee(10);`
 `e.Salary = 1000;// here compiler excute` 
 `//  property داخل ال set الجزء بتاع ال` 
 وزيها بردو في ال get ال compiler هيروح ي execute  الجزء بتاع ال get بدل ال property 
 وعادي في ال property ما اعملش get او set يعني ممكن اعمل get بس وممكن اعمل set بس وممكن ماعملش ال 2 وممكن اصلا كمان اخلي ال get وال set الي بداخل ال property تكون private لاي واحدة منهم مثلا 
 - لو عندي بقا variable مش عليه اي restriction او قيود يعني ففي رأي هيقول اني اخليه public  فكده الحالة دي هقدر اعمله اكسيس من اي حتة في بشكل مباشر 
 والرأي الاخر بقا هيقول ايه اني اعمله property بت set & get فقط بدون اي business logic 
 اني اكتبلة الكود ده يعني 
 `public int Salary`
 `{`
     `get`
     `{`
         `return salary;`
     `}`
     `set`
     `{`
         `salary = value;`
     `}`
 `}`
 ف الافضل طبعا اني اعمل ال property لان ممكن بعد كده يحصل اي restriction علي variable ده وابقي عايز اعمله private واعمله set & get 
 ف اتعمل بعد كدا حاجة اسمها auto implemented property يعني ال compiler هيعملها implementation نيابة عنك ازاي يعني 
 اولا مش عايزك تعمل يعم ال backend filed 
 ف تعريفها بدل  مكان شبة الشكل المعقد الي فوق ده بقا كدا 
         `public int salary {  get; set; }`     auto implemented property 
         يعني ال compiler هيعملها auto implementation 
         يبقي هي بس معمولة لما يكون ال filed ده مش محتاج اعمله set & get حاليا ومش عليه اي restriction حاليا واول بقا ما ابقي عايز اعمل عليه business logic او validation ف همسح ال  auto implemented property دي واول الي كانت معمولة واعمل ال private field بايدي وكل حاجة بايدي بقا ومن هنا ورايح هنعمل ايه  _auto implemented property
         

- ولما ما استخدمش ال  auto implemented property واستخدم العادية مش لازم دايما يبقي عندي backend filed 
## الـ init accessor

ده شبه الـ `set` بالظبط، بس الفرق إنه:

- بيُستخدم **مرة واحدة** وقت إنشاء الكائن أو في **object initializer**.
    
- بعد كده بيبقى الـ property **read-only**.
    
#EX 
`public string Name { get; init; }`

`var p = new Person { Name = "Ali" }; // ✅ ينفع`
`p.Name = "Omar";                     // ❌ Error`

المميز هنا إنك تقدر تخلي **الـ get و set بمستويات وصول مختلفة**: 
`public string Name { get; private set; }`
يعني هنا مخلي ال set Private وممكن اعمل كدا في ال Get 
يعني أي كود يقدر **يقرأ** القيمة، لكن بس ال Class بس الي يقدر يغير القيمة هنا بداخل ال class بس لكن خارجة لا اكيد 

- 🔹 `sealed`: تمنع إعادة الـ override في الكلاسات اللي بعدها.
    

⚠️ ما ينفعش تستخدم `virtual` أو `abstract` أو `override` على **static property**
### Read-only + Static Property

`public class Employee`
`{`
    `public static int NumberOfEmployees;`
    `private static int _counter;`
    `private string _name;`

    `// A read-write instance property:`
    `public string Name`
    `{`
        `get => _name;`
        `set => _name = value;`
    `}`

    `// A read-only static property:`
    `public static int Counter => _counter;`

    `// A Constructor:`
    `public Employee() => _counter = ++NumberOfEmployees; // Calculate the employee's number:`
`}`


### Hiding Property (باستخدام new)

لما يكون عندك property بنفس الاسم في الكلاس الأب، ممكن تعمل **إخفاء (hiding)** بدل **override**

`public class Employee`
`{`
    `public string Name { get; set; }`
`}`

`public class Manager : Employee`
`{`
    `public new string Name { get; set; }`
`}`


### Override Property

لو الـ base class عنده **abstract** أو **virtual property**، تقدر تعملها override: 
`abstract class Shape`
`{`
    `public abstract double Area { get; set; }`
`}`

`class Square : Shape`
`{`
    `public double side;`
    `public override double Area`
    `{`
        `get => side * side;`
        `set => side = Math.Sqrt(value);`
    `}`
`}`

الـ **Property (خاصية)** في C# هي طريقة منظمة للوصول للبيانات داخل الـ **class** من غير ما تدي إذن مباشر للتعامل مع المتغيرات الداخلية (fields).
- **الأمان** → لأنك بتتحكم مين يقرأ ومين يغير القيم.
- **السهولة** → لأنك بتتعامل معاها وكأنها متغير عادي (لكنها في الحقيقة دوال get/set).

# Interface Properties (C# Programming Guide)
Properties can be declared on an [interface](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/interface). The following example declares an interface property accessor:

C#

```
public interface ISampleInterface
{
    // Property declaration:
    string Name
    {
        get;
        set;
    }
}
```

Interface properties typically don't have a body. The accessors indicate whether the property is read-write, read-only, or write-only. Unlike in classes and structs, declaring the accessors without a body doesn't declare an [automatically implemented property](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/auto-implemented-properties). An interface can define a default implementation for members, including properties. Defining a default implementation for a property in an interface is rare because interfaces can't define instance data fields.


The [get](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/get) and [set](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/set) portions of a property or indexer are called _accessors_. By default these accessors have the same visibility or access level of the property or indexer to which they belong. For more information, see [accessibility levels](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/accessibility-levels). However, it's sometimes useful to restrict access to one of these accessors. Typically, you restrict the accessibility of the `set` accessor, while keeping the `get` accessor publicly accessible. For example:

C#

```
private string _name = "Hello";

public string Name
{
    get
    {
        return _name;
    }
    protected set
    {
        _name = value;
    }
}
```

In this example, a property called `Name` defines a `get` and `set` accessor. The `get` accessor receives the accessibility level of the property itself, `public` in this case, while the `set` accessor is explicitly restricted by applying the [protected](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/protected) access modifier to the accessor itself.

### أنواع الخصائص

####  Read-Write (افتراضي)

عندها `get` و `set`:

`public int Age { get; set; }`

#### Read-Only (للقراءة فقط)

مفيهاش `set`:

`public string Name { get; }`

#### Write-Only (نادر جدًا)

مفيهاش `get`:

`public string Password { set; }`

####  Accessors غير متماثلة (Asymmetric)

ممكن تخلي واحدة منهم خاصة:

`public string Name {     get { return _name; }     private set { _name = value; } }`

دي معناها:

- أي كود في الخارج يقدر **يقرأ** الاسم.
    
- بس الكلاس نفسه هو اللي يقدر **يغيّره**.

## القاعدة الأساسية:

> الـ `get` و `set` بياخدوا نفس الـ accessibility level بتاع الـ property نفسها **إلا لو غيرته يدويًا**. By Default يعني 
> public string Name { get; set; }
الاتنين (`get` و `set`) هنا **public**.
لكن ممكن تعمل كده 👇
public string Name { get; protected set; }

هنا:

- `get` = public
    
- `set` = protected  
    يعني أي كود برة الكلاس يقدر **يقرأ** القيمة، لكن بس **الكلاس نفسه أو الكلاسات اللي تورث منه** تقدر **تغيّر** القيمة.
    

---

##  مثال توضيحي:

`class Person
`{`     
`public string Name`
`{
`get;`
`protected set; } = "Ali"; }` 

`class Student : Person` 
`{`     
`public void ChangeName()`   
`{`       
`Name = "Omar"; // ✅ مسموح لأنه في كلاس وارث`    
`}` 
`}` 
`class Program {`     
`static void Main()`    
`{`     
`var p = new Person();`     
`Console.WriteLine(p.Name); // ✅ نقدر نقرأ الاسم`       
`// p.Name = "Omar"; // ❌ مش هنقدر نغيره لأنه protected set`   
`}`
`}`

- لازم يكون عندك **الاتنين get و set** عشان تقدر تضيف modifier.
    
- الـ modifier لازم يكون **أضيق** من الـ property نفسها.  
    (يعني ينفع `public` property بـ `protected set`،  
    لكن مينفعش العكس.) يعني ماينفعش يبقي عندي Property Private واعملها جواها حاجة Public او Protected حتي 
    
- مينفعش تستخدم modifiers في **interfaces** أو **explicit interface implementations**
## العلاقة بالـ Inheritance

لو عندك كلاس بيورّث من تاني، فلازم الـ access modifiers يكونوا متطابقين مع اللي في الكلاس الأب.

`public class Parent`
`{`
    `public virtual int Age { protected set; get; }`
`}`

`public class Child : Parent`
`{`
    `public override int Age { protected set; get; } // ✅ لازم نفس الـ access`
`}`

##  الجزء المهم: الـ `new` keyword

لما تكتب `new` قبل خاصية أو method في الـ child class،  
ده معناه إنك **بتخفي (hide)** النسخة اللي في الكلاس الأب، مش بتعمل override.

زي كده:
`class Base`
`{`
    `public string Id { get; set; } = "Base-ID";`
`}`

`class Derived : Base`
`{`
    `new private string Id { get; set; } = "Derived-ID";`
`}`

`class Program`
`{`
    `static void Main()`
    `{`
        `Derived d = new Derived();`
        `Console.WriteLine(d.Id); // ❌ Error: Id is private`

        `Base b = d;`
        `Console.WriteLine(b.Id); // ✅ "Base-ID"`
    `}`
`}`

__The [set](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/set) accessor enables data members to be assigned.__
__the [get](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/get) accessor retrieves data member values.__

ال **Automatically implemented property** هي اختصار لكتابة property بسيطة بدون ما تعرف يدويًا الـ _backing field_. ال Compiler يولّد لك حقل خاص (private anonymous backing field) ويستخدمه داخل الـ `get`/`set`. مفيدة لما مفيش منطق معقد في الوصول للقيم — بتخلي الكود أنظف.
`public class Customer`
`{`
    `// Auto-implemented properties`
    `public double TotalPurchases { get; set; }`
    `public string Name { get; set; }`
    `public int CustomerId { get; set; }`

    `public Customer(double purchases, string name, int id)`
    `{`
        `TotalPurchases = purchases;`
        `Name = name;`
        `CustomerId = id;`
    `}`
`}`
- يبقي هي اسهل لو مافيش اي Logic عايز اعمله حاليا علي ال field ده 
-  لا تضع منطق ثقيل داخل `get` لأن الـ get ينتظر أن يكون سريعاً (باستثناء lazy-loading).
concise manner => طريقة موجزة 
ال Property مهمة جدا ايضا في ال DTOS 
___________________
_________
## Generics 
refers feature that allow you define classes , methods ,interfaces & delegate with Placeholder for type 
يعني dynamic اقدر اخليها اي datatype بايدي زي ما انا عايز وده يخليني اني اقدر create اي data structure تعمل معي اي datatype ومع ضمان ال Safety & Performance وانا بحدد النوع لما اعمل object منها اول لما اعملها calling 
وهي بتبعد عن ال boxing وال unboxing 
# إيه هي **Generics** بالبساطة؟

ال **Generics** هي ميكانيزم في C#/.NET يخلّيك تكتب **types أو methods** قابلة لإعادة الاستخدام لكن **مؤمّنة نوعيًا** (type-safe) عن طريق أن تمنحها **نوعًا عامًّا** كـ parameter.  
_تقدر تخليني استخدم اكثر من type وفي نفس الوقت تحافظ علي كونها strong Type_
بدل ما تكتب كود يعمل مع `object` ويحتاج تحويل (casting)، تكتب كود عام `T` ويبقى مضبوط لكل نوع تستخدمه. يعني يمشي مع اي نوع عايز استخدمة 
يعني انا بعمل class واحد بس من غير ما احدد ال datatype  الي هشتغل عليه ويتحدد وانا بستخدم ال class ده او ال functionality دي 
واقدر اعمل Generic Class او Function او Struct او Interface كمان 

مشكلة مثلا عندي Swap fun فانا مخلي ال fun Swap دي تاخد رقمين Integer طب انا عايزهم float او double اعمل ايه ف عشان كدا جية دور ال generic طب اديني مثال يعم عليها حاضر 
#EX 
`static void Swap<T>(ref T X ,ref T Y)`
`{`
    `T temp = X;`
    `X = temp;`
    `temp = Y;`
`}`

in Main 
 `double x = 13;`
 `double y = 17;`
 `Swap<double>(ref x, ref y);`
 وممكن اصلا اكتبها كدا كمان     `Swap(ref x, ref y);` ده ازاي ال Compiler بيقدر ي detect نوع ال datatype من اول variable انت بتعمله passing في ال fun 
- ازاي اعمل Class generic 
  `internal class MyList<T>`
  `{`
      `T[] Items;`
      `MyList() {` 
        `Items = new T[10];`
      `}`
  `}`
الفايدة في ال class ده اني اقدر add اي نوع datatype انا عايزو ولكن من object واحد عشان نطبق مفهوم ال hemogenous بتاع ال array 
![[Pasted image 20251111030449.png]]
بيعترض علطول لاني اصلا وانا بعمل ال Object من ال class حددت نوعة Integer اصلا عشان كدا مقدرش اعمل add غير ل Integer بس لو عايز اي نوع اخر من ال datatype اعمل object اخر واغير نوعة ل String مثلا 
وانا اجباري بحدد نوع ال datatype سواء في ال Ref او ال Constructor عشان هو ده ال datatype الي هستخدمة 
فالي بيحصل اني اول ما حددت النوع بتاع ال object الي من class دي حددتة انه Integer الي هيحصل ان ال Compiler هيبدل في ال class اي حاجة T ب int 
-  بس مع ال Object ده مشكلة بقا اني لو عملت Class من Object وقولت طب ما هي نفس ال Concept اقدر فيها add اي نوع datatype هنا ال array مش هتبقي hemogenous ليه لاني من نفس ال Object هقدر اعمل adding لاي نوع datatype بدون اي مشاكل وهيكلفني مشكلة اخري بردو 
- اني لما اجي اعمل get لازم اعمل casting وبتاع 



# ليه نستخدم **Generics**؟ (الفوائد)

1.ال  **Type safety** — الأخطاء اللي كانت تظهر وقت التشغيل تقل (التسليم compile-time أفضل).
    
2. **إعادة استخدام (Reusability)** — تكتب كود مرة واحدة ويخدم أنواع مختلفة.
    
3. **الأداء أفضل** — مع الـ **value types** (مثل `int`) ما فيش boxing/unboxing لو استخدمت generics (مقابل استخدام `object`).
    
4. **وضوح API** — واجهات مثل `List<T>`, `Dictionary<TKey,TValue>` أقدم واجهات واضحة وآمنة.
    
5. **قابلية التعميم (Abstraction)** — تقدر تفرض سلوك (عن طريق constraints) على الأنواع المستخدمة.

# الأداء و Runtime behavior (كيف تعمل generics داخليًا في .NET)

- في .NET، **Generics مُطبّقة بشكل مُجسَّد (reified)**، يعني الـ JIT ينتج كودًا مناسبًا لكل combination مهم:
    
    - للـ **reference types**، عادة يتم مشاركة نفس الكود المُولد (code sharing).
        
    - للـ **value types**، الـ JIT يولّد نسخة مخصصة (specialized) لكل value-type argument — وده يعني **لا boxing** ويحسّن الأداء.
        
- لذلك generics أسرع من استخدام `object` لأنه يتجنّب boxing/unboxing للـ value types ويمنع cast errors وقت التشغيل.
لو عايز اعمل بقا restriction او constrain علي ال generic Class ده ف بعمل ده ازاي 
مثلا حاجة زي كدا 
    `internal class MyList<T> where T : class`

دي بقولو لو برا في ال main مثلا عملت Object من ال class ده ف ال datatype لازم تكون نوعها class لو حاجة Value type او enum ف مش هيسمح بده يعني كدا اما اجي اعمل object من ال class ده مقدرش احدد Integer مثلا لانه value type وهكذا بقا 
اهو بص بيقولي ايه : 
![[Pasted image 20251111061512.png]]
طب لو خليتها string 
![[Pasted image 20251111061605.png]]
عادي جدا الدنيا تمام اوي 
وفي الحالة دي اني عامل ان ال class ده بيقبل ref type بس فقدر وانا ب add value او بعمل اي حاجة اقدر check وانا مطمن ان ال data الي جيالي ب null او لا عشان ال ref بس الي تقدر تشيل null غير كدا مكنتش هقدر اعمل ده وال compiler هيعترض اصلا 

- وممكن بقا اعمل العكس اني اخلي ال generic عايزو يكون من ال value type بس 
#EX 
    `internal class MyList<T> where T : struct`
وممكن اعمل حاجة شبة كدا 
    `internal class MyList<T> where T : Employee`
- دي معناها اني اقدر اعمل object من ال class ده ب datatype Employee واي حد وارث منه 
لما اجي بقا inherit من generic class اقدر اكون open type او  close type ازاي هقولك دلوقتي بامثلة يعم 
![[Pasted image 20251111063722.png]]
كدا بقا close type لاي ورثت منه وحددت ال type الي انا عايزو وهشتغل عليه لكن بقا ممكن اكون اما بردو open type باني اخلي نفسي بردو generic 
![[Pasted image 20251111063859.png]]
في حاجة اسمها Ovariant و Conravriant واختصار variance 

الشرط

`where T : new()`

معناه إن **النوع العام `T` لازم يكون عنده constructor (منشئ) افتراضي بدون معاملات** — يعني تقدر تكتبه كده:

`new T()`

وده مهم لأن مش كل نوع ممكن تعمل له `new` بهذه الطريقة.  
فالمترجم (compiler) لازم يتأكد إن النوع `T` قابل للإنشاء مباشرة.

---

### 🧠 طيب إمتى أحتاجها؟

لما تكتب **كود عام (generic)** وتحتاج **تنشئ كائن (object)** من النوع العام ده جوه الكود.  
مثلاً لو عندك method بتبني كائن جديد من `T`.

---

### 🔸 مثال عملي:

`public class Factory<T> where T : new()
`{`   
`public T CreateInstance()`   
`{` 
`return new T(); // هنا لازم يكون فيه constructor فاضي`
`}`
`}`

تقدر تستخدمها كده:

`class Person`
`{`
    `public string Name { get; set; }`
`}`

`class Program`
`{`
    `static void Main()`
    `{`
        `Factory<Person> factory = new Factory<Person>();`
        `Person p = factory.CreateInstance();`
        `p.Name = "Ali";`
        `Console.WriteLine(p.Name);`
    `}`
`}`

ده هيطبع:

`Ali`

---

### ⚠️ ملاحظات مهمة:

1. الشرط `new()` لازم يكون **آخر** شرط في القيود.  
    مثلًا:
    
    `where T : class, new()` 
    وهنا انا بعمل اكثر من restriction وبفصل بينهم بكومة 
    
    ✅ صح  
    أما كده:
    
    `where T : new(), class`
    
    ❌ خطأ (الترتيب مهم).
    
2. لو النوع `T` **ما عندوش constructor فاضي**، الكود مش هيكمّبيل:
    `class Car`
`{`
    `public Car(string model) { } // مفيش constructor فاضي`
`}`
`Factory<Car> f = new Factory<Car>(); // ❌ Error`

    
3. ال`new()` ما تشتغلش مع الأنواع **abstract** أو **interfaces** لأنك ما تقدرش تعمل لهم `new`. 

Generic classes and methods combine reusability, type safety, and efficiency in a way that their nongeneric counterparts can't. Generic type parameters are replaced with the type arguments during compilation. In the preceding example, the compiler replaces `T` with `int`.

When you create an instance of a generic class, you specify the actual types to substitute for the type parameters.

ليه ممكن اعمل class ياخد اكثر generic واحد اديني مثال علي ده حاضر يعم 
`class Pair<T1, T2>`
`{`
    `public T1 First { get; set; }`
    `public T2 Second { get; set; }`

    `public Pair(T1 first, T2 second)`
    `{`
        `First = first;`
        `Second = second;`
    `}`
`}`
اكني عندي array of pair كل واحد بياخد datatype مختلفة 
`var pair = new Pair<string, int>("Age", 25);`
`Console.WriteLine($"{pair.First} = {pair.Second}");`

### طيب ليه ممكن أحتاج أكتر من Type Parameter؟

لأن أحيانًا بتتعامل مع **علاقتين أو نوعين مختلفين** في نفس الكلاس أو الميثود.  
مثلاً:

- مفتاح وقيمة (زي القاموس `Dictionary<TKey, TValue>`)
    
- تحويل من نوع لآخر (`Converter<TInput, TOutput>`)
    
- مقارنة بين نوعين مختلفين (`Comparer<T1, T2>`)
    

فبدل ما تعمل كلاس لكل تركيبة، بتخلي الكلاس generic أكتر ومرن.


### هل أقدر أعمل Restriction لكل Type Parameter لوحده؟

أكيد ✅  
ودي واحدة من أقوى ميزات الـ Generics.

مثلاً:
`class Example<T1, T2>`
    `where T1 : class, new()     // لازم يكون Reference type و فيه Constructor فاضي`
    `where T2 : struct           // لازم يكون Value type`
`{`
    `public T1 Obj1 { get; set; }`
    `public T2 Obj2 { get; set; }`

    `public Example()`
    `{`
        `Obj1 = new T1(); // مسموح لأن T1 : new()`
        `Obj2 = default(T2);`
    `}`
`}`


📘 الاستخدام:

`class Person { }  var e = new Example<Person, int>();`

لو حاولت تمرر مثلاً `Example<int, string>`  
هتطلعلك **Error** لأن القيود (constraints) مش متوافقة.


## Arrays 
- Decalration
`int[] numbers = new int[3];`  
كل ال arrays في ال C# هي ref Type حتي لو نوع ال Variable عامله Value type 
يعني كل ال arrays ك Object هتتحجز في ال heap 
يعني السطر الي كتبتة فوق ده عمل ايه في ال memory عمل في ال heap array من 3 اماكن ومعايا ref بيشاور علي اول مكان بس الي هو numbers 
وممكن ادي ال members بتاعت ال array initalization طب ازاي اهو 
`int [] arr = {1,2,3,4,5};` 
ده معناه اني عملت بردو array من 5 Index واديت لكل index قيمة ابتدائية 
وهي هي دي بردو 
        `int[] arrr = new int[5] {1,2,4,5,6 };`

**value type** (زي `int` أو `bool`).
ليه؟  
لأن `Array` في الحقيقة **class في الـ .NET Framework** اسمها `System.Array`.  
يعني لما تعمل:
`int[] arr = new int[5];`
اللي بيحصل فعلاً:

- المصفوفة نفسها (الـ object اللي بيخزن العناصر) بيتخزن في **heap** (لأنها reference type)
    
- لكن المتغير `arr` نفسه (اللي بيشير للمصفوفة) بيتخزن في **stack** كـ **reference pointer** بيشاور علي اول index في ال Array بس ها 
الحلو بردو اني لما اعوذ iterate علي ال element الي في ال array اقدر اعمل ده ازاي باني استخدم ال property length الي داخل ال object الي عملتة من ال array 
`for (int i = 0; i < arrr.Length; i++) {` 
  
`}`
لو ما ادتش لل element الي في ال array قيمة init هيديهم هو ال compiler قيم ابتدائية بال default علي حسب ال datatype نوعة ايه يعني لما اكتب كدا 
`int[] numbers = new int[3];`  
كدا هيدي لكل ال element قيمة ابتدائية ب صفر 

`int[] arr1 = new int[3] { 1, 2, 3 };`
`int[] arr2 = arr1;`

`arr2[0] = 99;`

`Console.WriteLine(arr1[0]); // هتطبع 99`
الاتنين (`arr1` و `arr2`) بيشيروا لنفس الـ object في الـ heap،  
وده لأنهم **reference types**.

1. **Multi-dimensional array** (زي الجدول)
    
    `int[,] matrix = new int[2, 3] { {1, 2, 3}, {4, 5, 6} };`
    
2. **Jagged array** (مصفوفة من مصفوفات)
    
    `int[][] jagged = new int[2][]; jagged[0] = new int[] { 1, 2 }; jagged[1] = new int[] { 3, 4, 5 };`
    

---
باقي شرح ال arrays بالتفصيل اهو 
https://www.udemy.com/course/mastering-c-sharp-beginner-to-professional-in-arabic/learn/lecture/46911849#overview


## Boxing & UnBoxing

Boxing is the process of converting a [value type](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-types) to the type `object` or to any interface type implemented by this value type.
عندما يقوم **CLR (Common Language Runtime)** بعملية **boxing** لقيمة من نوع value type، فإنه **يغلف** هذه القيمة داخل كائن (**instance**) من النوع **System.Object**، ويخزنها في **الذاكرة المُدارة (managed heap)**.
Unboxing extracts the value type from the object. Boxing is implicit; unboxing is explicit. The concept of boxing and unboxing underlies the C# unified view of the type system in which a value of any type can be treated as an object.
أما **Unboxing** فهي العملية العكسية — أي استخراج نوع القيمة (**value type**) من داخل الكائن (**object**).  
عملية **Boxing** تتم **بشكل ضمني (implicit)**، بينما عملية **Unboxing** يجب أن تتم **بشكل صريح (explicit)**.

مفهوم **Boxing و Unboxing** يمثل الأساس في رؤية C# الموحدة لنظام الأنواع (**unified type system**)؛ حيث يمكن التعامل مع **أي قيمة من أي نوع على أنها كائن (object)**.

In the following example, the integer variable `i` is _boxed_ and assigned to object `o`.

C#

```
int i = 123;
// The following line boxes i.
object o = i;
```

عندي data هي عبارة عن value type زي integer دي ف عايز اخزنها داخل حاجة من نوع object يبقي كدا دي عملية ال boxing ليه لان انا ببعت حاجة value type بستقبلها في ref type لان ال object هو ref type اصلا 
بس ده بردو بيحصل ازاي عايز افهم اكثر 
> "Boxing" يعني إن الـ CLR بياخد القيمة (زي `int i = 5`) ويحطها جوه **صندوق object** في الذاكرة (heap)، بدل ما كانت في stack.

يعني كأنك بتقول:

> خد الرقم وخزّنه جوه object جديد.
> فانا عملية ال Boxing بتخليني اني انشأ اصلا Object في ال heap عشان اقدر اخزن القيمة الي واخدها من ال value type 

The object `o` can then be unboxed and assigned to integer variable `i`:

C#

```
o = 123;
i = (int)o;  // unboxing
```

## Boxing

Boxing is used to store value types in the garbage-collected heap. Boxing is an implicit conversion of a [value type](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-types) to the type `object` or to any interface type implemented by this value type. Boxing a value type allocates an object instance on the heap and copies the value into the new object.
بيقولك ان في ال Boxing بخزن ال Value type في ال heap لما اعمل object ويستقبل ال Value دي الي ال heap الي بيعملة Manage هو ال garbage-collected 
عملية **Boxing** هي تحويل **ضمني (implicit conversion)** من نوع قيمي (**value type**) إلى النوع **object** أو إلى أي **interface type** يتم تطبيقه بواسطة هذا النوع القيمي. 
ولما انفذ ال boxing بيحصل ان بيتعمل New Object في ال heap وبياخد نسخة من ال Value type دي يخزنها فيه 
C#

```
int i = 123;
```

The following statement implicitly applies the boxing operation on the variable `i`:

C#

```
// Boxing copies the value of i into object o.
object o = i;
```

The result of this statement is creating an object reference `o`, on the stack,

![[Pasted image 20251111200936.png]]
فبقي عندي نسخة اخري من i ولكن مخزنة في ال heap وال o ده هو ref من class Object شايل عنوان ال i الي بقا في ال Heap عشان يخزن القيمة بتاعت ال value type 
في حاجة كمان افرض انا غيرت في قيمة ال I دي هل هيتاثر ال i الي في ال heap كمان وتتغير اكيد لا فكدا مثلا لو خليت i بقت ب 20 ف ال o لما اجي اطبعها هتطبع 123 
- القيمة الأصلية (`i`) والقيمة المغلفة (`o`) يتم تخزينهما في **مواقع ذاكرة مختلفة**.
    
- لذلك، يمكن أن يحمل كل منهما قيمة مستقلة عن الآخر.  
    عندما غيّرنا `i` إلى 456، لم تتأثر القيمة داخل `o` لأنها نسخة أخرى محفوظة داخل **heap**.

## Unboxing
Unboxing is an explicit conversion from the type `object` to a [value type](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-types)
تتكون عملية **Unboxing** من خطوتين رئيسيتين:
- **التحقق من الكائن (object instance)** للتأكد من أنه فعلاً **boxed value** من النوع المطلوب.
- Copying the value from the instance into the value-type variable. 
The following statements demonstrate both boxing and unboxing operations:

C#

```
int i = 123;      // a value type
object o = i;     // boxing
int j = (int)o;   // unboxing
```

![[Pasted image 20251111201743.png]]

لكي تنجح عملية **Unboxing** أثناء وقت التشغيل (**runtime**) لا بد أن يكون:

- الكائن الذي نحاول فك تغليفه **قد تم إنشاؤه أصلاً بواسطة عملية Boxing** من نفس نوع القيمة.
    

إذا حاولت:

- عمل Unboxing لكائن **null** → ستحصل على **NullReferenceException**
    
- أو عمل Unboxing لكائن من **نوع غير متوافق** → ستحصل على **InvalidCastException**

![[Pasted image 20251111202059.png]]
دي طبع عادي 18 بعملية ال unboxing 

- القيمة `18` هي **value type** (من نوع `int`).
    
- ولأنك بتسندها لمتغير من نوع `object`،  
    الـ **CLR** (مشغّل الكود) هيعمل **Boxing** تلقائي (ضمني).
    

يعني:

- هينشئ **كائن جديد في الـ heap** يحتوي على القيمة 18.
    
- والمتغير `o` (الموجود في الـ stack) هيكون **مرجع (reference)** يشير إلى الكائن ده في الـ heap.
    

📦 النتيجة:

> تمت عملية **Boxing** (تحويل int → object)

---

### 🔸 الخطوة 2:

`int j = (int)o;`

هنا:

- `o` عبارة عن كائن (object) في الـ heap بيحتوي على int.
    
- وإنت بتعمل **casting صريح (explicit cast)** علشان تستخرج القيمة منه.
    

اللي بيحصل هنا:

1. الـ CLR بيتأكد إن الكائن `o` فعلاً بيحتوي على **int** (مش نوع تاني).
    
2. بعد التأكد، بياخد القيمة (18) من داخل الكائن.
    
3. بينسخها مرة تانية لمتغير جديد في الـ stack اسمه `j`.
    

📤 النتيجة:

> تمت عملية **Unboxing** (تحويل object → int) 


### ليه العملية دي مكلفة (Performance Issue)؟

لأن:

- في **Boxing** بيتم إنشاء **object جديد في heap** (يعني تخصيص ذاكرة جديدة).
    
- في **Unboxing** بيتم عمل **casting** صريح عشان ترجّع القيمة.  
    وده كله بياخد وقت وذاكرة أكتر من التعامل المباشر مع القيمة في الـ stack.

 boxing and unboxing are computationally expensive processes. When a value type is boxed, a new object must be allocated and constructed. To a lesser degree, the cast required for unboxing is also expensive computationally.


# Interface 
##### Interface => Contract بين الي هينشأه والي هيستخدمه 

- يعني لما class او struct  يعمل implement لواجهة (interface)، هو **مجبَر يطبّق كل الدوال اللي موجودة فيها**.

ببقي عايز اطب ال Generalization لما تكون ال classes not related ببعض يعني مش من نفس ال Domain 
زمان لو عايز انفذ Fun معينة علي اكثر من class مختلف كنت بطبق concept Polymorphism عشان استخدم fun واحدة تشتغل مع كله ب implementation مختلفة وده كنت اقدر اعمله امتي لو كل ال classes دي بتورث من نفس ال parent Class لكن طب لو لا وهما اصلا مالهمش دعوة ببعض اعمل ايه ف الحالة دي 
- فلما يكون بقا في كذا class مش جاين من نفس ال domain او نفس ال business يبقي مستحيل يورثوا من نفس ال class 
- يبقي نطلع بحاجة هنا ان مثلا الراديو بيكلم والشخص بيكلم هل كدا يعني انهم جاين من domain واحد لا بردو العربية بتتحرك والشخص بيتحرك هل كده انتوا الاتنين جاين من class واحد بردو لا 
- يبقي مش كل لما نلاقي بعض ال classes مشتركين في بعض الصفات و action نترجم ده انه علاقة inheritance 
_______________
-  الشروط الي بتبقي داخل ال Interface الي اي حد هيستخدمة او Implement ال Interface لازم ينفذها كلها بتبقي عبارة عن ايه _مجموعة من ال Methods & Properties_ ماينفعش اكتب fields يعني variable يعني و by default كل ال funs الي في ال Interface is Abstract Methods يبقي مكتوب لها ال Signature بس من غير اي body ومش بكتب قبلها كلمة Abstract لانها by default كده و by default بردو هي مالهاش body وايضا المفروض ماحطش قبلها اي access modifiers  بس ضفوها جديدة مش عارف ليه الان هنعرف قريب 
- واول ما implement Interface معين لازم ابقي كاتب كل حاجة فيه بنفذها بنفس ال Signature بالظبط يعني لو لقيت function هي public ,ومش بترجع حاجة لازم يبقي عندي نفس ال function نفس الاسم تكون public بردو نوعها void بردو انها مش بترجع حاجة يعني كل حاجة بالظبط هو الاختلاف فاني بحط بقا implementation علي مزاجي لل method دي

this is interface 
![[Pasted image 20251111232012.png]]
and this is class implement this interface 
![[Pasted image 20251111232105.png]]

![[Pasted image 20251111232518.png]]
ده class بورث من class اخر وبي implement ال interface عادي اهو وايضا Keyword ال Override لا تؤثر علي ال Signature بتاع ال interface  في حاجة عادي جدا  

انت بت implement ال Contract يعني انت موافق علي شروطة كلها ف هتعمل او تنفذ كل حاجة يقولك عليها ال interface 

- ما اقدرش اعمل object من Interface لكن ينفع اعمل object من class بي implement ال interface ده واشاور عليه ب ref من ال interface ده
![[Pasted image 20251111232903.png]]
لكن ده اقدر اعمل كدا عادي 
![[Pasted image 20251111232934.png]]


- لو في class بيورث من ال class بي implement ال interface هيبقي هو كمان بردو اكنه بي implement ال interface عادي جدا مش لازم يعمل ال fun move الي موجودة في ال base ألي هو عاملها implementation بنفس ال signature الي في ال interface الي عامله implement 
____________
يبقي ال Interface هو contract بين الي عمله creation وبين ال هيستخدمة او هيعمله implement 
وبلجأ لل interface لما احب اعمل generalization مابين classes مش related ببعض علي مستوي ال business او مش من نفس ال domain  

____________
ايه الفرق بين ال Interface & abstract class 
- ال Interface لازم كل الmembers الي فيه abstract 
- لما Implement Interface لازم اعمل Implementation لكل حاجة فيه 
- ال abstract class مش لازمة كل ال members تكون abstract 
- ال abstract class مش لازم Implementation كل حاجة فيه عادي 
- ان بعمل ال interface لما يكون ال classes الي عايزهم ينفذوا function معينة هما مش related لنفس ال  business  لكن ال abstract class لما يكونوا كلهم وارثين منه
- فهما علي مستوي ال logic هما مالهمش علاقة ببعض اصلا. 
____________
ال class الواحد يقدر ي implement اكثر من Interface وده مش معناه انه بديل ل multiple inheritance ليه عشان ده concept وده concept اخر
اكتب الاول برث من class ايه ثم كومة ال list بقا بتاعت ال Interfaces وهو بينتهي عادة ب able او tre 

الحتة دي بقا مهمة اوي 
`internal interface Italkable : IMovable`
`{`
    `void talk();`   
`}`
ده interface بي implement another ف هنا الفكرة ف ايه اني لو عايز من class اعمل implement ل interface Italkable يبقي بردو لازم implement كل حاجة موجودة في IMovable يعني ال methods الي في ال 2 وهكذا بقا
الافضل وانا ب implement interface من class معين وال interface ده بي inherit من interface اخر ف اكتب ال 2 ك readability هو صح اني اكتب ال interface الي بي implement الاخرين بس لوحدو بس ك readability اكتب كله افضل 
-  ينفع Interface ي Inherit من Interface اخر اه وهنا بنسمي العلاقة دي inheritance وممكن بردو ي Inherit من اكثر من interface
- ال Struct ماينفعش يورث من حد ولكن ينفع ي implement interface عادي
ازاي variable من struct اشاور عليه ب ref type ف هنا دور ال Boxing 

في حاجة بقا اسمها Explicit Implementation لل interface ده غير ال implicit الي هو التقليدي الي بنعمله 
في بعض الاحيان هبقي عايز انك لما تنفذ function معينة في ال interface تكون بتنقذها عن طريق فقط ref من ال interface ده بمعني اني لما اعمل object من class وعايز انفذ ال fun الي عملها Implementation بعد ما عملت implement لل interface ف عايز لما اعمل ال object ده ماقدرش انفذ ال method دي اقدر فقط لما اكون عامل ref من ال interface بيشاور علي object من ال class 
- وده ليه بضطر اعمله لان ممكن ال class تعمل Implementation لاكثر من interface فانا مش عايز الغبط ال user ألي بيستخدم ال class بال functionality بتاعت ال class نفسها وال method الي اجبرت عليها وانا بعمل Implementation لل interfaces 
- فهنعمل ده ازاي باني احول ال implicit ل explicit 
بعمل كدا لل functions 
![[Pasted image 20251112072020.png]]
وهنا مش كاتب access modifer لان غصب عني ال explicit بتبقي ال function Public 
وبطريقة دي مقدرش access ال method move دي غير ب ref من ال interface فقط

![[Pasted image 20251112072417.png]]

الاستخدام المهم الاخر لل explicit Interface اني مثلا في class بعمل implementation لاكثر من interface ومن ال interfaces دي بالصدفة لقيت ان في two Interface مالهمش علاقة ببعض بس عندم نفس ال signature بتاع اسم method معينة فف الحالة دي هبقي مضطر اعمل لكل واحدة فيهم implement عندي ب explicit 
عشان اقدر اعمل ده

![[Pasted image 20251112073329.png]]

ولو عملت واحدة وواحدة يعني واحدة implicit والاخري خليها explicit ل interface من ال 2 ف الاخر ال implicit بشكل اوتوماتيك هيبقي لل interface الاخر 

دلوقتي عندي Class اسمه Array جاهز في ال C# وفيه Method اسمه Sort دي بديها اي Collection من اي نوع تعملي Sort له يعني حتي لو اديتها Collection من Employee المفروض بردو تعملي sort له بس في مشكلة هنا بقا هو لو هيعمل Sort لل Employee هيعملوا علي اساس ايه ال ID ولا ال Salary ولا ال Name ولا ايه بالظبط ففي مشكلة هنا ان ال Method Sort اولا هي مش عارفه ايه الي جايلها عشان تعمله Sort وايضا بعد مايجيلها تعملها sort بناء علي ايه 
- فهنا الي بيعملوا Fun Sort اكيد فكروا احنا عايزين نعمل Sort لاي Array في الدنيا اي نوع بقا integer او Employee او اي حاجة ف احنا هنا عايزين تعمل ايه ن generalize ل Action معين الي هو ال Sort 
قهينور في دماغي علطول ايه ال Interface اكيد  فانا هنا ب generalize ل Action بس ل datatypes مش related ببعض 
فاي حد عايز يستخدم Method Sort لازم ي Implement Interface اسمه _IComparable_  فانا قابل للمقارنة 
وده ال Defination بتاعة
c
جواهة function اسمها Compare to زي مانت شايف اهو وتاخذ input parameter من نوع Object وترجع integer طب ازاي 
هتقارن two object ببعض لو ال object رجع 1 يبقي الاول اكبر لو 0 يبقي زي بعض طب لو -1 يبقي التاني اكبر طب فين ال 2 object اصلا في واحد هيعمل call لل fun واخر ك Input parameter 
ف كدا لازم اي حد هيشتغل معايا انا ك Method sort لازم ي implement I Comparable والي هيبعت ك input لل method هيبقي list من _IComparable_ ولما يبعت كدا هبقي واثق ان كل element بي implement _IComparable_ وعنده method compare to فهم

![[Pasted image 20251113210949.png]]
فهنا بقا انا هقرر هقارن علي اساس ايه ال Id بقا او Name او Salary براحتي بقا واقدر بقا وقتها ابعت Employee ده ل method Sort الي داخل Class Array 
![[WhatsApp Image 2025-11-13 at 21.27.13_0701c08c.jpg]]

`public int CompareTo(object obj)`
`{`
    `if (obj is Employee emp) {` 
      `if(this.ID >emp.ID)`
            `return 1;`
      `if(this.ID <emp.ID)`
            `return -1;`
      `return 0;`
    `}`
    `return 1;`
`}`

![[Pasted image 20251113212835.png]]

![[Pasted image 20251113212856.png]]
- ليه وانا ببعت ال int arr لل sort مخليتش ال arr الي من نوع integer دي ما خليتش ال array دي ت implement ال _IComparable_ لا لو دخلنا علي Struct Integer دي هنلاقي انها بت Implement _IComparable_ وحاطط Implementation لل CompareTo 
في نسخة من Icomparable وهي ال generic دي هتخلينا نستغني عن اننا ن Check اصلا الي جاي ده ايه مانا خلاص عرفت هو ايه وهنعمل كدا  
![[Pasted image 20251113225747.png]]

![[Pasted image 20251113225806.png]]

وممكن استغني عن الكلام ده كله واكتب سطر واحد فقط وايه هو 
![[Pasted image 20251113225941.png]]
فهنا انا بستخدم ال Compare To بتاعت ال Integer لاني عارف انه بي Implement Icomparable وال ID هنا هي integer 

- ال Property عادي تبقي موجودة في ال interface وتتكتب auto 
في مشكلة الان وهي اني مثلا عملت interface فيه شوية methodsوايضا properties ف انا في class معين عملت Implement لل Interface دي ف شوية عايز اغير ال interface ده وازود عليه method او property ف كدا ال class بتاعي ه break لازم اعمل Implement لل حاجة الزيادة دي عشان  ال compiler هيعترض 
وهيجبرك بقا تفتح ال class و Implement الحاجة الجديدة دي 
ف ايه الحل بقا عشان نخلي اني عادي ازود Method او property ومأيثرش علي الي عامل Implement لل Interface دي 
بقا مسموح اننا في .NET 8 اننا نعمل Implementation لل method داخل ال Interface وده مش بيهدم concept ان لازم تكون ال Method دي abstract ولا انها تكون public لا ال Concept زي ماهو عادي فهو تواجد ال Implementation في ال Interface ليه عشان يحل مشكلة ان لما اوزد Method زيادة مايحصلش break لاي كود عامل Implement لل interface دي  فانا بلجأ للوضع ده لما اكون عملت ال interface واديتة لكذا حد بقا وبعدها عايز ازود حاجة فيه ف عشان كدا بعمل ده اني ازود method الزيادة 
بس عادي بردو ممكن استخدمها عندي وساعتها hide ال default Implementation بتاع ال Interface الي لسه مزودها وهاخد الي انت عامله وهي ال method اصلا بتبقي موجودة كمان عادي بدون ما اعمل Implementation ليها اخر بس بتبقي موجودة ك Explicit فقط يعني اقدر اوصلها فقط عن طريق ref من ال Interface 

## المشكلة دي اسمها:

# **Breaking Change**

لإن أي تعديل في الـ Interface _بيفرض إجباريًا_ تعديل على كل Class بيستخدمه  
وده فظيع جدًا في الأنظمة الكبيرة.

---

# 👨‍🔧 حل المشكلة:

#  **Default Interface Methods (DIM)**

C# سمحت إنك تكتب Implementation افتراضي داخل الـ Interface:

وبكده:

- مش محتاج تعدّل أي Class قديم
    
- أي Class جديد يقدر يعمل Override لو حب
    
- النظام مش هيكسر لما تضيف Methods جديدة
    

---

#  **ليه ده مهم؟**

## 1️⃣ **Backward Compatibility**

لو عندك آلاف الـ classes — مش هتحتاج تعدّلهم كلهم لما تضيف Method جديدة.

## 2️⃣ **تطوير الـ Interfaces من غير ما تكسر الكود القديم**

مهم جدًا للشركات اللي بيستخدموا libraries مشتركة.

## 3️⃣ **توفير سلوك افتراضي (Default Behavior)**

زي Java من زمان.

## 4️⃣ **تحسين التصميم (Design Flexibility)**

في حاجات مش مناسبة تكون abstract في class  
ومش مناسبة تكون requirement في interface  
لكن مناسبة كسلوك افتراضي.

________________

- Interface I comparer => انا بقارن بقا اصلا 
ده هنسرش عنه
# دي هنسرش عنها ها 
## في حاجة اسمها Ovariant و Conravriant واختصار variance 


[[C_Sharp/Day5|Day5]]











