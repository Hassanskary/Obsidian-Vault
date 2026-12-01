---
aliases:
---
# تستخدم في ال Embedded Systems و software OS 

`#include<stdio.h>` => دي header file او library 
هي تستخدم في ال `printf , scanf` ليه طيب اصلا بسنستدعيها عشان تستخدم مكتبات (Libraries) جاهزة بدل ما تكتب كل حاجة من الصفر. 
وايضا بعض الحاجات الي بحتاجها في المكتبة دي - `gets()` / `fgets()` → قراءة نص و  `puts()` → طباعة نص 
`#include<stdlib.h>` => بتستخدم في ادارة الذاكرة 
- `malloc()` / `calloc()` / `free()` → حجز وتحرير الذاكرة 
- - `atoi()` / `atof()` → تحويل نص (string) إلى رقم
- `rand()` / `srand()` → توليد أرقام عشوائية
-  `exit()` → إنهاء البرنامج 
`#include<string.h>` => اشهر ال fun 
- `strlen()` → طول النص
- `strcpy()` / `strncpy()` → نسخ نص
- `strcmp()` → مقارنة نصوص
- `strcat()` → دمج نصوص
`#include<stdbool.h>` => - بتستخدم في : تعريف النوع `bool` في C (لأن قبل C99 ماكانش فيه Boolean حقيقي

#EX 
`#include <stdbool.h>`
`bool flag = true;`
`if (flag) {`
    `printf("True");`
`}`
_________
**main Function**  => نقطة بداية تنفيذ البرنامج 
`int main() {`
    `// كودك هنا`
    `return 0;`
`}`
###  الـ Operators

1. **Arithmetic Operators**: `+ - * / %`
    
2. **Relational Operators**: `== != > < >= <=`
    
3. **Logical Operators**: `&& || !`

**switch** (للاختيارات المحدودة)=>  run with _int & enum & char_  
`switch (grade) {`
    `case 'A': printf("Excellent"); break;`
    `case 'B': printf("Good"); break;`
    `default: printf("Other");`
`}`
## **لو ما حطتش `break` بعد `case`**

- البرنامج هيكمل تنفيذ **باقي الحالات اللي بعده** حتى لو الشرط مش مطابق (وده اسمه **fall-through** behavior).
- واقدر اعمل اكثر من case تحت بعض عادي 
`switch (grade) {`
    `case 'A':`
    `case 'B':`
    `case 'C':`
        `printf("Pass\n");`
        `break;`
- ال default مش لازم تتحط في الاخر ممكن احطها ف _اي مكان عادي_ وممكن اصلا بقا _ما احطهاش خالص عادي_  
________
### do while in C بيتنفذ مرة واحدة على الأقل
لسبب: الشرط بيتفحص **بعد** تنفيذ الكود، مش قبله. 
`do {`
    `// الكود اللي عايز تنفذه`
`} while (condition);`
- لازم تحط **semicolon** `;` بعد الـ `while(condition)`. 
`#include <stdio.h>`

`int main() {`
    `int i = 1;`

    do {
        printf("i = %d\n", i);
        i++;
    } while (i <= 5);

    return 0;
}
_______
### `printf` و `scanf` 
بيستخدموا حاجة اسمها **Format Specifiers** وهي رموز بتحدد نوع البيانات اللي هتطبعها أو هتقرأها 

1.  int or bool => %d 
2. float => %f 
3. decimal => %lf 
4. char => %c
5. string => %s
#EX  
`int age;`
`printf("Enter age: ");`
`scanf("%d", &age);`  
`printf("Age = %d\n", age`);

`float price;`
`printf("Enter price: ");`
`scanf("%f", &price);`
`printf("Price = %.2f\n", price); // .2 لتحديد عدد الكسور`
- مع `scanf` لازم **`&`** قبل المتغير، ما عدا الـ Arrays والـ Strings. 
`int x = 100;`
`printf("%s", x); // هنا بيحاول يفسر الـ 100 كعنوان في الذاكرة`
ده ممكن يطبع حروف عشوائية أو يعمل Segmentation fault. 
_______
## تعالي نخش طيب علي الاسئلة الي جات ف الاجزاء دي كدا 
1. What is the primary use of a loop in programming?

- A) To reduce the length of the code.
- B) To execute a block of code once.
- C) To execute a block of code multiple times.
- D) To prevent errors in the code. 
الاجابة _c_ طبعا لان فكرته الأساسية هي إنه يكرر تنفيذ نفس الكود **أكتر من مرة** طالما الشرط اللي إحنا محددينه متحقق. 
2. 2. Which of the following is a disadvantage of using loops?

- A) They make the code more efficient.
- **B) They can lead to infinite loops.**
- C) They reduce the complexity of the code.
- D) They are difficult to understand.
  الاجابة B عشان لو كتبت condition غلط في ال loop هيادي انه يحصل infinite loops ودي هتعلق ال program اصلا 
  3. 3. How do loops contribute to the scalability of code?

