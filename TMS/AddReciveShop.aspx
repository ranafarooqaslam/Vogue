<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddReciveShop.aspx.cs" Inherits="AddIssueOrder" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Tailor Management System : Issue Order </title>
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
            if (document.getElementById("rpProduct_ctl00_txtQuntity") == null) {
                document.getElementById("<%=txtOrderNo.ClientID %>").focus();
            }
            else {
                document.getElementById("rpProduct_ctl00_cbSelect").focus();
            }
        }
        function OrderSelected(source, eventArgs) {
            document.getElementById("<%=hfOrderID.ClientID %>").value = eventArgs.get_value();
            document.getElementById("<%=hfName.ClientID %>").value = 'Customer Name : ';
            document.getElementById("<%=hfName2.ClientID %>").value = eventArgs.get_text().substring(eventArgs.get_text().indexOf('-') + 1);
            document.getElementById("<%=btnDummay.ClientID %>").click();
        }

        function validateQuantity(txtQty, hfQty) {
            var EnteredValue = txtQty.value;

            if (parseInt(EnteredValue) > hfQty) {
                alert('You Can not Enter Quantity More Than Ordered Quantity(s)');
                txtQty.value = hfQty;
            }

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
                        <a href="#">Receive Shop</a></div>
                </div>
                <div class="sub-header">
                    <div class="subtitle">
                        <p>
                            <a href="Default.aspx">Home </a>&gt; <a href="Order.aspx">Process Order </a>&gt; Receive Shop
                        </p>
                        <div class="clear">
                        </div>
                    </div>
                </div>
                <div class="content">
                    <div class="addorder">
                        <div class="field">
                            <label>
                                Manual Order No / Customer Name</label>
                            <asp:TextBox ID="txtOrderNo" runat="server"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="aceOrderNo" runat="server" TargetControlID="txtOrderNo"
                                ServicePath="wsTailor.asmx" MinimumPrefixLength="1" CompletionInterval="500"
                                CompletionSetCount="10" EnableCaching="true" FirstRowSelected="true" ServiceMethod="GetOrders2"
                                OnClientItemSelected="OrderSelected">
                            </cc1:AutoCompleteExtender>
                            <asp:HiddenField ID="hfOrderID" runat="server" />
                            <span style="display: none;">
                                <asp:Button ID="btnDummay" runat="server" OnClick="btnDummay_Click" />
                            </span>
                        </div>
                        <div id="product_info">
                        </div>
                        <div class="field" id="details_assign">
                            <div style="padding: 10px 0px; border-top: 1px solid #dddddd; border-bottom: 1px solid #dddddd;
                                margin-bottom: 7px;">
                                <asp:Label ID="lblName" runat="server" Text=""></asp:Label>
                                <asp:HiddenField ID="hfName" runat="server" />
                                <span class="cusinfoorder">
                                    <asp:Label ID="lblName2" runat="server" Text=""></asp:Label>
                                    <asp:HiddenField ID="hfName2" runat="server" />
                                </span>
                            </div>
                             <asp:Repeater ID="rpProduct" runat="server" 
                                onitemdatabound="rpProduct_ItemDataBound">
                                <ItemTemplate>
                                    <table class="winfo">
                                        <tbody>
                                            <tr>
                                                <td>
                                                    <%# Eval("strProductName")%>
                                                    <asp:HiddenField ID="hfProductID" runat="server" Value='<%# Eval("intProductID")%>' />
                                                    <asp:HiddenField ID="hfOrderDetailID" runat="server" Value='<%# Eval("OrderDetailID")%>' />
                                                </td>
                                                <td>
                                                    <asp:CheckBox ID="cbSelect" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtQuntity" runat="server"  ></asp:TextBox>
                                                    <asp:HiddenField ID="hfQuantity" runat="server" Value='<%# Eval("intQuantity")%>' />
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </ItemTemplate>
                            </asp:Repeater>                           
                        </div>
                        <div align="center">
                            <asp:Button ID="btnAdd" runat="server" Text="Receive Shop" CssClass="buttonaddworker"
                                OnClick="btnAdd_Click" />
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