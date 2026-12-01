في Fun مع اي variable اسمها get type دي مميزة في انها بتعرضلي ال type بتاع ال Variable في ال Console ومع ال anonymous object هلاقية كاتبلي ان ال type انه anonymous Class و هلاقية مححدلي عدد ال Property الي عاملينها كمان 
![[Pasted image 20260127171302.png]]

ف 2 الي ف الاخر دي هي عدد ال property وكمان محددلي ال Type بتاع كل واحد فيهم بعدا اهو زي ما ظاهر في الصورة 
ما اقدرش في ال anonymous object once انه حصله Creation او مجرد ان تم انشاء وحطيت values لل data بتاعتة ماقدرش اغير فيها بعد السطر ده يعني مقدر اغير في ال Property الي حددتها وانا بCreate anonymous object 
ال anonymous type فهو _immutable_ 
وايضا عمل override علي ال `Equals & getHashcode & ToString` 
في ال Equals بيقارن ال values بتاعت ال object ببعض ولازم طبعا نفس ال Property بالظبط ونفس ال Class 

All LINQ query operations consist of three distinct actions:

1. Obtain the data source. حصول علي مصدر البيانات 
2. Create the query.
3. Execute the query.
#EX 
  

```
// The Three Parts of a LINQ Query:
// 1. Data source.
int[] numbers = [ 0, 1, 2, 3, 4, 5, 6 ];

// 2. Query creation.
// numQuery is an IEnumerable<int>
var numQuery = from num in numbers
               where (num % 2) == 0
               select num;

// 3. Query execution.
foreach (int num in numQuery)
{
    Console.Write("{0,1} ", num);
}
```

illustration => توضيح 
you don't retrieve any data by creating a query variable.  
يعني كتابتي لل Query لسه ماحصلش حاجة او اي Execution اول بقا ما Iterate هيبدأ يحصل ال Execution بتاع ال Query 
### 1️⃣ يعني إيه Query أصلاً؟

الـ **Query** في LINQ هو:  وصف (Description)  , مش تنفيذ (Execution)
يعني انت  بتحدد **هتجيب إيه**و**منين** و**إزاي قبل ما يرجعلك** ولكن **مش بتجيب الداتا فعليًا في اللحظة دي**.

### 2️⃣ الـ Query بتعمل إيه بالظبط؟
الـ Query بتحدد: **What**: هترجع أنهي داتا و **How** (اختياري):  Sorting - Grouping -  (تغيير شكل الداتا)   Shaping  
وكل ده بيتكتب في:   **Query Expression** 
> _The query is stored in a query variable_

يعني:   Blueprint  , Recipe  , Plan   مش النتيجة.
**The query variable itself takes no action and returns no data**___

_______________
![[Pasted image 20260130081719.png]]
الي راجع من هنا في ال Where هو I Enumerable of Course ف بالتالي اكيد الي داخل جوا Fun Select هو Object من Class Course 
طب لو انا عكست ايه الي هيحصل 
ف هيبقي الي راجع من Select I Enumerable of Anonymous يبقي الي داخل اكيد في ال Where Object Anonymous اهو بص 
![[Pasted image 20260130082253.png]]
بس طبعا ده كل logic غلط اصلا اني اعمل ال Select قبل ال Filtration 
شعان خلي بالك انت دلوقتي رجعلك anonymous object تستخدمة في ال Where فهو جواه Name & Hours بس فماتقدرش ت filter باي حاجة اخري غير ال 2 Property دول بس الان ف دي مشكلة طبعا ف تاخد بالك من ال Logic الصح وايه الي المفروض يتعمله Call قبل التاني والترتيب الصح يعني 

![[Pasted image 20260130083222.png]]
حتي هنا الي راجع string اصلا ف مش هتعرف تعمل اي filter غير الحاجان الي بت apply عليها ال string فقط 
وجايب ايرور اهو علي ال Hours لانه مش نوعة String 
_________
ال Funs الي بنستخدمها زي Select & Where وهكذا الي هما Extension Methods دول بنسميهم Operators يعني كدا الطريقة الي بنكتب بيها ال Query دي دلوقتي اسمها _Query Operator or Query Method_
في طريقة اخري بقا اسمها _Query Expression_ 
والاساس او الاصل هي ال Query Operator بمعني لو كتبت بطريقة ال Query Expression هتتحول ف الاخر الي Query Operator 

طب ال Implementation for Query Expression 

![[Pasted image 20260130084254.png]]

هي طبعا الطريقة التانية دي وهي هي الي فوق نفس ال Result الي راجهة بالظبط 
ف الي بيحصل ايه بحدد From ل object في ال data source الي انا عايزو ثم اعمل ال Filtration ثم select ال data الي عايزها من ال data source الي حددته فوق 
- فالي بيحبو ال DB اكثر هيحبو التانية اكثر والي بيحبو ال C# اكثر هيحبوا الاولي 
لكن الحقيقة ك Readability هي التانية افضل اكيد ولكن هتلاقي مع مرور الوقت هتستخدم الاولي اكثر بكتير وهتتعود عليها كمان لانك developer ينجم ها 
وكمان غير كدا انت هتلاقي اصلا حاجات Query Operator مالهاش مقابل في ال Query Expression ف هتضطر غصب عنك نكتبها Query Operator لان زي ما قولنا الاصل في الموضوع هي ال  Query Operator 

ال  Query Expression فيها شوية شروط 
- لازم تبدأ ب From 
- لازم تنتهي يب Select او Group by فقط 
طبعا لو Query Operator اي حاجة وشوفنا ده لما بدلنا عادي بس هي بس بتفرق ف ال Logic وال Result الي انا عايزها تكون ايه بالظبط 

