using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using SAMServices.data;
using log4net;
using System.Configuration;
using SAMServices.model;

namespace SAMServices.service
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "SamService" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select SamService.svc or SamService.svc.cs at the Solution Explorer and start debugging.
    [ServiceBehavior(Namespace = "rree.gob.pe/sam/webservices", Name = "SamService")]
    public class SamService : ServiceBase, ISamService
    {

        /// <summary>
        /// El data acess objeto para manejar con la base de datos
        /// </summary>
        private ISamDao samDao = new SamDao(getConnectionString());

        private readonly ILog log;

        public SamService()
            : base()
        {
            log = LogManager.GetLogger(typeof(SamService));
        }

        public Resultado anularPasaporteAntigoDuranteNuevoPasaporteEmitido(string codigoOficinaConsular, string numeroPassaporte, string tipoDocumento, string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre, SexoEnum? sexo, DateTime fechaNacimiento, DateTime fechaAnulaBaja, string operador, TipoPasaporteEnum tipoPassaporte)
        {
            string sexoo = sexo == null ? null : sexo.ToString();
            log.InfoFormat("llamada del servicio anularPasaporteAntigoDuranteNuevoPasaporteEmitido con las seguientes parametros [codigoOficinaConsular = {0}, numeroPassaporte = {1}, tipoDocumento = {2}, numeroDocumento = {3}, apellidoPaterno = {4}, apellidoMaterno = {5}, nombre = {6}, sexo = {7}, fechaNacimiento = {8}, fechaAnulaBaja = {9}, operador = {10}, tipoPassaporte = {11}", codigoOficinaConsular, numeroPassaporte, tipoDocumento, numeroDocumento, apellidoPaterno, apellidoMaterno, nombre, sexo, fechaNacimiento, fechaAnulaBaja, operador, tipoPassaporte);
            Resultado result = samDao.anularPasaporteAntigoDuranteNuevoPasaporteEmitido(codigoOficinaConsular, numeroPassaporte, tipoDocumento, numeroDocumento, apellidoPaterno, apellidoMaterno, nombre, sexoo, fechaNacimiento, fechaAnulaBaja, operador, tipoPassaporte.ToString());
            if (result.NumeroEstado == 1) {
                log.InfoFormat("El servicio anularPasaporteAntigoDuranteNuevoPasaporteEmitido con las seguientes parametros [codigoOficinaConsular = {0}, numeroPassaporte = {1}, tipoDocumento = {2}, numeroDocumento = {3}, apellidoPaterno = {4}, apellidoMaterno = {5}, nombre = {6}, sexo = {7}, fechaNacimiento = {8}, fechaAnulaBaja = {9}, operador = {10}, tipoPassaporte = {11}", codigoOficinaConsular, numeroPassaporte, tipoDocumento, numeroDocumento, apellidoPaterno, apellidoMaterno, nombre, sexo, fechaNacimiento, fechaAnulaBaja, operador, tipoPassaporte);
            }
            return result;
        }

        public Resultado anularPassaporte(string numeroPassaporteAAnular, string codigoOficinaConsular, string tipoDocumento, string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre, SexoEnum? sexo, DateTime fechaNacimiento, DateTime fechaAnulaBaja, string dependencia, string operador, TipoPasaporteEnum tipoPassaporte, string motivoAnula)
        {
            string sexoo = sexo == null ? null : sexo.ToString();
            log.InfoFormat("llamada del servicio anularPassaporte con las seguientes parametros [numeroPassaporte = {0}, codigoOficinaConsular = {1}, tipoDocumento = {2}, numeroDocumento = {3}, apellidoPaterno = {4}, apellidoMaterno = {5}, nombre = {6}, sexo = {7}, fechaNacimiento = {8}, fechaAnulaBaja = {9}, dependencia = {10} operador = {11}, tipoPassaporte = {12}", numeroPassaporteAAnular, codigoOficinaConsular, tipoDocumento, numeroDocumento, apellidoPaterno, apellidoMaterno, nombre, sexo, fechaNacimiento, fechaAnulaBaja, dependencia, operador, tipoPassaporte);
            Resultado result = samDao.anularPasaporte(numeroPassaporteAAnular, codigoOficinaConsular, tipoDocumento, numeroDocumento, apellidoPaterno, apellidoMaterno, nombre, sexoo, fechaNacimiento, fechaAnulaBaja, dependencia, operador, tipoPassaporte.ToString(), motivoAnula);
            if (result.NumeroEstado == 1) {
                log.InfoFormat("El servicio anularPassaporte esta ejecutando con exito con las seguientes parametros [numeroPassaporte = {0}, codigoOficinaConsular = {1}, tipoDocumento = {2}, numeroDocumento = {3}, apellidoPaterno = {4}, apellidoMaterno = {5}, nombre = {6}, sexo = {7}, fechaNacimiento = {8}, fechaAnulaBaja = {9}, dependencia = {10} operador = {11}, tipoPassaporte = {12}", numeroPassaporteAAnular, codigoOficinaConsular, tipoDocumento, numeroDocumento, apellidoPaterno, apellidoMaterno, nombre, sexo, fechaNacimiento, fechaAnulaBaja, dependencia, operador, tipoPassaporte);
            }
            return result;
        }


        /// <summary>
        /// Methodo para recuperar configuracion de la connexion a la base de datos
        /// </summary>
        /// <returns></returns>
        public static string getConnectionString()
        {
            var connectionStringSection = ConfigurationManager.ConnectionStrings;
            return connectionStringSection["defaultConnection"].ConnectionString;
        }
    }
}
