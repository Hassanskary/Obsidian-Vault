Full web => مشكلتة انه بيبقي مربوط بال web only 
لان بيبقي الباك والفرونت ف اركتيكشر واحد او بروجيكت واحد 
- web API => ده بكتب بس الباك فيه واربطه بقا باي حاجة زي مثلا 
desktop or mobile or web وهو باك ايند واحد فقط 

_______
##### Static Page => html & CSS only 
###### Dynamic page => html & CSS & JS => انه بيحصل  Interactive 
كدا وان ال client لو عمل اي action بيحصل تغيرات في الصفحة في لحظتها 

##### MVC (Model & View & Controller) => cross -platform => يعني ينزل علي اي OS

- Model => 
اني ب mapping اي table في ال db الي class 
- Controller => core for MVC & Bridge for view & Model 
بي get request from view and handle this request and call method in model related this request and data base set data to controller and controller set data to view and this is response 
- view => html & CSS & JS 
  الي بتعمله انها تدوس علي action وتحصل او تبعت data لل controller وال view ده بقا هو الي بيظهر لل end user 
هو انا مش بتعامل مع urls عاديه انا بتعامل مع routing mapping الي هو زي ان بيظهر بس اسم ال controller & action or method 
في ال view بقدر اكتب ب c# عادي داخل الكود وده اسمه ال razor engin 
Dependinces=> دي ليها علاقة بال packages or DLL 

Properities (launch setting) => 
appsetting.json => اهم حاجة بتتكتب فيه ده هي ال connection string 
دي بقا اصلا ال بت connect مع ال db بتاعتك او ال DBMS 
Program.cs => ده بقا الي ب build فيه ال app & run app 

 الـ **MVC** هو **Design Pattern** بيقسم التطبيق لثلاثة طبقات: 
 - **Model:** مسؤولة عن التعامل مع البيانات (Database, Business logic).
    
- **View:** مسؤولة عن عرض البيانات للمستخدم (UI).
    
- **Controller:** مسؤولة عن استقبال الـ Requests من المستخدم، وتنفيذ الـ Logic المناسب، وبعدها تبعت البيانات للـ View.

**Q2: Why do we use MVC?**
- بنستخدمه عشان يفصل بين الـ UI والـ Logic ويخلي الكود منظم، سهل الصيانة (Maintainability)، وإعادة الاستخدام (Reusability).
    
- **English:** We use MVC to separate concerns, making the code more maintainable, reusable, and easier to test.






__________
**Q4: What is an API?**

هي طريقة بت communicate بين different system عن طريق ال endpoints 
- **عربي:** الـ API (Application Programming Interface) هو وسيلة للتواصل بين أنظمة مختلفة أو أجزاء مختلفة من التطبيق عن طريق مجموعة من الـ Endpoints.
    
- **English:** An API is a way for different systems or components to communicate using defined endpoints.


**Q5: What is RESTful API?**
هو Design style بستخدم فيه http methods الي هما get delete post put لتنفيذ ال crud operations علي علي resources 
- **عربي:** الـ **RESTful API** هو أسلوب لتصميم الـ API بيعتمد على بروتوكول **HTTP** ويستخدم الـ Methods (GET, POST, PUT, DELETE) عشان ينفذ عمليات CRUD على الموارد (Resources).
- - A **RESTful API** is an API design style that uses **HTTP methods** (GET, POST, PUT, DELETE) to perform CRUD operations on resources.

#### Request Verb Or Http verb ده اساسي في ال api 

- - **GET:** Retrieve data.
        
    - **POST:** Create new data.
        
    - **PUT:** Update existing data.
        
    - **DELETE:** Remove data.

Response => Status code حالة الرد 
في ال 500 يبقي فيه مشكلة في ال server اصلا يعني مش لاقي ال server الي انت طالبة اصلا 

Request Body with => put& delete & post 
get method => not contain body 
نوع ال verb بيبقي متخزن في ال header 

**Q: What is the difference between Authentication and Authorization?**
- **عربي:**
    
    - **Authentication (المصادقة):** معناها التأكد من هوية المستخدم. "إنت مين؟"  
        مثال: بتكتب **Username & Password** عشان السيستم يتأكد إنك فعلاً الشخص ده.
        
    - **Authorization (التفويض/التصريح):** معناها تحديد إيه الحاجات اللي مسموح للمستخدم يعملها بعد ما يتأكدنا من هويته. "مسموحلك تعمل إيه؟"  
        مثال: مستخدم Admin يقدر يضيف أو يمسح بيانات، لكن مستخدم عادي لأ.
        

### Connection String in API or MVC

- **عربي:**  
    الـ **Connection String** هي النص اللي بيحتوي على تفاصيل الاتصال بقاعدة البيانات (Database name, Server, User, Password).  
    بتتكتب غالبًا في ملف **`appsettings.json`** في ASP.NET Core.
    
