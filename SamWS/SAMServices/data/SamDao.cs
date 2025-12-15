using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using log4net;
using SAMServices.model;

namespace SAMServices.data
{
    class SamDao : AbstractSamDao, ISamDao
    {

        private const String PS_ANULADA_PASAPORTE_DURANTE_NUEVO_PASAPORTE_EMITIDO = "[SC_COESY].[USP_ANULAR_PASAPORTES_BIOM]";

        private const String PS_ANULADA_PASAPORTE = "[SC_COESY].[USP_ANULAR_PASAPORTES_BIOM_USR]";

        private readonly ILog log;

        public SamDao(String connectionString)
            : base(connectionString)
        {
            log = LogManager.GetLogger(typeof(SamDao));
        }

        public Resultado anularPasaporteAntigoDuranteNuevoPasaporteEmitido(string codigoOficinaConsular, string numeroPassaporte, string tipoDocumento, string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre, string sexo, DateTime fechaNacimiento, DateTime fechaAnulaBaja, string operador, string tipoPassaporte)
        {
            var resultado = new Resultado() { NumeroEstado = 1 };
            var connection = new SqlConnection(ConnectionString);

            try
            {
                connection.Open();
                log.Info("La connexion con la base de datos esta establizido con existo");
            }
            catch (Exception e)
            {
                log.InfoFormat("Se produjo un error durante el establecimiento de la conexión con la base de datos. {0}", e.Message);
                return CreaResultadoError(e.Message);
            }

            try
            {
                var sqlCommand = this.prepararComando(connection, PS_ANULADA_PASAPORTE_DURANTE_NUEVO_PASAPORTE_EMITIDO);

                this.definirParametrosPSAnularPasaporteDuranteNuevoPasaporteEmitido(codigoOficinaConsular, numeroPassaporte, tipoDocumento, numeroDocumento, apellidoPaterno,
                    apellidoMaterno, nombre, sexo, fechaNacimiento, fechaAnulaBaja, operador, tipoPassaporte, sqlCommand);

                sqlCommand.ExecuteNonQuery();
                var pOut = sqlCommand.Parameters["@resultado"];
                resultado = CreaResultadoError((Int32)pOut.Value, String.Empty);
            }
            catch (Exception e)
            {
                log.InfoFormat("Se produjo un error durante la ejecuccion del procedimiento almacenado {0}", e.Message);
                resultado = CreaResultadoError(e.Message);
            }
            finally
            {
                connection.Close();
            }

            return resultado;

        }

        public Resultado anularPasaporte(string numeroPassaporteAAnular, string codigoOficinaConsular, string tipoDocumento, string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre, string sexo, DateTime fechaNacimiento, DateTime fechaAnulaBaja, string dependencia, string operador, string tipoPassaporte, string motivoAnula)
        {
            var resultado = new Resultado() { NumeroEstado = 1 };
            var connection = new SqlConnection(ConnectionString);

            try
            {
                connection.Open();
                log.Info("La connexion con la base de datos esta establizido con existo");
            }
            catch (Exception e)
            {
                log.InfoFormat("Se produjo un error durante el establecimiento de la conexión con la base de datos. {0}", e.Message);
                return CreaResultadoError(e.Message);
            }

            try
            {
                var sqlCommand = this.prepararComando(connection, PS_ANULADA_PASAPORTE);

                this.definirParametrosPSAnularPasaporte(numeroPassaporteAAnular, codigoOficinaConsular, tipoDocumento, numeroDocumento, apellidoPaterno,
                    apellidoMaterno, nombre, sexo, fechaNacimiento, fechaAnulaBaja, dependencia, operador, tipoPassaporte, motivoAnula , sqlCommand);

                sqlCommand.ExecuteNonQuery();
                var pOut = sqlCommand.Parameters["@resultado"];
                resultado = CreaResultadoError((Int32)pOut.Value, String.Empty);
            }
            catch (Exception e)
            {
                log.InfoFormat("Se produjo un error durante la ejecuccion del procedimiento almacenado {0}", e.Message);
                resultado = CreaResultadoError(e.Message);
            }
            finally
            {
                connection.Close();
            }

            return resultado;

        }

