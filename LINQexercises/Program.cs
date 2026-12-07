/*
https://pynative.com/csharp-linq-exercises/
just doing these to learn LINQ
*/

void Exercise1()
{
    /*
filter even numbers
*/
    ExDeclare(1);
    List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
    Console.WriteLine("Filtering even numbers");
    List<int> evenNumbers = numbers.Where(n => n % 2 == 0).ToList();
    Console.WriteLine($"Even numbers:\n{string.Join(", ", evenNumbers)}");
}




void Exercise2()
{
    /*Exercise 2: Finding Long Words
Practice Problem: Given a list of words, find all words that have more than 5 characters.
Purpose: This exercise helps you practice filtering a sequence of strings based on a property of each element, in this case, its length.
*/
    ExDeclare(2);
    List<string> words = new List<string> { "cat", "elephant", "dog", "butterfly", "ox", "giraffe" };
    List<string> longWords = words.Where(s => s.Length > 5).ToList();
    Console.WriteLine($"Long words:\n{string.Join(", ", longWords)}");
}


void Exercise3()
{
    /*
Exercise 3: Sorting Names in Reverse
Practice Problem: Given a list of names, sort them in descending alphabetical order.
Purpose: This exercise helps you practice the OrderByDescending() method for sorting a sequence in reverse order using 
the elements’ natural comparison.
*/
    ExDeclare(3);
    List<string> names = new List<string> { "Charlie", "Alice", "Bob", "Eve", "Dave" };
    List<string> reversedNames = names.OrderByDescending(name => name).ToList();
    Console.WriteLine($"Reversed names:\n{string.Join(", ", reversedNames)}");


    //bonus: sort by reversed length
    List<string> reversedLength = names.OrderByDescending(name => name.Length).ToList();
    Console.WriteLine($"Reversed length sorted names:\n{string.Join(", ", reversedLength)}");
}

void Exercise4()
{
    /*
Exercise 4: Finding the Top 3 Unique Numbers
Practice Problem: From an array of integers, select the top 3 highest unique values.
Purpose: This exercise helps you practice chaining multiple LINQ methods together,
 Distinct(), OrderByDescending(), and Take(), to build a multi-step query.
*/
    ExDeclare(4);

    int[] ex4Numbers = new int[] { 50, 20, 50, 80, 80, 10, 30, 90 };

    List<int> topThreeUnique = ex4Numbers.Distinct().OrderByDescending(n => n).Take(3).ToList();

    Console.WriteLine($"Ex4 numbers: {string.Join(", ",ex4Numbers)}");
    Console.WriteLine($"Ex4 top 3 unique entries: {string.Join(", ",topThreeUnique)}");
}

void Exercise5()
{

    /*
Exercise 5: Paginating a Product List
Practice Problem: Given a list of 100 products, skip the first 20 and take the next 10.
Purpose: This exercise helps you practice the Skip-then-Take pattern, the standard way to extract a single page of results from a larger
sequence.
Given Input: A list of 100 products named “Product 1” through “Product 100”
*/
    ExDeclare(5);
    List<string> products = Enumerable.Range(1,100).Select(i => $"Product {i}").ToList();
    Console.WriteLine("skipping first 20, taking next 10 products where format is: product i ");
    List<string> pagedProducts = products.Skip(20).Take(10).ToList();
    Console.WriteLine($"paged products: {string.Join(", ",pagedProducts)}");
}

void Exercise6()
{
    /*
Exercise 6: Finding Fruits Starting with A
Practice Problem: Find all fruits in a string array that start with the letter ‘A’ (case-insensitive).
Purpose: This exercise helps you practice combining Where() with StartsWith() and a case-insensitive 
comparison option, so casing differences don’t affect the match.
*/
    ExDeclare(6);

    string[] fruits = ["apple", "Banana", "Avocado", "cherry", "apricot", "Mango"];

    List<string> aFruits = fruits
        .Where(f => f.StartsWith("a", StringComparison.OrdinalIgnoreCase))
        .ToList();

    Console.WriteLine($"'a' fruits: {string.Join(", ",aFruits)}");
}