- A) By making the code more complex.
- B) By reducing the amount of code.
- **C) By allowing the code to handle larger datasets without increasing code size.**
- D) By making the code run faster.
  الاصح هي C عشان الفايدة الاكبر من اللوب هي انه بيخليك تستخدم نفس الكود هو هو اكثر من مرة فعلا 
  4. 4. Which scenario is NOT ideal for using a loop?

- A) Iterating through a list of items.
- B) Repeating a task until a condition is met.
- C) Executing a block of code a fixed number of times.
- **D) Performing a single operation on a variable.**
لان انت اكيد مش هتستخدم اللوب عشان ف الاخر تعمل عملية واحدة كدا هتعمل complexity علي الفاضي ي اخي 🤨
5. 5. What is a common issue that can occur with nested loops?

- A) They simplify the code.
- B) They always improve performance.
- **C) They can lead to performance bottlenecks.**
- D) They reduce code readability
اكيد الاداء هيقل لما استخدم nested loop لان ال complexity هتزيد جدا 
6. 6. What happens if you forget to update the loop variable in a while loop?

- A) The loop will execute exactly once.
- B) The loop will never start.
- C) The loop will result in a syntax error.
- **D) The loop may run infinitely.**
  ف طبعا لو ال i مثلا اكبر من 1 ومش بعمل ++ او بغير في قيمتها اصلا وثابتة ف ده مش ايرور بس هيفضل ي لوب بقا ينجم علطول 😲
  7. Which of the following is true about a do-while loop?

- **A) It executes at least once before checking the condition.**
- B) It never checks the condition.
- C) It may never execute the loop body.
- D) It is the same as a while loop
  دي سهله مش محتاجة شرح 
  8. What is the purpose of a break statement inside a loop?

- **A) To exit the loop immediately.**
- B) To pause the loop and resume later.
- C) To skip the current iteration and move to the next one.
- D) To restart the loop from the beginning
  دي بردو سهله مش محتاجة انت بتعمل break أصلا لان لو شرط او حاجة معينة اتحقق ف الكود انت عايزو تروح طالع علطول من اللوب 
  9. In which of the following scenarios would a loop be most useful?

- A) Checking if a number is positive or negative.
- B) Sorting a list of numbers.
- **C) Repeatedly prompting a user for input until valid data is entered.**
- D) Calculating the square root of a number.
  هنا هتشك طبعا في ال sort بس هو مش ال most عشان ممكن استخدم اكثر من algorithm في حسابها عادي لكن الحاجة الاساسية الي هحتاج فيها ال loop هي ان ال user يفضل يدخل data لغاية ماتكون صح واكرر نفس ال condition 
  10. Which loop type is best suited for iterating over a collection of items, such as elements in an array?

- A) while loop
- **B) for loop**
- C) do-while loop
- D) if statement
  دي مش محتاجة 
  11. What is a potential risk of using nested loops?

- A) Simplified code structure.
- **B) Reduced readability of the code.**
- C) Decreased likelihood of syntax errors.
- D) Increased speed of execution.
  الوحيدة الي حاجة سيئة اصلا 
  12. How can you avoid an infinite loop in a while loop?

- A) By not using the loop at all.
- **B) By ensuring that the loop condition eventually becomes false.**
- C) By using a break statement after the first iteration.
- D) By setting the loop condition to always be true.
دي b طبعا عشان انك تبقي ضامن ان في iteration معين الشرط مش هيتحقق وهتطلع من اللوب 
13. What will happen if you use the following printf statements with incorrect data types?
    ![[Pasted image 20250811035107.png]]
- A) Both lines will print the correct values.
- **B) The first line will cause undefined behavior because %d expects an integer, but a string is passed.**
- C) The second line will print the integer value correctly using %s.
- D) Both lines will result in a compilation error
  هو الاولاني بيستني int لكن انت بتمرر string الي هو عبارة عن عنوان في array ف طبعا هيطبع قيمة غلط او يحصل crash وده اسمه **undefined behavior**. 
	  طب التاني بيستني pointer ل list من ال char لكن انت مديه int فممكن يحاول يفسر الرقم انه عنوان string in memory ف ممكن ينجح عادي 

14. What is the output of the following C code?
![[Pasted image 20250811035958.png]]
- **A) bank**
- B) currency
- C) bankcurrency
- D) Nothing is printed
return 0 هتقفل البرنامج خالص او هتطلع خلاص من ال fun 
15. ![[Pasted image 20250811040413.png]]

- **A) vamosArgentine**
- B) Argentinevamos
- C) vamos
- D) Argentine
________
#### array in C 
- الـ **array** في C هو مجموعة عناصر من نفس النوع مخزنة **بشكل متجاور** (contiguous) في الذاكرة. 
  `int a[5];    
`int b[5] = {1, 2, 3};    index 3 4 is 0 
`int c[] = {10, 20, 30};  // الحجم يُشتق من المصفوفة → هنا size = 3`
- لو `a` محلي (داخل دالة) → **قيم غير معرّفة** (garbage) ,  - - لو `a` global أو `static` → **تُملأ بالصفر** تلقائيًا.
  - **لو عطيت initializer جزئي** → الباقي يُملأ بـ `0`. زي تاني مثال 
