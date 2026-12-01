## 🔹 1. الفرق بين **inline** و **block**

- **inline**: العنصر يظهر في نفس السطر مع العناصر الأخرى، لا يقبل width/height، يأخذ فقط المساحة المطلوبة للمحتوى.
    
- **block**: يبدأ بسطر جديد تلقائيًا، ويأخذ العرض بالكامل (إلا لو غيرت الـ width).
    

👉 **Answer (EN):**

- Inline → stays in the same line, no width/height.
    
- Block → starts on a new line, takes full width.
    

---

## 🔹 2. الفرق بين **display: none** و **visibility: hidden**

- **display: none**: يخفي العنصر تمامًا، كأنه مش موجود في الصفحة (لا يحتجز مساحة).
    
- **visibility: hidden**: يخفي العنصر لكن يظل حاجز مكانه في الصفحة.

👉 **Answer (EN):**

- display: none → element removed from layout.
    
- visibility: hidden → element hidden but still takes space.
    

---

## 🔹 3. "فين اقدر أكتب CSS؟" 

1. **Inline CSS** → في العنصر نفسه باستخدام `style=""`.
    
2. **Internal CSS** → داخل `<style>` في نفس ملف الـ HTML.
    
3. **External CSS** → ملف CSS خارجي نربطه باستخدام `<link>`.
    

---

## 🔹 4. ما هو الـ **box-sizing**؟ وما الفرق بين **content-box** و **border-box**؟

- **box-sizing**: خاصية تحدد كيف يتم حساب عرض وارتفاع العنصر.
    
- **content-box (default)**: الـ width/height تطبق على المحتوى فقط (المساحة تزيد لو أضفت padding/border).
    
- **border-box**: الـ width/height تشمل المحتوى + padding + border (أكثر دقة للتحكم بالتصميم).
    

👉 **Answer (EN):**

- content-box → width = content only.
    
- border-box → width = content + padding + border.
    

---

## 🔹 5. الفرق بين **margin** و **padding** 

- **margin**: المسافة الخارجية (خارج حدود العنصر).
    
- **padding**: المسافة الداخلية (بين المحتوى وحدود العنصر).
    

👉 **Mnemonic:** _Margin = Outside, Padding = Inside_.

---

## 🔹 6. أولوية التنفيذ لو عندنا `<p>` بعنده class و id و inline style؟

الأولوية في CSS كالآتي:

1. **Inline style** (أعلى أولوية).
    
2. **ID selector** (`#id`).
    
3. **Class selector** (`.class`).
    
4. **Element selector** (`p`).
    
5. **Browser default styles** (الأقل).
    

👉 **Answer (EN):**

- Order of priority: Inline style > ID > Class > Element.
### 1. ما الفرق بين **relative, absolute, fixed, sticky** في الـ position؟

- **relative**: العنصر يتحرك بالنسبة لمكانه الطبيعي.\

    بيتحرك بناء علي المكان الي انا فيه 
- **absolute**: العنصر يتموضع بالنسبة لأقرب أب لديه `position` غير `static`.
    يتحرك لاقرب اب الي هو ال element ألي جواه يعني
- **fixed**: العنصر يظل ثابتًا في مكانه حتى لو عملت scroll.
    
- **sticky**: مزيج بين relative و fixed (يتحرك مع الصفحة لحد ما يوصل لنقطة معينة ويقف).
 

### 2. ما الفرق بين **inline, block, inline-block**؟

- **inline**: يظهر في نفس السطر مع العناصر الأخرى، لا يقبل width/height.
    
- **block**: يبدأ في سطر جديد، ويأخذ العرض كامل تلقائيًا.
    
- **inline-block**: مثل inline لكن يقبل width/height.
    

👉 **Answer (EN):**

- inline → no new line, no width/height.
    
- block → takes full width, new line.
    
- inline-block → stays inline but accepts width & height.
    

---

### 3. ما الفرق بين **relative units** و **absolute units**؟

- **absolute units**: مثل px, cm → ثابتة لا تتغير.  

- **relative units**: مثل %, em, rem, vh, vw → تعتمد على حجم عنصر آخر أو حجم الشاشة.
- علي parent 
    

---

### 4. ما الفرق بين **em** و **rem**؟

- **em**: يعتمد على حجم الخط للـ parent element.
    
- **rem**: يعتمد على حجم الخط للـ root (عادة الـ html).
    

👉 **Answer (EN):**

- em → relative to parent’s font-size.
    
- rem → relative to root’s font-size.
    

---

### 5. ما الفرق بين **id** و **class** في CSS؟

- **id**: فريد (unique) يستخدم لعنصر واحد.
    
- **class**: يُستخدم لأكثر من عنصر.
    

👉 **Answer (EN):**

- id → unique, one element only (`#id`).
    
- class → reusable, multiple elements (`.class`).

### 6. ما هو **z-index**؟

- يتحكم في ترتيب العناصر فوق بعضها (stack order).
    
- القيمة الأعلى تظهر فوق.


👉 **Answer (EN):**

- z-index determines the stacking order of elements. Higher values are on top.
    

---

### 7. ما الفرق بين **relative path** و **absolute path** في CSS؟

- **relative path**: يبدأ من مكان الملف الحالي (مثل `images/pic.jpg`).
    
- **absolute path**: يبدأ من الجذر أو من الـ domain (مثل `/assets/img/pic.jpg` أو `http://...`).

### 9. ما الفرق بين **relative length units** مثل `% , em, rem, vh, vw`؟

- `%`: نسبة من العنصر الأب.
    
- `em`: نسبة لحجم خط الأب.
    
- `rem`: نسبة لحجم خط الـ root.
    
- `vh/vw`: نسبة من طول أو عرض شاشة العرض.

### 10. ما هو الفرق بين **flexbox** و **grid**؟

- **flexbox**: مفيد لمحاذاة العناصر في اتجاه واحد (row أو column).
    
- **grid**: أقوى في عمل layout ثنائي الأبعاد (rows & columns معًا).
    

👉 **Answer (EN):**

- Flexbox → one-dimensional layout.
    
- Grid → two-dimensional layout.

### 9. ما الفرق بين **transition** و **animation**؟

- transition: يحدث عند تغيير حالة معينة (مثلاً hover).
state form stautus of stusts 

- animation: يحدث تلقائيًا (باستخدام keyframes) بدون الحاجة لتغيير حالة

