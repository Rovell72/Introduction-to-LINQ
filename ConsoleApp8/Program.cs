//using System;
//using System.Linq;
//using System.Collections.Generic;



//class Program
//{

//    static void Main()
//    {

//        Firm[] firms =
//        {
//            new Firm
//            {
//                Name = "Blue Ocean Corp",
//                FoundationDate = DateTime.Now.AddYears(-3),
//                BusinessProfile = "Finance",
//                DirectorFullName = "Robert Johnson",
//                EmployeesCount = 150,
//                Address = "Manchester"
//            },
//            new Firm
//            {
//                Name = "Sunrise IT Systems",
//                FoundationDate = DateTime.Now.AddYears(-1),
//                BusinessProfile = "IT",
//                DirectorFullName = "Emily Brown",
//                EmployeesCount = 80,
//                Address = "New York"
//            },
//            new Firm
//            {
//                Name = "Global Marketing Group",
//                FoundationDate = DateTime.Now.AddDays(-123),
//                BusinessProfile = "Marketing",
//                DirectorFullName = "Daniel Green",
//                EmployeesCount = 220,
//                Address = "London"
//            },
//            new Firm
//            {
//                Name = "White Star Technologies",
//                FoundationDate = DateTime.Now.AddYears(-5),
//                BusinessProfile = "IT",
//                DirectorFullName = "Michael Black",
//                EmployeesCount = 420,
//                Address = "Berlin"
//            }
//        };
//        Print("All companies",
//            from f in firms
//            select f);

//        Print("Companies with Food in name",
//            from f in firms
//            where f.Name.Contains("Food")
//            select f);

//        Print("Marketing companies",
//            from f in firms
//            where f.BusinessProfile == "Marketing"
//            select f);

//        Print("Marketing or IT companies",
//            from f in firms
//            where f.BusinessProfile == "Marketing" || f.BusinessProfile == "IT"
//            select f);

//        Print("Employees more than 100",
//            from f in firms
//            where f.EmployeesCount > 100
//            select f);

//        Print("Employees from 100 to 300",
//            from f in firms
//            where f.EmployeesCount >= 100 && f.EmployeesCount <= 300
//            select f);

//        Print("Companies in London",
//            from f in firms
//            where f.Address == "London"
//            select f);

//        Print("Director last name White",
//            from f in firms
//            where f.DirectorFullName.Contains("White")
//            select f);

//        Print("Founded more than 2 years ago",
//            from f in firms
//            where (DateTime.Now - f.FoundationDate).TotalDays > 365 * 2
//            select f);

//        Print("Founded exactly 123 days ago",
//            from f in firms
//            where (DateTime.Now - f.FoundationDate).Days == 123
//            select f);

//        Print("Director Black and name contains White",
//            from f in firms
//            where f.DirectorFullName.Contains("Black")
//               && f.Name.Contains("White")
//            select f);

//        Console.ReadKey();
//    }

//    static void Print(string title, IEnumerable<Firm> firms)
//    {
//        Console.WriteLine("\n" + title);
//        foreach (var f in firms)
//        {
//            Console.WriteLine($"{f.Name}, {f.BusinessProfile}, {f.EmployeesCount}, {f.Address}");
//        }
//    }
//}
//class Firm
//{
//    public string Name { get; set; } = string.Empty;
//    public DateTime FoundationDate { get; set; }
//    public string BusinessProfile { get; set; } = string.Empty;
//    public string DirectorFullName { get; set; } = string.Empty;
//    public int EmployeesCount { get; set; }
//    public string Address { get; set; } = string.Empty;
//}
