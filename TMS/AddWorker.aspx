<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddWorker.aspx.cs" Inherits="AddWorker" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="shortcut icon" href="images/favicon.ico" />
    <title>Tailor Management System : Add Worker </title>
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
    <div class="wrapper">
        <div class="header">
            <div class="mtitle">
                <a href="#">Add Worker</a></div>
        </div>
        <div class="sub-header">
            <div class="subtitle">
                <p>
                    <a href="Default.aspx">Home </a>&gt; <a href="Worker.aspx">Worker </a>&gt; Add Worker
                </p>
                <div class="clear">
                </div>
            </div>
        </div>
        <div class="content">
            <div class="addworker">                
                <div class="field">
                    <label>
                        Worker Name 
                        <asp:RequiredFieldValidator id="rfvName" runat="server" ControlToValidate="txtWorkerName" ErrorMessage="*">
                        </asp:RequiredFieldValidator>
                        <span style="color: #FF0000">|</span>
                    </label>                    
                    <asp:TextBox ID="txtWorkerName" runat="server"></asp:TextBox>                    
                </div>
                <div class="field">
                    <label>
                        Worker Contact No 
                        <asp:RequiredFieldValidator id="rfvPhone" runat="server" ControlToValidate="txtWorkerPhone" ErrorMessage="*">
                        </asp:RequiredFieldValidator>
                        <span style="color: #FF0000">|</span>
                    </label>                    
                    <asp:TextBox ID="txtWorkerPhone" runat="server"></asp:TextBox>                    
                </div>
                <div class="field">
                    <label>
                        Worker CNIC</label>
                    <asp:TextBox ID="txtWorkerCNIC" runat="server"></asp:TextBox>
                </div>
                <div class="field">
                    <label>
                        Worker Address</label>
                    <asp:TextBox ID="txtWorkerAddress" runat="server"></asp:TextBox>
                </div>
                <div class="field">
                    <label> Select Worker Products</label>
                    <asp:Repeater ID="rptProduct" runat="server">
                        <ItemTemplate>
                            <div class="item">
                                <asp:CheckBox ID="cbProduct" runat="server" /><span><%# Eval("strProductName")%></span>
                                <asp:HiddenField ID="hfProduct" runat="server" Value='<%# Eval("intID")%>' />                                
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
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
