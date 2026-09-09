using System;
using System.Data;
using DatabaseLayer;
using DataAccessLayer;

namespace BusinessLayer
{
    public class CustomerController
    {
        public bool InsertCustomer(string strCustomerName, string strCustomerPhone, string strCustomerEmail, string strCustomerAddress1, string strCustomerAddress2, string strRemarks, DateTime dtCustomerDOB)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertCustomer mCustomer = new uspInsertCustomer();
                mCustomer.Connection = mConnection;
                mCustomer.strCustomerName = strCustomerName;
                mCustomer.strCustomerPhone = strCustomerPhone;
                mCustomer.strCustomerEmail = strCustomerEmail;
                mCustomer.strCustomerAddress1 = strCustomerAddress1;
                mCustomer.strCustomerAddress2 = strCustomerAddress2;
                mCustomer.strRemarks = strRemarks;
                mCustomer.dtCustomerDOB = dtCustomerDOB;
                return mCustomer.ExecuteQuery();                
            }
            catch (Exception exp)
            {
                return false;
            }
            finally
            {
                if (mConnection != null && mConnection.State == ConnectionState.Open)
                {
                    mConnection.Close();
                }
            }
        }

        public bool UpdateCustomer(int intID, string strCustomerName, string strCustomerPhone, string strCustomerEmail, string strCustomerAddress1, string strCustomerAddress2, string strRemarks, DateTime dtCustomerDOB)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspUpdateCustomer mCustomer = new uspUpdateCustomer();
                mCustomer.Connection = mConnection;
                mCustomer.intID = intID;
                mCustomer.strCustomerName = strCustomerName;
                mCustomer.strCustomerPhone = strCustomerPhone;
                mCustomer.strCustomerEmail = strCustomerEmail;
                mCustomer.strCustomerAddress1 = strCustomerAddress1;
                mCustomer.strCustomerAddress2 = strCustomerAddress2;
                mCustomer.strRemarks = strRemarks;
                mCustomer.dtCustomerDOB = dtCustomerDOB;
                return mCustomer.ExecuteQuery();
            }
            catch (Exception exp)
            {
                return false;
            }
            finally
            {
                if (mConnection != null && mConnection.State == ConnectionState.Open)
                {
                    mConnection.Close();
                }
            }
        }

        public DataTable GetCustomers(int intID, string strSearchText)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspGetCustomers mCustomer = new uspGetCustomers();
                mCustomer.Connection = mConnection;
                mCustomer.intID = intID;
                mCustomer.strSearchText = strSearchText;
                DataTable dt = mCustomer.ExecuteTable();
                return dt;
            }
            catch (Exception exp)
            {
                return null;
            }
            finally
            {
                if (mConnection != null && mConnection.State == ConnectionState.Open)
                {
                    mConnection.Close();
                }
            }
        }

        public bool DeleteCustomer(int intID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspDeleteCustomer mCustomer = new uspDeleteCustomer();
                mCustomer.Connection = mConnection;
                mCustomer.intID = intID;
                return mCustomer.ExecuteQuery();
            }
            catch (Exception exp)
            {
                return false;
            }
            finally
            {
                if (mConnection != null && mConnection.State == ConnectionState.Open)
                {
                    mConnection.Close();
                }
            }
        }

        public DataTable SearchDatabase(int intType, string strText)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspSearchDatabase mSearch = new uspSearchDatabase();
                mSearch.Connection = mConnection;
                mSearch.intType = intType;
                mSearch.strText = strText;
                DataTable dt = mSearch.ExecuteTable();
                return dt;
            }
            catch (Exception exp)
            {
                return null;
            }
            finally
            {
                if (mConnection != null && mConnection.State == ConnectionState.Open)
                {
                    mConnection.Close();
                }
            }
        }

        public DataTable GetCustomerID(string CustomerName, string CustomerPhone)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspGetCustomerID mCustomer = new uspGetCustomerID();
                mCustomer.Connection = mConnection;
                mCustomer.CustomerName = CustomerName;
                mCustomer.CustomerPhone = CustomerPhone;
                DataTable dt = mCustomer.ExecuteTable();
                return dt;
            }
            catch (Exception exp)
            {
                return null;
            }
            finally
            {
                if (mConnection != null && mConnection.State == ConnectionState.Open)
                {
                    mConnection.Close();
                }
            }
        }
    }
}