using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SGACServices.data;

namespace SGACServices.data
{
    public abstract class AbstractSgacDao
    {
        // Propriedad para definir la conncectionString de la base de datos
        private string connectionString;

        /// <summary>
        /// Definir el Getter y Setter del connectionString
        /// </summary>
        public string ConnectionString
        {
            get
            {
                return connectionString;
            }
            set
            {
                connectionString = value;
            }
        }

        /// <summary>
        /// El contructor de la classe AbstractSgacDao
        /// </summary>
        /// <param name="connectionString"></param>
        public AbstractSgacDao(string connectionString)
        {
            this.ConnectionString = connectionString;
        }
    }
}
