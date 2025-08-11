namespace C44_G00_Linq01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Implicitly Typed local Variable [Var / Dynamic]
            #region Var
            //var name = "Belal";
            //// Complier cant detect the type in the compilation time based on the initial value.

            //name = null;        // -> Valid 
            //var name = null;    // -> Invaild
            //var name;           // -> Invalid

            //name = 88;           // -> Inavlid as i can't change the type after initiliazation.
            #endregion

            #region Dynamic
            //dynamic name = "Belal";
            //// CLR: will detect the type at RunTime. Based on the last assigned value.

            //dynamic X;       // Valid : I can Declare a variable with dynamic without initialization.
            //dynamic y = null;    // Valid : Can Be Initialized by null
            //name = 88;
            //name = false;

            //// After initilization i can change the value.
            #endregion
            #endregion

            #region Anonymous Type
            //var employee_01 = new { Id = 10, Name = "Belal", Salary = 10_0000 };
            //Console.WriteLine(employee_01.GetType().Name);
            #region Updating the salary of the employee_01 but i should deal with employee_02
            //var employee_02.Salary = 10_00000;     // Invalid.
            //var employee_02 = new { Id = employee_01.Id, Name = employee_01.Name, Salary = 10_00000000 };
            //syntax sugar :
            //var employee_02 = employee_01 with { Salary = 10_000000 }; 
            #endregion

            //var employee_02 = new { Id = 20, Name = "Hazem", Salary = 15_0000 };
            //Console.WriteLine(employee_02.GetType().Name);
            //var employee_03 = new { id = 30, Name = "Sara", Salary = 10_0000 };
            //Console.WriteLine(employee_03.GetType().Name);
            #endregion

            #region LinqSyntax:
            #region 1: Fluent Syntax:
            //// Call Linq Operators as static method. 
            // List<int> nums = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            ////List<int> OddNums = Enumerable.Where(nums, X => X % 2 == 1).ToList();

            //// Call Linq Operators Extenstion methods.
            //List<int> OddNums = nums.Where(X=> X%2 ==1).ToList();
            //OddNums.ForEach(x => Console.WriteLine(x));
            #endregion
            #region 2: Query Syntax:
            //var evenNums = from N in nums
            //                    where N % 2 == 0
            //                    select N;
            //foreach (var n in evenNums )
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #endregion

            #region Execution Ways:
            #region 1: Deffered Execution.
            //List<int> nums = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //var EvenNums = nums.Where(X => X % 2 == 0);
            //nums.AddRange(new int[] { 11, 12, 13, 14, 15 });
            //foreach (var item in  EvenNums)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region 2. Immediate Execution.
            //List<int> nums = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
            //var evenNums = Enumerable.Where(nums,X=>X%2==0).ToList();
            //nums.AddRange(new int[] { 11, 12, 13, 14 });
            //evenNums.ForEach(x => Console.WriteLine(x));

            // output will be the even_numbers in the list before adding elements because ToList() is one of the Immediate execution operators.
            #endregion
            #endregion

            #region Filteration operator [where.
            #region Get Products out of stock.
            // fluent (Extension method).
            //List<Product> Out_Of_Stock = ListGenerator.ProductsList.Where(X => X.UnitsInStock == 0).ToList();
            //Out_Of_Stock.ForEach(X => Console.WriteLine(X));

            // Query :
            //var Out_Of_Stock = from product in ListGenerator.ProductsList
            //                   where product.UnitsInStock == 0
            //                   select product;
            //foreach (var unit in Out_Of_Stock)
            //{
            //    Console.WriteLine(unit);
            //}
            #endregion
            #region Get Products in stock in Category (meat/polu..)
            // fleunt [Extension method]
            //var In_Stock = ListGenerator.ProductsList.Where(X =>X.UnitsInStock>0 && X.Category == "Meat/Poultry");
            //foreach(var unit in In_Stock)
            //{
            //    Console.WriteLine(unit);
            //}

            // Query Syntax:
            //var In_Stock = from P in ListGenerator.ProductsList
            //               where P.UnitsInStock > 0 && P.Category == "Meat/Poultry"
            //               select P;
            //foreach(var unit in In_Stock)
            //{
            //    Console.WriteLine(unit);
            //}
            #endregion
            #region Indexed where to Get the Items out of stock within just the first 10 elements.
            //var Result = ListGenerator.ProductsList.Where((X, I) => I < 10 && X.UnitsInStock == 0).ToList();
            //Result.ForEach(x => Console.WriteLine(x));
            #endregion

            #endregion

            #region Assinment_01 [Restriction Operator]
            #region 1. Find all products that are out of stock.
            //var Out_Of_Stock = ListGenerator.ProductsList.Where(X => X.UnitsInStock == 0).ToList();     // using ToList() to be able to use ForEach and don't loop myself.
            //Out_Of_Stock.ForEach(x => Console.WriteLine(x));
            #endregion
            #region 2. Find all products that are in stock and cost more than 3.00 per unit.
            //var Expensive_Products = ListGenerator.ProductsList.Where(X => X.UnitsInStock > 0 && X.UnitPrice > 3.00M).ToList();
            //Expensive_Products.ForEach(X => Console.WriteLine(X));
            #endregion
            #region 3. Returns digits whose name is shorter than their value.
            String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var result = Arr.Where((digit, index) => digit.Length < index).ToList();
            result.ForEach(x => Console.WriteLine(x));
            #endregion
            #endregion
        }
    }
}
