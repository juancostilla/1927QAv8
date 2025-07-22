<%@ Page Language="C#" Async="true" AutoEventWireup="true" CodeBehind="CheckCPLProcessWorkFlow.aspx.cs" Inherits="CheckCPLProcessWorkFlow" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/toastify-js/src/toastify.min.css" />
    <title></title>
    <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server" />
    <style type="text/css">
        .toast-big {
            position: fixed !important;
            top: 50% !important;
            left: 50% !important;
            transform: translate(-50%, -50%) !important;
            z-index: 9999;
            padding: 1rem 1.5rem !important;
            font-size: 1.1rem !important;
            width: auto !important;
            max-width: 60%;
            text-align: center;
            border-radius: 10px;
            box-shadow: 0 0 8px rgba(0,0,0,0.15);
        }

        div.RadGrid .rgCommandCell a {
            float: right;
        }

        .textbox-shadow {
            box-shadow: rgba(14, 30, 37, 0.12) 0px 2px 4px 0px, rgba(14, 30, 37, 0.32) 0px 2px 16px 0px;
        }

        .error-text {
            color: red;
            font-weight: bold;
        }

        #topBar {
            display: none;
            position: fixed;
            top: 0;
            width: 100%;
        }

        .btn-primary {
            background-color: #203864 !important;
            color: #ffffff !important;
            padding: 10px 12px !important;
        }

        .btn-secondary {
            background-color: gray !important;
            color: #203864 !important;
            padding: 10px 12px !important;
        }

        .btn-rounded {
            border-radius: 4px !important; 
        }

    .button-container {
        text-align: right;
        margin-top: 15px;
        margin-right: 15px;
    }

    .error-tooltip {
        position: absolute;
        background-color: #721c24;
        color: white;
        padding: 5px 10px;
        border-radius: 4px;
        font-size: 12px;
        z-index: 1000;
        white-space: nowrap;
    }
    
    .error-tooltip:after {
        content: "";
        position: absolute;
        top: 100%;
        left: 50%;
        margin-left: -5px;
        border-width: 5px;
        border-style: solid;
        border-color: #721c24 transparent transparent transparent;
    }

.email-tag {
    display: inline-flex;
    align-items: center;
    border-radius: 20px;
    padding: 4px 10px;
    margin: 4px;
    font-size: 14px;
    font-family: Arial, sans-serif;
    max-width: 100%;
}

.email-tag .icon {
    margin-right: 6px;
    font-size: 16px;
}

.email-tag .label {
    margin-right: 6px;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
}

.email-tag .note {
    font-size: 11px;
    margin-right: 6px;
    font-weight: bold;
}

.email-tag .remove {
    font-size: 16px;
    cursor: pointer;
    margin-left: auto;
}

.email-tag.valid {
    background-color: #e6fff0;
    border: 1px solid #a7f3d0;
    color: #047857;
}

.email-tag.valid .note {
    background-color: #d1fae5;
    color: #047857;
    border-radius: 5px;
    padding: 0px 6px;
}

.email-tag.valid .remove {
    color: #047857;
}

.email-tag.invalid {
    background-color: #ffe6e6;
    border: 1px solid #f5c2c7;
    color: #b00020;
}

.email-tag.invalid .note {
    color: #b00020;
}

.email-tag.invalid .remove {
    color: #b00020;
}

    </style>
</head>
<body>

    <form id="form1" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
            <Scripts>
            </Scripts>
        </telerik:RadScriptManager>
        <asp:HiddenField ID="hfCollegeID" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfUserID" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfApplicationID" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfHideImplementation" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfToggleIndicator" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfUserExists" runat="server" ClientIDMode="Static" />

        <div class="row" style="margin-bottom: 10px;">
            <div class="form-group mt-3">
                <div class="input-group">
                    <telerik:RadLabel ID="rlblRecipients" runat="server" Text="<i class='fa fa-user-o' aria-hidden='true'></i>  Recipient(s)" Font-Bold="true" Font-Size="12" Style="margin: 5px 0px;"></telerik:RadLabel>
                    <br />
                    <telerik:RadLabel ID="rlNextStep" runat="server" Text="Who should handle the next step ()" Font-Bold="true" Font-Size="12" Style="display: inline;"></telerik:RadLabel>
                </div>
            </div>


            <asp:SqlDataSource ID="sqlUser" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select UserID, FirstName + ' ' + LastName  + ' (' + B.ROLENAME + ')'  as UserName from TBLUSERS A INNER JOIN ROLES B ON B.ROLEID=A.ROLEID 