تعالي نتعمق شوية في ال Implementation بتاع ال  Query Expression شوية 
اولا لو عايز Combine بين شرطين في ال Where هعمل ده ازاي اكيد هستخدم && or || مش ال كلمة and او or ها انت هنا بتكتب C# مش SQL 
![[Pasted image 20260130085704.png]]
وتساوي مثلا مش هكتب Equal او = بس لا هتبقي == ها 

__________
طب دلوقتي لو عايز اختار اول 2 Result فقط من الي راجعين اعمل ده ازاي اولا بال  Query Operator
اهو 
![[Pasted image 20260130094324.png]]
باستخدام Extension Method اسمها Take كدا بيرجعلي اول 2 فقط من ال data source 
طب ك  Query Expression فللاسف مافيش مقابل مباشر ل take ف نعمله ازاي طيب تعالي نشوف هو يعني اننا ننقدر ن Merge Code مكتوب ب  Query Operator مع مود مكتوب ب  Query Expression 
بمعني ايه اني اقدر اعنل ده مدام انا عارف ان الي ف الاخر كود ال  Query Expression بيتحول في الاخر ل Operator والي راجع اصلا I Enumerable of ف اقدر اعمل كدا عادي جدا 

![[Pasted image 20260130094810.png]]

في __Fun اسمها Skip__ دي بتعمل ايه بت Skip عدد معين بتحدده مثلا 2 وتاخد الي بعد كدا كلهم 
طب انا ممكن اعمل ايه اقول Skip 2 ثم Take 3 يبقي مثلا لو ال rows 10 فانا اول 2 اخدتهمش ف اتفضل 8 ف خدت من ال 8 دول اول 3 فكدا سبت او 2 ما اخدتهمش واخر 5 ,  ف ده عادي اهو 
![[Pasted image 20260130095124.png]]

عندي Fun اخري اسمها ايه __`TakeWhile`__ ودي بتاخد Predicate يعني Condition 
![[Pasted image 20260130095459.png]]

```
  var DataCourse2 = SampleData.Courses.TakeWhile(C=> C.Hours >30);

```
طب ايه الفرق بينها وبين ال where 
ال Where بتعمل ايه هتعدي علي row row في ال List او data source وتشوف هل بي match condition لو اه هاته لو لا skip وتروح للي بعده عادي  وكل row هتعمل كدا وهكذا وده حتي في ال DB ده الي بيحصل 
لكن بقا في ال take While ايه الي بيحصل هتروح لل data تشوف اول row هل بي match ال Condition اه هاته طب تاني واحد هل بت Match ال Condition اه هاته طب تالت row لا مش ب match يبقي اقف ماتكملش باقي ال Rows يعني مش هتبص علي الباقي اول ما تلاقي واحد مش بي match ال Condition 
ف بجيب كل ال Courses الي بت Match ال Condition بتاعي ف اول ما يطلع ب False ف Take While مش هتكمل _First row Matching_ 
وزي مافي ال take while في بردو معانا ال __Skip While__ ف دي هتعمل ايه 
ال `SkipWhile` هي **Standard Query Operator**
 **تتخطّى (Skip) العناصر من بداية الـ sequence طالما الشرط True**  
 وأول ما الشرط يبقى False → **تبدأ ترجع كل العناصر اللي بعده بدون أي فحص تاني**
 يعني طول ما الشرط متحقق ف ت Skip ال Row اول ما يتحققش ترجع باقي ال data كلها حتي لو الي بعد كدا بي match ال Condition 
 ## ليه اتعملت SkipWhile أصلاً؟
اتعملت عشان:
- التعامل مع **ordered sequences**
- سيناريوهات زي:
- تجاهل Header
- تجاهل data لحد نقطة معينة
- ال Start processing from first match

`**SkipWhile = Skip from start while condition is true, then return everything**`

وكل دول مالهمش مقابل مباشر في ال  Query Expression هنعمل شبة ما عملنا لما استخدمنا take 

_______________
## Aggregate Funs

اولا ال _Count_ 
![[Pasted image 20260130101311.png]]
ف اكيد دي بتشتغل Eager Execution لانها بترجع Result واحدة ف مافيش حاجة اسمها هنا هتسني لغاية ما iterate وال Fun مش هتتنفذ اكيد ده غلط الي راجع اصلا integer هي iterate ازاي ف بال Logic كدا خلي بالك وخمن صح وابقي اعرف ايه الي بيشتغل كدا وايه الي deferred 
بردو Fun Count لها overload بياخد predicate يعني ايه يعني انا مثلا عايز اجيب Course الي عدد ساعاتها اكبر من 30 يعني عدلي ال Courses الي عدد سعاتها اكبر من 30 ينجم ده ازاي ككود اهو 

![[Pasted image 20260130101740.png]]

![[Pasted image 20260130101857.png]]
ودي بردو زي الي فوق سواء كتبت كدا او الي فوق ال 2 نفس ال Result 
مش معني اننا قولنا ان ال Fun Count شغالة Eager يبقي كل حاجة Eager لا هي ممكن تكون من جواها بتعتمد علي Fun بتشتغل Deferred 
يعني مثلا ال Where هي اصلا شغالة Deferred ف ال For each بتاعتها لما ترجع True تروح لل For each بتاعت ال Count ف تزود ال Count ب 1 ده طبعا لما استخدم ال Count الي فيها الشرط الي ب Count عليه 
ففي فرق من اني اقول ال Fun دي بترجعلي ال data واحدة واحدة ولا مرة واحدة ف لو مرة واحدة زي Count يبقي شغالة Eager طب ال Fun نفسها من جوا عشان تعمل شغلها هتبقي معتمدة من جوا علي حد شغال Deferred or eager 
يعني افرض عايزين نعمل Fun Count شبهم كنا هنكتب ايه عشان نفهم اكثر 

```
public static int MyCount<TSource>(this IEnumerable<TSource> source, Func<TSource ,bool> predicate)
{
    int counter = 0;

    foreach (var item in source)
    {
        if(predicate(item))
            counter++;
    }

    return counter;
}
```

