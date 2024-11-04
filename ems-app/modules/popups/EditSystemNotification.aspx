<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditSystemNotification.aspx.cs" Inherits="EditSystemNotification" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <telerik:RadStyleSheetManager id="RadStyleSheetManager1" runat="server" />
    <style>
        .RadCalendar .rcTitlebar {
            background-color: #203864 !important; 
            border: none !important;
        }
        .RadCalendar .rcPrev, .RadCalendar .rcNext,
        .RadCalendar .rcFastPrev, .RadCalendar .rcFastNext {
            background-color: #203864 !important;
        }

        #systemNotificationContent {
            display: flex;
            flex-direction: column;
            align-items: center;
        }

        #systemNotificationContent > div {
            margin-bottom: 1rem;
        }

        #notificationTypeSection {
            display: flex;
            justify-content: center;
            align-items: center;
        }

        #descriptionSection {
            display: flex;
            justify-content: center;
            align-items: start;
        }

        .textbox-shadow {
            box-shadow: rgba(14, 30, 37, 0.12) 0px 2px 4px 0px, rgba(14, 30, 37, 0.32) 0px 2px 16px 0px;
        }
        .error-text {
            color: red;
            font-weight: bold;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
        <Scripts>
        </Scripts>
    </telerik:RadScriptManager>
    <div id="systemNotificationContent">
        <!-- Type of Notification Section -->
        <div id="notificationTypeSection">
            <telerik:RadLabel ID="rlTypeOfNotification" runat="server" Text="Type of Notification: "></telerik:RadLabel>
            <telerik:RadRadioButtonList runat="server" ID="rrblNotificationType" OnSelectedIndexChanged="rrblNotificationType_OnSelectedIndexChanged" Layout="Flow" Direction="Horizontal">
                <Items>
                    <telerik:ButtonListItem Text="Update" Value="1"/>
                    <telerik:ButtonListItem Text="Maintenance" Value="2"/>
                </Items>
            </telerik:RadRadioButtonList>
        </div>
        <!-- Start/End Date Section -->
        <div id="startEndDateSection">
            <div>
                <telerik:RadLabel ID="rlStartDate" runat="server" Text="Start date: "></telerik:RadLabel>
                <telerik:RadDateTimePicker runat="server" RenderMode="Lightweight" ID="rdtpNotificationStartDate" Culture="en-US" Width="75%" OnSelectedDateChanged="rdtpNotificationDate_OnSelectedDateChanged" AutoPostBackControl="Both">
                    <Calendar runat="server">  
                        <SpecialDays>  
                            <telerik:RadCalendarDay Repeatable="Today" ItemStyle-BackColor="#55B155">  
                            </telerik:RadCalendarDay>  
                        </SpecialDays>  
                    </Calendar>  
                </telerik:RadDateTimePicker>
            </div>
            <div>
                <telerik:RadLabel ID="rlEndDate" runat="server" Text="End date: "></telerik:RadLabel>
                <telerik:RadDateTimePicker runat="server" RenderMode="Lightweight" ID="rdtpNotificationEndDate" Culture="en-US"  Width="75%" OnSelectedDateChanged="rdtpNotificationDate_OnSelectedDateChanged" AutoPostBackControl="Both">
                    <Calendar runat="server">  
                        <SpecialDays>  
                            <telerik:RadCalendarDay Repeatable="Today" ItemStyle-BackColor="#55B155">  
                            </telerik:RadCalendarDay>  
                        </SpecialDays>  
                    </Calendar>  
                </telerik:RadDateTimePicker>
            </div>
        </div>
        <!-- Description Section (Changes based on type of notification) -->
        <div id="descriptionSection">
            <telerik:RadLabel ID="rlDescription" runat="server" Text="Description: "></telerik:RadLabel>
            <telerik:RadTextBox ID="rtbUpdateDescription" runat="server" TextMode="MultiLine" Rows="5" Columns="100" Width="50%" CssClass="textbox-shadow"></telerik:RadTextBox>
            <telerik:RadRadioButtonList runat="server" ID="rrblMaintenanceDescription" Visible="false" DataSourceID="sdsGetSystemMaintenanceNotificationOptions" AutoPostBack="true">
                <DataBindings DataTextField="Message" DataValueField="SystemMaintenanceMessageID" />
            </telerik:RadRadioButtonList>
        </div>
        <!-- Active/Inactive Section -->
        <div>
            <telerik:RadRadioButtonList runat="server" ID="rrblNotificationActivity" Layout="Flow" Direction="Horizontal">
                <Items>
                    <telerik:ButtonListItem Text="Active" Value="0"/>
                    <telerik:ButtonListItem Text="Inactive" Value="1"/>
                </Items>
            </telerik:RadRadioButtonList>
        </div>
        <!-- Error Section -->
        <div>
            <asp:CustomValidator ID="cvEditNotification" runat="server" ValidateEmptyText="True" OnServerValidate="cvEditNotification_OnServerValidate" ValidationGroup="vgEditNotification" CssClass="error-text"></asp:CustomValidator>
        </div>
        <!-- Save/Cancel Section -->
        <div>
            <telerik:RadButton runat="server" ID="rbSaveNotification" Text="Save" ValidationGroup="vgEditNotification" OnClick="rbSaveNotification_OnClick" AutoPostBack="true" BackColor="#203864" ForeColor="White"/>
            <telerik:RadButton runat="server" ID="rbCancelNotification" Text="Cancel" OnClick="rbCancelNotification_OnClick" AutoPostBack="true"/>
        </div>
        <!-- Created/Modified Section -->
        <div>
            <div style="text-align:center;">
                <telerik:RadLabel ID="rlCreated" runat="server" Text="Created: "></telerik:RadLabel>
                <telerik:RadLabel ID="rlCreatedInformation" runat="server"></telerik:RadLabel>
            </div>
            <div style="text-align:center;">
                <telerik:RadLabel ID="rlModified" runat="server" Text="Modified: "></telerik:RadLabel>
                <telerik:RadLabel ID="rlModifiedInformation" runat="server"></telerik:RadLabel>
            </div>
        </div>
    </div>
    <asp:SqlDataSource ID="sdsGetSystemMaintenanceNotificationOptions" runat="server" 
        SelectCommand="GetSystemMaintenanceNotificationOptions"
        SelectCommandType="StoredProcedure"
        ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>">
    </asp:SqlDataSource>
    </form>
</body>
</html>
