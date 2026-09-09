<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReportOrderCount.aspx.cs" Inherits="ReportOrderTracking" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Tailor Management System : Order Count Report</title>
    <script type="text/javascript" src="js/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/script.js"></script>
    <link rel="shortcut icon" href="images/favicon.ico" />
    <link type="text/css" rel="stylesheet" href="css/Popup.css" />
    <link type="text/css" rel="stylesheet" href="css/style.css" charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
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
    function pageLoad() {
        $(function () {
            $("[id*=cbProduct]").bind("click", function () {                
                if ($(this).is(":checked")) {
                    $("[id*=cblProduct] input").attr("checked", "checked");
                } else {
                    $("[id*=cblProduct] input").removeAttr("checked");
                }
            });
            $("[id*=cblProduct] input").bind("click", function () {
                if ($("[id*=cblProduct] input:checked").length == $("[id*=cblProduct] input").length) {
                    $("[id*=cbProduct]").attr("checked", "checked");
                } else {
                    $("[id*=cbProduct]").removeAttr("checked");
                }
            });
        });
    }
</script>
</head>
<body>
    <script type="text/javascript">
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        //Raised before processing of an asynchronous postback starts and the postback request is sent to the server.
        prm.add_beginRequest(BeginRequestHandler);
        // Raised after an asynchronous postback is finished and control has been returned to the browser.
        prm.add_endRequest(EndRequestHandler);
        function BeginRequestHandler(sender, args) {
            //Shows the modal popup - the update progress
            var popup = $find('<%= modalPopup.ClientID %>');
            if (popup != null) {
                popup.show();
            }
        }

        function EndRequestHandler(sender, args) {
            //Hide the modal popup - the update progress
            var popup = $find('<%= modalPopup.ClientID %>');
            if (popup != null) {
                popup.hide();
            }
        }
    </script>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div>
            <asp:UpdateProgress ID="UpdateProgress" runat="server">
                <ProgressTemplate>
                    <asp:ImageButton ID="ImageButton10" runat="server" Height="28px" ImageUrl="~/images/imgProgress.gif"
                        Width="31px" />
                </ProgressTemplate>
            </asp:UpdateProgress>
            <cc1:ModalPopupExtender ID="modalPopup" runat="server" TargetControlID="UpdateProgress"
                PopupControlID="UpdateProgress" BackgroundCssClass="modalBackground">
            </cc1:ModalPopupExtender>
        </div>
        <div class="wrapper">
            <div class="header">
                <div class="mtitle">
                    <a href="#">Order Count Report</a>
                </div>
            </div>
            <div class="sub-header">
                <div class="subtitle">
                    <p>
                        <a href="Default.aspx">Home </a>&gt; <a href="Report.aspx">Reports </a>&gt; Order Count Report
                    </p>
                    <div class="clear">
                    </div>
                </div>
            </div>
            <div class="content">
                <div class="addorder">
                    <div class="field2">
                        <asp:RadioButtonList ID="rblType" runat="server" Width="100%">
                            <asp:ListItem Value="3" Text="By Delivery Date" Selected="True"></asp:ListItem>
                            <asp:ListItem Value="4" Text="By Try Date"></asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                    <br />
                    <div class="field">
                        <asp:HiddenField ID="hfSearchID" runat="server" />
                        <asp:HiddenField ID="hfType" runat="server" />
                        <label>
                            <asp:Label ID="lblFrom" Text="From" runat="server"></asp:Label>
                        </label>
                        <asp:TextBox ID="txtDateFrom" runat="server" type="Date"></asp:TextBox>
                        <br />
                        <label>
                            <asp:Label ID="lblTo" Text="To" runat="server"></asp:Label>
                        </label>
                        <asp:TextBox ID="txtDateTo" runat="server" type="Date"></asp:TextBox>
                        <br />
                        <asp:CheckBox ID="cbProduct" runat="server" Text="Select Product" Checked="true" style="font-weight:bold;"/>
                              <br />
                                <asp:CheckBoxList ID="cblProduct" runat="server" Width="100%">
                                </asp:CheckBoxList>
                              <br />
                        <div align="center">
                            <asp:Button ID="btnShow" runat="server" Text="Show" Width="20%"
                                OnClick="btnShow_Click" />
                        </div>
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
