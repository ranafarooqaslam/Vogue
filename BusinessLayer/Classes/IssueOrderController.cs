using System;
using System.Data;
using DatabaseLayer;
using DataAccessLayer;

namespace BusinessLayer
{
    public class IssueOrderController
    {
        public int InsertIssueOrder(int intOrderID, DateTime dtIssueOrderDate)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertIssueOrder mOrder = new uspInsertIssueOrder();
                mOrder.Connection = mConnection;
                mOrder.intOrderID = intOrderID;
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

        public bool InsertIssueOrderDetail(int intIssueOrderID, int intWorkerID, int intProductID, int intQuantity, int intOrderDetailID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertIssueOrderDetail mOrderDetail = new uspInsertIssueOrderDetail();
                mOrderDetail.Connection = mConnection;
                mOrderDetail.intIssueOrderID = intIssueOrderID;
                mOrderDetail.intWorkerID = intWorkerID;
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

        public int InsertIssueOrder2(int intReceiveShopID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertIssueOrder2 mOrder = new uspInsertIssueOrder2();
                mOrder.Connection = mConnection;
                mOrder.intReceiveShopID = intReceiveShopID;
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

        public bool InsertIssueOrderDetail2(int intIssueOrderID, int intWorkerID, int intProductID, int intQuantity, int intOrderDetailID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertIssueOrderDetail2 mOrderDetail = new uspInsertIssueOrderDetail2();
                mOrderDetail.Connection = mConnection;
                mOrderDetail.intIssueOrderID = intIssueOrderID;
                mOrderDetail.intWorkerID = intWorkerID;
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