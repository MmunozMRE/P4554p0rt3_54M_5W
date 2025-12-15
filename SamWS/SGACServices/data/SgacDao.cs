using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using SGACServices.data;
using log4net;
using SGACServices.model;
using System.Globalization;

namespace SGACServices.data
{
    public class SgacDao : AbstractSgacDao, ISgacDao
    {

        private readonly ILog log;

        private const String PS_EFECTUA_PAGO = "[SC_COESY].[USP_ENROLAMIENTO]";
        private const String PS_NOTIFICA_NUEVO_PASSAPORTE = "[SC_COESY].[USP_ENTREGA]";
        private const String PS_NOTIFICA_RECEPCION_PASSAPORTE = "[SC_COESY].[USP_RECEPCION]";

        private const int PS_RESULT_OK = 1;
        private const int PS_RESULT_KO = -1;

        private String messageStoredProcedure = null;

        public SgacDao(String connectionString)
            : base(connectionString)
        {
            log = LogManager.GetLogger(typeof(SgacDao));
        }

        private SqlCommand prepararComando(SqlConnection connection, string comandQuery)
        {
            var sqlCommand = new SqlCommand();
            sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
            sqlCommand.CommandText = comandQuery;
            sqlCommand.Connection = connection;
            return sqlCommand;
        }


        public Resultado efectuaPago(long codigoOficinaConsular, DateTime? fechaRegistro, Boolean conDni, string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre, string lugarNacimiento, DateTime? fechaNacimiento, double? estatura, int? sexo, int? estadoCivil, DateTime? fechaExpedicion, DateTime? fechaVenecimiento, string direccionResidencia, string ubigeoDireccionResidencia, int tipoPago, long moneda, Double monto)
        {
            var connection = new SqlConnection(base.ConnectionString);
            Resultado resultado = new Resultado()
            {
                NumeroEstado = 0
            };

            try
            {
                connection.Open();
            }
            catch (Exception e)
            {
                log.InfoFormat("Se produjo un error durante el establecimiento de la conexión con la base de datos. {0}", e.Message);
                return CreaResultadoError(e.Message);
            }
            try
            {
                connection.InfoMessage += new SqlInfoMessageEventHandler(onPrintMessage);
                var sqlCommand = this.prepararComando(connection, PS_EFECTUA_PAGO);

                this.definirParametrosPSEfectuaPago(codigoOficinaConsular, fechaRegistro, conDni, numeroDocumento, apellidoPaterno, apellidoMaterno, nombre,
                    lugarNacimiento, fechaNacimiento, estatura, sexo, estadoCivil, fechaExpedicion, fechaVenecimiento, direccionResidencia,
                    ubigeoDireccionResidencia, tipoPago, moneda, monto, sqlCommand);

                sqlCommand.ExecuteNonQuery();
                log.Info(messageStoredProcedure);

                var pOutIDResultado = (Int16)sqlCommand.Parameters["@P_ID_RESULTADO"].Value;
                if (pOutIDResultado == -1)
                {
                    string mensajeError = (string)sqlCommand.Parameters["@P_MENSAJE"].Value;
                    resultado = CreaResultadoError(mensajeError);
                    log.InfoFormat("Se produjo un error durante la ejecucion del procedimiento almacenado. Numero del Resultado = {0}, Mensaje del Error = {1} ", pOutIDResultado, mensajeError);
                }
            }
            catch (Exception e)
            {
                log.InfoFormat("Se produjo un error durante la ejecucion del procedimiento almacenado {0}", e.Message);
                resultado = CreaResultadoError(e.Message);
            }
            finally
            {
                connection.Close();
            }
            return resultado;
        }

        public Resultado notificarNuevoPassaporte(Int32 tipoPassaporte, string numeroPassaporte, Boolean conDni, string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre)
        {
            var connection = new SqlConnection(base.ConnectionString);
            Resultado resultado = new Resultado()
            {
                NumeroEstado = 0
            };

            try
            {
                connection.Open();
            }
            catch (Exception e)
            {
                log.InfoFormat("Se produjo un error durante el establecimiento de la conexión con la base de datos. {0}", e.Message);
                return CreaResultadoError(e.Message);
            }
            try
            {
                connection.InfoMessage += new SqlInfoMessageEventHandler(onPrintMessage);
                var sqlCommand = this.prepararComando(connection, PS_NOTIFICA_NUEVO_PASSAPORTE);

                this.definirParametrosPSNotificarNuevoPasaporte(tipoPassaporte, numeroPassaporte, conDni, numeroDocumento, apellidoPaterno,
                    apellidoMaterno, nombre, sqlCommand);

                sqlCommand.ExecuteNonQuery();

                var pOutIDResultado = (Int16)sqlCommand.Parameters["@P_ID_RESULTADO"].Value;
                if (pOutIDResultado == -1)
                {
                    string mensajeError = (string)sqlCommand.Parameters["@P_MENSAJE"].Value;
                    resultado = CreaResultadoError(mensajeError);
                    log.InfoFormat("Se produjo un error durante la ejecucion del procedimiento almacenado. Numero del Resultado = {0}, Mensaje del Error = {1} ", pOutIDResultado, mensajeError);
                }
            }
            catch (Exception e)
            {
                log.InfoFormat("Se produjo un error durante la ejecucion del procedimiento almacenado {0}", e.Message);
                resultado = CreaResultadoError(e.Message);
            }
            finally
            {
                connection.Close();
            }
            return resultado;
        }

