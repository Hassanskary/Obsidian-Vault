ايه هي ال Relational DB هي Data Structure 
ال Data بتتخزن في مجموعة من ال Tables وال Tables دول هتربطهم مجموعة من العلاقات او ال Relationships وكل Tables فيها مجموعة من Rows or Columns 
ال Columns بنسمية Field or Attribute الي هو يعني العمود بتاع ال Table 
وال Rows بردو بنسميها Record or Tubles وطبعا تقاطع ال Record مع ال Column بيديني Cell ودي ال بيبقي فيها ال Value 
اول خطوة بقا بنبدأ بيها عشان ن Design ال DB بتاعتنا اننا بنسمع ال Requirements ف احنا ف الاخر عايزين نحولها لمجموعة من ال Tables في ال DB 
فف الاول بنعمل Diagram or ERD عشان نقدر من خلالها نحدد ال Tables والعلاقات الي بينهم عامله ازاي عشان اقدر اطبق ده فعليا والهدف من الرسمة دي اننا يبقي في سهولة تواصل بينا وبين بعض لما نيجي نكلم عن ال app وفي نفس الوقت فهم ال Follow بتاع ال app لما نقرأ كود غير لما نشوف Diagram وهيبقي اسهل عليك انك ت Detect app ويسهل ايضا اكتشاف الاخطاء ونصحح ده في الرسمة ثم ن Represent ده ككود بقا . 
ف عندنا بردو في ال DB مجموعة من ال Diagrams عشان نحط ال Design بتاع ال DB ونحدد العلاقات الي هتكون موجودة ف واحد من ال Models or Diagrams الي بيساعدني ف ده اسمه Entity Relationship Diagram الي هو _ERD_  فهو ف الاخر عبارة عن رسمة بيوضح ال Design بتاع ال DB ده عامل ازاي 
وطبيعي بعد ما اخلص الرسمة دي احول ده لمجموعة من ال Physical tables in DB 
### Entity Relationship Diagram (ERD)=> identifies information required by the business by displaying the relevant entities and the relationships between them
بتحدد المعلومات الي بتتطلب business مش خلال بقا اني اقدر احدد ال entities وال relationships الي بينهم وبعمل ده علي شكل رسمة زي ما قولنا 
#### DB Administrator 
ده بيشوف ال db محتاجة resources قد ايه زي ram و security و processors 
ايه طيب ال Component الي بتبقي موجودة في ال ERD 
- ده اهمهم هو ال __Entity__ هو It is any thing or object about which data is collected او هو اي شئ ممكن ال User يقدر يعمل عليه Track يخزن عنه بيانات او اخزن عنه بيانات زي ال Person or Student or Department وهكذا ال entity بتمثل ازاي ك رسمة Rectangle جواه اسم ال Entity شبه كدا 
![[Pasted image 20261010141136.png]]

ف اول حاجة بتتعمل بعد ما اقرأ ال Requirement احدد كل ال Entities بتاعت ال System وزي ماقولنا ان اي حاجة مهمة اقدر اخزن عنها اكثر من حاجة او data ف تبقي عبارة عن Entity وبتبقي جواها بقا مجموعة من ال attributes او Properties 
### Types of Entity 
1. strong => can exist independently , has its own unique identifier (Primary Key). ,(_sufficient_)
لا يعتمد علي entity اخري عشان يبقي موجود وبيبقي له PK خاص به هو بيميزه 

2. Weak => An entity that cannot exist without being related to a strong entity; Therefore, it depends on a strong entity to create a unique identifier  _(_no sufficient_)
مثلا عندي Entity Trainee الي هو المتدرب مثلا في اي كورس ف عملت Entity اخري اسمها اقارب ال Trainee دول عشان هما الي بيبقوا ضامنين ال Trainee ده وسميت ال Entity دي ب Relative 
ف تعالي كدا نبص بصه ف مثال عندنا Trainee و Employee و Course و Instructor و Relative 
لو احنا قررنا ف مجموعة ال Entities دي اني مش ه Keep track علي Entity Trainee ده او هلغيه خالص 
فمثلا ال employee معتمدة عليها ف هتتشال هي كمان عشان هي مابقتش موجودة او حتي ال Course هتلاقي ان لا مالهمش علاقة بال entity دي طب لو ال Relative هتتشال بدورها عشان شيلت ال Trainee 
طبعا اه ليه لان وجود ال entity دي كان مرتبط بوجود Entity Trainee ف ال Entity الي وجودة بيبقي معتمد علي وجود entity اخري بنسميه __Weak Entity__  
مش بيقدر ال entity ده بمفرده انه ينشأ pk ف بيعتمد علي entity strong عشان ينشأ pk 
وبيبقي لها Partial key وهي عبارة عن set of attributes بترتبط ب PK الخاص بال owner entity 
بيترسم ازاي طيب بهذا الشكل 
![[Pasted image 20261010142755.png]]