كدا انا ك Fun شغال ايه Eager ليه لاني في الاخر اهو مستخدم Return وبرجع ال result مرة واحدة لكن عشان اعمل ده فانا معتمد علي where بشوف فيه ال data وهي شغالة Deferred 
حتي لما اكتب كدا 
![[Pasted image 20260130103206.png]]
ال where في كل iterate ال Source الي معايا ده هيبقي اصلا item by item ف هشوف لو مرجع True اذا زود ال Counter واحد وده طبعا هو هيرجعلي اصلا item لما يكون بي match ال Condition فوق فيFun Where الي هي شغالة ايه Deferred فلو لا مش هيرجعلي حاجة وهفضل مستني item عشان ازود ال Counter فهي كدا معتمدة علي Fun شغالة deferred وبرتجعلي I Enumerable وانا بجمع ك Fun Count ال Result واحدة واحدة وبرجعهالك مرة واحدة 

ثانيا ال _Sum_ 

![[Pasted image 20260130104228.png]]
فمثلا حاجة زي كدا انا هنا بعمل ايه ب جيب كل ال Courses الي ف Department SD ثم بجمع عدد الساعات بتاعتهم وارجع ال Result الي عدد الساعات 
- وناخذ بالنا بردو ال Aggregate Fun مالهاش مقابل في ال Query Expression
فلو عايز اعمل حاجة شبة كدا بال Query Expression هعملها كدا وده والله شبة الصورة الي فوق بالظبط يعني نفس ال Result 

![[Pasted image 20260130104604.png]]

وف ال Query Expression بيبقي في خطوة او Layer زيادة بتتعمل عن ال Query Operator لما يكون في حاجة في ال Operator مالهاش مقابل في ال Expression فطبعا الافضل استخدم ال Operator عشان كدا علي مستوي ال Performance ال Operator افضل وال Performance في الحاجات دي بيبقي مهم جدا ها 

تعالي نشوف حاجة اخري يلا بينا 
لو كتبت دلوقتي كدا هيحصل ايه لو عملت لده Run 
![[Pasted image 20260130113357.png]]

طبعا هيرمي Exception هيحصل ضرب نار اجدعان 
لان مافيش Interface لل Compare to يعني بناء علي ايه اجيب max فهو ك Compile time تمام لكن Run Time طبعا Exception 
![[Pasted image 20260130113751.png]]
فلو مش عايزو يرمي Exception ممكن اعمل كدا 
طب لو عملت كدا واديت لل Max Predicate هيحصل ايه 

            int MaxHour = SampleData.Courses.Max(c => c.Hours);
هنا كدا انا بقولو رجعلي اكبر hour يعني مش الي هو اكبر Course فيه عدد ساعات يعني عدد اكبر ساعات  
فانت ده selector انت بتختار عايز ال max بتاع ايه ال Hours Or Name or department وهكذا 
> `Max` is an aggregate operator that returns the maximum value in a sequence.
- هي **Aggregate Operator**
- بترجع **قيمة واحدة** مش object
- لازم تكون القيمة دي **قابلة للمقارنة** (`int`, `double`, `DateTime`, …)
## يعني إنت بتقولها إيه؟

إنت بتقولها حرفيًا:

> “بص يا Max، كل Course معايا فيه حاجات كتير  
> أنا مش عايز أقارن الـ Course  
> أنا عايزك تقارن **القيمة اللي أنا مختارها**”
اللي هيرجع لك هو:

👉 **أكبر قيمة لـ `Hours` موجودة بين كل الـ Courses**  
❌ **مش** الـ Course نفسه  
❌ **مش** اسم الكورس  
✔️ **رقم واحد فقط (int)**
طب لو انا عايز اجيب ال Course الي فيه اكبر عدد Hours مش هكتب الي كتبتة ده لانه بيرجع integer مش object من Course 
- **الكورس اللي عنده أكبر عدد ساعات** → مش `Max`، تستخدم حاجة تانية
`var maxCourse = SampleData.Courses`
    `.OrderByDescending(c => c.Hours)`
    `.First();`
طبعا في min شوفهم بقا انت 

 اولا ال Where هي بتعمل Filtration 
 Filters a sequence of values based on a predicate. 
 وفي الاغلب انت مش بتحتاج تعرض كل ال data الا بشرط او Condition معين في ال Extension Method دي هنستخدمها كتير جدا 
 وممكن اصلا اعمل اكثر من Filtration علي ال data source الي عندي مش واحد فقط يعني فيه && or || يعني فانا بحدد الشروط بتاعتي وعايز اجيب او select ايه من ال data بالظبط وبعمل ignore لباقي ال data
 ففي اولا 2 overload لل Where 
## `Where<TSource>(IEnumerable<TSource>, Func<TSource,Boolean>`

- القرار بيعتمد **على قيمة العنصر نفسه فقط**
`var result = courses.Where(c => c.Hours > 18);`
c → هو الـ element

مفيش أي معرفة بالـ index
القرار: Hours أكبر من 18 ولا لأ

C#

```
public static System.Collections.Generic.IEnumerable<TSource> Where<TSource>(this System.Collections.Generic.IEnumerable<TSource> source, Func<TSource,bool> predicate);
```

- ال FUNC الي موجود ده ال delegate او ال Condition الي هنبعتة وطبعا الاغلب هنبعتة علي انه Lambda Expression 
وطبعا باين من ال FUNC انه بيرجع boolean عشان يشوف هيختار ال item ده من ال Data Source ولا لا علي اساس ال Condition اتحقق ولا لا وبيجرع بقا ال TSource ده الي هو type بتاع ال data الي انت عايزها ترجعلك تستخدمها 

TSource
The type of the elements of `source`.
#### Parameters
source
[IEnumerable](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1?view=net-9.0) `<TSource>` 
An [IEnumerable  `<T>`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1?view=net-9.0) to filter.
predicate


