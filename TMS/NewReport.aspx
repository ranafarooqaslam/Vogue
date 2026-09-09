<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NewReport.aspx.cs" Inherits="Worker" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Tailor Management System : Worker </title>
    <link rel="shortcut icon" href="images/favicon.ico" />
    <link type="text/css" rel="stylesheet" href="css/styles.css" charset="utf-8" />
    <style type="text/css">
        .ajax__tab_xp .ajax__tab_header {
            font-family: verdana,tahoma,helvetica;
            font-weight: bold;
            font-size: 11px;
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
        <div id="MainDiv">
            <!-- Form Body -->
            <div id="FormBody">
                <table width="100%">
                    <tr>
                        <td style="width: 17%;">Name :
                        </td>
                        <td style="width: 30%;">
                            <input type="text" id="Name" name="Name" class="txt_class" style="margin-right: 50px;" />
                        </td>
                        <td style="width: 15%;">Contact No :
                        </td>
                        <td style="width: 38%;">
                            <input type="text" id="ContactNo" name="ContactNo" class="txt_class" />
                        </td>
                    </tr>
                    <tr style="height: 20px;">
                        <td colspan="2"></td>
                    </tr>
                    <tr>
                        <td style="width: 17%; padding-bottom: 25px;" valign="middle">Family Name : 
                        </td>
                        <td style="width: 83%;" valign="middle" colspan="3">
                            <input type="checkbox" id="cbFamilyName" name="cbFamilyName" class="txt_class" style="width: 30px;" onclick="ShowHideFamilyName(this)" />
                            <input type="text" id="FamilyName" name="FamilyName" class="txt_class" style="margin-right: 50px; visibility: hidden; margin-bottom: 25px;" />
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 17%;">Priority :
                        </td>
                        <td style="width: 30%;">
                            <select name="ddlPriority" id="ddlPriority">
                                <option value="1">Y</option>
                                <option value="2">Z</option>
                            </select>
                        </td>
                        <td style="width: 15%;"></td>
                        <td style="width: 38%;"></td>
                    </tr>
                </table>
                <br />
                <cc1:TabContainer ID="tcProducts" runat="server" ActiveTabIndex="0">
                    <cc1:TabPanel ID="tpShirt" runat="server">
                        <HeaderTemplate>
                            Shirt
                        </HeaderTemplate>
                        <ContentTemplate>
                            Quantity : <input type="text" name="Quantity" id="Quantity" class="txt_class" placeholder="Quantity" />
                            <br />
                            <br />
                            <asp:CheckBox ID="cbShirt" runat="server" Text="Measurment and Style same for all" Checked="True" onclick="ShowNextButton(this);" Width="20"/>
                            <br />
                            <br />
                            <asp:Panel ID="pnlShirt" runat="server" GroupingText="Measurment">                                
                                <br />
                                <br />
                                <input type="text" name="neckshi" id="neckshi" class="txt_class" placeholder="Neck" />
                                <input type="text" name="backLenJac" id="backLenJac" class="txt_class" placeholder="Back Length" />
                                <input type="text" name="frontLenJac" id="frontLenJac" class="txt_class" placeholder="Front Length" />
                                <input type="text" name="chestJac" id="chestJac" class="txt_class" placeholder="Chest" />
                                <input type="text" name="waistJac" id="waistJac" class="txt_class" placeholder="Waist" />
                                <input type="text" name="bellyJac" id="bellyJac" class="txt_class" placeholder="Belly" />
                                <br />
                                <br />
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
                                    <td style="width:33%;">
                                        <asp:Panel ID="pnlShirtFitting" runat="server" GroupingText="Fitting">
                                            <asp:RadioButtonList ID="rblShirtFitting" runat="server">
                                                <asp:ListItem Value="1" Text="Small"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="Regular" Selected="True"></asp:ListItem>
                                                <asp:ListItem Value="3" Text="Loose"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </asp:Panel>
                                    </td>
                                    <td style="width:33%;">
                                        <asp:Panel ID="pnlShirtShoulder" runat="server" GroupingText="Shoulders">
                                            <asp:RadioButtonList ID="RadioButtonList1" runat="server">
                                                <asp:ListItem Value="1" Text="Regular" Selected="True"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="Down"></asp:ListItem>
                                                <asp:ListItem Value="3" Text="Straight"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </asp:Panel>
                                    </td>
                                    <td style="width:34%;">
                                        <asp:Panel ID="pnlShirtArm" runat="server" GroupingText="Arm Whole">
                                            <asp:RadioButtonList ID="RadioButtonList2" runat="server">
                                                <asp:ListItem Value="1" Text="Regular" Selected="True"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="Loose"></asp:ListItem>
                                                <asp:ListItem Value="3" Text="Fitting"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                            </asp:Panel>    
                            <br />
                            <asp:Panel ID="pnlShirtStyle" runat="server" GroupingText="Style">                                
                                <table width="100%">
                                <tr>
                                    <td style="width:33%;">
                                        <asp:Panel ID="pnlShirtFront" runat="server" GroupingText="Front">
                                            <asp:RadioButtonList ID="RadioButtonList3" runat="server">
                                                <asp:ListItem Value="1" Text="Open"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="Close" Selected="True"></asp:ListItem>
                                                <asp:ListItem Value="3" Text="Tocedo"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </asp:Panel>
                                    </td>
                                    <td style="width:33%;">
                                        <asp:Panel ID="pnlShirtBottom" runat="server" GroupingText="Bottom">
                                            <asp:RadioButtonList ID="RadioButtonList4" runat="server">
                                                <asp:ListItem Value="1" Text="Shiet" Selected="True"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="French"></asp:ListItem>
                                                <asp:ListItem Value="3" Text="Straight"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </asp:Panel>
                                    </td>
                                    <td style="width:34%;">
                                        <asp:Panel ID="pnlShirtBack" runat="server" GroupingText="Back">
                                            <asp:RadioButtonList ID="RadioButtonList5" runat="server">
                                                <asp:ListItem Value="1" Text="Regular" Selected="True"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="Loose"></asp:ListItem>
                                                <asp:ListItem Value="3" Text="Fitting"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                                <table width="100%">
                                <tr>
                                    <td style="width:33%;">
                                        <asp:Panel ID="pnlShirtDarts" runat="server" GroupingText="Darts">
                                            <asp:RadioButtonList ID="RadioButtonList6" runat="server">
                                                <asp:ListItem Value="1" Text="With Shape"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="Without Shape" Selected="True"></asp:ListItem>                                                
                                            </asp:RadioButtonList>
                                        </asp:Panel>
                                    </td>
                                    <td style="width:33%;" valign="top">
                                        <asp:Panel ID="pnlShirCollor" runat="server" GroupingText="Collar">
                                            <table width="100%">
                                                <tr>
                                                    <td style="width:30%;">
                                                        Shiet
                                                    </td>
                                                    <td style="width:70%;">
                                                        <asp:TextBox ID="txtShirtShiet" runat="server" Width="100%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width:30%;">
                                                        Full
                                                    </td>
                                                    <td style="width:70%;">
                                                        <asp:TextBox ID="txtShirtFull" runat="server" Width="100%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>                                            
                                        </asp:Panel>
                                    </td>
                                    <td style="width:34%;" valign="top">
                                        <asp:Panel ID="pnlShirtCuffen" runat="server" GroupingText="Cuffen">
                                            <table width="100%">
                                                <tr>
                                                    <td style="width:30%;">
                                                        Shiet
                                                    </td>
                                                    <td style="width:70%;">
                                                        <asp:TextBox ID="TextBox1" runat="server" Width="100%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width:30%;">
                                                        Full
                                                    </td>
                                                    <td style="width:70%;">
                                                        <asp:TextBox ID="TextBox2" runat="server" Width="100%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                            </asp:Panel>
                            <br />
                            <input type="button" id="Submit1" value="Next" style="width: 100px; height: 25px;visibility:hidden;"/>
                        </ContentTemplate>
                    </cc1:TabPanel>
                    <cc1:TabPanel ID="tpPant" runat="server">
                        <HeaderTemplate>
                            Pant
                        </HeaderTemplate>
                        <ContentTemplate>
                            <input type="text" name="waistTro" id="waistTro" class="txt_class" placeholder="Waist" />
                            <input type="text" name="hipTro" id="hipTro" class="txt_class" placeholder="Hip" />
                            <input type="text" name="lengthTro" id="lengthTro" class="txt_class" placeholder="Length" />
                            <input type="text" name="inseamTro" id="inseamTro" class="txt_class" placeholder="Inseam" />
                            <input type="text" name="bodyTro" id="bodyTro" class="txt_class" placeholder="Body" />
                            <input type="text" name="thightTro" id="thightTro" class="txt_class" placeholder="Thight" />
                            <input type="text" name="kneeTro" id="kneeTro" class="txt_class" placeholder="Knee" />
                            <br />
                            <br />
                            <input type="text" name="bottomTro" id="bottomTro" class="txt_class" placeholder="Bottom" />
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
                </cc1:TabContainer>
                <br />
                <input type="submit" id="Submit" value="Save" style="width: 100px; height: 25px;" />
            </div>
        </div>
    </form>
</body>
</html>
