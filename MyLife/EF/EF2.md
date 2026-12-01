## Relationships in object models

A relationship defines how two entities relate to each other. For example, when modeling posts in a blog, each post is related to the blog it is published on, and the blog is related to all the posts published on that blog.

In an object-oriented language like C#, the blog and post are typically represented by two classes: `Blog` and `Post`. For example:
**لعلاقات في نماذج الكائنات (Relationships in object models)**  
العلاقة تُعرّف كيفية ارتباط كائنين (entities) ببعضهما البعض. على سبيل المثال، عند تصميم نموذج للمدونات (blog)، كل منشور (post) مرتبط بالمدونة التي نُشر فيها، والمدونة مرتبطة بكل المنشورات المنشورة فيها.

في لغة برمجة كائنية مثل **C#**، غالبًا ما يتم تمثيل المدونة والمنشور بواسطة صنفين (classes) منفصلين: `Blog` و `Post`. 
#EX 
C#

```
public class Blog
{
    public string Name { get; set; }
    public virtual Uri SiteUri { get; set; }
}
```

C#

```
public class Post
{
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime PublishedOn { get; set; }
    public bool Archived { get; set; }
}
```

In the classes above, there is nothing to indicate that `Blog` and `Post` are related. This can be added to the object model by adding a reference from `Post` to the `Blog` on which it is published:
في الصنفين أعلاه، لا يوجد أي مؤشر يوضح أن `Blog` و `Post` مرتبطين ببعضهما. يمكن إضافة هذا الارتباط في نموذج الكائنات عن طريق إضافة مرجع (reference) من `Post` إلى `Blog` الذي نُشر فيه المنشور:

C#

```
public class Post
{
    public string Title { get; set; }
    public string Content { get; set; }
    public DateOnly PublishedOn { get; set; }
    public bool Archived { get; set; }

    public Blog Blog { get; set; } // هذا المرجع يوضح العلاقة
}
```

Likewise, the opposite direction of the same relationship can be represented as a collection of `Post` objects on each `Blog`:

C#

```
public class Blog
{
    public string Name { get; set; }
    public virtual Uri SiteUri { get; set; }

    public ICollection<Post> Posts { get; }
}
```

This connection from `Blog` to `Post` and, inversely, from `Post` back to `Blog` is known as a "relationship" in EF Core.

A **single** relationship can typically be traversed in either direction. In this example, that is from `Blog` to `Post` via the `Blog.Posts` property, and from `Post` back to `Blog` via the `Post.Blog` property. This is **one** relationship, not two.

عادةً يمكن التنقل خلال العلاقة الواحدة في أي اتجاه. في هذا المثال، يمكن الانتقال من `Blog` إلى `Post` عبر الخاصية `Blog.Posts`، ومن `Post` إلى `Blog` عبر الخاصية `Post.Blog`. هذه علاقة واحدة فقط، وليست علاقتين منفصلتين.
 Tip
In EF Core, the `Blog.Posts` and `Post.Blog` properties are called ****"navigations"***.

`public class Blog`  
`{`  
`public int Id { get; set; } // Primary Key`  
`public string Name { get; set; }`  
`public virtual Uri SiteUri { get; set; }`  
  
`public ICollection<Post> Posts { get; } // Navigation property`  
`}`  


`public class Post`  
`{`  
`public int Id { get; set; } // Primary Key`  
`public string Title { get; set; }`  
`public string Content { get; set; }`  
`public DateTime PublishedOn { get; set; }`  
`public bool Archived { get; set; }`  
  
`public int BlogId { get; set; } // Foreign Key`  
`public Blog Blog { get; set; } // Navigation property`  
`}`

**نصيحة (Tip)**  
لا يلزم أن تكون خصائص **Primary** و**Foreign Key** مرئية علنًا (Public) داخل الكيان، لكن حتى لو كانت مخفية، فإنها موجودة ضمن نموذج EF Core.

يمكن ربط خاصية المفتاح الأساسي لـ `Blog` (**Blog.Id**) وخاصية المفتاح الأجنبي لـ `Post` (**Post.BlogId**) بالمراجع ("Navigations") بين الكيانات (`Blog.Posts` و`Post.Blog`).