where A.collegeid=@CollegeId and A.userid!=@UserId and (B.RoleName != 'Faculty' AND B.RoleName != 'Articulation Officer' AND B.RoleName != 'Student Intake Aide') order by A.FirstName + ' ' + A.LastName  + ' (' + B.ROLENAME + ')' ">
                <SelectParameters>
                    <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeId" Type="Int32" />
                    <asp:ControlParameter ControlID="hfUserID" PropertyName="Value" Name="UserId" Type="Int32" />
                </SelectParameters>
            </asp:SqlDataSource>

            <telerik:RadComboBox ID="rcbUser" runat="server" Width="75%" Culture="es-ES" EmptyMessage="Select a user(s): three entries max" DataSourceID="sqlUser" DataTextField="UserName" DataValueField="UserID" BorderStyle="Solid" Style="border: 0px solid #ccc; border-radius: 4px;" AutoPostBack="true" OnClientSelectedIndexChanged="onComboSelectionChanged" OnSelectedIndexChanged="rcbUser_SelectedIndexChanged" OnClientItemChecked="onItemChecked" CheckBoxes="true" ShowMoreResultsBox="false" EnableCheckAllItemsCheckBox="false">
                    <HeaderTemplate>
                        <div style="padding: 8px; border-bottom: 1px solid #ccc;">
                            <a href="#" onclick="openAddNewUser(); return false;" style="color: #0066cc; text-decoration: none;">
                                <span style="color: #00cc66; font-size: 18px; vertical-align: middle;">+</span> 
                                Add new user
                            </a>
                        </div>
                    </HeaderTemplate>
            </telerik:RadComboBox>
            <button id="btnAddEmail" runat="server" class="btn btn-primary btn-rounded" type="button" onclick="addEmailFromCombo()" disabled>Add</button>
