using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace BaseDeDatos
{
    public abstract class DB
    {
        private string _connectionstring;
        protected SqlConnection? _connection;

        public DB(string server, string db)
        {

            _connectionstring = $"Server={server};Database={db};Trusted_Connection=True;TrustServerCertificate=True;";

        }

        public void Connect()
        {
            _connection = new SqlConnection(_connectionstring);
            _connection.Open();
        }

        public void Close()
        {
            if (_connection != null && _connection.State == System.Data.ConnectionState.Open)
            {
                _connection.Close();
            }
        }
    }
}
