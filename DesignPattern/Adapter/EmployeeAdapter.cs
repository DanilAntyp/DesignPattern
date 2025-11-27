// In case you need some guidance: https://refactoring.guru/design-patterns/adapter
namespace DesignPattern.Adapter
{
    public class EmployeeAdapter : ITarget
    {
        private readonly BillingSystem thirdPartyBillingSystem = new();

        public void ProcessCompanySalary(string[,] employeesArray)
        {
            List<Employee> employeesList = new(); 
            
            int rowCount = employeesArray.GetLength(0); 

            for (int i = 0; i < rowCount; i++)
            {
                var employee = new Employee(
                    id: Convert.ToInt32(employeesArray[i, 0]),
                    name: employeesArray[i, 1],
                    designation: employeesArray[i, 2],
                    salary: Convert.ToInt32(employeesArray[i, 3])
                );
                employeesList.Add(employee);
            }
            thirdPartyBillingSystem.ProcessSalary(employeesList);
        }
    }
}