3. Associative Entity => An entity used to represent a many-to-many relationship between two entities. 

في حاجة اخري اسمها __Entity Instance__ ايه ده لما اقول انا عايز ال Trainee الي اسمه كذا وساكن ف المكان الفلاني الي رقم تليفونه كذا يبقي انا خصصت حد بعينه في ال Entity ف بيسمي بهذا المصطلح زي ما كنا بنقول الفرق بين ال Class and Object فهو ده زيها بالظبط لما اكون بكلم In general يبقي ده Entity لما اكون خصصت حاجة معينة وحددت ال Data فعليا خلاص وبقي حاجة Physical فعليا فده Instance 
احنا قولنا ان ال entity هي اي حاجة بتجمع حواليها شوية بيانات ف شوية البيانات الي بجمعهم حوالين ال Entity فهما عبارة عن ال Attributes بتاعت ال Entity او ال Characteristics او الصفات بتاعت تلك ال Entity 
Attributes => the properties or fields that define an entity هو الي بيوصف ال entity  
#EX Name or Salary or Age or Phone or etc 
طب تعالي بقا نشوف ايه هي انواع ال Attributes عشان علي حسب نوع ال Attribute بيختلف طريقة تمثيلة في ال ERD الي بنعملها ف كل Type له طريقة تمثيل مختلفة حتي مش في ERD فقط لا ده في كمان الكود لما نيجي نطبق ده 
1. Simple (Scalars) smallest semantic unit of data , atomic 
 له قيمة واحدة مجردة بدون تفاصيل , EX : gender , SSN 
طب ده بيمثل ازاي في ال ERD 
![[Pasted image 20261010144448.png]]

 2. Composite => يتكون من كذا واحد اخر وممكن استخرج منه تفاصيل اخري من قيمة ATT.  هو عبارة عن
 فهو له قيمة واحدة اه ولكن القيمة دي بتتكون من مجموعة من ال Sub attribute 
 #EX : name = first name + last name  , Address = city + street + country
