
 أهم أشكال الـ Flowchart
1. Terminal (Start/End)

الشكل: بيضاوي (Oval).

الوظيفة: بداية أو نهاية البرنامج/العملية.

مثال: Start / End.
![[Pasted image 20250820221752.png]]

2. Process (Operation)

الشكل: مستطيل (Rectangle).

الوظيفة: تنفيذ عملية معينة (حسابية أو منطقية).


`int a = 5, b = 3;`
`int sum = a + b; // عملية حسابية (Process)`
![[Pasted image 20250820221848.png]]

3. Decision

الشكل: معين (Diamond).

الوظيفة: شرط (Yes/No أو True/False).

مثال: if (x > 0)?.
`int x = 10;`
`if (x > 0)   // Decision`
    `cout << "Positive\n";`
`else`
    `cout << "Non-Positive\n";`
    
![[Pasted image 20250820221922.png]]

4. Input / Output

الشكل: متوازي الأضلاع (Parallelogram).

الوظيفة: إدخال بيانات أو إخراج نتائج.

مثال: cin >> x; أو cout << result;.

`int n;`
`cout << "Enter a number: "; // Output`
`cin >> n;                   // Input`
![[Pasted image 20250820222002.png]]

5. Connector (On-page)

الشكل: دائرة صغيرة (Circle).

الوظيفة: توصيل أجزاء المخطط في نفس الصفحة.

مثال: لو الرسم كبير ومحتاج توصيلة.
`int x = 0;`
`start:  // Connector داخل الصفحة`
`if (x < 3) {`
    `cout << x << endl;`
    `x++;`
    `goto start; // العودة لنفس المكان`
`}`
![[Pasted image 20250820222047.png]]

6. Connector (Off-page)

الشكل: شكل شبه مضلع أو سهم (Pentagon/Arrow with label).

الوظيفة: توصيل المخطط بين صفحات مختلفة.

7. Preparation (Initialization)

الشكل: سداسي (Hexagon).

الوظيفة: عمليات تهيئة أو إعداد قبل التنفيذ.

مثال: تهيئة عداد في Loop.
`int i = 0;  // تهيئة متغير قبل الدخول في loop`
`while (i < 5) {`
    `cout << i << endl;`
    `i++;`
`}`

![[Pasted image 20250820222144.png]]

8. Document

الشكل: مستطيل بأسفل مموج (Rectangle with wavy base).

الوظيفة: يمثل إخراج أو إدخال في صورة مستند مطبوع.

`#include <fstream>`
`using namespace std;`

`int main() {`
    `ofstream file("report.txt"); // Document`
    `file << "Student Report\nID: 1\nGrade: A\n";`
    `file.close();`
`}`
9. Predefined Process (Function/Procedure)

الشكل: مستطيل بداخله خطين جانبيين.

الوظيفة: استدعاء دالة أو إجراء جاهز.

مثال: Function call.

📊 ملخص رسومي (أشكال + معنى):

Oval → Start / End

Rectangle → Process

Diamond → Decision

Parallelogram → Input / Output

Circle → Connector (داخل الصفحة)

Pentagon → Connector (خارج الصفحة)

Hexagon → Preparation

Wavy Rectangle → Document

Rectangle with double-stripes → Predefined Process


**Q:** Which symbol is used for manual input in a flowchart?
Trapezoid شبة منحرف any manual 
**Q:** Which symbol represents a predefined process or subroutine?
 Rectangle with double sides
**Q:** Which symbol is used for file operations?
 Cylinder and store data 
collection of data => Inverted triangle 

 
 
