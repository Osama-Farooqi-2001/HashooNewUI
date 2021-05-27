using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HRMS.Data
{
    //Partial Class implementation for DBContext Entities, defining constructor for connection string.
    public partial class Entities
    {
        public Entities(string connString)
            :base(connString)
        {
        }
    }
}