void Exercise7()
{
    /*
Exercise 7: Filtering Ages in a Range
Practice Problem: Given a list of employee ages, find all employees between the ages of 25 and 35 (inclusive).

Purpose: This exercise helps you practice combining two conditions inside a single Where() lambda using the logical && operator.
*/
    ExDeclare(7);
    List<int> ages = [ 22, 25, 30, 35, 40, 28, 19, 33 ];

    List<int> filteredAges = ages.Where(a => (a > 24) && (a < 36))
        .Order().ToList();

    Console.WriteLine($"Ages = {string.Join(", ",ages)}\nFiltered ages = {string.Join(", ",filteredAges)}");
}

void Exercise8()
{
    /*Exercise 8: Squaring a List of Numbers
Practice Problem: Take a list of integers and return a list of their squares.
Purpose: This exercise helps you practice the Select() method, 
LINQ's projection operator, used to transform each element of a sequence into a new value.
*/
    ExDeclare(8);

    List<int> ex8Numbers = Enumerable.Range(1,10).ToList();
    List<int> ex8NumbersSquared = ex8Numbers.Select(n => n * n).ToList();
    Console.WriteLine($"Ex8 nums: {string.Join(", ",ex8Numbers)}\nEx8**2 nums: {string.Join(", ", ex8NumbersSquared)}");
}

void Exercise9()
{
    /*Exercise 9: Finding the First Match
Practice Problem: Find the first number in a list that is divisible by 7. Return a default value if none exist.
Purpose: This exercise helps you practice using FirstOrDefault() instead of First(), 
so your program doesn't throw an exception when no element matches the condition.
*/
    ExDeclare(9);
    List<int> ex9Numbers = [ 10, 15, 22, 33, 41, 50 ];
    int ex9FirstNum = ex9Numbers.FirstOrDefault(n => n % 7 == 0);
    Console.WriteLine($"First or default (0) where n % 7 == 0 from {string.Join(", ",ex9Numbers)}\nresult: {ex9FirstNum}");
}


void Exercise10()
{
    /*Exercise 10: Finding the Last Match
Practice Problem: Find the last word in a list that ends with the letter 'e'.
Purpose: This exercise helps you practice using LastOrDefault() to find the 
final element matching a condition, scanning the sequence for every match but keeping only the last one.
*/
    ExDeclare(10);
    List<string> words = [ "apple", "banana", "grape", "cherry", "orange", "kiwi" ];
    string? lastMatch = words.LastOrDefault(w => w.EndsWith("e"));
    Console.WriteLine($"words: {string.Join(", ", words)}\nlast ending w/ e or null: {lastMatch}");
}

void Exercise11()
{
    /*Exercise 11: Converting Strings to Uppercase
Practice Problem: Transform a list of lowercase strings into uppercase.
Purpose: This exercise helps you practice using Select() to apply a 
simple transformation, calling a built-in string method, to every element in a sequence.
*/
    ExDeclare(11);

    List<string> words = [ "apple", "banana", "cherry" ];

    List<string> upperWords = words.Select(w => w.ToUpper()).ToList();

    Console.WriteLine($"words: {string.Join(", ", words)}\nupper words: {string.Join(", ", upperWords)}");

}

void Exercise12()
{
    ExDeclare(12);
/*Exercise 12: Projecting Object Properties
Practice Problem: Given a list of User objects (with Id, Name, Email), project a new list containing only the Email strings.
Purpose: This exercise helps you practice using Select() to pull a single property out of a list of custom objects, 
producing a simpler, more focused collection.
Given Input: Users Alice, Bob, and Charlie, each with an Id, Name, and Email
*/  
    List<Ex12User> users =
    [
        new(1, "Alice", "alice@example.com"),
        new(2, "Bob", "bob@example.com"),
        new(3, "Charles", "chuck@exmaple.com")
    ];

    List<string> emailList = users.Select(u => u.Email).ToList();
    Console.WriteLine($"Email list: {string.Join(", ", emailList)}");

}

