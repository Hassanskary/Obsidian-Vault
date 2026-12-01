## **algorithm** is a step-by-step set of instructions designed to perform a specific task or solve a particular problem.
> **الخوارزمية** هي مجموعة خطوات مرتبة ومنطقية لحل مشكلة أو تنفيذ مهمة معينة.
>**Brute Force Algorithm** tries **all possible solutions** until it finds the correct one.
>Trying all possible passwords until the correct one is found.
>- **Complexity:** Very bad — often `O(n!)` or `O(2^n)`.

##  **Recursive Algorithm** => A recursive algorithm solves a problem by **calling itself** with smaller inputs until it reaches a base case. 
الخوارزمية التكرارية بتحل المشكلة عن طريق **استدعاء نفسها** بمدخلات أصغر لحد ما توصل لحالة أساسية.
في المسائل اللي بتتكرر بشكل طبيعي (factorial, Fibonacci, tree traversal).
- **Complexity:** Depends — sometimes bad if not optimized (`O(2^n)` without memoization).


##  **Divide and Conquer Algorithm** It divides the problem into **smaller subproblems**, solves them separately, and combines the results.
بتقسم المشكلة إلى **مشاكل فرعية أصغر**، بتحل كل واحدة لوحدها، وبعدين تدمج النتائج. 
Sorting (Merge Sort, Quick Sort), Binary Search.  
- **Complexity:** Often `O(n log n)` for sorting, `O(log n)` for searching.
## **Greedy Algorithm** Makes the **locally optimal choice** at each step, hoping to reach the global optimum.
بتاخد **أفضل اختيار محلي** في كل خطوة على أمل توصل للحل الأمثل النهائي. 
Minimum Spanning Tree (Prim, Kruskal), Dijkstra’s for shortest path.

##  **Dynamic Programming (DP)** Solves complex problems by **breaking them into overlapping subproblems** and storing results to avoid recomputation. 
بتحل المشاكل المعقدة عن طريق **تقسيمها لمشاكل فرعية متكررة** وتخزين النتائج عشان متحسبهاش تاني.
Problems with **overlapping subproblems** & **optimal substructure** (Knapsack, Fibonacci with memoization).
- **Complexity:** Often `O(n)` or `O(n*m)` depending on dimensions.
##  **Backtracking Algorithm** Tries possible solutions and **backtracks** when a path fails, exploring other options.
بتجرب حلول ممكنة ولو مسار فشل **ترجع خطوة للخلف** وتجرب طريق تاني.
Sudoku, N-Queens, pathfinding in mazes.
- **Complexity:** Often exponential in worst case, but faster with pruning.

Brute Force → Naive Recursion → Backtracking → Divide & Conquer → Greedy → Dynamic Programming من الاسوأ للاحسن 

##  **Breadth-First Search (BFS)** BFS explores a graph level by level, visiting all neighbors before moving deeper.
- إيجاد جميع العقد على مسافة معينة من العقدة الأصلية.  
    **Complexity:**
    
- Time: `O(V + E)` (V = vertices, E = edges)
    
- Space: `O(V)`
##  **Depth-First Search (DFS)** DFS explores as far as possible along each branch before backtracking. 
- الكشف عن الدورات (cycles) في الرسوم البيانية.
    
- البحث في المتاهات، واختبار الاتصال بين العقد.  
    **Complexity:**
    
- Time: `O(V + E)`
    
- Space: `O(V)`
##  **Dijkstra’s Algorithm**  Finds the shortest path from a starting node to all other nodes in a weighted graph (non-negative weights). 
خوارزمية **ديكسترا** بتلاقي أقصر مسار من نقطة بداية لباقي النقاط في رسم بياني ذو أوزان موجبة فقط.
شبكات الطرق، مسارات التوصيل، أنظمة GPS.
- **Complexity:**
    
- Using priority queue (min-heap): `O((V + E) log V)`
    
- Without heap: `O(V^2)`
##  **Bellman-Ford Algorithm** Finds shortest paths even with negative weights, but slower than Dijkstra.
خوارزمية **بيلمان-فورد** بتلاقي أقصر المسارات حتى لو فيه أوزان سالبة، لكنها أبطأ من ديكسترا.
- لما يكون فيه أوزان سالبة.  
    **Complexity:**
    
- Time: `O(V * E)`
##  **A* Search Algorithm** An informed search algorithm that uses heuristics to find the shortest path faster than Dijkstra.
- ألعاب الفيديو، الروبوتات، أنظمة الملاحة.  
    **Complexity:**
    
- Best case: close to `O(E)`
    
- Worst case: similar to Dijkstra.
_____________________
![[Algo.jpg]]

##  **Bubble Sort**  repeatedly swaps adjacent elements if they are in the wrong order Repeats until the list is sorted.
بيبدل بين العناصر المتجاورة لو ترتيبهم غلط، ويكرر ده لحد ما كل العناصر تبقى مظبوطة.  
**Use case:**
- للتعليم والفهم فقط، مش عملي مع بيانات كبيرة.  
    **Complexity:**
    
