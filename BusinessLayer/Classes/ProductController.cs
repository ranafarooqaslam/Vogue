using System;
using System.Data;
using DatabaseLayer;
using DataAccessLayer;

namespace BusinessLayer
{
    public class ProductController
    {
        public DataTable GetProducts(int intID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspGetProduct mProduct = new uspGetProduct();
                mProduct.Connection = mConnection;
                mProduct.intID = intID;
                DataTable dt = mProduct.ExecuteTable();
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