# Hyper Text Markup Language يعني لغة علامات 
فهي اولا كدا مش لغة برمجة ها 
فهي بنستخدمها اصلا عشان ايه بقا __عشان نوصف هيكل (Structure) الصفحة__ 
structure a web page and its content. يبقي اولا عرفنا انها هي الي تهتم بالهيكل بتاع الصفحة ومحتواها 
ال component المستخدم ل design structure لل موقع هو _HTML Tags_  
ف نعرف ان HTML بتدي الهيكل العظمي للـ Web page وال CSS بيدي الشكل او ال Style وال JS بيدي تفاعل Interactivity 
**HTML is a markup language used to define the structure of a web page, it describes content using tags like headings, paragraphs, links, images, tables…”**
هي لغة ترميزية بتحدد الهيكل بتاع ال website ف بتوصف ال content باستخدام ال tags 
وال html تعتمد علي مجموعة من ال elements وتهتم اكثر ب بتحديد البنية الأساسيّة لصفحات الويب، دون التدخل في التفاصيل البصرية 
describe the content of web pages 
**HYPER TEXT**ان في صفحات اخري مرتبطة بالصفحة دي لما اصغط علي لينك مثلا يوديني لصفحة اخري ف عشان كدا تسمي بهذا الاسم 
HTML contain set of elements => الي هي اي tags يعتبر عنصر من الاخر يعني 
في بقا اولا Nested Element الي هي ال tags بتبقي عبارة عن Open tag & close tag 
`<h1>Welcome To CloseTag</h1>` this  Nested Element With Text 
##### Nested Element Into Element 
`<body>` 
`<h1> CloseTag HTML </h1>`
`</body>`
وفي بقا بردو Multi element داخل tag معين 
##### Empty Element contain open tag only 
عنصر من النوع empty لا يمكن أن يحتوي على عناصر بداخله، ويكتب على هيئة علامة فتح فقط [Open Tag].
`<br>` 

##### Open tag 
![[Pasted image 20250823015250.png]]

##### Close tag 

![[Pasted image 20250823015402.png]]
`</h1>`

Tags In HTML Are Not Case Sensitive 
- يمكننا استخدام العلامات بأحرف كبيرة أو أحرف صغيرة في لغة HTML، وذلك لأن العلامات ليست حساسة لحالة الأحرف.
`<BODY>`
`<P>Welcome To CloseTag</P>`
`</BODY>`

### HTML Attributes => additional information added to an HTML element define its behavior or appearance , details or properties for element 
هو خاصية إضافية بتحطها جوه الـ Tag عشان تدي معلومات أو تتحكم في سلوك العنصر element وبتبقي في ال _open tag_  
الصورة في صفحة HTML هي عنصر [element]، أما طولها وعرضها فهي attributes أي خصائص حول الصورة. 

**HTML Attribute Syntax** 
**name**  ex color ,   **equal**  [=]، تربط بين الاسم والقيمة، وتكون بين التنصيص المزدوجة ["name="value] أو علامات التنصيص الفردية ['name='value]. 
**value** 
#EX 
##### Paragraph Attributes

خاصية align وخاصية id وخاصية class كل هذه تسمى خصائص [attributes]، حيث تقوم بإعطاء المتصفحات معلومات إضافية حول العنصر.

`<p align="right" id="paragraph" class="3"> </p>` 
##### Open tag In Empty Elements 
`<img src="image_path">` 
لها open tag بس وحاططلها attribute عشان يصف ال element اكتر 
##### Boolean Attributes => دي بيبقي فيها اسم 
ال attribute مختلف عن ال value 
##### Non-Boolean Attributes => دي بقا العكس 
`<audio controls="controls"></audio>` الاسم زي القيمة 
`<audio controls></audio>` ف تكتب كدا بقا ده الصح مش زي الي فوق 

#### Types of Attributes
### 1. **Global Attributes** (تنفع مع أي عنصر):

- `id`: معرف فريد للعنصر.
    
- `class`: لتجميع العناصر في مجموعة واحدة.
    
- `style`: تنسيق Inline.
    
- `title`: Tooltip يظهر عند الوقوف على العنصر.
    
- `lang`: لغة المحتوى.
    
- `hidden`: يخفي العنصر.
    

👉 _Example:_

`<p id="para1" class="text-red" title="Paragraph">Hello</p>`

---

### 2. **Element-Specific Attributes** (بتخص عناصر معينة):

- `<a>` → `href`, `target`.
    
- `<img>` → `src`, `alt`, `width`, `height`.
    
- `<form>` → `action`, `method`, `enctype`.
    
- `<input>` → `type`, `name`, `value`, `placeholder`, `required`, `disabled`.
    
- `<table>` → `colspan`, `rowspan`, `border`.
    

---

### 3. **Boolean Attributes** (مش لازم يكون ليها قيمة):

يعني وجودها = مفعلة، غيابها = مش مفعلة.  
أمثلة:

- `checked` في `<input type="checkbox">`.
    
- `disabled` في `<input>`.
    
- `readonly` في `<textarea>`.
    
- `required` في `<input>`.
    

👉 _Example:_

`<input type="checkbox" checked> <input type="text" disabled>`

### 1. **DOCTYPE**

- `<!DOCTYPE html>`
- ده مش Tag عادي، ده Instruction للمتصفح عشان يفهم إن الصفحة مكتوبة بـ HTML5 
👉 في الـ interview:  
“DOCTYPE tells the browser which version of HTML the page is using, in HTML5 we just use `<!DOCTYPE html>`.”
يبقي هو بيعرف بس ال browser اني بستخدم html version معين  
- توفير معلومات للمتصفح حول إصدار HTML المستخدم لعرض المستند بشكل صحيح.
إضافة خاصية HTML Attribute بداخل عنصر <DOCTYPE!> لمساعدة المتصفح في تحديد إصدار لغة HTML، والذي هو HTML5.
**HTML Root Elements** (Parent Element) not repeated _Unique in code html_ 
بيبقي بداخلة بقا كل ال elements الاخري 
`<!DOCTYPE html>`
`<html>`
`....................`
`</html>`
Html tag is parent of head & body tag 

#note Some tags have no content in between, eg - `<br>` 

**HTML Head Element** => element contains metadata about the HTML document, such as the title, styles, scripts , _Unique in website or code HTML_
- يحتوي على عنصر title الذي يحدد عنوان الصفحة في المتصفح.  الي هي _tab_
- يضيف بيانات وصفية للصفحة تُقرأ آليًا، مثل العنوان والوصف والصورة المعبرة.  
- هو يحتوي علي معلومات الصفحة واعدادتها الغير مرئية ماعدا ال title فقط الي بيظهر في ال tab
- يُعزز تحسين ترتيب موقعك في محركات البحث من خلال البيانات الوصفية.
- `- يجب أن يكون <head> قبل <body>.`  
`- يجب أن يحتوي <head> على عنصر <title>`
`<head>    ... Content Here</head>` 

