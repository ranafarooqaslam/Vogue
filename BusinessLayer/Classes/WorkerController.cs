using System;
using System.Data;
using DatabaseLayer;
using DataAccessLayer;

namespace BusinessLayer
{
    public class WorkerController
    {
        public int InsertWorker(string strWorkerName, string strWorkerPhone, string strCNIC, string strWorkerAddress)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertWorker mWorker = new uspInsertWorker();
                mWorker.Connection = mConnection;
                mWorker.strWorkerName = strWorkerName;
                mWorker.strWorkerPhone = strWorkerPhone;
                mWorker.strCNIC = strCNIC;
                mWorker.strWorkerAddress = strWorkerAddress;
                mWorker.ExecuteQuery();
                return mWorker.intID;
            }
            catch (Exception exp)
            {
                return 0;
            }
            finally
            {
                if (mConnection != null && mConnection.State == ConnectionState.Open)
                {
                    mConnection.Close();
                }
            }
        }

        public bool UpdatetWorker(int intID, string strWorkerName, string strWorkerPhone, string strCNIC, string strWorkerAddress)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspUpdateWorker mWorker = new uspUpdateWorker();
                mWorker.Connection = mConnection;
                mWorker.intID = intID;
                mWorker.strWorkerName = strWorkerName;
                mWorker.strWorkerPhone = strWorkerPhone;
                mWorker.strCNIC = strCNIC;
                mWorker.strWorkerAddress = strWorkerAddress;
                return mWorker.ExecuteQuery();                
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

        public bool DeleteWorker(int intID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspDeleteWorker mWorker = new uspDeleteWorker();
                mWorker.Connection = mConnection;
                mWorker.intID = intID;
                return mWorker.ExecuteQuery();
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

        public bool InsertWorkerProduct(int intWorkerID, int intProductID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertWorkerProduct mWorkerProduct = new uspInsertWorkerProduct();
                mWorkerProduct.Connection = mConnection;
                mWorkerProduct.intWorkerID = intWorkerID;
                mWorkerProduct.intProductID = intProductID;                
                return mWorkerProduct.ExecuteQuery();                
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

        public DataTable GetWorkers(int intID, string strSearchText)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspGetWorkers mWorkder = new uspGetWorkers();
                mWorkder.Connection = mConnection;
                mWorkder.intID = intID;
                mWorkder.strSearchText = strSearchText;
                DataTable dt = mWorkder.ExecuteTable();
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

        public DataTable GetWorkerProducts(int intWorkerID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspGetWorkerProducts mWorkderProduct = new uspGetWorkerProducts();
                mWorkderProduct.Connection = mConnection;
                mWorkderProduct.intWorkerID = intWorkerID;
                DataTable dt = mWorkderProduct.ExecuteTable();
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