        public Resultado notificarRecepcionPassaporte(Int32 tipoPassaporte, string numeroPassaporte, Boolean conDni, string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre)
        {
            var connection = new SqlConnection(base.ConnectionString);
            Resultado resultado = new Resultado()
            {
                NumeroEstado = 0
            };

            try
            {
                connection.Open();
            }
            catch (Exception e)
            {
                log.InfoFormat("Se produjo un error durante el establecimiento de la conexión con la base de datos. {0}", e.Message);
                return CreaResultadoError(e.Message);
            }
            try
            {
                connection.InfoMessage += new SqlInfoMessageEventHandler(onPrintMessage);
                var sqlCommand = this.prepararComando(connection, PS_NOTIFICA_RECEPCION_PASSAPORTE);

                this.definirParametrosPSNotificarNuevoPasaporte(tipoPassaporte, numeroPassaporte, conDni, numeroDocumento, apellidoPaterno,
                    apellidoMaterno, nombre, sqlCommand);

                sqlCommand.ExecuteNonQuery();

                var pOutIDResultado = (Int16)sqlCommand.Parameters["@P_ID_RESULTADO"].Value;
                if (pOutIDResultado == -1)
                {
                    string mensajeError = (string)sqlCommand.Parameters["@P_MENSAJE"].Value;
                    resultado = CreaResultadoError(mensajeError);
                    log.InfoFormat("Se produjo un error durante la ejecucion del procedimiento almacenado. Numero del Resultado = {0}, Mensaje del Error = {1} ", pOutIDResultado, mensajeError);
                }
            }
            catch (Exception e)
            {
                log.InfoFormat("Se produjo un error durante la ejecucion del procedimiento almacenado {0}", e.Message);
                resultado = CreaResultadoError(e.Message);
            }
            finally
            {
                connection.Close();
            }
            return resultado;
        }

