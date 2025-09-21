using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace DisInfo.Data
{
    public class DisInfoContext : DbContext
    {
        // You can add custom code to this file. Changes will not be overwritten.
        // 
        // If you want Entity Framework to drop and regenerate your database
        // automatically whenever you change your model schema, please use data migrations.
        // For more information refer to the documentation:
        // http://msdn.microsoft.com/en-us/data/jj591621.aspx
    
        public DisInfoContext() : base("name=DisInfoContext")
        {
        }

        public System.Data.Entity.DbSet<DisInfo.Models.District> Districts { get; set; }

        public System.Data.Entity.DbSet<DisInfo.Models.Thana> Thanas { get; set; }
    }
}