<%--<button id="btnAddEmail" runat="server" class="btn btn-primary btn-rounded" type="button" onclick="executeClientThenServer()" disabled>Add</button>--%>

                <telerik:RadButton runat="server" ID="rbAddUser" AutoPostBack="false" Font-Size="Larger" Height="38px" Width="38px" OnClientClicked="toggleNewUserPanel" Style="display: none;">
                    <ContentTemplate><i class='fa fa-plus-circle'></i></ContentTemplate>
                </telerik:RadButton>


            <div id="emailTagsContainer" class="mt-2 d-flex flex-wrap gap-1"></div>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control w-100" ReadOnly="true" style="width: 90%; height: 50px; font-size: 12px; padding: 5px; display:none;"></asp:TextBox>


            <asp:HiddenField ID="hfSelectedEmails" runat="server" />
            <asp:HiddenField ID="hfSelectedUserIds" runat="server" />
            <asp:HiddenField ID="hfCurrentUserEmail" runat="server" />


        </div>
        <br />
        <div id="pnlNewUser" class="row" runat="server" style="width: 535px; margin-left: 2px; margin-bottom: 10px; border: 1px solid #ccc; border-radius: 4px; padding: 10px; display: none;">
            <br />
            <telerik:RadLabel ID="RadLabel5" runat="server" Text="Add New User" Font-Bold="true" Font-Size="12" Style="display: inline;" />
            <br />
            <telerik:RadLabel ID="RadLabel7" runat="server" Text="First Name:" Font-Size="12" Style="display: inline;" />
            <br />
            <telerik:RadTextBox runat="server" ID="txtdata1_1" Width="90%" BorderStyle="Solid" Style="border: 1px solid #ccc; border-radius: 4px; margin-left: 12px;" AutoCompleteType="None"/><br />
            <br />
            <telerik:RadLabel ID="RadLabel1" runat="server" Text="Last Name:" Font-Size="12" Style="display: inline;" />
            <br />
            <telerik:RadTextBox runat="server" ID="txtdata1_2" Width="90%" BorderStyle="Solid" Style="border: 1px solid #ccc; border-radius: 4px; margin-left: 12px;" AutoCompleteType="None"/><br />
            <br />
            <telerik:RadLabel ID="RadLabel2" runat="server" Text="Username:" Font-Size="12" Style="display: inline;" />
            <br />
            <telerik:RadTextBox runat="server" ID="txtdata1_3" Width="90%" BorderStyle="Solid" Style="border: 1px solid #ccc; border-radius: 4px; margin-left: 12px;" AutoCompleteType="None"/><br />
            <br />
            <telerik:RadLabel ID="RadLabel8" runat="server" Text="Email:" Font-Size="12" Style="display: inline;" />
            <br />
            <telerik:RadTextBox runat="server" ID="txtdata2" Width="90%" BorderStyle="Solid" Style="border: 1px solid #ccc; border-radius: 4px; margin-left: 12px;" AutoCompleteType="None" /><br />
            <br />
            <telerik:RadLabel ID="RadLabel9" runat="server" Text="Role:" Font-Size="12" Style="display: inline;" />
            <br />
            <asp:SqlDataSource ID="sqlRoles" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT R.* FROM [ROLES] r LEFT OUTER JOIN Stages S ON R.RoleID = S.RoleId WHERE r.ApplicationID  = @ApplicationID and r.[CollegeID] = @CollegeID and (@HideImplementation = 0 OR (@HideImplementation = 1 AND ISNULL(S.[ORDER],0) < 2 )) AND R.RoleName != 'Student Intake Aide' ORDER BY r.RoleName" CancelSelectOnNullParameter="false">
                <SelectParameters>
                    <asp:ControlParameter ControlID="hfApplicationID" PropertyName="Value" Name="ApplicationID" Type="Int32" />
                    <asp:ControlParameter ControlID="hfCollegeID" PropertyName="Value" Name="CollegeId" Type="Int32" />
                    <asp:ControlParameter ControlID="hfHideImplementation" PropertyName="Value" Name="HideImplementation" Type="Boolean" />
                </SelectParameters>
            </asp:SqlDataSource>

            <telerik:RadComboBox ID="rcbRoles" runat="server" Width="91%" Culture="es-ES" EmptyMessage="Select a Role" DataSourceID="sqlRoles" DataTextField="RoleName" DataValueField="RoleID" BorderStyle="Solid" Style="border: 0px solid #ccc; border-radius: 4px; margin-left: 3px;" OnClientSelectedIndexChanged="onFacultySelected"></telerik:RadComboBox>
            <br />
            <div id="divSubject" name="divSubject" style="display:none;">
                 <br />
                 <telerik:RadLabel ID="rlSubject" runat="server" Text="Subject:" Font-Size="12" Style="display: inline;" />
                 <br />
                <asp:SqlDataSource ID="sqlSubjects" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select * from tblSubjects where college_id = @CollegeID order by subject" >
                     <SelectParameters>
                         <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
                     </SelectParameters>
                 </asp:SqlDataSource>
     
                 <telerik:RadComboBox ID="rcbSubjects"  Width="91%" Culture="es-ES" EmptyMessage="Select Subjects" DataSourceID="sqlSubjects" DataTextField="subject" DataValueField="subject_id" runat="server" BorderStyle="Solid" Style="border: 0px solid #ccc; border-radius: 4px; margin-left: 3px;" CheckBoxes="true">
                 </telerik:RadComboBox>
             </div>
            <div class="button-container">
                <telerik:RadButton runat="server" ID="btnCancelNewUserForm" OnClientClicked="toggleNewUserPanel" Text="Cancel" Style="text-transform: none;" />
                <telerik:RadButton runat="server" ID="rbSaveNewUserForm" OnClientClicked="validateForm" OnClick="rbSaveNewUserForm_Click" Text="Save" BackColor="#203864" ForeColor="White" Style="text-transform: none;" />
            </div>


             <telerik:RadButton runat="server" ID="btnbConfirmWSending" Text="" OnClick="rbConfirmCPLProcessWSending_Click" AutoPostBack="true" Style="display: none;" />
            <telerik:RadButton runat="server" ID="btnbConfirmSending" Text="" OnClick="rbConfirmCPLProcess_Click" AutoPostBack="true" Style="display: none;" />
              <br />
        </div>

        <div class="row" style="margin-bottom: 10px; width=103%;">
          
             <div style="display: inline;">
              <telerik:RadLabel ID="RadLabel3" runat="server" Text="Subject:" Font-Bold="true" Font-Size="12" Style="display: inline;" />
              <telerik:RadLabel ID="RadLabel10" runat="server" Text="Action Required: Review of CPL for Student" Font-Bold="false" Font-Size="12" Style="display: inline; margin-left: -4px;" />
            </div>           
            <br />
             <br />
            <telerik:RadLabel ID="RadLabel4" runat="server" Text="Message" Font-Bold="true" Font-Size="12" Style="display: inline;" />
            <br />
            <telerik:RadTextBox runat="server" ID="txtMultiline" TextMode="MultiLine" Rows="5" Columns="50" Width="103%" Height="250px" EmptyMessage="Write your message here.." BorderStyle="Solid" Style="border: 1px solid #ccc; border-radius: 4px; margin-left: -15px;" />
        </div>
        <div class="row" style="margin-bottom: 10px;">
            <telerik:RadLabel ID="RadLabel6" runat="server" Text='This message will be sent to the selected user when you click "Confirm and Send".' Style="display: inline;" />
        </div>

        <div class="row" style="display: flex; justify-content: space-between; align-items: center;">
            <div style="display: flex; gap: 10px;">
                <telerik:RadButton runat="server" ID="rbCancel" Text="Cancel" Style="text-transform: none;" OnClientClicked="closeWindow" AutoPostBack="false" BackColor="white" />
                <telerik:RadButton runat="server" ID="rbConfirmWSending" Text="Confirm without sending" OnClientClicked="confirmWSending" AutoPostBack="false" Style="text-transform: none;" />
                <telerik:RadButton runat="server" ID="rbConfirmSending" Text="Confirm and send" OnClientClicked="confirmSending" AutoPostBack="false" BackColor="#203864" ForeColor="White" Style="text-transform: none;" />
            </div>
        </div>



        <telerik:RadWindow RenderMode="Auto" ID="modalConfirmCPLProcess" runat="server" Title="" Width="550px" Height="200px" Behaviors="Close" Modal="true" VisibleStatusbar="false" ShowContentDuringLoad="false" Skin="Bootstrap">

            <ContentTemplate>
                <div class="row">
                    <div class="col text-center">
                        <h5>Please confirm step completion by selecting OK.</h5>
                    </div>
                </div>

                <div class="row mt-4">
                    <div class="col text-center">
                        <telerik:RadButton ID="RadButton3" runat="server" Text="OK"
                            OnClick="rbConfirmCPLProcess_Click" CssClass="mx-2" AutoPostBack="true" />
                        <telerik:RadButton ID="RadButton4" runat="server" Text="Cancel"
                            OnClientClicked="CancelConfirmModalCplProcess" AutoPostBack="false" CssClass="mx-2" />

                    </div>
                </div>
            </ContentTemplate>
        </telerik:RadWindow>

        <telerik:RadWindow RenderMode="Lightweight" ID="modalConfirmCPLProcessWSending" runat="server" Title="" Width="550px" Height="200px" Behaviors="Close" Modal="true" VisibleStatusbar="false" ShowContentDuringLoad="false" Skin="Bootstrap">
            <ContentTemplate>

                <div class="row">
                    <div class="col text-center">
                        <h5>If you are sure to confirm the step completion without sending email select OK.</h5>
                    </div>
                </div>
                <div class="row mt-4">
                    <div class="col text-center">
                        <telerik:RadButton ID="RadButton2" runat="server" Text="OK" OnClick="rbConfirmCPLProcessWSending_Click" AutoPostBack="true"></telerik:RadButton>
                        <telerik:RadButton ID="RadButton5" runat="server" Text="Cancel" OnClientClicked="CancelConfirmModalCplProcessWSending" AutoPostBack="false"></telerik:RadButton>
                    </div>
                </div>
            </ContentTemplate>
        </telerik:RadWindow>
    </form>


