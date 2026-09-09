<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OrderDetailReport.aspx.cs" Inherits="OrderDetailReport" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Tailor Management System : Report </title>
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
                <a href="#">Report</a></div>
        </div>
        <div class="sub-header">
            <div class="subtitle">
                <p>
                    <a href="Default.aspx">Home </a>&gt; Report
                </p>
                <div class="clear">
                </div>
            </div>
        </div>
        <div class="content">
        <h2>Vogue Tailor</h2>
        <span class="viewwp"><b> Date / Time : </b><asp:Label ID="lblDateTime" runat="server"></asp:Label> </span>
        <br />
            <div class="fieldworker">                
                <asp:Repeater ID="rptCustomer" runat="server">
                    <ItemTemplate>
                    <div class="workername">
                        <span>Serial # : </span><span class="viewwp"><%# Eval("SNo")%></span>
                        <div class="clear">
                        </div>
                        <span>Order # : </span><span class="viewwp"><%# Eval("ManualOrderNo")%></span>
                        <div class="clear">
                        </div>
                        <span>Item : </span><span class="viewwp"><%# Eval("strProductName")%></span>
                        <div class="clear">
                        </div>
                        <span>Quantity : </span><span class="viewwp"><%# Eval("intQuantity")%></span>
                        <div class="clear">
                        </div>                        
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
