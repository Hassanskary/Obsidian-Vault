# **إيه هو الـ IComparer؟**

هو **Interface** بيستخدم لمقارنة **اتنين من نفس النوع** (Two objects of the same type)،  
وبيُستخدم غالبًا مع:

- ترتيب Arrays و Lists
    
- ترتيب البيانات في Collections
    
- التحكم في شكل Sorting حسب اللوجيك اللي إنت عايزه 

# **ليه نحتاج IComparer؟**

لإن الترتيب الافتراضي (Default Sorting) بيعتمد على:

- CompareTo() في IComparable  
    لو النوع بتاعك مش معمول له CompareTo  
    أو  
    عايز تعمل Sorting _مش الافتراضي_
    

يبقى لازم تعمل **IComparer**.

---

#  مثال: عندك List of People

وكل Person عنده:

- Name
    
- Age
    

لو عملت:
`people.Sort();`
`هيدور على **IComparable<Person>**`  
ولو مش موجود → Error.

ولو موجود → هيستخدم الترتيب اللي انت عامله داخل الـ Person.
لكن لو عايز ترتيب مختلف _مرّات_  
مثلاً:
- ترتيب بالاسم
- ترتيب بالسن
- ترتيب بالاسم عكسي
- ترتيب بالسن عكسي
هنا بقى ييجي دور **IComparer**!
---

`#  طريقة استخدام IComparer<T>`
هو ببساطة Interface فيه Method واحدة:
``int Compare(T x, T y);``
- لو رجعت **سالب** → x أقل من y
- لو رجعت **صفر** → x = y
- لو رجعت **موجب** → x أكبر من y
---

#  مثال كامل وسهل جدًا

## 1️⃣ Class Person

`public class Person {`    
`public string Name { get; set; }` 
`public int Age { get; set; }`
`}`

---
## 2️⃣
`public class AgeComparer : IComparer<Person>`
`{`
    `public int Compare(Person x, Person y)`
    `{`
        `return x.Age.CompareTo(y.Age);`
    `}`
`}`
## IComparer للترتيب حسب الاسم

`public class NameComparer : IComparer<Person> {`   
`public int Compare(Person x, Person y)`
`{`     
`return x.Name.CompareTo(y.Name);`
`}`
`}`
### لو استخدمت IComparer

تقدر تعمل **10 طرق ترتيب** من غير ما تغيّر الـ Person نفسه.
__________
## IEnunmrable 
في مشكلة الان وهي اني لما ابقي عامل My List وعايز iterate عليها هعرف عدد ال index ازاي بتاعت ال list دي 
فممكن اعمل حاجة زي كدا 
![[Pasted image 20251116003225.png]]
طب لو ال MyList دي الي انا عاملها مش Indexable يعني طبيعة ال Structure انه مش بي allow اني اوصل لل index بتاع ال List دي زي ال Stack مثلا او Queue فانا في الحالة دي مش هقدر Iterate علي ال List بتاعتي دي بواسطة ال Index او هنا باستخدما Get By Index مثلا زي كدا 
ففي الحالة دي مش هقدر iterate علي الي ال list بواسطة ال for loop 
ف هنفرض بقا ان ال list الي معايا مافهاش Function get by index دي ف ازاي بقا هقدر iterate علي ال Items الي في ال List والمشكلة ان ال list دي بداخل ال Class هي Private member 
فانا عندي class فيها مجموعة Items او collection وانا عايز الف عليهم ومعنديش fun بت get by index وهما private 
ففي حل Standard الي هو Iterator design Pattern 
# **"يوجد حل Standard"**

معناها ببساطة:  
**فيه طريقة مُعتمدة – متفق عليها – مُتعارف عليها – وبتُستخدم بشكل رسمي ومتكرر لحل**

