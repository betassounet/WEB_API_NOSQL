using _GLOBAL.SessionAndConfig;
using _GLOBAL.Utils.Performance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors;

namespace WebServerNoSql.Controllers
{
    public class ConfigController : ApiController
    {

        // https://docs.microsoft.com/en-us/aspnet/web-api/overview/security/enabling-cross-origin-requests-in-web-api
        // POur CORS besoin du package : Install-Package Microsoft.AspNet.WebApi.Cors


        [EnableCors(origins: "http://localhost:50294", headers: "*", methods: "*")]
        [HttpPost]
        public RepActionConfigEnvironnementSession ActionOnConfigEnvironnementSession(ParamActionConfigEnvironnementSession paramActionConfigEnvironnementSession) {
            var sw = SinglePerformanceLogger.Instance().StartStopWatch(HttpContext.Current.Request);
            var returnValue = SingleSessionConfig.Instance().ActionOnConfigEnvironnementSession(paramActionConfigEnvironnementSession);
            returnValue.ExecutionTimeMs = SinglePerformanceLogger.Instance().StopStopWatch(sw);
            return returnValue;
        }

        [EnableCors(origins: "http://localhost:50294", headers: "*", methods: "*")]
        [HttpPost]
        public RepActionFichierConfig ActionFichierConfig(ParamActionFichierConfig paramActionFichierConfig) {
            var sw = SinglePerformanceLogger.Instance().StartStopWatch(HttpContext.Current.Request);
            var returnValue = SingleSessionConfig.Instance().ActionFichierConfig(paramActionFichierConfig);
            returnValue.ExecutionTimeMs = SinglePerformanceLogger.Instance().StopStopWatch(sw);
            return returnValue;
        }

        [HttpPost]
        public RepActionTodoFile ActionTodoFile(ParamTodoFile paramTodoFile) {
            var sw = SinglePerformanceLogger.Instance().StartStopWatch(HttpContext.Current.Request);
            var returnValue = SingleSessionConfig.Instance().ActionTodoFile(paramTodoFile);
            returnValue.ExecutionTimeMs = SinglePerformanceLogger.Instance().StopStopWatch(sw);
            return returnValue;
        }
    }
}