- Best: `O(n)` (لو تقريبًا مترتب)
    
- Average: `O(n^2)`
    
- Worst: `O(n^2)`

## **Selection Sort**  repeatedly finds the minimum element and places it at the beginning.
**الترتيب بالاختيار** بيختار العنصر الأصغر ويبدله في مكانه الصحيح، ويكرر العملية.
- كويس مع البيانات الصغيرة، بسيط وسهل يتفهم.  
    **Complexity:**
    
- Best: `O(n^2)`
    
- Average: `O(n^2)`
    
- Worst: `O(n^2)`
##  **Insertion Sort** builds the sorted array one item at a time, inserting each element into its correct position.
بيرتب العناصر بإدخال كل عنصر في مكانه الصحيح في الجزء المترتب.
**Use case:**
- ممتاز لو البيانات صغيرة أو شبه مترتبة.  
    **Complexity:**
    
- Best: `O(n)`
    
- Average: `O(n^2)`
    
- Worst: `O(n^2)`
##  **Merge Sort** (Divide and Conquer) splits the array into halves, sorts them recursively, and merges the sorted halves.
بيقسم المصفوفة لنصين، يرتب كل نص لوحده، وبعدين يدمجهم مع بعض.  
**Use case:**
- **Use case:** sorting large data, stable sorting, external sorting (files).
- مثالي للـ **Linked Lists** وبيشتغل بكفاءة على بيانات كبيرة.  
    **Complexity:**
    
- Best: `O(n log n)`
    
- Average: `O(n log n)`
    
- Worst: `O(n log n)`
##  **Quick Sort** (Divide and Conquer)  picks a pivot, partitions the array around it, and sorts the partitions recursively.
بيختار عنصر (Pivot)، ويقسم العناصر حوله (أصغر على الشمال وأكبر على اليمين)، ويرتب الأجزاء.  
**Use case:**
- أسرع خوارزمية في معظم الحالات العملية.  
    **Complexity:**
    
- Best: `O(n log n)`
    
- Average: `O(n log n)`
    
- Worst: `O(n^2)` (لو الـ pivot سيء كل مرة).
##  **Heap Sort** builds a max-heap and repeatedly extracts the maximum element to build a sorted array.
بيبني شجرة (Heap) ويستخرج العنصر الأكبر كل مرة عشان يرتب.  
**Use case:**
- **Use case:** sorting when you need in-place O(n log n) guarantee.
- لما عايز أداء ثابت وضمان أسوأ حالة كويسة.  
    **Complexity:**
    
- Best: `O(n log n)`
    
- Average: `O(n log n)`
    
- Worst: `O(n log n)`

![[Pasted image 20250816021127.png]]

___________
_______

**O(1) → Constant Time** The algorithm takes the **same amount of time**, no matter the input size.
**Example:** Accessing an array element by index. 

 **O(log n) → Logarithmic Time** The algorithm reduces the problem size **by half (or fraction)** at each step. 
 **Example:** Binary Search. 

 **O(n) → Linear Time** The algorithm’s time grows **proportionally** with input size.
 **Example:** Loop through all array elements.

 **O(n log n) → Linearithmic Time**  The algorithm processes n elements, but each step involves a logarithmic factor. 
 **Example:** Merge Sort, Quick Sort (average case).

 **O(n²) → Quadratic Time** The algorithm’s time grows with the **square** of the input size.
 **Example:** Bubble Sort, Insertion Sort (worst case).

**O(n³) → Cubic Time** The time grows with the **cube** of input size.
**Example:** Floyd-Warshall algorithm (all-pairs shortest paths). 

 **O(2ⁿ) → Exponential Time** The algorithm’s time **doubles** with each additional input element.
 **Example:** Solving recursive Fibonacci without DP, Backtracking in worst cases.

 **O(n!) → Factorial Time**  The algorithm tries **all possible permutations**.
 **Example:** Traveling Salesman Problem (Brute Force). 
 `O(1)` → `O(log n)` → `O(n)` → `O(n log n)` → `O(n²)` → `O(n³)` → `O(2ⁿ)` → `O(n!)` 
 من الاسرع للابطأ 

- **Inorder (Left → Root → Right)** → الجذر (Root) مش أول واحد.
    
- **Preorder (Root → Left → Right)** ✅ → الجذر (Root) هو **أول حاجة** بنزورها.
    
- **Postorder (Left → Right → Root)** → الجذر (Root) آخر حاجة.

- **Big O → Worst Case**
    
- **Big Ω → Best Case**
    
- **Big Θ → Average Case (أو Bound مضبوط)**
	Exist three algorithm Stable in sort => BIM , bubble , insertion , merge 
	كويس مع الباينات الصغيرة فقط => selection 
	كويس مع الباينات الصغير وايضا المرتبة ال Insertion 

---

 
 