        private void definirParametrosPSNotificarNuevoPasaporte(Int32 tipoPassaporte, string numeroPassaporte, Boolean conDni, string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre, SqlCommand sqlCommand)
        {
            sqlCommand.Parameters.Add(new SqlParameter("@P_AMFR_STIPOPASAPORTE", SqlDbType.SmallInt) { Value = tipoPassaporte });
            sqlCommand.Parameters.Add(new SqlParameter("@P_AMFR_VNUMEROPASAPORTE", SqlDbType.VarChar, 20) { Value = numeroPassaporte ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@P_PEID_SDOCUMENTOTIPOID", (conDni) ? 1 : 0));
            sqlCommand.Parameters.Add(new SqlParameter("@P_PEID_VDOCUMENTONUMERO", SqlDbType.VarChar, 20) { Value = numeroDocumento ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@P_PERS_VAPELLIDOPATERNO", SqlDbType.VarChar, 100) { Value = apellidoPaterno ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@P_PERS_VAPELLIDOMATERNO", SqlDbType.VarChar, 100) { Value = apellidoMaterno ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@P_PERS_VNOMBRES", SqlDbType.VarChar, 100) { Value = nombre ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@P_ID_RESULTADO", SqlDbType.SmallInt) { Direction = ParameterDirection.Output });
            sqlCommand.Parameters.Add(new SqlParameter("@P_MENSAJE", SqlDbType.VarChar, 100) { Direction = ParameterDirection.Output });
        }

        private void definirParametrosPSEfectuaPago(long codigoOficinaConsular, DateTime? fechaRegistro, Boolean conDni, string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre, string lugarNacimiento, DateTime? fechaNacimiento, double? estatura, int? sexo, int? estadoCivil, DateTime? fechaExpedicion, DateTime? fechaVenecimiento, string direccionResidencia, string ubigeoDireccionResidencia, int tipoPago, long moneda, Double monto, SqlCommand sqlCommand)
        {
            CultureInfo cultFr = CultureInfo.CreateSpecificCulture("fr-FR");

            sqlCommand.Parameters.Add(new SqlParameter("@P_OFCO_SOFICINACONSULARID", SqlDbType.SmallInt) { Value = codigoOficinaConsular == null ? (object)DBNull.Value : codigoOficinaConsular });
            sqlCommand.Parameters.Add(new SqlParameter("@P_ACDE_DFECHAREGISTRO", SqlDbType.DateTime) { Value = fechaRegistro == null ? (object)DBNull.Value : fechaRegistro });
            sqlCommand.Parameters.Add(new SqlParameter("@P_PEID_SDOCUMENTOTIPOID", SqlDbType.SmallInt) { Value = conDni ? 1 : 0 });
            sqlCommand.Parameters.Add(new SqlParameter("@P_PEID_VDOCUMENTONUMERO", SqlDbType.VarChar, 20) { Value = numeroDocumento ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@P_PERS_VAPELLIDOPATERNO", SqlDbType.VarChar, 100) { Value = apellidoPaterno ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@P_PERS_VAPELLIDOMATERNO", SqlDbType.VarChar, 100) { Value = apellidoMaterno ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@P_PERS_VNOMBRES", SqlDbType.VarChar, 100) { Value = nombre ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@P_PERS_CNACIMIENTOLUGAR", SqlDbType.Char, 6) { Value = lugarNacimiento ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@P_PERS_DNACIMIENTOFECHA", SqlDbType.DateTime) { Value = fechaNacimiento == null ? (object)DBNull.Value : fechaNacimiento });

            sqlCommand.Parameters.Add(new SqlParameter("@P_PERS_VESTATURA", SqlDbType.VarChar, 20) { Value = estatura == null ? (object)DBNull.Value : estatura + "MTS"});
            sqlCommand.Parameters.Add(new SqlParameter("@P_PERS_SGENEROID", SqlDbType.SmallInt) { Value = sexo == null ? (object)DBNull.Value : sexo });
            sqlCommand.Parameters.Add(new SqlParameter("@P_PERS_SESTADOCIVILID", SqlDbType.SmallInt) { Value = estadoCivil == null ? (object)DBNull.Value : estadoCivil });
            sqlCommand.Parameters.Add(new SqlParameter("@P_PEID_DFECEXPEDICION", SqlDbType.DateTime2) { Value = fechaExpedicion == null ? (object)DBNull.Value : fechaExpedicion });
            sqlCommand.Parameters.Add(new SqlParameter("@P_PEID_DFECVCTO", SqlDbType.DateTime2) { Value = fechaVenecimiento == null ? (object)DBNull.Value : fechaVenecimiento });
            sqlCommand.Parameters.Add(new SqlParameter("@P_RESI_VRESIDENCIADIRECCION", SqlDbType.VarChar, 500) { Value = direccionResidencia ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@P_RESI_CRESIDENCIAUBIGEO", SqlDbType.Char, 6) { Value = ubigeoDireccionResidencia ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@P_PAGO_SPAGOTIPOID", SqlDbType.SmallInt) { Value = tipoPago == null ? (object)DBNull.Value : tipoPago });
            sqlCommand.Parameters.Add(new SqlParameter("@P_PAGO_SMONEDALOCALID", SqlDbType.SmallInt) { Value = moneda == null ? (object)DBNull.Value : moneda });
            sqlCommand.Parameters.Add(new SqlParameter("@P_PAGO_FMONTOMONEDALOCAL", SqlDbType.Float) { Value = monto == null ? (object)DBNull.Value : monto });
            sqlCommand.Parameters.Add(new SqlParameter("@P_ID_RESULTADO", SqlDbType.SmallInt) { Direction = ParameterDirection.Output });
            sqlCommand.Parameters.Add(new SqlParameter("@P_MENSAJE", SqlDbType.VarChar, 100) { Direction = ParameterDirection.Output });
        }


        private static Resultado CreaResultadoError(String messajeError)
        {
            return new Resultado()
            {
                NumeroEstado = -1,
                MessajeError = messajeError
            };
        }

        private static Resultado CreaResultadoError(int numeroCodigo, String messajeError)
        {
            return new Resultado()
            {
                NumeroEstado = numeroCodigo,
                MessajeError = messajeError
            };
        }

        public void onPrintMessage(object sender, SqlInfoMessageEventArgs args) {
            log.Info(args.Message);
        }
    }
}