- يقوم EF Core بهذا تلقائيًا عند إنشاء علاقة بسيطة مثل هذه،
- ويمكن تحديده صراحة عند تعديل الدالة `OnModelCreating` في **DbContext**: 
![[Pasted image 20260305083816.png]]
الآن، كل هذه الخصائص تعمل بتناسق لتُمثل علاقة واحدة صحيحة بين `Blog` و`Post`.


___________
## Code First 
ال EF هنا بقا انت هتكتب الكود بتاعك ب Classes وال EF هت Generate ليك ال Classes دي او بت map ليك ال Classes دي انها تبقي Tables في ال SQL 
ايه هي بقا ال Migrations 
الـ Migration هي:

> **نسخة من التغييرات التي حدثت في Data Model وتحويلها إلى أوامر SQL لتعديل Database Schema**

بمعنى أبسط: Migration = Script يغير شكل قاعدة البيانات.
# المشكلة التي تحلها Migrations
بدون Migrations كان يحدث التالي:
1. تغير Model
2. تضطر لحذف Database
3. إنشاءها من جديد
لكن هذا يعني: ❌ فقدان البيانات

# Migrations تسمح لك بـ
- تعديل Database
- بدون حذف البيانات


في المشاريع الحقيقية (Real-world projects)، **نماذج البيانات (Data Models)** تتغير باستمرار مع تطور النظام.  
قد يتم:
- إضافة **Entities** جديدة
- إضافة أو حذف **Properties**
- تعديل هيكل قاعدة البيانات (**Database Schema**)

ولذلك يجب تحديث **Schema الخاص بالـ Database** ليبقى متوافقًا مع **Data Model الخاص بالتطبيق**.
ميزة **Migrations** في  Entity Framework Core  
The migrations feature in EF Core provides a way to incrementally update the database schema to keep it in sync with the application's data model while preserving existing data in the database.
توفر طريقة لتحديث **Database Schema بشكل تدريجي (Incrementally)** بحيث يبقى متزامنًا مع **Data Model** الخاص بالتطبيق **مع الحفاظ على البيانات الموجودة بالفعل داخل قاعدة البيانات**.

عندما يحدث تغيير في **Data Model**:
the developer uses EF Core tools to add a corresponding migration describing the updates necessary to keep the database schema in sync. EF Core compares the current model against a snapshot of the old model to determine the differences, and generates migration source files; the files can be tracked in your project's source control like any other source file.
يقوم المطور باستخدام أدوات EF Core لإنشاء **Migration** جديدة تصف التغييرات المطلوبة لتحديث الـ Database Schema. 
يقوم EF Core بمقارنة:
- **الـ Model الحالي**
- مع **Snapshot من الـ Model القديم**

ليحدد الفرق بينهما.
بعد ذلك يقوم EF Core بإنشاء **Migration files** تحتوي على التغييرات المطلوبة.
هذه الملفات تعتبر **Source Code عادي** ويمكن حفظها في **Source Control** مثل Git.

- Once a new migration has been generated, it can be applied to a database in various ways. EF Core records all applied migrations in a special history table, allowing it to know which migrations have been applied and which haven't.
بعد إنشاء Migration جديدة يمكن تطبيقها على قاعدة البيانات بطرق مختلفة.
يقوم EF Core بتسجيل كل **Migration تم تنفيذها** داخل جدول خاص يسمى: __EFMigrationsHistory
وهذا يسمح له بمعرفة:
- أي Migrations تم تنفيذها
- وأيها لم يتم تنفيذها بعد
#EX 
C#

```
public class Blog
{
    public int Id { get; set; }
    public string Name { get; set; }
}
```

### Create your first migration

You're now ready to add your first migration! Instruct EF Core to create a migration named **InitialCreate**:

PowerShell OR CMD in VS 

```
Add-Migration InitialCreate
```

EF Core will create a directory called **Migrations** in your project, and generate some files. It's a good idea to inspect what exactly EF Core generated - and possibly amend it - but we'll skip over that for now.
سيقوم EF Core بإنشاء مجلد اسمه: Migrations
بي Create ليا File بنفس الاسم الي كتبتة بعد كلمة Migration 
### Create your database and schema

