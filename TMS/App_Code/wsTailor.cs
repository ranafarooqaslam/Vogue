// Decompiled with JetBrains decompiler
// Type: wsTailor
// Assembly: App_Code, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 083D2A07-183A-4C19-A00A-9AE0728284C8
// Assembly location: C:\Hazrat Ali\.Net Reflector\App_Code.dll

using AjaxControlToolkit;
using BusinessLayer;
using System.Collections.Generic;
using System.Data;
using System.Web.Script.Services;
using System.Web.Services;

[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[ScriptService]
public class wsTailor : WebService
{
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    [WebMethod]
    public string[] GetCustomers(string prefixText, int count)
    {
        List<string> stringList = new List<string>();
        DataTable dataTable = new CustomerController().SearchDatabase(1, prefixText);
        for (int index = 0; index < dataTable.Rows.Count; ++index)
            stringList.Add(AutoCompleteExtender.CreateAutoCompleteItem(dataTable.Rows[index]["strCustomerPhone"].ToString(), dataTable.Rows[index]["intID"].ToString()));
        return stringList.ToArray();
    }

    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    [WebMethod]
    public string[] GetCustomers2(string prefixText, int count)
    {
        List<string> stringList = new List<string>();
        DataTable dataTable = new CustomerController().SearchDatabase(5, prefixText);
        for (int index = 0; index < dataTable.Rows.Count; ++index)
            stringList.Add(AutoCompleteExtender.CreateAutoCompleteItem(dataTable.Rows[index]["strCustomerName"].ToString(), dataTable.Rows[index]["intID"].ToString()));
        return stringList.ToArray();
    }

    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    [WebMethod]
    public string[] GetOrders(string prefixText, int count)
    {
        List<string> stringList = new List<string>();
        DataTable dataTable = new CustomerController().SearchDatabase(2, prefixText);
        for (int index = 0; index < dataTable.Rows.Count; ++index)
            stringList.Add(AutoCompleteExtender.CreateAutoCompleteItem(dataTable.Rows[index]["ManualOrderNo"].ToString(), dataTable.Rows[index]["intID"].ToString()));
        return stringList.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public string[] GetOrders2(string prefixText, int count)
    {
        List<string> stringList = new List<string>();
        DataTable dataTable = new CustomerController().SearchDatabase(6, prefixText);
        for (int index = 0; index < dataTable.Rows.Count; ++index)
            stringList.Add(AutoCompleteExtender.CreateAutoCompleteItem(dataTable.Rows[index]["ManualOrderNo"].ToString(), dataTable.Rows[index]["intID"].ToString()));
        return stringList.ToArray();
    }

    [ScriptMethod]
    [WebMethod]
    public string[] GetWorkers(string prefixText, int count)
    {
        List<string> stringList = new List<string>();
        DataTable dataTable = new CustomerController().SearchDatabase(3, prefixText);
        for (int index = 0; index < dataTable.Rows.Count; ++index)
            stringList.Add(AutoCompleteExtender.CreateAutoCompleteItem(dataTable.Rows[index]["strWorkerName"].ToString(), dataTable.Rows[index]["intID"].ToString()));
        return stringList.ToArray();
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod]
    public string[] GetOrderTrackingFilter(string prefixText, int count)
    {
        List<string> stringList = new List<string>();
        CustomerController customerController = new CustomerController();
        DataTable dataTable1 = new DataTable();
        if (this.Session["Type"].ToString() == "1")
        {
            DataTable dataTable2 = customerController.SearchDatabase(2, prefixText);
            for (int index = 0; index < dataTable2.Rows.Count; ++index)
                stringList.Add(AutoCompleteExtender.CreateAutoCompleteItem(dataTable2.Rows[index]["ManualOrderNo"].ToString(), dataTable2.Rows[index]["intID"].ToString()));
        }
        else if (this.Session["Type"].ToString() == "2")
        {
            DataTable dataTable2 = customerController.SearchDatabase(4, prefixText);
            for (int index = 0; index < dataTable2.Rows.Count; ++index)
                stringList.Add(AutoCompleteExtender.CreateAutoCompleteItem(dataTable2.Rows[index]["strCustomerName"].ToString(), dataTable2.Rows[index]["intID"].ToString()));
        }
        else if (this.Session["Type"].ToString() == "3")
        {
            DataTable dataTable2 = customerController.SearchDatabase(3, prefixText);
            for (int index = 0; index < dataTable2.Rows.Count; ++index)
                stringList.Add(AutoCompleteExtender.CreateAutoCompleteItem(dataTable2.Rows[index]["strWorkerName"].ToString(), dataTable2.Rows[index]["intID"].ToString()));
        }
        return stringList.ToArray();
    }
}