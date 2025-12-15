using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using SAMServices.model;

namespace SAMServices.service
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface C:\Users\aelmrabe\Documents\Visual Studio 2013\Projects\SamWS\SamWS\ISamService.csname "ISamService" in both code and config file together.
    [ServiceContract(Namespace = "rree.gob.pe/sam/webservices", Name = "SamService")]
    public interface ISamService
    {
        /// <summary>
        /// Servicio notificar anulacion pasaporte antigo desde el sistema SAM durante un nuevo pasaporte emitido
        /// </summary>
        /// <param name="codigoOficinaConsular"></param>
        /// <param name="numeroPassaporte"></param>
        /// <param name="tipoDocumento"></param>
        /// <param name="numeroDocumento"></param>
        /// <param name="apellidoPaterno"></param>
        /// <param name="apellidoMaterno"></param>
        /// <param name="nombre"></param>
        /// <param name="sexo"></param>
        /// <param name="fechaNacimiento"></param>
        /// <param name="fechaAnulaBaja"></param>
        /// <param name="operador"></param>
        /// <param name="tipoPassaporte"></param>
        /// <returns></returns>
        [OperationContract]
        Resultado anularPasaporteAntigoDuranteNuevoPasaporteEmitido(string codigoOficinaConsular, string numeroPassaporte, String tipoDocumento, string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre, SexoEnum? sexo, DateTime fechaNacimiento, DateTime fechaAnulaBaja, string operador, TipoPasaporteEnum tipoPassaporte);

        /// <summary>
        /// Servicio para anular un pasaporte
        /// </summary>
        /// <param name="numeroPassaporteAAnular"></param>
        /// <param name="codigoOficinaConsular"></param>
        /// <param name="tipoDocumento"></param>
        /// <param name="numeroDocumento"></param>
        /// <param name="apellidoPaterno"></param>
        /// <param name="apellidoMaterno"></param>
        /// <param name="nombre"></param>
        /// <param name="sexo"></param>
        /// <param name="fechaNacimiento"></param>
        /// <param name="fechaAnulaBaja"></param>
        /// <param name="operador"></param>
        /// <param name="tipoPassaporte"></param>
        /// <param name="motivoAnula"></param>
        /// <returns></returns>
        [OperationContract]
        Resultado anularPassaporte(string numeroPassaporteAAnular, string codigoOficinaConsular, String tipoDocumento, string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre, SexoEnum? sexo, DateTime fechaNacimiento, DateTime fechaAnulaBaja, string dependencia, string operador, TipoPasaporteEnum tipoPassaporte, String motivoAnula);

    }

    [DataContract(Namespace = "rree.gob.pe/sam/webservices/model", Name = "TipoPasaporte")]
    public enum TipoPasaporteEnum
    {
        [EnumMember]
        C,
        [EnumMember]
        D,
        [EnumMember]
        E
    }

    [DataContract(Namespace = "rree.gob.pe/sam/webservices/model", Name = "Sexo")]
    public enum SexoEnum
    {
        [EnumMember]
        M,
        [EnumMember]
        F
    }
}
