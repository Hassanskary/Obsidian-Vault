### Sort & Search Algorithm
بعد ما تحط ال Data في ال Memory في Structure معين هتحتاج تدور عليها او ت Sort ال data دي 
فهيظهر معايا مجموعة من ال Algorithms الي هتساعدني ف ده وهنجاوب علي سؤال مهم اخر امتي اختار الAlgorithm الصح او ايه المعاير الي ممكن اخدها اني اختار Algorithm عن التاني ونقطة اخري ان Algorithms دي مش بتنفع ايضا مع كل ال Structures ليه لان ممكن تكوين ال Structure نفسة يمنعني ان Sort or Search في ال Data بتاعت ال Structure ده  ف مثلا مافيش معني باني ارتب ال data في ال Stack لان في الاخر التعامل last in first out ف مالهاش معني او ليها لازمة اني اصلا Sort ال data in Stack وبالتالي ال Algorithms الي هنقولها اكيد مش هت fit مع كل ال Structure لان ال Structure نفسه مابيسمحش اصلا بال Sort or Search 
#### Algorithm
A well-defined computational procedure that takes some value, or set of values, as input and produces some value, or set of values, as output.
الـAlgorithm هي مجموعة خطوات واضحة ومحددة تأخذ Input وتنتج Output بهدف حل مشكلة معينة. 
**algorithm** is a step-by-step set of instructions designed to perform a specific task or solve a particular problem. 
> **الخوارزمية** هي مجموعة خطوات مرتبة ومنطقية لحل مشكلة أو تنفيذ مهمة معينة. 

مثال 
عندي ارقام عايز ارتبها زي دي 
الـProblem نفسها:
Input:
5 2 9 1 7
Output:
1 2 5 7 9
ازاي اوصل لل output ده اصلا 
هنا يأتي دور الـAlgorithm , قارن الرقم الأول بالثاني , - لو الأول أكبر، بدّلهم ,  قارن الثاني بالثالث , 1. كرر العملية, أعد العملية أكثر من مرة حتى تصبح الأرقام مرتبة.  = >> دي Algorithm.
طيب ليه أصلًا اخترعنا الـAlgorithms == > الـComputer **غبي جدًا** بالمفهوم البشري أنت ممكن تقول لشخص:
> "رتبلي الأرقام دي."  هو هيفهم المقصود لكن الكمبيوتر لا يفهم "رتبهم" بهذه الطريقة لازم تقول له بالضبط يعمل ايه والخطواط ايه بالظبط زي  Compare و Swap  و Move و Repeat و Stop 

ذن إحنا بنستخدم الـAlgorithm لكي نحول **المشكلة التي يفهمها الإنسان** إلى **خطوات دقيقة قابلة للتنفيذ بواسطة الكمبيوتر**. 
ده بالضبط سبب أهمية الـAlgorithms في Computer Science؛ فهي مش مجرد Code، بل طريقة منهجية لحل المشاكل. MIT Press نفسها تصف الـAlgorithms بأنها مجموعة تعليمات تُستخدم لتنفيذ عمليات وحسابات ومعالجة بيانات وحل أنواع من المشكلات 
Algorithm ≠ Code 
دي من أهم الحاجات اللي لازم تثبت في دماغك لان الـAlgorithm **مش هي الـC++ أو C# أو Python code** الـAlgorithm هي **الفكرة والحل** والـCode هو **ترجمة الفكرة إلى Programming Language** 
#EX 
### Problem عايز أجيب أكبر رقم من:
5 9 2 7 3
### Algorithm
1. Assume the first number is the maximum.
2. Compare it with the next number.
3. If the next number is larger, update maximum.
4. Continue until the end.
5. Return maximum.
ممكن بعد كده أكتب الـAlgorithm دي بـ: اي لغة برمجة بقا عادي لان الفكرة واحدة 
**Algorithm** = طريقة التعامل مع البيانات وحل المشكلة. 
### Sort Algorithm (Bubble Sort )
repeatedly swaps adjacent elements if they are in the wrong order Repeats until the list is sorted.
بيبدل بين العناصر المتجاورة لو ترتيبهم غلط، ويكرر ده لحد ما كل العناصر تبقى مظبوطة.  
Compare → Swap → Repeat 
**causing the largest unsorted element to move to the end of the unsorted part after each pass.** 

**Use case:**
- للتعليم والفهم فقط، مش عملي مع بيانات كبيرة.  
    **Complexity:**
