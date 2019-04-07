using _Global.Log;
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
    public class MaintenanceController : ApiController
    {

        [EnableCors(origins: "http://localhost:50294", headers: "*", methods: "*")]
        [HttpPost]
        public ResultLogFile GetLogsFiltre(ParamFiltreLog paramFiltreLog) {
            var sw = SinglePerformanceLogger.Instance().StartStopWatch(HttpContext.Current.Request);
            var returnValue = SingleLogFileAsXml.Instance().GetLogsFiltre(paramFiltreLog);
            returnValue.ExecutionTimeMs = SinglePerformanceLogger.Instance().StopStopWatch(sw);
            return returnValue;
        }

        [EnableCors(origins: "http://localhost:50294", headers: "*", methods: "*")]
        [HttpPost]
        public RepOperationLog OperationLog(ParamOperationLog paramOperationLog) {
            var sw = SinglePerformanceLogger.Instance().StartStopWatch(HttpContext.Current.Request);
            var returnValue = SingleLogFileAsXml.Instance().OperationLog(paramOperationLog);
            returnValue.ExecutionTimeMs = SinglePerformanceLogger.Instance().StopStopWatch(sw);
            return returnValue;
        }

        [EnableCors(origins: "http://localhost:50294", headers: "*", methods: "*")]
        [HttpPost]
        public ResultPerformanceLogger GetSetPerformanceLogger(ParamPerformanceLogger paramPerformanceLogger) {
            var sw = SinglePerformanceLogger.Instance().StartStopWatch(HttpContext.Current.Request);
            var returnValue = SinglePerformanceLogger.Instance().GetSetPerformanceLogger(paramPerformanceLogger);
            returnValue.ExecutionTimeMs = SinglePerformanceLogger.Instance().StopStopWatch(sw);
            return returnValue;
        }


    }
}
