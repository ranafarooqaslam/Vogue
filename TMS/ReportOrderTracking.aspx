<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReportOrderTracking.aspx.cs" Inherits="ReportOrderTracking" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title> Tailor Management System : Order Tracking</title>
    <script type="text/javascript" src="js/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/script.js"></script>
    <link rel="shortcut icon" href="images/favicon.ico" />
    <link type="text/css" rel="stylesheet" href="css/Popup.css"/>
    <link type="text/css" rel="stylesheet" href="css/style.css" charset="utf-8" />    
    <meta name="viewport" content="width=device-width, initial-scale=1" />    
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
        function ItemSelected(source, eventArgs) {
            document.getElementById("<%=hfSearchID.ClientID %>").value = eventArgs.get_value();
            document.getElementById("<%=btnDummay.ClientID %>").click();
        }
</script>

<script type="text/javascript">
    function pageLoad() {
        $(function () {
            $("[id*=cbProduct]").bind("click", function () {                
                if ($(this).is(":checked")) {
                    $("[id*=cblProduct] input").attr("checked", "checked");
                } else {
                    $("[id*=cblProduct] input").removeAttr("checked");
                }
            });
            $("[id*=cblProduct] input").bind("click", function () {
                if ($("[id*=cblProduct] input:checked").length == $("[id*=cblProduct] input").length) {
                    $("[id*=cbProduct]").attr("checked", "checked");
                } else {
                    $("[id*=cbProduct]").removeAttr("checked");
                }
            });
        });
    }
