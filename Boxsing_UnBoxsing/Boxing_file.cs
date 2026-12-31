
// explain Boxing and un Boxing in data structure  in C#
// Boxing and Unboxing in C# (Data Structure)
// Let's understand Boxing and Unboxing from zero, especially their relationship with ArrayList, Hashtable, List<T>, and Dictionary<TKey, TValue>.

// 1. First: Value Types vs Reference Types
// In C#, data types are divided into two main categories:

// A. Value Types
// These types store their actual values.

// Examples:

// int
// double
// float
// bool
// char
// struct
// int Number = 10;
// double Price = 20.5;

// B. Reference Types
// These types store references to objects.

// Examples:

// class
// string
// array
// object
// List<T>
// Dictionary<TKey, TValue>
// string Name = "Gamal";

// List<int> Numbers = new List<int>();

// 2. What is Boxing?
// English Definition:

// Boxing is the process of converting a Value Type into a Reference Type (object).

// Arabic Translation:

// هي عملية تحويل نوع بيانات من Value Type إلى Reference Type مثل object.

// Example:
int Number = 10;

// Boxing
object Obj = Number;



// What's happening?

// Number is an int (Value Type).
// Obj is an object (Reference Type).
// C# creates an object on the managed heap.
// The value 10 is copied into that object.
// Remember:

// Value Type → Reference Type = Boxing

// 3. What is Unboxing?
// English Definition:

// Unboxing is the process of converting an object back into its original Value Type.

// Arabic Translation:

// هي عملية تحويل البيانات من Reference Type إلى Value Type مرة أخرى.



// Example:
int Number = 10;

// Boxing
object Obj = Number;

// Unboxing
int Result = (int)Obj;

// What's happening?

// Obj contains a boxed integer.
// We cast it back to int.
// The value 10 is copied into Result.
// Remember:

// Reference Type → Value Type = Unboxing

// 4. Boxing and Unboxing with Data Structures
// This is the most important part for your Data Structure course.

// Let's compare ArrayList and List<T>.

// A. ArrayList (Non-Generic)

ArrayList Numbers = new ArrayList();

Numbers.Add(10);  // Boxing
Numbers.Add(20);  // Boxing
Numbers.Add(30);  // Boxing

int Number = (int)Numbers[0]; // Unboxing

// Why does Boxing happen?

// Because ArrayList stores elements as object.

// Therefore:

// When adding an int, C# converts it into object → Boxing.
// When retrieving an int, we convert it back → Unboxing.
// B. List<T> (Generic)

List<int> Numbers = new List<int>();

Numbers.Add(10);
Numbers.Add(20);
Numbers.Add(30);

int Number = Numbers[0];

// Why doesn't Boxing happen?

// Because List<int> is a Generic Collection that works directly with integers.

// It doesn't need to convert integers into objects.

// 5. Comparison Between ArrayList and List<T>
// Feature	ArrayList	List<T>
// Type	Non-Generic	Generic
// Stores	object	Specific Type T
// Boxing	Yes, with Value Types	No
// Unboxing	Yes, with Value Types	No
// Type Safety	No	Yes
// Performance	Usually slower for value types	Usually faster
// Modern Usage	Legacy code	Modern code
// 6. Example: Hashtable vs Dictionary
// The same concept applies here.

// Hashtable
Hashtable Students = new Hashtable();

Students.Add(1, "Gamal");
Students.Add(2, "Ahmed");

int ID = (int)Students[1];

// Here:

// Key 1 is an integer converted into object → Boxing.
// Retrieving the key as int requires casting → Unboxing.
// Dictionary


Dictionary<int, string> Students =
    new Dictionary<int, string>();

Students.Add(1, "Gamal");
Students.Add(2, "Ahmed");


int ID = 1;
string Name = Students[ID];



// Here:

// No Boxing.
// No Unboxing.
// Type Safety is guaranteed by Generic Types.
// 7. Why are Boxing and Unboxing important?
// There are two main reasons:

// 1. Performance

// Boxing and Unboxing introduce additional operations and can cause extra memory allocations.

// 2. Type Safety

// Using Generic Collections helps prevent invalid data types and unnecessary casting.






