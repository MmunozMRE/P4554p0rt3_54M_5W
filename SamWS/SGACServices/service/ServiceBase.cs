using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;
using log4net.Config;

namespace SGACServices.service
{
    public abstract class ServiceBase
    {
        private readonly ILog log;
        public ServiceBase()
        {
            //Load log4net Configuration
            XmlConfigurator.Configure();
            //Get logger
            log = LogManager.GetLogger(typeof(ServiceBase));
            //Start logging
            log.Debug("ServiceBase Constructor Call");
        }
    }
}
