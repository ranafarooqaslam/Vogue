using System;
using System.Data;
using DataAccessLayer;
namespace DatabaseLayer
{
    public class uspUpdateWorker
    {
        #region Private Members
        private string sp_Name = "uspUpdateWorker";
        private IDbConnection m_connection;
        private IDbTransaction m_transaction;
        private int m_intID;
        private string m_strWorkerName;
        private string m_strWorkerPhone;
        private string m_strCNIC;
        private string m_strWorkerAddress;
        #endregion
        #region Public Properties
        public int intID
        {
            set
            {
                m_intID = value;
            }
            get
            {
                return m_intID;
            }
        }
        public string strWorkerName
        {
            set
            {
                m_strWorkerName = value;
            }
            get
            {
                return m_strWorkerName;
            }
        }
        public string strWorkerPhone
        {
            set
            {
                m_strWorkerPhone = value;
            }
            get
            {
                return m_strWorkerPhone;
            }
        }
        public string strCNIC
        {
            set
            {
                m_strCNIC = value;
            }
            get
            {
                return m_strCNIC;
            }
        }
        public string strWorkerAddress
        {
            set
            {
                m_strWorkerAddress = value;
            }
            get
            {
                return m_strWorkerAddress;
            }
        }


        public IDbConnection Connection
        {
            set
            {
                m_connection = value;
            }
            get
            {
                return m_connection;
            }
        }
        public IDbTransaction Transaction
        {
            set
            {
                m_transaction = value;
            }
            get
            {
                return m_transaction;
            }
        }
        #endregion
        #region Constructor
        public uspUpdateWorker()
        {
        }
        #endregion
        #region public Methods
        public bool ExecuteQuery()
        {
            try
            {
                IDbCommand cmd = ProviderFactory.GetCommand(EnumProviders.SQLClient);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = sp_Name;
                cmd.Connection = m_connection;
                if (m_transaction != null)
                {
                    cmd.Transaction = m_transaction;
                }
                GetParameterCollection(ref cmd);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
            }
        }
        public IDataReader ExecuteReader()
        {
            try
            {
                IDbCommand command = ProviderFactory.GetCommand(EnumProviders.SQLClient);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = sp_Name;
                command.Connection = m_connection;
                if (m_transaction != null)
                {
                    command.Transaction = m_transaction;
                }
                GetParameterCollection(ref command);
                IDataReader dr = command.ExecuteReader();
                return dr;
            }
            catch (Exception exp)
            {
                throw exp;
            }
            finally
            {
            }
        }
        public DataTable ExecuteTable()
        {
            try
            {
                IDbCommand command = ProviderFactory.GetCommand(EnumProviders.SQLClient);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = sp_Name;
                command.Connection = m_connection;
                if (m_transaction != null)
                {
                    command.Transaction = m_transaction;
                }
                GetParameterCollection(ref command);
                IDbDataAdapter da = ProviderFactory.GetAdapter(EnumProviders.SQLClient);
                da.SelectCommand = command;
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds.Tables[0];
            }
            catch (Exception exp)
            {
                throw exp;
            }
            finally
            {
            }
        }
        public string ExecuteScalar()
        {
            try
            {
                IDbCommand command = ProviderFactory.GetCommand(EnumProviders.SQLClient);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = sp_Name;
                command.Connection = m_connection;
                if (m_transaction != null)
                {
                    command.Transaction = m_transaction;
                }
                GetParameterCollection(ref command);
                object o;
                o = command.ExecuteScalar();


                return o.ToString();
            }
            catch (Exception exp)
            {
                throw exp;
            }
            finally
            {
            }
        }
        public void FirstReader(IDataReader dr)
        {
            if (dr.Read())
            {
                m_intID = Convert.ToInt32(dr["intID"]);
                m_strWorkerName = Convert.ToString(dr["strWorkerName"]);
                m_strWorkerPhone = Convert.ToString(dr["strWorkerPhone"]);
                m_strCNIC = Convert.ToString(dr["strCNIC"]);
                m_strWorkerAddress = Convert.ToString(dr["strWorkerAddress"]);
            }
        }
        public void GetParameterCollection(ref IDbCommand cmd)
        {
            IDataParameterCollection pparams = cmd.Parameters;
            IDataParameter parameter;
            parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
            parameter.ParameterName = "@intID";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.Int);
            if (m_intID == 0)
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_intID;
            }
            pparams.Add(parameter);


            parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
            parameter.ParameterName = "@strWorkerName";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.VarChar);
            if (m_strWorkerName == null)
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_strWorkerName;
            }
            pparams.Add(parameter);


            parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
            parameter.ParameterName = "@strWorkerPhone";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.VarChar);
            if (m_strWorkerPhone == null)
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_strWorkerPhone;
            }
            pparams.Add(parameter);


            parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
            parameter.ParameterName = "@strCNIC";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.VarChar);
            if (m_strCNIC == null)
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_strCNIC;
            }
            pparams.Add(parameter);


            parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
            parameter.ParameterName = "@strWorkerAddress";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.VarChar);
            if (m_strWorkerAddress == null)
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_strWorkerAddress;
            }
            pparams.Add(parameter);
        }
        #endregion
    }
}