- **English:**  
    A **Connection String** is a string containing information to connect to a database (server, database name, username, password).  
    It is usually stored in **`appsettings.json`** in ASP.NET Core.
    
- "It’s the way the application knows how to connect to the database."

- **عربي:**  
    الـ **DbContext** هو الكلاس اللي بيمثل **الجسر بين الكود وقاعدة البيانات** باستخدام Entity Framework.  
    فيه DbSet لكل جدول، ومن خلاله بعمل CRUD operations.
    
- **English:**  
    The **DbContext** is the bridge between your C# code and the database using Entity Framework.  
    `It contains **DbSet<T>** for each table and allows CRUD operations.`
    
-  "DbContext is the gateway to the database." 
### الفرق بين API و MVC

- **عربي:**
    
- **MVC:** بيركز على التطبيقات اللي فيها UI (Views). بيعرض صفحات HTML للمستخدم.
    
- **API:** بيركز على إنه يوفر **Data** بس (JSON أو XML) عشان تستهلكها أي تطبيقات (مثل React, Angular, Mobile apps).
    
- **English:**
    
- **MVC:** Used for web apps with views (HTML pages).
    
- **API:** Provides only data (usually JSON) to be consumed by any client (web, mobile, etc).
    
- "MVC = Pages, API = Data."

### 4️⃣ ما هو JWT ودوره؟

- **عربي:**  
    **JWT (JSON Web Token):** طريقة لتأمين الـ API.  
    بعد ما المستخدم يعمل Login ناجح، السيرفر بيرجعله **Token** (عبارة عن string مشفر فيه UserId و Roles).  
    الـ Client بيبعت الـ Token في كل Request عشان يثبت هويته.
    
- **English:**  
    **JWT** is a secure way to transmit user identity.  
    After login, the server issues a token that contains claims (like userId, role).  
    The client sends this token in the **Authorization header** with each request.
    
-  "JWT = Secure ticket to prove who you are."

### التعامل في Controller for API

- **عربي:**  
    في الـ API، الـ Controller بيرجع **Data** (مش Views).  
    الـ Return بيكون غالبًا `IActionResult` أو `ActionResult<T>` عشان تقدر ترجع أنواع مختلفة زي:
    
- **Ok(object)** → 200 Success + Data.
    
- **NotFound()** → 404.
    
- **BadRequest()** → 400.
    
- **Unauthorized()** → 401.
    
- **NoContent()** → 204.
    
- **English:**  
    In API, controllers return **data** (not views).  
    Common return types:
    
- **Ok(object)** → 200 Success.
    
- **NotFound()** → 404.
    
- **BadRequest()** → 400.
    
- **Unauthorized()** → 401.
    
- **NoContent()** → 204.
    
- "API Controllers return data with HTTP status codes."

### ما هو DTO in API؟

- **عربي:**  
    **DTO (Data Transfer Object):** كلاس بسيط بنستخدمه لنقل البيانات بين الـ Client و Server.  
    بيفصل بين **Model (اللي مرتبط بالـ DB)** و **البيانات اللي بترجع أو بتستقبلها من الـ API**.
    
- **English:**  
    A **DTO** is a simple object used to transfer data between client and server.  
    It separates **database models** from what the API sends/receives.
    
- "DTO = Clean object for data transfer

###  Program.cs in ASP.NET Core

- **عربي:**  
    ملف **Program.cs** هو نقطة البداية للتطبيق.  
    بيحتوي على:
    
- إعداد الـ Services (DI, DbContext, Identity, JWT).
    
- إعداد الـ Middleware (Authentication, Authorization, Exception handling).
    
- تشغيل الـ App.
    
- **English:**  
    **Program.cs** is the entry point of an ASP.NET Core app.  
    It configures:
    
- Services (DbContext, Identity, JWT, etc).
    
- Middleware pipeline (Auth, Exception handling, Routing).
    
- Starts the app.
    
-  "Program.cs = Startup and configuration of the app."

## 🟢 1- **Session**

- **بالعربي العامي:**  
    الـ **Session** يعني السيرفر بيفتحلك "شنطة صغيرة" على السيرفر نفسه ويحط فيها بياناتك (زي الـ UserId أو الاسم).  
    كل مرة إنت بتبعت Request، السيرفر يعرفك من خلال ID (SessionId) اللي بيتخزن عندك كـ Cookie صغيرة.  
    بس البيانات نفسها متخزنة في **السيرفر**.
    
-  **يعني:** Session = Data stored on the **Server**.

## **Cookies**

- **بالعربي العامي:**  
    الـ **Cookie** دي زي ورقة صغيرة السيرفر بيديهالك، وإنت (المتصفح) بتخزنها عندك.  
    كل مرة بتدخل على نفس الموقع، بتدي الورقة دي تاني عشان السيرفر يعرفك.  
    الفرق عن Session إن البيانات نفسها بتتخزن عندك في المتصفح (Client side).
    
-  **يعني:** Cookie = Data stored on the **Client (Browser)**.

