هنا هنشوف مجموعة من ال Extension Method select one item only 
#  Select One Element 
والي هنكلم عليهم هنا ف دول مالهمش مثيل في ال Query Syntax الي هي ال Expression يعني 
# First 
هي بت Return T Source يعني item واحد ونوعة generic يعني اي حاجة 
Returns the first element of a sequence. 
اولا هي ليها two overload 
## Overloads

|Name|Description|
|---|---|
|[First<TSource>(IEnumerable<TSource>)](https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.first?view=net-9.0#system-linq-enumerable-first-1\(system-collections-generic-ienumerable\(\(-0\)\)\))|Returns the first element of a sequence.|
|[First<TSource>(IEnumerable<TSource>, Func<TSource,Boolean>)](https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.first?view=net-9.0#system-linq-enumerable-first-1\(system-collections-generic-ienumerable\(\(-0\)\)-system-func\(\(-0-system-boolean\)\)\))|Returns the first element in a sequence that satisfies a specified condition.|
اول واحد ده مش بياخد اي Parameters 
![[Pasted image 20260215014123.png]]
C#

```
public static TSource First<TSource>(this System.Collections.Generic.IEnumerable<TSource> source);
```

فهو بيعمل Return لاول عنصر لك في ال List الي معاك بدون اي شروط او Conditions يعني اول element يشوفة ف ال List يعمله Return ع طول ومن غير حتي ما يمر علي باقي ال elements 

#### Type Parameters

`TSource` =>The type of the elements of `source`.
#### Parameters

source  `[IEnumerable]<TSource>`
The `IEnumerable<T>`  to return the first element of. 
#### Returns

`TSource`  The first element in the specified sequence.
#### Exceptions

[ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception?view=net-9.0)  if  `source` is `null`.

#EX 
C#

```
int[] numbers = { 9, 34, 65, 92, 87, 435, 3, 54,
                    83, 23, 87, 435, 67, 12, 19 };

int first = numbers.First();

Console.WriteLine(first);

/*
 This code produces the following output:

 9
*/
```

The `[First<TSource>` 
method throws an exception if `source` contains no elements. To instead return a default value when the source sequence is empty, use the [FirstOrDefault](https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.firstordefault?view=net-9.0) method. 
ف خلي بالك لو ال Collection بتاعتك فاضية مافهاش ولا element يعني ف Logic انت عايز اصلا تجيب اول item وهو مافيش ولا item ف اكيد هيضرب معاك Exception اكيد 
واسمه هنا Invalid Exception 

#Another_EX 

![[Pasted image 20260215015613.png]]

تعالي بقا نروح لل Overload الاخر التاني 
ده فيه Parameter وهو Delegate FUNC وده فيه انك بتحط Condition معين وبناء علي ال Condition ده هو بي Select اول item بيحقق ال Condition ده يعني مثلا عندي list مكونة من ارقام ف قولت اول رقم فيهم زوجي هو ده الي اخده وهعمله Select يعني 
## `First<TSource>(IEnumerable<TSource>, Func<TSource,Boolean>)`

Returns the first element in a sequence that satisfies a specified condition.
C#
```
public static TSource First<TSource>(this System.Collections.Generic.IEnumerable<TSource> source, Func<TSource,bool> predicate);
```

#### Type Parameters

TSource

The type of the elements of `source`.
#### Parameters
source
[IEnumerable](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1?view=net-9.0)`<TSource>` 

An [IEnumerable`<T>`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1?view=net-9.0) to return an element from  predicate  `[Func]`<`TSource`,[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean?view=net-9.0)>`
A function to test each element for a condition. 
#### Returns
`TSource` The first element in the sequence that passes the test in the specified predicate function.
يعني اول element هيحقق ال Condition هو ده الي هتعمله Return or Select 
#### Exceptions

- [ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception?view=net-9.0) `source` or `predicate` is `null`.
- [InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception?view=net-9.0) No element satisfies the condition in `predicate`.  or The source sequence is empty.
ده لما يبقي ال List فيها عنصار اه ولكن ولا واحد فيهم بيحقق ال Condition الي احنا حاطينة وقتها هيجيب ال Exception هذا وال Exception بيحصل بعد مايكون عدا علي كل ال List يعني ما اخر عنصر في ال list هو فحصه ولقاه بردو مش بي match ال Condition يروح مرجعلك علطول Exception 

#EX 


```
int[] numbers = { 9, 34, 65, 92, 87, 435, 3, 54,
                    83, 23, 87, 435, 67, 12, 19 };

int first = numbers.First(number => number > 80);

Console.WriteLine(first);

/*
 This code produces the following output:

 92
*/
```

method throws an exception if no matching element is found in `source`. To instead return a default value when no matching element is found, use the [FirstOrDefault](https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.firstordefault?view=net-9.0) method.  

#Another_EX 
![[Pasted image 20260217002509.png]]
ف بردو هنا هي بتمشي علي كل item لقت هو ماحققش الشرط هتكمل تروح للي بعدو لقت انه حقق هتوقف iterate خلاص وترجع بال item ده 
- **أول ما يلاقي عنصر يحقق الشرط → يرجعه فورًا**  ويوقف الـ iteration 

من ناحية ال Performance الكود مش هيبقي فيه اختلاف لما اكتب كدا 

![[Pasted image 20260217002903.png]]
ولكن هي مش افضل لانك استخدمت method زيادة وفي حين ان ال first فيها الامكانية دي 
______________

## First OR Default 
فيها علام استفهام _؟_ ده معناه انها مش شرط انها ترجع item فممكن ترجع Default 
ف مثلا عندي Class شغال عليها ف هنا ال Default value بتاعها هيبقي null 
**Returns the first element of a sequence, or a default value if no element is found.**
يبقي لو مالقتش اي Element في ال List الي شغال عليها هيرجع ال Default value بتاع ال datatype الي شغال عليه زي مثلا مع ال integer هيرجع 0 وهكذا بقا 
فيه بقا هنا 4 overload لل First or default عايزين نعرف بقا كل واحدة فيهم شغالة ازاي وبتعمل ايه يلا بينا 

## `FirstOrDefault<TSource>(IEnumerable<TSource>)`
دي من غير اي Parameters ها 

Source:
[First.cs](https://github.com/dotnet/runtime/blob/9d5a6a9aa463d6d10b0b0ba6d5982cc82f363dc3/src/libraries/System.Linq/src/System/Linq/First.cs#L34C13-L34C38)
Returns the first element of a sequence, or a default value if the sequence contains no elements.
يبقي اولا هي بترجع اول item في ال List طب لو ال List empty فبدل ماتطلع Exception هترجعلك ال default value 
C#

```
public static TSource? FirstOrDefault<TSource>(this System.Collections.Generic.IEnumerable<TSource> source);
```

#### Type Parameters

TSource
The type of the elements of `source`.
#### Returns

`TSource`  => `default`(`TSource`) if `source` is empty; otherwise, the first element in `source`.
#### Exceptions

[ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception?view=net-9.0)

`source` is `null`. 
يعني ال List نفسها هي ب Null 
#EX 
C#

```
int[] numbers = { };
int first = numbers.FirstOrDefault();
Console.WriteLine(first);

/*
 This code produces the following output:

 0
*/
```
هنا رجعت 0 عشان ال List empty وال Default value بتاع ال integer زي ما قولنا هو 0 

#Another_EX 
![[Pasted image 20260218073856.png]]

## `FirstOrDefault<TSource>(IEnumerable<TSource>, Func<TSource,Boolean>)`
ال Overload ده فيها بقدر احدد Condition 
Returns the first element of the sequence that satisfies a condition or a default value if no such element is found. 
فهنا هو هيشوف اول item بي match ال Condition الي انت حاطة هيرجعولك لو مالقاش خالص ف هيرجعلك ال default value 

C#
```
public static TSource? FirstOrDefault<TSource>(this System.Collections.Generic.IEnumerable<TSource> source, Func<TSource,bool> predicate);
```
#### Type Parameters

`TSource`  => The type of the elements of `source`.
![[Pasted image 20260218074418.png]]

#### Returns

`TSource`  =>`default`(`TSource`) if `source` is empty or if no element passes the test specified by `predicate`; otherwise, the first element in `source` that passes the test specified by `predicate`. 
#### Exceptions

[ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception?view=net-9.0)

`source` or `predicate` is `null`.

#EX 
C#

```
string[] names = { "Hartono, Tommy", "Adams, Terry",
                     "Andersen, Henriette Thaulow",
                     "Hedlund, Magnus", "Ito, Shu" };

string firstLongName = names.FirstOrDefault(name => name.Length > 20);

Console.WriteLine("The first long name is '{0}'.", firstLongName);

string firstVeryLongName = names.FirstOrDefault(name => name.Length > 30);

Console.WriteLine(
    "There is {0} name longer than 30 characters.",
    string.IsNullOrEmpty(firstVeryLongName) ? "not a" : "a");

/*
 This code produces the following output:

 The first long name is 'Andersen, Henriette Thaulow'.
 There is not a name longer than 30 characters.
*/
```

#Another_EX 
![[Pasted image 20260218074922.png]]
هنا مافيش اي Make اسمه test ف مع ال First الي فيها Condition كان هيرجع Exception ولكن هنا بقا هيرجع عادي ال Default value 
______________

تعالي بقا نروح لل Overloads الجديد الي نزبت في . net 6 
هنا اول واحدة ده بياخد Parameters من نوع ال T Source 
## `FirstOrDefault<TSource>(IEnumerable<TSource>, TSource)`

Returns the first element of a sequence, or a specified default value if the sequence contains no elements.
وهنا بدل ما انا ينجم ارجعلك ال Default value بتاعت ال datatype لا ف انت بتحدد انت Default value باديك لو مالقتش اي item خالص ف هيرجع ال Default value الي انت حاطة 
ف مثلا ال Default value بتاعت integer هي 0 ف انا ممكن ابقي محدد انها لو مالقاش يرجع 100 عادي وهكذا بقا في باقي ال datatypes 

C#

```
public static TSource FirstOrDefault<TSource>(this System.Collections.Generic.IEnumerable<TSource> source, TSource defaultValue);
```

#### Type Parameters

`TSource`  =>The type of the elements of `source`
`defaultValue TSource`  The default value to return if the sequence is empty.
#### Returns

`TSource`  `defaultValue` if `source` is empty; otherwise, the first element in `source`.
#### Exceptions

[ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception?view=net-9.0)

`source` is `null`.

## `FirstOrDefault<TSource>(IEnumerable<TSource>, Func<TSource,Boolean>, TSource)`

Returns the first element of the sequence that satisfies a condition, or a specified default value if no such element is found.
دي بقا زي الي فاتت بردو ولكن بقا فيها زيادة انها فيها Parameter Delegate عشان بحدد شرط يجبلي فيه اول item بيحقق الشرط ده طب لو مالقتش ولا item خالص بي match condition ايه الي هيحصل هيرجعلي ال Default value وهنا انا الي هبقي محددة بايدي بقا مش بيرجع ال Default بتاع ال datatype 
C#

```
public static TSource FirstOrDefault<TSource>(this System.Collections.Generic.IEnumerable<TSource> source, Func<TSource,bool> predicate, TSource defaultValue);
```

#### Returns

`TSource`

`defaultValue` if `source` is empty or if no element passes the test specified by `predicate`; otherwise, the first element in `source` that passes the test specified by `predicate`.

#### Exceptions

[ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception?view=net-9.0)

`source` or `predicate` is `null`.

__________________
________