**`<meta>`**
- بيدي معلومات للمتصفح أو محركات البحث:
    
    - `charset="UTF-8"` → يحدد الترميز. اللغة يعني 
        
    - `name="description"` → وصف الصفحة (SEO).
        
    - `name="keywords"` → كلمات مفتاحية.
        
    - `name="viewport"` → مهم للـ responsive design.
        

`<meta charset="UTF-8">`
`<meta name="description" content="This is my website">`
`<meta name="viewport" content="width=device-width, initial-scale=1.0">` 
اخر meta tag دي خاصة بانها تتحكم في ال size بتاعت ال page انها تكون flexible يعني تبقي مناسبة لاي device هفتح بيه ال page دي ف بتعمل resize for page علي حسب هفتح بقا من موبايل او لاب او شاشة كبيرة فهي تخلي _site is responsive_ 

بقول مصطلح tag deprecated علي تاج بقا مش مستحسن استخدامها خلاص لان ال CSS هو الافضل انه يعمل ده لانها بقت تاج قديم 

**Title** => defines the title of the HTML document. It appears in the browser tab, used by search engines
1. لازم يكون جوه `<head>`، ومش مسموح تحط أكتر من `<title>` واحد في الصفحة. 
 - العنصر `<title>` بيحدد **عنوان الصفحة** اللي بيظهر في شريط العنوان (tab) بتاع المتصفح، وكمان بيتخزن في محركات البحث كعنوان للنتيجة.
 `<!DOCTYPE html>`
`<html>`
`<head>`
  `<title>My First Website</title>` // page title appear in tab 
![[Pasted image 20250823222222.png]]
`</head>`
`<body>`
  `<h1>Welcome to my site</h1>`
`</body>`
`</html>`
- في system اتعمل لل encoding for characters اسمه _UNICODE_ بي support مجموعة كبيؤة جدا من الحروف واللغات وهو في versions كتير اشهرهم هي _UTF8_ 
- خلي بالك ال default بتاع ال html مش بي support عربي ف عشان اخليه ي support العربي ف بكتب ده في tag meta كدا 
`<meta charset="UTF-8">` // here make html support Arabic lang
- خلي بالك بقا اصلا ال default UTF-8 

	**HTML Body Element** => contains all data rendered by the browser and all  visible content to the user except script 
العنصر `<body>` هو المكان اللي بيحتوي **كل المحتوى اللي بيظهر للمستخدم** على صفحة الويب: نصوص، صور، روابط، جداول، فورمات، إلخ. ماعدا عنصر ال script 
- لازم يكون في الصفحة **عنصر `<body>` واحد بس**. 
- `- عنصر <body> هو آخر عنصر بداخل عنصر <html> ولا يوجد أسفله أي عناصر أخرى.`
بيبقي دائما داخل عنصر ال html وبعد ال head 
#EX 
`<!DOCTYPE html>`
`<html>`
`<head>        
   `<title> Closetag | Home Page </title>`  
`</head>   
`<body>`` 
``<h1>First HTML Document</h1>``  
``<p> Lorem ipsum dolor sit amet consectetur adipisicing elit. Eveniet molestiae temporibus dolorem exercitationem culpa. Itaque asperiores iusto tempora, omnis, distinctio ducimus maiores cupiditate ab ad nesciunt unde voluptatem hic aliquam! </p>``   
``</body>`
`</html>`

**HTML Headings** => section titles defined from `<h1>` to `<h6>`. `<h1>` is the most important heading  
- هو أكبر عنوان في الصفحة من حيث الأهمية، ويمثل المستوى الأول من العناوين. 
- - تبدأ جميع عناصر العناوين في HTML بالحرف [h]، وهو اختصار لكلمة [heading]. 
- - تتكون العناوين من ستة مستويات للعناوين، تبدأ من `<h1>` وتنتهي بـ `<h6>.` 
- الافضل يكون في h1 واحد فقط في الصفحة هو يعبر عن العنوان الرئيسي للصفحة ويبقي فيها بقا جواه اكثر من h2 h3 براحتك بقا 
- تجنب تكرار عنصر `<h1>` في صفحة الويب لأن ذلك يؤثر سلبًا على تحسين محركات البحث وتجربة المستخدم .
- `يمكن استخدام عناصر العناوين [<h1> إلى <h6>] في لغة HTML لتحديد مستويات مختلفة من الأهمية للعناوين.`
![[Pasted image 20250823223949.png]]
##### Using h1 Then h3 Then h4 => ده مش كويس اني اعمل كدا 
لاني فوت هنا استخدان h2 
##### Use Heading By Levels ✔ h1 -> h2 -> h3 

[SEO] Headings And Search Engine Optimization 
تؤثر العناوين بشكل كبير على ترتيب الموقع في محركات البحث، حيث تعتبر من أهم العوامل التي تساهم في تحسين ظهوره وتقدمه في النتائج.
*يبقي اختار h1 فقط مناسب للصفحة يبقي عنوان رئيسي امشي level by level في ال heading عشان ده هيساعد موقعك ف ظهروة ف الاول*
- **ممنوع تكرر `<h1>` أكتر من مرة في الصفحة** ( Best Practice). 
“The `<title>` element defines the page title shown in the browser tab and used by search engines, while `<h1>` is the main heading displayed inside the webpage content.”

**HTML Paragraphs**  =>tag defines a paragraph in HTML , browsers automatically add spacing before and after paragraphs 
1. لو عايز تعمل **line break جوه الفقرة** → تستخدم `<br>`. 
- يُمكن استخدام عنصر `<p>` بعدد لا نهائي من المرات داخل نفس صفحة HTML.  
- عنصر `<p>` هو عبارة عن فقرة نصية داخل صفحة الويب، يُستخدم لشرح المحتوى المكتوب المرتبط بالعناوين. يعني هو اكنه بيوص اي h او اي header من ال 6 الي بتستخدمهم يعني 
##### Auto Break Lines With Paragraph => يُمكننا استخدام عنصر `<pre>` داخل عنصر `<p>` لعمل مسافات وأسطر فارغة بشكل تلقائي. 

#EX  
`<p>`   
    `<pre>     Cyber security is the application of technologies,                                                    processes and controls to protect systems,      networks, programs,      devices and data from cyber attacks. It aims to reduce the risk     of cyber attacks and protect against the unauthorised exploitation of systems, networks and technologies..` 
    `<pre>`
`</p>`

`<hr>` => horizontal rule يسنخدم في انه بيعمل خط تحت الكلام 
من انواع ال empty element 

**Comments in HTML**  => This is part of code that should not be parsed.
<!-- This is an HTML Comment --> 
- التعليقات HTML comments هي أجزاء من النص داخل مستند HTML لا تُعرض في المتصفح، لكنها تسمح بترك ملاحظات أو تفاصيل وتوضيحات مباشرة في الكود. 

