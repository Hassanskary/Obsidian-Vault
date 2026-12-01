## 1. الفورم Attributes

**Q:** إزاي بعمل Form؟ وإيه أهم الـ attributes بتاعتها؟  
**A (عربي):** الفورم بنعملها بعنصر `<form>`. أهم الـ attributes:

- `action` → بتحدد الـ URL اللي هيتبعت له البيانات.
-هي بتحدد ايه ال url الي هبعتلة ال data  ده خلي بالك attribute ها 
    
- `method` → بتحدد طريقة إرسال البيانات (GET أو POST).
ده attribute اخر بقا خاص بايه بقا ده طريقة ارسال البيانات بانهو method يعني 
    
- `name` → اسم الفورم.
    
- `id` → لتحديد الفورم بالـ CSS أو JavaScript.
هنا عشان ابقي عارف هعمل style لايه بقا وكدا 
    
- `enctype` → نوع ترميز البيانات لما تبعت فايلات (زي `multipart/form-data`).
ده مهم اوي خلي بالك لانه خاص بالفيلات الي هتتعبت زي الصور والفيديوهات وال audio 

**A (English):**  
We create a form using the `<form>` element. Main attributes are:

- `action` → specifies where the data will be sent.
    
- `method` → specifies how the data will be sent (GET or POST).
    
- `name`, `id` → identify the form.
    
- `enctype` → specifies encoding type when uploading files.
    

---

## ✅ 2. أنواع الـ Input Types

**Q:** إيه أنواع الـ input في HTML؟  
**A (عربي):** عندنا أنواع كتير زي:

- `text`, `password`, `email`, `number`, `date`, `radio`, `checkbox`, `file`, `submit`, `reset`, `button`, `hidden`, `color`, `url`, `range`.
    

**A (English):** Input types include:  
`text`, `password`, `email`, `number`, `date`, `radio`, `checkbox`, `file`, `submit`, `reset`, `button`, `hidden`, `color`, `url`, `range`.

---

## ✅ 3. الفرق بين Action و Method

**Q:** إيه الفرق بين `action` و `method`؟  
**A (عربي):**

- `action`: المكان اللي الفورم هتبعت البيانات ليه (الـ URL).
خاص بال url الي انا محددة الي هبعت عليه ال data فانا اكيد هنا هبقي محدد مكان معين زي كدا ال controller + action in mvc عشان ابقي عارف ان ال data دي راحت لمكام معين 
    
- `method`: الطريقة اللي الفورم هتبعت بيها البيانات (GET أو POST).
    دي الطريقة الي هبعت بيها ال data دي للمكان ال Url الي حددتة خلاص 

**A (English):**

- `action`: URL where the form data will be sent.
    
- `method`: HTTP method used to send data (GET or POST).
    

---

## ✅ 4. DOCTYPE

**Q:** إيه هو الـ DOCTYPE؟  
**A (عربي):** هو تعريف بيوضح للمتصفح أي نسخة من HTML مستخدمة. في HTML5 نكتب: `<!DOCTYPE html>`.  
**A (English):** DOCTYPE tells the browser which version of HTML is used. In HTML5 it is: `<!DOCTYPE html>`.

---

## ✅ 5. Block vs Inline Elements

**Q:** الفرق بين Block و Inline elements؟  
**A (عربي):**

- Block → بياخد العرض كله، ويبدأ في سطر جديد (زي `<div>`, `<p>`, `<h1>`).
    
- Inline → بياخد على قد المحتوى، ويفضل في نفس السطر (زي `<span>`, `<a>`, `<strong>`).
- input بردو 
    

**A (English):**

- Block elements take full width and start on a new line (e.g., `<div>`, `<p>`).
    
- Inline elements take only as much width as needed and stay in line (e.g., `<span>`, `<a>`).
    

---

## ✅ 6. GET vs POST

**Q:** إيه الفرق بين GET و POST؟ وأنهي أكثر أمان؟  
**A (عربي):**

- GET → البيانات بتظهر في الـ URL، أسرع لكن مش آمن للبيانات الحساسة.
    
- POST → البيانات بتتبعت في الـ body، أكثر أمان ومناسب للـ login أو الفورم الكبيرة.

**A (English):**

- GET → sends data in the URL, faster but less secure.
    
- POST → sends data in the request body, more secure and used for sensitive data like passwords.
    

---

## ✅ 7. ALT في صورة

**Q:** إيه هو الـ `alt` attribute في `<img>`؟  
**A (عربي):** `alt` بيعرض نص بديل لو الصورة مش ظهرت، وكمان بيساعد في الـ accessibility ومحركات البحث.  
**A (English):** `alt` provides alternative text if the image fails to load, improves accessibility, and helps SEO.

---

## ✅ 8. Semantic Elements

**Q:** يعني إيه Semantic Elements؟  
**A (عربي):** عناصر ليها معنى واضح بيوضح دورها في الصفحة زي `<header>`, `<footer>`, `<article>`, `<section>`.  
**A (English):** Semantic elements clearly describe their meaning, like `<header>`, `<footer>`, `<article>`, `<section>`.

---

## ✅ 9. iframe

**Q:** بنستخدم الـ iframe في إيه؟  
**A (عربي):** بنستخدمه عشان نعرض صفحة ويب جوا صفحة تانية (زي تضمين فيديو يوتيوب أو Google Maps).  
**A (English):** Iframe is used to embed another webpage inside the current one (e.g., YouTube video, Google Maps).

---

## ✅ 10. الفرق بين div و span

**Q:** إيه الفرق بين `<div>` و `<span>`؟  
**A (عربي):**

- `<div>` → عنصر Block يستخدم للتجميع والتقسيم.
    
- `<span>` → عنصر Inline يستخدم لتنسيق جزء صغير من النص.
    

**A (English):**

- `<div>` is a block-level container used for grouping.
    
- `<span>` is an inline container used for styling small parts of text.
    

---

## ✅ 11. إزاي أضيف Style في HTML؟

**Q:** إزاي أضيف CSS في HTML؟  
**A (عربي):** عندنا 3 طرق:

1. **Inline CSS** → باستخدام `style` جوه العنصر.
    
2. **Internal CSS** → داخل `<style>` جوه `<head>`.
    
3. **External CSS** → باستخدام ملف خارجي ونربطه بـ `<link>`.
    

**A (English):** Three ways:

1. Inline CSS (using `style` attribute).
    
2. Internal CSS (inside `<style>` in `<head>`).
    
3. External CSS (using `<link>` to an external file).
    

---
