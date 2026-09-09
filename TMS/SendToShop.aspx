<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SendToShop.aspx.cs" Inherits="SendToShop" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Tailor Management System : Send To Shop </title>
    <link rel="shortcut icon" href="images/favicon.ico" />
    <link type="text/css" rel="stylesheet" href="css/Popup.css" />
    <link type="text/css" rel="stylesheet" href="css/style.css" charset="utf-8" />
    <link type="text/css" rel="stylesheet" href="css/Popup.css" />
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
            if (document.getElementById("rptOrderDetail_ctl00_rptWorker_ctl00_cbSelect") == null) {
                //Do nothing
            }
            else {
                document.getElementById("rptOrderDetail_ctl00_rptWorker_ctl00_cbSelect").focus();
            }
        }

        function validateQuantity(txtQty, hfQty) {
            var EnteredValue = txtQty.value;

            if (parseInt(EnteredValue) > hfQty) {
                alert('You Can not Enter Quantity More Than Issued Quantity(s)');
                txtQty.value = hfQty;
            }
        }        
    </script>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="wrapper">
        <div class="header">
            <div class="mtitle">
                <a href="#">Send To Shop</a></div>
        </div>
        <div class="sub-header">
            <div class="subtitle">
                <p>
                    <a href="Default.aspx">Home </a>&gt; <a href="Order.aspx">Process Order </a>&gt;
                    Send To Shop
                </p>
                <div class="clear">
                </div>
            </div>
        </div>
        <div class="content">
            <div class="addorder">
                <asp:UpdatePanel ID="upIssue" runat="server">
                    <ContentTemplate>
                        <div class="field" id="details_assign">
                            <asp:Repeater ID="rptOrderDetail" runat="server" OnItemDataBound="rptOrderDetail_ItemDataBound">
                                <ItemTemplate>
                                    <div style="font-size: 14px; font-weight: normal">
                                        <%# Eval("ManualOrderNo")%>
                                        <asp:HiddenField ID="hfReceiveOrderID" runat="server" Value='<%# Eval("intID")%>' />
                                        <asp:HiddenField ID="hfOrderStatus" runat="server" Value='<%# Eval("Status")%>' />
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
                                                            <asp:CheckBox ID="cbSelect" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtQuntity" runat="server" Text='<%# Eval("intQuantity")%>'></asp:TextBox>
                                                            <asp:HiddenField ID="hfQuantity" runat="server" Value='<%# Eval("intQuantity")%>' />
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
                    <asp:Button ID="btnAdd" runat="server" Text="Send To Shop" CssClass="buttonaddworker"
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