Can be divided into smaller meaningful parts
![[Pasted image 20250812062706.png]]
دايما اجابتنا علي اي سؤال في ال Design علي حسب ال Depends الي معاك او ال Requirement الي معاك 
ف احنا بنعمل ال Address ف بقولك هو Simple or Composite ف علي حسب ال Client الي هو عايزو ايه 
ف ال Design بتاع ال DB مش المفروض تبقي كدا لا المفروض الي بيفرضة ال Business Requirement الي نسبة مليون في الميه بتتغير من Client لتاني تمام ف خلي بالك من النقطة دي جدا ينجم 
3. Multi Valued (List) ممكن يبقي له اكثر من قيمة عادي للشخص الواحد
EX : Color , Phone 
![[Pasted image 20250812063052.png]]
ده خلي بالك بقا بعد كدا بتفصله في table لوحده وتربطة بال entity الاساسي 
4. Derived  Stored => it’s calculated in run time , يعني بعرف قيمتة من قيم اخري موجودة 
EX: age , Birthdayبمعلومية ال 
![[Pasted image 20250812063553.png]]
وده مش بيتم فيه طلب قيمتة من ال user 
5. Complex => Composite + multivalued Ex (customer may have more address and address is composite from city and street
   ![[Pasted image 20250812063806.png]]

Attribute Values 
   - sometimes attribute Values is set to Null 
    يعني مالهاش قيمة زي ايه مثلا او امتي تكون كدا لما تكون not applicable or unknown Values لما تكون غير ملائمة انها تتحط او غير معروفة حاليا مثلا ال Trainee بيبقي له Attribute تاريخ انتهاء الخدمة العسكرية وينفع دي مع مين بس مع ال Male لكن لو Female ف مش Applicable اصلا عليها وبالتالي هتكون ال Row بتاعت اي Trainee female هتبقي ب Null طب بردو من ضمن الحاجات الي بسجلها عن ال Employee تاريخ خروجة من الشركة وهو لسه موجود ف حاليا ال Value Unknown ف هتبقي الان ب ايه ب Null بردو وخلي بالك وجود ال Null اصلا حاجة مش لذيذة خالص ودايما واحنا بن Design DB هنحاول نقلل ان يبقي في Values null علي قد مانقدر بشكل كبير جدا لانه بعد كدا هنعرف انه بيسبب مشاكل سواء لما نتعامل مع DB or app 
- Default Value for Attribute 
_____
#note
Attribute = Filed = Column => هو البيانات التي تخزن يعني 
Rectangles => Entities sets , Diamonds => Relationship sets , Ellipses => attributes 
خلي بالك بيبقي في attribute بيتحط علي ال relation لما يكون مقدرش احطة في entity معينة زي ايه كدا 
درجة طالب في كورس معين ف مقدرش احطها في entity student ولا في course لنها موجودة في ال 2 فبحطها في ال _Relationship_ الي بينهم 
ممكن يبقي نفس ال 2 entity يبقي ليهم اكثر من علاقة او __Relationship__ ازاي ده 
Employee manage Department , and work in Department 

![[Pasted image 20261010154042.png]]


________
Primary Key => Identifier used to uniquely identity one Particular instance of the Entity 
uniquely identifies value can’t repeated and can’t be null   
	يعني ايه بردو هو الي من خلاله اقدر اوصل ل Entity instance at a time يعني من خلاله يبقي وصلت ل حد معين في ال Entity او Row معين وهو بيبقي Unique علي مستوي كل Entity زي رقم البطاقة بتاعت اي شخص في مصر مثلا يعني لما اقول رقم البطاقة الفلاني هتوصلني لكام شخص ف مصر اكيد شخص واحد بعينه 
	ال Primary key ممكن يبقي one or more Attribute طب attribute واحد زي ايه زي Notional Id 
	وال Value ماينفعش تتغير كل شوية over time ليه طيب ماينفعش لان الحاجة دي مرمية في كل حتة يجدعان مرتبطة بكذا حاجة اخري زي رقم البطاقة كدا 
	هذه هي خصائص ال Primary key بشكل منظم 
	![[Pasted image 20261010194108.png]]
فدايما وانا بدور علي Primary Key في ال Attributes اشوف مين الي ينفع يعني يبقي Primary Key 
لازم يكون محقق الشروط دي فلو لقيت ان الشروط دي موجودة في attribute هيبقي كدا ال Attribute ده مرشح بقوة انه يبقي ال PK بتاعي 
--> طب هل لازم يبقي عندي PK لكل Entity ? __اه لازم لازم__ 
في مرحلة تسبق اختيار ال PK بشوف فيها ال attribute الي لازم يبقي له قيمة ومايبقاش ب null وايضا يكون unique ف ده يسمي _Candidate key_ هو ممكن اختاره يبقي هو ال PK في ال entity وممكن لا 
#EX Email , SSN , ID => those Not null & unique value =_Candidate key_ can potentially be a primary key

_Alternate Key_ => candidate key that is **not** chosen as the primary key. 
هو مرشح لكني ما اخترتهوش يبقي PK 
لو انا بشوف مالقتش ولا واحد _Candidate key_ خالص يبقي كدا هختار اكثر من attribute مع بعض 2 او اكثر عشان يبقوا PK ففي الحالة دي هيبقي اسمهم _Composite Key_ زي اني لقيت مثلا ال Name لوحدو بيكرر وال Birth day بيكرر لكن ال compaination لل 2 مع بعض مش بيكرروا ف اخدهم هما ال 2 يبقوا PK وفي ال Case دي هيبقي Composite Key 
لو معرفتش بقا اعمل ده ف اخترع attribute الي هو ID احطة وخلاص Surrogate or identity key =>  ده بحطة لو معنديش اي حاجة خالص عايز اخليها PK او لو لقيت ان ال Composite Key الي هيتعمل فيه Strings و ال Data بتاعت المزيج ده هتبقي كبيرة جدا ف ك Performance الموضوع هيبقي صعب  ال Surrogate بيبقي attribute زيادة يعني مالهوش علاقة بال business logic بتاع ال Requirement وبيبقي datatype بتاعته ف الاغلب integer لانه ك performance افضل بكتير واحنا هنستخدمة كتير جدا بس __مش بتحط في ال ERD ها مش بتحط في ال ERD في ال Diagram بتاعك__ وانت بت Design مش بتحطة لكن ف الاخر خالص اه بيتحط يعتبر ليه ف الاول مش بيحط لانه بيبوظ حاجة اسمها normalization 
هنلاقي بعد كدا بردو هتكتشف يعني ان ك Performance Wise ان ال Primary key يبقي one attribute افضل بكتير جدا طبعا 
### Foreign Key => An attribute that refers to the primary key in another table , establish a link or relationship between data in two tables. هو بيربط جدول بجدول اخر وبيعرفني يعني ان الجدولين دول مربوطين ببعض

![[Pasted image 20261010200825.png]]
ال Foreign Key هي Value هتكون موجودة في جدول بس بت Reference علي بيانات موجودة في جدول اخر 
Referential integrity Constraint سلامة وصحة البيانات المدخلة 
_____________
_______
## Relationships 
A relationship is a connection between entity Classes 
is an association among several entities 
 هي Association بين Entity أو أكثر، بتعبّر عن ارتباط أو تعامل بينهم في الـ Real World. 
الـ Relationship غالبًا بتكون فعل أو Association يربط بين الـ Entities. 
#EX  Employee Hassan _works on_ the Department => work is Relationship between two entities 

![[Pasted image 20261103115711.png]]

خلي بالك من الفرق ده 
- Entity Type: Student.
- Entity Instance: Hassan.
- Relationship Type: ENROLLS IN.
- Relationship Instance: Hassan enrolls in Database.
الـ Degree بتجاوب على سؤال:

> How many entity types participate in a relationship?
يعني كام Entity Type مشترك في العلاقة؟

Degree of Relationships 
1. Unary , Recursive , EX موظف بيدير الموظفين الاخرين 
فتلاحظ هنا ان الموظف هو في نفس الوقت بيبقي manager ف كدا علاقتة تبقي _Unary_  
Self-Referencing Relationship
يعني Entity بتعمل Relationship مع نفسها.
between two instances of one entity types Ex:(person is married to person) 

![[Pasted image 20250812065252.png]]
#Another_EX 
- Category contains Category.
- User follows User.
نفهم اكثر 
دلوقتي لو عندي Employee و manger دول مثلا بشوف هل هعملهم علي tow entity ولا لا ف دولقتي لقيت ان بيانات ال Employee هي هي بيانات ال manager فمهلهاش لازمة اني اعمل entity اسمها Manger صح وبالشكل ده وممكن ازود flag attribute in table or entity employee عشان اقول هو mange ولا لا فهنا العلاقة هتبقي بين ال employee ونفسه وتسمي Recursive Relationship يعني علاقة بين ال Entity ونفسها طب ليه لان ال Entity instance ممكن تشارك مع كذا Entity instance مع نفس ال Entity 
مثال اخر عندي Facebook ل Account حد وهو عنده Friends وال Friends دول ايه other Facebook Account صح يبقي العلاقة هنا هتبقي بين ال Entity ونفسها ان Facebook Account has Friends وممكن عادي العلاقة تبقي many to many وهي Unary عادي او اي حاجة اخري 

2. Binary  الأكثر استخدامًا 
   => between two instances of two entity types Ex:(employees work in department)
علاقة تربط بين 2 entity مختلفين 
![[Pasted image 20250812065407.png]]

3. Ternary=> among the instances of three entity types Ex:(hospital and penitent and medicine have shared relationship may be time) 
علاقة ثلاثية يعني تربط بين 3 entities مختلفين زي بردو كدا اما اقول _المورد يورد قطعة الغيار للمشروع_ ف المورد عبارة عن entity و قطعة الغيار entity و المشروع entity 

```
SUPPLIER
PRODUCT
PROJECT
```
> أي Supplier قام بتوريد أي Product إلى أي Project؟
> Supplier X supplied Product Y to Project Z.
![[Pasted image 20261104133355.png]]

![[Pasted image 20250812065816.png]]

4.  D. N-ary Relationship  
لو العلاقة بين أكثر من 3 Entity Types، بنسميها: 
```
DOCTOR
PATIENT
MEDICINE
PHARMACY
```
درجة العلاقة هنا 4، أي Quaternary Relationship.

_________

#### Types of Relationships (Cardinality) 
Degree of Relationships 
- one to one (1 : 1 )
- one to many ( 1 : m )
- many to many ( m : n )
يعني ايه كل واحدة من دول وازاي نحدد ده تعالي نشوف 
ال Relationship هي عبارة عن __Action__ هيتعمل مشترك فيه ال Tow Entity دول 
اولا انا بقرأ ال Requirement ثم اطلع ال Entities  الممكنة وبعدين اشوف ال Entity الي بينهم Action عشان اشوف ال Relationship الي بينهم ونوعها ايه 
#EX Entity Employee and Car
ازاي احدد بقا ان ال tow entity دول بينهم علاقة عن طريق ان فيه Action بيحصل في ال System ال Action ده بيشترك فيه Tow entity او اكثر زي ايه مثلا 
زي اني اقولك الموظف _بيركب_ عربية دايما ال Tow Entity هتلاقي بينهم فعل ها هااا 
الطالب بيدرس كورس ,   الانستركتور بيدرس الكورس وهكذا بقا ف هتلاقي اسماء entities مشتركة في Action معين ف من خلال بقا اني الاقي ده يبقي كدا في Relationship هتنشأ بين ال Entities دي 
ال Relationship بتمثل ب __Dimond__ في الرسمة ها وجوا ال Dimond بتكتب اسم ال Action الي بيحصل بين ال Entities 
#EX 
![[Pasted image 20261103072701.png]]
كدا هنا حددت ان في Relationship نتيجة وجود Action مابينهم 
طب دلوقتي عايزين بقا نحدد ال Cardinality بتاعت ال Relationship دي يعني ايه اصلا بقا Cardinality هي عبارة عن by maximum كل Entity من دول هتشارك في العلاقة بكام Entity instance او object 
Cardinality of Relationship => how many instances of one entity will or must be connected to a single instance from the other entities
يعني انا في entity  فبسأل الشخص او الحاجة الواحدة الي في ال entity الي انا فيها دي ممكن ينفذ العلاقة الي بينة وبين ال entity الاخري كام مرة هل مرة ولا اكثر وبسأل من النحيتين خلي بالك 
1. One -To -One => each record in one table is associated with exactly one record in another table  
ان هنا ال Case دي بتقول ان الموظف الواحد بيركب عربية واحدة والعربية by maximum بيركبها موظف واحد 
ف الحالة دي يبقي العلاقة one to one 
زي ما هتقولها هتنفذها علي الرسمة ازاي يعني اهو الموظف بيركب one car يبقي ال entity بتاعت الموظف مش هحط قريب منها اي حاجة ثم بيركب الفعل الي هو ال Dimond ثم One car يبقيي قريب من ال entity car هحط ف ال line بتاعها 1 
فبقول الموظف الواحد by maximum هيركب  one car يبقي ال one عند ال entity الاخري 
طب العكس بقا الجزء التاني من العلاقة العربية الواحدة او العربية drive by one employee يعني كدا هحط ال One عند ال employee يبقي كدا one to one ها زي ماقولنا فوق 

![[Pasted image 20261103101048.png]]

#EX  manger mange department and department have only one manger 
المدير بيدير قسم واحد والقسم الواحد بيديرة واحد فقط  
2. One - To - Many (1:N , 1:M )=> one record in the first table can be associated with many records in the second table, but each record in the second table is associated with only one record in the first table 
#EX القسم يدير عدة مشروعات والمشروع الواحد يديرة قسم واحد فقط 
Ex:(employee work in only one department and each department has many employees)
طب تعالي نشوف نفس المثال بتاع ال car and employee ب case اخري عشان نعرف انها بتفرق علي حسب ال Requirement مش بمزاجي ها 
الموظف بيركب او يسوق one car لكن العربية بيركبها اكثر من موظف وده logic اصلا اكنها هنا هي عربية الشركة 
![[Pasted image 20261103101523.png]]

3. Many-to-Many(N : M) => : Many records in the first table can be associated with Many records in the second table and vice versa 
يعني الواحد من entity يقدر يتعامل مع  اكثر من واحد من entity الاخري وال entity الاخر يقدر يتعامل مع اكثر من واحد من ال entity 
#EX worker work in Many projects and project have many workers 
والعلاقة دي بقا ينجم بتنتج _Bridge Entity_ بتحتوي علي 2 PK لكل entity 
طب مثال العربية والموظف بردو 
الموظف ممكن يركب او يسوق اكثر من عربية العربية ممكن يركبها اكثر من موظف كدا many to many 

![[Pasted image 20261103102011.png]]

الامثلة كلها يعتبر اتعملت بنفس ال Relationship ليه عشان نقول انه دايما علي حسب ال business مش بمزاجي انا 
عشان احدد العلاقة ال Cardinality بتاعتها نوعها ايه لازم اسأل السؤال من النحيتين من كل entity مش من ناحية واحدة 
______________
يبقي عرفنا ان ال Cardinality بيجاوب علي سؤال by maximum كل واحد بيشارك بكام entity instance 
ال **Obligation** بيجاوب علي سؤال by min كل entity هتشارك بكام entity instance في سؤال تاني ماجوبنهوش اصلا ف ال business هل الموظف اصلا لازم يركب عربية اصلا اكيد مش كل الموظفين لازم يركبوا عربية اكيد صح 
الـ Obligation أو Optionality من المصطلحات اللي بتظهر في بعض المناهج وأدوات الـ ERD ,ويقصد بها > Is participation required or optional? يعني هل الم شاركة Mandatory ولا Optional؟
وعشان كده في الـ Binary Relationship:

| Obligation | Meaning                | Minimum |
| ---------- | ---------------------- | ------- |
| Mandatory  | Must participate       | 1       |
| Optional   | May participate or not | 0       |

بالتالي:
```
Mandatory = Total Participation
Optional  = Partial Participation
```
في سياق الـ ER Modeling التقليدي، المصطلحين بيعبّروا عن نفس الفكرة الأساسية. 
لو هقول مثلا الموظف لازم يركب عربية يعني اكنه ماينفعش يتعين غير لما يبقي معاه عربية مثلا 
فهنقول الموظف كدا ال entity لازم دي الخط هنخليه خطين او double line  او طريقة اخري كدا تانية الي هي دي 
![[Pasted image 20261104124707.png]]
طب انا لو عايز اقول ان الموظف مش لازم يركب عربية يبقي بسيبة خط واحد كدا زي ماهو معمول 
طب لازم بردو نجاوب علي السؤال من الناحية الثانية من ال Car بقا فهنقول ايه العربية لازم يركبها موظف 
يبقي كدا بردو هنعمل double line 
![[Pasted image 20261104124954.png]]
وده خلي بالك مالهوش دعوة خالص بال Cardinality ها دي حاجة ودي حاجة اخري خلي بالك 
بمعني ممكن تبقي ال Case كدا الموظف مسموحلة ان يركب اكثر من عربية كدا ايه M بس عادي في نفس الوقت ان الموظف مش لازم يركب عربية عادي جدا ها في علي حسب ال business او ال Requirement مش بمزاجي انا او تفكيري انا ها  وممكن تبقي كدا الموظف لازم يركب عربية وفي نفس الوقت by maximum بيركب عربية واحدة عادي بردو 
![[Pasted image 20261104125253.png]]

مهم اننا في ال ERD نحدد ال Obligation في حالة ال _one to one and one to many only_ في حالة ال many to many مش لازم وهنعرف ليه بعدين اننا مش محتاجنها ومش بنعملها ها 
تعالي نشوف شوية Cases كدا يلا بينا 
انا دلوقتي معايا System بتاع مستشفي وفي 3 entity الي هما Drug and Nurse and patient 
المطلوب دلوقتي اني عايز اعمل علاقات عشان اطلع بمعلومة ال Patient المعين اخذ اني Drug بواسطة انهي Nurse يعني عايز اعرف مين الممرضة الي ادت الدواء الفلاني للمريض الفلاني 
عشان اطلع بالمعلومة دي ممكن اعمل علاقات شكلها عامل ازاي ؟ 
انا وصلت لل Design ده الان 
![[Pasted image 20261104130440.png]]
هنفترض اني معايا nurse x y z و drug 1 2 3 و Patient A B C تمام ف اولا لقينا هذا 
![[Pasted image 20261104130644.png]]        ![[Pasted image 20261104130726.png]]
وال Nurse X من حقها تدي العلاج رقم 1 
دلوقتي عندي ان ال Patient A and B انهم بياخدوا العلاج رقم 1 صح وال Nurse X بتعالح A and B وال Nurse X بتدي العلاج رقم 1 السؤال هل من المعلومات الي في ال Tables الي عندي دي اقدر اعرف مين ادي علاج لمين الاجابة لا لحد الان اه اطلع بالمعلومة ولكن لو زودت وقولت ان ال Nurse y هي كمان بتدي العلاج رقم 1 يبقي مين بقا ها يبقي كدا ال Nurse X and Y بيدوا علاج رقم 1 وهما ال 2 بيعالجوا ال Patient A صح كدا 
فهب ال patient اخذ العلاج رقم 1 ومات لقدر الله طب مين بقي الي ادهوله الله اعلم انا عارف انه بياخذ علاج رقم 1 اروح ادور مين من الممرضات بيديه الاقي X and Y في 2 طب اروح اشوف مين مسئول عن المريض A الاقي ال 2 بردو اذا ماقدرتش اطلع بالمعلومة Based علي اللي عملتة من علاقات اذا ال Design ده اكيد غلط وفي حاجة غلط 
في العادي مافيش حاجة اسمها تصميم غلط في Design صح واخر اصح وامتي اقول ان ال Design غلط لما يكون مش بيوصلني للحل طب لو بيوصلني للحل بعد حتي مليون خطوة يبقي اسمه Design صح فهنا اقدر اقول علي ال Design غلط عشان موصلنيش للحل المطلوب طب ليه اصلا ماوصلتش للحل المطلوب لاني ترجمت الكلام من الاول غلط احنا في الاول قولنا ما معني Relationship انها Action بيحصل بين Entities مش tow entity بس ها طيب لما انا اتكلم قولت ايه انا عايز اعرف ال Patient اخذ الدواء من انهي Nurse صح معني كدا ان ال Action هنا هو Take وموجود بين كام Entity ال 3 اصلا ف الجملة اصلا من الاول فيها Action واحد الي هو Take العلاج يبقي مدام مافيش غير Action واحد يبقي مافيش غير Relationship واحدة مشترك فيها ال 3 entity مع بعض هو ممكن يبقي في اكثر من tow entity مشتركين في نفس العلاقة اه حتي لو مليون ي اخي مافيش مشكلة خالص عشان احدد لازم ابقي عارف في ال Case عندي كام Action وكل action يمثل ب one relationship 
![[Pasted image 20261104132536.png]]

#### Participation => defines whether all entities in a particular entity set are required to participate in a relationship set
الي هو يعني هل كل ال entity هيشاركوا في العلاقة ولا لا 
1. Total =>Every entity in the entity set must participate in the relationship #EX All employee must be work for a department 
2. Partial => Not every entity in the entity set is required to participate in the relationship #EX Only some employee manage department 
![[Pasted image 20250812072406.png]]
كده الاحظ حاجة ان Weak entity لازم تكون _Total_ 
_____
في concept اخر دلوقتي 
# Maximum Cardinality vs Minimum Cardinality

هنا بقى هندخل على مفهوم هيخلّص لك معظم اللخبطة في الـ Relationships.
بدل ما نفكر في:

```
1:1
1:M
M:N
```
فقط، نقدر نستخدم طريقة أكثر دقة اسمها:
# Min-Max Cardinality
كل طرف في العلاقة بنحدد له:

```
(Minimum, Maximum)
```
يعني:

- Minimum: أقل عدد من العلاقات اللي لازم أو ممكن يشارك فيها الـ Instance.
- Maximum: أكبر عدد من العلاقات اللي ممكن يشارك فيها الـ Instance.

مثال:
```
EMPLOYEE ───── WORKS FOR ───── DEPARTMENT
```
افترض إن:

1. كل Employee لازم يعمل في Department واحدة بالضبط.
2. كل Department ممكن يكون فيها من صفر إلى عدد غير محدود من Employees.
إذن:
![[Pasted image 20261104134238.png]]

لاحظ إننا بنكتب الـ Min-Max بجانب الـ Entity اللي بنوصف مشاركتها.
يعني:

| Entity     | Min-Max | Meaning                               |
| ---------- | ------- | ------------------------------------- |
| Employee   | (1,1)   | Must belong to exactly one Department |
| Department | (0,N)   | May have zero or many Employees       |

وده يساوي:
- Employee: Total Participation.
- Department: Partial Participation.
- Cardinality Ratio: 1:M.
________
#  Relationship Attributes
دلوقتي في نفس المثال عايزين نعرف عدد الساعات الي ساق او drive فيهم ال Employee ال Car دي 
فده Attribute ف السؤال هنا هل ال Attribute ده ينفع يتحط في ال Entity بتاعت Employee اكيد لا 
ما احنا بنسأل نفسنا هل هو من ضمن صفات ال Employee اصلا اكيد لا يبقي ماينفعش يتحط 
طب هل ينفع يتحط في ال Car اكيد لا بردو لانه مش ضمن صفات ال Car هنا مافهاش علي حسب ها بنفكر logic طب نسأل نفسنا انت امتي اتكلمت عن هذا ال Attribute لما اتكلمت عن ال Action الي هيحصل بينهم او ال Relationship صح اذا ال Attribute ده هيتحط بين ال Relationship الي بين ال 2 اه زي ما سمعت كدا ينجم 
ما اقدرش اني ازود Entity بمجرد انها فيها Field واحد ها ومش بتمثل اي business logic اصلا في ال System 
وال Attribute علي ال Relationship ممكن يحصل عادي في ال one to one and one to many and many to many مافيش حاجة تمنعني اني اعمل ده مافيش اي مشكلة له كمان ممكن تبقي Attribute علي ال Relationship في Ternary كمان عادي 
ممكن عادي يبقي في اكثر من Relationship بين tow entity عادي بمعني 

![[Pasted image 20261104141510.png]]
نفس ال tow entity وبينهم Relationship mange and work 
ف معلومة مهمة جدا العلاقة الي بتبقي بين __اكثر من tow entity مش بنحط فيها ولا Cardinality ولا Obligation__ لسبيبين لان اولا مش هتبقي مهمة وايضا هتحطها فين وهتفهم ايه اصلا  
بناءا علي العلاقة الي كنا عاملينها الي بين ال Nurse and patient and drug هسجل ال data بالشكل ده 
![[Pasted image 20261104162009.png]]
ان ال Nurse X ادت ال Patient A ال Drug 1 وهكذا بقا ف المعلومة هتتسجل ف table بالشكل ده 

افرض بقا دلوقتي اني كان عندي Employee تمام وال Employee ده ممكن يبقي manger او Accountant بس هنا بقا لما يبقي حاجة منهم هيبقي ايه ليه Attributes زيادة هتتضافله ففي الحالة دي العلاقة هنا هتبقي اسمها _Is a_ شبة ال Inheritance بالظبط كدا وهتمثل هكذا في ال ERD 
![[Pasted image 20261104164250.png]]

ودائما علاقة ال Is a هي علاقة one to one ها واحنا مش بنكتبها ليه عشان هي حاجة ثابتة ها ودائما من ال child مثلا ال accountant اكيد must be employee و الناحية الاخري هيبقي Optional من ناحية ال Employee الي هنا هو parent 
ايه طيب امثلة اخري زي ان ال BMW is a Car ك Logic طبعا 
يبقي ال inheritance دي عندي صفات ل entity وفي entity اخر بياخد الصفات دي وزيادة عليهم بعض الصفات الاخري وال Actions 

#Another_EX 
```
STUDENT ───── ENROLLS IN ───── COURSE
```
الطالب بيسجل في كورس طيب هل عندنا بيانات خاصة بعملية التسجيل نفسها؟  طبعًا:

```
EnrollmentDate
Grade
Semester
Status
```
هل الـ `Grade` خاص بالطالب فقط؟ لا   لأن الطالب ممكن يحصل على درجات مختلفة في Courses مختلفة.
وهل الـ `Grade` خاص بالـ Course فقط؟ لا لأن كل Student له Grade مختلفة.  إذن الـ Attributes دي بتوصف الـ Relationship نفسها.
```
Student → Name, Age, Email

Course → CourseName, Credits

Enrollment → Grade, EnrollmentDate
```

الـ Grade لا تصف Student بمفرده ولا Course بمفرده، وإنما تصف علاقة تسجيل Student في Course.
وده من أهم الأسباب اللي بتخلينا نستخدم Associative Entity في تحويل العلاقات إلى Relational Tables.
- Associative Entity
- Junction Table
- Bridge Table
- Intersection Table
كل دول نفس الاسم او نفس الحاجة يعني 


![[Pasted image 20261104134440.png]]
## Strong Entity
هي Entity عندها Primary Key خاص بها يقدر يحدد كل Instance.
## Weak Entity
هي Entity لا تستطيع تحديد كل Instance بشكل مستقل باستخدام مفتاحها الجزئي فقط، وتعتمد على Owner Entity في تعريفها.
عشان تعمل ERD مظبوط اولا امشي علي كل الكلام بتاع ال Requirement عشان تطلع اولا ال Entities بس بعدين امشي علي الكلام مرة اخري عشان تطلع ال Attribute بتاعت كل Entity وفي النهاية امشي عليها مرة ثالثة عشان تطلع بقا ال Relationships الي بين ال Entities دي وافتكر دايما انك بتقدر ت detect ال Relationship لما تلاقي اسمها entities بينهم Actions 
اخر حاجة الحاجة الي بنعلمها ال System ماينفعش تظهر ك Entity في ال System يعني ايه مثلا بتعمل system ل Bank or Hospital يبقي ماينفعش وانا بعمل ال ERD او ال DB اني احط Entity ليهم او Table اوكي ينجم 🌚👌
_________________
[[DB3]]
