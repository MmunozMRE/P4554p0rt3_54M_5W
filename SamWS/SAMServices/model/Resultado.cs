using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SAMServices.model
{
    [DataContract(Namespace = "rree.gob.pe/sam/webservices/model", Name = "Resultado")]
    public class Resultado
    {
        [DataMember]
        private int numeroEstado;
        [DataMember]
        private string messajeError;

        public int NumeroEstado
        {
            get { return numeroEstado; }
            set { numeroEstado = value; }
        }
        

        public string MessajeError
        {
            get { return messajeError; }
            set { messajeError = value; }
        }
    }
}
