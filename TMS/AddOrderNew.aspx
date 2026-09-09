<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddOrderNew.aspx.cs" Inherits="AddOrderNew" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Tailor Management System : Add Order New </title>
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
    <style type="text/css">
        .ajax__tab_xp .ajax__tab_header {
            font-family: verdana,tahoma,helvetica;
            font-weight: bold;
            font-size: 11px;
        }

        .ajax__tab_header {
            float: left;
        }
        .ajax__tab_body {
            /*float:left;*/
            margin-left: 100px;
        }
        .ajax__tab_outer {
            display: block !important;
        }
        .ajax__tab_tab {
            /*min-width:200px;*/
            width: 100px;
            height: auto !important;
        }
    </style>
    <script type="text/javascript">
        function ShowHideFamilyName(chkFamilyName) {
            var txtFamilyName = document.getElementById("FamilyName");
            txtFamilyName.style.visibility = chkFamilyName.checked ? "visible" : "hidden";
            txtFamilyName.focus();
        }
        
        function ShowNextButton(chkShow) {
            var Submit1 = document.getElementById("Submit1");
            var Quantity = document.getElementById("Quantity");

            if (chkShow.checked) {
                Submit1.style.visibility = "hidden";
            }
            else {
                if (parseFloat(Quantity.value) > 1) {
                    Submit1.style.visibility = "visible";
                }
                else {
                    alert("For different measurment and style quantity should be greater than one");
                    chkShow.checked = true;
                    Quantity.focus();
                }
            }
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
    <div class="wrapper">
        <div class="header">
            <div class="mtitle">
                <a href="#">Add Order New</a></div>
        </div>
        <div class="sub-header">
            <div class="subtitle">
                <p>
                    <a href="Default.aspx">Home </a>&gt; <a href="Order.aspx">Order </a>&gt; Add Order New
                </p>
                <span class="addmember"></span>
                <div class="clear">
                </div>
            </div>
        </div>
        <div class="content">            
        <div class="addorder">
            <div class="field">
            <table width="100%">
                <tr>
                    <td style="width:30%" valign="bottom">
                        <label>
                            Name<span style="color: #FF0000">:</span>
                        </label>
                    </td>
                    <td style="width:70%;">
                        <input type="text" id="Name" name="Name"/>
                    </td>                    
                </tr>
                <tr>
                    <td style="width: 30%;">
                        <label>
                            Contact No<span style="color: #FF0000">:</span>
                        </label>                        
                    </td>
                    <td style="width: 70%;">
                        <input type="text" id="ContactNo" name="ContactNo"/>
                    </td>
                </tr>
                <tr>
                    <td style="width: 30%;" valign="top">
                            Family Name<span style="color: #FF0000">:</span>
                            <asp:CheckBox ID="cbFamilyName" runat="server" onclick="ShowHideFamilyName(this)" Width="20"/>                        
                    </td>
                    <td style="width: 70%;" align="left">                        
                        <input type="text" id="FamilyName" name="FamilyName" style="visibility: hidden;"/>
                    </td>
                </tr>
                <tr>
                    <td style="width: 30%;" valign="top">
                            Priority<span style="color: #FF0000">:</span>                            
                    </td>
                    <td style="width: 70%;" align="left">                        
                        <select name="ddlPriority" id="ddlPriority">
                            <option value="1">Y</option>
                            <option value="2">Z</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td style="width: 30%;" valign="top">
                            Product<span style="color: #FF0000">:</span>                            
                    </td>
                    <td style="width: 70%;" align="left">                        
                        <asp:DropDownList ID="ddlProduct" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
            </table>            
            </div>                        
        </div>                        
        </div>
        <%--<cc1:TabContainer ID="tcProducts" runat="server" ActiveTabIndex="0" Height="850" Width="100%" ScrollBars="Auto">
                    <cc1:TabPanel ID="tpShirt" runat="server" Width="150%">
                        <HeaderTemplate>
                            Shirt
                        </HeaderTemplate>
                        <ContentTemplate>
                            <div class="addorder">
            <div class="field">
                <input type="text" name="Quantity" id="Quantity" placeholder="Quantity" />
                <br />
                Measurment and Style same for all<asp:CheckBox ID="cbShirt" runat="server" onclick="ShowNextButton(this);" Checked="true" Width="15%"/> 
                <br />
                <br />
                <asp:Panel ID="pnlShirt" runat="server" GroupingText="Measurment" ScrollBars="None" BorderColor="#995B00" BorderWidth="1" BorderStyle="Solid">
                                <input type="text" name="neckshi" id="neckshi" placeholder="Neck" />
                                <input type="text" name="backLenJac" id="backLenJac" placeholder="Back Length" />
                                <input type="text" name="frontLenJac" id="frontLenJac" placeholder="Front Length" />
                                <input type="text" name="chestJac" id="chestJac" placeholder="Chest" />
                                <input type="text" name="waistJac" id="waistJac" placeholder="Waist" />
                                <input type="text" name="bellyJac" id="bellyJac" placeholder="Belly" />
                                <input type="text" name="hipJac" id="hipJac" class="txt_class" placeholder="Hip" />                                
                                <input type="text" name="halfBackJac" id="halfBackJac" class="txt_class" placeholder="Half Back" />
                                <input type="text" name="acrossBackJac" id="acrossBackJac" class="txt_class" placeholder="Across Back" />
                                <input type="text" name="seleevesJac" id="seleevesJac" class="txt_class" placeholder="Seleeves" />
                                <input type="text" name="shoulderJac" id="shoulderJac" class="txt_class" placeholder="Shoulder" />
                                <input type="text" name="shoulderLineJac" id="shoulderLineJac" class="txt_class" placeholder="Shoulder Line" />
                                <br />
                                <br />
                                <table width="100%">
                                <tr>
                                    <td style="width:50%;">
                                        <asp:Panel ID="pnlShirtFitting" runat="server" GroupingText="Fitting">
                                            <asp:RadioButtonList ID="rblShirtFitting" runat="server">
                                                <asp:ListItem Value="1" Text="Small"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="Regular" Selected="True"></asp:ListItem>
                                                <asp:ListItem Value="3" Text="Loose"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </asp:Panel>
                                    </td>
                                    <td style="width:50%;">
                                        <asp:Panel ID="pnlShirtShoulder" runat="server" GroupingText="Shoulders">
                                            <asp:RadioButtonList ID="RadioButtonList1" runat="server">
                                                <asp:ListItem Value="1" Text="Regular" Selected="True"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="Down"></asp:ListItem>
                                                <asp:ListItem Value="3" Text="Straight"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                            </asp:Panel>           
            </div>
        </div>
                            
                        </ContentTemplate>
                    </cc1:TabPanel>
                    <cc1:TabPanel ID="tpPant" runat="server">
                        <HeaderTemplate>
                            Pant
                        </HeaderTemplate>
                        <ContentTemplate>
                            Pant
                        </ContentTemplate>
                    </cc1:TabPanel>
                    <cc1:TabPanel ID="tpCoat" runat="server">
                        <HeaderTemplate>
                            Coat
                        </HeaderTemplate>
                        <ContentTemplate>
                            Coat
                        </ContentTemplate>
                    </cc1:TabPanel>
                    <cc1:TabPanel ID="tpKameez" runat="server">
                        <HeaderTemplate>
                            Kameez
                        </HeaderTemplate>
                        <ContentTemplate>
                            Kameez
                        </ContentTemplate>
                    </cc1:TabPanel>
                    <cc1:TabPanel ID="tpShalwar" runat="server">
                        <HeaderTemplate>
                            Shalwar
                        </HeaderTemplate>
                        <ContentTemplate>
                            Shalwar
                        </ContentTemplate>
                    </cc1:TabPanel>
                    <cc1:TabPanel ID="VCoat" runat="server">
                        <HeaderTemplate>
                            V/Coat reg
                        </HeaderTemplate>
                        <ContentTemplate>
                            V/Coat reg
                        </ContentTemplate>
                    </cc1:TabPanel>
                    <cc1:TabPanel ID="VCoat2" runat="server">
                        <HeaderTemplate>
                            V/Coat 3/pc
                        </HeaderTemplate>
                        <ContentTemplate>
                            V/Coat 3/pc
                        </ContentTemplate>
                    </cc1:TabPanel>
                    <cc1:TabPanel ID="tpSafari" runat="server">
                        <HeaderTemplate>
                            Safari
                        </HeaderTemplate>
                        <ContentTemplate>
                            Safari
                        </ContentTemplate>
                    </cc1:TabPanel>
                    <cc1:TabPanel ID="tpSherwani" runat="server">
                        <HeaderTemplate>
                            Sherwani
                        </HeaderTemplate>
                        <ContentTemplate>
                            Sherwani
                        </ContentTemplate>
                    </cc1:TabPanel>
                    <cc1:TabPanel ID="tpLCoat" runat="server">
                        <HeaderTemplate>
                            L/Coat
                        </HeaderTemplate>
                        <ContentTemplate>
                            L/Coat
                        </ContentTemplate>
                    </cc1:TabPanel>
                    <cc1:TabPanel ID="tpOthers" runat="server">
                        <HeaderTemplate>
                            Others
                        </HeaderTemplate>
                        <ContentTemplate>
                            Others
                        </ContentTemplate>
                    </cc1:TabPanel>
                </cc1:TabContainer>--%>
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
