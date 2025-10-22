using Introduction.Controllers.Employees_4;
using Microsoft.AspNetCore.Mvc;

//put method background


// 1 - do tupdate 



//what is namespace???
namespace Introduction.Controllers.Employees_4
{
    [ApiController]
    [Route("api/[Controller]")]
    public class EmployeeV4Controller : ControllerBase
    {
        private static List<Employee> _dbstore = new List<Employee>()
        {
            new Employee() {EmpId = 1 , EmpName = "John" , EmpLocation = "UK" , EmpAddress = "Xyz"},
            new Employee(){ EmpId = 2 , EmpName = "Peter" , EmpLocation = "US" , EmpAddress = "abc"},
            new Employee(){ EmpId = 3 , EmpName = "Sam" , EmpLocation = "India" , EmpAddress = "def"}
        };

        ///put method to update the records 
        /// Id based on the we are goint to update the records
        /// you need to send the body

        ///https://localhost:7221/api/EmployeeV4/updateEmployee/1
        [HttpPut]
        [Route("updateEmployee/{Id}")]
        public async Task<IActionResult> UpdateEmployee([FromRoute] int Id, [FromBody] EmployeeDTO empdto)
        {

        
            await Task.Delay(2000);

           var employee = _dbstore.Where(x => x.EmpId == Id).First();

            if (employee != null)
            {

                //do update
                employee.EmpName = empdto.Name;
                employee.EmpLocation = empdto.Location;
                employee.EmpAddress = empdto.Address;

                //you are going to communicate to the pavitra to give this data for insert i.e. employee
                //DBContext --> 

                return Ok($"Record is updated with tthe {empdto.Name} ......");

            }
            else
            {
                //send the bad request
                return BadRequest("your details are not available, Please check again");
            }
        }


        //Patch
        ///https://localhost:7221/api/EmployeeV4/UpdateEmployeeWithFewData/1
        [HttpPatch]
        [Route("UpdateEmployeeWithFewData/{Id}")]
        public async Task<IActionResult> UpdateEmployeeWithFewData([FromRoute] int Id, [FromBody] EmployeeDTO empdto)
        {
            await Task.Delay(2000);

            //default value of int ????  0

            //default value of boolean false

            var employee = _dbstore.Where(x => x.EmpId == Id).FirstOrDefault();  // you will get the all the reacords where are match to id 


            //Single and SingleOrDefault


            if (employee != null)
            {
                // do the update
                employee.EmpName = empdto.Name;
                //employee.EmpLocation = empdto.Location;
                //employee.EmpAddress = empdto.Address;

                //you are going to communicate to the pavitra to give this data for insert i.e. employee
                //DBContext --> 

                return Ok($"Record is updated with tthe {empdto.Name} ......");

            }
            else
            {
                // send the bad request
                return BadRequest("Your details are not availble . pLease check again ");
            }
        }

        //Delete
        //https://localhost:7221/api/EmployeeV4/DeleteEmployee/1
        [HttpDelete]
        [Route("DeleteEmployee/{Id}")]
        public async Task<IActionResult> DeleteEmployee([FromRoute] int Id, [FromBody] EmployeeDTO employeedto)
        {
            await Task.Delay(2000);   //ctrl+shift+f10


            var employee = _dbstore.Where(x => x.EmpId == Id && employeedto.Name == "John").FirstOrDefault();  // you will get the all the reacords where are match to id 


            //Single and SingleOrDefault


            if (employee != null)
            {
                _dbstore.Remove(employee);  

                return Ok($"Record is updated with tthe {employee.EmpName} ......");

            }
            else
            {
                // send the bad request
                return BadRequest("Your details are not availble . pLease check again ");
            }
        }


    }

    public class EmployeeDTO
    {
        public string Name { get; set; }     
        public string? Location { get; set; }
        public string? Address { get; set; }
        //if we use ? it is optional like ---> public string? Address { get; set; }

    }

    public class Employee
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public string EmpLocation { get; set; }
        public string EmpAddress { get; set; }
    }


}