using _DAL_MongoDB;
using _DAL_NoSQL_LiteDB;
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
    public class NoSqlController : ApiController
    {
        [EnableCors(origins: "http://localhost:50294", headers: "*", methods: "*")]
        [HttpPost]
        public RepTestNoSql TestNoSQL(ParamTestNoSql param)  {
            var sw = SinglePerformanceLogger.Instance().StartStopWatch(HttpContext.Current.Request);
            var returnValue = SingleNoSqlLiteDB.Instance().TestNoSQL(param);
            returnValue.ExecutionTimeMs = SinglePerformanceLogger.Instance().StopStopWatch(sw);
            return returnValue;
        }


        [EnableCors(origins: "http://localhost:50294", headers: "*", methods: "*")]
        [HttpPost]
        public RepMongDB TestMongoDB(ParamTestMongoDB param) {
            var sw = SinglePerformanceLogger.Instance().StartStopWatch(HttpContext.Current.Request);
            var returnValue = SingleMongoDB.Instance().TestMongoDB(param);
            returnValue.ExecutionTimeMs = SinglePerformanceLogger.Instance().StopStopWatch(sw);
            return returnValue;
        }

    }
}