### 2D arrays (مصفوفة ثنائية البُعد)
`int mat[3][4]; 
`int mat[2][3] = { {1,2}, {3} };`  
كدا في اول صف اول 2 row قيمتهم 1 و 2 والثالث هيبقي ب 0 وتاني صف اول row هيبقي قيمتة ب 3 والباقين ب 0 
تمرير المصفوفة للدوال
- التمرير يكون عادة كـ pointer إلى العنصر الأول. لذلك من الأفضل تمرير **الحجم** مع المصفوفة لأن الدالة لا تعرف طولها:

`void printArr(int arr[], int n) {` 
`for (int i=0;i<n;i++) printf("%d ", arr[i]);` 
`}`

`int x = 5; // here store 5 in x and x this e.x store in memory in address 0x100` 
`int *p = &x;* // لكن هنا بقا ده هيبقي مخزن عنوان x الي ف ال memory مش القيمة`  
هنا بقا ده هيبقي مخزن عنوان x الي هو  0x100 الي في ال memory مش القيمة 5 
- النجمة `*` في التعريف معناها إن ده **Pointer لنوع معين** (هنا int). 
  `printf("Address of x: %p\n", p);   // يطبع عنوان x`
  `printf("Value of x using pointer: %d\n", *p); // يطبع 5`
      `*p = 10; // يعدل قيمة x عن طريق البوينتر`
    `printf("New value of x: %d\n", x); // يطبع 10`
في C، اسم الـ array بيشتغل زي **Pointer لأول عنصر** فيه. 
`int arr[3] = {10, 20, 30};`
`printf("%p\n", arr);    // عنوان أول عنصر`
`printf("%p\n", &arr[0]); // نفس العنوان بالظبط`
`printf("%d\n", *arr);     // 10`
`printf("%d\n", *(arr+1)); // 20`
لو ما خصصتش للـ Pointer عنوان، بيكون قيمته **غير معروفة** (Garbage)  ف الافضل تعمل كدا بقا 
`int *p = NULL; // معناه إنه مش بيشاور على حاجة حالياً`
Pointer to Pointer
`int x = 5;`
`int *p = &x;`
`int **pp = &p; // Pointer بيشاور على Pointer`
ايه الفرف بين لوكتبت كدا `char arr[] = "hassan"; او كدا char *arr = "hassan";
اولا اول واحدة اقدر اعدل علي القيم عادي 
`arr[0] = 'H'; // مسموح`
ولو طبعت اول عنصر `arr[0] هيطبع h عادي`
ولكن بقا لو كتبت كدا `printf("%s", arr);`  الـ array بيتحول (decay) تلقائيًا لعنوان أول عنصر فيها. 
هيتعامل مع العنوان على إنه string ويطبع `"hassan"` 
-  لان `arr` لوحده هنا بيمثل عنوان أول حرف (`'h'`)، والـ `%s` هيمشي على الحروف لحد ما يلاقي `\0`. ف عشان كدا هيطبع الكلمة كلها لكن لو كتبت كدا `printf("%p", arr); هيطبع العنوان بتاع اول عنصر عادي نفسه الي ف الذاكرة 
  طب ثانيا مقدرش اغير في اي قيمة في ال array يعني `arr[0] = 'H'; // ` غلط Read-Only Memory
  - اللي حصل إن `"hassan"` موجودة في مكان ثابت في الذاكرة، والبوينتر `arr` بس بيشاور عليها.
    والباقي بقا زي الحالة الاولي اني لو طبعت اول عنصر هيطبع h بس عادي ولكن لو كتبت اسمه فقط وقبلها %s  فهيطبعه كله hassan ولو كتبت %p هيطبع عنوان اول عنصر
________
#Question 
- What is the output of the following code?
  ![[Pasted image 20250811063652.png]]
- **A) greek**
- B) p1
- C) Compilation error
- D) greekp1
هنا عشان p1 مخزن ف ال stack دول 'g' 'r' 'e' 'e' 'k' '\0'   ف السطر التاني ده كدا p2 هتبقي شايلة عنوان اول حرف في  p1 ألي هو g يعني لو كتبت كدا `printf("%c \n",*p2); هيطبع g ولو من غير استريك هيطبع عنوانها  لكن استخدم %p 
لكن بقا لوكتبت كدا `printf("%s \n",p2)`; ده كدا هيتعامل مع العنوان كانة string وهيمشي لغاية ما يلاقي 0\ ويقف ف هيطبع greek كلها 
- What will be the output of this code?
  ![[Pasted image 20250811064944.png]]
-  A) 1
- B) 2 
- **C) 0** 
- D) Compilation error
  
- 49- What will be the output of the following C code snippet?
  ![[Pasted image 20250811065858.png]]
- **A) 1, 5**
- B) 1, 4
- C) 4, 5
- D) Compilation error
- ![[Pasted image 20250811070000.png]]
-  في  سؤال و 51 و52 و53 تبقي اقراهم من الشيت مشروحين كويس 
_______________
_________



`


`




