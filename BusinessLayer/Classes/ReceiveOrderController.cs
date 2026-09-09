using System;
using System.Data;
using DatabaseLayer;
using DataAccessLayer;

namespace BusinessLayer
{
    public class ReceiveOrderController
    {
        public int InsertReceiveOrder(int intWorkerID, DateTime dtIssueOrderDate)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertReceiveOrder mOrder = new uspInsertReceiveOrder();
                mOrder.Connection = mConnection;
                mOrder.intWorkerID = intWorkerID;
                mOrder.dtIssueOrderDate = dtIssueOrderDate;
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

        public bool InsertReceiveOrderDetail(int intReceiveOrderID, int intIssueOrderID, int intOrderID, int intWorkerID, int intProductID, int intQuantity, int intQuantity2, int intOrderDetailID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertReceiveOrderDetail mOrderDetail = new uspInsertReceiveOrderDetail();
                mOrderDetail.Connection = mConnection;
                mOrderDetail.intReceiveOrderID = intReceiveOrderID;
                mOrderDetail.intIssueOrderID = intIssueOrderID;
                mOrderDetail.intOrderID = intOrderID;
                mOrderDetail.intWorkerID = intWorkerID;
                mOrderDetail.intProductID = intProductID;
                mOrderDetail.intQuantity = intQuantity;
                mOrderDetail.intQuantity2 = intQuantity2;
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

        public int InsertReceiveOrder2(int intWorkerID, DateTime dtIssueOrderDate)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertReceiveOrder2 mOrder = new uspInsertReceiveOrder2();
                mOrder.Connection = mConnection;
                mOrder.intWorkerID = intWorkerID;
                mOrder.dtIssueOrderDate = dtIssueOrderDate;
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

        public bool InsertReceiveOrderDetail2(int intReceiveOrderID, int intIssueOrderID, int intReceiveShopID, int intWorkerID, int intProductID, int intQuantity, int intQuantity2, int intOrderDetailID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertReceiveOrderDetail2 mOrderDetail = new uspInsertReceiveOrderDetail2();
                mOrderDetail.Connection = mConnection;
                mOrderDetail.intReceiveOrderID = intReceiveOrderID;
                mOrderDetail.intIssueOrderID = intIssueOrderID;
                mOrderDetail.intReceiveShopID = intReceiveShopID;
                mOrderDetail.intWorkerID = intWorkerID;
                mOrderDetail.intProductID = intProductID;
                mOrderDetail.intQuantity = intQuantity;
                mOrderDetail.intQuantity2 = intQuantity2;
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

        public DataTable GetWorkerRecive(int TYPE_ID, string strIDs)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspGetWorkerReceive_Shop mWorer = new uspGetWorkerReceive_Shop();
                mWorer.Connection = mConnection;
                mWorer.TYPE_ID = TYPE_ID;
                mWorer.strIDs = strIDs;
                DataTable dt = mWorer.ExecuteTable();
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