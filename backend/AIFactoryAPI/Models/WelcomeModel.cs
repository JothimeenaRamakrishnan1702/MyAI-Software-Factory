using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AIFactoryAPI.Models
{
    public class WelcomeModel
    {

        public class BuildRunRequest
        {
            public string Repository { get; set; }
            public string Branch { get; set; }

            public long WorkflowRunId { get; set; }

            public string CommitSha { get; set; }
            public string CommitMessage { get; set; }

            public string Actor { get; set; }
            public string EventName { get; set; }

            public string FrontendStatus { get; set; }
            public string BackendStatus { get; set; }
            public string OverallStatus { get; set; }

            public List<string> ChangedFiles { get; set; }

            public string WorkflowRunUrl { get; set; }
        }

    }
}