using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SocialMediaNetwork.Models;
using System.Data.SqlClient;
using System.Reflection.Metadata.Ecma335;
namespace SocialMediaNetwork.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArticleController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ArticleController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost]
        [Route("AddArticle")]

        public Response AddArticle(Article article)
        {
            Response response = new Response();
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("SNCon").ToString());
            Dal dal = new Dal();
            response = dal.AddArticle(article, connection);
            return response;
        }

        [HttpPost]
        [Route("ArticleList")]
        public Response ArticleList([FromBody] ArticleRequest request)
        {
            using (SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("SNCon")))
            {
                Dal dal = new Dal();
                return dal.ArticleList(request, connection);
            }
        }

        [HttpPost]
        [Route("ArticleApproval")]
        public Response ArticleApproval([FromBody] Article article)
        {
            using (SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("SNCon")))
            {
                Dal dal = new Dal();
                return dal.ArticleApproval(article, connection);
            }
        }
    }





}

