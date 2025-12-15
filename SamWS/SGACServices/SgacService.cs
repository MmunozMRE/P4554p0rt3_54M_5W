using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using SGACServices.data;
using System.Configuration;
using SGACServices.service;
using SGACServices.model;
using log4net;

namespace SGACServices
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in both code and config file together.
    [ServiceBehavior(Namespace = "rree.gob.pe/sgac/webservices", Name = "SgacService")]
    public class SgacService : ServiceBase, ISgacService
    {
        /// <summary>
        /// El data acess objeto para manejar con la base de datos
        /// </summary>
        private ISgacDao sgacDao = new SgacDao(getConnectionString());

        private readonly ILog log;

        public SgacService()
            : base()
        {
            log = LogManager.GetLogger(typeof(SgacService));
        }

        public Resultado efectuaPago(long codigoOficinaConsular, DateTime? fechaRegistro, Boolean conDni,
            string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre,
            string lugarNacimiento, DateTime? fechaNacimiento, double? estatura, SexoEnum? sexo, EstadoCivilEnum? estadoCivil,
            DateTime? fechaExpedicion, DateTime? fechaVenecimiento, string direccionResidencia,
            string ubigeoDireccionResidencia, int tipoPago, long moneda, Double monto)
        {
            log.InfoFormat("llamada del servicio efectuaPago con las seguientes parametros [codigoOficinaConsular = {0}, fechaRegistro = {1}, conDni = {2}, numeroDocumento = {3}, apellidoPaterno = {4}, apellidoMaterno = {5}, nombre = {6}, lugarNacimiento = {7}, fechaNacimiento = {8}, estatura = {9}, sexo = {10}, estado civil = {11}, fechaExpedicion = {12}, fechaVenecimiento = {13}, direccionResidencia = {14}, ubigeoDireccionResidencia = {15}, tipoPago = {16}, moneda = {17}, monto = {18}]", codigoOficinaConsular, fechaRegistro, conDni, numeroDocumento, apellidoPaterno, apellidoMaterno, nombre, lugarNacimiento, fechaNacimiento, estatura, sexo, estadoCivil, fechaExpedicion, fechaVenecimiento, direccionResidencia, ubigeoDireccionResidencia, tipoPago, moneda, monto);
            Resultado result = sgacDao.efectuaPago(codigoOficinaConsular, fechaRegistro, conDni, numeroDocumento, apellidoPaterno, apellidoMaterno, nombre, lugarNacimiento, fechaNacimiento, estatura, mapSexo(sexo), mapEstadoCivil(estadoCivil), fechaExpedicion, fechaVenecimiento, direccionResidencia, ubigeoDireccionResidencia, tipoPago, moneda, monto);
            if (result.NumeroEstado == 0) {
                log.InfoFormat("El servicio efectuaPago esta ejecutando con exito con las seguientes parametros [codigoOficinaConsular = {0}, fechaRegistro = {1}, conDni = {2}, numeroDocumento = {3}, apellidoPaterno = {4}, apellidoMaterno = {5}, nombre = {6}, lugarNacimiento = {7}, fechaNacimiento = {8}, estatura = {9}, sexo = {10}, estado civil = {11}, fechaExpedicion = {12}, fechaVenecimiento = {13}, direccionResidencia = {14}, ubigeoDireccionResidencia = {15}, tipoPago = {16}, moneda = {17}, monto = {18}]", codigoOficinaConsular, fechaRegistro, conDni, numeroDocumento, apellidoPaterno, apellidoMaterno, nombre, lugarNacimiento, fechaNacimiento, estatura, sexo, estadoCivil, fechaExpedicion, fechaVenecimiento, direccionResidencia, ubigeoDireccionResidencia, tipoPago, moneda, monto);
            }
            return result;
        }

        public Resultado notificarNuevoPassaporte(TipoPasaporteEnum tipoPasaporte, string numeroPassaporte, bool conDni, string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre)
        {
            if (!TipoPasaporteEnum.ORDINARIO.Equals(tipoPasaporte)) {
                return new Resultado() { NumeroEstado = 0 };
            }

            log.InfoFormat("llamada del servicio notificarNuevoPassaporte con las seguientes parametros [tipoPassaporte = {0}, numeroPassaporte = {1}, conDni = {2}, numeroDocumento = {3}, apellidoPaterno = {4}, apellidoMaterno = {5}, nombre = {6}", tipoPasaporte, numeroPassaporte, conDni, numeroDocumento, apellidoPaterno, apellidoMaterno, nombre);
            Resultado result = sgacDao.notificarNuevoPassaporte(mapTipoPasaporte(tipoPasaporte), numeroPassaporte, conDni, numeroDocumento, apellidoPaterno, apellidoMaterno, nombre);
            if (result.NumeroEstado == 0)
            {
                log.InfoFormat("El servicio notificarNuevoPassaporte esta ejecutando con exito con las seguientes parametros [tipoPassaporte = {0}, numeroPassaporte = {1}, conDni = {2}, numeroDocumento = {3}, apellidoPaterno = {4}, apellidoMaterno = {5}, nombre = {6}", tipoPasaporte, numeroPassaporte, conDni, numeroDocumento, apellidoPaterno, apellidoMaterno, nombre);
            }
            return result;
        }

        public Resultado notificarRecepcionConsulado(TipoPasaporteEnum tipoPasaporte, string numeroPassaporte, bool conDni, string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre)
        {
            log.InfoFormat("llamada del servicio notificarRecepcionConsulado con las seguientes parametros [tipoPassaporte = {0}, numeroPassaporte = {1}, conDni = {2}, numeroDocumento = {3}, apellidoPaterno = {4}, apellidoMaterno = {5}, nombre = {6}", tipoPasaporte, numeroPassaporte, conDni, numeroDocumento, apellidoPaterno, apellidoMaterno, nombre);
            Resultado result = sgacDao.notificarRecepcionPassaporte(mapTipoPasaporte(tipoPasaporte), numeroPassaporte, conDni, numeroDocumento, apellidoPaterno, apellidoMaterno, nombre);
            if (result.NumeroEstado == 0)
            {
                log.InfoFormat("El servicio notificarRecepcionConsulado esta ejecutando con exito con las seguientes parametros [tipoPassaporte = {0}, numeroPassaporte = {1}, conDni = {2}, numeroDocumento = {3}, apellidoPaterno = {4}, apellidoMaterno = {5}, nombre = {6}", tipoPasaporte, numeroPassaporte, conDni, numeroDocumento, apellidoPaterno, apellidoMaterno, nombre);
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

        private int? mapSexo(SexoEnum? sexo)
        {
            if (sexo == null)
            {
                return null;
            }
            switch (sexo)
            {
                case SexoEnum.MASCULINO: return 2001;
                case SexoEnum.FEMENINO: return 2002;
                default: return null;
            }
        }

        private Int32? mapEstadoCivil(EstadoCivilEnum? estadoCivil)
        {
            switch (estadoCivil)
            {
                case EstadoCivilEnum.SOLTERO: return 1;
                case EstadoCivilEnum.CASADO: return 2;
                case EstadoCivilEnum.DIVORCIADO: return 3;
                case EstadoCivilEnum.VIUDO: return 4;
                default: return null;
            }
        }

        private int mapTipoPasaporte(TipoPasaporteEnum tipoPasaporte)
        {
            switch (tipoPasaporte)
            {
                case TipoPasaporteEnum.ORDINARIO: return 1;
                case TipoPasaporteEnum.ESPACIALE: return 2;
                case TipoPasaporteEnum.DIPLOMATICO: return 3;
                default: return 1;
            }
        }
    }
}
