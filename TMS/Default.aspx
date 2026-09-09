<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" Title="Tailor Management System : Menu" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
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
	<div class="mtitle"><a href="#">Menu</a></div>
</div>

<div class="sub-header">
	<div class="subtitle">
		<p><a href="#"> Home </a> &gt; Menu</p>
		<div class="clear"></div>
	</div>    
</div>

<div class="content">
	<div class="menu">
		<ul>
			<li><a href="AddOrder.aspx">Add Order</a></li>
			<li><a href="Order.aspx">Process Order</a></li>
			<li><a href="Customer.aspx">Customer</a></li>
            <li><a href="Worker.aspx">Worker</a></li>
            <li><a href="Report.aspx">Reports</a></li>
			<li><a href="ReportOrderTracking.aspx">Order Tracking</a></li>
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