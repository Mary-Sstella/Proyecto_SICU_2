using System;
using Oracle.ManagedDataAccess.Client;

namespace DAL
{
    public abstract class BaseRepository : IDisposable
    {
        protected readonly string _connectionString;

        public BaseRepository()
        {
            _connectionString = "User Id=C##ADMIN_SICU;Password=admin123;Data Source=146.190.152.236:1521/XE";
        }
        protected OracleConnection CrearConexion()
        {
            return Conection.GetInstancia().CrearConexion();
        }

        public void Dispose()
        {
        }
    }
}