</script>
    <script type="text/javascript">
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        //Raised before processing of an asynchronous postback starts and the postback request is sent to the server.
        prm.add_beginRequest(BeginRequestHandler);
        // Raised after an asynchronous postback is finished and control has been returned to the browser.
        prm.add_endRequest(EndRequestHandler);
        function BeginRequestHandler(sender, args) {
            //Shows the modal popup - the update progress
            var popup = $find('<%= modalPopup.ClientID %>');
            if (popup != null) {
                popup.show();
            }
        }

        function EndRequestHandler(sender, args) {
            //Hide the modal popup - the update progress
            var popup = $find('<%= modalPopup.ClientID %>');
            if (popup != null) {
                popup.hide();
            }
        }
    </script>    
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div>
        <asp:UpdateProgress ID="UpdateProgress" runat="server">
            <ProgressTemplate>
                <asp:ImageButton ID="ImageButton10" runat="server" Height="28px" ImageUrl="~/images/imgProgress.gif"
                    Width="31px" />
            </ProgressTemplate>
        </asp:UpdateProgress>
        <cc1:ModalPopupExtender ID="modalPopup" runat="server" TargetControlID="UpdateProgress"
            PopupControlID="UpdateProgress" BackgroundCssClass="modalBackground">
        </cc1:ModalPopupExtender>
    </div>
    <asp:UpdatePanel ID="upIssue" runat="server">
        <ContentTemplate>
            <div class="wrapper">
                <div class="header">
                    <div class="mtitle">
                        <a href="#">Order Tracking</a></div>
                </div>
                <div class="sub-header">
                    <div class="subtitle">
                        <p>
                            <a href="Default.aspx">Home </a>&gt; Order Tracking
                        </p>
                        <div class="clear">
                        </div>
                    </div>
                </div>
                <div class="content">
                    <div class="addorder">
                        <div class="field2">
                            <asp:RadioButtonList ID="rblType" runat="server" Width="100%" 
                                AutoPostBack="True" onselectedindexchanged="rblType_SelectedIndexChanged">
                                <asp:ListItem Selected="true" Value="1" Text="By Order No"></asp:ListItem>
                                <asp:ListItem Value="2" Text="By Customer"></asp:ListItem>
                                <asp:ListItem Value="3" Text="By Worker"></asp:ListItem>
                                <asp:ListItem Value="4" Text="By Office"></asp:ListItem>
                                <asp:ListItem Value="5" Text="By Delivery Date"></asp:ListItem>
                                <asp:ListItem Value="6" Text="By Try Date"></asp:ListItem>
                            </asp:RadioButtonList>
                            </div>
                        <br />
                        <div class="field">
                            <label>
                                <asp:Label ID="lblTitle" runat="server" Text="Enter Text"></asp:Label>
                            </label>
                            <asp:TextBox ID="txtSearch" runat="server"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="aceSearch" runat="server" TargetControlID="txtSearch"
                                ServicePath="wsTailor.asmx" MinimumPrefixLength="1" CompletionInterval="100"
                                CompletionSetCount="10" EnableCaching="false" FirstRowSelected="true" 
                                ServiceMethod="GetOrderTrackingFilter"
                                UseContextKey="true" OnClientItemSelected="ItemSelected">
                            </cc1:AutoCompleteExtender>
                            <asp:HiddenField ID="hfSearchID" runat="server" />
                            <asp:HiddenField ID="hfType" runat="server" />
                              <label><asp:Label ID="lblFrom" Text="From" Visible="false" runat="server"></asp:Label> </label>
                              <asp:TextBox ID="txtDateFrom" runat="server" type="Date" Visible="false"></asp:TextBox>
                              <br />
                              <label><asp:Label ID="lblTo" Text="To" Visible="false" runat="server"></asp:Label> </label>
                              <asp:TextBox ID="txtDateTo" runat="server" type="Date" Visible="false"></asp:TextBox>
                              <br />
                              <asp:CheckBox ID="cbProduct" runat="server" Text="Product" Visible="false" Checked="true"/>
                              <br />
                                <asp:CheckBoxList ID="cblProduct" runat="server" Visible="false" Width="100%">
                                </asp:CheckBoxList>
                              <br />
                              <div align="center">
                              <asp:Button ID="btnShow" runat="server" Text="Show" Width="20%" Visible="false" 
                                      onclick="btnShow_Click"/>
                              </div>
                        </div>
                            <span style="display: none;">
                                <asp:Button ID="btnDummay" runat="server" OnClick="btnDummay_Click" />
                            </span>
                        </div>
                        <div class="field" id="details_assign">                            
                             <asp:Repeater ID="rpOrder" runat="server" OnItemDataBound="rpOrder_ItemDataBound">
                                <ItemTemplate>
                                    <span>Order No : </span><span class="viewwp">
                                        <%# Eval("ManualOrderNo")%></span>
                                    <div class="clear">
                                    </div>
                                    <br />
                                    <span>Customer Name : </span><span class="viewwp">
                                        <%# Eval("strCustomerName")%></span>
                                    <div class="clear">
                                    </div>
                                    <asp:HiddenField ID="hfOrderID" runat="server" Value='<%# Eval("intID")%>'/>
                                    <asp:Repeater ID="rpProduct" runat="server">
                                        <ItemTemplate>
                                            <table width="100%">
                                                <tr>
                                                    <td style="width:40%">
                                                        <%# Eval("strProductName")%>
                                                    </td>
                                                    <td style="width:30%">
                                                        <%# Eval("intQuantity")%>
                                                    </td>
                                                    <td style="width:40%">
                                                        <%# Eval("Status")%>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                    <div class="item"></div>
                					<br>
                                </ItemTemplate>
                            </asp:Repeater>
                            <asp:Repeater ID="rptOrder2" runat="server" OnItemDataBound="rptOrder2_ItemDataBound">
                                <ItemTemplate>
                                    <div style="font-size: 14px; font-weight: normal">
                                        <%# Eval("strProductName")%>    
                                        <asp:HiddenField ID="hfProductID" runat="server" Value='<%# Eval("intProductID")%>' />                                                    
                                        <asp:Repeater ID="rptDetail" runat="server">
                                            <ItemTemplate>
                                            <div style="font-size: 14px; font-weight: normal">
                                                <table class="winfo">
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                            </td>
                                                            <td>
                                                                <%#DataBinder.Eval(Container.DataItem, "Date", "{0:dd-MMM-yyyy}")%>
                                                            </td>
                                                            <td>
                                                                <%# Eval("intQuantity")%>
                                                            </td>                                                    
                                                            <td>
                                                                <%# Eval("Status")%>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </div>                                                                                    
                                            </ItemTemplate>
                                        </asp:Repeater>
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
