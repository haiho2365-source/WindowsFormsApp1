using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALQLBH
{
    public class DBconnect
    {
        protected SqlConnection conn = new SqlConnection( @"Data Source=B103PC03;Initial Catalog=QLBH;Integrated Security=True;");
    }
}