- كما يمكن استخدام التعليقات لتعطيل أي جزء أجزاء عناصر HTML، مما يمنع عدم تنفيذه وظهوره في المتصفح. ويمكن إضافة عدد غير محدود من التعليقات في صفحة HTML وفي أي مكان.
- **Organizing Code** , **Explaining Purpose** , **Clarifying Complex Parts** توضح الاجزاء المعقدة 
#EX 
<!-- This is a comment --><p>This is a paragraph.</p><!-- Comments are not displayed in the browser -->
وبنفس الطريقة دي بيكتب تعليق ف النص عادي بردو 
##### Multi-Line Comments in HTML

<!-- This is going to be my portfolio.    It will show off the projects that I'm most proud of.    I could go on and on about what I want to add    because I am writing a multi-line comment here --> 

**HTML Text Formatting** 
**تُستخدم العناصر التالية لتنسيق النصوص في لغة HTML:  

- **<bold <b:** لإنشاء خط عريض.  
- **<strong <strong:** لإنشاء خط هام.  
- **<italic <i:** لإنشاء خط مائل.  
- **<emphasize <em:** لإنشاء خط مؤكد.  
- **<small <small:** لإنشاء خط صغير.  
- **<mark <mark:** لإنشاء خط مظلل.  
- **<deleted <del:** لإنشاء خط محذوف.  
- **<inserted <ins:** لإنشاء خط مضاف حديثًا.  
- **<subscript <sub:** لإنشاء نص أسفل السطر.  
- **<superscript <sup:** لإنشاء نص أعلى السطر.  
- **<big <big**: لإنشاء نص بحجم خط أكبر.  
- **<underline <u:** لإنشاء خط تحت النص.

![[Pasted image 20250824011903.png]]

`<p> closetag is a platform to teach you <b>programming</b> language </p>` 
هنا كلمة programming مكتوبة ك bold هنا 
`<p> closetag is a platform to teach you <strong> programming </strong> language </p>` # Make text strong 
يظهر شبة ال bold شوية كدا 
`<p> closetag is a platform to teach you <i> programming </i> language <p>` # Make text italic بيبقي الخط مايل شوية كدا 
- يُستخدم عنصر `<em>` في HTML لجعل النص مائلًا، مما يبرز أهمية النص. ويتشابه مع العنصر `<i>` في طريقة العرض، وهو اختصارًا لكلمة [emphasized] وتعني مؤكَّد.
 `<p><em>This text is emphasized.</em></p>`
 - يُستخدم عنصر `<small>` في HTML لتصغير حجم النصوص. 
 `<small>نص صغير </small>`
- يُستخدم عنصر `<mark>` في HTML لتلوين النصوص بعلامة صفراء وبارزة أو لتسليط الضوء عليها. 
- ![[Pasted image 20250824012528.png]]
- `<p>Do not forget to buy <mark>milk</mark> today.</p>` 
- 
يُستخدم عنصر `<del>` في HTML لوضع علامة حذف أو شطب على النص،
`<p>My favorite color is <del>blue</del> red.</p>` 
![[Pasted image 20250824012635.png]]

- يُستخدم عنصر `<ins>` في HTML لتحديد النص المضاف حديثًا في الفقرة، ويعرضه المتصفح بخط سفلي لإظهار أنه تم إدراجه في المحتوى مؤخرًا.
![[Pasted image 20250824012834.png]]
`<p>My favorite color is <del>blue</del> <ins>red</ins>.</p>`
الsup الكلمة بتبقي تحت كدا 
<p>This is <sub>subscripted</sub> text.</p>

يُستخدم عنصر `<big>` في HTML لزيادة حجم النص بالنسبة للنص المحيط به.
`<big> big text </big>`
- يُستخدم عنصر `<u>` في HTML، لوضع خط سفلي تحت النص لتأكيده 
- ![[Pasted image 20250824013158.png]]

_____________
**`Links`** =>(hyperlinks) هي كلمات أو أزرار تربط المستخدم بصفحات أخرى، سواء كانت داخل الموقع نفسه أو خارجه. يُستخدم العنصر `<a>`، حيث يرمز الحرف [a] إلى [anchor] 
- الروابط ليست مقتصرة على النصوص فقط، بل يمكن أن تكون صورًا أو أي عناصر HTML أخرى 
![[Pasted image 20250825203719.png]]
- **علامة فتح العنصر:** `<a>`.  
- **وجهة الرابط:** الموجودة داخل السمة [href].  
- **نص الرابط:** النص الذي يظهر للمستخدم للضغط عليه [Link Text].  
- **علامة إغلاق العنصر:** <a/>. 
- تعتبر attribute [href] الأهم لعنصر `<a>`، فهي تشير إلى عنوان الرابط أو العنصر المقصود الذهاب إليه داخل صفحة HTML. 
- فممكن يكون بداخل ال href ايه بقا  **internal link** , **external link** ,**sections of a page** ,**media files** , زي فيديوهات او صور اروحلها  , **telephone numbers** , **email addresses** 
#EX 
`<a href="value">Visit closetag.com</a>`

**Links Style Color In HTML** => **unvisited link** [blue] , **visited link:**  [purple] , **active link** [mouse]  يبقي عادي هو بس بكتب 
attribute target ="_blank" ف ده غالبا هو الي بيتحكم في اللون يعني لو حاجة زرتها تتغير من الازرق للون اخر 
في عندنا 2 value من ال attribute target blank , self ال self دي الافتراضية حتي لو ماكتبتهاش ف بتفتح اللينك علي نفس ال tab لكن blank في tab مختلفة دول اهم 2 حاليا في اخرين هنعرفهم بعدين 

**title attribute**  => ده بيخلي بقا لما اهوفر علي اللينك بيظهري كلم اضافي كدا 
#EX 
    `<a href="https://www.facebook.com" target="_blank" title="Hello in Facebook">Facebook</a>` 
    إن سمة [title attribute] لا تعمل مع الأجهزة التي تعتمد على التنقل باللمس مثل أجهزة التابلت والآيباد. 
   - لو عايز يبقي اللينك عبارة عن email  
   `<a href="mailto:someone@example.com">Send Email</a>` 
   - لما تدوس على الرابط ده → هيفتح برنامج الإيميل عندك، ويحط العنوان `someone@example.com` في خانة "To".
   - “`mailto:` is used in the `href` of an anchor tag to create an email link. When clicked, it opens the default email client to send an email.”
   - `<a href="tel:01000000000" title="01000000000">Call Us</a>`
 ف بيقولك لو المستخدم يستخدم هاتف محمول ف هيحوله انه يتصل بيه علطول 
Creating Bookmark Anchors In HTML 
**لإنشاء علامات مرجعية bookmark، يتم اتباع خطوتين:**
**1.** إضافة معرف **id** خاص بالقسم المراد الذهاب إليه ["id="id name].  
  
