<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IssueOrder.aspx.cs" Inherits="IssueOrder" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Tailor Management System : View Issue Order </title>
    <link rel="shortcut icon" href="images/favicon.ico" />
    <link type="text/css" rel="stylesheet" href="css/style.css" charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
     <script type="text/javascript" src="js/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/script.js"></script>
    <script type="text/javascript">
        $(window).scroll(function () {
            if ($(this).scrollTop() > 1) {
                $('.sub-header').addClass("sticky");
            }
            else {
                $('.sub-header').removeClass("sticky");
            }
        });
</script>
</head>
<body>
    <form id="form1" runat="server">
    <div class="wrapper">
        <div class="header">
            <div class="mtitle">
                <a href="#">View Issue Orders</a></div>
        </div>
        <div class="sub-header">
            <div class="subtitle">
                <p>
                    <a href="Default.aspx">Home </a>&gt; <a href="Order.aspx">Order </a>&gt; View Issue
                    Orders
                </p>
                <span class="addmember"><a href="AddIssueOrder.aspx">
                    <img src="images/addmember.ico" alt=""></a></span>
                <div class="clear">
                </div>
            </div>
        </div>
        <div class="content">
        <div class="addorder">
            <div class="field">
            <table width="100%">
                <tr>
                    <td style="width:90%" valign="bottom">
                        <label>
                            Search <span style="color: #FF0000">|</span>
                        </label>
                        <asp:TextBox ID="txtSearch" runat="server"></asp:TextBox>                                                  
                    </td>
                    <td style="width:10%" valign="bottom">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CausesValidation="false"
                            CssClass="buttonaddworker" onclick="btnSearch_Click"/>
                    </td>
                </tr>
            </table> 
            </div>
        </div>
            <asp:Repeater ID="rptIssueOrder" runat="server" OnItemDataBound="rptIssueOrder_ItemDataBound">
                <ItemTemplate>
                    <table class="issueview">
                        <tbody>
                            <tr>
                                <td>
                                    Order ID:
                                </td>
                                <td>
                                    <%# Eval("ManualOrderNo")%>
                                   
                                </td>
                                <td>
                                </td>
                            </tr>
                            <tr>
                                 <td>
                                    Customer:
                                </td>
                                <td>
                                    <%# Eval("strCustomerName")%>
                                    <asp:HiddenField ID="hfOrderID" runat="server" Value='<%# Eval("intOrderID")%>' />
                                </td>
                                <td>
                                </td>
                            </tr>
                            <tr>
                                <th style="width: 33%; font-size: 0.8em;">
                                    Worker 
                                </th>
                                <th style="width: 33%; font-size: 0.8em;">
                                    Product 
                                </th>
                                <th style="width: 33%; font-size: 0.8em;">
                                     Quantity
                                </th>
                            </tr>
                            <asp:Repeater ID="rptIssueOrderDetail" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td style="width: 33%; font-size: 14px; text-align: center !important;">
                                            <%# Eval("strWorkerName")%>
                                        </td>
                                        <td style="width: 33%; font-size: 14px; text-align: center !important;">
                                            <%# Eval("strProductName")%>
                                        </td>
                                        <td style="width: 33%; font-size: 14px; text-align: center !important;">
                                            <%# Eval("intQuantity")%>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <a style="padding: 7px 0px; font-size: 14px; color: #ff0000; display: block; width: 100%;
                        border-bottom: 1px solid #dddddd; margin-bottom: 10px;" href="JavaScript:if(confirm('Confirm Delete?')==true){window.location='/clients/app/vieworder.php?Action=Del&CusID=12';}">
                        DELETE</a>
                    <hr>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <div class="footer">
            <p>
                © copyright By <a href="http://www.fastservices.pk/" target="_blank">Fast Services.
                </a>
            </p>
        </div>
    </div>
    </form>
</body>
</html>
