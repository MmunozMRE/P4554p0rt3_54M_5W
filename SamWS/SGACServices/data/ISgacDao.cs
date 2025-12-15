using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SGACServices.model;

namespace SGACServices.data
{
    public interface ISgacDao
    {
        /// <summary>
        /// Methodo para efectuar pago de una nueva silicitud en el enrolamiento 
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
        Resultado efectuaPago(long codigoOficinaConsular, DateTime? fechaRegistro, bool conDni,
            string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre,
            string lugarNacimiento, DateTime? fechaNacimiento, double? estatura, int? sexo, int? estadoCivil,
            DateTime? fechaExpedicion, DateTime? fechaVenecimiento, string direccionResidencia,
            string ubigeoDireccionResidencia, int tipoPago, long moneda, double monto);

        /// <summary>
        /// Methodo para ejecutar el procedimiento almacenado para notificar nuevo pasaporte emitido 
        /// </summary>
        /// <param name="tipoPassaporte"></param>
        /// <param name="numeroPassaporte"></param>
        /// <param name="conDni"></param>
        /// <param name="numeroDocumento"></param>
        /// <param name="apellidoPaterno"></param>
        /// <param name="apellidoMaterno"></param>
        /// <param name="nombre"></param>
        /// <returns></returns>
        Resultado notificarNuevoPassaporte(int tipoPassaporte, string numeroPassaporte, bool conDni, string numeroDocumento,
            string apellidoPaterno, string apellidoMaterno, string nombre);

        /// <summary>
        /// Methodo para ejecutar el procedimiento almacenado para notificar la recepcion de un pasaporte 
        /// </summary>
        /// <param name="tipoPassaporte"></param>
        /// <param name="numeroPassaporte"></param>
        /// <param name="conDni"></param>
        /// <param name="numeroDocumento"></param>
        /// <param name="apellidoPaterno"></param>
        /// <param name="apellidoMaterno"></param>
        /// <param name="nombre"></param>
        /// <returns></returns>
        Resultado notificarRecepcionPassaporte(int tipoPassaporte, string numeroPassaporte, bool conDni, string numeroDocumento,
            string apellidoPaterno, string apellidoMaterno, string nombre);
    }
}