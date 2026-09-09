using System;
using System.Data;
using DatabaseLayer;
using DataAccessLayer;

namespace BusinessLayer
{
    public class ShopController
    {
        public int InsertShop(int intReceiveOrderID, DateTime dtShopDate)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertShop mOrder = new uspInsertShop();
                mOrder.Connection = mConnection;
                mOrder.intReceiveOrderID = intReceiveOrderID;
                mOrder.dtShopDate = dtShopDate;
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

        public bool InsertShopDetail(int intShopID, int intProductID, int intQuantity, int intOrderDetailID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertShopDetail mOrderDetail = new uspInsertShopDetail();
                mOrderDetail.Connection = mConnection;
                mOrderDetail.intShopID = intShopID;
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

        public int InsertShop2(int intReceiveOrderID, DateTime dtShopDate)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertShop2 mOrder = new uspInsertShop2();
                mOrder.Connection = mConnection;
                mOrder.intReceiveOrderID = intReceiveOrderID;
                mOrder.dtShopDate = dtShopDate;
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

        public bool InsertShopDetail2(int intShopID, int intProductID, int intQuantity, int intOrderDetailID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertShopDetail2 mOrderDetail = new uspInsertShopDetail2();
                mOrderDetail.Connection = mConnection;
                mOrderDetail.intShopID = intShopID;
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