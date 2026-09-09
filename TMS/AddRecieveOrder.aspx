<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddRecieveOrder.aspx.cs"
    Inherits="AddRecieveOrder" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Tailor Management System : Receive Worker</title>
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
        function pageLoad() {
            if (document.getElementById("rptOrderDetail_ctl00_rptWorker_ctl00_txtQuntity") == null) {
                document.getElementById("<%=txtWorkerName.ClientID %>").focus();
            }
            else {
                document.getElementById("rptOrderDetail_ctl00_rptWorker_ctl00_txtQuntity").focus();
            }
        }
        function WorkerSelected(source, eventArgs) {
            document.getElementById("<%=hfWorkerID.ClientID %>").value = eventArgs.get_value();
            document.getElementById("<%=btnDummay.ClientID %>").click();
        }

        function validateQuantity(txtQty, txtQty2, hfQty) {
            var qty1 = 0;
            var qty2 = 0;
            if (parseInt(txtQty.value) > 0) {
                qty1 = txtQty.value;
            }
            else {
                qty1 = 0;
            }

            if (parseInt(txtQty2.value) > 0) {
                qty2 = txtQty2.value;
            }
            else {
                qty2 = 0;
            }

            if (parseInt(qty1) + parseInt(qty2) > hfQty) {
                alert('You Can not Enter Quantity More Than Issued Quantity(s)');
                txtQty.value = 0;
                txtQty2.value = 0;
            }

        }
</script>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="wrapper">    
                <div class="header">
                    <div class="mtitle">
                        <a href="#">Receive Worker</a></div>
                </div>
                <div class="sub-header">
                    <div class="subtitle">
                        <p>
                            <a href="Default.aspx">Home </a>&gt; <a href="Order.aspx">Process Order </a>&gt; Receive Worker
                        </p>
                        <div class="clear">
                        </div>
                    </div>
                </div>
                <div class="content">                
                    <div class="addorder">
                        <asp:UpdatePanel ID="upIssue" runat="server">
                            <ContentTemplate>            
                        <div class="field">
                            <label>
                                Worker Name</label>
                            <asp:TextBox ID="txtWorkerName" runat="server"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="aceWorkerName" runat="server" TargetControlID="txtWorkerName"
                                ServicePath="wsTailor.asmx" MinimumPrefixLength="1" CompletionInterval="500"
                                CompletionSetCount="10" EnableCaching="true" FirstRowSelected="true" ServiceMethod="GetWorkers"
                                OnClientItemSelected="WorkerSelected">
                            </cc1:AutoCompleteExtender>
                            <asp:HiddenField ID="hfWorkerID" runat="server" />
                            <asp:HiddenField ID="hfOrderStatus" runat="server" />
                            <span style="display: none;">
                                <asp:Button ID="btnDummay" runat="server" OnClick="btnDummay_Click" />
                            </span>
                        </div>
                        <div id="product_info">
                        </div>
                        <div class="field" id="details_assign">
                            <asp:Repeater ID="rptOrderDetail" runat="server" OnItemDataBound="rptOrderDetail_ItemDataBound">
                                <ItemTemplate>
                                    <div style="font-size: 14px; font-weight: normal">
                                        <%# Eval("ManualOrderNo")%>
                                        <asp:HiddenField ID="hfIssueOrderID" runat="server" Value='<%# Eval("intID")%>' />
                                        <asp:HiddenField ID="hfOrderID" runat="server" Value='<%# Eval("intOrderID")%>' />
                                    </div>
                                    <asp:Repeater ID="rptWorker" runat="server" OnItemDataBound="rptWorker_ItemDataBound">
                                        <ItemTemplate>
                                            <table class="winfo">
                                                <tbody>
                                                    <tr>
                                                        <td>
                                                            <%# Eval("strProductName")%>
                                                            <asp:HiddenField ID="hfProductID" runat="server" Value='<%# Eval("intProductID")%>' />
                                                            <asp:HiddenField ID="hfOrderDetailID" runat="server" Value='<%# Eval("intOrderDetailID")%>' />
                                                        </td>
                                                        <td>
                                                            <%# Eval("intQuantity")%>
                                                            <asp:HiddenField ID="hfQuantity" runat="server" Value='<%# Eval("intQuantity")%>' />
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtQuntity" runat="server" placeholder="Finished"></asp:TextBox>                                                            
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtQuntity2" runat="server" placeholder="InProcess"></asp:TextBox>                                                            
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                                <div align="center">
                            <asp:Button ID="btnAdd" runat="server" Text="Receive Order" CssClass="buttonaddworker"
                                OnClick="btnAdd_Click" />
                        </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        
                    </div>                
                </div>                
    <div class="footer">
        <p>
            © copyright By <a href="http://www.fastservices.pk/" target="_blank">Fast Services.
            </a>
        </p>
    </div>
    </div>
    </form>
    <script type="text/javascript" language="javascript">
   Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(BeginRequestHandler);
   function BeginRequestHandler(sender, args) {
       var oControl = args.get_postBackElement();
       oControl.value = "Wait...";
       oControl.disabled = true;
   }
</script>
</body>
</html>