فواحدة من الطرق الي بعمل بيها iterate علي اي Collection وهي ال Foreach 
مثال شبة كدا 
![[Pasted image 20251116005525.png]]
فما معني الي انا كاتبة ده مثلا 
ف ال For Each هي بتلف علي كل item في ال arr ف ده معني اني كاتب in arr وكل item بيلف عليه هيحطة في variable الي اسمه x اشتغل عليه بداخل ال foreach اطبعة بقا او اعمل فيه اي حاجة 
بس لو جيت اطبق الكلام ده علي ال MyList الي انا عاملها هلاقي ال Compiler معترض طب ليه 
والاقية بيقولي كدا 
![[Pasted image 20251116010014.png]]
لان myList ده مش فعليا ال array بشكل Direct هي يادوب object منه دي اولا 
وحتي ال list او ال array الي بداخل ال class الي منه ال Object ده هي private فانا ك For Each ماليش Access عليها 
- ففي حل هنعمله بقا هيحل المشكلة دي 
- وايضا الحل يشمل ايه ان اشمعنا ال object من array int اشتغل عادي مع ال for Each ومع ال My list لا ف اكيد ال array الي من int دي عامله حاجة خلت ال foreach تشتغل معاها عادي بدون مشاكل 
- يبقي المشكلة اننا عندا class فيه شوية data واحنا عايزين ن iterate علي ال data دي بقا
ف My List دلوفتي فيها data فانا ك Foreach عبارة عن Consumer عايز Consume ال data دي اوصلها يعني واتعامل معاها ف المشكلة ان ال Consumer الي من برا ده الي هو ال For Each مش قادر يشوف غير Object MyList فقط لان ال Items او ال data ألي من جوا ال class هي Private ف عشان كدا هو مش قادر يوصلها 
- ف الحل اننا هنوفر وسيط في النص بين ال 2 وهو هيبقي Object من class وسيط 
- ف ميزة ال Object ده ايه ان ال Consumer هيقدر يتعامل معاه بشكل مباشر وانه بيقدر بردو يشوف ال Private Members بتاعت ال class ف ازاي بيشوفها دي قصة تانية هنحكي فيها بعدين 
- ![[Pasted image 20251116015007.png]]
فاحنا شوفنا الحل من برا عايزين بقا نجزء كل حل ونعرف هيتعمل ازاي 
اولا عايزين نوفر class الي هو الوسيط ده ويقدر ي access ال private Members طب ازاي باننا نعمل ال class ده Inner Class او Nested class 
ف تعالي نكلم شوية بقا علي nested Class او ال inner دي 
- اولا مش هقدر بشكل مباشر اوصل ل data لاي class منهم 
- ![[Pasted image 20251116015906.png]]
فمقدرش اعمل access لاي واحد منهم بشكل مباشر ولكن لو عملت object من Outer في class ال inner هقدر access ال Private member ده في ال inner عادي 
وده الحل اهو 
![[Pasted image 20251116020552.png]]

# Nested Types (C# Programming Guide)

A type defined within a [class](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/class), [struct](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/struct), or [interface](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/interface) is called a nested type. For example

C#

```
public class Container
{
    class Nested
    {
        Nested() { }
    }
}
```

**Nested type** = نوع (class, struct, enum, delegate, أو interface) مُعرّف _جوّه_ نوع آخر.  
مثال اسمه الكامل: `Outer.Nested`.
فانا بلجأ لده امتي : 
تحتاج لنوع يستطيع **الوصول إلى الأعضاء الخاصة** للحاوي (private/internal) بدون كسر encapsulation.

##  **السبب ببساطة الشديدة:**

### **ال Nested classes اتعملت عشان:**