void Exercise13()
{
    /*
    Exercise 13: Creating Anonymous Types
    Practice Problem: Convert a list of Product objects into a list of anonymous types 
    containing only ProductName and CalculatedTax (Price * 0.15).
    Purpose: This exercise helps you practice projecting into an anonymous type, 
    a quick way to reshape data into a new, temporary structure without defining a separate class.
    Given Input: Laptop ($1000), Mouse ($20), Keyboard ($50)
    */
    ExDeclare(13);
    List<Ex13Product> products =
    [
        new("Laptop", 1000m),
        new("Mouse", 20m),
        new("Keyboard", 50m)
    ];

    //project each object into a new anonymous type declared in the Select statement
    //var required bc no explicit name for anonymous types
    var productTaxInfo = products.Select(p => new
    {
        ProductName = p.Name,
        CalculatedTax = 0.15m * p.Price
    });
    foreach (var item in productTaxInfo)
    {
        Console.WriteLine($"Item: {item.ProductName}\ttax: {item.CalculatedTax}");
    }


}

void Exercise14()
{
/*Exercise 14: Flattening Nested Lists
Practice Problem: Given a list of Department objects, where each department has a List<Employee>,
flatten this into a single IEnumerable<Employee>.
Purpose: This exercise helps you practice using SelectMany() to flatten a collection of collections 
into one single sequence, rather than a sequence of lists.
Given Input: Engineering (Alice, Bob), Sales (Charlie), Marketing (Dave, Eve)=
*/    
    ExDeclare(14);
    List<Ex14Department> departments =
    [
        new("Engineering", [new("Alice"), new("Bob")]),
        new("Sales", [new("Charlie")]),
        new("Marketing", [new("Dave"), new("Eve")])
    ];

    List<Ex14Employee> employeeList = departments.SelectMany(d => d.EmployeeList)
        .ToList();

    Console.WriteLine($"Flattened list of employees: {string.Join(", ", employeeList.Select(n => n.Name))}");

}


void Exercise15()
{
    /*Exercise 15: Finding Unique Characters
    Practice Problem: Given a sentence, extract a list of all unique characters used, sorted alphabetically.
    Purpose: This exercise helps you practice treating a string as a sequence of characters in LINQ, 
    chaining Where(), Distinct(), and OrderBy() together.
    */
    ExDeclare(15);
    string sentence = "the quick brown fox";

    List<char> uniqueChars = sentence.Where(c => c != ' ') //filter out spaces
        .Distinct() //gets rid of repeats
        .OrderBy(c => c) //orders by default char sorting (alphabetical)
        .ToList(); //convert IEnumerable to list
    
    Console.WriteLine($"unique chars: {string.Join(", ",uniqueChars)}");

}


void Exercise16()
{
    /*
    Exercise 16: Projecting with Index 
    Practice Problem: Given a list of strings, return a new string array where each item looks like "Index: {index}, Value: {value}".
    Purpose: This exercise helps you practice using the overload of Select() that provides each element's position, 
    useful when the index itself is part of the output.
    Given Input: 
    */
    ExDeclare(16);
    List<string> items = [ "Red", "Green", "Blue" ];
    List<string> newItems = items.Select((value, index) => $"Index: {index}, Value: {value}").ToList();
    foreach (string i in newItems)
    {
        Console.WriteLine(i);
    }
}

void Exercise17()
{
    /*
    Exercise 17: Zipping Two Arrays Together
    Practice Problem: Use Zip to combine an array of first names and an array of last names into a single "First Last" string array.
    Purpose: This exercise helps you practice using Zip() to pair up elements from two sequences by their 
    position and combine them into a single result.
    */
    ExDeclare(17);
    List<string> firstNames = [ "John", "Jane", "Jim" ];
    List<string> lastNames = [ "Doe", "Smith", "Brown" ];

    List<string> combinedNames = firstNames.Zip(lastNames, (first, last) => $"{first} {last}").ToList();
    Console.WriteLine($"Full names: {string.Join(", ", combinedNames)}");


}

Exercise1();
Exercise2();
Exercise3();
Exercise4();
Exercise5();
Exercise6();
Exercise7();
Exercise8();
Exercise9();
Exercise10();
Exercise11();
Exercise12();
Exercise13();
Exercise14();
Exercise15();
Exercise16();
Exercise17();

void ExDeclare(int exerciseNumber)
{
    Console.WriteLine($"\n----------------EXERCISE {exerciseNumber}----------------");
}

record Ex12User(int Id, string Name, string Email);
record Ex13Product(string Name, decimal Price);

record Ex14Employee(string Name);
record Ex14Department(string Name, List<Ex14Employee> EmployeeList);