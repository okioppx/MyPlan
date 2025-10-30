using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1
{
    public class DBService
    {
        private readonly string connectionString;
        public DBService(string _connectionString)
        {
            connectionString = _connectionString;
        }
    }
}