1. **تنظيم الكود** بدل ما تملأ الـ namespace بكلاسات مالهاش لازمة بره.
2. **إخفاء التفاصيل الداخلية (Encapsulation)** — تخلي بعض الكلاسات "private" ومحدش يقدر يشوفها غير الكلاس الأب.
3. **ربط Types ببعض** لأنها منطقياً تخص بعضها.  
4.  **التعبير عن علاقة “belongs to”**
ال Type منطقيًا جزء من Type آخر. 
- ف المهم حاليا اني لو معايا object من ال Outer في ال nested اقدر في ال nested اشوف ال data private الي في ال base او ال outer ده لكن العكس لا ها 
 ومقدرش بخارج ال class دي او في ال main اني اشوف ال inner او ال nested class ده لكن عادي اقدر اشوف class Outer 
 بس ممكن اوصل ليها بطريقة دي 
 ![[Pasted image 20251116025259.png]]
 بس لو عامل ال class داخل ال Outer عامله Public فقط فف الحالة دي اه اقدر اعمل كدا في ال main ولكن لو عامل ال Class Private ف مش هقدر اشوفه خالص 
 ف دلوقتي ال Object الي من class الوسيط ده هيبقي عبارة عن inner او nested class بداخل ال Outer الي هو هيبقي My List ومن هنا هيقدر ال Consumer الي هو for each انه يوصل لل private members الي في class My List 
 فانا كوسيط مش هقدر اجيب ال array كلها اكيد ولا هبقي عارف نوع ال array دي اصلا ايه هي linked list ولا stack ولا هي ايه بالظبط مش هبقي عارف ف هو الوسيط بس دوره ان في كل iteration بيجبلي item من ال array دي لاني ف الاخر اصلا بتعامل مع الوسيط اصلا 
 - طب دلوقتي انا هوصل ل class الوسيط ده ازاي اصلا اولا عايز ابقي عارف اسمه ايه طب لو فرضنا اني عرفت اسمه هجيب ال object من ال class الوسيط ده ازاي ومين هيدهولي اصلا ف المفروض من Class My list هو الي يديني ال object الخاص ب ال class ألوسيط الي هو Inner بداخل class my list 
 يبقي ك logic المفروض class My list يوفرلي function جواه ترجعلي object من ال class ال inner 
 - يبقي بعملومية اسم ال class inner و توافر fun داخل class My List اقدر اخد object من ال class ال inner ده واخد object منها الي هو ال object الوسيط الي هيوصلني لل private Member 
 طب انا بقا عايز Generalize الموضوع ان يبقي اي class فيه collection يقدر يرجعلي اسم ال class ال inner ألوسيط ده عشان اخد منه Object واقدر اني اوصل لل private fields بداخل ال class الي فيه ال collections 
 ف عشان ن Generalize المفروض هنعمل ايه Interface اكيد ف ده الي هتحتاجة ال Foreach انها هتبقي عايزة اسم ال class وايضا اسم ال fun الي هترجع ال object من ال class ال inner ده الي هيبقي من اي نوع class به collection privates عايز اوصلها عشان iterate بيها من خلال ال Consumer For Each 
 لان ال for each بتشتغل علي type له collection جواه private عايز يوصلها ف ال for each هتقول انا ه standard الموضوع الناس دي جاية من classes او structs مختلفة فلو عايزين اوصل لل data بتاعتكوا و iterate عليها لازم كلكوا تعملوا implement ل interface وتلتزموا بال contract الاتي IEnumrable يعني انا قابل ان يتلف عليا  
 طب ليه ال Interface ده لانك اكيد هتبقي عامل implement ل fun داخل ال interface ده اسمها get enumerator  دي __GetEnumerator__ ف ال for each هتستخدم ال GetEnumerator ده ليه عشان تجبلها object من الوسيط عشان تستخدمة عشان تلف في ال collection الي جوا 
 ![[Pasted image 20251116035005.png]]
	 طب جالك يعم الوسيط ال object بقا الي من ال class الوسيط ده نوعة ايه فانا معرفش فانا مش هاممني نوعة ايه اهم حاجة يبقي فيه funs معينة عشان دول هستخدمهم عشان الف علي ال items ف ال GetEnumerator هي بترجع حاجة من نوع __IEnumerator__ يعني انا المسئول عن اللف ده انا الوسيط يعني ف __IEnumerator__ ده بقا اصلا جواه ايه 
	 ![[Pasted image 20251117071740.png]]
	 كل الي تعرفة For Each عن ال class الوسيط انه بي Implement __IEnumerator__ ف اكيد عنده property Current وايضا Fun Move Next الي برتجع bool ف باختصار لل Fun دي هترجع true لو لسه فيه items موجودة و false لو خلصت 
	 فكل شوية ال Foreach هتروح لل Enumerator تقولو يعم هل Move Next فولو لقي الوسيط ان اه في item تروح ال fun مرجعة True فتروح ال تقولو طب هاتلي ال Current 
	 فكل لفة بيحصل ايه ال Foreach هل Move Next اه رجع True تروح Move Next جايبة ال Current ومدياه لل for each وهكذا مع كل iterate 
	 يعني الكود الي انا كتبتة ده يترجم لايه ؟ 
	 `foreach (int x in arr) {` 
   `Console.WriteLine(x);`
 `}` 
 - اولا لكدة  `  IEnumerator Ienum =arr.GetEnumerator();` لان بما ان ال array بت implement ال I Enumerable فاذا هي عندها fun ال GetEnumerator الي برتجع الوسيط فكدا انا معايا الوسيط الي هنا هو _Ienum_ طب وبعدين فكل مرة او كل كل iterate يعني ال For Each هتسال ال Ienum ده هل Move Next ولا لا ف الي هيحصل ايه ف ال Foreach هتعمل While loop عشان تت check 
 - ![[Pasted image 20251117073627.png]]
 - ف كل لفة اكنه بيسأل هل في items عشان ا Move فيشوف الوسيط لو فيه رجع true استقبل ال Current ده ف variable واتعامل معاه وهكذا كل لفة لغاية لما ترجعلة ال Move Next ان مافيش items ف يبقي خلاص يطلع من ال loop ف حرفيا دي ال foreach هي شغالة ازاي من جوا من ما وراء الكواليس 