</body>


<script type="text/jscript" src="https://cdn.jsdelivr.net/npm/toastify-js"></script>
<script type="text/jscript" src="https://ajax.googleapis.com/ajax/libs/jquery/3.6.0/jquery.min.js"></script>
<script type="text/javascript">
    function closeAfterSave() {
        console.log('closing after save');
        var wnd = GetRadWindow();
        var heightDelta = 280;
        var currentHeight = wnd.get_height();
        var currentTop = wnd.get_top();
        var button = $find("<%= rbAddUser.ClientID %>");
        var iconContainer = button.get_element().querySelector("i");
        var comboBox = $find("<%= rcbUser.ClientID %>");

        var panel = document.getElementById("pnlNewUser");
        panel.style.display = "none";
        wnd.set_height(currentHeight - heightDelta);
        wnd.set_top(currentTop + (heightDelta / 2));
        iconContainer.className = "fa fa-plus-circle";
        comboBox.set_enabled(true);
        document.getElementById("hfToggleIndicator").value = "0";
        __doPostBack('<%= rcbUser.UniqueID %>', '');
    }
</script>
<script type="text/javascript">
    let selectedUsers = [];
    const maxUsers = 3;

    function pageLoad() {
        initializeTagsFromHiddenFields();
    }

    function initializeTagsFromHiddenFields() {

        selectedUsers = [];
        const container = document.getElementById('emailTagsContainer');
        if (container) {
            container.innerHTML = '';
        }


        const emailsField = document.getElementById('<%= hfSelectedEmails.ClientID %>');
        const idsField = document.getElementById('<%= hfSelectedUserIds.ClientID %>');

        console.log('idsField:' + idsField.value);

        if (emailsField && emailsField.value && emailsField.value.trim() !== '' &&
            idsField && idsField.value && idsField.value.trim() !== '') {

            const emails = emailsField.value.split(';').filter(e => e.trim() !== '');
            const ids = idsField.value.split(',').filter(id => id.trim() !== '');

            const minLength = Math.min(emails.length, ids.length);

            for (let i = 0; i < minLength; i++) {
                const email = emails[i].trim();
                const userId = ids[i].trim();

                if (email && userId) {
                    const userName = email.split('@')[0];

                    console.log('Loading user:', i, 'ID:', userId, 'Email:', email);

                    selectedUsers.push({
                        id: userId,
                        name: userName,
                        email: email
                    });

                    if (selectedUsers.length >= 2) {
                        console.log('selectedUsers_0:' + selectedUsers[0].id);
                        createEmailTag(selectedUsers[0].id, selectedUsers[0].name, selectedUsers[0].email);
                    }
                    
                   // createEmailTag(userId, userName, email);
                }
            }
        }
        console.log('Initialized selectedUsers:', selectedUsers.map(u => ({ id: u.id, email: u.email })));
    }

    function onItemChecked(sender, args) {
        console.log('onItemChecked event');
        const item = args.get_item();
        const isChecked = item.get_checked();

        if (isChecked) {
            if (selectedUsers.length >= maxUsers) {
                item.set_checked(false);
                alert('Maximum ' + maxUsers + ' users allowed');
                return;
            }
        
        }


        var btnAdd = document.getElementById('btnAddEmail');


        console.log('item: ' + item.get_value());
        if (item && item.get_value() !== '') {
            console.log('in the if');
        } else {
            console.log('else');
        }

        __doPostBack('<%= rcbUser.UniqueID %>', '');
    }

    function addEmailFromCombo() {
        //console.log('addemailfromcombo');

        if (selectedUsers.length >= 1) {
            const container = document.getElementById('emailTagsContainer');
            if (container) {
                container.innerHTML = '';
            }
        }

        const emailsField = document.getElementById('<%= hfSelectedEmails.ClientID %>');
        const idsField = document.getElementById('<%= hfSelectedUserIds.ClientID %>');
        console.log('emailsField: ' + emailsField.value + ' idsField: ' + idsField.value);
     

        var txtEmails = document.getElementById('<%= txtEmail.ClientID %>');
        if (!txtEmails || !txtEmails.value.trim()) {
            alert('No email');
            return;
        }
        console.log('txtemails:' + txtEmails.value)
        var emailsText = txtEmails.value;
        var emailLines = emailsText.split(';');


        if (selectedUsers.length > 0) {
            selectedUsers.forEach((user, index) => {
                console.log('Usuario ' + index + ':' + user.id + '-' + user.email);
                createEmailTag(user.id, user.name, user.email);
            });
        }
             
        const combo = $find('<%= rcbUser.ClientID %>');
        if (combo) {
            combo.clearSelection();
            combo.set_text('');
        }
    
        const currentUserEmail = document.getElementById('<%= hfCurrentUserEmail.ClientID %>');
        if (currentUserEmail) {
            currentUserEmail.value = '';
        }
    }

    function addEmailTag(userId, userName, email) {
        if (selectedUsers.length >= maxUsers) {
            return;
        }
        if (selectedUsers.find(u => u.id === userId)) {
            //alert('User already selected');
            return;
        }

        selectedUsers.push({
            id: userId,
            name: userName,
            email: email
        });

        createEmailTag(userId, userName, email);
        updateHiddenFields();
    }

    function createEmailTag(userId, userName, email) {
        const container = document.getElementById('emailTagsContainer');
        if (!container) return;

        const tag = document.createElement('div');
        tag.classList.add('email-tag');
        const isValid = validateEduEmail(email);
        tag.classList.add(isValid ? 'valid' : 'invalid');
        tag.setAttribute('data-user-id', userId.toString());
        tag.innerHTML = isValid
            ? '<span class="icon"><i class="fa fa-check-circle"></i></span><span class="label"> ' + email + '</span><span class="note">valid</span><span class="remove" onclick="removeTag(this)">&times;</span>'
            : '<span class="icon"><i class="fa fa-exclamation-circle"></i></span><span class="label">' + email + '</span><span class="note">Must be .edu email <b>invalid</b></span><span class="remove" onclick="removeTag(this)">&times;</span>';

        container.appendChild(tag);
        //console.log('Created tag with data-user-id:', tag.getAttribute('data-user-id'));
    }


    function validateEduEmail(email) {
        //const pattern = /^[^@\s]+@[^@\s]*\.edu(\.[^@\s]*)?$/i;
        const pattern = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
        return pattern.test(email);
    }


    function removeTag(span) {
        const tag = span.parentNode;
        const userId = tag.getAttribute('data-user-id');

        console.log('Removing user with ID:', userId);
        console.log('selectedUsers ANTES:', selectedUsers.map(u => ({ id: u.id, email: u.email })));

        const userToRemove = selectedUsers.find(user => user.id === userId);

        if (userToRemove) {
            console.log('Found user to remove:', userToRemove);

            selectedUsers = selectedUsers.filter(user => user.id !== userId);
            updateTextBoxFromSelectedUsers();

/*            removeEmailFromTextBox(userToRemove.email);*/
            tag.remove();
            updateHiddenFieldsInOrder();

            uncheckComboItem(userId);

            const currentUserEmail = document.getElementById('<%= hfCurrentUserEmail.ClientID %>');
            if (currentUserEmail && currentUserEmail.value === userToRemove.email) {
                currentUserEmail.value = '';
            }

            if (selectedUsers.length === 0) {
                clearAllComboSelections();
            }
        }

        console.log('selectedUsers remaining:', selectedUsers.length);
        console.log('Current users:', selectedUsers.map(u => ({ id: u.id, email: u.email })));
    }

    function updateHiddenFieldsInOrder() {
        const emailsField = document.getElementById('<%= hfSelectedEmails.ClientID %>');
        const idsField = document.getElementById('<%= hfSelectedUserIds.ClientID %>');

        if (emailsField && idsField) {
            if (selectedUsers.length > 0) {
                emailsField.value = selectedUsers.map(u => u.email).join(';');
                idsField.value = selectedUsers.map(u => u.id).join(',');
            } else {
                emailsField.value = '';
                idsField.value = '';
            }
        }
    }

    function updateTextBoxFromSelectedUsers() {
        const txtEmails = document.getElementById('<%= txtEmail.ClientID %>');
        if (!txtEmails) return;

        if (selectedUsers.length > 0) {
            const emails = selectedUsers.map(user => user.email);
            txtEmails.value = emails.join('; ') + '; ';
        } else {
            txtEmails.value = '';
        }
    }

    function uncheckComboItem(userId) {
        const combo = $find('<%= rcbUser.ClientID %>');
        if (!combo) {
            console.log('Combo not found');
            return;
        }

        let item = combo.findItemByValue(userId);

        if (!item) {
            const numericId = extractNumericId(userId);
            item = combo.findItemByValue(numericId);
            console.log('Trying with numeric ID:', numericId);
        }

        if (item && item.get_checked()) {
            console.log('Unchecking item:', item.get_text());
            item.set_checked(false);
        } else {
            console.log('Item not found or not checked for userId:', userId);
        }
    }

    function clearAllComboSelections() {
        const combo = $find('<%= rcbUser.ClientID %>');
        if (combo) {
            console.log('Clearing all combo selections');
            combo.clearSelection();

            const items = combo.get_items();
            for (let i = 0; i < items.get_count(); i++) {
                const item = items.getItem(i);
                if (item.get_checked()) {
                    item.set_checked(false);
                }
            }
        }
    }
   
    function extractNumericId(userId) {
        if (!userId) return '';
        const match = userId.match(/^(\d+)/);
        return match ? match[1] : userId;
    }

    function updateAllHiddenFields() {
        const emailsField = document.getElementById('<%= hfSelectedEmails.ClientID %>');
        const idsField = document.getElementById('<%= hfSelectedUserIds.ClientID %>');

        if (emailsField && idsField) {
            if (selectedUsers.length > 0) {
                emailsField.value = selectedUsers.map(u => u.email).join(';');
                idsField.value = selectedUsers.map(u => u.id).join(',');
            } else {
                emailsField.value = '';
                idsField.value = '';
            }
        }
    }


    function removeEmailFromTextBox(emailToRemove) {
        const txtEmails = document.getElementById('<%= txtEmail.ClientID %>');
        if (!txtEmails || !txtEmails.value) return;

        let content = txtEmails.value;

        const patterns = [
            emailToRemove + '; ',     
            emailToRemove + ';',      
            '; ' + emailToRemove,     
            emailToRemove             
        ];

        let found = false;
        for (let pattern of patterns) {
            if (content.includes(pattern)) {
                content = content.replace(pattern, '');
                found = true;
                break;
            }
        }

        content = content.trim();
        content = content.replace(/;\s*;/g, ';');  
        content = content.replace(/;\s*$/, '');    
        content = content.replace(/^\s*;/, '');    

        if (content && !content.endsWith('; ')) {
            content = content + '; ';
        }

        txtEmails.value = content;
    }

    function openAddNewUser() {
        console.log('Add new user');

        toggleNewUserPanel();
        var combo = $find('<%= rcbUser.ClientID %>');
        if (combo) {
            combo.hideDropDown();
        }
    }

    function validateForm(sender, args) {
        var firstName = $find('<%= txtdata1_1.ClientID %>');
        var lastName = $find('<%= txtdata1_2.ClientID %>');
        var username = $find('<%= txtdata1_3.ClientID %>');
        var email = $find('<%= txtdata2.ClientID %>');
        var role = $find('<%= rcbRoles.ClientID %>');
        var subjects = $find('<%= rcbSubjects.ClientID %>');

        
        var errors = [];
        var isValid = true;

        
        //clearValidationStyles();

        if (!firstName || !firstName.get_value().trim()) {
            errors.push("First Name is required");
            highlightError(firstName);
            isValid = false;
        }

        if (!lastName || !lastName.get_value().trim()) {
            errors.push("Last Name is required");
            highlightError(lastName);
            isValid = false;
        }

        if (!username || !username.get_value().trim()) {
            errors.push("Username is required");
            highlightError(username);
            isValid = false;
        } else if (username.get_value().trim().length < 3) {
            errors.push("Username must be at least 3 characters long");
            highlightError(username);
            isValid = false;
        }

        if (!email || !email.get_value().trim()) {
            errors.push("Email is required");
            highlightError(email);
            isValid = false;
        } else if (!validateEmail(email.get_value().trim())) {
            errors.push("Please enter a valid email address");
            highlightError(email);
            isValid = false;
        }

        if (!role || !role.get_value() || role.get_value() === "") {
            errors.push("Please select a role");
            highlightError(role);
            isValid = false;
        }

        var subjectDiv = document.getElementById('divSubject');
        if (subjectDiv && subjectDiv.style.display !== 'none') {
            if (!subjects || subjects.get_checkedItems().length === 0) {
                errors.push("Please select at least one subject");
                highlightError(subjects);
                isValid = false;
            }
        }


        if (!isValid) {
            showValidationErrors(errors);
        } else {
            if (confirm("Are you sure you want to save this new user?")) {
                __doPostBack('<%= rbSaveNewUserForm.UniqueID %>', '');
            }
            return false;
        }
    }

    function validateEmail(email) {
        var emailPattern = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
        return emailPattern.test(email);
    }

    function showValidationErrors(errors) {
        var existingError = document.getElementById('validationErrorDiv');
        if (existingError) {
            existingError.remove();
        }

        var errorDiv = document.createElement('div');
        errorDiv.id = 'validationErrorDiv';
        errorDiv.style.cssText = 'background-color: #f8d7da; border: 1px solid #f5c6cb; color: #721c24; padding: 10px; margin: 10px 0; border-radius: 4px;';

        var errorHTML = '<strong>Please correct the following errors:</strong><ul style="margin: 5px 0 0 20px;">';
        errors.forEach(function (error) {
            errorHTML += '<li>' + error + '</li>';
        });
        errorHTML += '</ul>';

        errorDiv.innerHTML = errorHTML;

        var panel = document.getElementById('<%= pnlNewUser.ClientID %>');
        if (panel) {
            panel.insertBefore(errorDiv, panel.firstChild);
            panel.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
    }
    function highlightError(control) {
        if (!control) return;

        var element;

        if (control.get_element) {
            element = control.get_element();
        }
        else if (control.get_inputDomElement) {
            element = control.get_inputDomElement();
        }

        if (element) {
            element.style.border = "2px solid #dc3545";
            element.style.backgroundColor = "#f8d7da";
        }
    }

    function updateTextBoxFromArray() {
        const txtEmails = document.getElementById('<%= txtEmail.ClientID %>');
        if (!txtEmails) return;

        const emails = selectedUsers.map(user => user.email);
        txtEmails.value = emails.join('; ');
    }

    function updateHiddenFields() {
        updateHiddenFieldsInOrder();
    }

    function onComboSelectionChanged(sender, args) {
        
        var btnAdd = document.getElementById('btnAddEmail');
        var selectedItem = sender.get_selectedItem();

        if (selectedItem && selectedItem.get_value() !== '') {
            console.log('disable button');
            //btnAdd.disabled = false;
            btnAdd.classList.remove('btn btn-secondary btn-rounded');
            btnAdd.classList.add('btn btn-primary btn-rounded');
        } else {
            console.log('enable button');
            //btnAdd.disabled = true;
            btnAdd.classList.remove('btn btn-primary btn-rounded');
            btnAdd.classList.add('btn btn-secondary btn-rounded');
        }
    }

    function extractEmailFromText(text) {
        const emailMatch = text.match(/([a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,})/);
        if (emailMatch) {
            return emailMatch[1];
        }
        const name = text.split('(')[0].trim();
        return name.toLowerCase().replace(/\s+/g, '.') + '@norco.edu';
    }

    if (typeof Sys !== 'undefined') {
        Sys.Application.add_load(function () {
            initializeTagsFromHiddenFields();
        });
    }

    function onRadWindowLoad(sender, args) {
        var window = sender;
        window.get_element().querySelector('.rwTopBar').style.display = 'none';

    }


    function GetRadWindow() {
        var oWindow = null;
        if (window.radWindow) oWindow = window.radWindow;
        else if (window.frameElement && window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
        return oWindow;
    }


    function closeWindow() {
        var wnd = GetRadWindow();
        if (wnd) {
            wnd.close();
        }
    }

   function closeWindowAction() {
      sessionStorage.setItem('CPLProcessAction','True');
      var wnd = GetRadWindow();
      if (wnd) {
          wnd.close();
      }
   }

    
    function toggleNewUserPanel() {
        var wnd = GetRadWindow();
        var heightDelta = 280;
        var currentHeight = wnd.get_height();
        var currentTop = wnd.get_top();
        var button = $find("<%= rbAddUser.ClientID %>");
        var iconContainer = button.get_element().querySelector("i");
        var comboBox = $find("<%= rcbUser.ClientID %>");

        var panel = document.getElementById("pnlNewUser");
        if (panel.style.display === "none" || panel.style.display === "") {
            panel.style.display = "block";
            wnd.set_height(currentHeight + heightDelta);
            wnd.set_top(currentTop - (heightDelta / 2));
            iconContainer.className = "fa fa-minus-circle";
            comboBox.set_enabled(false);
            document.getElementById("hfToggleIndicator").value = "1";
        } else {
            panel.style.display = "none";
            wnd.set_height(currentHeight - heightDelta);
            wnd.set_top(currentTop + (heightDelta / 2));
            iconContainer.className = "fa fa-plus-circle";
            comboBox.set_enabled(true);
            document.getElementById("hfToggleIndicator").value = "0";
        }
    }

    function toggleNewUserPanelNewUser() {
        var wnd = GetRadWindow();
        var heightDelta = 280;
        var currentHeight =550;
        var currentTop = wnd.get_top();
        var button = $find("<%= rbAddUser.ClientID %>");
        //var iconContainer = button.get_element().querySelector("i");
     

        var panel = document.getElementById("pnlNewUser");
     
        panel.style.display = "block";
        wnd.set_height(currentHeight + heightDelta);
        wnd.set_top(currentTop - (heightDelta / 2));
        //iconContainer.className = "fa fa-minus-circle";

        var NewUserExists = document.getElementById("hfUserExists").value;
        if (NewUserExists == "true") {
            showMessageAlter("The user already exists.");
            document.getElementById("hfUserExists").value = "false";
        }
    }

    function showMessageAlter(message) {

        Toastify({
            text: message,
            duration: 2000,
            gravity: "top",
            position: "left",
            backgroundColor: "#4CAF50",
            className: "toast-big"
        }).showToast();

    }

    function CancelConfirmModalCplProcess() {
        var wnd = $find("<%= modalConfirmCPLProcess.ClientID %>");
        wnd.close();
    }

    function CancelConfirmModalCplProcessWSending() {
        var wnd = $find("<%= modalConfirmCPLProcessWSending.ClientID %>");
        wnd.close();
    }

    function confirmSending() {
        if (validEntryData()) {
            confirmSendingPostBack();
        }
    }
    function confirmWSending() {
        confirmWSendingPostBack();
    }

    function confirmSendingPostBack() {
        __doPostBack('<%= btnbConfirmSending.UniqueID %>', '');
     }
     function confirmWSendingPostBack() {
         __doPostBack('<%= btnbConfirmWSending.UniqueID %>', '');
     }

    function validEntryData() {
        var txtEmails = document.getElementById('<%= txtEmail.ClientID %>');
    
        if (!txtEmails || !txtEmails.value.trim()) {
            showMessage("You must select at least one email recipient.");
            return false;
        }
    
        const emailList = txtEmails.value.trim();
        const emails = emailList.split(';');
    
        for (let i = 0; i < emails.length; i++) {
            const email = emails[i].trim();
            if (email && !validEmail(email)) {
                showMessage(`Invalid email format: ${email}`);
                return false;
            }
        }
    

            const message = $find("<%= txtMultiline.ClientID %>").get_value();
            if (message === "") {
                showMessage("You must write a message.");
                return false;
            }

            return true;

            function showMessage(message) {
                Toastify({
                    text: message,
                    duration: 2000,
                    gravity: "top",
                    position: "left",
                    backgroundColor: "#4CAF50",
                    className: "toast-big"
                }).showToast();
            }

            function validEmail(email) {
                const pattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
                return pattern.test(email);
            }
    }

    function triggerLostFocus() {
        __doPostBack('<%= txtdata1_1.UniqueID %>', '');
    }

    function onFacultySelected() {
     
        const role = $find("<%= rcbRoles.ClientID %>").get_text();

         var subject = document.getElementById("divSubject");

        if (role == "Faculty") {
            subject.style.display = "block";
        } else {
          
            subject.style.display = "none";
        }
    }

</script>


</html>