- Best: `O(n)` (لو تقريبًا مترتب)
- Average: `O(n^2)`
- Worst: `O(n^2)`
فكرته ببساطة اني هتحرك بالرقم الكبير و ازوقة ناحة اليمين او اتحرك بالرقم الصغير وازوقة ناحية الشمال 
اول همسك ال List بتاعتي من اول index وهبدا اقارن كل رقمين جمب بعض ببعض لو لقيت الرقم الي علي الناحية الشمال اكبر من اليمين هعمل swap ولو اصغر هسيبهم وفي الحالتين هسيب المكان الاول واروح ل Index الي بعديه وهكذا وهكذا لغاية ما اعدي علي ال Items كلها 
ده مثال مثلا 
![[Pasted image 20260815124017.png]]
دي اول loop عملتها اني وديت اكبر رقم في الاخر خالص وبقيت ضامن اني مع اول loop عملتها علي ال Items كلها اني وديت اكبر رقم في ال List في اخر ال list الي هو هنا 6 طب هل كدا ال list اتعملها Sort اكيد لا عشان كدا في nested loop عشان افضل اكرر ال iteration دي اكثر من مرة ولكن مع كل مرة بنفص 1 عشان ببقي ضامن اني وديت اكبر رقم في الاخر مع اول iteration والي بعده قبليه وهكذا فاهمني 
ال array لسه ماترتبش اه ولكن في اول iteration انا متاكد ان اكبر رقم في array موجود في مكانه الصحيح في اخر ال list طب لازم بقا عشان اخلي الترتيب كله صح من الصغير للكبير لازم اكرر الموضوع تاني اكثر من مرة  يبقي مع كل Iteration بحط في كل مرة اكبر رقم ثم تاني اكبر رقم ثم التالت وهكذا في اماكنهم المظبوطة 
ده هيبقي ال implementation بتاع ال Bubble Sort 
![[Pasted image 20260815134634.png]]

كل algorithms في ال Sort بيبقي ليه حاجة اسمها Complexity or order 
معناه max number of iteration عشان توصل للحل الصح اكبر عدد لفات ممكن تعملها عشان توصل للحل الي انت عايزو او يطبق ال algorithm فطبعا عارفين ان Bubble Sort هو N ^2 
بس احنا بنقلل ده اني ببقي ضامن ان في رقم اولا هيترتب automatic لما ارتب 99 من 100 اكيد ال 100 ده هيترتب by default مش لازم اعدي عليه يبقي في اول loop خالص مش لازم امشي كل اللفات كفايه ايه n-1 
في Enhance اخير بقا ايه هو افرض ان ال array أصلا جاتلي كلها مترتبة او انها فيها رقم او رقمين بس هما الي مش في مكانهم الصحيح ف ليه امشي بردو n^2 علي الفاضي امشي عدد لفات كتير زيادة 
ف الفكرة اني هل اقدر اكتشف في ال algorithm الي انا فيه ان ال array اترتبت خلاص ف اوقف ال iteration عشان اوفر اللفات الي بعد كدا الي هيبقي مالهاش لازمة وزيادة في ال Complexity وبس وتبوظ ال performance 
طب تعالي نحاول نعرف هل ممكن نعرف ان ال Array اترتبت 
لو مثلا معايا الارقام دي 1 2 3 4 6 5 هل الارقام دي مترتبة لا لاني مشيت بعيني عليهم كلهم واكتشفت ان في رقمين مش مترتبين صح طب ول اديتك كدا 1 2 3 4 5 6 هلاحظ اني مشيت عليهم كلهم لقيتهم كلهم مترتبين ف مش محتاج اعمل عليهم اي operation 
يبقي لو انا دخلت اللوب الي هي Nested الي فيها بقارن ولقيت نفسي مادخلتش في if condiation ولا مرة يبقي كدا الارقام مترتبة يبقي مش محتاج loop تاني من فوق اطلع بقا صح يبقي نعمل flag نشوف فيه في كل مرة بنخش في ال for nested لو دخل فيها يبقي ال flag ب true يبقي لسه الارقام مش مترتبة لو طيب مادخلش ف مرة يبقي كدا خلاص الارقام اترتبت ييبقي مش محتاح loop تاني يبقي كدا اطلع مالهاش لازمة iteration مرة اخري ف ال flag الي بعمله ده هيعرف ال loop الي برا ال list اترتبت ولا لا ف اللوب الي برا اصلا ك logic هي تمثل انا هعيد نظر علي الارقام تاني كلها عشان لو فيها لسه ارقام ماترتبش 
ف ال implementation يبقي كدا 

![[Pasted image 20260815163403.png]]
وممكن اخلي الكود كدا افضل 
![[Pasted image 20260815163616.png]]

كدا خلصنا ال bubble sort 
_________
Selection Sort 