![[Pasted image 20251117073948.png]]
- فحرفيا الكود الي معمول عليه highlight ده هوهو الي تحتية بالظبط 
الوسيط هو object من class بي implement __IEnumerator__ وبما انك عندك ال interface ده يبقي عندك fun Move Next وال Current Property 
### this is Implementation in Class My List 

![[Pasted image 20251117074900.png]]
واتفقنا ان ال class ده هيبقي هو ال class الوسيط ولازم يكون بيقدر ي access ال members ال private في ال class My List
فانا المفروض اعمل Implementation لل حاجات دي دلوقتي في ال class الوسيط 
![[Pasted image 20251117075929.png]]

الي هو قدرت فيه اعمل كدا دلوفتي 
![[Pasted image 20251117080006.png]]
بس الحاجة الحلوة اننا بس بنفهم اصل الحاجة ايه بعد كدا هنتعامل مع حاجات جاهزة هي هتكون already عامله Implementation للحاجات دي بس احنا عشان لازم نكون عارفين اصل الحاجة ايه 
- عايزين بقا دلوقتي نروح اننا نشوف الموضوع شغال ازاي بين الوسيط وال class My List 
دلوقتي انا في ال class الوسيط عايز اعمل ايه عايز اوصل لل array الي في mylist بس ف عايز ال ref منها بيشاور علي Current Object الي في ال My list عشان مش هعمل اكيد انا object جديد داخل الوسيط 
ف عايز ال current object ف هي الفكرة باني عايز object الي من My List الي فوق مش لسه عمل واحد جديد في ال class الوسيط طب اوصل ازاي لل object الحالي بتاع ال My list هو انا طيب بعمل ال object الي من Iterator فين في ال ال Get Enumerator بداخل ال class My List صح ؟ فممكن اعمل ايه ابعت مع creation ال object ال ref this الي بيشاور علي ال Current Object 
فده الي هيحصل 
![[Pasted image 20251117082114.png]]

![[Pasted image 20251117082118.png]]
فلان انا معايا object من ال iterator الي هو الوسيط هيرجع لل for each وال object الي من ال iterator ده معاه ref من my list بيشاور علي Current Object بتاع My list الي فيه ال data بتاعت ال array ال private الي يقدر يوصلها ال iterator عشان هو معاه object من ال outer الي هو my list وال iterator يقدر يشوف ال private الي عنده عشان هو inner class داخل هذا ال outer 
- الوسيط الي ف النص ال iterator عشان يقدر يجاوبك ان في items ولا لا هيحتاج هو يبقي عارف اصلا هو عدا علي كام item عشان يقارن وي check ف عشان كدا هعمل variable اسمه index عشان ابقي عارف انا وصلت لفين في الوسيط وثانيا بقا هعمل implement لل move next عشان اشوف هل هترجعلي true عشان اخد ال current Item ولا لا ف ب check هل في items ولا لا ف الاول هقوله index++ شوفلي الي بعد كدا يعني ف هقارن هل ال index الي في الوسيط هل اقل من ال او يساوي ال current index الي في class My list لو اه يبقي ال fun كدا Move Next هي زودت ال index واحد وايضا هترجع true فف الحالة دي هجيب ال current الي هو ال item من ال array الي في my list وكذا كل لفة هعمل نفس الحوار لو true يبقي هيجيب ال item الي بعديه في ال array الي في class My List وهكذا لغاية ما يلاقي انه عدا ال current index الي في class My list يبقي كدا انا عديت علي كل ال item ف ال Move Next ترجع false ف اطلع من ال for each او ال loop وده الكود

![[Pasted image 20251117085551.png]]