        private void definirParametrosPSAnularPasaporteDuranteNuevoPasaporteEmitido(string codigoOficinaConsular, string numeroPassaporte, string tipoDocumento, string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre, string sexo, DateTime fechaNacimiento, DateTime fechaAnulaBaja, string operador, string tipoPassaporte, SqlCommand sqlCommand)
        {
            sqlCommand.Parameters.Add(new SqlParameter("@codimisi", SqlDbType.VarChar, 20) { Value = codigoOficinaConsular ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@num_pasbio", SqlDbType.VarChar, 15) { Value = numeroPassaporte ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@peru_tipdoc1", SqlDbType.VarChar, 3) { Value = tipoDocumento ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@peru_numdoc1", SqlDbType.VarChar, 18) { Value = numeroDocumento ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@pers_apepat", SqlDbType.VarChar, 26) { Value = apellidoPaterno ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@pers_apemat", SqlDbType.VarChar, 26) { Value = apellidoMaterno ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@pers_nomb", SqlDbType.VarChar, 26) { Value = nombre ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@pers_sexo", SqlDbType.Char, 1) { Value = sexo ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@pers_fecnac", SqlDbType.DateTime) { Value = fechaNacimiento == null ? (object)DBNull.Value : fechaNacimiento });
            sqlCommand.Parameters.Add(new SqlParameter("@anula_baja_fecha", SqlDbType.DateTime) { Value = fechaAnulaBaja == null ? (object)DBNull.Value : fechaAnulaBaja });
            sqlCommand.Parameters.Add(new SqlParameter("@dsm_nomusuario", SqlDbType.VarChar, 100) { Value = operador ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@tip_pasaporte", SqlDbType.VarChar, 1) { Value = tipoPassaporte ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@resultado", SqlDbType.Int) { Direction = ParameterDirection.Output });
        }


        private void definirParametrosPSAnularPasaporte(string numeroPassaporteAAnular, string codigoOficinaConsular, string tipoDocumento, string numeroDocumento, string apellidoPaterno, string apellidoMaterno, string nombre, string sexo, DateTime fechaNacimiento, DateTime fechaAnulaBaja,string dependencia, string operador, string tipoPassaporte, String motivoAnula, SqlCommand sqlCommand)
        {
            sqlCommand.Parameters.Add(new SqlParameter("@num_pasbio", SqlDbType.VarChar, 15) { Value = numeroPassaporteAAnular ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@codimisi", SqlDbType.VarChar, 20) { Value = codigoOficinaConsular ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@peru_tipdoc1", SqlDbType.VarChar, 3) { Value = tipoDocumento ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@peru_numdoc1", SqlDbType.VarChar, 18) { Value = numeroDocumento ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@pers_apepat", SqlDbType.VarChar, 26) { Value = apellidoPaterno ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@pers_apemat", SqlDbType.VarChar, 26) { Value = apellidoMaterno ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@pers_nomb", SqlDbType.VarChar, 26) { Value = nombre ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@pers_sexo", SqlDbType.Char, 1) { Value = sexo ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@pers_fecnac", SqlDbType.DateTime) { Value = fechaNacimiento == null ? (object)DBNull.Value : fechaNacimiento });
            sqlCommand.Parameters.Add(new SqlParameter("@anula_baja_fecha", SqlDbType.DateTime) { Value = fechaAnulaBaja == null ? (object)DBNull.Value : fechaAnulaBaja });
            sqlCommand.Parameters.Add(new SqlParameter("@dependencia", SqlDbType.VarChar) { Value = dependencia ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@dsm_nomusuario", SqlDbType.VarChar, 100) { Value = operador ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@tip_pasaporte", SqlDbType.VarChar, 1) { Value = tipoPassaporte ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@motivo_anuala", SqlDbType.VarChar, 60) { Value = motivoAnula ?? (object)DBNull.Value });
            sqlCommand.Parameters.Add(new SqlParameter("@resultado", SqlDbType.Int) { Direction = ParameterDirection.Output });
        }

        private SqlCommand prepararComando(SqlConnection connection, string procedimento)
        {
            var sqlCommand = new SqlCommand();
            sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
            sqlCommand.CommandText = procedimento;
            sqlCommand.Connection = connection;
            return sqlCommand;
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
    }
}