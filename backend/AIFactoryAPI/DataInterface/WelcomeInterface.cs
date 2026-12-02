using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static AIFactoryAPI.Models.WelcomeModel;

namespace AIFactoryAPI.DataInterface
{
     public  class WelcomeInterface
     {


        public long Save(BuildRunRequest request)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["AIFactoryDb"]
                .ConnectionString;

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "dbo.usp_AIFactoryBuildRun_Save",
                        connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@Repository", SqlDbType.NVarChar, 200).Value = request.Repository;
                    command.Parameters.Add("@Branch", SqlDbType.NVarChar, 200).Value = (object)request.Branch ?? DBNull.Value;

                    command.Parameters.Add("@WorkflowRunId", SqlDbType.BigInt).Value = request.WorkflowRunId;

                    command.Parameters.Add("@CommitSha", SqlDbType.NVarChar, 100).Value = (object)request.CommitSha ?? DBNull.Value;
                    command.Parameters.Add("@CommitMessage", SqlDbType.NVarChar, 1000).Value = (object)request.CommitMessage ?? DBNull.Value;

                    command.Parameters.Add("@Actor", SqlDbType.NVarChar, 200).Value = (object)request.Actor ?? DBNull.Value;
                    command.Parameters.Add("@EventName", SqlDbType.NVarChar, 100).Value = (object)request.EventName ?? DBNull.Value;

                    command.Parameters.Add("@FrontendStatus", SqlDbType.NVarChar, 30).Value = (object)request.FrontendStatus ?? DBNull.Value;
                    command.Parameters.Add("@BackendStatus", SqlDbType.NVarChar, 30).Value = (object)request.BackendStatus ?? DBNull.Value;
                    command.Parameters.Add("@OverallStatus", SqlDbType.NVarChar, 30).Value = request.OverallStatus;

                    string changedFiles = JsonConvert.SerializeObject(
                        request.ChangedFiles ?? new System.Collections.Generic.List<string>());

                    command.Parameters.Add("@ChangedFilesJson", SqlDbType.NVarChar, -1).Value = changedFiles;

                    command.Parameters.Add("@WorkflowRunUrl", SqlDbType.NVarChar, 1000).Value = (object)request.WorkflowRunUrl ?? DBNull.Value;

                    connection.Open();

                    return Convert.ToInt64(command.ExecuteScalar());
                }
            }
        }
    }
}
