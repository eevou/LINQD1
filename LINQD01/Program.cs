namespace LINQD01
{
    internal class Program
    {

        public static void Main()
        {
            var employees = Repository.GetEmployees();

            // 1. Display all Employees using LINQ Query Expression
            Console.WriteLine("1. All Employees (Query Syntax):");
            var query1 = from emp in employees
                         select emp;
            foreach (var emp in query1)
                Console.WriteLine(emp);

            // 2. Display all Employees using LINQ Method Syntax
            Console.WriteLine("\n2. All Employees (Method Syntax):");
            var query2 = employees.Select(emp => emp);
            foreach (var emp in query2)
                Console.WriteLine(emp);

            // 3. Display all Employees with Age > 30 using LINQ Query Expression
            Console.WriteLine("\n3. Employees with Age > 30:");
            var query3 = from emp in employees
                         where emp.Age > 30
                         select emp;
            foreach (var emp in query3)
                Console.WriteLine(emp);

            // 4. Display all Employees with Salary > 5000 using LINQ Method Syntax
            Console.WriteLine("\n4. Employees with Salary > 5000:");
            var query4 = employees.Where(emp => emp.Salary > 5000);
            foreach (var emp in query4)
                Console.WriteLine(emp);

            // 5. Display all Employees with DeptId = 1 and salary > 4000 OrderBy Name descending
            Console.WriteLine("\n5. DeptId = 1, salary > 4000, ordered by name descending:");
            var query5 = from emp in employees
                         where emp.DeptId == 1 && emp.Salary > 4000
                         orderby emp.Name descending
                         select emp;
            foreach (var emp in query5)
                Console.WriteLine(emp);

            // 6. Display all Employees with DeptId = 1 and name Contains 'm' OrderBy Salary Ascending
            Console.WriteLine("\n6. DeptId = 1, name contains 'm', ordered by salary:");
            var query6 = employees.Where(emp => emp.DeptId == 1 && emp.Name.ToLower().Contains("m"))
                                .OrderBy(emp => emp.Salary);
            foreach (var emp in query6)
                Console.WriteLine(emp);

            // 7. Find First Employee with Salary more than 5000
            Console.WriteLine("\n7. First Employee with Salary > 5000:");
            var result7 = employees.First(emp => emp.Salary > 5000);
            Console.WriteLine(result7);

            // 8. Find Last Employee in Department number 10
            Console.WriteLine("\n8. Last Employee in Department 10:");
            var result8 = employees.LastOrDefault(emp => emp.DeptId == 10);
            Console.WriteLine(result8 ?? new Employee { Id = 0, Name = "Not Found" });

            // 9. Find Employee with Age Equal 23
            Console.WriteLine("\n9. Employee with Age = 23:");
            //var result9 = employees.SingleOrDefault(emp => emp.Age == 23);
            var result9 = employees.SingleOrDefault(emp => emp.Age == 23);   // EXception
            Console.WriteLine(result9 ?? new Employee { Id = 0, Name = "Not Found" });

            // 10. Find Employee with DeptId Equal 8
            Console.WriteLine("\n10. Employee with DeptId = 8:");
            var result10 = employees.SingleOrDefault(emp => emp.DeptId == 8);
            Console.WriteLine(result10 ?? new Employee { Id = 0, Name = "Not Found" });

            // 11. Find Employee in index 4
            Console.WriteLine("\n11. Employee at index 4:");
            if (employees.Count > 4)
            {
                Console.WriteLine(employees.ElementAt(4));
            }
            else
            { Console.WriteLine("Index out of range"); }
        }

    }
}
