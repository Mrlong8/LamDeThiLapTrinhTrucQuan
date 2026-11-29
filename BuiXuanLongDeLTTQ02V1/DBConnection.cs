using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuiXuanLongDeLTTQ02V1
{
    public class DBConnection
    {
        string strConnect = @"Data Source=localhost\SQLEXPRESS; Initial Catalog=DuLieu; Integrated Security=True";

        SqlConnection sqlConnection = null;

        void OpenConnect()
        {
            sqlConnection = new SqlConnection(strConnect);
            if (sqlConnection.State != System.Data.ConnectionState.Open)
            {
                sqlConnection.Open();
            }
        }

        void CloseConnect()
        {
            if (sqlConnection.State != System.Data.ConnectionState.Closed)
            {
                sqlConnection.Close();
                sqlConnection.Dispose();
            }
        }

        public DataTable DaTaRender(string sql)
        {
            DataTable dt = new DataTable();
            OpenConnect();
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sql,sqlConnection);
            sqlDataAdapter.Fill(dt);
            CloseConnect();
            return dt;
        }
        public void DaTaChange(string sql)
        {
            OpenConnect();
            SqlCommand sqlDataAdapter = new SqlCommand();
            sqlDataAdapter.Connection = sqlConnection;
            sqlDataAdapter.CommandText = sql;
            sqlDataAdapter.ExecuteNonQuery();
            CloseConnect();
        }
    }
}