At this point you can have EF create your database and create your schema from the migration. This can be done via the following:
PowerShell

```
Update-Database
```
سيقوم EF Core بـ:
- إنشاء Database
- إنشاء Tables
- إنشاء Schema
بدون كتابة أي SQL.
هذه الطريقة ممتازة أثناء **Local Development**  
لكنها ليست الأفضل دائمًا في **Production**.
هنا بي Reflect بقا الي انت عامله كله في ال Classes الي Db بقا نفسها الي هي SQL وبعد ال Command ده هتظهر بقا ال Db في ال SQL Server وايضا لازم يقولك Done 
وخلي بالك قولنا علي حاجات هو بي Reflect بيها ال tables الي هتتعمل زي الي في ال Context الي معملهم `DbSet` او لو لقي Collection ل Class موجودة في Class معملة `DbSet` او في ال On Creation لقي حاجة وهكذا بقا 
# تعديل الـ Model لاحقًا

بعد عدة أيام طُلب منك إضافة Property او Attribute  جديد: `CreatedTimestamp` 
C#

```
public class Blog
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime CreatedTimestamp { get; set; }
}
```

Your model and your production database are now out of sync - we must add a new column to your database schema. Let's create a new migration for this: 
❗ الـ Model تغير  
لكن قاعدة البيانات لم تتغير. 
PowerShell

```
Add-Migration AddBlogCreatedTimestamp
```

