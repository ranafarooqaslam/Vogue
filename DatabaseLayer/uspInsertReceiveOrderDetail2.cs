using System;
using System.Data;
using DataAccessLayer;
namespace DatabaseLayer
{
	public class uspInsertReceiveOrderDetail2
	{
		#region Private Members
		private string sp_Name = "uspInsertReceiveOrderDetail2" ;
		private IDbConnection m_connection;
		private IDbTransaction m_transaction;
		private int m_intReceiveOrderID;
		private int m_intIssueOrderID;
		private int m_intReceiveShopID;
		private int m_intWorkerID;
		private int m_intProductID;
		private int m_intQuantity;
        private int m_intQuantity2;
        private int m_intOrderDetailID;
		#endregion
		#region Public Properties
		public int intReceiveOrderID
		{
			set
			{
				m_intReceiveOrderID = value ;
			}
			get
			{
				return m_intReceiveOrderID;
			}
		}
		public int intIssueOrderID
		{
			set
			{
				m_intIssueOrderID = value ;
			}
			get
			{
				return m_intIssueOrderID;
			}
		}
		public int intReceiveShopID
		{
			set
			{
				m_intReceiveShopID = value ;
			}
			get
			{
				return m_intReceiveShopID;
			}
		}
		public int intWorkerID
		{
			set
			{
				m_intWorkerID = value ;
			}
			get
			{
				return m_intWorkerID;
			}
		}
		public int intProductID
		{
			set
			{
				m_intProductID = value ;
			}
			get
			{
				return m_intProductID;
			}
		}
		public int intQuantity
		{
			set
			{
				m_intQuantity = value ;
			}
			get
			{
				return m_intQuantity;
			}
		}
        public int intQuantity2
        {
            set
            {
                m_intQuantity2 = value;
            }
            get
            {
                return m_intQuantity2;
            }
        }
        public int intOrderDetailID
        {
            set { m_intOrderDetailID = value; }
            get { return m_intOrderDetailID; }
        }

		public IDbConnection  Connection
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
		public IDbTransaction  Transaction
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
		public uspInsertReceiveOrderDetail2()
		{
		}
		#endregion
		#region public Methods
		public bool  ExecuteQuery()
		{
			try
			{
			    IDbCommand cmd = ProviderFactory.GetCommand(EnumProviders.SQLClient);
				cmd.CommandType =  CommandType.StoredProcedure;
				cmd.CommandText = sp_Name;
				cmd.Connection =   m_connection;
				if(m_transaction!=null)
				{
					cmd.Transaction = m_transaction;
				}
				GetParameterCollection(ref cmd);
				cmd.ExecuteNonQuery();
				return true;
			}
			catch(Exception e)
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
				if(m_transaction!=null)
				{
					command.Transaction = m_transaction;
				}
				GetParameterCollection(ref command);
				IDataReader dr = command.ExecuteReader();
				return dr;
			}
			catch(Exception exp)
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
				if(m_transaction!=null)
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
			catch(Exception exp)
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
				if(m_transaction!=null)
				{
					command.Transaction = m_transaction;
				}
				GetParameterCollection(ref command);
				object o;
				o = command.ExecuteScalar();


				return o.ToString();
			}
			catch(Exception exp)
			{
				throw exp;
			}
			finally
			{
			}
		}
		public void FirstReader(IDataReader dr)
		{
			if(dr.Read())
			{
				m_intReceiveOrderID= Convert.ToInt32(dr["intReceiveOrderID"]);
				m_intIssueOrderID= Convert.ToInt32(dr["intIssueOrderID"]);
				m_intReceiveShopID= Convert.ToInt32(dr["intReceiveShopID"]);
				m_intWorkerID= Convert.ToInt32(dr["intWorkerID"]);
				m_intProductID= Convert.ToInt32(dr["intProductID"]);
				m_intQuantity= Convert.ToInt32(dr["intQuantity"]);
                m_intQuantity2 = Convert.ToInt32(dr["intQuantity2"]);
			}
		}
		public void GetParameterCollection(ref IDbCommand cmd)
		{
			IDataParameterCollection pparams = cmd.Parameters;
			IDataParameter parameter ;
			parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
			parameter.ParameterName = "@intReceiveOrderID" ; 
			parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.Int);
			if(m_intReceiveOrderID==0)
			{
				parameter.Value = DBNull.Value;
			}
			else
			{
				parameter.Value = m_intReceiveOrderID;
			}
			pparams.Add(parameter);


			parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
			parameter.ParameterName = "@intIssueOrderID" ; 
			parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.Int);
			if(m_intIssueOrderID==0)
			{
				parameter.Value = DBNull.Value;
			}
			else
			{
				parameter.Value = m_intIssueOrderID;
			}
			pparams.Add(parameter);


			parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
			parameter.ParameterName = "@intReceiveShopID" ; 
			parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.Int);
			if(m_intReceiveShopID==0)
			{
				parameter.Value = DBNull.Value;
			}
			else
			{
				parameter.Value = m_intReceiveShopID;
			}
			pparams.Add(parameter);


			parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
			parameter.ParameterName = "@intWorkerID" ; 
			parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.Int);
			if(m_intWorkerID==0)
			{
				parameter.Value = DBNull.Value;
			}
			else
			{
				parameter.Value = m_intWorkerID;
			}
			pparams.Add(parameter);


			parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
			parameter.ParameterName = "@intProductID" ; 
			parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.Int);
			if(m_intProductID==0)
			{
				parameter.Value = DBNull.Value;
			}
			else
			{
				parameter.Value = m_intProductID;
			}
			pparams.Add(parameter);


			parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
			parameter.ParameterName = "@intQuantity" ; 
			parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.Int);
			if(m_intQuantity==0)
			{
				parameter.Value = DBNull.Value;
			}
			else
			{
				parameter.Value = m_intQuantity;
			}
			pparams.Add(parameter);


            parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
            parameter.ParameterName = "@intQuantity2";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.Int);
            if (m_intQuantity2 == 0)
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_intQuantity2;
            }
            pparams.Add(parameter);


            parameter = ProviderFactory.GetParameter(EnumProviders.SQLClient);
            parameter.ParameterName = "@intOrderDetailID";
            parameter.DbType = ProviderFactory.GetDBType(EnumProviders.SQLClient, EnumDBTypes.Int);
            if (m_intOrderDetailID == 0)
            {
                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = m_intOrderDetailID;
            }
            pparams.Add(parameter);


		}
		#endregion
	}
}