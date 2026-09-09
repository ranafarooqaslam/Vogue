<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Worker.aspx.cs" Inherits="Worker" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Tailor Management System : Worker </title>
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
                <a href="#">Workers</a></div>
        </div>
        <div class="sub-header">
            <div class="subtitle">
                <p>
                    <a href="Default.aspx">Home </a>&gt; Workers
                </p>
                <span class="addmember"><a href="AddWorker.aspx">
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
                    <asp:Repeater ID="rptWorker" runat="server" 
                        onitemcommand="rptWorker_ItemCommand">
                        <ItemTemplate>
                        <div class="workername">
                            <span>Worker Name : </span><span class="viewwp"><%# Eval("strWorkerName")%></span>
                            <div class="clear">
                            </div>
                            <span>Contact No : </span><span class="viewwp"><%# Eval("strWorkerPhone")%></span>
                            <div class="clear">
                            </div>
                            <span>Worker CNIC : </span><span class="viewwp"><%# Eval("strCNIC")%></span>
                            <div class="clear">
                            </div>
                            <span>Worker Products : </span><span class="viewwp"><%# Eval("WorkerProducts")%></span>
                            <div class="clear">
                            </div>
                            <a style="text-transform: uppercase;" href="AddWorker.aspx?WorkerID=<%# Eval("intID")%>">Edit</a>                            
                            <asp:LinkButton ID="btnDel" runat="server" CommandName="del" CommandArgument='<%# Eval("intID") %>' ToolTip="Delete Worker" OnClientClick="return confirm('Are you sure? you are going to delete this Worker.');">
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
