using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using SGACServices.model;

namespace SGACServices.service
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract(Namespace = "rree.gob.pe/sgac/webservices", Name = "SgacService")]
    public interface ISgacService
    {
        /// <summary>
        /// Servicio para efectuar pago para un enrolamiento
        /// </summary>
        /// <param name="codigoOficinaConsular"></param>
        /// <param name="fechaRegistro"></param>
        /// <param name="conDni"></param>
        /// <param name="numeroDocumento"></param>
        /// <param name="apellidoPaterno"></param>
        /// <param name="apellidoMaterno"></param>
        /// <param name="nombre"></param>
        /// <param name="lugarNacimiento"></param>
        /// <param name="fechaNacimiento"></param>
        /// <param name="estatura"></param>
        /// <param name="sexo"></param>
        /// <param name="estadoCivil"></param>
        /// <param name="fechaExpedicion"></param>
        /// <param name="fechaVenecimiento"></param>
        /// <param name="direccionResidencia"></param>
        /// <param name="ubigeoDireccionResidencia"></param>
        /// <param name="tipoPago"></param>
        /// <param name="moneda"></param>
        /// <param name="monto"></param>
        /// <returns></returns>
        [OperationContract]
        Resultado efectuaPago(long codigoOficinaConsular, DateTime? fechaRegistro, Boolean conDni,
            string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre,
            string lugarNacimiento, DateTime? fechaNacimiento, double? estatura, SexoEnum? sexo, EstadoCivilEnum? estadoCivil,
            DateTime? fechaExpedicion, DateTime? fechaVenecimiento, string direccionResidencia,
            string ubigeoDireccionResidencia, int tipoPago, long moneda, Double monto);

        /// <summary>
        /// Servicio para notificar de un nuevo pasaporte emitido
        /// </summary>
        /// <param name="tipoPassaporte"></param>
        /// <param name="numeroPassaporte"></param>
        /// <param name="conDni"></param>
        /// <param name="numeroDocumento"></param>
        /// <param name="apellidoPaterno"></param>
        /// <param name="apellidoMaterno"></param>
        /// <param name="nombre"></param>
        /// <returns></returns>
        [OperationContract]
        Resultado notificarNuevoPassaporte(TipoPasaporteEnum tipoPasaporte, string numeroPassaporte, Boolean conDni, string numeroDocumento,
            string apellidoPaterno, string apellidoMaterno, string nombre);

        /// <summary>
        /// Servicio para notificar de recepcion de un pasaporte
        /// </summary>
        /// <param name="tipoPassaporte"></param>
        /// <param name="numeroPassaporte"></param>
        /// <param name="conDni"></param>
        /// <param name="numeroDocumento"></param>
        /// <param name="apellidoPaterno"></param>
        /// <param name="apellidoMaterno"></param>
        /// <param name="nombre"></param>
        /// <returns></returns>
        [OperationContract]
        Resultado notificarRecepcionConsulado(TipoPasaporteEnum tipoPasaporte, string numeroPassaporte, Boolean conDni, string numeroDocumento,
            string apellidoPaterno, string apellidoMaterno, string nombre);
    }

    [DataContract(Namespace = "rree.gob.pe/sgac/webservices/model", Name = "EstadoCivil")]
    public enum EstadoCivilEnum
    {
        [EnumMember]
        SOLTERO,
        [EnumMember]
        CASADO,
        [EnumMember]
        DIVORCIADO,
        [EnumMember]
        VIUDO
    }

    [DataContract(Namespace = "rree.gob.pe/sgac/webservices/model", Name = "Sexo")]
    public enum SexoEnum
    {
        [EnumMember]
        MASCULINO,
        [EnumMember]
        FEMENINO
    }

    [DataContract(Namespace = "rree.gob.pe/sgac/webservices/model", Name = "TipoPasaporte")]
    public enum TipoPasaporteEnum
    {
        [EnumMember]
        ORDINARIO,
        [EnumMember]
        ESPACIALE,
        [EnumMember]
        DIPLOMATICO
    }
}