من بعد اول خطة الي هي ب get فيها الوسيط الي هو ال enumerator مش هيروح ال for each لل my list تاني مانا خلاص خدت منك الي انا عايزو 
معني كدا بردو اني لو عملت كدا 
![[Pasted image 20251117091400.png]]
ال for each هت iterate 2 ثم 2 وكذا فهي مش بمزاجها انا الي بقرر عايز iterate ازاي انا مجبر اه ل signature معين اعمله لكن ال Implementation زي مانا عايز انا الي اقرر عايز اعمل ايه 
- خلي بالك انت مع كل for each هو مش هيعمل reset لل index هو بيعمل يعتبر ليه لاني مع كل for each اول حاجة بعملها اصلا اني ب call Get Enumerator الي هي بتعملي ايه => New Object ب ال data من الاول اكيد ب index جديد من ال object
لو انا خليت اني اتعامل Direct مع نفسي او في المثال ده يعني ال array My List ففي الحالة دي مش هقدر اشغل اكثر من for each في نفس الوقت واستفاد من ال threading 
لكن لما اشتغل مع الوسيط هي في كل مرة بترجع وسيط جديد ومختلف حتي لو الطلب كان في نفس الوقت 
ال method  reset دورها انها تعمل reset لل Index ترجعة ل -1 اه ولكن بيستخدمها فقط لما اعوز اعمل calling لل get Enumerator بايدي فقط 
- هل منطقي ك Logic مش كود ان يبقي عندي اكثر من array داخل ال class واعمل عليهم iteration برا طبعا الاجابة لا اكيد ك logic ده غلط 
- الميزة في foreach اني في كل مرة برجع object جديد خالص من ال class الوسيط 
_______________________
- ال Compiler في حالة ال array العادية الي بتسخدمها مش بيحول الي بتكتبة ل while و يرجعلي Object وسيط وكل الكود ده لا ال Code Optimizer في ال Compiler يادوب بيحول ال for each باعت ال array ل for loop عادية عشان ك performance wise الافضل ده يحول ده ل for loop افضل من انه يخليه الشكل الي كنا عاملينة لكن في ال classes الاخري الي بعملها ويبقي فيها list او array ف لا بيحولها للطريقة الي قولنا عليها 

#### Object Initializer 
 هو حاجة مش بتفرق علي مستوي ال Concept ولا ال performance هو لا اكثر من انه بيخصتر الكود عليك عشان يسهل عليك كتابة كود ويبقي الموضوع clean code اكثر 
 فهي Syntax Sugar بتخلي الطريقة افضل في الكتابة وايضا ال statements بتبقي اقل 
 فبدل ما كنت بكتب كدا 
 
            Employee e1 =new Employee();
            e1.Id = 10;
            e1.Name = "hassan";
            e1.Salary= 3000;
فممكن اعمل كدا باستخدام Concept ال Object Initializer 


            Employee e1 =new Employee() { Id =10, Name ="Hassan", Salary=3000};
فبين ال care braces بقدر اني initialize ال public fields او ال Property 
لكن ترتيب ال execution مرجع للاصل بينفذ ال Constructor الاول اكيد ثم ال initialization وايضا اقدر استخدم ده مع اني نوع Constructor ومش لازم اني initialize كل ال fields أكيد ممكن حاجة واحدة او2 او زي مانا عايز يعني ومع ال parameter less Constructor اقدر اني اشيل ال () بتوع ال Constructor 
اكتب كدا يعني وده option ها 
            `Employee e1 =new Employee { Id =10, Name ="Hassan", Salary=3000};`

___________
### Indexer 
هما في الاول فكروا في ان مش ك readability كويسة اني call fun get by index عشان اجيب element معين الي هي دي ` int x =myList.GetByIndex(0);` ك readability مش احسن حاجة ف دي طبعا افضل `mylist[0]`  اعمل ده ازاي في class فيها collection انا الي عاملها بس خلي بالك ده object بيحتوي جواه علي items الي هي array بداخله يعني ف مختلف عن الاراي العادية يعني ف عشان بقا اقدر اعمل حاجة زي كدا هحتاج ال Indexer 
- ال Indexer هو Special type من ال Property عشان هتبقي parameteralized Property يعني ايه باختصار هي property تقدر تبعتلها parameter ويبان كانه index داخل هذا ال object  
فازاي هعمل بقا ده 
هخلي ال property عادي ترجع item واحد من نوع ال datatype الي منه ال array  واغير الاسم عن ال private field بتاع ال array نفسها وهنا انا عايزها ترجع item واحد بس من ال array علي حسب ال index فهخليها تستقبل index وابعتة من برا
اولا فكروا باني عايز اكتب كدا 
 `public int items[int index]{`
      `get {`
          `return Items[index];`
         `}`
     `set{`
         `Items[index]= value;`
         `}`
     `}` 
