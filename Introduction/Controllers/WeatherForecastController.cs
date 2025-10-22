//using Microsoft.AspNetCore.Mvc;

//namespace Introduction.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class HospitalController : ControllerBase
//    {
//        [HttpGet]
//        [Route("GetPatientDetails")]
//        public string GetPatientDetails()
//        {
//            return "JOHN";
//        }

//        [HttpGet]
//        [Route("GetPatientJoinDetails")]
//        public string GetPatientJoinDetails()
//        {
//            return "JOHN joined at Aug13th 2025";
//        }


//        [HttpGet]
//        [Route("GetPatientDischargeDetails")]
//        public string GetPatientDischargeDetails()
//        {
//            return "JOHN discharged at Aug23th 2025";
//        }


//        //public dynamic GetEmpName()
//        //{
//        //    //we can't directly give exception error to developer
//        //    throw new Exception("something went wrong");
//        //}

//        //public dynamic GetEmpName()
//        //{
//        //    string empName = null;
//        //    return empName.ToUpper();
//        //    //this will give nullreference exception cant give this error exception directly so give proper response

//        //}
//        //public IActionResult GetEmpName()
//        //{
//        //    string EmpName = null;
//        //    if (EmpName == null)
//        //    {
//        //        return NotFound(new { message = "Employee not found" });
//        //    }
//        //    return Ok(new { name = EmpName });
//        //    //it gives proper response 
//        //}
//    }

//}

////https://localhost:7221/api/Hospital/GetPatientDetails
////https://localhost:7221/api/Hospital/GetPatientJoinDetails
////https://localhost:7221/api/Hospital/GetPatientDischargeDetails

