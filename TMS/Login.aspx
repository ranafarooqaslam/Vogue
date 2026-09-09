<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" Title="Tailor Management System : Login" %>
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
	<div class="mtitle"><a href="#">Tailor Management System : Login</a></div>
</div>
<div class="content">
    
	<div class="addworker">
				
		<div class="field">
			<label>User Name <span style="color:#FF0000">|</span></label>
			<asp:TextBox ID="txtUserName" runat="server"></asp:TextBox>
		</div>
		<div class="field">
			<label>Password <span style="color:#FF0000">|</span></label>
			<asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox>
		</div>
		<div align="center">		 	
            <asp:Button ID="btnAdd" runat="server" Text="Login" CssClass="buttonaddworker" 
                onclick="btnAdd_Click" />
		</div>
	</div>	
</div>

</div>

	<div class="footer">
			<p> © copyright By <a href="http://www.fastservices.pk/" target="_blank">Fast Services. </a></p>
	</div>	
    </form>
</body>
</html>
