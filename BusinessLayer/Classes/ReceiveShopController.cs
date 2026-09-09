using System;
using System.Data;
using DatabaseLayer;
using DataAccessLayer;

namespace BusinessLayer
{
    public class ReceiveShopController
    {
        public int InsertReceiveShop(int intOrderID, string ManualOrderNo, int intCustomerID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertReceiveShop mOrder = new uspInsertReceiveShop();
                mOrder.Connection = mConnection;
                mOrder.intOrderID = intOrderID;
                mOrder.ManualOrderNo = ManualOrderNo;
                mOrder.intCustomerID = intCustomerID;
                mOrder.ExecuteQuery();
                return mOrder.intID;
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

        public bool InsertReceiveShopDetail(int intReciveShopID, int intProductID, int intQuantity, int intOrderDetailID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertReceiveShopDetail mOrderDetail = new uspInsertReceiveShopDetail();
                mOrderDetail.Connection = mConnection;
                mOrderDetail.intReciveShopID = intReciveShopID;
                mOrderDetail.intProductID = intProductID;
                mOrderDetail.intQuantity = intQuantity;
                mOrderDetail.intOrderDetailID = intOrderDetailID;
                return mOrderDetail.ExecuteQuery();                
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
    }
}