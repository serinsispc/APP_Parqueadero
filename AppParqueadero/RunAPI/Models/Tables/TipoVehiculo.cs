using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppParqueadero.RunAPI.Models.Tables
{
    public class TipoVehiculo
    {
        public int id { set; get; }
        public string nombreTipoVehiculo { set; get; }
        public int estadoTipoVehiculo { set; get; }
        public string imagen { set; get; }
    }
}
