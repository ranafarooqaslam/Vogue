<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Report.aspx.cs" Inherits="Report" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<title>Tailor Management System : Reports </title>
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
	<div class="mtitle"><a href="#">Reports</a></div>
</div>

<div class="sub-header">
	<div class="subtitle">
		<p><a href="Default.aspx"> Home </a> &gt; Reports</p>
		<div class="clear"></div>
	</div>
</div>

<div class="content">
	<div class="menu">
		<ul>			
			<li><a href="ReportSendToShop.aspx">Send To Shop</a></li>
            <li><a href="ReportCustomerOrderHistory.aspx">Customer Order History</a></li>
            <li><a href="ReportOrderLedger.aspx">Order Ledger</a></li>
            <li><a href="ReportOrderCount.aspx">Order Count</a></li>
		</ul>
	</div>
</div>

	<div class="footer">
			<p> © copyright By <a href="http://www.fastservices.pk/" target="_blank">Fast Services. </a></p>
	</div>	
</div>
    </form>
</body>
</html>
