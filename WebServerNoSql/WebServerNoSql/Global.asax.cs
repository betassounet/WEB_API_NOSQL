using _Global.Log;
using _GLOBAL.SessionAndConfig;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Routing;

namespace WebServerNoSql
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);

            // Inits contrôlées au demarrage et non sur connexion client.
            SingleLogFileAsXml.Instance().AjouteLog("GlobalAsax", "@Application_Start");
            string ProjectName = SingleSessionConfig.Instance().FirstInit();

            if (ProjectName == "Cadaval") {
            }
        }
    }
}
