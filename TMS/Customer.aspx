<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Customer.aspx.cs" Inherits="Customer" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Tailor Management System : Customer </title>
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
                <a href="#">Customers</a></div>
        </div>
        <div class="sub-header">
            <div class="subtitle">
                <p>
                    <a href="Default.aspx">Home </a>&gt; Customers
                </p>
                <span class="addmember"><a href="AddCustomer.aspx">
                    <img src="images/addmember.ico" alt=""></a></span>
                <div class="clear">
                </div>
            </div>
        </div>
        <div class="content">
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
            <div class="fieldworker">                
                    <asp:Repeater ID="rptCustomer" runat="server" 
                        onitemcommand="rptCustomer_ItemCommand">
                        <ItemTemplate>
                        <div class="workername">
                            <span>Customer Name : </span><span class="viewwp"><%# Eval("strCustomerName")%></span>
                            <div class="clear">
                            </div>
                            <span>Contact No : </span><span class="viewwp"><%# Eval("strCustomerPhone")%></span>
                            <div class="clear">
                            </div>
                            <span>Email : </span><span class="viewwp"><%# Eval("strCustomerEmail")%></span>
                            <div class="clear">
                            </div>
                            <span>Address 1 : </span><span class="viewwp"><%# Eval("strCustomerAddress1")%></span>
                            <div class="clear">
                            </div>
                            <span>Address 2 : </span><span class="viewwp"><%# Eval("strCustomerAddress2")%></span>
                            <div class="clear">
                            </div>
                            <span>Remarks : </span><span class="viewwp"><%# Eval("strRemarks")%></span>
                            <div class="clear">
                            </div>
                            <a style="text-transform: uppercase;" href="AddCustomer.aspx?CustomerID=<%# Eval("intID")%>">Edit</a>
                            <asp:LinkButton ID="btnDel" runat="server" CommandName="del" CommandArgument='<%# Eval("intID") %>' ToolTip="Delete Customer" OnClientClick="return confirm('Are you sure? you are going to delete this Worker.');">
                                DELETE
                            </asp:LinkButton>
                        </div>
                        </ItemTemplate>
                    </asp:Repeater>                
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
</body>
</html>
