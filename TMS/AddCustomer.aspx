<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddCustomer.aspx.cs" Inherits="AddCustomer" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="shortcut icon" href="images/favicon.ico" />
    <title>Tailor Management System : Add Customer </title>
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

     <script type="text/javascript">
         $('document').ready(function () {
             $('#cblProduct label').each(function () {
                 $(this).replaceWith("<span>" + $(this).html() + "</span>"); 
             }); 
        }); 
     </script> 
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="wrapper">
        <div class="header">
            <div class="mtitle">
                <a href="#">Add Customer</a></div>
        </div>
        <div class="sub-header">
            <div class="subtitle">
                <p>
                    <a href="Default.aspx">Home </a>&gt; <a href="Customer.aspx">Customer </a>&gt; Add Customer
                </p>
                <div class="clear">
                </div>
            </div>
        </div>
        <div class="content">
            <div class="addworker">                
                <div class="field">
                    <label>
                        Customer Name 
                        <asp:RequiredFieldValidator id="rfvName" runat="server" ControlToValidate="txtCustomerName" ErrorMessage="*">
                        </asp:RequiredFieldValidator>
                        <span style="color: #FF0000">|</span>
                    </label>                    
                    <asp:TextBox ID="txtCustomerName" runat="server" MaxLength="30"></asp:TextBox>                    
                </div>
                <div class="field">
                    <label>
                        Customer Contact No                         
                        <span style="color: #FF0000">|</span>
                    </label>                    
                    <asp:TextBox ID="txtCustomerPhone" runat="server" MaxLength="30"></asp:TextBox>    
                    <cc1:FilteredTextBoxExtender ID="ftbeCustomerPhone"
                   TargetControlID="txtCustomerPhone" runat="server" ValidChars="-0123456789_,">
                    </cc1:FilteredTextBoxExtender>                
                </div>
                <div class="field">
                    <label>
                        Customer Email</label>
                    <asp:TextBox ID="txtCustomerEmail" runat="server" MaxLength="30"></asp:TextBox>
                </div>
                <div class="field">
                    <label>
                        Customer Address1</label>
                    <asp:TextBox ID="txtCustomerAddress1" runat="server" MaxLength="255"></asp:TextBox>
                </div>
                <div class="field">
                    <label>
                        Customer Address2</label>
                    <asp:TextBox ID="txtCustomerAddress2" runat="server" MaxLength="255"></asp:TextBox>
                </div>
                <div class="field">
                    <label>
                        Customer Date Of Birth</label>
                    <asp:TextBox ID="txtCustomerDOB" runat="server"></asp:TextBox>
                    <cc1:CalendarExtender ID="ceCustomerDOB" runat="server" Format="dd-MMM-yyyy" PopupButtonID="txtCustomerDOB"
                        TargetControlID="txtCustomerDOB">
                    </cc1:CalendarExtender>
                </div>
                <div class="field">
                    <label>
                        Remarks</label>
                    <asp:TextBox ID="txtRemarks" runat="server" MaxLength="255"></asp:TextBox>
                </div>
                <div align="center">
                    <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="buttonaddworker" 
                        onclick="btnAdd_Click"/>
                </div>
            </div>
        </div>
    </div>
    <div class="footer">
        <p>
            © copyright By <a href="http://www.fastservices.pk/" target="_blank">Fast Services.
            </a>
        </p>
    </div>
    </form>
</body>
</html>
