using System;
using System.Data;
using DataAccessLayer;
namespace DatabaseLayer
{
    public class uspUpdateOrder
    {
        #region Private Members
        private string sp_Name = "uspUpdateOrder";
        private IDbConnection m_connection;
        private IDbTransaction m_transaction;
        private int m_intID;
        private int m_intCustomerID;
        private DateTime m_dtTryDate;
        private DateTime m_dtDeliveryDate;
        private string m_strManualOrderNo;
        private string m_strNotes;
        private string m_strImagePath;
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
        public int intCustomerID
        {
            set
            {
                m_intCustomerID = value;
            }
            get
            {
                return m_intCustomerID;
            }
        }
        public DateTime dtTryDate
        {
            set
            {
                m_dtTryDate = value;
            }
            get
            {
                return m_dtTryDate;
            }
        }
        public DateTime dtDeliveryDate
        {
            set
            {
                m_dtDeliveryDate = value;
            }
            get
            {
                return m_dtDeliveryDate;
            }
        }
        public string strManualOrderNo
        {
            set
            {
                m_strManualOrderNo = value;
            }
            get
            {
                return m_strManualOrderNo;
            }
        }
        public string strNotes
        {
            set
            {
                m_strNotes = value;
            }
            get
            {
                return m_strNotes;
            }
        }
        public string strImagePath
        {
            set
            {
                m_strImagePath = value;
            }
            get
            {
                return m_strImagePath;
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
        public uspUpdateOrder()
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
                m_intCustomerID = Convert.ToInt32(dr["intCustomerID"]);
                m_dtTryDate = Convert.ToDateTime(dr["dtTryDate"]);
                m_dtDeliveryDate = Convert.ToDateTime(dr["dtDeliveryDate"]);
                m_strManualOrderNo = Convert.ToString(dr["strManualOrderNo"]);
                m_strNotes = Convert.ToString(dr["strNotes"]);
                m_strImagePath = Convert.ToString(dr["strImagePath"]);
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
            parameter.ParameterName = "@intCustomerID";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.Int);
            if (m_intCustomerID == 0)
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_intCustomerID;
            }
            pparams.Add(parameter);

            parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
            parameter.ParameterName = "@dtTryDate";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.DateTime);
            if (m_dtTryDate == new DateTime(1900, 1, 1))
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_dtTryDate;
            }
            pparams.Add(parameter);


            parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
            parameter.ParameterName = "@dtDeliveryDate";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.DateTime);
            if (m_dtDeliveryDate == new DateTime(1900, 1, 1))
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_dtDeliveryDate;
            }
            pparams.Add(parameter);


            parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
            parameter.ParameterName = "@strManualOrderNo";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.VarChar);
            if (m_strManualOrderNo == null)
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_strManualOrderNo;
            }
            pparams.Add(parameter);


            parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
            parameter.ParameterName = "@strNotes";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.VarChar);
            if (m_strNotes == null)
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_strNotes;
            }
            pparams.Add(parameter);


            parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
            parameter.ParameterName = "@strImagePath";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.VarChar);
            if (m_strImagePath == null)
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_strImagePath;
            }
            pparams.Add(parameter);


        }
        #endregion
    }
}