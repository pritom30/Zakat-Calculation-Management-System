using System;
using System.Data;
using System.Data.SqlClient;

namespace FormStart
{
    internal class DataAccess
    {
        private SqlConnection connection;
        private SqlCommand command;
        private SqlDataAdapter sda;
        private DataSet ds;

        public DataSet Ds
        {
            get { return this.ds; }
            set { this.ds = value; }
        }

        public SqlDataAdapter Sda
        {
            get { return this.sda; }
            set { this.sda = value; }
        }

        public SqlConnection Connection
        {
            get { return this.connection; }
            set { this.connection = value; }
        }

        public SqlCommand Command
        {
            get { return this.command; }
            set { this.command = value; }
        }

        public DataAccess()
        {
            connection = new SqlConnection(
                "Server=localhost\\MSSQLSERVER03;" +
                "Database=Zakat;" +
                "Trusted_Connection=True;" +
                "TrustServerCertificate=True;"
            );
        }

        public string LoginOnUserRole(string username, string password)
        {
            string sql = "SELECT Password, Role FROM USERS WHERE Username = @Username;";
            SqlDataReader reader = null;

            try
            {
                Command = new SqlCommand(sql, connection);
                Command.Parameters.AddWithValue("@Username", username);

                if (connection.State == ConnectionState.Closed)
                {
                    connection.Open();
                }

                reader = Command.ExecuteReader();

                if (reader.Read())
                {
                    string dbPassword = reader["Password"].ToString();

                    if (dbPassword == password)
                    {
                        return reader["Role"].ToString();
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception("Login Error: " + ex.Message);
            }
            finally
            {
                if (reader != null && !reader.IsClosed)
                {
                    reader.Close();
                }

                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public DataTable ExecuteQueryTable(string sql)
        {
            try
            {
                Command = new SqlCommand(sql, connection);
                Sda = new SqlDataAdapter(Command);
                Ds = new DataSet();

                Sda.Fill(Ds);

                if (Ds.Tables.Count > 0)
                {
                    return Ds.Tables[0];
                }

                return new DataTable();
            }
            catch (Exception ex)
            {
                throw new Exception("Database Query Error: " + ex.Message);
            }
        }

        public int ExecuteQuery(string sql)
        {
            try
            {
                Command = new SqlCommand(sql, connection);

                if (connection.State == ConnectionState.Closed)
                {
                    connection.Open();
                }

                int rowsAffected = Command.ExecuteNonQuery();

                return rowsAffected;
            }
            catch (Exception ex)
            {
                throw new Exception("Database Execute Error: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public Tuple<string, string> GetUserDetails(string username)
        {
            string sql = "SELECT FullName, ID FROM UserInfo WHERE Username = @Username;";
            SqlDataReader reader = null;

            try
            {
                Command = new SqlCommand(sql, connection);
                Command.Parameters.AddWithValue("@Username", username);

                if (connection.State == ConnectionState.Closed)
                {
                    connection.Open();
                }

                reader = Command.ExecuteReader();

                if (reader.Read())
                {
                    string fullName = reader["FullName"].ToString();
                    string displayId = reader["ID"].ToString();

                    return Tuple.Create(fullName, displayId);
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception("User Details Error: " + ex.Message);
            }
            finally
            {
                if (reader != null && !reader.IsClosed)
                {
                    reader.Close();
                }

                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public DataTable GetDonationHistory()
        {
            string sql = @"
SELECT 
    donation_id,
    user_id,
    ISNULL(amount, 0) AS amount,
    sender_number,
    trx_id,
    payment_method,
    payment_status,
    donated_at
FROM dbo.DONATIONS";

            return ExecuteQueryTable(sql);
        }
    }
}