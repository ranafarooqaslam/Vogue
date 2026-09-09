using System;
using System.Data;
using DatabaseLayer;
using DataAccessLayer;

namespace BusinessLayer
{
    public class OrderController
    {
        public int InsertOrder(string strManualOrderNo, int intCustomerID, DateTime dtOrderdate, DateTime dtTryDate, DateTime dtDeliveryDate, string strNotes, string strImagePath)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertOrder mOrder = new uspInsertOrder();
                mOrder.Connection = mConnection;
                mOrder.strManualOrderNo = strManualOrderNo;
                mOrder.intCustomerID = intCustomerID;
                mOrder.dtOrderdate = dtOrderdate;
                mOrder.dtTryDate = dtTryDate;
                mOrder.dtDeliveryDate = dtDeliveryDate;
                mOrder.strNotes = strNotes;
                mOrder.strImagePath = strImagePath;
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

        public bool UpdateOrder(int intID, string strManualOrderNo, int intCustomerID, DateTime dtTryDate, DateTime dtDeliveryDate, string strNotes, string strImagePath)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspUpdateOrder mOrder = new uspUpdateOrder();
                mOrder.Connection = mConnection;
                mOrder.intID = intID;
                mOrder.strManualOrderNo = strManualOrderNo;
                mOrder.intCustomerID = intCustomerID;                
                mOrder.dtTryDate = dtTryDate;
                mOrder.dtDeliveryDate = dtDeliveryDate;
                mOrder.strNotes = strNotes;
                mOrder.strImagePath = strImagePath;
                return mOrder.ExecuteQuery();            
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

        public bool InsertOrderDetail(int intOrderID, int intProductID, int intQuantity)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspInsertOrderDetail mOrderDetail = new uspInsertOrderDetail();
                mOrderDetail.Connection = mConnection;
                mOrderDetail.intOrderID = intOrderID;
                mOrderDetail.intProductID = intProductID;
                mOrderDetail.intQuantity = intQuantity;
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

        public bool DeleteOrder(int intID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspDeleteOrder mOrder = new uspDeleteOrder();
                mOrder.Connection = mConnection;
                mOrder.intID = intID;
                return mOrder.ExecuteQuery();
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

        public bool DeleteOrderDetail(int intOrderID, int intProductID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspDeleteOrderDetail mOrder = new uspDeleteOrderDetail();
                mOrder.Connection = mConnection;
                mOrder.intOrderID = intOrderID;
                mOrder.intProductID = intProductID;
                return mOrder.ExecuteQuery();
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

        public DataTable GetOrders(int intID, int TypeID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspGetOrders mOrder = new uspGetOrders();
                mOrder.Connection = mConnection;
                mOrder.intID = intID;
                mOrder.TypeID = TypeID;

                DataTable dt = mOrder.ExecuteTable();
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

        public DataTable GetOrders(string strSearchText, int TypeID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspGetOrders mOrder = new uspGetOrders();
                mOrder.Connection = mConnection;
                mOrder.strSearchText = strSearchText;
                mOrder.TypeID = TypeID;

                DataTable dt = mOrder.ExecuteTable();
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

        public DataTable GetOrderDetail(int intID, int intType)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspGetOrderDetail mOrderDetail = new uspGetOrderDetail();
                mOrderDetail.Connection = mConnection;
                mOrderDetail.intID = intID;
                mOrderDetail.intType = intType;
                DataTable dt = mOrderDetail.ExecuteTable();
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

        public DataTable GetWorkerOrderDetail(int intID, int intWorkerID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspGetWorkerOrderDetail mOrderDetail = new uspGetWorkerOrderDetail();
                mOrderDetail.Connection = mConnection;
                mOrderDetail.intID = intID;
                mOrderDetail.intWorkerID = intWorkerID;
                DataTable dt = mOrderDetail.ExecuteTable();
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

        public DataTable GetOrderTracking(int SearchID, int TypeID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspGetOrderTrackingData mOrderDetail = new uspGetOrderTrackingData();
                mOrderDetail.Connection = mConnection;
                mOrderDetail.SearchID = SearchID;
                mOrderDetail.TypeID = TypeID;
                DataTable dt = mOrderDetail.ExecuteTable();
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

        public DataTable GetOrderTracking(int TypeID, DateTime DateFrom, DateTime DateTo)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspGetOrderTrackingData mOrderDetail = new uspGetOrderTrackingData();
                mOrderDetail.Connection = mConnection;                
                mOrderDetail.TypeID = TypeID;
                mOrderDetail.DateFrom = DateFrom;
                mOrderDetail.DateTo = DateTo;
                DataTable dt = mOrderDetail.ExecuteTable();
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

        public DataTable GetOrderTracking(int SearchID, int TypeID, DateTime DateFrom, DateTime DateTo)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspGetOrderTrackingData mOrderDetail = new uspGetOrderTrackingData();
                mOrderDetail.Connection = mConnection;
                mOrderDetail.TypeID = TypeID;
                mOrderDetail.SearchID = SearchID;
                mOrderDetail.DateFrom = DateFrom;
                mOrderDetail.DateTo = DateTo;
                DataTable dt = mOrderDetail.ExecuteTable();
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

        public DataTable GetOrderTracking(string SearchIDs, int TypeID, DateTime DateFrom, DateTime DateTo)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspGetOrderTrackingData2 mOrderDetail = new uspGetOrderTrackingData2();
                mOrderDetail.Connection = mConnection;
                mOrderDetail.TypeID = TypeID;
                mOrderDetail.SearchIDs = SearchIDs;
                mOrderDetail.DateFrom = DateFrom;
                mOrderDetail.DateTo = DateTo;
                DataTable dt = mOrderDetail.ExecuteTable();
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

        public DataTable GetOrderLedger(int intOrderID)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspGetOrderLedgerDate mOrder = new uspGetOrderLedgerDate();
                mOrder.Connection = mConnection;
                mOrder.intOrderID = intOrderID;
                DataTable dt = mOrder.ExecuteTable();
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

        public DataTable GetOrderCount(int TypeID, DateTime DateFrom, DateTime DateTo,string ProductIDs)
        {
            IDbConnection mConnection = null;
            try
            {
                mConnection = ProviderFactory.GetConnection();
                mConnection.Open();
                uspGetOrderCount mOrderDetail = new uspGetOrderCount();
                mOrderDetail.Connection = mConnection;
                mOrderDetail.TypeID = TypeID;
                mOrderDetail.DateFrom = DateFrom;
                mOrderDetail.DateTo = DateTo;
                mOrderDetail.ProductIDs = ProductIDs;
                DataTable dt = mOrderDetail.ExecuteTable();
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