using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

using Microsoft.AspNetCore.Authorization;

using EmployeeWebAPI.Services;
using EmployeeWebAPI.Models;
using EmployeeWebAPI.Filters;

//Step3: Create Controller (The API Endpoints)
namespace EmployeeWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]             // Base URL: /api/employees
            //-----------Phase5.3 Authorization---------------------
    [Authorize]                             // <-- Requires ANY valid X-Api-Key (Admin or User)
            //----------------------------
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _service;

        // Constructor: Asks ASP.NET Core to inject IEmployeeService
        public EmployeesController(IEmployeeService empService)
        {
            _service = empService;
        }


        //---------------------------------Phase1---------------------------------
        // 1. GetAll()
        // GET /api/employees
        [HttpGet]
                //--------------------------Phase4.1: Add Built-in Action Filter for Caching------------------
        [ResponseCache(Duration = 60)] // Cache the response for 60 seconds    
                //------------------------------------------------------------------------------------------
        public ActionResult<List<Employee>> GetAll()
        {
            return Ok(_service.GetAll());
        }


        // 2. GetById()
        // GET /api/employees/1
        [HttpGet("{id:int}")]
                //--------------------------Phase4.2.2: Add using EmployeeWebAPI.Filters; at the top of EmployeesController.cs, and attach [ValidatePositiveId] custom Action Filter to GetById(id). If needed you can add the same filter for DeleteById(id) and PutReplace(id, ....)--------------------------
        [ValidatePositiveId]
                //----------------------------------------------------------------------------------------------
        public ActionResult<Employee> GetById(int id)
        {
            var emp = _service.GetById(id);

            if(emp == null)
            {
                return NotFound();          //HTTP 404 Not Found
            }

            return Ok(emp);                 //HTTP 200 OK
        }

        // 3. AddEmployee()
        // POST /api/employees
        [HttpPost]
        public ActionResult<Employee> Create([FromBody] Employee employee)
        {
            var created = _service.AddEmployee(employee);

            // HTTP 201 Created
            return CreatedAtAction(nameof(GetById), 
                                    new { id = created.Id }, 
                                    created);

            /*
             * CreatedAtAction(...) sends back an HTTP 201 Created response along with a Location header containing the exact URL where the newly created employee can be fetched.
             * 
             * Here is what each of the 3 arguments does:
                    1. nameof(GetById): Points to your GetById endpoint so ASP.NET Core can generate its route URL (/api/employees/{id}) without hardcoding a magic string.
                    2. new { id = created.Id }: Fills in the {id} placeholder in that URL (e.g., /api/employees/3), which gets sent back to the client inside the HTTP Location response header.
                    3. created: Serializes the newly created Employee object into JSON as the response body.

            (In REST APIs, 201 Created is the standard status code for a successful POST instead of 200 OK, telling the client: both "it worked" and "here is the new resource's URL").
             */
        }

        //-----------------------------------------------------------------------


        //--------------------------Phase2---------------------------------------

        //4. GetByDepartment()
        //Search Endpoint (GET /api/employees/search?department=Software)
        [HttpGet("search")]                                                             // ◄── 1. ROUTING
        public ActionResult<List<Employee>> Search(
                                                [FromQuery] string department)          // ◄── 2. MODEL BINDING
        {
            return Ok(_service.GetByDepartment(department));
        }
        /*
         *  • Routing ([HttpGet("search")]): Matches the HTTP GET verb and the literal path /api/employees/search.
         *  
            • Model Binding ([FromQuery] string department): Looks after the ? in the URL (?department=Software) and copies "Software" into the C# department variable.
        */


        /*  Commenting for the sake of AuthR_Delete() test
        // 5. DeleteEmployee()
        // Delete Endpoint(DELETE /api/employees/101)
        [HttpDelete("{id:int}")]                                                   // ◄── 1. ROUTING
        public ActionResult DeleteById(
                                    [FromRoute] int id)                             // ◄── 2. MODEL BINDING
        {
            bool deleted = _service.DeleteEmployee(id);

            if(!deleted) return NotFound();             // 404 if ID doesn't exist

            return NoContent();                         // 204 No Content (standard REST response for Delete!)
        }
        /*
         *  • Routing ([HttpDelete("{id:int}")]): Matches the HTTP DELETE verb and any integer segment (/101) at the end of /api/employees/{id}.
         *  
            • Model Binding ([FromRoute] int id): Extracts 101 directly from the {id} placeholder in the URL path and converts it into the C# int id variable.
         */

        //----------------------------------------------------------------------


        //-----------------------------Phase3------------------------------------------------
        // 6. PUT /api/employees/101  (Full Update — must send ALL fields!)
        // Must send the entire object (missing fields get overwritten with null/defaults).
        // Strictly Idempotent (running the same PUT 10 times produces the exact same state).
        [HttpPut("{id:int}")]
        public IActionResult PutReplace([FromRoute] int id, [FromBody] Employee updateEmp)
        {
            if(id != updateEmp.Id)
                return BadRequest("URL ID and Body ID do not match");   // 400 Bad Request

            bool isUpdated = _service.UpdateEmployeeReplace(id, updateEmp);
            if (!isUpdated) return NotFound();                          // 404 Not Found

            return NoContent();                                         // 204 No Content (standard REST success for PUT)
        }

        /*
         * NoContent() (HTTP 204) is the official REST standard for PUT and PATCH when the client already has the updated data and doesn't need the server to waste bandwidth echoing the exact same JSON back. 
         * However, if your server also modifies fields during the update (such as an UpdatedAt timestamp), returning Ok(updatedEmployee) (HTTP 200) is the right choice so the client receives the final state.
         */


        // 7. PATCH /api/employees/103/salary
        // Sends only the fields needs to be changed.
        // Usually Idempotent (setting salary = 200000 is idempotent, though increment operations like add +1000 are not).
        [HttpPatch("{id:int}/salary")]
        public IActionResult PatchUpdate([FromRoute] int id, [FromBody] int newSalary)
        {
            if (newSalary <= 0)
                return BadRequest("Salary must be greater than 0");                         // 400 Bad Request

            bool isPatched = _service.PatchSalary(id, newSalary);
            if (!isPatched) return NotFound();                                              // 404 Not Found

            return NoContent();                                                             // 204 No Content
        }

        /*
         * (Note: In enterprise apps, developers also use the Microsoft.AspNetCore.JsonPatch NuGet package with JsonPatchDocument<T> to send JSON Patch operations like [{"op": "update", "path": "/salary", "value": 150000}]
         */



        /*-------------------Phase5.3: AuthR-------------------------
         * Add [Authorize] to Controllers/EmployeesController.cs
         *      Open Controllers/EmployeesController.cs, add using Microsoft.AspNetCore.Authorization; at the top, and place [Authorize] on top of the class and [Authorize(Roles = "Admin")] on AuthR_Delete()             
         */
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public IActionResult AuthR_Delete([FromRoute] int id)
        {
            bool deleted = _service.DeleteEmployee(id);
            return deleted ? NoContent() : NotFound();
        }
        //----------------------------------------------------------
    }
}
