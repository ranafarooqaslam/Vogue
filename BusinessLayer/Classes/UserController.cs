using System;
using System.Data;
using DatabaseLayer;
using DataAccessLayer;

namespace BusinessLayer
{
    public class UserController
    {
        public DataTable GetUsers(int intID, string strUserName, string strPassword)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspGetUsers mUser = new uspGetUsers();
                mUser.Connection = mConnection;
                mUser.intID = intID;
                mUser.strUserName = strUserName;
                mUser.strPassword = strPassword;
                DataTable dt = mUser.ExecuteTable();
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