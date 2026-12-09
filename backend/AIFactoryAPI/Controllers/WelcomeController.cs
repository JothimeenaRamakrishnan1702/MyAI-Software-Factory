using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using static AIFactoryAPI.Models.WelcomeModel;

namespace AIFactoryAPI.Controllers
{
    [System.Web.Http.RoutePrefix("api/welcome")]
    public class WelcomeController : ApiController
    {


        private readonly new DataInterface.WelcomeInterface repository =
            new  DataInterface.WelcomeInterface();

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetWelcomeData")]
        public IHttpActionResult GetWelcomeData()
        {
            return Ok(new
            {
                Status = "Success",
                Application = "My AI Factory API Test1"
            });
        }



        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("buildruns")]
        public IHttpActionResult Create(BuildRunRequest request)
        {
            string expectedKey =
                Environment.GetEnvironmentVariable("FACTORY_API_KEY");

            if (string.IsNullOrWhiteSpace(expectedKey))
            {
                return InternalServerError(
                    new Exception("API key is not configured."));
            }

            string actualKey = null;

            if (Request.Headers.Contains("X-Factory-Key"))
            {
                actualKey = Request.Headers
                    .GetValues("X-Factory-Key")
                    .FirstOrDefault();
            }

            if (!FixedTimeEquals(expectedKey, actualKey))
            {
                return Unauthorized();
            }

            if (request == null ||
                string.IsNullOrWhiteSpace(request.Repository) ||
                request.WorkflowRunId <= 0 ||
                string.IsNullOrWhiteSpace(request.OverallStatus))
            {
                return BadRequest("Invalid build request.");
            }

            if (request.Repository.Length > 200 ||
                (request.CommitMessage != null &&
                 request.CommitMessage.Length > 1000))
            {
                return BadRequest("Request field length exceeded.");
            }

            try
            {
                long buildRunId = repository.Save(request);

                return Ok(new
                {
                    Status = "Success",
                    Message = "Build result saved.",
                    BuildRunId = buildRunId
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        private static bool FixedTimeEquals(
    string first,
    string second)
        {
            if (first == null || second == null)
                return false;

            byte[] a = Encoding.UTF8.GetBytes(first);
            byte[] b = Encoding.UTF8.GetBytes(second);

            int difference = a.Length ^ b.Length;

            for (int i = 0; i < Math.Min(a.Length, b.Length); i++)
            {
                difference |= a[i] ^ b[i];
            }

            return difference == 0;
        }

    }

}