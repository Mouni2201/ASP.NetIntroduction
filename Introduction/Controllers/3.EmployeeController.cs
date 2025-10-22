using Introduction.Controllers.Employees_2;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;


namespace Introduction.Controllers.Employees_3

{


    //asp.netCore server | kestral things that this class able to create the endpoints 


    //controllerbase is a class which is useful for to prepare the status to responses 

    [ApiController]
    [Route("api/[Controller]")]

    public class EmployeeV3Controller : ControllerBase
    {
        public EmployeeV3Controller() { }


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


        //request params / queryparams / body(huge parameters)



        //Post
        //1. Supports Request Body so that we can reduce the length of the url
        //2. Used for Create / Modify


        //https://localhost:7221/api/EmployeeV3/GetEmployeesList_filter
        [HttpPost]
        [Route("GetEmployeesList_filter")]
        public async Task<IActionResult> GetEmployeesList_filter([FromBody] EmployeeDTO employee)
        {
            var employeesList = await GetEmployees();  // given the resoponse to the guy who asked the data
            var result = employeesList.Where(x => x.EmpLocation == employee.Location && x.EmpSalary > employee.Salary && x.EmpName == employee.EmpName);
            if (!result.Any())
            {
                return NotFound($"No employees found with salary and location {employee.Salary} - {employee.Location} ");   // 404 Not found
            }
            else
            {
                return Ok(result);
            }
        }

        //create new user story


        //https://localhost:7051/api/EmployeeV3/CreateEmployee

        [HttpPost]
        [Route("CreateEmployee")]
        public async Task<IActionResult> CreateEmployee(
          [FromBody] NewEmployeeDTO newemployee)
        {

            var result = await NewEmployee(newemployee);
            if (result == "Failed")
            {
                return BadRequest("Employee deatils are not good narmada . please give proepr details");
            }

            return Created("Api/Employeev3/CreateEmployee", newemployee);
        }


        [HttpPost]
        [Route("CreateEmployee1")]
        public async Task<IActionResult> CreateEmployee1()
        {
            await Task.Delay(1000);
            return Ok("succes");

        }


        private async Task<string> NewEmployee(NewEmployeeDTO newemployee)
        {

            await Task.Delay(2000);

            if (string.IsNullOrWhiteSpace(newemployee.Name))
            {
                return "failed";
            }
            return "Success";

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

    public class NewEmployeeDTO
    {
        public string Name { get; set; }
        public string Location { get; set; }
        public decimal Salary { get; set; }
        //public int Age { get; set; }
        //public DateTime JoiningDate { get; set; }
        //public DateTime? DOB { get; set; }
        //public string StreetAdress { get; set; }


    }



}