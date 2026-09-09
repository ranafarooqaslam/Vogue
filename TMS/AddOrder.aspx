<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddOrder.aspx.cs" Inherits="AddOrder" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Tailor Management System : Add Order </title>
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
            document.getElementById("<%=txtCustomerName.ClientID %>").value = eventArgs.get_text().substring(eventArgs.get_text().indexOf('-') + 1);
            document.getElementById("<%=txtContactNo.ClientID %>").value = eventArgs.get_text().substring(0, eventArgs.get_text().indexOf('-'));
            document.getElementById("<%=txtOrderNo.ClientID %>").focus();
        }

        function CustomerSelected2(source, eventArgs) {
            document.getElementById("<%=hfCustomerID.ClientID %>").value = eventArgs.get_value();
            document.getElementById("<%=txtCustomerName.ClientID %>").value = eventArgs.get_text().substring(0, eventArgs.get_text().indexOf('-'));
            document.getElementById("<%=txtContactNo.ClientID %>").value = eventArgs.get_text().substring(eventArgs.get_text().indexOf('-') + 1);
            document.getElementById("<%=txtOrderNo.ClientID %>").focus();
        }
    </script>    
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
        <asp:UpdatePanel ID="upAddOrder" runat="server" UpdateMode="Always">
            <ContentTemplate>            
    <div class="wrapper">
        <div class="header">
            <div class="mtitle">
                <a href="#">Add Order</a></div>
        </div>
        <div class="sub-header">
            <div class="subtitle">
                <p>
                    <a href="Default.aspx">Home </a>&gt; Add Order
                </p>
                <span class="addmember"><a href="OrderView.aspx">
                    <img src="images/vorder.png" alt=""></a></span>
                <div class="clear">
                </div>
            </div>
        </div>
        <div class="content">
            <div class="addorder">                
                <asp:HiddenField ID="hfCustomerID" runat="server" Value="0" />
                <asp:HiddenField ID="hfOldOrderNo" runat="server" />
                <div class="field">
                    <label>
                        Contact No
                        <asp:RequiredFieldValidator ID="rfvContactNo" runat="server" ControlToValidate="txtContactNo"
                            ErrorMessage="*">
                        </asp:RequiredFieldValidator>                        
                        <span style="color: #FF0000">|</span>
                    </label>
                    <asp:TextBox ID="txtContactNo" runat="server"></asp:TextBox>                    
                    <cc1:AutoCompleteExtender ID="aceContactNo" runat="server" TargetControlID="txtContactNo"
                        ServicePath="wsTailor.asmx" MinimumPrefixLength="1" CompletionInterval="500"
                        CompletionSetCount="10" EnableCaching="true" FirstRowSelected="true" ServiceMethod="GetCustomers"
                        OnClientItemSelected="CustomerSelected">
                    </cc1:AutoCompleteExtender>
                    <label>
                        Customer Name
                        <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtCustomerName"
                            ErrorMessage="*">
                        </asp:RequiredFieldValidator>
                        <span style="color: #FF0000">|</span>
                    </label>
                    <asp:TextBox ID="txtCustomerName" runat="server"></asp:TextBox>                                        
                    <cc1:AutoCompleteExtender ID="aceCustomerName" runat="server" TargetControlID="txtCustomerName"
                        ServicePath="wsTailor.asmx" MinimumPrefixLength="1" CompletionInterval="500"
                        CompletionSetCount="10" EnableCaching="true" FirstRowSelected="true" ServiceMethod="GetCustomers2"
                        OnClientItemSelected="CustomerSelected2">
                    </cc1:AutoCompleteExtender>
                </div>            
                <div class="field">
                    <label>
                        Manual Order No <span style="color: #FF0000">|</span></label>
                    <asp:TextBox ID="txtOrderNo" runat="server" autocomplete="off"></asp:TextBox>
                </div>    
                <div class="field">
                    <label>
                        Try Date</label>
                    <asp:TextBox ID="txtTryDate" runat="server" autocomplete="off"></asp:TextBox>
                    <cc1:CalendarExtender ID="ceTryDate" runat="server" Format="dd-MMM-yyyy" PopupButtonID="txtTryDate"
                        TargetControlID="txtTryDate">
                    </cc1:CalendarExtender>
                </div>
                <div class="field">
                    <label>
                        Delivery date</label>
                    <asp:TextBox ID="txtDeliveryDate" runat="server" autocomplete="off"></asp:TextBox>                   
                    <cc1:CalendarExtender ID="ceDeliveryDate" runat="server" Format="dd-MMM-yyyy" PopupButtonID="txtDeliveryDate"
                        TargetControlID="txtDeliveryDate">
                    </cc1:CalendarExtender>
                </div>
                <div class="field">
                    <label>
                        Notes</label>
                    <asp:TextBox ID="txtNote" runat="server" TextMode="MultiLine" CssClass="notes"></asp:TextBox>
                </div>
                <div class="field">
                    <label> Select Customer Item</label>
                    <asp:Repeater ID="rptProduct" runat="server">
                        <ItemTemplate>
                            <div class="item">
                                <asp:CheckBox ID="cbProduct" runat="server" /><span><%# Eval("strProductName")%></span>
                                <asp:HiddenField ID="hfProduct" runat="server" Value='<%# Eval("intID")%>' />
                                <asp:TextBox ID="txtQuantity" CssClass="qty" runat="server"></asp:TextBox>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>                
                <div class="field">
                    <label>
                        Upload Image</label>
                    <asp:FileUpload ID="fuImage" runat="server" />
                </div>
                <div align="center">
                    <asp:Button ID="btnAdd" runat="server" Text="Add Order" CssClass="buttonaddworker"
                        OnClick="btnAdd_Click"/>
                </div>
            </div>
        </div>
        <div class="footer">
            <p>
                © copyright By <a href="http://www.fastservices.pk/" target="_blank">Fast Services.
                </a>
            </p>
        </div>
    </div>
        </ContentTemplate>
        </asp:UpdatePanel>
    <script type="text/javascript" language="javascript">
   Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(BeginRequestHandler);
   function BeginRequestHandler(sender, args) {
       var oControl = args.get_postBackElement();       
       if (oControl.value == "Add Order") {
           oControl.value = "Wait...";
           oControl.disabled = true;
       }
   }
</script>
    </form>
</body>
</html>
