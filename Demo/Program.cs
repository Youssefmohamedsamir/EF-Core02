using Demo.Database;
using Demo.Model;
using Microsoft.EntityFrameworkCore;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
           using DataContext context = new DataContext();
           var Result = context.Employees.FirstOrDefault();
            Console.WriteLine(Result?.Name);
            Employee employee = new Employee()
            {
                Name = "Youssef",
                Email = "youssefmohamed533255@gmail.com",
                Salary = 5000,

            };

            var State = context.Entry<Employee>(employee).State;
            Console.WriteLine(State);//Detached

            //context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
            Console.WriteLine("=====================");

            //var State = context.Entry<Employee>(employee).State;
            //Console.WriteLine(State);

            #region Add Element
            //context.Employees.Add(employee);
            //context.Set<Employee>().Add(employee);
            //context.Add(employee); 

            context.Entry(employee).State = EntityState.Added;

            context.SaveChanges();

            var Name = context.Set<Employee>().FirstOrDefault(E => E.Name == "Youssef");
            Console.WriteLine(Name);
            #endregion
        }
    }
}
