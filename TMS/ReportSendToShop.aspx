<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReportSendToShop.aspx.cs" Inherits="ReportSendToShop" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Tailor Management System : Send To Shop</title>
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
                <a href="#">Send To Shop
            </div>
        </div>
        <div class="sub-header">
            <div class="subtitle">
                <p>
                    <a href="Default.aspx">Home </a>&gt; <a href="Report.aspx">Reports </a>&gt; Send To Shop
                </p>
                <div class="clear">
                </div>
            </div>
        </div>
        <div class="content">
            <h2>
                Vogue Tailor</h2>
            <span class="viewwp"><b>Date / Time : </b>
                <asp:Label ID="lblDateTime" runat="server"></asp:Label>
            </span>
            <br />
            <br />

            <div class="fieldworker">
             <div class="workername">
                <table width="100%" border="0" cellspacing="0" cellpadding="2">
                    <tr>
                        <td style="width: 15%;">
                          <span>Sr#</span>
                         </td>
                        <td style="width: 59%;">
                            <span>Product</span>
                        </td>
                        <td style="width: 25%;">
                           <span>Quantity</span>
                        </td>
                    </tr>
                   
                </table>
                </div>
                <asp:Repeater ID="rptCustomer" runat="server">
                    <ItemTemplate>
                        <div class="workername">
                            <table width="100%" border="0" cellspacing="0" cellpadding="2">
                                <tr>
                                    <td style="width: 15%;">
                                    <%# Eval("SNo")%>
                                    </td>
                                     <td style="width: 59%;">
                                      <%# Eval("strProductName")%>
                                    </td>
                                     <td style="width: 25%;">
                                     <%# Eval("intQuantity")%>
                                    </td>
                                </tr>
                            </table>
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
