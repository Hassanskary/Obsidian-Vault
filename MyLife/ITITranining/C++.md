# `include<iostream>`  I  input & O output  Stream منبع او مخزن 

`int main {} fun start من خلالها الكود حتي لو في حاجة قبلها هي بردو الي ببدأ منها الكود` 
`return 0 // ان انتهي البرنامج بشكل طبيعي بدون اي اخطاء` 
لو كتبت بدل `int main ` كتبت `void main` ف هنا مش هعرف اكتب `return 0` 
Print sum between two number 

`#include <iostream>`
`using namespace std;`

`int main()`
`{`
	`int x = 10, y = 20;`
	`int z = x + y; //  memory بستهلك` 
	`cout << z << endl;`
	`return 0;`
`}`
لو انا بقا كل شوية عايز اجمع رقمين يعني كدا في كود معين هو هو عايز استخدمه اكثر من مرة ف الحل هنا بقا اني احط الكود ده داخل __Fun__ واستدعيها كل ما ابقي عايز انفذ الكود المعين ده ف كده وفرت memory كتير وايضا عملت clean code وايضا وفرت اكواد كتير 
datatype +Name of  fun +() +{  implementation   }  
component of fun => Prototype `int sum()`  and  body or implementation `return x + y;`
 and Call Fun `sum(x, y);`   
#EX 
`int sum(int x, int y) {`
	`return x + y;`
`}`
I need take input from User 
Use Keyword `cin>>`
#EX 
`int main()`
`{`
	`int x , y;`
	`cin >> x >> y;`
	`cout<<sum(x, y)<<endl;`
	`return 0;`
`}`
If you want print max number by two condition  & two operator only 
`int print(int x,int y,int z) {`
	`int mx = x;` 
	`if (y > mx)`
		`mx = y;`
	`if (z > mx)`
		`mx = z;`
	`return mx;`
`}`
`int main()`
`{`
	`int x, y, z;`
	`cin >> x >> y >> z;`
	`cout << print(x, y, z)<<endl;`
	`return 0;`
`}`
لو عايز استخدم fun للطباعة فقط الي هي يعني استخدم فيها `cout only` يبقي استخدم `void` 
`void لا ياتي معاها retun` 
وماينفش بردو في ال main اكتب `cout for void fun` لانها مش بترجع قيمة اصلا عشان اطبعها بالعقل كدا ي اخي 
default value or argument in Fun 
`int print(int x,int y,int z=2) {`
	`cout << print(x, y)<<endl;` 
	هنا مش جايبلي ايرور مع اني مدي ال fun او pass لها 2 values فقط عشان في قيمة default للرقم الثالث ب 2 لو انا مدتهلوش قيمة ولو اديتو طبعا بيبدل القيمة دي بال default 
كل بقا الي كنت بعمله فوق ده هو عبارة عن pass by value يعني مش بيتاثر في ال main 
ف عشان بقا اخلي المتيغر الي pass في ال funلما اغير في قيمتة داخل ال fun يتاثر في ال main فلازم اعمل pass by reference  ازاي  كدا `int print(int &x)` 
#EX 

`#include <iostream>`
`#include<string>`
`using namespace std;`
`int print(int &x) {`
	`x += 1;`
	`return x;`
`}`

`int main()`
`{`
	`int x;`
	`cin >> x ;`
    `cout<<print(x)<<endl;`
    `cout<<print(x)<<endl;`
	`cout << x << endl;`
	`return 0;`
`}`

```
Built in Function  in Library #include<cmath> & ,#include<algorithm>
```
 `pow(x, 2)`
 `sqrt(x)`
 `ceil(10.5);// 11 اكبر عدد صحيح`
