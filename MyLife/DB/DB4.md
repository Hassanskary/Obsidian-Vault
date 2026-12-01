## ال SQL 
احنا اتفقنا عشان نتعامل مع ال DBMS عندي طريقتين وهما ممكن اتواصل معاه عن طريق APP مثلا C# واعمل كل ال CRUD operation وقتها عادي 
ف هنسيب ده دلوقتي 
هنخش علي الطريقة الاخري وهي ان ال DBMS بيوفرلنا Software او Interface بيخلينا اننا نقدر نتواصل مع ال DBMS عشان نقدر نعمل ال CRUD operation زي ما احنا عايزين وال Interface الي بيوفره ال DBMS بتاعنا اسمه Management Studio 
ف احنا هنعمل Install for DBMS SQL server and interface Management Studio 
ف احنا هنشتغل علي SQL server 2019 
تعالي بقا نفتح ال Management Studio 
اولا كدا وانت بتفتح هيقولك اختار ال Server الي هتشتغل عليه وممكن ت Connect عادي علي Remote instance or server مش لازم يكون علي جهازك يعني وفي بردو بيقول تحب ت Athuentication ازاي في بقا الخيارات دي 
![[Pasted image 20261201175033.png]]

وانت بت install ال DBMS هيديك اختيار انك ممكن تضيف ال Current User ولو اختارت SQL وقتها تقدر انت ت Create Users بقا وتضهم User name and pass وتقدر تشتغل بيهم 
اول مايفتح كدا و Connect هلاقي بقا في الجنب كدا object Explorer وده فيه مجموعة من ال Section ف احنا مش هنتعرض لكل ال Section اهم واحد هو ال DB ده هيبقي فيه كل ال Databases بتاعت ال انت عملتلها Creation 
ولو بقا عايز Create new DB عندي طريقتين 
ياما استخدم ال Wizard بمجموعة من ال UI وال tools الي بتوفرلي طريقة سهلة اني اعمل اي حاجة واشتغل بيها علي الDBMS وهو الي بيقدمهالي عشان يسهل عليه التعامل ياما هتعامل مع ال DBMS باللغة خاصة بيه وهي ال SQL وهي لغة Standard عشان اتواصل بيها مع اي DBMS وطبيعي بنشذ عن هذا ال Standard من DBMS لاخر 
# SQL
> ** (Structured Query Language) is a standard language used to store, manage, and retrieve data from relational databases.

Transaction SQL => DDL, DML , DQL , DCL , TCL 
1. DDL => create , view , fun , drop , alter , select 
2. DML=> insert , delete , update ,merge 
3. DQL => Display data , select +aggregation fun , union , grouping , join , sub Query
4. DCL => Security & Performance  , grant , deny , revoke
5. TCL =>begin transaction , trigger & procedure , commit , rollback 


ال SQL بقا تنفسم الي ثلاث انواع اساسية في الاستخدام غير ال 5 الي فوق 
- DDL  (Data Definition Language )
الجزء ده في اللغة هو الي هيمكني اني Create DB and Tables واعمل Relationship بينهم واحط مجموعة من ال Constrain وهكذا بقا 
- DML (Data Manipulation Language )
وده الي بعمل فيه ال CRUD Operation الي هما insert & delete & update & retrieve 
- DCL (Data Control Language )
ده الجزء الي ب Create فيه User واحدد ال Permeation بتاعت ال User وكل واحد ليه Access عليه وكدا 
واحنا معظم شغلنا هيبقي علي اول 2 اصلا 
في حاجات واحنا شعالين هنشوفها بطريقتين ازاي تتعمل Wizard & ازاي اكتبها ك Query by SQL وفي حاجات هنعملها ك Query ومش هنشوفها ك Wizard وهكذا بقا 
_____
ازاي بقا نكتب Query by SQL 
في من فوق كدا هتلاقي حاجة اسمها New Query دي هتفتحلك صفحة هتكتب فيها كود ال SQL 
وبعد كدا بقا هيحصلة Execution 
### اولا ازاي Create DB 
علي الاقل بكبت ال Command الاتي 
`create database Test1`
وهلاقي من تحت جايبلي كدا 
![[Pasted image 20261201182914.png]]
وهلاقي ال Db هنا بقت موجودة في ال Wizard في File ال database 
![[Pasted image 20261201183007.png]]
طب ال Path بتاع ال DB دي فين كل DBMS بيبقي ليه Default Path 
فلو عايز اعرف الPath بتاعت ال DBMS دي هعمل ايه هجيب ال Properties بتاعتها هنخش علي Section files هلاقي بقا ال Path بتاعتي واقدر اغيره عادي بس انت هتلاقي اصلا في two files ليه في واحد اخر اخره log ده عبارة عن ايه ف احنا اتفقنا ان Db دي عبارة في الاخر عن file in hard disk هيتحط فيه كل ال data وال tables بتاعتك ك Structure اول file الي اخره mdf ده هيبقي فيه ال Structure and data اما الي فيه log واخره idf ده بيحتفظ بيه ال DBMS علي جميع ال Transaction الي حصلت في ال DBMS بتاعتك يعني عملت Create table هيتعمل في file الاولاني ال Structure فعلا وال data هتتخزن لكن في الاخر هيبقي مكتوب معلومة ان ال User الفلاني عمل Create table في الوقت الفلاني وهكذا بقا 
وكمان اتعملي by default ال Size بتاع ال DB 
![[Pasted image 20261201201016.png]]
ف ابتدائيا اتعملي المساحة 8 MB ف كل ما المساحة تخلص بيزودلي عليهم 64 دي الي ف column ال Auto growth وانا كمان محدد ال Max size بتاعي انه Unlimited وممكن كمان اغيره لرقم انا احدده فده الي بيتعملي بشكل Automatic طب ازاي احذف ال DB خالص 
اعمل ده ب Query دي 
`drop database Test1`
او من خلال ال Wizard و Right click واعملها Delete عادي 
في فرق بين 3 Query لازم تكون عارفهم مهم 
- **DROP**: يحذف الجدول بالكامل.
deletes the whole table structure.
-  **TRUNCATE**: يفرغ البيانات لكن يحتفظ بالهيكل.
removes all rows, keeps structure.
-  **DELETE**: يحذف بيانات بناءً على شرط، والهيكل يظل موجود.
removes specific rows with condition 
وانا ب Execute لو كاتب اكثر من Query ودوست Execute ع طول هيحاول ينفذ كل ال query الي كاتبها طب لو عايز انفذ Query معينة بس او 2 بعلم عليهم بماوس اكني ب Select وادوس بقا Execute تمام 
ده بقا لو عايز احدد الخصائص بتاعت ال mdf file بايدي ك Query 
ازاي بقا بعمل ده 
