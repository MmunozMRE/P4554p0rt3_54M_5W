using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SAMServices.model;

namespace SAMServices.data
{
    public interface ISamDao
    {
        Resultado anularPasaporteAntigoDuranteNuevoPasaporteEmitido(string codigoOficinaConsular, string numeroPassaporteNuevo, string tipoDocumento, string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre, string sexo, DateTime fechaNacimiento, DateTime fechaAnulaBaja, string operador, string tipoPassaporte);

        Resultado anularPasaporte(string numeroPassaporteAAnular, string codigoOficinaConsular, string tipoDocumento, string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre, string sexo, DateTime fechaNacimiento, DateTime fechaAnulaBaja, string dependencia, string operador, string tipoPassaporte, string motivoAnula);
    }
}