بس المشكلة ف ايه اني من برا دي field في ال class My list فهضظر بردو اني عشان استدعي item ف ال array اعمل كدا 
`Mylist.Items[1];` 
فانا عايز اعمل كدا ع طول `Mylist[1];` فكدا انا مش عايز اكتب اسم ال property الي انا بنده عليها 
وكدا بقا اسم ال property اصلا هنا مالهوش اي لازمة 
![[Pasted image 20251125004504.png]]
ف عايز اتعامل باسم ال object علطول فكدا هنشيل الاسم وعايزين نبدله بحاجة عشان ماينفعش اكيد نسيب حاجة من غير اسم لازم نسميها
- فكدا كدا ال property هتتحول ل fun ف نسميها ايه بقا 
- بما ان اسمها مش فارق وبما ان لما تيجي تعملها calling من برا هتعمل ده ب object من ال Class اذا ف دايما ال indexer عندنا مالهوش اسم وهنحط keyword _this_ ف this فعناها ال property هتتنده ب object مباشرة من ال class 
فده الكود الصح الان فهو ده صح اه بس لازم طبعا اكون بعمل check علي boundry 
وفي ال set لازم بردو اعمل check علي ان ال index اقل من ال count عشان في الحالة دي انا هعمل replacing مش لسه هزود مكتن في ال memory عشان اضيف عنصر او index جديد في ال array 
![[Pasted image 20251125065353.png]]

طب هل ينفع يبقي فيه اكثر من Indexer في نفس ال class ف الاجابة ايه طب ازاي مش هو بيتحول في الاخر ل fun وفي operator overloading يعني عادي يبقي فيه بس نوع و عدد ال parameters يبقي مختلف طب نطبق ده ازاي ؟ 
فممكن اعمل ال list الي في ال class تكون generic اوقدر بقا اخلي ال index علي مزاجي ممكن يبقي اسم ممكن يبقي رقم integer ممكن ياخد two parameter اصلا كدا بقا 

الـ Indexer هو نوع خاص من الـ property بيسمح للكائن (object) نفسه إنه يتعامل كأنه array. 
عشان هو property اقدر ابعتلها input parameter 
يعني أقدر أكتب `obj[0]` أو `obj["key"]` علشان أقرأ/أكتب قيمة جوا الكائن، من غير ما أحتاج أستدعي method زي `GetItem` أو `SetItem`. 
يبقي هو - **Indexer**: للوصول إلى مجموعة قيم جوا الكائن باستخدام index (زي `Library[0]`).
> الـ Indexer في C# هو نوع خاص من الـ property بيسمح إن الكائن نفسه يتعامل كأنه array، يعني أقدر أستخدم الأقواس `[]` للوصول أو تعديل القيم جواه، بدل ما أستدعي methods زي Get أو Set.

 **الـ indexers بتحل مشكلة**:
- إنك عايز class معين يتعامل كأنه array أو collection مخصص.
    
- بتسهل الوصول للعناصر بجملة أنظف من إنك تستدعي دوال زي `GetBook(0)` أو `SetBook(1, "title")`.
- **Indexer** → للتحكم في **قائمة/مجموعة** من القيم داخل class.
- `class Library`
`{`
    `private string[] books = new string[5];`

    // Indexer
    public string this[int index]
    {
        get { return books[index]; }
        set { books[index] = value; }
    }
}

`Library lib = new Library();`
`lib[0] = "C# Basics";`
`lib[1] = "OOP Concepts";`
`Console.WriteLine(lib[0]); // C# Basics`

بعد الف ده كله والي اتناقنشاه في ال day دي ميكروسوفت ولاد الايه طلعوا عامليلنا ايه بقا حاجات جاهزة ك __Standard__ نستخدمها عشان تسهل عليها كل ده 

