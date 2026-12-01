1. What is OOP ?
هو Programming paradigm وطريقة تفكير لكتابة الكود بيعتمد علي ال object 
2. what is Class ?
هي ال blueprint او ال container الي بيحتوي علي مجموعة من ال properties & actions  وهي ال logical representation  
3. what is object ? 
هو instance من ال class وهو physical representation وبيبقي له values 
4. Main or Principles OOP ?
- Abstraction => 
اننا ب hide complex implementation details و بظهر بس ال features المهمة اكني ببص علي الحاجة من فوق مش بعمل zoom in عليها وده بيسهل التعامل مع الكود ويقلل التعقيد وفهم الكود 

- Encapsulation =>
هي عملية بتجمع ال data كلها من variables , methods في single unit الي هي class واقدر اتحكم في ال accessibility لل data دي زي ما انا عايز باني بحدد ايه الي هعمله hide وايه الي الي لا وده بقدر انفذه من خلال ال access modifiers الي زي ال private & public & protected 
ممكن تعريف اخر باني ب control علي ال visibility بتاعت ال members الي في ال class  





5. what is different form value type & reference type 
ال value type زي ال struct & enum  بتبقي ال data بتاعت ال variable هي value معينة زي 5 مثلا يعني ال value نفسها بشكل مباشر ويبقي ال value دي او ال data دي بتبقي في ال stack 
لكن ال ref type زي ال class & array & string بتبقي ال data هي address ل object مثلا في ال heap ,وال data طبعا بتاعة بتبقي متخزنة في ال heap لكن ال ref الي شايل عنوانة يبقي متخزن في ال stack عادي 
6. what is different form passing by value  & passing by reference  
اولا by value اني بعمل copy لل data او ال value بتاعت المتغير ده ل متغير اخر بياخد نفس ال value مش اكثر 
لكت بقا ref انا بعمل copy لعنوان المتغير ده او ال object ده ل ref اخر فهما ال 2 مثلا بقوا شايلن نفس عنوان ال object ده 

7. what is different between stack & heap ? 
8. ال stack الي بتخزن فيه ال local variables وال input parameters الي هو اي variable داخل اي fun حتي لو ال main وال size بتاع ال variables دي بيتحدد في ال compile time وال stack اقدر ا manage ال memory بتاعتها بشكل automatic وال stack اسرع وال lifetime بتاعة بيكون اقل من ال heap 
ال heap اولا الحجم بتاعة بيكون اكبر بقدر manage ال memory بشكل Implicity ده في ال c# بقا من خلال ال garbage collector لكن بقا في c++ كان explicity ب fun free وال lifetime اطول 

9. ال Association هي علاقة قصيرة الاجل use a relationship object من class بيتسخدم object من class اخر موقتا وبعد كدا كل واحد بيبقي ليه ال lifecycle بتاعتة يعني كل واحد فيهم بيبقي مستقل بذاتة 
10. ال aggregation هي علاقة has a relationship هي العلاقة بتبقي اطول الاجل شوية عن الي قبلها لكن بردو كل object له ال lifecycle الخاص بيه يعني مستقل عن ال object الاخر 
11. ال Composition ان class consist another class وعملية ال creation ل object معتمدة علي creation object الاخر وبردو ال object الي من ال class ال Parent لو حصله destroy هيحصل لل object الاخر بالتباعية destroy 
12. ال inheritance هي علاقة is a relationship بتبقي علاقة parent & child ال object الي من ال child ده بيبقي واخد صفات ال parent كلها ومزود عليها بقا صفاتة هو وده بيساعد في ان الكود يحصله reusability 
لما بيحصل creation من object ال child ال compiler بيعملي creation بشكل تلقائي ل Object من ال parent داخل ال child بيبقي اسم ref الي بيشاور علي object ده base 

- Polymorphism => 
هو اني اقدر من objects من classes مختلفة يقدروا ينفذوا نفس ال method  وكل object بينفذ ال implementation الخاص بيه 
هي ال ability for different object انهم ينفذوا نفس ال method ب implementation مختلف علي حسب كل Object من class ايه 

- _الهدف من ال private field مش اني امنعك انك ت access ال variable ده لا الهدف اني اقدر control علي variable  ده بان مش اي value اقدر ادخلها فيه يعني ببقي محدد conditions  معينة_ 
- يبقي fun set هي بتخليني اني اقدر access ال variable private واقدر اديلو value ولكن بطريقة غير مباشرة ومن خلالها بدرو ب check علي ال value دي واشوف بقا هقلبها ولا لا ولو لا ف ايه الي هيحصل هل هعرضلة رسالة ايررور ولا exception ولا ابقي حاطط قيمة default 