Note that we give migrations a descriptive name, to make it easier to understand the project history later.
يقوم EF Core بمقارنة:
- الـ Model الجديد
- مع **Model Snapshot القديم**
ويكتشف أنه تم إضافة Column جديد.
ثم يقوم بإنشاء Migration تضيف هذا العمود.
You can now apply your migration as before:
- [.NET CLI](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/?tabs=vs#tabpanel_4_dotnet-core-cli)
- [Visual Studio](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/?tabs=vs#tabpanel_4_vs)
PowerShell

```
Update-Database
```

Note that this time, EF detects that the database already exists. In addition, when our first migration was applied above, this fact was recorded in a special migrations history table in your database; this allows EF to automatically apply only the new migration.
الEF Core سيلاحظ أن قاعدة البيانات موجودة بالفعل.
وسيقوم فقط بتنفيذ **Migration الجديدة**.
لأنه يسجل الـ Migrations السابقة في جدول خاص داخل قاعدة البيانات.
ملف ال Migration بيبقي عامل ازاي بقا ينجم 
`public partial class AddBlogCreatedTimestamp : Migration` 
بيبقي حاجة زي كدا بالظبط 
### 2️⃣ Up Method
يعني حاجة لسه ضايفها في ال Models بتاعتي سواء بقا property جديدة او علاقة جديدة او Table او Class جديد 
`migrationBuilder.AddColumn<DateTime>(`  
    `name: "CreatedTimestamp",`  
    `table: "Blogs");`
### 3️⃣ Down Method
حاجة حذفتها كانت موجودة بردو سواء بقا property جديدة او علاقة جديدة او Table او Class جديد  
`migrationBuilder.DropColumn(`  
    `name: "CreatedTimestamp",`  
    `table: "Blogs");`

# ملف مهم جدًا ModelSnapshot 
هذا يمثل **آخر نسخة من الـ Model**.  EF Core يقارن به أي تعديل جديد.
قولنا ازاي كل ما اعمل Add migration بيحس بالتغير ويضيف الحاجة الي انت ضفتها بس هو بي Create Migration History ده بيبقي table في ال SQL بيحصله Creation ف اول مرة تعمل فيها Add Migration 
بيستخدمة بقا ال EF عشان يبقي محتفظ باخر نسخة من ال Db in SQL 
ف بيقارن ال Structure Classes مع ال Structure Snapshots in Migration History in SQL 
ضروري اي تعديل اعمله علي ال Classes عشان يسمع في ال Db لازم يعمل Add migration & Update Db 
- لو مسحت الSnapshot من SQL وعملت add- migration هي Create ليك من الاول وجديد ال tables بتاعت ال App يعني ال Db من الاول اصلا لانه مش هيلاقي Snapshot يقارن بيها عشان يضيف التغيرات فقط مش يبنيها من اول وجديد لكن بقا لما اجي اعمل update هيلاقي ال Tables موجودة ف هيشتمني 
اقدر ارجع خطوة ورا باني بعمل Remove- Migration 
ممكن حل اخر اني افضي ال UP & Down in file Migration 
واعمل Update Db بعدها عادي عشان مايشتمنيش 
اقدر امسح اخر File اعمله Delete قبل ما اعمل Update عشان مش عايزو ي Reflect علي ال Db in SQL لو اكتشفت اني عملت حاجة غلط يعني 
ف المهم من الكلام ده اني ال Update Db تبقي بحساب اراجع كل حلجة الاول قبل ما اعمل الخطوة دي 

A key serves as a unique identifier for each entity instance. Most entities in EF have a single key, which maps to the concept of a _primary key_ in relational databases (for entities without keys, see [Keyless entities](https://learn.microsoft.com/en-us/ef/core/modeling/keyless-entity-types)). Entities can have additional keys beyond the primary key (see [Alternate Keys](https://learn.microsoft.com/en-us/ef/core/modeling/keys?tabs=data-annotations#alternate-keys) for more information). 

في **EF Core**، الـ **Key** هو الخاصية التي تستخدم لتعريف كل **Entity instance** بشكل **Unique**.
يوجد أنواع مختلفة من الـ Keys:
### Primary Key

هو المفتاح الأساسي الذي يميز كل صف في الجدول.
- عادة يكون **property اسمها `Id` أو `<EntityName>Id`**
- يقابل **Primary Key في database**
لو كتبت اسم ال property في ال Class كدا __Id or Entity Name + Id__ يعني كدا TruckId ف ال EF بتفهم ان دول ال primary key 
![[Pasted image 20260306032513.png]]
![[Pasted image 20260306032524.png]]
لو انا بقا سميت اسم مختلف غير دول فهو مش هيترجمة ل PK In Db ف عشان يعمل ده بكتب فوقة ال Attribute Key بواسطة ال  [Data Annotations](https://learn.microsoft.com/en-us/ef/core/modeling/keys?tabs=data-annotations#tabpanel_1_data-annotations)
![[Pasted image 20260306032649.png]]
طب لو عايز اعمله بال Fluent API 

![[Pasted image 20260306032814.png]]

### Composite Key

ممكن الـ Key يتكون من **أكثر من عمود**.
Conventions will only set up a composite key in specific cases - like for an owned type collection.

- [Data Annotations](https://learn.microsoft.com/en-us/ef/core/modeling/keys?tabs=data-annotations#tabpanel_2_data-annotations)
C#

```
[PrimaryKey(nameof(State), nameof(LicensePlate))]
public class Car
{
    public string State { get; set; }
    public string LicensePlate { get; set; }

    public string Make { get; set; }
    public string Model { get; set; }
}
```

or - [Fluent API](https://learn.microsoft.com/en-us/ef/core/modeling/keys?tabs=data-annotations#tabpanel_2_fluent-api)

C#

```
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Car>()
        .HasKey(c => new { c.State, c.LicensePlate });
}
```

### Value Generation

لو الـ key: عبارة عن  **int** او  **Guid**   فـ EF Core غالباً يخلي **database تولده تلقائياً**.
في SQL Server مثلاً:  IDENTITY
___________

LINQ بتسمح لك إنك تكتب الاستعلامات باستخدام **C# (أو أي لغة من .NET)** بدل ما تكتب SQL مباشرة،  
وبتكون الاستعلامات دي **Strongly Typed** يعني مربوطة بأنواع البيانات (Types) في الكود، وده يقلل الأخطاء.
الـ EF Core بيستخدم:
- الـ **DbContext** اللي أنت معرفه
- والـ **Entity Classes**
علشان يربط الكود بتاعك بجداول قاعدة البيانات.
بعد ما تكتب Query باستخدام LINQ،  
ال EF Core مش بينفذها مباشرة، لكنه:
1. يحول الـ LINQ إلى Representation داخلي
2. يبعتها للـ **Database Provider** (زي SQL Server)
3. الـ Provider يحولها إلى لغة قاعدة البيانات (مثلاً SQL)
⚠️ مهم جدًا:  
الـ Queries **دائمًا بتتنفذ على قاعدة البيانات**  
حتى لو الـ Data موجودة بالفعل داخل الـ Context.
## Loading all data

C#

```
using (var context = new BloggingContext())
{
    var blogs = await context.Blogs.ToListAsync();
}
```
ال → EF Core هيعمل Query ويرجع كل الـ Blogs

## Loading a single entity

C#

```
using (var context = new BloggingContext())
{
    var blog = await context.Blogs
        .SingleAsync(b => b.BlogId == 1);
}
```
تحميل عنصر واحد هيجيب Blog واحد فقط بشرط معين 

## Filtering

C#

```
using (var context = new BloggingContext())
{
    var blogs = await context.Blogs
        .Where(b => b.Url.Contains("dotnet"))
        .ToListAsync();
}
```

→ هيجيب Blogs اللي الـ Url بتاعها يحتوي على "dotnet" 
أنت بتكتب: `context.Blogs.Where(...)`
بس اللي بيحصل فعليًا:
C# LINQ  ➜  EF Core  ➜  SQL  ➜  Database
## الحقيقة
ال EF Core **هيروح للـ Database كل مرة تعمل Query** حتى لو نفس البيانات موجودة.
## ليه؟
علشان:
- البيانات ممكن تكون اتغيرت
- في Users تانيين شغالين
- عايز أحدث نسخة
ال EF Core يحاول ينفذ الـ Query على **Server (Database)** قدر الإمكان. 
## الفكرة الأساسية

الـ Query بتتقسم لنوعين:

### 1️⃣ Server Evaluation

→ يتنفذ داخل الـ Database (SQL)

### 2️⃣ Client Evaluation

→ يتنفذ داخل التطبيق (C# في ال Memory)
## EF Core بيعمل إيه؟

1. يحاول يحول  LINQ → SQL
2. أي جزء يعرف يحوله → يتنفذ في DB
3. أي جزء **مش قادر يحوله** → يتنفذ في Client
EF Core supports partial client evaluation in the top-level projection (essentially, the last call to `Select()`). If the top-level projection in the query can't be translated to the server, 
مسموح بـ Client Evaluation فقط في: Top-level projection (آخر Select) 
❌ ممنوع في باقي الأماكن (زي Where) 

#EX 
C#
(Client Evaluation المسموح) 
```
var blogs = await context.Blogs
    .OrderByDescending(blog => blog.Rating)
    .Select(
        blog => new { Id = blog.BlogId, Url = StandardizeUrl(blog.Url) })
    .ToListAsync();
```
- OrderBy → SQL ✅
- Select → SQL جزئي
- `StandardizeUrl()` → C# ❗

ليه؟
لأن SQL Server مش فاهم الميثود دي.
ال EF يعمل:
1. يجيب البيانات من DB
2. ينفذ `StandardizeUrl()` في ال Memory
# مثال خطير (غير مسموح)

`var blogs = await context.Blogs`  
    `.Where(blog => StandardizeUrl(blog.Url).Contains("dotnet"))`  
    `.ToListAsync();`

📌 هنا:  Where فيها method مش مفهومة للـ SQL ❌
# ماذا يحدث؟
الEF Core:
👉 يرمي Exception  
👉 يرفض تنفيذ Query


## 
الـ **Data Annotations** هي: Attributes (Annotations) بتتحط فوق الـ Properties أو Classes علشان تتحكم في: شكل الـ Database (Mapping) و Validation  و Behavior
# تخيلها كده
بدل ما تكتب Config في مكان تاني (Fluent API)،  
بتكتب **تعليمات مباشرة فوق الكود نفسه** 
#EX 
public class User  
{  
    [Key]  
    `public int Id { get; set; }`  
  
    [Required]  
    public string Name { get; set; }  
}
📌 هنا:

- `[Key]` → ده Primary Key
- `[Required]` → ده مش null

# اتعملت ليه أصلاً؟
قبل Data Annotations كان عندك:

❌ Config بعيد عن الكلاس  
❌ Mapping معقد  
❌ Validation في مكان تاني
الكود كان:
Class هنا    
Config هنا    
Validation هنا
 الحل
ال Data Annotations خلت: كل حاجة فوق الـ Property
# الفرق بينها وبين Fluent API

| Data Annotation | Fluent API    |
| --------------- | ------------- |
| بسيطة           | أقوى          |
| Inline          | Centralized   |
| محدودة          | Flexible جدًا |
## [MaxLength] / [StringLength] ✔ تحديد طول النص

[MaxLength(50)]  
public string Name { get; set; }

## [Column] ✔ تغيير اسم العمود

`[Column("user_name")]`  
`public string Name { get; set; }`
## [Table] ✔ تغيير اسم الجدول

[Table("Users")]  
public class User
## [NotMapped] ✔ مش هيتخزن في DB

[NotMapped]  
`public int Age { get; set; }`

## [ForeignKey]  تحديد العلاقة

[ForeignKey("Department")]  
public int DeptId { get; set; }
## [Timestamp]

[Timestamp]  
public byte[] RowVersion { get; set; }
✔ Concurrency Control 🔥
## [Range]

[Range(1, 100)]  
public int Age { get; set; }
✔ Validation
## [EmailAddress]

[EmailAddress]  
public string Email { get; set; }
✔ Validation
## [MinLength] ✔ لازم أقل حاجة 5 حروف  

[MinLength(5)]  
public string Name { get; set; }

ل ✔ Validation فقط
## [Compare]

[Compare("Password")]  
public string ConfirmPassword { get; set; }

✔ يستخدم في:
- Register
- Confirm password
## [RegularExpression]

[RegularExpression(@"^[A-Z][a-z]*$")]  
public string Name { get; set; }

✔ Validation باستخدام Regex  
✔ قوي جدًا في:  Phoneو  Password rules
## [Phone] ✔ يتحقق إنه رقم تليفون

[Phone]  
public string PhoneNumber { get; set; }
## [Url] ✔ يتحقق إنه رابط

[Url]  
public string Website { get; set; }
## [CreditCard] ✔ يتحقق من كارت بنكي

[CreditCard]  
public string CardNumber { get; set; }
## [DataType]

[DataType(DataType.Password)]  
public string Password { get; set; }

✔ مش بيغير DB  
✔ بس UI hint
## [Display] ✔ يظهر اسم مختلف في UI

[Display(Name = "Full Name")]  
public string Name { get; set; }

## [DisplayFormat]

[DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]  
public DateTime Date { get; set; }
✔ تنسيق العرض
كل Attribute تقريبًا فيه: ErrorMessage = "..."
#EX 
[Required(ErrorMessage = "Name is required")]
`public string Name { get; set; }`

#Another_EX 

`[StringLength(50, MinimumLength = 5,`  
`ErrorMessage = "Name must be between 5 and 50 characters")]`  
`public string Name { get; set; }`

## Dynamic Error Message

[StringLength(50, ErrorMessage = "{0} must not exceed {1} characters")]  
`public string Name { get; set; }`

📌 `{0}` = اسم الـ Property  
📌 `{1}` = Max  
📌 `{2}` = Min
لو عندك:

[Display(Name = "User Name")]  
[StringLength(50, ErrorMessage = "{0} max length is {1}")]  
`public string Name { get; set; }`

الرسالة: User Name max length is 50 
![[Pasted image 20260321091738.png]]


بعض الـ Attributes:
✔ تؤثر على DB  
✔ وبعضها Validation فقط
# ⚠️ أخطاء شائعة
❌ الاعتماد الكامل على Data Annotations  
❌ وضع Business Logic تقيل فيها  
❌ تجاهل Fluent API
By default Id = PK & Identity 
لما اكتب ال Property Id 
مثلا بقا لقيت سيناريو ان ال Employee له علاقتين مع ال Department فهنا لما اجي اربطهم ببعض اعمل ده ازاي ان كدا في ال Department هيبقي معاي 2 Collections من ال Employee وجوا ال Employee معايا 2 object from Department 
ف ال context في الحالة دي هيميز ازاي طيب ؟ 
الحل في الموقف ده باستخدام Attribute Inverse Property 
- لما Employee بيشتغل في Department
- و Employee ممكن يكون Manager لنفس Department
[InverseProperty]  -> بتقوله: "العلاقة دي تبع دي تحديدًا" 

## Employee

using System.ComponentModel.DataAnnotations.Schema;  
  
public class Employee  
{  
    public int Id { get; set; }  
  
    public int DepartmentId { get; set; }  
  
    [InverseProperty("Employees")]  
    public Department Department { get; set; }  
  
    public int ManagedDepartmentId { get; set; }  
  
    [InverseProperty("Managers")]  
    public Department ManagedDepartment { get; set; }  
}

---

## Department

`using System.ComponentModel.DataAnnotations.Schema;`  
  
public class Department  
{  
    public int Id { get; set; }  
  
    [InverseProperty("Department")]  
    public List<Employee> Employees { get; set; }  
  
    [InverseProperty("ManagedDepartment")]  
    public List<Employee> Managers { get; set; }  
}

## العلاقة الأولى

`Employee.Department ↔ Department.Employees`

## العلاقة الثانية

`Employee.ManagedDepartment ↔ Department.Managers`

# كأنك بتقوله:
"يا EF... العلاقة دي رايحة هنا مش هنا"
# ليه EF محتاج ده؟

لأن الـ Convention الطبيعي: Entity A ↔ Entity B → علاقة واحدة بس  لكن هنا: A ↔ B مرتين 😱
# بديل أقوى (Senior Level 👇)

ممكن تستخدم Fluent API بدل Attribute

## في OnModelCreating

`modelBuilder.Entity<Employee>()`  
    `.HasOne(e => e.Department)`  
    `.WithMany(d => d.Employees)`  
    `.HasForeignKey(e => e.DepartmentId);`  
  
`modelBuilder.Entity<Employee>()`  
    `.HasOne(e => e.ManagedDepartment)`  
    `.WithMany(d => d.Managers)`  
    `.HasForeignKey(e => e.ManagedDepartmentId);`

`---`
#  الفرق

|الطريقة|تستخدم امتى|
|---|---|
|InverseProperty|بسيطة وسريعة|
|Fluent API|الأفضل في المشاريع الكبيرة|



# يعني إيه Custom Attribute؟
يعني تعمل Annotation بنفسك


# أنواع Navigation Properties

##  Reference Navigation (واحد)

public Department Department { get; set; }  واحد بس

## 2️⃣ Collection Navigation (مجموعة)

`public List<Employee> Employees { get; set; }`  مجموعة (Many)
# أهم قاعدة  العلاقة دايمًا فيها طرفين# نبدأ بأشهر علاقة: One-to-Many
#EX 
## Department & Employee

### Employee

public class Employee  
{  
    `public int Id { get; set; }`  
  
    public string Name { get; set; }  
  
    public int DepartmentId { get; set; }   // FK  
  
    public Department Department { get; set; } // Navigation  
}

### Department

`public class Department`  
`{`  
    `public int Id { get; set; }`  
  
    `public string Name { get; set; }`  
  
    `public List<Employee> Employees { get; set; } // Navigation`  
`}`

#  One-to-One
## مثال: User & Profile

public class User  
{  
    public int Id { get; set; }  
  
    public Profile Profile { get; set; }  
}

public class Profile  
{  
    public int Id { get; set; }  
  
    public int UserId { get; set; }  
  
    public User User { get; set; }  
}

# 🧠 هنا:

- كل User له Profile واحد
- وكل Profile له User واحد

---

# Many-to-Many (الأهم )

---
## مثال: Student & Course

public class Student  
{  
    public int Id { get; set; }  
  
    public List<Course> Courses { get; set; }  
}

public class Course  
{  
    public int Id { get; set; }  
  
    public List<Student> Students { get; set; }  
}

---

#  EF Core يعمل إيه؟
 ينشئ جدول وسيط تلقائيًا: `StudentCourse`

_________________________
[[EF3]]