#### Collection => 
- هو عبارة عن object يحتوي علي مجموعة من ال Items 
فلو انت ينجم عايز تعمل class ويبقي فيه list او array و عايز ال class ده يبقي Itertable Object يعني قابل انه يتلف عليه فلازم اولا ت implement IEnunmrable 
طب لو انت عايز تبقي Countable Collection يعني عندك property اسمها count ويقدر ت add وكدا في ال list الي عندك روح implement Interface _Icollection_ 
- طب لو انت عايز تبقي Indexable Collection اعمل implement For __IList__
وهكذا بقا بنفس الفكرة ان كل ما تعوز تبقي حاجة هت implement يادوب interface معين يخليك الحاجة دي بنفس الفكرة وكل من دول ليهم نسخة generic و non generic وكل ال interfaces دول بي implement ال IEnunmrable 
- ال IEnunmrable ال generic بي inherit من ال IEnunmrable ال non generic
  ![[Pasted image 20251125072900.png]]

![[Pasted image 20251125072940.png]]

في بردو Ilist جاهزة اصلا 
![[Pasted image 20251130153331.png]]

وكلهم حرفيا بيعملوا Implement لل IEnumerable 
في الغالب بقا بعد ما لقينا كذا interface وحاجات جاهزة اصلا هي بت Implement ال IENUM ف مش هحتاج في الاغلب اني اعمل My own Collection 
لان Microsoft عاملة اكثر من collection جاهزة نقدر نتعامل معاها من ضمنهم ايه بقا 
بقا في Class __List__ 
![[Pasted image 20251130153916.png]]

ف ده في معظم ال functionality الي انا هحتاجها وزيادة كمان فممكن بجدية اعتدم عليه علطول اصلا 
- لو ب add و remove كتير اذا class List مش افضل حاجة حاجة وهو افضل في ال indexing اكثر في دي هو افضل حاجة علي مستوي ال performance 
- لكن لو ب add و remove كتير مين بقا افضل في اني استخدمة 
عندي class Linked List 
![[Pasted image 20251130154843.png]]
ف add و remove كتير ال Linked List افضل من ال List طبعا 
وعندي الباشا ده كمان 
![[Pasted image 20251130155138.png]]
في كمان 
![[Pasted image 20251130155259.png]]

ده بقا بيمنع تكرار ال ITem عنده يعني ال data بتبقي فيه unique يعني وحتي ال fun add بتاعتة برتجه true & false عشان لو true يبقي ال item ده اضاف خلاص لو false فهو ماضفش عشان موجود قبل كدا 

في بردو ال Dictionary ده بقا فكرتة انه Key & Value زي كدا ال Map في ال C++ 
![[Pasted image 20251130155930.png]]
وممكن اضيف بالطريقة دي 

![[Pasted image 20251130160052.png]]
ولو حاولت اضيف ال Key مرتين هيقولي ال Key Exist ويرمي Exception عشان هو موجود قبل كدا ف ال key Unique بنجم لكن لو علي ال value مرتين عادي ده
هو مش indexing ولكن ال indexer الي عنده بياخد ال key 
![[Pasted image 20251130160436.png]]
فانا هنا بقول هاتلي ال string الي ال Key بتاعة ب 11 مش Index 
اقدر Check علي ان ال Key ده موجود ولا لا طب ازاي 

![[Pasted image 20251130160729.png]]

طب لو عايز الف علي ال items الي في ال Dictionary اعمل ايه 
![[Pasted image 20251130192351.png]]
Output :
![[Pasted image 20251130192358.png]]

فهنا قدرت اه اوصل لل key ومن خلال ال keys قدرت اوصل لل values  عادي  
- فمشكلة الحل ده انه ال performance بتاعة مش كويس بسبب اني بسرش مرتين مرة اجيب ال key وبعدين اسرش تاني اجيب ال value 
- نحل ده باننا نجيب ال 2 في كل iterate 
- طب ال dictionary اصلا بي implement ال key & value ازاي في ال add ال value ف افضل كل لده هعمل array كل index فيها عبراة عن ايه عبارة عن struct او class وال 2 دول هيبقي فيهم key & value 
![[Pasted image 20251130194302.png]]
فبقا كل index عبارة عن ده 
![[Pasted image 20251130194904.png]]
فكدا ال Current الي بيرجع مع كل iterate in for each بيرجع Key Value Pair 
![[Pasted image 20251130195235.png]]
وممكن طبعا استبدل ال Datatype الي مكتوب ده طبعا واكتب VAR 
فهو كل item فيه عبراة عن Struct او Class ال Key Value Pair  الي جواه 2 Property الي هما Key & Value وطبعا هما Generic عشان انا احدد ال datatype ألي انا عايزها 

Output: 
![[Pasted image 20251130195602.png]]

_____________________

[[Day6]]