`floor(10.5);// 10 اصغر` 
`fabs(-30); //absolute`
`log(x) ;
	`max(10, 20);`
	`min(30, 40);`
    `max({ 10,20,30 });`
	`swap(x, y);`
Swap between two number without third variable 
`int x = 40, y = 70;`
`y = x + y;`
`x = y - x;`
`y = y - x;`
### Class => New data type , contain properties (fields) & Actions(methods) 
 #EX 
  `class car { // write in c++`
`};`
 Properties or fields or attributes for class write by Access Modifier _Private_  while 
 Function or methods or actions for class write by Access Modifier _Public_  
 اي حاجة بتبقي مكتوبة في ال private scope مقدرش اعملها access في ال main فهي بتبقي خاصة بال class نفسه فقط اقدر اتعامل او اعملها access بداخل ال class فقط وعشان اقدر بقا access ال fields الي في class الي معمولة private ف بوصلهم عن طريقة ال function الي بتبقي معمولة public 
 
 #EX 
  `class car {`
 `private :`
	 `string name;`
	 `int model;`
	 `int maxspeed;`
	 `string color;`
 `public :`
	 `void setName(string n) {`
		 `name = n;`
	 `}`
	 `string getName() {`
		 `return name;`
	 `}`
	 `void setColor(string c) {`
		 `color = c;`
	 `}`
	 `string getColor() {`
		 `return color;`
	 `}`
	 `void setModel(int m ) {`
		 `model = m;`
	 `}`
	 `int getModel() {`
		 `return model;`
	 `}`

	 `void setMax(int ms) {`
		 `maxspeed = ms;`
	 `}`
	 `int getMaxspeed() {`
		 `return maxspeed;`
	 `}`
`};`
Create object 
`Car c;` 
`c.setName("BMW");`
`cout << c.getName()<<endl;`
يبقي انا ما اقدرش استعدي اي حاجة من class معين غير لما اعمل object same type this class 
- Fun Set =>Take Value 
- Fun Get=> Print Value
_________
Constructor => same name class 
Not return type or void 
call when create new object 
يعني اول ما اعرف object جديد علطول يتعمله call ويتنادي عليه وينفذ الكود الي جواه هو اول حاجة 
Constructor enter public scope 
`class Triangle {`
`private :`
	`double side;`
	`double base;`
	`double hieght;`
`public :`
	`Triangle() { // Constructor` 

	`}`
Types for Constructor 
1. empty or default مش باخد اي برامتير ولا اي حاجة هو من جواها بس ممكن ابقي بطبع حاجة او بعمل intial for private fields 
خلي بالك ان كل object بي call واحد فقط بس من ال constructors  ف عادي في ال class بيبقي موجود اكثر من constructor هو لما اجي create object ب ي call واحد فقط منهم هو ده الي بيتنفذ اول حاجة وبعد كدا بقا ال object يقدر ي call اي fun موجودة في ال class وممكن اكثر من مرة عادي 
2. parameterize Constructor => take input parameter 
   وفي الاغلب بتبقي طبعا هي عبارة عن قيم لل attributes خاصة بال class الي بتبقي في ال private اكنها initital value ليهم 
`Triangle(double b ,double h){`
	`base = b;`
	`hieght = h;`
`}`
	`Triangle t4 (10,20 // in main` 
 Possible can this 
 `Student(string n, int id=20) {`
	`cout << "Parametertize Constructor\n";`
	`Name = n;`
	`Id = id;`
`}`
    
	Student s2("Ali"); //in main

_and can exist multi parameterize constructor in same class_
في مشكلة بقا عندي ان مثلا عندي fields كتير جدا ف ال parameterize constructor هو دورة اني بديله قيم لكل ال fields دي عشان يديها قيم ف الاول انا عايز اضعها ف بدل بقا مادي قيم كتير جدا بقا ك input parameter لل constructor وايضا هضع values كتير اوي بردو في ال main لل fields دي ف الحل بقا اني اخلي ال constructor ياخد input parameter object من نوع نفس ال class ف ده كتابتة ازاي هو يسمي اولا ب  _Copy Constructor_  
 `Student(const Student&obj ){// هنا اختصرت كل ال`
                           `// argument or input parameter`
						   `// الي كنت هكتبها هنا`  
	`Name = obj.Name;`
	`Id = obj.Id;`
`}`
this in main 
`Student s2("Ali");`
`Student s3(s2);`
or 
	`Student s4 = s2;`
	 هنا بيتنفذ copy constructor
يبقي ال copy constructor هو constructor بياخد input parameter object same name class 
4. **Dynamic Constructor** (خاص بالـ Heap)

🔹 بيستخدم الـ `new` جوه الـ constructor لإنشاء memory في الـ heap.

`class A {     int *p; public:     A(int n) {   // dynamic constructor         p = new int;         *p = n;     }     void print() { cout << *p << endl; } }; int main() {     A obj(100);     obj.print(); // 100 }`

________
_____
#### Destructor 
same properties for Constructor but + ~(tilde) before name 
No take any parameter and not return type or void 
يعني هو بيبقي واحد فقط بس في ال class ويتنفذ اخر حاجة خالص يعني كدا هو مافهوش overloading 
delete object dynamic from memory 
يعيني هو شهادة وفاة ال object يعتبر 
ويتم استدعاه امتي لما يتقل ال scope بتاع ال main مثلا بس لو هو معرف ف حاجة اخري ال object يبقي اي قفلة scope هو فيها يتم علطول استدعاء ال destructor 
في ملحوظة بس كدا علي الماشي اني في حال اني ماكتبتش اي access Modifier هتبقي ال default Private 
في طريقة اخري في كود ال cpp  بدخل ال values لل fields في ال constructor 
	`Rectangle(int a, int b) : W(a),H(b) {` 
		
		`cout << "Welcome to Class Rectangle \n ";`
	`}`
ملحوظة مهمة جدا ان لما اجي احذف obj من ال memory او انفذ destructor بتاع obj معين بينفذ او يحذف اخر object created ثم الي قبله وهكذا يعني كدا كود اول object داخل ال destructor هيتنفذ اخر واحد وهو هيحذف من ال memory اخر واحد 
#EX 
in class 
`~Rectangle() { // delete obj from memory` 
	`cout << W << " " << H << endl;`
	`cout << "Bye Bye \n";`
`}`

`int main()`
`{`
	`Rectangle r(10, 20);// here call constructor`  
	`return 0;`
`}// here call destructor`

`Rectangle(int a, int b) :W(0),H(0) {` 
	
	`W = a, H = b;`
	`cout << "Welcome to Class Rectangle \n ";`
	`Rectangle rr;`
`}`  
هنا انا معرف object داخل constructor parameterize ف الي هيحصل انه هي call ال default constructor وينفذه ثم بعديع ع طول right care bracktes ف هنا هي call بقا الdestructor وي delete this object  from memory 8  
- ملحوظة مهمة جدا بقا اني لما اجي انشأ object داخل constructor معين مش اخليه يستدعي نفس ال constructor كدا اكني بطبق concept recursion وهي اني بنده علي نفس ال fun تاني وللكن بقا هنا مافيش base اقف عنده ف هيسبب هذا اني هدخل في infinite loop
-  ممكن اعرف fun معينة في ال class اكتب بس ال structure الخاص بيها ثم خارج ال class اكتبلها ال implementation بتاعهالا طب ده بيتم ازاي 
	`void Print(); // enter class` 
	`// here outside class` 
	`void Rectangle :: Print() {`
	`cout << "hieght = " << H << "  weight = " << W << '\n';`
`}`
واقدر اعمل الحوار ده بردو في ال constructor ايضا طب ازاي 
	`Rectangle(int a, int b);`
`outside class` 
`Rectangle::Rectangle(int a, int b) :W(0), H(0) {`

	`W = a, H = b;`
	`cout << "Welcome to Class Rectangle \n ";`
	`Rectangle rr;`
`}`

ملحوظة مهمة كدا في ال cpp ان لو خليت object يساوي Object اخر فهو بيساويه ف كل حاجة حتي الي values ولما اغير في واحد منهم في القيم بتاعتة مش هياثر في الاخر يعني لو واحد قيمتة ب Hassan , 10 والتاني خليته يساوية بقا ب Hassan , 10 ايضا ف لو غير ف الاولاني خليته ب Ahmed , 20 ف التاني عيظل عادي ب Hassan ,10 لاني هنا شم بتعامل مع address
 في ال heap او اي احجة من دول  
##### Friend Function هو بيبقي صديق ل class معين
عشان يقدر ي access ال data الي فيه الي عبارة عن private member  
ال static value بيخلص لما البرنامج بيخلص او يتعمله pop يعني بس انا بقا بعرف ال prototype بتاع ال function داخل ال class بدون Body او Implementation واكتب قبلها ال keyword _friend_ ثم بقا احطلها body عادي خارج ال class ومن هنا اقدر ابقي عامل Input parameter object from this class and can access private field in this case 
#EX 
`class Myclass {`
	`int a, b;`
`public :`
	`Myclass(int aa, int bb) {`
		`a = aa, b = bb;`
`}`
	`friend int sum(Myclass obj);`
	`void summ(int, int);`
`};int sum(Myclass obj) {  // قدرت هنا اوصل ل private fields` 
	`return obj.a + obj.b;`
`}`


Friend class => انا عشان في class اخري 
عايز اخد object منها وهي مافيش حاجة بينا ف هقولو خلينا اصدقاء واخد منك object 









