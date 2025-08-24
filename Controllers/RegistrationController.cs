using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using SocialMediaNetwork.Models;
using System.Data.SqlClient;
using System.Reflection.Metadata.Ecma335;


namespace SocialMediaNetwork.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public RegistrationController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        [HttpPost]
        [Route("Registration")]

        public Response Registration(Registration registration)
        {
            Response response = new Response();
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("SNCon").ToString());
            Dal dal = new Dal();
            response = dal.Registration(registration, connection);
            return response;
        }

        [HttpPost]
        [Route("RegistrationList")]
        public Response RegistrationList([FromBody] Registration registration)
        {
            Response response = new Response();
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("SNCon").ToString());
            Dal dal = new Dal();
            response = dal.RegistrationList(registration, connection);
            return response;
        }





        [HttpPost]
        [Route("Login")]

        public Response Login([FromBody] MyLoginRequest login)
        {
            Response response = new Response();
            if (login.Email == "admin" && login.Password == "admin")
            {
                response.StatusCode = 200;
                response.StatusMessage = "Admin login successful";
                response.Registration = new Registration
                {
                    Name = "Administrator",
                    Email = "admin",
                    UserType = "ADMIN"
                };
                return response;
            }

            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("SNCon").ToString());
            Dal dal = new Dal();
            response = dal.Login(login, connection);
            return response;
        }


        [HttpPost]
        [Route("UserApproval")]

        public Response UserApproval(Registration registration)
        {
            Response response = new Response();
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("SNCon").ToString());
            Dal dal = new Dal();
            response= dal.UserApproval(registration, connection);
            return response;
        }

        [HttpPost]
        [Route("StaffRegistration")]
        public Response StaffRegistration([FromBody] Registration model)
        {
            Response response = new Response();
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("SNCon"));

            try
            {
                if (model == null)
                {
                    response.StatusCode = 400;
                    response.StatusMessage = "Invalid data";
                    return response;
                }

                // Force UserType = STAFF
                model.UserType = "STAFF";
                model.IsActive = 1;
                model.IsApproved = 1;

                Dal dal = new Dal();
                response = dal.StaffRegistration(model, connection);
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.StatusMessage = "Error: " + ex.Message;
            }

            return response;
        }

        // Staff List
        [HttpGet]
        [Route("StaffList")]
        public Response StaffList()
        {
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("SNCon"));
            Dal dal = new Dal();
            return dal.StaffList(connection);
        }


        [HttpPost]
        [Route("DeleteStaff")]

        public Response DeleteStaff([FromBody]Staff staff)
        {
            Response response = new Response();
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("SNCon").ToString());
            Dal dal = new Dal();
            response = dal.DeleteStaff(staff, connection);
            return response;
        }

       

    }
}