``[Func](<TSource,[Boolean]>

A function to test each element for a condition
#### Returns

[IEnumerable](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1?view=net-9.0)`<TSource>`
An `IEnumerable<T>` 
that contains elements from the input sequence that satisfy the condition. 
من نفس ال data الي انت باعتها 
#### Exceptions
[ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception?view=net-9.0)  
ده نوع ال Exception الي هيطلعلك لو انت باعت data ب null او ال predicate بيشاور علي null 
`source` or `predicate` is `null`.

ف الي فوق ده هو ال Overload الاولاني ينجم تعالي نشوف التاني طيب 
ده ال Overload الاخر 

## `Where<TSource>(IEnumerable<TSource>, Func<TSource,Int32,Boolean>)`

Filters a sequence of values based on a predicate. Each element's index is used in the logic of the predicate function. 
ال Integer هنا بيمثل ال index  الخاص بال element الي هي بتلف عليه في الوقت الحالي 
يعني هي بت iterate وتعمل Evaluation لكل item فلو محتاج ال index ياعني بتاع ال element ده اقدر اوصله 
 **بيديك كمان index العنصر أثناء الـ iteration**
 ### التوقيع بتاع الـ Func:

`(element, index) => bool`
يعني:

- `TSource` → العنصر نفسه
    
- `int` → رقم العنصر الحالي (index)
    
- `bool` → هل أعدّي العنصر ولا أستبعده

## الـ `int` هنا بيمثل إيه؟

✔️ ال**Index العنصر الحالي في الـ sequence**  
✔️ بيبدأ من `0`  
✔️ بيزيد واحد مع كل `MoveNext`
`var result = courses.Where((c, index) => index % 2 == 0);`
- مش مهتم بالكورس نفسه بفلتر **العناصر ذات الـ index الزوجي فقط** 
`var result = courses.Where(`
    `(c, index) => c.Hours > 18 && index < 5`
`);`
- كورس ساعاته > 18
- ومن أول 5 عناصر بس

C#

```
public static System.Collections.Generic.IEnumerable<TSource> Where<TSource>(this System.Collections.Generic.IEnumerable<TSource> source, Func<TSource,int,bool> predicate);
```


في كتابة ال Query Expression بكتب اولا from ثم بحدد Alias وده طبعا بيبقي اي اسم حتي لو حرف واحد بس يفضل طبعا يكون معبر علي نوع ال Collection الي تستخدمة ثم بتكتب in ثم اسم ال Collection الي هتتعامل معاها او ال data source يعني 
ثم بقا بكتب الي query الي انا عايزها select او where كدا بقا 
يعني مثلا هكتب where وبعدها لازم يكون فيه select اعطيك مثال 
#EX 
![[Pasted image 20260201072301.png]]

ممكن طبعا اضيف اكثر من Condition في نفس الوقت باستخدام where واحدة او اكثر من where لكل condition مثلا ده ازاي اهو 
![[Pasted image 20260201072813.png]]
بس ده مش افضل حاجة اصلا ها اكتبها ب where واحدة ها 
زي كدا 
![[Pasted image 20260201073015.png]]

ده بال Extension Method 
![[Pasted image 20260201073139.png]]

> لو شرطك بيعتمد على **قيمة العنصر** → استخدم `Where(element)`
> لو شرطك بيعتمد على **مكان العنصر أثناء الـ iteration** → استخدم `Where(element, index)`

____________________
___________


هنعرف دلوقتي ازاي ن join data من اكثر من مكان او table او class و بنسبة 99 في الميه مش هنحتاجها اصلا وهنقول ليه بعدين 
انا دلوقتي مثلا عارف ان في علاقة بين ال Course & Department مثلا 
خلينا بس نفترض اننا في ال Course مش معانا object من ال Department معانا بس ID بتاعة فقط واسمها DeptID مثلا 

![[Pasted image 20260201111026.png]]
فكانت بال Query Expression هتتكتب بالطريقة دي 
فلو ماعملتش where اكنك بتضرب ال 2 ف بعض بتعمل Cross Product 
لو شيلت ال where هلاقي ال Compiler معترض ليه ؟ 

![[Pasted image 20260201111324.png]]

عشان ماينفعش وانا بجيب anonymous object اكتب اسمين ل property بنفس الاسم 
فانا بس هبقي محتاج اني اسميهم اسامي مختلفة زي الطريقة دي مثلا 
![[Pasted image 20260201111931.png]]
 ممكن طريقة اخري لكتابة ال join زي الي فوق بالظبط ازاي طيب 

![[Pasted image 20260201112131.png]]

### Sub Query 
اولا مش دايما هعملها في ال Where condition بس زي ال DB هنا عادي 
#EX 
![[Pasted image 20260201113004.png]]
تعالي بقا نفهم المثال الي عليها ده 
![[Pasted image 20260201113102.png]]
ده نوع ال object الي عامله هنا الي بيستقبل ال data 
تعالي بس الاول نفهم حاجة لو فرضا اننا بس عندا Course واحد الي قيمة عدد ساعاته 60 ف ايه الي هيحصل لو كتبت كدا 
![[Pasted image 20260201113446.png]]
ففي الحالة دي ال Query بتاعك بيرجعلك value واحدة اصلا 
فانت لو واثق ومتاكد من ده ان ال Query بيرجع one value only او ال Query بتاعك بيرجع اكثر من قيمة بس انت عايز منهم اول قيمة فقط ف حتي Take هي مش عارفه انت هتبعتلها عايز كام واحد ف بردو هترجعلك في الحالة دي I Enumerable مع انك واثق اصلا انك مش هت iterate علي دي غير مرة واحدة بس هتبقي مضطر انك تعمل ده عشان ال query هتكون لسه ماتنفذتش اصلا وال data ماجتلكش ف هتضطر انك تعمل for each وت Iterate عشان ترجعلك ال Result وتقدر تستخدمها 
ف من الاخر انا عايز اجيب اول نتيجة او value واحدة ومش عايز iterate عليها ف الحل ايه هنا فمثلا في المثال ده بدل ما يكون الي راجع I Enumerable of Course لا انا عايزو object واحد بس من Course 
ف عشان نعمل ده هنستخدم Fun من ال 2 يا __First__ فهي طبعا بترجع اول Item فقط من ال Result الي معاك او ال List سواء بقا فيها اكثر من Item او لا ف بالتالي الي هيبقي راجع من First هو object من Class Course 
ولكن مشكلة First ايه ان لو ال Query ده مارجعش result وكان ال List الي راجعة ب null او فاضية يعني ف هيرمي Exception ويقولك مافيش Data موجودة عشان ارجعهالك فلو انت واثك انها فيها data استخدمها لو لا هتستخدم Fun اخري وهي __First Or Default__ 
![[Pasted image 20260201114709.png]]
زي كدا بالطريقة دي 
هي بردو بترجع اول object من Course طب لو كان ال Result او ال Enumeration فاضي هتعمل ايه مش هترمي Exception بس هترجع ال Default value من ال datatype الي انت مستنية يعني لو integer مثلا ف هترجع 0 وهكذا وفي المثال ده هترجع null 
وزي ما عندا Fun First or first or default ف عندنا Funs 
`Last() or LasrOrDefault` 

` Course crs1 = SampleData.Courses.
    ` Where(c => c.Hours == 60).LastOrDefault();//Last();`

تعالي بقا نشوف ال Sub Query الي كنا بنقول عليها 
تعالي نشوف مثال 
![[Pasted image 20260206081707.png]]
ف ال Query ده بيعمل ايه بيجبلي ال Course الي عدد سعاتة اكبر حاجة 
وده اسمه sub Query بسبب اني جوا ال Where عملت Query اخر 
ولكن هل الي انا عملتة ده انسب حل اكيد لا لو انا بكتب كود بجد احنا بس بنوريك EX علي ال sub query 
وهضرب بالنار علي الي انا عامله ده اصلا 
لان حصرتك في كل لفة في ال Where بتروح ت Query من اول وجديد وتجيب ال max Hour فانت متخيل الي هو جوا ال where في كل iterate فيها او لفة بروح بردو اعمل iterations علي ال Course واجيب ال max ف حرفيا لو معايا 1000 ف اكني بلف مليون وبحسب ال max الف مرة عشان اجيبة لفة ما بالك بقا لو مليون ف ال Performance بقت في ذمة الله خالص الي 
ف اكيد الهدف من ال Sub Query مش اننا نعمل حاجة زي دي اكيد ليها استخدام افضل بكتير من ال EX ده 
عايزين طيب نشوف فايدة اخري لل Sub Query 
انا عايز اعمل الاتي 
انا عايز كل subject يبقي تحتها مجموعة من ال Courses يعني ف الاخر عايز اعرض كل subject وال Courses بتاعتة 
ف الحقيقة اننا نقدر نعمل ده باكثر من طريقة منهم ال sub query 
![[Pasted image 20260207143110.png]]
فف كل لفة فوق معايا ال object from Subject الي هو ال Sub 
ه Generate Anonymous object بيحتوي علي اسم ال Subject و List or Enumerable من ال Courses 
الي جوا هذا ال Subject 
ف كل لفة انت معاك anonymous جواه ال Subject name & Collection of Courses 
ف اقدر Iterate علي الكلام ده ازاي واطبعة بالطريقة دي اهي 
![[Pasted image 20260207144034.png]]

ف ال Result كانت ان اطبعلي كل Subject وال Courses الي تحتها 
افرض طيب انا عايز اطبع مع كل subject name عايز اطبع معاها total hours كام 
هعمله بالطريقة دي 
![[Pasted image 20260207144712.png]]

كدا بقا مع كل Subject ال total hours بتاعتها 

![[Pasted image 20260207144759.png]]

______________

لو انا عايز ارتب ال data الي راجعة او الي هطبعها ف هعمل ده ازاي بال LINQ 
ف عشان ارتب في ال Query Operator هستخدم Fun اسمها Order by ودي بتتكتب بعد ال Select ها يعني عامة اخر واحدة بتتكتب 
ف الي داخل ال Order by هيبقي I Enumerable of anonymous يعني ال result الي ناتجة هي دي الي هتبقي مسموحلك انك ترتب علي اساسها يعني مثلا هنا 
![[Pasted image 20260207145324.png]]
هيبقي مسموحلي فقط اني ارتب علي اساس ال Name & Hours only ده ال Selector الي هياخده ال Fun Order by 
فكدا برتب علي اساس ال Name 
![[Pasted image 20260207145505.png]]
طب افرض عايز ارتب علي اساس ال Department يبقي كدا احط Fun Order by قبل ال Select وبعد Choose or where ده عادي اه مش لازم order ف الاخر ممكن قبل عادي بس اهم حاجة اطبق ال Logic صح ها 
وبال Query Expression اقدر اكتب ده كدا 

![[Pasted image 20260207145650.png]]

طب دلوقتي انا عايزو اولا ي order by علي حسب ال Hours لو تشابة يخليه علي حسب ال Name 
ف اقدر اعمل ده ازاي بالطريقة دي 
![[Pasted image 20260208205802.png]]
طب عايز ارتب descending اكتب كدا 
![[Pasted image 20260208210059.png]]

في LINQ **Query Operators** عندك كلمتين أساسيتين للترتيب:

- `orderby` → للترتيب
    
- `ascending` / `descending` → لتحديد الاتجاه

أو تكتبها صراحة:

`var query =` 
`from c in SampleData.Courses`   
`orderby c.Hours ascending`  
`select c;`

طب لو عايزين نعمل ده بقا بطريقة ال Query Extension Method اعمل ده ازاي 
اولا اصلا في Fun اسمها Order by descending 

![[Pasted image 20260208210919.png]]


## الترتيب في LINQ باستخدام **Method Syntax**

في Method Syntax الترتيب بيتم عن طريق **Standard Query Operators**:

- `OrderBy`
    
- `OrderByDescending`
    
- `ThenBy`
    
- `ThenByDescending`
    

وكلهم موجودين في  
**`System.Linq` (Microsoft Documentation)**

## Ascending (تصاعدي)

`var data = SampleData.Courses
          `.OrderBy(c => c.Hours);`

📌 بيرتب من الأصغر للأكبر  
(ده الـ default behavior)

## Descending (تنازلي)

```
```var data = SampleData.Courses
             .OrderByDescending(c => c.Hours);`

 بيرتب من الأكبر للأصغر
```
``
![[Pasted image 20260208211310.png]]

## معلومة مهمة (Microsoft Insight)

- `OrderBy` **لا ترتب الـ collection نفسها**
- هي بترجع:     `IOrderedEnumerable<T>`
يعني:
- الـ original data ما بتتغيرش
    
- الترتيب Lazy وبيحصل وقت التنفيذ
- 
لو عملت الطريقة دي فهي غلط 

![[Pasted image 20260208211711.png]]
لاني اولا هرتبهم Descending الي هو من الكبير لل صغير ثم ال order by هتقولك انا ماليش دعوة كان الترتيب ايه انا هاخد ال Result الي جيالي وارتبهم من الصغير للكبير علي حسب ال Name 
فانا عايز اولا ارتب من الكبير للصغير علي حسب ال Hours ولو حصل تشابة ارتب المتشابهين علي حسب ال Name فطريقة الي فوق دي طبعا غلط لان Order by بترتب من اول وجديد 
ف ايه الصح اني استخدم Fun Then By دي مع ال Order by ASC 
وفي اخري لو عايز ارتب لو حصل تشابة بال DESC يبقي استخدم `ThenByDescending` 

_____________
_________
طب دلوقتي لو عايز انفذ ال query ك Eager Execution الي هو اول ما اكتب ال Query تتنفذ علطول مش لازم iterate عليها ومش عايز اروح واجي كل شوية براحتي 
فلو انا عايز كدا عندنا مجموعة Methods بتعمل كدا منهم 
وكلهم بيبدأوا بالمقطع TO 
زي To String  & To Array & To List & فلما اكتب دي في الاخر ف ال Object الي في ال Query هيبقي بيحمل ال Result لان ال Query هتبقي اتنفذت بالفعل 
#EX 
![[Pasted image 20260208213224.png]]
ف Query هنا نوعة ايه List of anonymous 
فهنا هو بيرجع ال Result ويروح ف الاخر حتطهالي داخل List عشان بقا اقدر استخدمها بالطريقة الي عايزها 
وهنا بردو انا حولت ال Query بتاعي من Deferred ل Eager 
حتي فى الحالة دي لما يكون ال Query الي كاتبة اصلا فيه كود بيأدي الي Exception مش هيترمي غير في ال For Each لما Iterate ليه عشان ده Deferred ينجم طب لو مخلية بقا Eager ف تنفيذ ال Query هيبقي اول ما اكتبها ويعدي عليها ال Compiler ف هيحصل قبل ال Iteration اصلا اول ما يعدي علي سطر ال Query 
يبقي التحويل من Deferred الي Eager بيتم ازاي 
تحوّلها إنك **تجبرها تنفذ فورًا** عن طريق Materialization. 
## 1️⃣ `ToList()`

`var data = SampleData.Courses`
`.Where(c => c.Hours > 18)`    
`.Select(c => c.Name)     .ToList`();`

📌 هنا:
- الاستعلام اتنفذ فورًا
- النتيجة اتحفظت في `List<string>`
- خلاص بقت Data حقيقية في الذاكرة
##  Aggregate Operators (زي)

- `Count()`
    
- `Max()`
    
- `Min()`
    
- `First()`
    
- `Single()`
    

مثال:

`int count = SampleData.Courses     .Where(c => c.Hours > 18)     .Count();`

ده Eager Execution لأن:

> لازم يلف على البيانات عشان يجيب Count

# الخلاصة الذكية جدًا

تحوّل من Deferred لـ Eager لما:

✔️ عايز Snapshot ثابت  
✔️ عايز تمنع إعادة التنفيذ  
✔️ بتتعامل مع DB  
✔️ عايز تحسن الأداء في multiple enumeration

___________
## Group By 
تعالي نشوفها الاول بال Query Expression 
انا عايز اجمع شوية Courses بناء علي ال Subject 
![[Pasted image 20260212141817.png]]
ال Query عادي يخلص علي كدا لاننا قولنا ان ممكن ال Query Expression عادي ينتهي ب Select or Group By 
طب ركز بقا معايا الي راجع دلوقتي نوعه ايه هو اكيد I Enumerable بس of ايه بقا 
ف انا هنا عندي مثلا 20 Courses مثلا 3 ف Subject معين و 5 في Subject اخر و 8 في اخر و 4 ف اخر ف كدا الي انا كاتبة انه هيبقي عندي 4 Group صح لاني عامل Group by علي ال Subject ف حلو الي راجع بردو هيبقي ايه الي هيحصل انه هيعمل حاجة زي دي 
![[Pasted image 20260212142325.png]]
عندي List of Courses ف هقسمهم جروبات علي حسب ال Subject ف يبقي عندي G1 ده فيه شوية items or course وهكذا بقا في G2 & G3 وهكذا 
ف الي راجع I Enumerable of الكلام ده وكل row من ده بيعبر عن ايه عن object كل واحد فيهم عبارة عن اسم ال Group ومعاه List of courses 
فلو مثلا كنت عملت ده بايدي كنت هعمل ده ازاي 
اولا مثلا هسمي ال Class ب My Group وهيبقي معايا property بتقولي انا بعمل Group علي اساس ايه زي ال Subject كدا فحرفيا هتبقي حاجة زي كدا 

![[Pasted image 20260212142923.png]]

فكدا ال I Enumerable الي راجع هيبقي عبارة عن Enumerable of ايه ؟ 
هيبقي Collection من My Group وكل Object من ال Class ده او كل Row من دول 

![[Pasted image 20260212143057.png]]

هيبقي عبارة عن Key الي هي من نوع Subject الي هنا هي G1 مثلا وكل Key معاه مجموعة من ال List of Courses ودي تعبر عن ال Value مثلا 
وعشان نخلي الموضوع Generic هنقول ان ال Key نوعة TKey وال List تبقي نوعها T Value 

![[Pasted image 20260212143438.png]]

وده مش Dictionary ها عشان هو شغال مع key Value pair بس ده هو حاجة شبة يعني 
فكدا كل Object من My Group بيحتوي علي Key & List 
بس في حد قالك تعالي نغير في الكلام ده شوبة عشان نحسنه 
فان هخلية اصلا هو هيورث من Class List 
![[Pasted image 20260212143821.png]]
فكدا مش محتاج اصلا اني اخليه يبقي جوا ال Class ده List ويبقي ال Object الواحد من My Group عبارة عن ايه هو List اصلا لانه بيورث من list تحتوي علي items وهو كمان جواه Key في نفس الوقت فكدا يعتبر نفس ال List فهنا خلينا ال Object نفسه هو List عشان بيورث من List ولكن الميزة الاكثر بقا انه معاه Key 

![[Pasted image 20260212144112.png]]
فمعني كدا ان لما يكون معاك object من My group 
فتقدر تقوله هات ال Object ده .key بتاعة عشان تعرف ال Key ايه 
وفي نفس الوقت تقدر ت iterate علي ال Object ده لانه اصلا ال object ده عبارة عن List 
طب هل في مشكلة باني بدل ما اخلية يورث من List ي implement ال I Enumerable مثلا ف والله ما فارقة 

![[Pasted image 20260212144412.png]]
ويبقي كدا الي راجع من Group by هو عبارة عن Collection من هذا ال Object 
و Microsoft عملت حاجة اسمها I Grouping هو عبارة عن Interface 
![[Pasted image 20260212144627.png]]
حاجة زي الي عملناها بايدنا كدا ينجم 
فيها T Key و كمان بت Implement ال I Enumerable ف سبحان الله فكدا اي Class بي Implement ال I Grouping هيكون جواة ال Key وبي Implement ال I Enumerable  
ف الي راجع هنا هيبقي ايه 
![[Pasted image 20260212144921.png]]
هيبقي I Enumerable of I Grouping 

# أولاً: لما بكتب GroupBy في LINQ بيحصل إيه؟

مثال:

`var groups = SampleData.Courses.GroupBy(c => c.DepartmentId);`

أنت هنا بتقول:

> اجمع العناصر اللي ليهم نفس الـ Key في مجموعة واحدة.

---

# طيب بيرجع إيه بالظبط؟

حسب Microsoft:

`IEnumerable<IGrouping<TKey, TSource>>`

يعني:

- بيرجع Sequence
- كل عنصر فيه هو `IGrouping<TKey, TSource>`
# يعني إيه IGrouping ؟

الصورة اللي باعتها 👇

`public interface IGrouping<out TKey, out TElement> : IEnumerable<TElement> {     TKey Key { get; } }`

ده فعلاً تعريف Microsoft الرسمي.
يعني:

كل Group عبارة عن:

- `Key` → قيمة التجميع (مثلاً DepartmentId)
    
- Sequence من العناصر اللي تحت نفس المفتاح
- ووراثة من `IEnumerable<TElement>` → يعني تقدر تعمل foreach عليه
![[Pasted image 20260212145655.png]]

ولو عايز iterate علي الحاجة دي بقا ه iterate عليها بالطريقة دي بقا 

![[Pasted image 20260212145934.png]]
عارف ان جوا ال grp الي هو object جواه key وله اسم الي هو ال Subject Name مثلا و اصلا هو عبارة عن List من مجموعة من ال Courses  واطبع بقا اسم ال Course & Hours ف ال output or result تبقي كدا 

![[Pasted image 20260212150143.png]]

ولو عايز اطبع ال total hours بتاعت كل Subject اقدر اعمل ده كدا 

![[Pasted image 20260212150252.png]]


# طيب من جوه Microsoft عاملاها إزاي؟

الـ `GroupBy` internally بيستخدم:

> `Lookup<TKey, TElement>`

وهو class داخلي في `System.Linq`
# التنفيذ في الخلفية (اللي مش ظاهرلك)

عند أول Enumeration:

1. بيعمل iterate على الـ source كله
2. لكل عنصر:
    
    - ينفذ الـ Key Selector
    - يشوف هل المفتاح موجود قبل كدا؟
        - لو لا → ينشئ Group جديد
        - لو اه → يضيف العنصر للجروب الموجود
3. يخزن ده في structure شبه:

`Dictionary<TKey, List<TElement>>`

بس مش Dictionary حرفيًا  
هو internal structure اسمه `Lookup`

# نقطة مهمة جدًا 🔥

`GroupBy`:

- Deferred Execution ✔
- لكن مش Streaming ❌
ليه؟
لأنه لازم يقرأ كل العناصر  
عشان يعرف يعمل grouping كامل

يعني:  
أول `MoveNext()`  
→ بيجمع كل البيانات مرة واحدة

# الفرق بين GroupBy و Where مثلاً

|Operator|Streaming|Needs Full Scan|
|---|---|---|
|Where|✔|❌|
|Select|✔|❌|
|OrderBy|❌|✔|
|GroupBy|❌|✔|

---

# طيب ليه أستخدم GroupBy أصلاً؟

## 1️⃣ Data Aggregation

مثال:

- عدد الكورسات لكل قسم
- مجموع الساعات لكل Department

## 2️⃣ Logical Partitioning

تقسيم البيانات لمجموعات مستقلة

---

## 3️⃣ Reporting & Analytics

- Dashboard
- Charts
- Summary data

---

# طيب لو عايز أعمل Aggregation مباشرة؟

ممكن تستخدم Overload:

`GroupBy(     keySelector,     elementSelector,     resultSelector )`

وده بيخليك تتحكم في:

- شكل العناصر داخل الجروب
- شكل النتيجة النهائية
# الفرق بين GroupBy و ToLookup

Microsoft بتفرق بينهم:

| GroupBy               | ToLookup            |
| --------------------- | ------------------- |
| Deferred              | Immediate           |
| بيرجع IEnumerable     | بيرجع Lookup مباشرة |
| يتنفذ وقت Enumeration | يتنفذ فورًا         |


# Lifecycle وقت التنفيذ
1. أول foreach
2. ينشئ Lookup
3. يخزن كل العناصر
4. يرجع Enumerator على الـ groups

> Group By partitions a sequence into hash-based buckets using a key selector and returns each bucket as an I Grouping.

طب مثلا عايزين نعمل حاجة اخري وهي اننا مثلا عايزين نطبع ال Subject بال Courses بتاعتة ولكن بشرط ال total hours ـكون اكبير من 50 مثلا ف عايزين نحط شرط يعني علي ال Group by نعمل ده ازاي بقا 
كاني هنا بعمل Having in DB 
فلو جينا جبرنا نعمل where علي ال Group by كدا 
![[Pasted image 20260214143415.png]]
ولا الهوا ايرور 
لانه شاف زي ما اتفقنا اننا نهينا ال Query باستخدام group by 
طب انا عايز اقوله لا استني ال Query لسه ما خلصش اعمل ايه ف اعمل ده ازاي اني هقولو اني عايز Group علي ال Courses وال result احطها في Variable اخر ب استخدام ال Keyword into 
![[Pasted image 20260214143709.png]]
فكدا ال Query بتاعي مانتهاش بال Group by ده انا كمان بقولو ايه لحد الان لف علي كل ال Courses 
وجمعلي اعمل Group by Subject يعني جمعلي كل Subject مع ال Courses بتاعتها وكل Subject بقا مع ال Courses بتاعتها هتحطهالي في Variable مؤقت علي مستوي ال Query اسمه هنا grp 
ليه يعم عشان هستخدمة بعد شوية باني استخدمه في where اكني بعمل Having يعني 
وهعمل كدا بقا 
![[Pasted image 20260214144149.png]]

فكدا بقا الي راجع ايه ؟ 
هو I Enumerable of anonymous بيحتوي علي property اسمها Subject name و List of Courses الي خاصة بال Subject ده فكدا اقدر في ال For Each بقا اعمل كدا واطبع ال Subject name وال total hours ولكن الي اكبر من 50 بس والحلو اصلا ان ال Query نفسها هي تحتوي علي ال Subjects الي ال Total hour بتاعتها اكبر من 50 فقط ف مش هضطر اني اعمل Condition بداخل ال For each وانا ب Iterate 
كان المفروض ازود دي في ال anonymous الي انا بعمله Select ها 

![[Pasted image 20260214144552.png]]
ودي تبقي ال For each 

![[Pasted image 20260214144634.png]]

ال Query الي فوق ده في مشكلة باني ب Sum hour مرتين وانا في ال Where فوق وانا ب Select في ال Anonymous object ففكل object ب sum مرتين ف دي مشكلة اكيد مش حاجة حلوة ك Performance 
ف عشان كدا قدمولنا ال Keyword السحرية Let ف دي تخليك تعرف Variable بداخل ال Query  
فهعمل كدا 
![[Pasted image 20260214145036.png]]

واما اجي Select 
![[Pasted image 20260214145106.png]]
ليه عشان مانقعدش نحسبها كل شوية ها 
و let دي بس تنفع في ال Query Expression ها 
الحاجة الي هنقراها Self Study 
هي اننا نسرش عن ال Array List وهي بت Implement non generic version I Enumerable 
ف ازاي نعمل Casting in LINQ في ثلاث طرق 2 بشكل مباشر و وطريقة ب Query operator فهي Fun يعني

# يعني إيه ArrayList؟

`ArrayList` موجودة في:
`System.Collections`
وهي Non-generic dynamic array
يعني:

- بتخزن `object`
- تقدر تحط فيها أي نوع
- مفيش Type Safety وقت الـ compile time
#EX 
`ArrayList list = new ArrayList();`
`list.Add(1);`
`list.Add("Hassan");`
`list.Add(new Course());`

كل ده قانوني لأن النوع الأساسي جوه: Object 
ثانياً: هي بت Implement إيه؟
`public class ArrayList : IList, ICollection, IEnumerable, ...`
هي بت implement:

`IEnumerable`
مش:  `IEnumerable<T>`   وده الفرق الجوهري.
# ليه ده مهم في LINQ؟

معظم LINQ Operators متعرفة بالشكل ده:

`IEnumerable<TSource>`
يعني Generic

لكن `ArrayList`:  
بيرجع Enumerator من نوع:

`IEnumerator`

مش:`IEnumerator<T>`   فـ LINQ مش عارفة نوع العناصر الحقيقي.
# طيب الحل إيه؟

لازم نعمل Casting من:  `IEnumerable`     إلى:   `IEnumerable<T>`    عشان LINQ تشتغل Generic.
# الثلاث طرق للـ Casting في LINQ

![[Pasted image 20260214235854.png]]

اللي بيحصل: انه بيعمل iterate لكل عنصر يعمل Explicit Cast  لو عنصر مش من النوع → يرمي `InvalidCastException`  يعني Strict. 

![[Pasted image 20260215000044.png]]



______________
_____________
[[LINQ1]]







