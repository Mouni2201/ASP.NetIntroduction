using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;


namespace Introduction.Controllers.Employees_2

{

    
    //asp.netCore server | kestral things that this class able to create the endpoints 


    //controllerbase is a class which is useful for to prepare the status to responses 

    [ApiController]
    [Route("api/[Controller]")]

    public class EmployeeV2Controller : ControllerBase
    {
        public EmployeeV2Controller() { }
        //syntax = https://localhost:7221/api/EmployeeV2/GetEmployeesList/1
        //[HttpGet]
        //[Route("GetEmployeesList/{id}")]

        //public async Task<IActionResult> GetEmployeesList(int id)
        //{
        //    var employeesList = await GetEmployees();
        //    var result = employeesList.Where(x => x.EmpId == id);
        //    if (!result.Any())
        //    {
        //        return NotFound($"No employees found with the empid pf {id}");
        //    }
        //    else
        //    {
        //        return Ok(result.First());

        //    }
        //}



        //route parameters


        //syntax = https://localhost:7221/api/EmployeeV2/GetEmployeesListByLocationandSalary/New%20York/28000
        //syntax: _---------------------/api/[controller]/[actionname]
        //: → %3A   / → %2F  ? → %3F  & → %26    = → %3D   @ → %40

        [HttpGet]
        [Route("GetEmployeesListByLocationandSalary/{location}/{salary:double}")]

        public async Task<IActionResult> GetEmployeesListByLocationandSalary(string location, double salary)
        {
            var employeesList = await GetEmployees();
            var result = employeesList.Where(x => x.EmpLocation == location && x.EmpSalary > salary);
            if (!result.Any())
            {
                return NotFound($"No employees found with salary and location {location} - {salary}");
            }
            else
            {
                return Ok(result.First());

            }
        }

        //Query Params
        //syntax = https://localhost:7221/api/EmployeeV2/GetEmployeesListByLocationandSalaryWithQuery?locationName=New%20York
        //syntax: _---------------------/api/[controller]/[actionname]
        [HttpGet]
        [Route("GetEmployeesListByLocationandSalaryWithQuery")]

        public async Task<IActionResult> GetEmployeesListByLocationandSalaryWithQuery(string locationName)
        {
            var employeesList = await GetEmployees();
            var result = employeesList.Where(x => x.EmpLocation == locationName);
            if (!result.Any())
            {
                return NotFound($"No employees found with salary and location {locationName} - {locationName}");
            }
            else
            {
                return Ok(result);

            }
        }


        //Query Params  different way
        //syntax = https://localhost:7221/api/EmployeeV2/GetEmployeesListByLocationandSalaryWithQueryParams?location=New%20York
        //syntax: _---------------------/api/[controller]/[actionname]
        [HttpGet]
        [Route("GetEmployeesListByLocationandSalaryWithQueryParams")]

        public async Task<IActionResult> GetEmployeesListByLocationandSalaryWithQueryParams([FromQuery(Name ="Location")] string locationName)
        {
            var employeesList = await GetEmployees();
            var result = employeesList.Where(x => x.EmpLocation == locationName);
            if (!result.Any())
            {
                return NotFound($"No employees found with salary and location {locationName} - {locationName}");
            }
            else
            {
                return Ok(result);

            }
        }


        //multipleQueryParams
        //https://localhost:7221/api/EmployeeV2/GetEmployeesListByLocationandSalaryWithMultiQueryParams?empname=John&location=New%20York&salary=20000

        [HttpGet]  // if the request is data fetch then desing with httpget
        [Route("GetEmployeesListByLocationandSalaryWithMultiQueryParams")]
        public async Task<IActionResult> GetEmployeesListByLocationandSalaryWithMultiQueryParams(
            [FromQuery(Name = "empname")] string empname,
            [FromQuery(Name = "location")] string locationName,
            [FromQuery(Name = "salary")] double salary)
        {
            var employeesList = await GetEmployees();  // given the resoponse to the guy who asked the data
            var result = employeesList.Where(x => x.EmpLocation == locationName && x.EmpSalary > salary && x.EmpName == empname);
            if (!result.Any())
            {
                return NotFound($"No employees found with salary and location {locationName} - {locationName} ");   // 404 Not found
            }
            else
            {
                return Ok(result);
            }
            
        }

        //https://localhost:7221/api/EmployeeV2/GetEmployeesListByLocationandSalaryWithMultiQueryParamsWithDTO?empname=John&location=New%20York&salary=20000

        [HttpGet]  // if the request is data fetch then desing with httpget
        [Route("GetEmployeesListByLocationandSalaryWithMultiQueryParamsWithDTO")]
        public async Task<IActionResult> GetEmployeesListByLocationandSalaryWithMultiQueryParamsWithDTO(

            //instead of witing this indexer create #class with DTO
            //[FromQuery(Name = "empname")] string empname,
            //[FromQuery(Name = "location")] string locationName,
            //[FromQuery(Name = "salary")] double salary)
            [FromQuery] EmployeeDTO employee)
        {
            var employeesList = await GetEmployees();  // given the resoponse to the guy who asked the data
            var result = employeesList.Where(x => x.EmpLocation == employee.Location && x.EmpSalary > employee.Salary && x.EmpName == employee.EmpName);
            if (!result.Any())
            {
                return NotFound($"No employees found with salary and location {employee.Location} - {employee.Location} ");   // 404 Not found
            }
            else
            {
                return Ok(result);
            }

        }






        private async Task<List<Employee>> GetEmployees()
        {
            await Task.Delay(2000);
            return _store();
        }


        private List<Employee> _store()
        {
            return new List<Employee>()
                {
                    new Employee() { EmpId = 1, EmpName = "Michel", EmpLocation = "New York", EmpSalary = 20000.89 },
                    new Employee() { EmpId = 2, EmpName = "Sarah",  EmpLocation = "London",   EmpSalary = 25000.50 },
                    new Employee() { EmpId = 3, EmpName = "Ravi",   EmpLocation = "Bangalore",EmpSalary = 18000.00 },
                    new Employee() { EmpId = 4, EmpName = "Emily",  EmpLocation = "New York", EmpSalary = 30000.75 },
                    new Employee() { EmpId = 5, EmpName = "John",   EmpLocation = "New York", EmpSalary = 22000.40 }
                };
        }
    }
    public class Employee
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public string EmpLocation { get; set; }
        public double EmpSalary { get; set; }
    }


    public class EmployeeDTO
    {
        public string EmpName { get; set; }
        public string Location { get; set; }
        public double Salary { get; set; }

    }
}

