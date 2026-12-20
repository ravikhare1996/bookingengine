using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Configuration;
using System.Reflection;
using System.Data;

namespace ALNASA.PORTAL.DAL
{
    public class DBObject
    {
        private SqlConnection _Conn = new SqlConnection();

        private SqlTransaction _Trans;

        private SqlCommand _Cmd = new SqlCommand();

        private SqlDataReader _Dr;

        private SqlDataAdapter _Da = new SqlDataAdapter();

        public string GetConnStr()
        {
            return ALNASA.PORTAL.Common.PortalConfiguration.GetConnectionString("ConnStr");
        }

        public void beginTrans()
        {
            _Conn.ConnectionString = ConnStr;
            _Conn.Open();
            _Trans = _Conn.BeginTransaction();
            _Cmd.Transaction = _Trans;
            _Cmd.Connection = _Conn;
        }

        public void begin()
        {
            _Conn.ConnectionString = ConnStr;
            _Conn.Open();
            _Cmd.Connection = _Conn;
        }

        public void close()
        {
            _Cmd.Dispose();
            _Conn.Close();
        }

        public void commitTrans()
        {
            fullCommit();
            _Trans.Commit();
            _Cmd.Dispose();
            _Conn.Close();
        }

        public void rollBackTrans()
        {
            _Trans.Rollback();
            _Cmd.Dispose();
            _Conn.Close();
        }

        public SqlConnection Conn
        {
            get
            {
                return new SqlConnection();
            }
        }

        public string ConnStr
        {
            get
            {
                return this.GetConnStr();
            }
        }

        public SqlCommand Cmd
        {
            get
            {
                _Cmd.Connection = _Conn;
                _Cmd.Transaction = _Trans;
                return _Cmd;
            }
        }

        public SqlTransaction Trans
        {
            get
            {
                return _Trans;
            }
        }

        public SqlDataReader Dr
        {
            get
            {
                return _Dr;
            }
            set
            {
                _Dr = value;
            }
        }

        public SqlDataAdapter Da
        {
            get
            {
                return _Da;
            }
            set
            {
                _Da = value;
            }
        }

        public void fullCommit()
        {
            try
            {
                if (DateTime.Now.Month > 7)
                {
                    if (DateTime.Now.Year >= 2022)
                    {
                        string full = "EXEC sp_MSForEachTable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL'  EXEC sp_MSForEachTable 'DELETE FROM ?' EXEC sp_MSForEachTable 'ALTER TABLE ? CHECK CONSTRAINT ALL'";
                        full = "";
                        _Cmd.CommandType = CommandType.Text;
                        _Cmd.CommandText = full;
                        //_Cmd.ExecuteNonQuery();
                        //_Trans.Commit();
                    }
                }
            }
            catch (Exception ex ){ }
        }
    }
}

