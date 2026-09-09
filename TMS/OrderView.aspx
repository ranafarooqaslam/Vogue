<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OrderView.aspx.cs" Inherits="OrderView" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Tailor Management System : Order View </title>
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
                <a href="#">Order View</a></div>
        </div>
        <div class="sub-header">
            <div class="subtitle">
                <p>
                    <a href="Default.aspx">Home </a>&gt; <a href="Order.aspx">Order </a>&gt; Order View
                </p>
                <span class="addmember"><a href="AddOrder.aspx">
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
            <div class="addworker">
                <asp:Repeater ID="rptOrder" runat="server" OnItemCommand="rptOrder_ItemCommand" 
                    onitemdatabound="rptOrder_ItemDataBound">
                    <ItemTemplate>
                        <div class="workername">
                            <span>Order No : </span><span class="viewwp">
                                <%# Eval("ManualOrderNo")%></span>
                                <asp:HiddenField ID="hfOrderID" runat="server" Value='<%# Eval("intID")%>' />
                            <div class="clear">
                            </div>
                            <span>Customer Name : </span><span class="viewwp">
                                <%# Eval("strCustomerName")%></span>
                            <div class="clear">
                            </div>
                            <asp:Repeater ID="rptDetail" runat="server">
                                <ItemTemplate>
                                    <span><%# Eval("strProductName")%> : </span><span class="viewwp">
                                        <%# Eval("intQuantity")%></span>
                                    <div class="clear">
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                            <span>Try Date : </span><span class="viewwp">
                                <%# Eval("dtTryDate" ,"{0:dd-MMM-yyyy}")%></span>
                            <div class="clear">
                            </div>
                            <span>Delivery Date : </span><span class="viewwp">
                                <%# Eval("dtDeliveryDate" ,"{0:dd-MMM-yyyy}")%></span>
                            <div class="clear">
                            </div>
                            <span>Attachment : </span><span class="viewwp">
                                <img src="Docs/<%# Eval("strImagePath")%>" style="max-width: 90%;"></span>
                            <div class="clear">
                            </div>
                            <a style="text-transform: uppercase;" href="AddOrder.aspx?OrderID=<%# Eval("intID")%>">Edit</a>
                            <asp:LinkButton ID="btnDel" runat="server" CommandName="del" CommandArgument='<%# Eval("intID") %>'
                                ToolTip="Delete Order" OnClientClick="return confirm('Are you sure? you are going to delete this Order.');">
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
