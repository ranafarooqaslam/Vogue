using System;
using System.Data;
using DataAccessLayer;
namespace DatabaseLayer
{
    public class uspUpdateCustomer
    {
        #region Private Members
        private string sp_Name = "uspUpdateCustomer";
        private IDbConnection m_connection;
        private IDbTransaction m_transaction;
        private DateTime m_dtCustomerDOB;
        private string m_strCustomerName;
        private string m_strCustomerPhone;
        private string m_strCustomerEmail;
        private string m_strCustomerAddress1;
        private string m_strCustomerAddress2;
        private string m_strRemarks;
        private int m_intID;
        #endregion
        #region Public Properties
        public DateTime dtCustomerDOB
        {
            set
            {
                m_dtCustomerDOB = value;
            }
            get
            {
                return m_dtCustomerDOB;
            }
        }
        public string strCustomerName
        {
            set
            {
                m_strCustomerName = value;
            }
            get
            {
                return m_strCustomerName;
            }
        }
        public string strCustomerPhone
        {
            set
            {
                m_strCustomerPhone = value;
            }
            get
            {
                return m_strCustomerPhone;
            }
        }
        public string strCustomerEmail
        {
            set
            {
                m_strCustomerEmail = value;
            }
            get
            {
                return m_strCustomerEmail;
            }
        }
        public string strCustomerAddress1
        {
            set
            {
                m_strCustomerAddress1 = value;
            }
            get
            {
                return m_strCustomerAddress1;
            }
        }
        public string strCustomerAddress2
        {
            set
            {
                m_strCustomerAddress2 = value;
            }
            get
            {
                return m_strCustomerAddress2;
            }
        }
        public string strRemarks
        {
            set { m_strRemarks = value; }
            get { return m_strRemarks; }
        }
        public int intID
        {
            set { m_intID = value; }
            get { return m_intID; }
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
        public uspUpdateCustomer()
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
                m_dtCustomerDOB = Convert.ToDateTime(dr["dtCustomerDOB"]);
                m_strCustomerName = Convert.ToString(dr["strCustomerName"]);
                m_strCustomerPhone = Convert.ToString(dr["strCustomerPhone"]);
                m_strCustomerEmail = Convert.ToString(dr["strCustomerEmail"]);
                m_strCustomerAddress1 = Convert.ToString(dr["strCustomerAddress1"]);
                m_strCustomerAddress2 = Convert.ToString(dr["strCustomerAddress2"]);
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
            parameter.ParameterName = "@dtCustomerDOB";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.DateTime);
            if (m_dtCustomerDOB == new DateTime(1900, 1, 1))
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_dtCustomerDOB;
            }
            pparams.Add(parameter);


            parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
            parameter.ParameterName = "@strCustomerName";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.VarChar);
            if (m_strCustomerName == null)
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_strCustomerName;
            }
            pparams.Add(parameter);


            parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
            parameter.ParameterName = "@strCustomerPhone";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.VarChar);
            if (m_strCustomerPhone == null)
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_strCustomerPhone;
            }
            pparams.Add(parameter);


            parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
            parameter.ParameterName = "@strCustomerEmail";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.VarChar);
            if (m_strCustomerEmail == null)
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_strCustomerEmail;
            }
            pparams.Add(parameter);


            parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
            parameter.ParameterName = "@strCustomerAddress1";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.VarChar);
            if (m_strCustomerAddress1 == null)
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_strCustomerAddress1;
            }
            pparams.Add(parameter);


            parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
            parameter.ParameterName = "@strCustomerAddress2";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.VarChar);
            if (m_strCustomerAddress2 == null)
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_strCustomerAddress2;
            }
            pparams.Add(parameter);



            parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
            parameter.ParameterName = "@strRemarks";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.VarChar);
            if (m_strRemarks == null)
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_strRemarks;
            }
            pparams.Add(parameter);
        }
        #endregion
    }
}