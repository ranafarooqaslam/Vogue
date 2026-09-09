<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReportCustomerOrderHistory.aspx.cs"
    Inherits="ReportCustomerOrderHistory" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Tailor Management System : Customer Order History</title>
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
    <script type="text/javascript">
        function CustomerSelected(source, eventArgs) {
            document.getElementById("<%=hfCustomerID.ClientID %>").value = eventArgs.get_value();
            document.getElementById("<%=btnDummay.ClientID %>").click();
        }
</script>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="upIssue" runat="server">
        <ContentTemplate>
            <div class="wrapper">
                <div class="header">
                    <div class="mtitle">
                        <a href="#">Customer Order History</a></div>
                </div>
                <div class="sub-header">
                    <div class="subtitle">
                        <p>
                            <a href="Default.aspx">Home </a>&gt; <a href="Report.aspx">Reports </a>&gt; Customer Order History
                        </p>
                        <div class="clear">
                        </div>
                    </div>
                </div>
                <div class="content">
                    <div class="addorder">
                        <div class="field">
                            <label>Customer Name</label>
                            <asp:TextBox ID="txtCustomerName" runat="server"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="aceCustomerName" runat="server" TargetControlID="txtCustomerName"
                                ServicePath="wsTailor.asmx" MinimumPrefixLength="1" CompletionInterval="500"
                                CompletionSetCount="10" EnableCaching="true" FirstRowSelected="true" ServiceMethod="GetCustomers2"
                                OnClientItemSelected="CustomerSelected">
                            </cc1:AutoCompleteExtender>
                            <asp:HiddenField ID="hfCustomerID" runat="server" />
                            <span style="display: none;">
                                <asp:Button ID="btnDummay" runat="server" OnClick="btnDummay_Click" />
                            </span>
                        </div>                    
                        <div class="fieldworker">
                           <div class="workername">    
                            <table width="100%" border="0" cellspacing="0" cellpadding="2">
                                <tr>
                                    <td style="width: 50%;">
                                      <span>Order No</span>
                                     </td>
                                    <td style="width: 50%;">
                                        <span>Order Date</span>
                                    </td>
                                </tr>
                   
                            </table>                        
                            </div>
                        </div>
                        <div class="field" id="details_assign">
                            <asp:Repeater ID="rptOrderDetail" runat="server">
                                <ItemTemplate>
                                    <div style="font-size: 14px; font-weight: normal">
                                        <table class="winfo">
                                            <tbody>
                                                <tr>
                                                    <td>
                                                        <%# Eval("ManualOrderNo")%>                                                        
                                                    </td>
                                                    <td>                                                        
                                                        <%#DataBinder.Eval(Container.DataItem, "dtOrderdate", "{0:dd-MMM-yyyy}")%>
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>                                    
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>                        
                    </div>
                </div>
                <div class="footer">
                    <p>
                        © copyright By <a href="http://www.fastservices.pk/" target="_blank">Fast Services.
                        </a>
                    </p>
                </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    </form>
</body>
</html>