**2.** إنشاء رابط يربط إلى ذلك القسم باستخدام ["a href="#id name
`<h2 id="js"> JavaScript </h2>` حطيت هنا اهو ال id 

**Creating Download Links In HTML** 
اني احط اللينك بتاع ال download مباشرة ولما اضغط عليه ينزل علطول 
#EX 
    `<a href="https://www.closetag.com/files/test.zip">Download Zip file</a>`

في بقا attribute اخر ممكن استخدمة الي هو "download="Master_Document.pdf ده بيعمل ايه بقا بيخليني احفظ الحاجة الي عايز انزلها بلاسم الي بعد ال attribute الي هو هنا في المثال 
[Master_Document.pdf]. 

- Hr Tag
Used to display a horizontal ruler, used to separate content
`<hr>`

![[Pasted image 20250826204819.png]]


___________
##### Image => content source الي بيبقي فيه الصورة بتاعتك , alternate text 
`<img src="/image.png" alt="Random Image">`

بستخدم tag img وهي من ال empty عشان مالهاش close tag ومسار الصورة بيتحدد ب attribute src ,ويبقي في نص بديل بيظهر لو حصل مشكلة في تحميل الصورة وهو باستخدام ال attribute alt 
- عندما يقرأ المتصفح عناصر HTML، يتجه إلى الرابط المحدد للصورة داخل عنصر <img>. يقوم المتصفح بتحميل الصورة ثم عرضها داخل صفحة HTML، سواء كانت الصورة مأخوذة من الإنترنت [رابط خارجي] أو من الملف المخزن محلياً على الخادم أو الجهاز [رابط داخلي].
- `<img  src="/images/mountain.jpg" alt="Mountain | closetag.com">` 
ف alt زي ما قولنا النص الي بداخلها بيظر لما ببحصل مشكلة في عرض الصورة او تحميلها 
dot dot slash يرجعني خطوة ورا 
عايز اروح قدام يبقي اسم الفولدر وسلاش 
Title Attribute in Image in HTML => ده لما اهوفر علي الصورة بالماوس فيظهري كلم او title 
#EX 
    `<img src="images/download (3).jpeg" alt="image not found" title="Sleeping Cat">` 
    في بقا attributes اخري الي هي width & height دول مش مهمين اوي لاني الاحسن استخدمهم ف ال css المهم يعني دول بيحدول ابعاد الصورة ممكن بال px واكتب رقم قبلها او ممكن الرقم بس وال browser هيعرف انهم عبارة عن px وممكن ب % دي بقا بيبقي رقم كام ف المية يعني 
    ضبط عرض width وارتفاع height الصورة بالنسبة المئوية يجعلها تتناسب مع حجم العنصر الحاوي، باستخدام أرقام متبوعة بعلامة [%].
    Animated Images in HTML => 
    تسمح لغة HTML بإضافة صور متحركة داخل مواقع الويب، وذلك باستخدام تنسيق الصور المتحركة المعروف بـ GIF اختصارًا لـ [**G**raphics **I**nterchange **F**ormat].
   وممكن احط ال image ك لينك ازاي تعالي نديك مثال عليها ينجم 
   `<a href="https://www.closetag.com/tutorial/html/" accesskey="h"> <img src="images/download (3).jpeg"`
            `alt="image not found" title="Sleeping Cat">`
    `</a>`
    Picture Element in HTML 
    - عدد غير محدود من عنصر <source>، حيث نضع بداخله مسار الصورة باستخدام خاصية [srcset] 
    - عنصر <img> واحد، وهو الصورة الافتراضية التي تظهر في أي شاشة أخرى بخلاف ما هو محدد في [media].
    #EX 
    `<picture>    <source media="(min-width: 700px)" srcset="https://www.closetag.com/images/photo3.jpg" width="50%">    <source media="(min-width: 450px)" srcset="https://www.closetag.com/images/photo4.jpg" width="50%">    <img src="https://www.closetag.com/images/photo6.jpg" alt="GFG" width="50%"></picture>`
## طريقة كتابة عنصر Map Syntax في لغة HTML
ده بيخلي ان الصورة كل جزء فيها عبارة عن رابط مثلا يوديني لحطة معينة اخري غير الجزء الاخر وهكذا بقا 
#EX 

`<img src="https://www.closetag.com/images/place.jpg" alt="myplace" usemap="#image-map">`
    `<map name="image-map">`

        `<area href="https://www.closetag.com/images/mac.jpg" coords="74,165,446,584"></area>`

        `<area href="https://www.closetag.com/images/cellphone.jpg" coords="477,400,562,574"></area>`

        `<area href="https://www.closetag.com/images/coffeehouse2.jpg" coords="554,288,90"></area>`

    `</map>`  
    وبداخا بردو ال area اقدر استخدم attributes alt or title & target shape بيحدد الشكل المستخدم الي متقسم منه الصورة سواء بقا circle or rectangle كدا بقا 

![[Pasted image 20250826003812.png]]


### HTML Lists => تُستخدم القوائم لترتيب المعلومات النصية ودمجها معًا باستخدام تعداد رقمي أو نقطي.

**Type of Lists** 

![[Pasted image 20250826014746.png]]

1. Unordered list `<ul>` هنا بيبقي عنوان الرئيسي للقائة الغير مرتبة 
#EX 
`<!--Unordered list -->`
    `<ul>Programming`
        `<li>html</li> <!-- List Items-->`
        `<li>Css</li>`
        `<li>python</li>`
    `</ul>`
- ممكن كمان بقا يبقي في nested list يعني بداخل list معينة في item معين فيها يبقي بداخلة بردو list طب ده بيطبق ازاي بقا تعالي نشوف مثال 
`<ul>Programming`
        `<li>html</li> <!-- List Items-->`
        `<li>Css</li>`
        `<li>python</li>`
        `<li>`
            `JS`
            `<ul>`
                `<li>interactive</li>`
                `<li>Active</li>`
            `</ul>`
        `</li>`
    `</ul>`

1. Ordered list => هو هو الي فوق ولكن بس ده مرتب يعني به ارقام
بس بكتب بقا بدل ul بكتب ol في ال tag 
#EX 
`<ol>`
        `<li>Name</li>`
        `<li>Age</li>`
        `<li>SSN</li>`
    `</ol>`
في بقا مجموعة attributes مع ال elements دي زي ايه كدا 
    `<ol reversed>` // دي بتعكس ترتيب الارقام يعني بدل ما كانوا مترقمين من 1 ل3 مثلا هيبقوا من 3 ل1 
    في بقا attribute اخر اسمه start ده بقا بقولو ابدالي من رقم كام يعني ايه مش من 1 فمثلا عايز ابدأ ب 100 وبعدين 101 وبعدين 102 وهكذا 
       `<ol reversed start="100">` //start from position 
       في attribute اخر اسمه type ده بقا نوع ال order يعني مثلا انا عايزة يرتب بطريقة اخري غير الارقام زي ايه مثلا لحروف من a ل z كدا بقا 
       #EX 
      `<ol reversed start="" type="A">`
        `<li>Name</li>`
        `<li>Age</li>`
      `</ol>` 
      ففي بقا انواع كتير ممكن حروف capital او small او حروف رومانية كمان الي هي I او i 
      وممكن بدل ما اكتب ال attributes دي في ال ol او ul ممكن اكتبها في ال il نفسها زي مثلا اعمل كدا 
              `<li value="50">Name</li>` 
              ف ده كدا هيبدا التريتب من 50 ثم الي بعد كدا هيبقي 51 وهكذا بقا
             وفي بردو شوية حاجات اخري لل type 
   Type Attribute with Unordered List in HTML 
   - **disc:** تعني أن التعداد يكون في الوضع الافتراضي كشكل نقاط دائرية سوداء.  
- **circle:** تعني أن التعداد يكون على شكل نقاط دائرية بيضاء لها إطار أسود صغير.  
- **square:** تعني أن التعداد يكون على شكل مربعات سوداء.  
- **none:** تلغي هذه القيمة علامة التعداد لتكون القائمة بدون علامات.
`<ul type="square">`
`<li>HTML</li>`
`<li>CSS</li>`
`<li>JavaScript</li>`
`<li>PHP</li>`
`</ul>`

![[Pasted image 20250826024816.png]]

- Description list , DL 
- DT دي بقا بداخلها , Description term 
- DD => دي باخل الي قبل ده , Description of the term 
![[Pasted image 20250826023018.png]]
الي هو term معين وفي كذا وصف ليه تحتة وهكذا بقا 

 `<dl>`
        `<dt>Html</dt>`
        `<dd>Language of the web</dd>`
        `<dd>First lang</dd>`
        `<dt>CSS</dt>`
        `<dd>Second lang</dd>`
  `</dl>` 
 _____________
 ### Table => - “The `<table>` tag is used to create tables in HTML. A table is structured in rows (`<tr>`) and columns (`<td>`).”
 لعرض البيانات بتاعتك ب اعمدة وصفوف وشكل منظم يعني 
 Use _tag table_ to create table in html  
 يتكون الجدول من 3 element الي هما 
 1. T head => thead tag 
 2. T body => tbody tag 
 3. T foot => tfoot tag 
 -  Table row => tr tag row of cells
 -  td => data cell in row 
 -  th => header cell 
 كل صف بقا بيبقي فيه مجموعة cells ودي تتعمل ب tag ايه بقا _td_ 
 والميزة اني بحط كل حاجة في ال tag ألي تخصها اني لو حطيت rows معينة ب cells بتاعتها فيtag footer وحطيتها ف كود قبل thead مثلا هلاقيها بردو في ال Table هي اخر حاجة 
ف حرفيا عادي ال tag table الي بتحتوي ال data كلها لو استغنيت عن tags tbody & tfoot  thead مش هياثروا بحاجة لو مرتب ال rows بتاعتي صح و ال td صح 
th => زيها زي ال td 
ولكن الفرق انها بتخلي الكلام bold اكنه header او ال column يعني ف الاحسن استخدمها في اول row سواء استخدمتها داخل tag thead او لا بس بستخدمها يعني داخل tr بدل ال td وبعد كدا بقا في ال rows الاخري استخدم td

- في بقا شوية attributes كدة تبع الجدول بس طبعا يستحسن ما استخدمهاش الافضل طبعا استخدمهم في ال CSS يعني زي ايه طيب 
- Border بيعمل حواف يعني او خطوط بين ال data 

    `<table border="2">`
    #EX 
        `<!-- Table -->`

    `<table border="2">`
        `<thead>`
            `<tr>`

                `<th>Name</th>`

                `<th>Age</th>`

                `<th>Marks </th>`

            `</tr>`
        `</thead>`

        `<tbody>`

            `<tr>`

                `<td>Hassan</td>`

                `<td>23</td>`

                `<td>82 </td>`

            `</tr>`

            `<tr>`

                `<td>Soliman</td>`

                `<td>22</td>`

                `<td>90 </td>`

            `</tr>`

        `</tbody>`

        `<tfoot>`

            `<tr>`
                `<td>Any</td>`
            `</tr>`
        `</tfoot>`
    `</table>`
cell padding => تتحكم في المسافة بين ال cells 
    `<table border="2" cellpadding="10px">`
    في tag مهمة بقا اني استخدمها في ال table تتحط كدا بعد tag table علطول وهي caption
            `<caption>Student</caption>` دي عنوان للجدول 
            
-  في حاجة بقا اسمها merge ل 2 cell مثلا اعمل ده ازاي ب attribute colspan
                `<td colspan="2">22</td>` 
                كده اكني بقولو الخلية دي بتدمج خليتين مع بعض وعلي حسب بقا الرقم الي هحطة براحتي
      - - `<table>` لوحدها مش بتعمل حاجة → لازم معاها `<tr>` + `<td>`. 
      1. - `colspan` و `rowspan` (دمج خلايا). ← _سؤال مهم بيتكرر_.  
    - **`colspan`**: Makes a cell span across multiple **columns**.
    -  **`rowspan`**: Makes a cell span across multiple **rows**.
  #EX  for colspan 
- `<table border="1">`
        `<tr>`
            `<th colspan="2">Full Name</th>`
        `</tr>`
        `<tr>`
            `<td>Ahmed</td>`
            `<td>Ali</td>`
        `</tr>`
    `</table>`

#ex for rowspan 
`<table border="1">`
  `<tr>`
    `<th rowspan="2">Name</th>`
    `<td>Ahmed</td>`
  `</tr>`
  `<tr>`
    `<td>Ali</td>`
  `</tr>`
`</table>`   
output =>  ![[Pasted image 20250826070807.png]]

__________
Span => inline element => مالهوش اي تنسيق خالص اكني بكتب كلمة عادية من غير اي تاج 
اقدر استخدم الكلام الي فيها ك element منفصل في paragraph عشان اقدر اعمل فيها الي عايزو بقا في ال CSS مثلا 

- Span Tag
Span is also a container used for other HTML elements
Inline Element (takes width as per size)
_________
**DIV**  => أكثر عنصر بيبقي موجود في الكود تقريبا , as a Container for elements 
يعني لما يبقي عندي كلام كتير ده مش دورة ده دور ال tag paragraph تشيلة لكن هو بقا بيحتوي اكثر من tag او element مع بعض ف block واحد اكنهم مرتبطين ببعض او ليهم علاقة ببعض 
ف انا مثلا عايز ادي مجمعة عناصر ليها علاقة ببعض background معين او اي CSS فهنا بيجي دور بقا ال div انو يحتويهم ف من خلاله اقدر اتحكم فيهم كلهم بسهوله 
#EX 
`<div class="Romantic">`
        `<div>`
            `<h3>Book title</h3>`
            `<p>Description</p>`
            `<span>100$</span>`
        `</div>`
        `<div>`
            `<h3>Book title</h3>`
            `<p>Description</p>`
            `<span>100$</span>`
        `</div>`
    `</div>`
هنا عادي بيبنلي ان عادي يبقي في div جوا div عادي 

______________

Entities => دورة اني بستخدم عشان لو عايز اطبع كلمة هي عبارة عن tag 
يعني مثلا عايز كلمة `<p>` تتطبع زي ماهي كده مايعتبرهاش tag فهنا يجي دور ال entity بقا 
كل كلمة هي بيبقي ليها اختصار كدة يعني مثلا علامة اصغر من ;lt& بتتكتب كدا و اكبر بدل ال l هتبقي g زي دول بقا 
![[Pasted image 20250828051117.png]]
فهما بيبداو ب & والنهاية دايما ; 
    `<p>My name &lt;p&gt;</p>`
    في دي عابرة عن كدا ![[Pasted image 20250828051324.png]]
    ف اي علامات بقا الاختصارات بتاعتها دي تسمي entity باختصار يعني كدا 
    الـ **entity** هي رموز خاصة في HTML بتمثل حروف أو علامات مش هينفع نكتبها عادي في الكود (زي `<` أو `>`).  - بنستخدمها عشان المتصفح يميز إن دي نصوص عادية مش Tags.
    “For example: `&lt;` for `<`, `&gt;` for `>`, `&amp;` for `&`, `&copy;` for ©.”


_____________

Semantics العناصر المنطقية 
هو في مشكلة ان في div كتير بيبقوا جوا بعض وبيقي الموضوع مش logic ف هما بقا عملولنا tags تعبر عن الحاجة بشكل منطقي مابقاش بتعامل مع كله يبقي div يعني مثلا في الاول اول حاجة خالص ف الموقع هنحط ايه 
Header => 
    `<header>Header of website</header>`
 بس طبعا ده يتكتب اول حاجة فف ال header ده بقا فيه navigation bar الي بيبقي فيها links 
         `<nav> link - limk - link </nav>` 
         وبعدين محتوي الموقع كله بقا بيتحط ف حاجة اسمها Section 
         `<section>`
    `جواها Sections`
    `<aside>left section in website</aside>`
`</section>`
       
   مثلا بقا جوا section معين عايز اكتب مقال ف بقا عندك tag Article 
       `<article></article>`
       وفي الاخر خالص بقا في tag Footer 
           `<footer></footer>`


![[Pasted image 20250828055932.png]]


كل العناصر دي هي عبارة عن block element يعني كل واحدة فيهم بتبقي تحت بعض عادي ك tags يعني وهي عناصر زي ال div خلي بالك هو اختلاف مسميات مش اكثر عشان الموضوع يكون readability اكثر  
فهو div ولكن باسم معبر مش اكثر من هذا 
_____________
##### Audio  خاص اكيد بالصوتيات 
له بردو attribute src ده تحتط فيه ال url بتاع ال audio شبة بالظبط كدا ال image 
ممكن تكتب بقا الurl بتاعك في ال attribute الي قولنا عليه ده وفي بقا اصلا tag source ده بيبقي داخل tag audio بتكتب فيه ال url بتاعك ف الميزة انك بداخل tag audio تقدر انك تكتب اكثر من url باستخدامك اكثر من source tag عشان ال browser يختار الملائم ليها لان ال browser ممكن يكون بي support urls معينين فقط 
#EX 
 <audio src="">

        <source>

        </source>

     <audio src="">

        <source>

        </source>

    </audio>
    
بس بقا لما بردو في ال source اديلو attribute مهم اوي اسمه type ده هو mime type لاي ملف علي الانترنت 
ال mp3 كل ال browsers بتدعمة ماتقلقش 
افرض بقا مثلا ان في browser مش بيدعم ال tag audio اصلا ف هنا الحل اني اكتبلة رسالة بين ال tags ال open & close  زي ايه كدا طيب 
ف حرفيا بقا ال attribute ده مهم جدا الي هو _controls_ ده الي يعتبر اصلا بيظهر ال audio بيظهر ال buttons بتاعتة 
    `<audio controls>`
    في بردو attribute autoplay ده بقا بيخلي الملف الصوتي يشتغل علطول اول ما افتح ال page 
    الميزة دي تشتغل فقط علي edge 
   في attribute loop دة لما يخلص الملف الصوتي يعيد من الاول مش يقف خالص 
       `<audio controls autoplay loop>`
       وفي بردو muted دي تخلي الصوت صامت في الاول بس لكني اقدر اغيرها بايدي عادي 

_____________

### Video => يعتبر شبة ال audio في حاجات كتير 
زي بردو حوار ال src وال Url ده 
`<video src="">`
    `<source>`
    `</video>`

#EX  `<video src="">`
        `<source src="Media/Chat.wmv" type="video/wmv">`
        `<source src="Media/Chat.mp4" type="video/mp4">`
    `</video>`
   وال mp4 اكثر حاجة مدعوة في ال browsers 
   وبردو زي ال audio الي بيظهر ال video اصلا _attribute controls_ 
       `<video controls>` 
       في هنا attributes width & height تتحكم في حجم الفيديو 
       في بردو attribute autoplay 
       وفي بردو attribute loop  وايضا بردو في ال muted في اول ما تبدأ الصوت بيبقي معمولة mute 
       في بقا بردو هنا اختلاف بقا attributes زيادة ايه بقا هما 
       زي مثلا ال poster ده بتحط فيه امتداد لصورة مثلا عقبال ما الفيديو يحمل او الشخص يفتح الفيديو اصلا 
           `<video controls width="600" height="400" poster="images/download (3).jpeg">`
       في بقا element بداخل الفيديو ده اسمه ايه بقا track ده خاص بايه اصلا 
       ده خاص بانك بتحط ملف خاص بالترجمة وتحط كمان نوعة ايه وعادي اقدر احط اكثر من ترجمة الامتداد بتاع الملف بيبقي vtt video text track وله attribute kind دي بقا بتحدد نوع الملف ده ايه خاص بالترجمة او الناس الاصم او الكفيفة كدا بقا 
       وفي بردو بتحدد ال srclang نوعة ايه en ولا arabic كدا بقا 
       وفي label لل srclang 
       ![[Pasted image 20250828082414.png]]

__________
##### form  => element Or Tag لملي بيانات وارسالها او حفظها 
هي عبارة عن Container لمجموعة inputs عايزهم يبعتوا مرة واحدة او مجموعة data لل DB مثلا  
مهمة جدا ها 
`<form>`   تقدر تكتب فيها اي تاج او عنصر انت عايزو ايضا 
 `<input>` // ده حقل بتكتب فيه الكلام الي انت عايزو بقا 
`</form>`
عنصر ال input هو Inline block ومالوش close tag ولو حطيت واحد تحتية بيجي الي بعده تحتية شبة بردو ال span لو كتبت اكثر من span تحت بعض عشان هو inline ف القيم بردو تبقي جمب بعض 
في بقا attribute _type_ ده مهم جدا بحدد نوع الحقل بتاعي text or password or email or num كدا بقا 
في بقا element lable ده مهم جدا لانه بيوصف ال input الي انت حاطة هو input لايه او هنا المفروض ادخل Values ايه فيه 
يبقي هو بي describe input هو عبارة عن ايه  
في بقا بردو input خاص بارسال البيانات ال type بتاعة بيساوي submit 
______


##### another Attributes in Form 
- action => 
هو مخصوص انه بيحتفظ بال data الي خدتها من ال user في ال form ويرسلها لل url عشان يخدها وي Handle بقا ال data دي ثم يبعتها لل data base 
طب لو انا ماكتبتش اي حاجة خالص في ال attribute ده بيبعت ال data علي نفس الصفحة الي انا فيها وده بردو اني لو ما استعملتش ال action اصلا ده ال default 
ازاي بقا ببعت كل input بقا لل db عشان يخزنها هو يعرفها ازاي عن طريق ال بقا ايه 
attribute name => 
            `<input required type="text" placeholder="Enter Full Name"  name="UserName">`
            ف ال name ده بقا بيظهر في ال query string لو ال method =get وده اصلا برددو ال default وبيظهر ال value لكل name في input معين 
	  طرق بقا ارسال البيناتات دي ليها طريقتين get & post ودي ب attribute _method_ في ال get البيانات ترسل في ال header وفي ال post البيانات ترسل في ال form data 
	  ال attribute value input ده بيبقي القيمة  الفعلية الي بتتعبت لل DB 
	  ال name يعتبر ال key يعني عشان ابقي عارف مثلا الحاجة دي هخزنها فين ف انهو column في ال table ده مثلا 
_________
Types of input 
1. hidden => ليه يبقي ممكن اعمل input hidden 
        `<input type="hidden">`
  عشان ممكن بجيب ال id مثلا بتاعك ف عايز ارسله مع البيانات ف مش عايز تشوفه او يبقي بداخلة كود تشفير مثلا ف كل دول طبعا بيبقوا  مخزنين في attribute value لكن ده مش security خلي بالك هو بس عشان مش عايز اظهرهولك عشان ماتعدلش فيه مش اكثر يعني 
  هو input بيتبعت مع البيانات بتاعتك وال User مش لازم يشوفه 
  2. Reset 
  3. ده attribute بيعمل reset for all input in form  ما عدا طبعا الي ليه Value 
  هي باختصار بتفضي كل ال form وابدأ من الاول كدا 
  4. في color ده نوع ايضا من ال Input ولكن ده بقا باختار بيه اللون الي عايزو ويترسل ك hexa code للون 
  5. attribute range => ده بقا نوع ايضا من ال input 
    وبيقبل معاه ايضا attributes min & max عشان يقي اخلي ال user يعني يختار من range معين وفي attribute اخر كويس اسمه step ده بقا خاص بالنطة بتاعت ال range بكام 1 ولا 5 ولا 10 شوف بقا الي انت عايزو 
            `<input type="range" name="range" min="0" max="100" step="5">` 
            والاحسن بردو اديلو attribute value عشان يبقي عارف هيبدأ منين ك default من صفر ولا 50 ولا كام 

6. attribute type for input number 
ده بردو اقدر اتحكم في ال min & max بتاعة وهو مابيقبلش غير ارقام فقط وفي بردو step اني كل ما اضغط علي السهم يعني يزيد بقد ايه وخلي بالك مدام انا محدد range معين لو غيرت فيه بايدي مش هيقبله لما اجي اكتب اكثر او اقل وايضا في حاجة اخري مخلي ال step ب 5 فلو كتبت 5 او 10 او 15 هيتقبل عادي لكن مثلا 13 مش هيتقبل بردو لانه مش step صح 
- attribute readonly 
- ده بيتحط لما ال input اخليه انه ماينفعش يتغير او اغيره يعني للقراءة فقط بس هو الافضل طبعا يبقي له value يعني attribute  value يبقي يحتوي علي قيمة 
- attribute disabled 
د بقا شبة readonly  ولكن بقا مش بيتبعت لما ال form يتعملها save لا هو اتبعت اول مرة بس وبعدها خلاص ماقدرش ولا اعدل عليه ولا هو يتبعت لل server او مع ال data بتاعت ال form بشكل عام يعني في ال form 
- attribute autofocus 
ده بقا بيخلي اول ما افتح ال page or form ي focus علي input معين اني خلاص اهو هكتب فيه علطول مش لسه هروح اضغط بالماوس والافضل يكون ده علي اول input في ال form 

#EX Readonly
            `<input required type="text" placeholder="Enter Full Name" name="UserName" value='Hassan' readonly>`
- disabled 
            `<input required type="email" placeholder="Enter your Email" value="Hassan@gmail.com" name="Email" disabled>`
- autofocus
            `<input required type="password" placeholder="Enter your password" name="Pass" autofocus>`
 - attribute minlength & maxlength =>
 الي هما الشخص وهو بيكتب لازم مثلا علي input password انه اقل حاجة يكتب عدد char معين و max char معين انا بحددهم 
             `<input required type="password" placeholder="Enter your password" name="Pass" autofocus minlength="10" maxlength="20">`
             وهنا ال max length هيوقفة اصلا مش هيقدر يكمل كتابة عن 20 char هنا 
             وهما ال 2 كويسين في حوار ال validation 

- Type input Radio => choose one form set 
زي مثلا بقولك انت بتعيش في انهو بلد ف اكيد هيعرضلك مثلا 5 بلاد وهتختار واحد منهم فقط هي دي فكرتها بقا 
اول ملحوظة كدا وانا بعمل radio button ف اكيد هعملة label عشان ابقي عارف ده ايه ف لازم يكون بعد ال input بقا في الحالة دي مش بعده ها 
في بقا attribute مع ال Type الخاص بقا بال radio button input وهو checked بيبقي مخلي واحدم من الاختيارات دول معمول عليه checked يعني by default 
#EX 
`<div>`

            `<input type="radio" name="OS" value="Windows" checked>`

            `<label>Windows</label>` for input title

        `</div>`

-  في حاجة مهمة بقا وهي ربط ال label with input الخاص بيه دي حاجة مهمة جدا في اي نوع من انواع ال input type 
بواسطة attributes Id & for دول الي بيربطوا input معين ب label معين 
#Another_EX 
 `<input id="win" type="radio" name="OS" value="Windows" checked>`
            `<label for="win">Windows</label>`
            خلي بالك ها ان ال id عند ال input وال for عند ال label ماينفعش العكس 
            مهم ايضا ان ال id ماينفعش يتكرر في الصفحة ها ينجم 
- attribute checkbox => choose multi value form set 
- يعني بختار اكثر من حاجة واحد او اكثر من مجموعة حاجات زي مثلا اقول انا بعرف لغات برمجة كذا وكذا وكذا زي الي فوق بالظبط وايضا كويس انك تعمل معاها id & for وايضا فيها attribute ال checked 
#EX 
`<div>`

            `<input type="checkbox" name="OS" value="Mac">`

            `<label>Mac</label>`

        `</div>`
_______
#### Select
لما يبقي عندي options كتير ف عايزك تختار حاجة منهم وبتيجي مع ال enum كتير جدا خلي بالك بردو جوا tag ال select بحدد ال options ب tag option وبيبقي في attribute في ال option value للقيمة الي هتتخزن وتتبعت مثلا لل data base عشان تتخزن 
`<select id="book" name="book">`

            `<option value="1">book 1</option>`

            `<option value="2">book 2</option>`

            `<option value="3">book 3</option>`

            `<option value="4">book 4</option>`

            `<option value="5">book 5</option>`

        `</select>`
يبقي انا ببعت ال value ها مش ال text الي بيكتب بين ال tag option ممكن كمان اقسم ال option دول ل options group يبقي كل مجموعة option ليهم علاقة ببعض مع بعض وده بيتعمل باني بحط tag option group تحتوي مجموعة من ال options وفي بردو attribute label داخل tag option group تحددلي اسم ال group ده ايه 
![[Pasted image 20250830085022.png]]
`<select id="book" name="book">`

            `<optgroup label="Romantic">`

                `<option value="1">book 1</option>`

                `<option value="2">book 2</option>`

                `<option value="3">book 3</option>`

            `</optgroup>`

            `<optgroup label="Policy">`

                `<option value="4">book 4</option>`

                `<option value="5">book 5</option>`

                `<option value="6">book 6</option>`

            `</optgroup>`

        `</select>`
في attribute multiple ده بيخلي اقدر اختار اكثر من option موجود ال attribute ده بداخل ال tag select 
        `<select id="book" name="book" multiple>`
        في attribute اخر بقا ده في option ال selected ان يبقي ظاهرلي واحدة من هي ال default في الاول يعني 
	                        `<option value="4" selected>book 4</option>`
- textarea tag => this input also 
هو نوع من انواع ال input بردو الي بتاخد قيمة من ال user وهي ليها close tag 
        `<textarea name="Any" rows="10" cols="30" ></textarea>`
        مكان كبير كدا بكتب فيه زي مثلا لو عايز حد يكتب paragraph 
        وفي palceholder بردو ها 
        وفي بقا 2 attributes مهمين مع ال tag دي وهما ال row & cols دول يتحكموا في الحجم بتاعها طول و عرض بس دي مش الطريقة السليمة لتنسيقها يعني هو بال CSS افضل اكيد يعني ب property الطول والعرض  
__________
##### type for input file 
ده بستخدم لما ابقي عايز ارفع اي نوع file سواء بقا video or image or file كدا بقا 
- input search ده خاص بال label for search 
وبيبقي فيه علامة غلط كدا ب reset كل ال text الي كتبتة 
![[Pasted image 20250830092121.png]]
في بقا بردو Input اخر اسمه url ده بقا بيقبل link فقط في ال text لو كتبتلة text عادي مش هيقبلة 

- type input date 
ده مهم جدا تختار فيه بقا اليوم والسنة والشهر وكدا  
في بردو input type month ده بيبقي خاص فقط بالسنين والشهور 
وفي بردو ال time دي خاص فقط بالساعات والدقائق 
`<input type="date">`

        `<input type="month">`

        `<input type="time">`

في attribute in form tag  novalidate
    `<form action="" method="get" novalidate>` 
    بستخدمة في مرحلة ال testing عشان مهم لو عايز ابعت ال from من غير ما يقولي كل شوية دخل input معين صح وكدا 
    ايضا في attribute اخر وهو target ="blank" ده يخليك لما تبعت ال data تفتح ال form في tap جديدة في ال browser 
    في data list دي بقا الفرق بينها وبين ال select انها بتديني ميزة ال search وبيبقي في ال tag بتاعتها بردو في tags options يبقي لو في كتير جدا من ال options في احسن عشان بيبقي فيها حورا ال search ده 
    ____________
 ________________
 Tag q for quote => زي عايز تكتب حكمة كدا 
 ![[Pasted image 20250830094540.png]]
 بتبقي ظاهرة كدا 
         `<q>this is wise word</q>`
         this is inline tag 
         في بقا بداله block quote يبقي حواليه هوامش بقا و border ,margin والكلام ده بقا 
        في tag button بييبقي مع ال JS اكثر حاجة وايضا هو بينفذ action معين اول ما اضغط عليه مش ال best practice اني استخدمة في ال form 
        هو يوديك علي صفحة اخري الحاجات دي بقا يفتح تفاصيل اكثر 
        `<wbr>`  اعملي break line من بعد مكان معين انا احدده 
                `<p>hassasn <wbr> Khaled <wbr> mohmed</p>`
                        `<p> <bdi>السلام</bdi> 2 welcome</p>`
في عنصر ال bdi ده بيعزل الكلمة عن محتوي الصفحة زي لما يحصل تداخل بين الكلام العربي والانجلش ف عشان يبقي مكتوبين زي مانا عايز ف بستخدمها بعزل كلمه عن محتوي الصفحة الطبيعي 

- tag code 
دي خاصة باني لو عايز اكتب كود في الصفحة ف الاحسن اكتبة بداخل هذا ال tag 
- Pre formated text => بيحافظ علي طريقة الكتابة بتاعتك المسافات وال 
New lines 

- Iframe tag => بقدر احط لينك او جزء من صفحة في مكان اخر عن موقعي داخل موقعي بقا 
يعني ممكن بردو تكون في مشروعك انت tag اخري يعني علي الي انت فيها او صفحة اخري بقا اصلا من موقع اخر 
ف الي بيظهر بقا اصلا محتوي مصغر كدا من الصفحة اصلا مش Link يوديني ليها 
- خلي بالك ان في مواقع بتمنع ان يحصلها iframe من موقع اخر وليها width & height 
-         `<iframe src="https://internal.iti.gov.eg/home" width="1000" height="500">ITI</iframe>`
وهو عبارة عن box كدا بيتعرض فيه المحتوي لصفحة اخري او tab اخري لصفحتك 
- يبقي بستخدمة عشان اعرض صفحة ل web page في web page الي انا فيها 

- ممكن اكتب ال value بتاعت اي attribute من غير " " 
__________
Semantic tag => يعني اسم التاح بيعبر عن وظيفتة او محتواه 
يعني كل tag اسمm بيعبر عنه علي عكس الي كان بيحصل زمان ان كل كل حاجة كنت بستخدملها div 


  