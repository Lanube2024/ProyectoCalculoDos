using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace ProyectoCalculo.Data
{
    public class ProyectoCalculoContext : DbContext
    {
        // You can add custom code to this file. Changes will not be overwritten.
        // 
        // If you want Entity Framework to drop and regenerate your database
        // automatically whenever you change your model schema, please use data migrations.
        // For more information refer to the documentation:
        // http://msdn.microsoft.com/en-us/data/jj591621.aspx
    
        public ProyectoCalculoContext() : base("name=ProyectoCalculoContext")
        {
        }

        public System.Data.Entity.DbSet<ProyectoCalculo.Models.RutaSegmento> RutaSegmentoes { get; set; }

        public System.Data.Entity.DbSet<ProyectoCalculo.Models.TipoVehiculo> TipoVehiculoes { get; set; }
    }
}