## **Token (زي JWT)**

- **بالعربي العامي:**  
    الـ **Token** (زي JWT) ده زي "كارت مرور مشفر" السيرفر بيديهالك بعد ما تسجل دخول.  
    الكارت فيه معلومات عنك (UserId, Role) بس مش متخزن في السيرفر، متخزن عندك إنت.  
    كل ما تبعت Request، بتبعت الكارت ده في الـ Header، والسيرفر يفك تشفيره ويتأكد إنك فعلاً الشخص ده.
    
-  **يعني:** Token = Encrypted ticket carried by the **Client**, verified by the **Server**


## 🟢 أولاً: الـ **Session**

- لما تعمل **Login**، السيرفر بيعمللك "شنطة صغيرة" عنده هو (على الرام أو ستور معين).
    
- ويحط فيها بيانات تخصك: زي `UserId = 5`, `Name = Hassan`.
    
- بعدين السيرفر يديك ورقة صغيرة (ID) اسمها **SessionId**.
    
- الورقة دي بتتخزن عندك في المتصفح كـ **Cookie** أو hidden field.
    
- كل مرة تبعت Request، بتدي السيرفر الـ SessionId ده.
    
- السيرفر يروح يفتح الشنطة بتاعتك (Session) ويلاقي بياناتك.
    

🔑 **المفتاح هنا:** البيانات **مش عندك**، البيانات عند السيرفر.  
إنت معاك بس رقم "المفتاح" اللي يوصّل للبيانات.


## 🟠 ثانياً: الـ **Cookies**

- السيرفر بيقولك: "خد البيانات عندك إنت".
    
- يديك Cookie فيها مثلاً `UserId=5; Name=Hassan`.
    
- المتصفح يخزنها عندك (على جهازك).
    
- كل مرة تبعت Request، المتصفح تلقائيًا يبعتهالك للسيرفر.
    
- السيرفر يقرأها مباشرة ويعرفك.
    

🔑 **المفتاح هنا:** البيانات **كلها عندك** (Client Side).  
مفيش سيرفر بيحتفظ بحاجة، السيرفر بس بيقرأ من اللي جاي معاك.

**Session:**

- البيانات عند السيرفر.
    
- اللي عندك مجرد مفتاح (SessionId).
    
- آمن أكتر لكن بيستهلك **RAM** على السيرفر لو عدد المستخدمين كبير.

- **Cookies:**
    
    - البيانات نفسها عندك (في المتصفح).
        
    - بتتبعت مع كل Request تلقائيًا.
        
    - أقل أمان (ممكن تتغير أو تتسرق). بس خفيفة على السيرفر.


## الأول: **GET**

- لما تبعت فورم بـ **GET** معناها إن البيانات هتتبعت في **اللينك (URL)**.
    
- يعني لو عندك فورم بحث وكتبت فيه "Hassan"، اللينك هيبقى:
    
    `https://example.com/search?name=Hassan`

- الخصائص:
    
    - بتبان في العنوان (URL).
        
    - ينفع تتعمل Bookmark (تفتحها تاني بسهولة).
        
    - آمنة أقل (عشان أي حد يشوف الرابط هيشوف البيانات).
        
    - بتتخزن في الـ Cache والـ History.
        
    - مناسبة للـ **Search forms** أو لما مش فارق الأمان.


## الثاني: **POST** (مش SET 😉)

يمكن قصدك بـ "set" هو **POST**، لأن في الفورم عندنا `method="get"` أو `method="post"`.

- **POST** معناها إن البيانات بتتبعت في **Body** بتاع الـ Request مش في اللينك.
    
- يعني لو عملت Login وكتبت User/Password، البيانات بتتبعت في الخلفية للسيرفر.
    
- الخصائص:
    
    - مش بتبان في الـ URL.
        
    - آمنة أكتر (لكن لسه محتاجة HTTPS للتأمين الحقيقي).
        
    - مش بتتخزن في الـ Cache أو History.
        
    - مناسبة للـ **Login, Registration, Insert/Update/Delete** أي عمليات بتغير في الداتا.


- **POST** is used to send data securely in the request body.
- **GET** is used to retrieve data (parameters appear in URL).
- **Bookmark:** A saved URL in the browser that allows you to revisit the exact same page later.
- نفس الفكرة في المتصفح: بتحفظ صفحة أو لينك معين عشان تفتحه بسهولة بعدين.

**URL (Query String / Route Params)**
`GET /api/products?category=phones` 

**Request Body**

- هنا البيانات بتتبعت جوه الـ Body، مش في اللينك.
    
- زي لما تبعت JSON في POST:
    
    `{   "username": "hassan",   "password": "1234" }`

**Headers**

- أحيانًا بنبعت بيانات في **الـ Headers** بدل ما نحطها في Body أو URL.
- `Authorization: Bearer <your_token_here>`
- **Header** = وصف للرسالة (Meta-data) → زي نوع الداتا أو التوكن.  

