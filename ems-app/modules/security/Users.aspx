<%@ Page Title="" Language="C#" MasterPageFile="~/Common/templates/main.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="ems_app.modules.security.Users" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphStyles" runat="server">
    <style>
        
        /* User Management Tab Slider Styles */
        .user-management-tabs {
            display: flex;
            margin-bottom: 10px;
            border-bottom: 1px solid #dee2e6;
        }

        .tab-button {
            background: #f8f9fa;
            border: 1px solid #dee2e6;
            border-bottom: none;
            padding: 12px 24px;
            cursor: pointer;
            font-weight: 500;
            color: #495057;
            transition: all 0.3s ease;
            margin-right: 2px;
            border-radius: 8px 8px 0 0;
            font-size: 14px;
        }

        .tab-button:hover {
            background: #e9ecef;
            color: #212529;
        }

        .tab-button.active {
            background: #203864;
            color: white;
            border-color: #203864;
            box-shadow: 0 2px 4px rgba(0,123,255,0.25);
        }

        .tab-button.active:hover {
            background: #13213b;
            border-color: #13213b;
        }

        .tab-content {
            display: none;
        }

        .tab-content.active {
            display: block;
        }

        /* Contact Log Styles */
        .contact-log-toolbar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 20px;
            padding: 15px;
            background: #f8f9fa;
            border-radius: 8px;
        }

        .search-box {
            flex: 1;
            max-width: 300px;
            margin-right: 15px;
        }

        .search-box input {
            width: 100%;
            padding: 8px 12px;
            border: 1px solid #ced4da;
            border-radius: 4px;
            font-size: 14px;
        }

        .btn-role-descriptions {
            background: #6c757d;
            color: white;
            border: none;
            padding: 8px 16px;
            border-radius: 4px;
            font-size: 14px;
            cursor: pointer;
            text-decoration: none;
            display: inline-flex;
            align-items: center;
            gap: 5px;
        }

        .btn-role-descriptions:hover {
            background: #5a6268;
            color: white;
            text-decoration: none;
        }

        .contact-cards {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
            gap: 20px;
            margin-bottom: 30px;
        }

        .contact-card {
            background: white;
            border: 1px solid #e3e6f0;
            border-radius: 8px;
            padding: 20px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }

        .contact-card h4 {
            color: #203864;
            font-size: 16px;
            font-weight: 600;
            margin-bottom: 15px;
            border-bottom: 2px solid #e3e6f0;
            padding-bottom: 10px;
        }

        .contact-item {
            margin-bottom: 12px;
            padding: 8px 0;
            border-bottom: 1px solid #f1f1f1;
        }

        .contact-item:last-child {
            border-bottom: none;
        }

        .contact-name {
            font-weight: 600;
            color: #2e2e2e;
            font-size: 14px;
        }

        .contact-role {
            color: #858796;
            font-size: 12px;
            margin: 2px 0;
        }

        .contact-email {
            color: #203864;
            font-size: 12px;
            text-decoration: none;
        }

        .contact-date {
            color: #858796;
            font-size: 11px;
            float: right;
        }

        .institution-contacts-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
            gap: 15px;
            margin-top: 20px;
        }

        .role-section {
            background: #f8f9fa;
            padding: 15px;
            border-radius: 6px;
            border-left: 3px solid #28a745;
        }

        .role-section h5 {
            color: #28a745;
            margin: 0 0 10px 0;
            font-size: 14px;
            font-weight: 600;
        }

        /* Institution Contacts Card Styles - matching MAP Initiative cards */
        .institution-contact-cards {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
            gap: 20px;
            margin-bottom: 30px;
        }

        .institution-contact-card {
            background: white;
            border: 1px solid #e3e6f0;
            border-radius: 8px;
            padding: 20px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }

        .institution-contact-card h4 {
            color: #203864;
            font-size: 16px;
            font-weight: 600;
            margin-bottom: 15px;
            border-bottom: 2px solid #e3e6f0;
            padding-bottom: 10px;
        }

        .institution-contact-item {
            margin-bottom: 12px;
            padding: 8px 0;
            border-bottom: 1px solid #f1f1f1;
        }

        .institution-contact-item:last-child {
            border-bottom: none;
        }

        .institution-role-title {
            font-weight: 600;
            color: #2e2e2e;
            font-size: 14px;
            margin-bottom: 4px;
        }

        .institution-contact-person {
            color: #203864;
            font-size: 12px;
            text-decoration: none;
            display: block;
        }

        .institution-contact-person:hover {
            text-decoration: underline;
        }

        .institution-not-assigned {
            color: #858796;
            font-size: 12px;
            font-style: italic;
        }

        .ambassador-details label {
            display: block;
            margin-top: 10px;
            font-weight: bold;
            color: #607D8B;
        }

        .ambassador-details a {
            color: darkblue;
            font-size: 11px !important;
        }

        .role-tooltip {
            display: flex;
            align-items: end;
        }

        .role-tooltip label {
            margin-right: 4px;
        }

        .RadGrid_Material {
            border-radius: 12px;
            overflow: hidden;
            border: 1px solid #adadad;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }

        .RadGrid_Material .rgHeader th {
            color: #555555;
            font-weight: 600;
            background: transparent;
        }

        .RadGrid_Material .rgHeader th {
            color: #555555;
            font-weight: 600;
            background: transparent;
            text-align: center !important;
        }

        .RadGrid_Material .rgHeader th .rgHeaderDiv {
            text-align: center !important;
        }

        .RadGrid_Material .rgHeader th a {
            text-align: center !important;
            display: block;
            width: 100%;
        }

        .RadGrid_Material .rgHeader th .rgSorted {
            text-align: center !important;
        }

        .RadGrid_Material .rgHeader th span {
            text-align: center !important;
            display: block;
            width: 100%;
        }

        .RadGrid_Material .rgMasterTable {
            border-radius: 12px;
            overflow: hidden;
        }

        .RadGrid_Material .rgHeader {
            background: #d9dadb;
            border-bottom: 1px solid #dee2e6;
        }

        .RadGrid_Material .rgHeader th:first-child {
            border-top-left-radius: 12px;
        }

        .RadGrid_Material .rgHeader th:last-child {
            border-top-right-radius: 12px;
        }

        .RadGrid_Material .rgMasterTable tr:last-child td:first-child {
            border-bottom-left-radius: 12px;
        }

        .RadGrid_Material .rgMasterTable tr:last-child td:last-child {
            border-bottom-right-radius: 12px;
        }

        .RadGrid_Material .rgFooter td:first-child {
            border-bottom-left-radius: 12px;
        }

        .RadGrid_Material .rgFooter td:last-child {
            border-bottom-right-radius: 12px;
        }

        .RadGrid_Material .rgPager {
            border-bottom-left-radius: 12px;
            border-bottom-right-radius: 12px;
            background: #d9dadb;
            border-top: 1px solid #dee2e6;
        }

       
        .RadGrid_Material .rgPager td {
            background: #d9dadb !important;
        }

        .RadGrid_Material .rgPager .rgPagerTable {
            background: #d9dadb !important;
        }

        .RadGrid_Material .rgPager .rgPagerTable td {
            background: transparent !important;
        }

        .RadGrid_Material .rgPager,
        .RadGrid_Material .rgPager td,
        .RadGrid_Material .rgPager span,
        .RadGrid_Material .rgPager .rgInfoPart,
        .RadGrid_Material .rgPager .rgAdvancedPart,
        .RadGrid_Material .rgPager .rgPages,
        .RadGrid_Material .rgPager .rgNumPart {
            color: #000000 !important;
        }
        
        .RadGrid_Material .rgPager .rgInfoPart span,
        .RadGrid_Material .rgPager .rgAdvancedPart span {
            color: #000000 !important;
        }
        
        .RadGrid_Material .rgPager a {
            color: #203864 !important;
        }

        .RadGrid_Material .rgPager a:hover {
            color: #0056b3 !important;
        }
        
        .RadGrid_Material .rgMasterTable {
            border-collapse: separate;
            border-spacing: 0;
        }
        
        .RadGrid_Material .rgFilterRow td {
            border-bottom: 1px solid #dee2e6;
        }
        
        .RadGrid_Material .rgCommandRow {
            background: #f1f1f1;
        }

        .RadGrid_Material .rgCommandRow td:first-child {
            border-top-left-radius: 12px;
        }

        .RadGrid_Material .rgCommandRow td:last-child {
            border-top-right-radius: 12px;
        }
   
        .RadGrid_Material .rgFilterRow input[type="text"] {
            border-radius: 15px !important;
            padding: 6px 12px !important;
            border: 1px solid #ced4da !important;
            font-size: 14px !important;
        }

        .RadGrid_Material .rgFilterRow .RadTextBox .riTextBox {
            border-radius: 15px !important;
            padding: 6px 12px !important;
            border: 1px solid #ced4da !important;
            font-size: 14px !important;
        }

        /*.RadGrid_Material .rgFilterRow input[type="text"]:focus,
        .RadGrid_Material .rgFilterRow .RadTextBox .riTextBox:focus {
            border-color: #203864 !important;
            box-shadow: 0 0 0 0.2rem rgba(0, 123, 255, 0.25) !important;
            outline: none !important;
        }*/

        /*.RadGrid_Material .rgFilterRow td input {
            border-radius: 15px !important;
            padding: 6px 12px !important;
            border: 1px solid #ced4da !important;
            font-size: 14px !important;
            transition: border-color 0.15s ease-in-out, box-shadow 0.15s ease-in-out !important;
        }*/

        .RadGrid_Material .rgRow .RadDropDownList,
        .RadGrid_Material .rgAltRow .RadDropDownList {
            min-width: 120px !important;
            width: 120px !important;
        }

        .RadGrid_Material .rgRow .RadDropDownList .rddlInput,
        .RadGrid_Material .rgAltRow .RadDropDownList .rddlInput {
            padding: 8px 12px !important;
            font-size: 14px !important;
            min-height: 32px !important;
            line-height: 1.4 !important;
        }

        .RadGrid_Material .rgRow .RadDropDownList .rddlArrow,
        .RadGrid_Material .rgAltRow .RadDropDownList .rddlArrow {
            width: 20px !important;
            height: 32px !important;
        }

        .RadGrid_Material .rgFilterRow .RadComboBox {
            min-width: 120px !important;
            width: 120px !important;
        }

        .RadGrid_Material .rgFilterRow .RadComboBox .rcbInput {
            padding: 8px 12px !important;
            font-size: 14px !important;
            min-height: 32px !important;
            line-height: 1.4 !important;
        }

        /*.RadGrid_Material .rgFilterRow .RadDatePicker {
            min-width: 120px !important;
            width: 120px !important;
            text-align: center !important;
        }*/

        .RadGrid_Material .rgRow td,
        .RadGrid_Material .rgAltRow td,
        .RadGrid_Material .rgFilterRow td {
            padding: 8px 6px !important;
            vertical-align: middle !important;
        }

        .RadGrid_Material .rgRow td:nth-last-child(3),
        .RadGrid_Material .rgAltRow td:nth-last-child(3),
        .RadGrid_Material .rgRow td:nth-last-child(2), 
        .RadGrid_Material .rgAltRow td:nth-last-child(2),
        .RadGrid_Material .rgRow td:nth-last-child(1),
        .RadGrid_Material .rgAltRow td:nth-last-child(1) {
            text-align: center !important;
            padding: 8px 12px !important;
        }
 
        .status-dropdown {
            min-width: 120px !important;
            width: 120px !important;
        }

        .status-dropdown .rddlInput {
            padding: 8px 12px !important;
            font-size: 14px !important;
            min-height: 32px !important;
            text-overflow: ellipsis !important;
            white-space: nowrap !important;
            overflow: hidden !important;
            width: calc(100% - 20px) !important;
        }

        .users-toolbar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 10px;
            padding: 5px;
            background: white;
            border-radius: 8px;
        }

        .users-toolbar-left {
            display: flex;
            align-items: center;
            gap: 20px;
        }

        .users-toolbar-right {
            display: flex;
            align-items: center;
            gap: 15px;
        }

        .users-search-box {
            flex: 1;
            max-width: 300px;
            margin-right: 15px;
        }

        .users-search-box input {
            width: 100%;
            padding: 8px 12px;
            border: 1px solid #ced4da;
            border-radius: 4px;
            font-size: 14px;
        }

        .users-search-box {
            display: none !important;
        }

        .search-box {
            display: none !important;
        }

        .btn-add-new {
            background: #28a745;
            color: white;
            border: none;
            padding: 8px 16px;
            border-radius: 4px;
            font-size: 14px;
            cursor: pointer;
            text-decoration: none;
            display: inline-flex;
            align-items: center;
            gap: 5px;
        }

        .btn-add-new:hover {
            background: #218838;
            color: white;
            text-decoration: none;
        }

        /* Hide the tab strip in the modal */
        .user-modal-body .RadTabStrip {
            display: none !important;
        }

        /* Make sure the multipage content is visible */
        .user-modal-body .RadMultiPage {
            margin-bottom: 0;
        }

        .user-modal-body .RadPageView {
            display: block !important;
        }

        .user-modal-content {
            position: fixed;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            background: white;
            border-radius: 8px;
            box-shadow: 0 4px 20px rgba(0, 0, 0, 0.3);
            width: 90%;
            max-width: 450px; /* Narrower default */
            max-height: 90vh;
            overflow-y: auto;
            z-index: 1001;
        }

        .user-modal-body .alert {
            margin-bottom: 15px;
        }

        .user-modal-body .alert-warning {
            background-color: #fff3cd;
            border-color: #ffecb5;
            color: #856404;
            padding: 12px 15px;
            border-radius: 6px;
            border: 1px solid transparent;
            font-size: 14px;
            line-height: 1.4;
        }

        .user-modal-body .alert-success {
            background-color: #d4edda;
            border-color: #c3e6cb;
            color: #155724;
            padding: 12px 15px;
            border-radius: 6px;
            border: 1px solid transparent;
            font-size: 14px;
            line-height: 1.4;
        }

        .user-modal-body .alert-danger {
            background-color: #f8d7da;
            border-color: #f5c6cb;
            color: #721c24;
            padding: 12px 15px;
            border-radius: 6px;
            border: 1px solid transparent;
            font-size: 14px;
            line-height: 1.4;
        }

        /* Ensure error message is visible and properly formatted */
        .user-modal-body #lblUserMessage {
            display: block;
            font-weight: 500;
        }

        .user-modal-body #lblUserMessage:empty {
            display: none;
        }

        .user-modal-body #Panel1,
        .user-modal-body #Panel2,
        .user-modal-body #pnlUserRoles,
        .user-modal-body #pnlUserSubjects {
            display: none !important;
        }

        .platform-toggle-container {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin: 10px 0;
            padding: 10px;
            background: white;
        }

        .platform-toggle-label {
            font-weight: bold;
            color: #495057;
            margin: 0;
        }

        .platform-toggle-switch {
            position: relative;
            width: 60px;
            height: 30px;
            background: #ccc;
            border-radius: 15px;
            cursor: pointer;
            transition: background 0.3s;
        }

        .platform-toggle-switch.active {
            background: #203864;
        }

        .platform-toggle-slider {
            position: absolute;
            top: 2px;
            left: 2px;
            width: 26px;
            height: 26px;
            background: white;
            border-radius: 50%;
            transition: transform 0.3s;
            box-shadow: 0 2px 4px rgba(0,0,0,0.2);
        }

        .platform-toggle-switch.active .platform-toggle-slider {
            transform: translateX(30px);
        }

        .platform-toggle-text {
            margin-left: 10px;
            margin-right: 10px;
            font-weight: 500;
            color: #666;
        }

        /* Hide platform-dependent fields by default */
        .platform-dependent-fields {
            display: none;
            animation: fadeIn 0.3s ease-in-out;
        }

        .platform-dependent-fields.show {
            display: block;
        }

        @keyframes fadeIn {
            from { opacity: 0; transform: translateY(-10px); }
            to { opacity: 1; transform: translateY(0); }
        }

        .btn-resend-credentials {
            background: #17a2b8;
            color: white;
            border: none;
            padding: 6px 12px;
            border-radius: 4px;
            font-size: 12px;
            cursor: pointer;
            text-decoration: none;
            display: inline-flex;
            align-items: center;
            gap: 5px;
            margin-top: 5px;
        }

        .btn-resend-credentials:hover {
            background: #138496;
            color: white;
            text-decoration: none;
        }

        .btn-resend-credentials:disabled {
            background: #6c757d;
            cursor: not-allowed;
            opacity: 0.65;
        }

        /* More specific targeting to avoid affecting other fields */
        .username-dependent-disabled {
            opacity: .5 !important;
            pointer-events: none !important; /* prevent opening */
        }

        /* Ensure college roles are never affected by username logic */
        #<%= rcbCollegeRoles.ClientID %> {
            opacity: 1 !important;
            pointer-events: auto !important;
        }

        #<%= rcbCollegeRoles.ClientID %> .rcbInput {
            opacity: 1 !important;
            pointer-events: auto !important;
        }

        /* Ensure email field is never affected */
        #<%= rtbEmail.ClientID %> {
            opacity: 1 !important;
            pointer-events: auto !important;
        }

        /* Ensure resend credentials button visibility is independent */
        #<%= btnResendCredentials.ClientID %> {
            /* Don't let other CSS rules interfere */
            position: relative !important;
            z-index: 1 !important;
        }

        /* Password field specific visibility control */
        #passwordRow.password-field-hidden {
            display: none !important;
            opacity: 0 !important;
        }

        #passwordRow.password-field-visible {
            display: block !important;
            opacity: 1 !important;
            animation: fadeInDown 0.3s ease-in-out;
        }

        /* Ensure other form fields are not affected by password field logic */
        .user-modal-body .row:not(#passwordRow) {
            display: block !important;
            visibility: visible !important;
        }

        .btn-export {
            background: #17a2b8;
            color: white;
            border: none;
            padding: 8px 16px;
            border-radius: 4px;
            font-size: 14px;
            cursor: pointer;
            text-decoration: none;
            display: inline-flex;
            align-items: center;
            gap: 5px;
        }

        .btn-export:hover {
            background: #138496;
            color: white;
            text-decoration: none;
        }

        /*.col-12.col-md-3 {
            display: none;
            align-self: flex-start;
            margin-top: 76px; 
        }

        .col-12.col-md-3.user-selected {
            display: block;
            align-self: flex-start;
            margin-top: 76px; 
        }*/

        

        .RadGrid_Material .rgRow > td > a, .RadGrid_Material .rgAltRow > td > a {
            color: #455A64 !important;
        }

        .additional-role-bubble {
            display: inline-block;
            background-color: #f8f9fa; 
            color: #212529; 
            padding: 4px 8px;
            margin: 2px;
            border-radius: 12px;
            font-size: 11px;
            font-weight: 500;
            white-space: nowrap;
            line-height: 1.2;
            border: 1px solid #212529; 
        }

        .additional-role-bubbles-container {
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
            gap: 2px;
            max-width: 100px; 
        }

        .additional-role-bubble:hover {
            background-color: #e9ecef; 
            cursor: default;
        }

        .RadGrid_Material .rgRow td .additional-role-bubbles-container,
        .RadGrid_Material .rgAltRow td .additional-role-bubbles-container {
            margin: 0;
            padding: 2px 0;
        }

        .subjects-multiselect-footer {
            padding: 10px;
            text-align: center;
            border-top: 1px solid #dee2e6;
            background-color: #f8f9fa;
        }

        .btn-subject-filter {
            background: #203864;
            color: white;
            border: none;
            padding: 8px 16px;
            border-radius: 4px;
            font-size: 12px;
            cursor: pointer;
            font-weight: 500;
            width: 100%;
        }

        .btn-subject-filter:hover {
            background: #13213b;
        }

        .btn-subject-filter:active {
            transform: translateY(1px);
        }

        .subject-bubble {
            display: inline-block;
            background-color: #f8f9fa; 
            color: #212529; 
            padding: 4px 8px;
            margin: 2px;
            border-radius: 12px;
            font-size: 11px;
            font-weight: 500;
            white-space: nowrap;
            line-height: 1.2;
            border: 1px solid #212529; 
        }

        .subject-bubbles-container {
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
            align-content: center;
            gap: 2px;
            max-width: 100px; 
        }

        
        .RadGrid_Material .rgRow td .subject-bubbles-container,
        .RadGrid_Material .rgAltRow td .subject-bubbles-container {
            margin: 0;
            padding: 2px 0;
        }

        
        .subject-bubble:hover {
            background-color: #e9ecef; 
            cursor: default;
        }

        .panel-body {
            border: 1px solid #dee2e6;
            border-radius: 8px;
            padding: 20px;
            background: white;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }

        /*.col-12.col-md-3 .panel-body {
            border: 1px solid #dee2e6;
            border-radius: 8px;
            padding: 20px;
            background: white;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }*/

        /*#pnlUser {
            border: 1px solid #dee2e6;
            border-radius: 8px;
            padding: 20px;
            background: #f8f9fa;
            margin-top: 10px;
        }*/

        /*.col-12.col-md-3 {
            display: none;
        }

        .col-12.col-md-3.user-selected {
            display: block;
        }*/

        /* Modal popup styles for user form */
        .user-modal-overlay {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0, 0, 0, 0.5);
            z-index: 1000;
            display: none;
        }

        .user-modal-content {
            position: fixed;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            background: white;
            border-radius: 8px;
            box-shadow: 0 4px 20px rgba(0, 0, 0, 0.3);
            width: 90%;
            max-width: 550px;
            max-height: 90vh;
            overflow-y: auto;
            z-index: 1001;
        }

        .user-modal-header {
            padding: 20px 20px 10px 20px;
            border-bottom: 1px solid #dee2e6;
            display: flex;
            justify-content: space-between;
            align-items: center;
            background: #f8f9fa;
            border-radius: 8px 8px 0 0;
        }

        .user-modal-header h4 {
            margin: 0;
            color: #203864;
            font-weight: 600;
        }

        .user-modal-close {
            background: none;
            border: none;
            font-size: 24px;
            cursor: pointer;
            color: #666;
            padding: 0;
            width: 30px;
            height: 30px;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .user-modal-close:hover {
            color: #000;
        }

        .user-modal-body {
            padding: 20px;
        }
        .alert.alert-info {
            background-color: #d1ecf1;
            border-color: #bee5eb;
            color: #0c5460;
            padding: 12px 15px;
            border-radius: 6px;
            border: 1px solid transparent;
            font-size: 14px;
            line-height: 1.4;
        }

        .alert.alert-info .fa {
            color: #0c5460;
        }

        /* Hide the right column completely */
        .col-12.col-md-3 {
            display: none !important;
        }

        /* Make the main content area full width */
        .users-main-content {
            width: 100% !important;
            max-width: 100% !important;
            flex: 0 0 100% !important;
        }

        /* Modal form styling */
        .user-modal-body #pnlUser {
            border: none;
            padding: 0;
            background: transparent;
            margin-top: 0;
        }

        .user-modal-body .RadTabStrip {
            margin-bottom: 15px;
        }

        .password-field-hidden {
            display: none !important;
        }

        .password-field-visible {
            display: block !important;
            animation: fadeInDown 0.3s ease-in-out;
        }

        @keyframes fadeInDown {
            from {
                opacity: 0;
                transform: translateY(-10px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        .role-bubble {
            display: inline-block;
            background-color: #e3f2fd;
            color: #1565c0;
            padding: 4px 8px;
            margin: 2px;
            border-radius: 12px;
            font-size: 11px;
            font-weight: 500;
            white-space: nowrap;
            line-height: 1.2;
            border: 1px solid #1565c0;
        }

        .role-bubbles-container {
            display: flex;
            justify-content: center;      /* horizontal centering */
            align-items: center;          /* vertical centering for single-line */
            flex-wrap: wrap;              /* wrap to multiple lines if many roles */
            gap: 3px 2px; 
        }

        .RadGrid_Material .rgRow td .role-bubbles-container,
        .RadGrid_Material .rgAltRow td .role-bubbles-container {
            margin: 0;
            padding: 2px 0;
        }

        
        .role-bubble:hover {
            background-color: #bbdefb;
            cursor: default;
        }

        .status-dropdown {
            min-width: 90px !important;
            width: 90px !important;
        }

        .status-dropdown .rddlInput {
            text-overflow: clip !important;
            white-space: nowrap !important;
            overflow: visible !important;
            width: 100% !important;
        }

        .status-dropdown .rddlDropDown {
            min-width: 90px !important;
        }

        .RadDropDownList .rddlInput {
            padding-right: 20px !important;
        }


        /* screen smaller than 992px */
        @media (max-width: 991.98px) {
            .RadCheckBox {
                display: flex !important;
                flex-direction: column !important;
                align-items: center !important;
            }

            .user-checkbox {
                justify-content: center !important;
                text-align: center;
            }
        }

        /* screen larger than 992px */
        @media (min-width: 992px) {
            .RadCheckBox {
                display: inline-flex !important;
                flex-direction: row !important;
                align-items: center !important;
            }

            .RadCheckBox label {
                display: inline !important;
                margin-left: 6px;
            }

            .user-checkbox {
                justify-content: flex-start !important;
                text-align: left;                
            }
        }

        .RadGrid .rgFilterRow td {
            text-align: center !important;
        }

        .username-dependent-disabled {
            opacity: .5;
            pointer-events: none; /* prevent opening */
        }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <p class="h2">User Management</p>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:SqlDataSource ID="sqlUserSubjects" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" DeleteCommand="DELETE FROM [UserSubjects] WHERE [Id] = @Id" InsertCommand="IF NOT EXISTS (SELECT 1 FROM [UserSubjects] WHERE [UserID] = @UserID AND [SubjectID] = @SubjectID) BEGIN INSERT INTO [UserSubjects] ([UserID], [SubjectID]) VALUES (@UserID, @SubjectID) END"  SelectCommand="SELECT US.*, S.subject FROM [UserSubjects] US JOIN tblSubjects S ON US.SubjectID = S.subject_id WHERE (US.[UserID] = @UserID)" UpdateCommand="UPDATE [UserSubjects] SET [UserID] = @UserID, [SubjectID] = @SubjectID WHERE [Id] = @Id">
        <DeleteParameters>
            <asp:Parameter Name="Id" Type="Int32" />
        </DeleteParameters>
        <InsertParameters>
            <asp:ControlParameter Name="UserID" ControlID="hfUserID" PropertyName="Value" Type="Int32" />
            <asp:Parameter Name="SubjectID" Type="Int32" />
        </InsertParameters>
        <SelectParameters>
            <asp:ControlParameter Name="UserID" ControlID="hfUserID" PropertyName="Value" Type="Int32" />
        </SelectParameters>
        <UpdateParameters>
            <asp:ControlParameter Name="UserID" ControlID="hfUserID" PropertyName="Value" Type="Int32" />
            <asp:Parameter Name="SubjectID" Type="Int32" />
            <asp:Parameter Name="Id" Type="Int32" />
        </UpdateParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="sqlUserRoles" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" DeleteCommandType="StoredProcedure" DeleteCommand="spROLES_USER_Delete" InsertCommandType="Text" InsertCommand="IF NOT EXISTS (SELECT * FROM ROLES_USER WHERE UserID = @UserID AND RoleID = @RoleID) BEGIN INSERT INTO ROLES_USER(UserID, RoleID, DefaultRole) VALUES (@UserID, @RoleID, @DefaultRole) END SET @InsertedID = SCOPE_IDENTITY()" SelectCommandType="StoredProcedure" SelectCommand="spROLES_USER_GetByUserID" OnInserted="sqlUserRoles_Inserted">
        <DeleteParameters>
            <asp:Parameter Name="RoleUserId" Type="Int32" />
        </DeleteParameters>
        <InsertParameters>
            <asp:ControlParameter Name="UserID" ControlID="hfUserID" PropertyName="Value" Type="Int32" />
            <asp:Parameter Name="RoleID" Type="Int32" />
            <asp:Parameter Name="DefaultRole" Type="Boolean" DefaultValue="false" />
            <asp:Parameter Name="InsertedID" Type="Int32" Direction="Output"></asp:Parameter>
        </InsertParameters>
        <SelectParameters>
            <asp:ControlParameter Name="UserID" ControlID="hfUserID" PropertyName="Value" Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="sqlUserAvailableRoles" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommandType="StoredProcedure" SelectCommand="spROLES_USER_GetRolesByUserID">
        <SelectParameters>
            <asp:ControlParameter Name="UserID" ControlID="hfUserID" PropertyName="Value" Type="Int32" />
            <asp:SessionParameter Name="ApplicationID" SessionField="ApplicationID" Type="Int32" />
            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="sqlUsers" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" DeleteCommand="DELETE FROM [TBLUSERS] WHERE [UserID] = @UserID" SelectCommand="GetMAPUsers" SelectCommandType="StoredProcedure">
        <DeleteParameters>
            <asp:Parameter Name="UserID" Type="Int32" />
        </DeleteParameters>
        <SelectParameters>
            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" DefaultValue="1" />
            <asp:SessionParameter Name="ApplicationID" SessionField="ApplicationID" Type="Int32" DefaultValue="1" />
            <asp:ControlParameter Name="facultyUsers" ControlID="hvFilterByFacultySubject" PropertyName="Value" Type="Int32" DefaultValue="0" />
            <asp:ControlParameter Name="subjectList" ControlID="hvSelectedSubjects" PropertyName="Value" Type="String" DefaultValue="0" />
            <asp:Parameter Name="ShowDisabled" Type="Boolean" DefaultValue="True" />
            <asp:ControlParameter Name="CollegeRoleFilter" ControlID="hvCollegeRoleFilter" PropertyName="Value" 
                     Type="String" DefaultValue="" ConvertEmptyStringToNull="false" />
            <asp:ControlParameter Name="PrimaryRoleFilter" ControlID="hvPrimaryRoleFilter" PropertyName="Value" 
                                 Type="String" DefaultValue="" ConvertEmptyStringToNull="false" />
            <asp:ControlParameter Name="AdditionalRoleFilter" ControlID="hvAdditionalRoleFilter" PropertyName="Value" 
                                 Type="String" DefaultValue="" ConvertEmptyStringToNull="false" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="sqlRoles" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT 0 as RoleID, '' as RoleName UNION ALL SELECT R.RoleID, RoleName FROM [ROLES] r LEFT OUTER JOIN Stages S ON R.RoleID = S.RoleId WHERE r.ApplicationID  = @ApplicationID and r.[CollegeID] = @CollegeID AND (@HideImplementation = 0 OR (@HideImplementation = 1 AND ISNULL(S.[ORDER],0) <> 4 ))" CancelSelectOnNullParameter="false">
        <SelectParameters>
            <asp:SessionParameter Name="ApplicationID" SessionField="ApplicationID" Type="Int32" />
            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
            <asp:Parameter Name="HideImplementation" Type="Boolean" DefaultValue="false" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="sqlAdditionalRoles" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT R.* FROM [ROLES] r LEFT OUTER JOIN Stages S ON R.RoleID = S.RoleId WHERE r.ApplicationID = @ApplicationID and r.[CollegeID] = @CollegeID AND (@HideImplementation = 0 OR (@HideImplementation = 1 AND ISNULL(S.[ORDER],0) <> 4 )) AND r.IsAdditionalRole = 1 ORDER BY r.RoleName" CancelSelectOnNullParameter="false">
        <SelectParameters>
            <asp:SessionParameter Name="ApplicationID" SessionField="ApplicationID" Type="Int32" />
            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
            <asp:Parameter Name="HideImplementation" Type="Boolean" DefaultValue="false" />
            <asp:ControlParameter Name="UserID" ControlID="hfUserID" PropertyName="Value" Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="sqlSubjects" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="select * from tblSubjects where college_id = @CollegeID order by subject">
        <SelectParameters>
            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="sqlCollegeRoles" runat="server" ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" SelectCommand="SELECT DISTINCT 'CONTACT' as RoleValue, 'Primary Contact' as RoleText UNION ALL SELECT 'AMBASSADOR', 'Primary Ambassador' UNION ALL SELECT 'AMBASSADOR', 'Ambassador' UNION ALL SELECT 'FACULTY', 'Faculty Lead' UNION ALL SELECT 'DEPARTMENT_CHAIR', 'Department Chair' UNION ALL SELECT 'FACULTY_MEMBER', 'Faculty' UNION ALL SELECT 'INITIATOR', 'Initiator' UNION ALL SELECT 'CPL_COUNSELOR', 'Lead CPL Counselor' UNION ALL SELECT 'CPL_COUNSELOR_MEMBER', 'CPL Counselor' UNION ALL SELECT 'CPL_COORDINATOR', 'CPL Coordinator' UNION ALL SELECT 'ARTICULATION', 'Articulation Officer' UNION ALL SELECT 'EVALUATOR', 'Evaluator' UNION ALL SELECT 'SCO', 'School Certifying Official' UNION ALL SELECT 'VETERAN_COUNSELOR', 'Veteran Rep/Counselor' UNION ALL SELECT 'CURRICULUM', 'Curriculum Specialist' UNION ALL SELECT 'REGISTRAR', 'Registrar' UNION ALL SELECT 'SENATE', 'Academic Senate President' UNION ALL SELECT 'VPAA', 'VP, Academic Affairs' UNION ALL SELECT 'VPSS', 'VP, Student Services' UNION ALL SELECT 'COLLEGE_PRESIDENT', 'College President' UNION ALL SELECT 'OTHER', 'Other' ORDER BY RoleText">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="sqlMAPCohortContacts" runat="server" 
        ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" 
        SelectCommand="SELECT * FROM MAPCohort WHERE CollegeID = @CollegeID">
        <SelectParameters>
            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="sqlMAPInitiativeContacts" runat="server" 
    ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" 
    SelectCommand="SELECT UserID, FirstName + ' ' + LastName AS FullName, Title, Email, CreatedDate 
                   FROM TBLUSERS 
                   WHERE MAPInitiative = 1 AND Active = 1 AND CollegeID = @CollegeID 
                   ORDER BY CreatedDate DESC">
    <SelectParameters>
        <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
    </SelectParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="sqlStudentInquiryContacts" runat="server" 
        ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" 
        SelectCommand="SELECT UserID, FirstName + ' ' + LastName AS FullName, Title, Email, CreatedDate 
                       FROM TBLUSERS 
                       WHERE StudentInquiry = 1 AND Active = 1 AND CollegeID = @CollegeID 
                       ORDER BY CreatedDate DESC">
        <SelectParameters>
            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
   <%-- <asp:SqlDataSource ID="sqlMAPWorkflowContacts" runat="server" 
        ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" 
        SelectCommand="SELECT UserID, FirstName + ' ' + LastName AS FullName, Title, Email, CreatedDate, CollegeRoles 
                       FROM TBLUSERS 
                       WHERE Active = 1 AND CollegeID = @CollegeID 
                       AND (CollegeRoles LIKE '%AMBASSADOR%' OR CollegeRoles LIKE '%INITIATOR%' OR CollegeRoles LIKE '%FACULTY%' OR CollegeRoles LIKE '%ARTICULATION%')
                       ORDER BY CreatedDate DESC">
        <SelectParameters>
            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="sqlVeteransResourceContacts" runat="server" 
        ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" 
        SelectCommand="SELECT UserID, FirstName + ' ' + LastName AS FullName, Title, Email, CreatedDate, CollegeRoles 
                       FROM TBLUSERS 
                       WHERE Active = 1 AND CollegeID = @CollegeID 
                       AND (CollegeRoles LIKE '%VPAA%' OR CollegeRoles LIKE '%SCO%' OR CollegeRoles LIKE '%VETERAN_COUNSELOR%' OR CollegeRoles LIKE '%VPSS%')
                       ORDER BY CreatedDate DESC">
        <SelectParameters>
            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="sqlInstitutionContacts" runat="server" 
        ConnectionString="<%$ ConnectionStrings:NORCOConnectionString %>" 
        SelectCommand="SELECT UserID, FirstName + ' ' + LastName AS FullName, Title, Email, CreatedDate, CollegeRoles 
                       FROM TBLUSERS 
                       WHERE Active = 1 AND CollegeID = @CollegeID 
                       AND (CollegeRoles LIKE '%CONTACT%' OR CollegeRoles LIKE '%CPL_COUNSELOR%' OR CollegeRoles LIKE '%CPL_COORDINATOR%' OR CollegeRoles LIKE '%SENATE%' OR CollegeRoles LIKE '%COLLEGE_PRESIDENT%')
                       ORDER BY CreatedDate DESC">
        <SelectParameters>
            <asp:SessionParameter Name="CollegeID" SessionField="CollegeID" Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>--%>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingPanel1">
        <ClientEvents OnRequestStart="onRequestStart" />
        <asp:HiddenField runat="server" ID="hfUserID" />
        <asp:HiddenField runat="server" ID="hvFilterByFacultySubject" />
        <asp:HiddenField runat="server" ID="hvSelectedSubjects" />
        <asp:HiddenField runat="server" ID="hfPlatformToggle" Value="false" />
        <asp:HiddenField runat="server" ID="hvCollegeRoleFilter" />
        <asp:HiddenField runat="server" ID="hvPrimaryRoleFilter" />
        <asp:HiddenField runat="server" ID="hvAdditionalRoleFilter" />
         <!-- User Management Tab Slider -->
        <div class="user-management-tabs">
            <div class="tab-button active">Users</div>
            <%--<div class="tab-button" onclick="switchTab('contactlog')">Contact Log</div>--%>
        </div>

        <!-- Users Tab Content -->
        <div id="users-tab" class="tab-content active">
            <div class="row">
                <div class="col-12 users-main-content">
                    <!-- Users Toolbar -->
                    <div class="users-toolbar">
                        <div class="users-toolbar-left">
                            <telerik:RadCheckBox ID="rcbFilterBySubject" runat="server" Text="Filter Faculty Users by Subject(s)" AutoPostBack="true" OnCheckedChanged="rcbFilterBySubject_CheckedChanged" ToolTip=""></telerik:RadCheckBox>
                            <asp:Panel ID="pnlSubjects" runat="server" Font-Bold="true">
                                <telerik:RadComboBox ID="rcbSubjectsFilter" Text="" Label="Select a subject(s) : " runat="server" DataSourceID="sqlSubjects" DataTextField="subject" DataValueField="subject_id" AutoPostBack="true" CheckBoxes="true" Width="300px" AppendDataBoundItems="true" Filter="Contains" RenderMode="Lightweight" ToolTip="Please select the Subject(s) to list the discipline faculty users" DropDownAutoWidth="Enabled" EnableCheckAllItemsCheckBox="true" OnSelectedIndexChanged="rcbSubjectsFilter_SelectedIndexChanged" Font-Bold="true">
                                </telerik:RadComboBox>
                            </asp:Panel>
                        </div>
    
                        <div class="users-toolbar-right">
                            <div class="users-search-box">
                                <input type="text" placeholder="Search users..." id="searchUsersInput" />
                            </div>
                            <a href="../../Common/documents/role-descriptions.png" target="_blank" class="btn-role-descriptions">
                                <i class="fa fa-info-circle"></i> Role Descriptions
                            </a>
                            <telerik:RadButton ID="btnAddNewUser" CssClass="btn-add-new" runat="server" OnClick="rbNewUser_Click" Text="Add New" Primary="true">
                                <Icon PrimaryIconCssClass="fa fa-plus"></Icon>
                            </telerik:RadButton>
                        </div>
                    </div>
                    <div style="width: 100%; overflow-x: auto; overflow-y: hidden;">
                        <telerik:RadGrid ID="rgUsers" runat="server" AllowFilteringByColumn="True" AllowPaging="True" AllowSorting="True" Culture="es-ES" DataSourceID="sqlUsers" OnItemCommand="rgUsers_ItemCommand" OnPreRender="rgUsers_PreRender" OnItemDataBound="rgUsers_ItemDataBound" Width="100%">
                            <ClientSettings EnablePostBackOnRowClick="false">
                                <Selecting AllowRowSelect="false" />
                                <ClientEvents OnFilterMenuShowing="FilteringMenu" OnDataBound="onGridDataBound" />
                                <Scrolling AllowScroll="true" ScrollHeight="835px" />
                            </ClientSettings>
                            <ExportSettings HideStructureColumns="false" ExportOnlyData="True" OpenInNewWindow="True" IgnorePaging="True" Excel-AutoFitColumnWidth="AutoFitAll" FileName="Users" Excel-WorksheetName="Users" Excel-Format="Xlsx">
                            </ExportSettings>
                            <GroupingSettings CaseSensitive="false" />
                            <MasterTableView AutoGenerateColumns="False" DataKeyNames="UserID" DataSourceID="sqlUsers" 
                                PageSize="10" AllowPaging="true" AllowSorting="true" AllowMultiColumnSorting="true" 
                                EnableHeaderContextMenu="true" HeaderStyle-Font-Bold="true" 
                                CommandItemSettings-ShowExportToExcelButton="true" 
                                CommandItemSettings-ExportToExcelText="Export to Excel" 
                                CommandItemSettings-ShowAddNewRecordButton="false" 
                                CommandItemSettings-ShowRefreshButton="false" 
                                CommandItemDisplay="Top"
                                PagerStyle-EnablePageSizeSelector="true"
                                PagerStyle-PageSizes="10,20,50, 999999"
                                PagerStyle-PageSizeLabelText="Page size: ">
                                <SortExpressions>
                                    <telerik:GridSortExpression FieldName="Updated" SortOrder="Descending" />
                                    <telerik:GridSortExpression FieldName="Status" SortOrder="Ascending" />
                                </SortExpressions>
                                <Columns>
                                    <%--<telerik:GridButtonColumn CommandName="EditUser" Text="Edit" ButtonType="PushButton" UniqueName="EditColumn" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderText="Action">
                                        <ItemStyle CssClass="edit-button-column" />
                                    </telerik:GridButtonColumn>--%>
                                    <telerik:GridTemplateColumn HeaderText="Edit" AllowFiltering="false" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="10px" ReadOnly="true" HeaderStyle-Font-Bold="true" Exportable="false">
                                        <ItemTemplate>
                                            <asp:LinkButton runat="server" CommandName="EditUser" ID="btnEditUser" ToolTip="Edit User" CausesValidation="false">
                                                <i class="fa fa-edit" style="font-size: 1.5em; color: #455A64;"></i>
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <%--<telerik:GridBoundColumn DataField="Status" FilterControlAltText="Filter Status column" HeaderText="Status" SortExpression="Status" UniqueName="Status" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px">
                                    </telerik:GridBoundColumn>--%>
                                    <telerik:GridDateTimeColumn ReadOnly="true" DataField="Updated" DataType="System.DateTime" FilterControlAltText="Filter Updated column" HeaderText="Updated" SortExpression="Updated" UniqueName="Updated" DataFormatString="{0:M/d/yy}" AutoPostBackOnFilter="true" PickerType="DatePicker" FilterControlWidth="120px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="80px" HeaderStyle-Font-Bold="true" CurrentFilterFunction="EqualTo" ShowFilterIcon="false">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </telerik:GridDateTimeColumn>
                                    <telerik:GridBoundColumn DataField="UserName" FilterControlAltText="Filter UserName column" HeaderText="User Name" SortExpression="UserName" UniqueName="UserName" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="50px" HeaderStyle-Width="70px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ShowFilterIcon="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="FullName" FilterControlAltText="Filter Name column" HeaderText="Name" SortExpression="FullName" UniqueName="FullName" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="120px" ShowFilterIcon="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Email" FilterControlAltText="Filter Email column" HeaderText="Email" SortExpression="Email" UniqueName="Email" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" HeaderStyle-Width="150px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ReadOnly="true" FilterControlWidth="120px" ShowFilterIcon="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Title" FilterControlAltText="Filter Title column" HeaderText="Title" SortExpression="Title" UniqueName="Title" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ReadOnly="true" FilterControlWidth="100px" HeaderStyle-Width="120px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ShowFilterIcon="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridTemplateColumn HeaderText="College Roles" UniqueName="CollegeRoles" 
                                        CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" Exportable="true" 
                                        HeaderStyle-Width="120px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"  FilterControlWidth="100px" DataField="CollegeRoles">
                                        <ItemTemplate>
                                            <div class="role-bubbles-container">
                                                <%# FormatCollegeRolesAsBubbles(Eval("CollegeRoles")) %>
                                            </div>
                                        </ItemTemplate>
                                        <FilterTemplate>
                                            <div style="text-align:center">
                                                <telerik:RadComboBox ID="RadComboBoxCollegeRoles" DataSourceID="sqlCollegeRoles" DataTextField="RoleText"
                                                    DataValueField="RoleValue" Height="300px" Width="170px" AppendDataBoundItems="true" 
                                                    CheckBoxes="true" EnableCheckAllItemsCheckBox="true"
                                                    runat="server" OnClientLoad="initializeCollegeRoleMultiSelect"
                                                    OnClientDropDownOpened="onCollegeRoleDropDownOpened">
                                                    <Items>
                                                        <telerik:RadComboBoxItem Text="All" Value="" />
                                                    </Items>
                                                    <FooterTemplate>
                                                        <div class="subjects-multiselect-footer">
                                                            <button type="button" class="btn-subject-filter" onclick="applyCollegeRoleFilter(); return false;">
                                                                Apply Filter
                                                            </button>
                                                        </div>
                                                    </FooterTemplate>
                                                </telerik:RadComboBox>
                                                <telerik:RadScriptBlock ID="RadScriptBlockCollegeRoles" runat="server">
                                                    <script type="text/javascript">
                                                        // Keep existing single-select function for backward compatibility
                                                        function CollegeRoleFilterIndexChanged(sender, args) {
                                                            CollegeRoleFilterIndexChangedMultiSelect(sender, args);
                                                        }
                                                    </script>
                                                </telerik:RadScriptBlock>
                                            </div>
                                        </FilterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridDropDownColumn UniqueName="RoleID" DataField="RoleID" HeaderText="Primary Role"
                                        HeaderStyle-Width="110px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" DataSourceID="sqlRoles" ListTextField="RoleName" ListValueField="RoleID">
                                        <FilterTemplate>
                                            <div style="text-align:center">
                                                <telerik:RadComboBox ID="RadComboBoxRoles" DataSourceID="sqlRoles" DataTextField="RoleName"
                                                    DataValueField="RoleID" Height="200px" Width="150px" AppendDataBoundItems="true" 
                                                    CheckBoxes="true" EnableCheckAllItemsCheckBox="true"
                                                    runat="server" OnClientLoad="initializePrimaryRoleMultiSelect"
                                                    OnClientDropDownOpened="onPrimaryRoleDropDownOpened">
                                                    <Items>
                                                        <telerik:RadComboBoxItem Text="All" Value="" />
                                                    </Items>
                                                    <FooterTemplate>
                                                        <div class="subjects-multiselect-footer">
                                                            <button type="button" class="btn-subject-filter" onclick="applyPrimaryRoleFilter(); return false;">
                                                                Apply Filter
                                                            </button>
                                                        </div>
                                                    </FooterTemplate>
                                                </telerik:RadComboBox>
                                                <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">
                                                    <script type="text/javascript">
                                                        function RoleIndexChanged(sender, args) {
                                                            // Keep existing single-select function for backward compatibility
                                                            PrimaryRoleFilterIndexChangedMultiSelect(sender, args);
                                                        }
                                                    </script>
                                                </telerik:RadScriptBlock>
                                            </div>
                                        </FilterTemplate>
                                    </telerik:GridDropDownColumn>
                                    <telerik:GridTemplateColumn HeaderText="Additional Role(s)" UniqueName="AdditionalRoles" 
                                        CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" Exportable="true" 
                                        HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" FilterControlWidth="150px" DataField="Roles">
                                        <ItemTemplate>
                                            <div class="additional-role-bubbles-container">
                                                <%# FormatAdditionalRolesAsBubbles(Eval("Roles")) %>
                                            </div>
                                        </ItemTemplate>
                                        <FilterTemplate>
                                            <div style="text-align:center">
                                                <telerik:RadComboBox ID="RadComboBoxAdditionalRoles" DataSourceID="sqlAdditionalRoles" DataTextField="RoleName"
                                                    DataValueField="RoleID" Height="200px" Width="180px" AppendDataBoundItems="true" 
                                                    runat="server" OnClientSelectedIndexChanged="AdditionalRoleIndexChanged"
                                                    OnDataBound="RadComboBoxAdditionalRoles_DataBound">
                                                    <Items>
                                                        <telerik:RadComboBoxItem Text="All" Value="" />
                                                    </Items>
                                                </telerik:RadComboBox>
                                                <telerik:RadScriptBlock ID="RadScriptBlockAdditionalRoles" runat="server">
                                                    <script type="text/javascript">
                                                        function AdditionalRoleIndexChanged(sender, args) {
                                                            var tableView = $find('<%# ((GridItem)Container).OwnerTableView.ClientID %>');
                                                            var selectedValue = args.get_item().get_value(); // This is Role ID
                                                            var selectedText = args.get_item().get_text();   // This is Role Name

                                                            console.log('Selected ID:', selectedValue, 'Selected Text:', selectedText);

                                                            if (selectedValue === "") {
                                                                tableView.filter("AdditionalRoles", "", "NoFilter");
                                                            } else {
                                                                // Use the role NAME for filtering, not the ID
                                                                tableView.filter("AdditionalRoles", selectedText, "Contains");
                                                            }
                                                        }
                                                    </script>
                                                </telerik:RadScriptBlock>
                                            </div>
                                        </FilterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Subject(s)" UniqueName="Subjects" 
                                        CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" Exportable="true" 
                                        HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" FilterControlWidth="80px" DataField="Subjects">
                                        <ItemTemplate>
                                            <div class="subject-bubbles-container">
                                                <%# FormatSubjectsAsBubbles(Eval("Subjects")) %>
                                            </div>
                                        </ItemTemplate>
                                        <FilterTemplate>
                                            <div style="text-align:center">
                                                <telerik:RadComboBox ID="RadComboBoxSubjects" DataSourceID="sqlSubjects" DataTextField="subject"
                                                    DataValueField="subject" Height="300px" Width="120px" AppendDataBoundItems="true" 
                                                    runat="server" CheckBoxes="true" EnableCheckAllItemsCheckBox="true"
                                                    OnClientLoad="initializeSubjectMultiSelect"
                                                    OnClientDropDownOpened="onSubjectDropDownOpened">
                                                    <Items>
                                                        <telerik:RadComboBoxItem Text="All" Value="" />
                                                    </Items>
                                                    <FooterTemplate>
                                                        <div class="subjects-multiselect-footer">
                                                            <button type="button" class="btn-subject-filter" onclick="applySubjectFilter(); return false;">
                                                                Filter
                                                            </button>
                                                        </div>
                                                    </FooterTemplate>
                                                </telerik:RadComboBox>
                                                <telerik:RadScriptBlock ID="RadScriptBlockSubjects" runat="server">
                                                    <script type="text/javascript">
                                                        function SubjectFilterIndexChanged(sender, args) {
                                                            // For single selections, use the enhanced function
                                                            SubjectFilterIndexChangedMultiSelect(sender, args);
                                                        }
                                                    </script>
                                                </telerik:RadScriptBlock>
                                            </div>
                                        </FilterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridCheckBoxColumn DataField="StudentInquiry" HeaderText="Student Contact" UniqueName="StudentInquiry" HeaderStyle-Width="70px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" AllowFiltering="false" ShowFilterIcon="false">
                                    </telerik:GridCheckBoxColumn>
                                    <telerik:GridCheckBoxColumn DataField="MAPInitiative" HeaderText="MAP Contact" UniqueName="MAPInitiative" HeaderStyle-Width="60px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" AllowFiltering="false" ShowFilterIcon="false">

                                    </telerik:GridCheckBoxColumn>
                                    <telerik:GridCheckBoxColumn DataField="AllowNotifications" HeaderText="Articulation Notifications" UniqueName="AllowNotifications" HeaderStyle-Width="60px" HeaderStyle-HorizontalAlign="Center" AllowFiltering="false" ShowFilterIcon="false">
                                    </telerik:GridCheckBoxColumn>
                                    <telerik:GridTemplateColumn HeaderText="Status" UniqueName="Status" SortExpression="Status" 
                                        HeaderStyle-Width="120px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" AllowFiltering="true" CurrentFilterFunction="EqualTo" 
                                        AutoPostBackOnFilter="true" FilterControlWidth="120px" HeaderStyle-Font-Bold="true" DataField="Status">
                                        <ItemTemplate>
                                            <telerik:RadDropDownList ID="ddlStatus" runat="server" AutoPostBack="true" 
                                                OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" 
                                                SelectedValue='<%# GetUserActiveStatus(Eval("UserID")) ? "1" : "0" %>'
                                                Width="90px" RenderMode="Lightweight">
                                                <Items>
                                                    <telerik:DropDownListItem Text="Active" Value="1" />
                                                    <telerik:DropDownListItem Text="Inactive" Value="0" />
                                                </Items>
                                            </telerik:RadDropDownList>
                                        </ItemTemplate>
                                        <FilterTemplate>
                                            <div style="text-align:center">
                                                <telerik:RadComboBox ID="RadComboBoxStatus" Width="90px" Height="150px" 
                                                    AppendDataBoundItems="true" 
                                                    SelectedValue='<%# ((GridItem)Container).OwnerTableView.GetColumn("Status").CurrentFilterValue %>'
                                                    runat="server" OnClientSelectedIndexChanged="StatusFilterIndexChanged">
                                                    <Items>
                                                        <telerik:RadComboBoxItem Text="All" Value="" />
                                                        <telerik:RadComboBoxItem Text="Active" Value="Active" />
                                                        <telerik:RadComboBoxItem Text="Inactive" Value="Inactive" />
                                                    </Items>
                                                </telerik:RadComboBox>
                                                <telerik:RadScriptBlock ID="RadScriptBlockStatus" runat="server">
                                                    <script type="text/javascript">
                                                        function StatusFilterIndexChanged(sender, args) {
                                                            var tableView = $find('<%# ((GridItem)Container).OwnerTableView.ClientID %>');
                                                            tableView.filter("Status", args.get_item().get_value(), "EqualTo");
                                                        }
                                                    </script>
                                                </telerik:RadScriptBlock>
                                            </div>
                                        </FilterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="UserID" DataType="System.Int32" FilterControlAltText="Filter UserID column" HeaderText="User ID" ReadOnly="True" SortExpression="UserID" UniqueName="UserID" Display="false" Exportable="false">
                                    </telerik:GridBoundColumn>
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </div>              
                    <br />
                </div>
            </div>
        </div>
        <asp:Panel ID="pnlContactLog" runat="server" Visible="false">
        <!-- Contact Log Tab Content -->
        <div id="contactlog-tab" class="tab-content">
            <!-- Search and Role Descriptions toolbar -->
            <div class="contact-log-toolbar">
                <div class="search-box">
                    <input type="text" placeholder="Search users..." id="searchUsers" />
                </div>
                <a href="../../Common/documents/role-descriptions.png" target="_blank" class="btn-role-descriptions">
                    <i class="fa fa-info-circle"></i> Role Descriptions
                </a>
            </div>

            <!-- MAP Initiative Outreach Contacts and Student Inquiry Recipients -->
            <div class="contact-cards">
                <div class="contact-card">
                    <h4>MAP Initiative Outreach Contacts</h4>
                    <asp:Repeater ID="rptMAPInitiativeContacts" runat="server" DataSourceID="sqlMAPInitiativeContacts">
                        <ItemTemplate>
                            <div class="contact-item">
                                <div class="contact-name"><%# Eval("FullName") %></div>
                                <div class="contact-role"><%# Eval("Title") %></div>
                                <a href="mailto:<%# Eval("Email") %>" class="contact-email"><%# Eval("Email") %></a>
                                <div class="contact-date">Updated: <%# Eval("CreatedDate", "{0:M/d/yy}") %></div>
                            </div>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:PlaceHolder runat="server" Visible='<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>'>
                                <div class="contact-item">
                                    <div class="contact-name" style="color: #858796; font-style: italic;">No MAP Initiative outreach contacts found</div>
                                </div>
                            </asp:PlaceHolder>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>

                <div class="contact-card">
                    <h4>Student Inquiry Recipients</h4>
                    <asp:Repeater ID="rptStudentInquiryContacts" runat="server" DataSourceID="sqlStudentInquiryContacts">
                        <ItemTemplate>
                            <div class="contact-item">
                                <div class="contact-name"><%# Eval("FullName") %></div>
                                <div class="contact-role"><%# Eval("Title") %></div>
                                <a href="mailto:<%# Eval("Email") %>" class="contact-email"><%# Eval("Email") %></a>
                                <div class="contact-date">Updated: <%# Eval("CreatedDate", "{0:M/d/yy}") %></div>
                            </div>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:PlaceHolder runat="server" Visible='<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>'>
                                <div class="contact-item">
                                    <div class="contact-name" style="color: #858796; font-style: italic;">No student inquiry recipients found</div>
                                </div>
                            </asp:PlaceHolder>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
            </div>

            <!-- Institution Contacts by Role -->
            <div class="contact-log-section">
                <h3>Institution Contacts by Role</h3>
                <div class="institution-contact-cards">
                    <!-- MAP Workflow Card -->
                    <div class="institution-contact-card">
                        <h4>
                            MAP Workflow
                            <button type="button" class="btn-edit-contacts" onclick="openContactEditModal(); return false;">
                                <i class="fa fa-edit"></i> Edit
                            </button>
                        </h4>

                        <!-- MAP Ambassador -->
                        <div class="institution-contact-item">
                            <div class="institution-role-title">MAP Ambassador:</div>
                            <asp:Repeater ID="rptMAPAmbassador" runat="server">
                                <ItemTemplate>
                                    <%# FormatContactDisplay(Eval("LEAD_MANAGER"), Eval("LEAD_MANAGER_EMAIL")) %>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:PlaceHolder runat="server" Visible='<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>'>
                                        <span class="institution-not-assigned">Not assigned</span>
                                    </asp:PlaceHolder>
                                </FooterTemplate>
                            </asp:Repeater>
                        </div>

                        <!-- Lead Initiator -->
                        <div class="institution-contact-item">
                            <div class="institution-role-title">Lead Initiator:</div>
                            <asp:Repeater ID="rptLeadInitiator" runat="server">
                                <ItemTemplate>
                                    <%# FormatContactDisplay(Eval("LEAD_INITIATOR"), Eval("LEAD_INITIATOR_EMAIL")) %>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:PlaceHolder runat="server" Visible='<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>'>
                                        <span class="institution-not-assigned">Not assigned</span>
                                    </asp:PlaceHolder>
                                </FooterTemplate>
                            </asp:Repeater>
                        </div>

                        <!-- Faculty Lead -->
                        <div class="institution-contact-item">
                            <div class="institution-role-title">Faculty Lead:</div>
                            <asp:Repeater ID="rptFacultyLead" runat="server">
                                <ItemTemplate>
                                    <%# FormatContactDisplay(Eval("FACULTY_LEAD"), Eval("FACULTY_LEAD_EMAIL")) %>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:PlaceHolder runat="server" Visible='<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>'>
                                        <span class="institution-not-assigned">Not assigned</span>
                                    </asp:PlaceHolder>
                                </FooterTemplate>
                            </asp:Repeater>
                        </div>

                        <!-- Articulation Officer -->
                        <div class="institution-contact-item">
                            <div class="institution-role-title">Articulation Officer:</div>
                            <asp:Repeater ID="rptArticulationOfficer" runat="server">
                                <ItemTemplate>
                                    <%# FormatContactDisplay(Eval("ARTICULATION_OFFICER"), Eval("ARTICULATION_OFFICER_EMAIL")) %>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:PlaceHolder runat="server" Visible='<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>'>
                                        <span class="institution-not-assigned">Not assigned</span>
                                    </asp:PlaceHolder>
                                </FooterTemplate>
                            </asp:Repeater>
                        </div>
                    </div>

                    <!-- Veterans Resource Card -->
                    <div class="institution-contact-card">
                        <h4>
                            Veterans Resource
                            <button type="button" class="btn-edit-contacts" onclick="openContactEditModal(); return false;">
                                <i class="fa fa-edit"></i> Edit
                            </button>
                        </h4>

                        <!-- School Certifying Official -->
                        <div class="institution-contact-item">
                            <div class="institution-role-title">School Certifying Official:</div>
                            <asp:Repeater ID="rptSchoolCertifyingOfficial" runat="server">
                                <ItemTemplate>
                                    <%# FormatContactDisplay(Eval("SCHOOL_CERTIFYING_OFFICIAL"), Eval("VETERAN_SCHOOL_CERTIFYING_OFFICIAL_EMAIL")) %>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:PlaceHolder runat="server" Visible='<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>'>
                                        <span class="institution-not-assigned">Not assigned</span>
                                    </asp:PlaceHolder>
                                </FooterTemplate>
                            </asp:Repeater>
                        </div>

                        <!-- Veteran Rep/Counselor -->
                        <div class="institution-contact-item">
                            <div class="institution-role-title">Veteran Rep/Counselor:</div>
                            <asp:Repeater ID="rptVeteranRepCounselor" runat="server">
                                <ItemTemplate>
                                    <%# FormatContactDisplay(Eval("VRC_OFFICIAL_FROM_MAP_COHOERT_APPLICATION"), Eval("VRC_OFFICIAL_FROM_MAP_COHOERT_APPLICATION_EMAIL")) %>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:PlaceHolder runat="server" Visible='<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>'>
                                        <span class="institution-not-assigned">Not assigned</span>
                                    </asp:PlaceHolder>
                                </FooterTemplate>
                            </asp:Repeater>
                        </div>
                    </div>

                    <!-- Institution Contacts Card -->
                    <div class="institution-contact-card">
                        <h4>
                            Institution Contacts
                            <button type="button" class="btn-edit-contacts" onclick="openContactEditModal(); return false;">
                                <i class="fa fa-edit"></i> Edit
                            </button>
                        </h4>

                        <!-- Primary Contact -->
                        <div class="institution-contact-item">
                            <div class="institution-role-title">Primary Contact:</div>
                            <asp:Repeater ID="rptPrimaryContactMAPCohort" runat="server">
                                <ItemTemplate>
                                    <%# FormatContactDisplay(Eval("PRIMARY_CONTACT"), Eval("PRIMARY_CONTACT_EMAIL")) %>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:PlaceHolder runat="server" Visible='<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>'>
                                        <span class="institution-not-assigned">Not assigned</span>
                                    </asp:PlaceHolder>
                                </FooterTemplate>
                            </asp:Repeater>
                        </div>

                        <!-- CPL Counselor Contact -->
                        <div class="institution-contact-item">
                            <div class="institution-role-title">CPL Counselor Contact:</div>
                            <asp:Repeater ID="rptCPLCounselorContact" runat="server">
                                <ItemTemplate>
                                    <%# FormatContactDisplay(Eval("CPL_COUNCELOR_CONTACT"), Eval("CPL_COUNCELOR_CONTACT_EMAIL")) %>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:PlaceHolder runat="server" Visible='<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>'>
                                        <span class="institution-not-assigned">Not assigned</span>
                                    </asp:PlaceHolder>
                                </FooterTemplate>
                            </asp:Repeater>
                        </div>

                        <!-- CPL Coordinator -->
                        <div class="institution-contact-item">
                            <div class="institution-role-title">CPL Coordinator:</div>
                            <asp:Repeater ID="rptCPLCoordinatorContact" runat="server">
                                <ItemTemplate>
                                    <%# FormatContactDisplay(Eval("CPL_COORDINATOR"), Eval("CPL_COORDINATOR_EMAIL")) %>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:PlaceHolder runat="server" Visible='<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>'>
                                        <span class="institution-not-assigned">Not assigned</span>
                                    </asp:PlaceHolder>
                                </FooterTemplate>
                            </asp:Repeater>
                        </div>

                        <!-- Academic Senate President -->
                        <div class="institution-contact-item">
                            <div class="institution-role-title">Academic Senate President:</div>
                            <asp:Repeater ID="rptAcademicSenatePresident" runat="server">
                                <ItemTemplate>
                                    <%# FormatContactDisplay(Eval("ACADEMIC_SENATE_PRESIDENT"), Eval("ACADEMIC_SENATE_PRESIDENT_EMAIL")) %>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:PlaceHolder runat="server" Visible='<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>'>
                                        <span class="institution-not-assigned">Not assigned</span>
                                    </asp:PlaceHolder>
                                </FooterTemplate>
                            </asp:Repeater>
                        </div>

                        <!-- College President -->
                        <div class="institution-contact-item">
                            <div class="institution-role-title">College President:</div>
                            <asp:Repeater ID="rptCollegePresident" runat="server">
                                <ItemTemplate>
                                    <%# FormatContactDisplay(Eval("CEO"), Eval("CEO_EMAIL")) %>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:PlaceHolder runat="server" Visible='<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>'>
                                        <span class="institution-not-assigned">Not assigned</span>
                                    </asp:PlaceHolder>
                                </FooterTemplate>
                            </asp:Repeater>
                        </div>

                        <!-- Curriculum Specialist -->
                        <div class="institution-contact-item">
                            <div class="institution-role-title">Curriculum Specialist:</div>
                            <asp:Repeater ID="rptCurriculumSpecialist" runat="server">
                                <ItemTemplate>
                                    <%# FormatContactDisplay(Eval("IT_CONTACT"), Eval("IT_CONTACT_EMAIL")) %>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:PlaceHolder runat="server" Visible='<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>'>
                                        <span class="institution-not-assigned">Not assigned</span>
                                    </asp:PlaceHolder>
                                </FooterTemplate>
                            </asp:Repeater>
                        </div>

                        <!-- VPAA -->
                        <div class="institution-contact-item">
                            <div class="institution-role-title">VPAA:</div>
                            <asp:Repeater ID="rptVPAAContact" runat="server">
                                <ItemTemplate>
                                    <%# FormatContactDisplay(Eval("VPAA"), Eval("VPAA_EMAIL")) %>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:PlaceHolder runat="server" Visible='<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>'>
                                        <span class="institution-not-assigned">Not assigned</span>
                                    </asp:PlaceHolder>
                                </FooterTemplate>
                            </asp:Repeater>
                        </div>

                        <!-- VPSS -->
                        <div class="institution-contact-item">
                            <div class="institution-role-title">VPSS:</div>
                            <asp:Repeater ID="rptVPSSContact" runat="server">
                                <ItemTemplate>
                                    <%# FormatContactDisplay(Eval("VPSS"), Eval("VPSS_EMAIL")) %>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:PlaceHolder runat="server" Visible='<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>'>
                                        <span class="institution-not-assigned">Not assigned</span>
                                    </asp:PlaceHolder>
                                </FooterTemplate>
                            </asp:Repeater>
                        </div>
                    </div>
                </div>
            </div>
        </div> <!-- End Contact Log Tab -->
            <!-- Contact Edit Modal -->
        <div id="contactEditModal" class="contact-edit-modal-overlay">
            <div class="contact-edit-modal-content">
                <div class="contact-edit-modal-header">
                    <h4 id="contactModalTitle">Edit Institution Contacts</h4>
                    <button type="button" class="contact-edit-modal-close" onclick="closeContactEditModal()">&times;</button>
                </div>
                <div class="contact-edit-modal-body">
                    <asp:Panel ID="pnlContactEdit" runat="server" DefaultButton="btnSaveContacts">
                        <!-- MAP Workflow Contacts -->
                        <h5 style="color: #203864; margin-bottom: 15px;">MAP Workflow</h5>
        
                        <div class="contact-form-group">
                            <label>MAP Ambassador</label>
                            <telerik:RadTextBox ID="rtbEditLeadManager" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>MAP Ambassador Email</label>
                            <telerik:RadTextBox ID="rtbEditLeadManagerEmail" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>Lead Initiator</label>
                            <telerik:RadTextBox ID="rtbEditLeadInitiator" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>Lead Initiator Email</label>
                            <telerik:RadTextBox ID="rtbEditLeadInitiatorEmail" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>Faculty Lead</label>
                            <telerik:RadTextBox ID="rtbEditFacultyLead" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>Faculty Lead Email</label>
                            <telerik:RadTextBox ID="rtbEditFacultyLeadEmail" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>Articulation Officer</label>
                            <telerik:RadTextBox ID="rtbEditArticulationOfficer" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>Articulation Officer Email</label>
                            <telerik:RadTextBox ID="rtbEditArticulationOfficerEmail" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>

                        <!-- Veterans Resource Contacts -->
                        <h5 style="color: #203864; margin-bottom: 15px; margin-top: 25px;">Veterans Resource</h5>
        
                        <div class="contact-form-group">
                            <label>School Certifying Official</label>
                            <telerik:RadTextBox ID="rtbEditSchoolCertifyingOfficial" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>School Certifying Official Email</label>
                            <telerik:RadTextBox ID="rtbEditSchoolCertifyingOfficialEmail" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>Veteran Rep/Counselor</label>
                            <telerik:RadTextBox ID="rtbEditVeteranRepCounselor" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>Veteran Rep/Counselor Email</label>
                            <telerik:RadTextBox ID="rtbEditVeteranRepCounselorEmail" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>

                        <!-- Institution Contacts -->
                        <h5 style="color: #203864; margin-bottom: 15px; margin-top: 25px;">Institution Contacts</h5>
        
                        <div class="contact-form-group">
                            <label>Primary Contact</label>
                            <telerik:RadTextBox ID="rtbEditPrimaryContact" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>Primary Contact Email</label>
                            <telerik:RadTextBox ID="rtbEditPrimaryContactEmail" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>CPL Counselor Contact</label>
                            <telerik:RadTextBox ID="rtbEditCPLCounselorContact" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>CPL Counselor Contact Email</label>
                            <telerik:RadTextBox ID="rtbEditCPLCounselorContactEmail" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>CPL Coordinator</label>
                            <telerik:RadTextBox ID="rtbEditCPLCoordinator" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>CPL Coordinator Email</label>
                            <telerik:RadTextBox ID="rtbEditCPLCoordinatorEmail" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>Academic Senate President</label>
                            <telerik:RadTextBox ID="rtbEditAcademicSenatePresident" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>Academic Senate President Email</label>
                            <telerik:RadTextBox ID="rtbEditAcademicSenatePrezEmail" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>College President</label>
                            <telerik:RadTextBox ID="rtbEditCollegePresident" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>College President Email</label>
                            <telerik:RadTextBox ID="rtbEditCollegePrezEmail" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>Curriculum Specialist</label>
                            <telerik:RadTextBox ID="rtbEditCurriculumSpecialist" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>Curriculum Specialist Email</label>
                            <telerik:RadTextBox ID="rtbEditCurriculumSpecialistEmail" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>VPAA</label>
                            <telerik:RadTextBox ID="rtbEditVPAA" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>VPAA Email</label>
                            <telerik:RadTextBox ID="rtbEditVPAAEmail" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>VPSS</label>
                            <telerik:RadTextBox ID="rtbEditVPSS" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>
        
                        <div class="contact-form-group">
                            <label>VPSS Email</label>
                            <telerik:RadTextBox ID="rtbEditVPSSEmail" runat="server" Width="100%"></telerik:RadTextBox>
                        </div>

                        <div class="contact-form-buttons">
                            <button type="button" class="btn-contact-cancel" onclick="closeContactEditModal()">Cancel</button>
                            <telerik:RadButton ID="btnSaveContacts" CssClass="btn-contact-save" runat="server" 
                                OnClick="btnSaveContacts_Click" Text="Save Changes" ValidationGroup="ContactData" Primary="true">
                            </telerik:RadButton>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </div>
        </asp:Panel>
        <!-- User Form Modal -->
        <div id="userModal" class="user-modal-overlay">
            <div class="user-modal-content">
                <div class="user-modal-header">
                    <h4 id="modalTitle">User Information</h4>
                    <button type="button" class="user-modal-close" onclick="closeUserModal()">&times;</button>
                </div>
                <div class="user-modal-body">
                    <!-- User Message Display -->
                    <div style="margin-bottom: 10px;">
                        <asp:Label ID="lblUserMessage" runat="server" />
                    </div>
                    <div id="newUserExplanation" runat="server" class="alert alert-info" style="margin-bottom: 15px; display: none;">
                        <i class="fa fa-info-circle" style="margin-right: 8px;"></i>
                        The user's table lists all users for your college that either access MAP or have a role in the CPL process. Users without a username will not have access to MAP.
                    </div>
                    <telerik:RadTabStrip RenderMode="Lightweight" ID="RadTabStrip1" runat="server" EnableDragToReorder="true" MultiPageID="RadMultiPage1" SelectedIndex="0">
                        <Tabs>
                            <telerik:RadTab ID="rtUserInfoTab" Text="User Information"></telerik:RadTab>
                        </Tabs>
                    </telerik:RadTabStrip>
                    <telerik:RadMultiPage ID="RadMultiPage1" runat="server" CssClass="RadMultiPage" SelectedIndex="0">
                        <telerik:RadPageView ID="RadPageView1" runat="server" Style="overflow: hidden">
                            <asp:Panel ID="pnlUser" runat="server" DefaultButton="rbUpdate">
                                <div class="form-group" style="margin-top: 10px;">
                                    <!-- Basic Contact Information (Always Visible) -->
                                    <div class="row">
                                        <div class="col-sm-4">
                                            <label style="font-weight: bold;">First Name *</label>
                                        </div>
                                        <div class="col-sm-8">
                                            <telerik:RadTextBox ID="rtFirstName" runat="server" Width="100%"></telerik:RadTextBox>
                                            <asp:RequiredFieldValidator ID="rfvFirstName" runat="server" ControlToValidate="rtFirstName" ErrorMessage="* Required Field" ValidationGroup="UserData" CssClass="text-danger" Display="Dynamic" />
                                        </div>
                                    </div>

                                    <div class="row" style="margin-top: 10px;">
                                        <div class="col-sm-4">
                                            <label style="font-weight: bold;">Last Name *</label>
                                        </div>
                                        <div class="col-sm-8">
                                            <telerik:RadTextBox ID="rtLastName" runat="server" Width="100%"></telerik:RadTextBox>
                                            <asp:RequiredFieldValidator ID="rfvLastName" runat="server" ControlToValidate="rtLastName" ErrorMessage="* Required Field" ValidationGroup="UserData" CssClass="text-danger" Display="Dynamic" />
                                        </div>
                                    </div>

                                    <div class="row" style="margin-top: 10px;">
                                        <div class="col-sm-4">
                                            <label style="font-weight: bold;">Email *</label>
                                        </div>
                                        <div class="col-sm-8">
                                            <telerik:RadTextBox ID="rtbEmail" InputType="Email" runat="server" Width="100%"></telerik:RadTextBox>
                                            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="rtbEmail" ErrorMessage="* Required Field" ValidationGroup="UserData" CssClass="text-danger" Display="Dynamic" />
                                        </div>
                                    </div>

                                    <div class="row" style="margin-top: 10px;">
                                        <div class="col-sm-4">
                                            <label style="font-weight: bold;">Title</label>
                                        </div>
                                        <div class="col-sm-8">
                                            <telerik:RadTextBox ID="rtTitle" runat="server" Width="100%"></telerik:RadTextBox>
                                        </div>
                                    </div>

                                    <div class="row" style="margin-top: 10px;">
                                        <div class="col-sm-4">
                                            <label style="font-weight: bold;">College Roles *</label>
                                        </div>
                                        <div class="col-sm-8">
                                            <telerik:RadComboBox ID="rcbCollegeRoles" runat="server" Width="100%" Culture="es-ES" EmptyMessage="Select college roles" CheckBoxes="true" EnableCheckAllItemsCheckBox="true" Filter="Contains">
                                                <Items>
                                                    <telerik:RadComboBoxItem Text="Primary Contact" Value="CONTACT" />
                                                    <telerik:RadComboBoxItem Text="Primary Ambassador" Value="AMBASSADOR" />
                                                    <telerik:RadComboBoxItem Text="Ambassador" Value="AMBASSADOR" />
                                                    <telerik:RadComboBoxItem Text="Faculty Lead" Value="FACULTY" />
                                                    <telerik:RadComboBoxItem Text="Department Chair" Value="DEPARTMENT_CHAIR" />
                                                    <telerik:RadComboBoxItem Text="Faculty" Value="FACULTY_MEMBER" />
                                                    <telerik:RadComboBoxItem Text="Initiator" Value="INITIATOR" />
                                                    <telerik:RadComboBoxItem Text="Lead CPL Counselor" Value="CPL_COUNSELOR" />
                                                    <telerik:RadComboBoxItem Text="CPL Counselor" Value="CPL_COUNSELOR_MEMBER" />
                                                    <telerik:RadComboBoxItem Text="CPL Coordinator" Value="CPL_COORDINATOR" />
                                                    <telerik:RadComboBoxItem Text="Articulation Officer" Value="ARTICULATION" />
                                                    <telerik:RadComboBoxItem Text="Evaluator" Value="EVALUATOR" />
                                                    <telerik:RadComboBoxItem Text="School Certifying Official" Value="SCO" />
                                                    <telerik:RadComboBoxItem Text="Veteran Rep/Counselor" Value="VETERAN_COUNSELOR" />
                                                    <telerik:RadComboBoxItem Text="Curriculum Specialist" Value="CURRICULUM" />
                                                    <telerik:RadComboBoxItem Text="Registrar" Value="REGISTRAR" />
                                                    <telerik:RadComboBoxItem Text="Academic Senate President" Value="SENATE" />
                                                    <telerik:RadComboBoxItem Text="VP, Academic Affairs" Value="VPAA" />
                                                    <telerik:RadComboBoxItem Text="VP, Student Services" Value="VPSS" />
                                                    <telerik:RadComboBoxItem Text="College President" Value="COLLEGE_PRESIDENT" />
                                                    <telerik:RadComboBoxItem Text="Other" Value="OTHER" />
                                                </Items>
                                            </telerik:RadComboBox>
                                            <asp:CustomValidator ID="cvCollegeRoles" runat="server" 
                                                ErrorMessage="* At least one College Role must be selected" 
                                                ValidationGroup="UserData" 
                                                CssClass="text-danger" 
                                                Display="Dynamic"
                                                ClientValidationFunction="validateCollegeRoles"
                                                OnServerValidate="cvCollegeRoles_ServerValidate" />
                                        </div>
                                    </div>

                                    <div class="row" style="margin-top: 15px;">
                                        <div class="col-sm-12">
                                            <telerik:RadCheckBox ID="rchkStudentInquiry" runat="server" Text="Student Contact (for public upload and CPL landing page)" AutoPostBack="false" CausesValidation="false" />
                                        </div>
                                    </div>

                                    <div class="row" style="margin-top: 10px;">
                                        <div class="col-sm-12">
                                            <telerik:RadCheckBox ID="rchkMAPInitiative" runat="server" Text="MAP Contact" AutoPostBack="false" CausesValidation="false" />
                                        </div>
                                    </div>

                                    <!-- Platform Toggle Switch -->
                                    <div class="platform-toggle-container">
                                        <label class="platform-toggle-label">Will this contact be utilizing the platform?</label>
                                        <div style="display: flex; align-items: center;">
                                            <span class="platform-toggle-text">No</span>
                                            <div class="platform-toggle-switch" id="platformToggle" onclick="togglePlatformAccess()">
                                                <div class="platform-toggle-slider"></div>
                                            </div>
                                            <span class="platform-toggle-text">Yes</span>
                                        </div>
                                    </div>

                                    <!-- Platform-Dependent Fields (Initially Hidden) -->
                                    <div class="platform-dependent-fields" id="platformFields">
                                        <div class="row" style="margin-top: 10px;">
                                            <div class="col-sm-4">
                                                <label style="font-weight: bold;">Username</label>
                                            </div>
                                            <div class="col-sm-8">
                                                <telerik:RadTextBox ID="rtUserName" runat="server" Width="100%"></telerik:RadTextBox>
                                            </div>
                                        </div>

                                        <div class="row" id="passwordRow" style="margin-top: 10px; display: none;">
                                            <div class="col-sm-4">
                                                <label style="font-weight: bold;">Password</label>
                                            </div>
                                            <div class="col-sm-8">
                                                <telerik:RadTextBox ID="rtPassword" runat="server" Width="100%" MaxLength="15" ReadOnly="true"></telerik:RadTextBox>
                                                <div id="autoPasswordDisplay" style="margin-top: 5px; font-size: 12px; color: #666; display: none;">
                                                    <i class="fa fa-key"></i> <span id="autoPasswordText">Auto-generated password will appear here</span>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row" style="margin-top: 10px;">
                                            <div class="col-sm-4">
                
                                            </div>
                                            <div class="col-sm-8">
                                                <telerik:RadButton ID="btnResendCredentials" CssClass="btn btn-info btn-sm" runat="server" 
                                                    OnClick="rbResend_Click" Text="Resend Credentials" 
                                                    AutoPostBack="true" CausesValidation="false"
                                                    ToolTip="Send login credentials to user's email address">
                                                    <Icon PrimaryIconCssClass="fa fa-envelope"></Icon>
                                                </telerik:RadButton>
                                            </div>
                                        </div>

                                        <div class="row" style="margin-top: 10px;">
                                            <div class="col-sm-4">
                                                <label style="font-weight: bold;">Primary Role</label>
                                            </div>
                                            <div class="col-sm-8">
                                                <telerik:RadComboBox ID="rcbRoles" runat="server" Width="100%" Culture="es-ES" 
                                                    EmptyMessage="Select primary role" DataSourceID="sqlRoles" 
                                                    DataTextField="RoleName" DataValueField="RoleID" 
                                                    OnClientSelectedIndexChanged="onPrimaryRoleChanged">
                                                </telerik:RadComboBox>
                                                <asp:RequiredFieldValidator ID="rfvPrimaryRole" runat="server"
                                                    ControlToValidate="rcbRoles"
                                                    ErrorMessage="If username is filled in, a primary role must be selected"
                                                    ValidationGroup="UserData"
                                                    CssClass="text-danger"
                                                    Display="Dynamic"
                                                    InitialValue=""
                                                    ClientValidationFunction="validatePrimaryRole" />
                                            </div>
                                        </div>

                                        <div class="row" style="margin-top: 10px;">
                                            <div class="col-sm-4">
                                                <label style="font-weight: bold;">Additional Roles</label>
                                            </div>
                                            <div class="col-sm-8">
                                                <telerik:RadComboBox ID="rcbAdditionalRoles" runat="server" Width="100%" Culture="es-ES" EmptyMessage="Select additional roles" DataSourceID="sqlAdditionalRoles" DataTextField="RoleName" DataValueField="RoleID" CheckBoxes="true" EnableCheckAllItemsCheckBox="true" Filter="Contains" OnClientItemChecked="onAdditionalRolesChanged"></telerik:RadComboBox>
                                            </div>
                                        </div>

                                        <div class="row" style="margin-top: 10px;">
                                            <div class="col-sm-4">
                                                <label style="font-weight: bold;">Subjects</label>
                                            </div>
                                            <div class="col-sm-8">
                                                <telerik:RadComboBox ID="rcbUserSubjects" runat="server" Width="100%" Culture="es-ES" EmptyMessage="Select subjects" DataSourceID="sqlSubjects" DataTextField="subject" DataValueField="subject_id" CheckBoxes="true" EnableCheckAllItemsCheckBox="true" Filter="Contains"></telerik:RadComboBox>
                                            </div>
                                        </div>

                                        <div class="row" style="margin-top: 10px;">
                                            <div class="col-sm-12">
                                                <telerik:RadCheckBox ID="rchkAutomaticNotification" AutoPostBack="false" runat="server" CausesValidation="false" Text="Allow Articulation Notifications" />
                                            </div>
                                        </div>

                                        <div class="row" style="margin-top: 10px;">
                                            <div class="col-sm-12">
                                                <telerik:RadCheckBox ID="rchkActive" AutoPostBack="false" runat="server" CausesValidation="false" Text="Active user" />
                                            </div>
                                        </div>
                                    </div>

                                    <!-- Hidden fields for backward compatibility -->
                                    <div style="display: none;">
                                        <telerik:RadCheckBox ID="rchkWelcome" AutoPostBack="false" runat="server" CausesValidation="false" Text="Show Self-Guided Training" />
                                        <telerik:RadCheckBox ID="rchkSuperUser" Visible="false" AutoPostBack="false" runat="server" CausesValidation="false" Text="Super User" />
                                        <telerik:RadCheckBox ID="rchkDistrictAdministrator" Visible="false" AutoPostBack="false" runat="server" CausesValidation="false" Text="District Administrator" />
                                        <telerik:RadCheckBox ID="rchkEnable2FAForTesting" AutoPostBack="true" runat="server" CausesValidation="false" Text="Enable 2FA for Testing" />
                                    </div>

                                    <div class="row" style="margin-top: 20px;">
                                        <div class="col-sm-6" style="text-align: center">
                                            <telerik:RadButton ID="rbCancel" CssClass="btn btn-secondary" runat="server" Text="Cancel" OnClientClicking="closeUserModal"></telerik:RadButton>
                                        </div>
                                        <div class="col-sm-6" style="text-align: center">
                                            <telerik:RadButton ID="rbSave" CssClass="btn btn-primary" runat="server" OnClick="rbSave_Click" Text="Save" ValidationGroup="UserData" Primary="true"></telerik:RadButton>
                                            <telerik:RadButton ID="rbUpdate" CssClass="btn btn-primary" runat="server" OnClick="rbUpdate_Click" Text="Save" ValidationGroup="UserData"></telerik:RadButton>
                                        </div>
                                    </div>
                                </div>

                                <!-- Legacy panels for backward compatibility -->
                                <asp:Panel ID="Panel1" runat="server" Visible="false" style="display: none;">
                                    <telerik:RadGrid ID="RadGrid1" runat="server" AllowAutomaticDeletes="True" AllowAutomaticInserts="True" AllowSorting="True" AutoGenerateColumns="False" DataSourceID="sqlUserRoles" GroupPanelPosition="Top" MasterTableView-EditFormSettings-EditColumn-HeaderStyle-Width="50px" MasterTableView-NoMasterRecordsText="No additional roles" OnItemInserted="rgUserRoles_ItemInserted" OnItemDeleted="rgUserRoles_ItemDeleted" Visible="false">
                                    </telerik:RadGrid>
                                </asp:Panel>
                                <asp:Panel ID="Panel2" runat="server" Visible="false" style="display: none;">
                                    <telerik:RadGrid ID="RadGrid2" runat="server" AllowAutomaticDeletes="True" AllowAutomaticInserts="True" AllowAutomaticUpdates="True" AllowSorting="True" AutoGenerateColumns="False" AutoGenerateEditColumn="True" DataSourceID="sqlUserSubjects" GroupPanelPosition="Top" MasterTableView-EditFormSettings-EditColumn-HeaderStyle-Width="50px" MasterTableView-NoMasterRecordsText="No subjects" OnItemInserted="rgUserSubjects_ItemInserted" OnItemDeleted="rgUserSubjects_ItemDeleted" OnPreRender="rgUserSubjects_PreRender" Visible="false">
                                    </telerik:RadGrid>
                                </asp:Panel>
                                
                                <!-- Hidden legacy buttons -->
                                <div style="display: none;">
                                    <telerik:RadButton ID="rbResetPassword" CssClass="btn btn-default" Font-Size="10px" Visible="false" runat="server" OnClick="rbResetPassword_Click" Text="Reset Password"></telerik:RadButton>
                                </div>
                            </asp:Panel>

                            <asp:Panel ID="pnlUserRoles" runat="server" Visible="false" style="display: none;">
                                <h3 style="text-align: center">Additional Roles assigned to this user :</h3>
                                <telerik:RadGrid ID="rgUserRoles" runat="server" AllowAutomaticDeletes="True" AllowAutomaticInserts="True" AllowSorting="True" AutoGenerateColumns="False" DataSourceID="sqlUserRoles" GroupPanelPosition="Top" MasterTableView-EditFormSettings-EditColumn-HeaderStyle-Width="50px" MasterTableView-NoMasterRecordsText="No additional roles" OnItemInserted="rgUserRoles_ItemInserted" OnItemDeleted="rgUserRoles_ItemDeleted">
                                    <MasterTableView CommandItemDisplay="Top" DataKeyNames="RoleUserID" DataSourceID="sqlUserRoles" CommandItemSettings-ShowRefreshButton="false" CommandItemSettings-CancelChangesText="Cancel" CommandItemSettings-SaveChangesText="Save" CommandItemSettings-AddNewRecordText="Add">
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="RoleUserID" UniqueName="RoleUserID" DataType="System.Int32" ReadOnly="true" Display="false">
                                            </telerik:GridBoundColumn>
                                    <telerik:GridDropDownColumn DataField="RoleID" DataSourceID="sqlAdditionalRoles" FilterControlAltText="Filter RoleID column" HeaderText="Role" UniqueName="RoleID" ListTextField="RoleName" ListValueField="RoleID" HeaderStyle-Font-Bold="true">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridCheckBoxColumn UniqueName="DefaultRole" DataField="DefaultRole" HeaderText="Default Role" Display="false" DefaultInsertValue="false" ReadOnly="true">
                                            </telerik:GridCheckBoxColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" Text="Delete" ConfirmDialogType="RadWindow" ConfirmText="Are you sure want to delete this User Role ?" HeaderStyle-Width="50px" UniqueName="DeleteColumn"></telerik:GridButtonColumn>
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                                <br />
                            </asp:Panel>
                            <asp:Panel ID="pnlUserSubjects" runat="server" Visible="false" style="display: none;">
                                <h3 style="text-align: center">Assigned subjects for faculty users</h3>
                                <telerik:RadGrid ID="rgUserSubjects" runat="server" AllowAutomaticDeletes="True" AllowAutomaticInserts="True" AllowAutomaticUpdates="True" AllowSorting="True" AutoGenerateColumns="False" AutoGenerateEditColumn="True" DataSourceID="sqlUserSubjects" GroupPanelPosition="Top" MasterTableView-EditFormSettings-EditColumn-HeaderStyle-Width="50px" MasterTableView-NoMasterRecordsText="No subjects" OnItemInserted="rgUserSubjects_ItemInserted" OnItemDeleted="rgUserSubjects_ItemDeleted" OnPreRender="rgUserSubjects_PreRender">
                                    <MasterTableView CommandItemDisplay="Top" DataKeyNames="id" DataSourceID="sqlUserSubjects" EditMode="Batch" CommandItemSettings-ShowRefreshButton="false" CommandItemSettings-CancelChangesText="Cancel" CommandItemSettings-SaveChangesText="Save" CommandItemSettings-AddNewRecordText="Add">
                                        <BatchEditingSettings EditType="Row" />
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="ID" FilterControlAltText="Filter id column" HeaderText="id" SortExpression="id" UniqueName="id" DataType="System.Int32" ReadOnly="True" Display="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="UserID" FilterControlAltText="Filter UserID column" HeaderText="UserID" SortExpression="UserID" UniqueName="UserID" DataType="System.Int32" ReadOnly="True" Display="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridTemplateColumn HeaderText="Subject" UniqueName="SubjectID" DataField="SubjectID">
                                                <ItemTemplate>
                                                    <%# Eval("subject") %>
                                                </ItemTemplate>
                                                <EditItemTemplate>
                                                    <telerik:RadDropDownList RenderMode="Lightweight" ID="SubjectIDDropDown" runat="server" DataTextField="subject" DataValueField="subject_id">
                                                    </telerik:RadDropDownList>
                                                </EditItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" Text="Delete" ConfirmDialogType="RadWindow" ConfirmText="Are you sure want to delete this Subject ?" HeaderStyle-Width="50px" UniqueName="DeleteColumn"></telerik:GridButtonColumn>
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </asp:Panel>

                        </telerik:RadPageView>
                    </telerik:RadMultiPage>
                </div>
            </div>
        </div>
        
    </telerik:RadAjaxPanel>
    
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>

</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphScripts" runat="server">
    <script>
        var passwordChangedIndicator = false;
    
        function checkBoxClick(sender, args) {
            var grid = $find("<%= rgUserRoles.ClientID %>");
            var masterTableView = grid.get_masterTableView();
            var batchEditingManager = grid.get_batchEditingManager();
            var parentCell = $telerik.$(sender).closest("td")[0];

            var initialValue = sender.checked;
            sender.checked = !sender.checked;

            batchEditingManager.changeCellValue(parentCell, initialValue);
        }
        //$(document).ready(function () {
        //    $(".alert").fadeOut(3000);
        //});

        function rtPassword_onkeyup() {
            var isSuperUser = '<%= Session["SuperUser"] %>';
            var passwordValue = document.getElementById('<%=rtPassword.ClientID %>').value;
            if (passwordValue.trim() == "") {
                passwordChangedIndicator = true;
            }
            if (passwordChangedIndicator == false && isSuperUser == "False") {
                document.getElementById('<%=rtPassword.ClientID %>').value = "".padStart(passwordValue.length, '*');
             }
        }

        function Reset_passwordChangedIndicator() {
            passwordChangedIndicator = false;
        }
        function NewUser_passwordChangedIndicator() {
            passwordChangedIndicator = true;
        }

        function conditionalPostback(sender, args) {
            // Allow export to bypass AJAX
            if (args.get_eventTarget().indexOf("btnExportToExcel") !== -1) {
                args.set_enableAjax(false);
            }
        }


        // Search functionality for contact log
        function filterContacts() {
            var searchTerm = document.getElementById('searchUsers').value.toLowerCase();
            var contactItems = document.querySelectorAll('.contact-item');

            contactItems.forEach(function (item) {
                var nameElement = item.querySelector('.contact-name');
                var emailElement = item.querySelector('.contact-email');

                if (nameElement && emailElement) {
                    var name = nameElement.textContent.toLowerCase();
                    var email = emailElement.textContent.toLowerCase();

                    if (name.includes(searchTerm) || email.includes(searchTerm)) {
                        item.style.display = 'block';
                    } else {
                        item.style.display = 'none';
                    }
                }
            });
        }

        function onRequestStart(sender, args) {
            // Check if it's an export request
            if (args.get_eventTarget().indexOf("RadButton1") >= 0 || 
                args.get_eventTarget().indexOf("btnExportToExcel") >= 0 ||
                args.get_eventTarget().indexOf("ExportToExcel") >= 0) {
                args.set_enableAjax(false);
                document.forms[0].target = "_blank";
            }
        }

        function openUserModal(title) {
            document.getElementById('modalTitle').textContent = title || 'User Information';
            document.getElementById('userModal').style.display = 'block';
            document.body.style.overflow = 'hidden';

            var errorLabel = document.getElementById('<%= lblUserMessage.ClientID %>');
            if (errorLabel) {
                errorLabel.innerHTML = '';
                errorLabel.className = '';
            }

            setTimeout(function () {
                initializePlatformToggle();
                initializeSubjectsDropdown();
                // Re-run after Telerik finishes async rendering
                setTimeout(function () {
                    initializeSubjectsDropdown();
                    // Ensure username gating logic executes after controls are ready
                    updatePasswordFieldVisibility();
                    initUsernameRoleAccess();
                }, 200);
            }, 100);
        }

        function closeUserModal() {
            document.getElementById('userModal').style.display = 'none';
            document.body.style.overflow = 'auto'; 

            setTimeout(function () {
                var grid = $find('<%= rgUsers.ClientID %>');
                if (grid) {
                    console.log('Forcing grid refresh after modal close...');
                    grid.get_masterTableView().rebind();
                }
            }, 300);
            return false; 
        }

        function togglePlatformAccess() {
            var toggle = document.getElementById('platformToggle');
            var fields = document.getElementById('platformFields');
            var hiddenField = document.getElementById('<%= hfPlatformToggle.ClientID %>');
    
            toggle.classList.toggle('active');
    
            if (toggle.classList.contains('active')) {
                fields.classList.add('show');
                hiddenField.value = 'true';
                console.log('Platform access enabled');
            } else {
                fields.classList.remove('show');
                hiddenField.value = 'false';
                console.log('Platform access disabled');
                // Clear platform-dependent fields when disabled
                clearPlatformFields();
            }
        }

        function clearPlatformFields() {
            var usernameTextBox = $find('<%= rtUserName.ClientID %>');
            var primaryRoleCombo = $find('<%= rcbRoles.ClientID %>');
            var additionalRolesCombo = $find('<%= rcbAdditionalRoles.ClientID %>');
            var subjectsCombo = $find('<%= rcbUserSubjects.ClientID %>');
            var articulationCheckbox = $find('<%= rchkAutomaticNotification.ClientID %>');
            var activeCheckbox = $find('<%= rchkActive.ClientID %>');
    
            if (usernameTextBox) usernameTextBox.set_value('');
            if (primaryRoleCombo) primaryRoleCombo.clearSelection();
            if (additionalRolesCombo) additionalRolesCombo.clearSelection();
            if (subjectsCombo) subjectsCombo.clearSelection();
            if (articulationCheckbox) articulationCheckbox.set_checked(false);
            if (activeCheckbox) activeCheckbox.set_checked(false);
        }

        function initializePlatformToggle() {
            var hiddenField = document.getElementById('<%= hfPlatformToggle.ClientID %>');
            var toggle = document.getElementById('platformToggle');
            var fields = document.getElementById('platformFields');
            var usernameTextBox = $find('<%= rtUserName.ClientID %>');

            if (usernameTextBox && usernameTextBox.get_value() && usernameTextBox.get_value().trim() !== '') {
                toggle.classList.add('active');
                fields.classList.add('show');
                hiddenField.value = 'true';
                console.log('Platform access enabled (existing user with username)');
            } else {
                // For new users or users without username: check hidden field value
                var shouldEnable = hiddenField.value === 'true';
                if (shouldEnable) {
                    toggle.classList.add('active');
                    fields.classList.add('show');
                } else {
                    toggle.classList.remove('active');
                    fields.classList.remove('show');
                }
            }
        }

        function customizePageSizeDropdown() {
            // Find all select elements in the grid pager
            var pagerSelects = document.querySelectorAll('#<%= rgUsers.ClientID %> .rgPager select');

            pagerSelects.forEach(function (select) {
                // Look through all options and replace "999999" text with "All"
                for (var i = 0; i < select.options.length; i++) {
                    if (select.options[i].value === '999999') {
                        select.options[i].text = 'All';
                        break;
                    }
                }
            });
        }

        var collegeRoleFilterCombo = null;
        var collegeRoleTableView = null;

        function initializeCollegeRoleMultiSelect(sender, args) {
            collegeRoleFilterCombo = sender;
            if (sender && sender.get_element) {
                var element = sender.get_element();
                if (element) {
                    element.setAttribute('data-college-role-filter', 'true');
                }
            }
        }

        function onCollegeRoleDropDownOpened(sender, args) {
            collegeRoleFilterCombo = sender;
            var element = sender.get_element();
            var gridElement = element.closest('.RadGrid');
            if (gridElement) {
                var grid = $find(gridElement.id);
                if (grid) {
                    collegeRoleTableView = grid.get_masterTableView();
                }
            }
        }

        function applyCollegeRoleFilter() {
            if (!collegeRoleFilterCombo || !collegeRoleTableView) {
                console.log('College role filter components not found');
                return;
            }

            try {
                var checkedItems = collegeRoleFilterCombo.get_checkedItems();
                var selectedRoles = [];

                for (var i = 0; i < checkedItems.length; i++) {
                    var item = checkedItems[i];
                    if (item.get_value() !== "") {
                        selectedRoles.push(item.get_value()); // Use value (stored format)
                    }
                }

                // Update hidden field
                var hiddenField = document.getElementById('<%= hvCollegeRoleFilter.ClientID %>');
                if (hiddenField) {
                    hiddenField.value = selectedRoles.join(',');
                }

                // Refresh the grid
                var grid = $find('<%= rgUsers.ClientID %>');
                if (grid) {
                    grid.get_masterTableView().rebind();
                }

                collegeRoleFilterCombo.hideDropDown();
                console.log('Applied college role filter:', selectedRoles);

            } catch (error) {
                console.error('Error applying college role filter:', error);
            }
        }

        function CollegeRoleFilterIndexChangedMultiSelect(sender, args) {
            // Maintain compatibility with single-select behavior if needed
            var selectedValue = args.get_item().get_value();
            var hiddenField = document.getElementById('<%= hvCollegeRoleFilter.ClientID %>');
            if (hiddenField) {
                hiddenField.value = selectedValue;
            }
            var grid = $find('<%= rgUsers.ClientID %>');
            if (grid) {
                grid.get_masterTableView().rebind();
            }
        }

        // Primary Role Multi-Select Filter Functions
        var primaryRoleFilterCombo = null;
        var primaryRoleTableView = null;

        function initializePrimaryRoleMultiSelect(sender, args) {
            primaryRoleFilterCombo = sender;
        }

        function onPrimaryRoleDropDownOpened(sender, args) {
            primaryRoleFilterCombo = sender;
            var element = sender.get_element();
            var gridElement = element.closest('.RadGrid');
            if (gridElement) {
                var grid = $find(gridElement.id);
                if (grid) {
                    primaryRoleTableView = grid.get_masterTableView();
                }
            }
        }

        function applyPrimaryRoleFilter() {
            if (!primaryRoleFilterCombo) {
                console.log('Primary role filter components not found');
                return;
            }

            try {
                var checkedItems = primaryRoleFilterCombo.get_checkedItems();
                var selectedRoles = [];

                for (var i = 0; i < checkedItems.length; i++) {
                    var item = checkedItems[i];
                    if (item.get_value() !== "" && item.get_value() !== "0") {
                        selectedRoles.push(item.get_value()); // Use RoleID values
                    }
                }

                // Update hidden field
                var hiddenField = document.getElementById('<%= hvPrimaryRoleFilter.ClientID %>');
                if (hiddenField) {
                    hiddenField.value = selectedRoles.join(',');
                }

                // Refresh the grid
                var grid = $find('<%= rgUsers.ClientID %>');
                if (grid) {
                    grid.get_masterTableView().rebind();
                }

                primaryRoleFilterCombo.hideDropDown();
                console.log('Applied primary role filter:', selectedRoles);

            } catch (error) {
                console.error('Error applying primary role filter:', error);
            }
        }

        function PrimaryRoleFilterIndexChangedMultiSelect(sender, args) {
            var selectedValue = args.get_item().get_value();
            var hiddenField = document.getElementById('<%= hvPrimaryRoleFilter.ClientID %>');
            if (hiddenField) {
                hiddenField.value = selectedValue;
            }
            var grid = $find('<%= rgUsers.ClientID %>');
            if (grid) {
                grid.get_masterTableView().rebind();
            }
        }

        // Additional Role Multi-Select Filter Functions
        var additionalRoleFilterCombo = null;
        var additionalRoleTableView = null;

        function initializeAdditionalRoleMultiSelect(sender, args) {
            additionalRoleFilterCombo = sender;
        }

        function onAdditionalRoleDropDownOpened(sender, args) {
            additionalRoleFilterCombo = sender;
            var element = sender.get_element();
            var gridElement = element.closest('.RadGrid');
            if (gridElement) {
                var grid = $find(gridElement.id);
                if (grid) {
                    additionalRoleTableView = grid.get_masterTableView();
                }
            }
        }

        function applyAdditionalRoleFilter() {
            if (!additionalRoleFilterCombo) {
                console.log('Additional role filter components not found');
                return;
            }

            try {
                var checkedItems = additionalRoleFilterCombo.get_checkedItems();
                var selectedRoles = [];

                for (var i = 0; i < checkedItems.length; i++) {
                    var item = checkedItems[i];
                    if (item.get_value() !== "") {
                        selectedRoles.push(item.get_text()); // Use role names for additional roles
                    }
                }

                // Update hidden field
                var hiddenField = document.getElementById('<%= hvAdditionalRoleFilter.ClientID %>');
                if (hiddenField) {
                    hiddenField.value = selectedRoles.join(',');
                }

                // Refresh the grid
                var grid = $find('<%= rgUsers.ClientID %>');
                if (grid) {
                    grid.get_masterTableView().rebind();
                }

                additionalRoleFilterCombo.hideDropDown();
                console.log('Applied additional role filter:', selectedRoles);

            } catch (error) {
                console.error('Error applying additional role filter:', error);
            }
        }

        function AdditionalRoleFilterIndexChangedMultiSelect(sender, args) {
            var selectedText = args.get_item().get_text();
            var hiddenField = document.getElementById('<%= hvAdditionalRoleFilter.ClientID %>');
            if (hiddenField) {
                hiddenField.value = selectedText;
            }
            var grid = $find('<%= rgUsers.ClientID %>');
            if (grid) {
                grid.get_masterTableView().rebind();
            }
        }

        function validatePrimaryRole(sender, args) {
            var usernameTextBox = $find('<%= rtUserName.ClientID %>');
            var primaryRoleCombo = $find('<%= rcbRoles.ClientID %>');

            if (!usernameTextBox || !primaryRoleCombo) {
                args.IsValid = true;
                return;
            }

            var usernameValue = usernameTextBox.get_value();
            var hasUsername = usernameValue && usernameValue.trim().length > 0;

            if (!hasUsername) {
                // No username provided, primary role not required
                args.IsValid = true;
                return;
            }

            // Username is provided, check if primary role is selected
            var selectedValue = primaryRoleCombo.get_selectedItem() ?
                primaryRoleCombo.get_selectedItem().get_value() : '';

            args.IsValid = selectedValue && selectedValue !== '' && selectedValue !== '0';

            if (!args.IsValid) {
                // Prevent form submission but let server-side validation handle the message
                console.log('Client-side validation failed - primary role required');
            }
        }

        function validateCollegeRoles(sender, args) {
            var collegeRolesCombo = $find('<%= rcbCollegeRoles.ClientID %>');

            if (!collegeRolesCombo) {
                args.IsValid = false;
                return;
            }

            var checkedItems = collegeRolesCombo.get_checkedItems();
            args.IsValid = checkedItems && checkedItems.length > 0;

            if (!args.IsValid) {
                console.log('Client-side validation failed - no college roles selected');
            }
        }

        var subjectFilterCombo = null;
        var subjectTableView = null;

        function initializeSubjectMultiSelect(sender, args) {
            subjectFilterCombo = sender;
            // Store a more reliable reference
            if (sender && sender.get_element) {
                var element = sender.get_element();
                if (element) {
                    element.setAttribute('data-subject-filter', 'true');
                }
            }

            if (!subjectTableView) {
                // Find the table view dynamically
                var gridElement = sender.get_element().closest('.RadGrid');
                if (gridElement) {
                    var grid = $find(gridElement.id);
                    if (grid) {
                        subjectTableView = grid.get_masterTableView();
                    }
                }
            }
        }

        function onSubjectDropDownOpened(sender, args) {
            // Always update the reference when dropdown opens
            subjectFilterCombo = sender;

            // Find the table view if not already found or if it's stale
            var element = sender.get_element();
            var gridElement = element.closest('.RadGrid');
            if (gridElement) {
                var grid = $find(gridElement.id);
                if (grid) {
                    subjectTableView = grid.get_masterTableView();
                }
            }
        }

        // Add a function to handle grid rebind events
        function onGridDataBound(sender, args) {
            // Reset references when grid is rebound to prevent stale references
            if (sender && sender.get_element && sender.get_element().querySelector('[data-subject-filter="true"]')) {
                subjectFilterCombo = null;
                subjectTableView = null;

                // Re-establish references after a small delay
                setTimeout(function () {
                    var filterCombos = sender.get_element().querySelectorAll('[id*="RadComboBoxSubjects"]');
                    for (var i = 0; i < filterCombos.length; i++) {
                        var comboId = filterCombos[i].id;
                        var combo = $find(comboId);
                        if (combo) {
                            subjectFilterCombo = combo;
                            subjectTableView = sender.get_masterTableView();
                            break;
                        }
                    }
                }, 100);
            }
        }

        function applySubjectFilter() {
            // FIXED: Always re-establish references to handle DOM recreation
            var currentSubjectFilterCombo = null;
            var currentSubjectTableView = null;

            // Find the filter combo that triggered this action
            var filterCombos = document.querySelectorAll('[id*="RadComboBoxSubjects"]');
            for (var i = 0; i < filterCombos.length; i++) {
                var comboElement = filterCombos[i];
                if (comboElement && comboElement.style.display !== 'none') {
                    var comboId = comboElement.id;
                    currentSubjectFilterCombo = $find(comboId);
                    if (currentSubjectFilterCombo) {
                        // Find the associated table view
                        var gridElement = comboElement.closest('.RadGrid');
                        if (gridElement) {
                            var grid = $find(gridElement.id);
                            if (grid) {
                                currentSubjectTableView = grid.get_masterTableView();
                                break;
                            }
                        }
                    }
                }
            }

            // Fallback to stored references if available
            if (!currentSubjectFilterCombo && subjectFilterCombo) {
                currentSubjectFilterCombo = subjectFilterCombo;
            }
            if (!currentSubjectTableView && subjectTableView) {
                currentSubjectTableView = subjectTableView;
            }

            if (!currentSubjectFilterCombo || !currentSubjectTableView) {
                console.log('Filter components not found - attempting page refresh approach');
                // If we still can't find components, trigger a grid rebind
                var grids = document.querySelectorAll('.RadGrid');
                for (var g = 0; g < grids.length; g++) {
                    var grid = $find(grids[g].id);
                    if (grid && grid.get_masterTableView) {
                        grid.get_masterTableView().rebind();
                        break;
                    }
                }
                return;
            }

            try {
                var checkedItems = currentSubjectFilterCombo.get_checkedItems();
                var selectedSubjects = [];

                // Collect all checked items except "All"
                for (var i = 0; i < checkedItems.length; i++) {
                    var item = checkedItems[i];
                    if (item.get_value() !== "") {
                        selectedSubjects.push(item.get_text());
                    }
                }

                if (selectedSubjects.length === 0) {
                    // No subjects selected, show all
                    currentSubjectTableView.filter("Subjects", "", "NoFilter");
                } else {
                    // Use only the first selected subject for filtering
                    currentSubjectTableView.filter("Subjects", selectedSubjects[0], "Contains");

                    // Provide user feedback about multiple selection
                    if (selectedSubjects.length > 1) {
                        console.log('Multiple subjects selected. Showing results for: ' + selectedSubjects[0]);
                        console.log('Note: Client-side filtering shows only the first subject.');
                    }
                }

                // Close the dropdown after filtering
                currentSubjectFilterCombo.hideDropDown();

                // Update stored references for next use
                subjectFilterCombo = currentSubjectFilterCombo;
                subjectTableView = currentSubjectTableView;

                console.log('Applied filter for subjects:', selectedSubjects);

            } catch (error) {
                console.error('Error applying subject filter:', error);

                // Reset references on error
                subjectFilterCombo = null;
                subjectTableView = null;
            }
        }

        // Enhanced version of the original SubjectFilterIndexChanged for backward compatibility
        function SubjectFilterIndexChangedMultiSelect(sender, args) {
            // This maintains compatibility with any existing single-select behavior
            var tableView = subjectTableView || $find(sender.get_element().closest('.RadGrid').id).get_masterTableView();
            var selectedValue = args.get_item().get_value();
            var selectedText = args.get_item().get_text();

            if (selectedValue === "") {
                tableView.filter("Subjects", "", "NoFilter");
            } else {
                tableView.filter("Subjects", selectedText, "Contains");
            }
        }

        function ensureResendCredentialsVisible() {
            var resendButton = document.getElementById('<%= btnResendCredentials.ClientID %>');
            var userIdField = document.getElementById('<%= hfUserID.ClientID %>');

            if (resendButton && userIdField) {
                var userIdValue = userIdField.value;
                var shouldBeVisible = userIdValue && userIdValue !== '' && userIdValue !== '0';

                if (shouldBeVisible) {
                    resendButton.style.display = 'inline-flex';
                    resendButton.style.visibility = 'visible';

                    var buttonRow = resendButton.closest('.row');
                    if (buttonRow) {
                        buttonRow.style.display = 'block';
                        buttonRow.style.visibility = 'visible';
                    }

                    console.log('Resend Credentials button made visible for existing user');
                } else {
                    resendButton.style.display = 'none';
                }
            }
        }

        function forceSubjectsDropdownUpdate() {
            setTimeout(function () {
                initializeSubjectsDropdown();
            }, 500);
        }

        function openContactEditModal() {
            document.getElementById('contactEditModal').style.display = 'block';
            document.body.style.overflow = 'hidden';
            return false;
        }

        function closeContactEditModal() {
            document.getElementById('contactEditModal').style.display = 'none';
            document.body.style.overflow = 'auto';
            return false;
        }

        function switchTab(tabName) {
            var tabContents = document.querySelectorAll('.tab-content');
            tabContents.forEach(function (content) {
                content.classList.remove('active');
            });

            var tabButtons = document.querySelectorAll('.tab-button');
            tabButtons.forEach(function (button) {
                button.classList.remove('active');
            });

            var selectedTab = document.getElementById(tabName + '-tab');
            if (selectedTab) {
                selectedTab.classList.add('active');
            }

            event.target.classList.add('active');
    
            // Store the active tab
            sessionStorage.setItem('activeTab', tabName);
        }

        function switchToContactLogTab() {
            // Hide users tab content and show contact log
            document.getElementById('users-tab').classList.remove('active');
            document.getElementById('contactlog-tab').classList.add('active');
    
            // Update tab buttons
            var tabButtons = document.querySelectorAll('.tab-button');
            tabButtons.forEach(function (button) {
                button.classList.remove('active');
            });
    
            // Find and activate the Contact Log tab button
            var contactLogButton = document.querySelector('.tab-button[onclick*="contactlog"]');
            if (contactLogButton) {
                contactLogButton.classList.add('active');
            }
        }

        function onPrimaryRoleChanged(sender, args) {
            var selectedItem = args.get_item();
            var selectedText = selectedItem ? selectedItem.get_text() : '';
            var selectedValue = selectedItem ? selectedItem.get_value() : '';
            var subjectsCombo = $find('<%= rcbUserSubjects.ClientID %>');
            var additionalRolesCombo = $find('<%= rcbAdditionalRoles.ClientID %>');

            var hasPrimaryRole = selectedValue && selectedValue !== '' && selectedValue !== '0';
            if (additionalRolesCombo) {
                applyComboEnabledState(additionalRolesCombo, hasPrimaryRole);
                if (!hasPrimaryRole) {
                    clearIfDisabled(additionalRolesCombo);
                }
            }

            if (subjectsCombo) {
                var hasFacultyRole = selectedText === 'Faculty';

                if (!hasFacultyRole && additionalRolesCombo) {
                    var additionalItems = additionalRolesCombo.get_checkedItems();
                    for (var i = 0; i < additionalItems.length; i++) {
                        if (additionalItems[i].get_text() === 'Faculty') {
                            hasFacultyRole = true;
                            break;
                        }
                    }
                }

                if (hasFacultyRole) {
                    subjectsCombo.set_enabled(true);
                    subjectsCombo.get_element().style.opacity = '1';
                    subjectsCombo.get_element().classList.remove('username-dependent-disabled'); // NEW
                } else {
                    subjectsCombo.set_enabled(false);
                    subjectsCombo.get_element().style.opacity = '0.5';
                    subjectsCombo.clearSelection();
                    subjectsCombo.get_element().classList.add('username-dependent-disabled'); // NEW
                }
            }
        }

        function onAdditionalRolesChanged() {
            var primaryRoleCombo = $find('<%= rcbRoles.ClientID %>');
            if (primaryRoleCombo) {
                var fakeArgs = {
                    get_item: function () {
                        return primaryRoleCombo.get_selectedItem();
                    }
                };
                onPrimaryRoleChanged(primaryRoleCombo, fakeArgs);
            }
        }

        function initializeSubjectsDropdown() {
            var primaryRoleCombo = $find('<%= rcbRoles.ClientID %>');
            var subjectsCombo = $find('<%= rcbUserSubjects.ClientID %>');
            var additionalRolesCombo = $find('<%= rcbAdditionalRoles.ClientID %>');

            if (primaryRoleCombo && subjectsCombo) {
                var selectedText = primaryRoleCombo.get_text();
                var hasFacultyRole = selectedText === 'Faculty';

                if (!hasFacultyRole && additionalRolesCombo) {
                    var additionalItems = additionalRolesCombo.get_checkedItems();
                    for (var i = 0; i < additionalItems.length; i++) {
                        if (additionalItems[i].get_text() === 'Faculty') {
                            hasFacultyRole = true;
                            break;
                        }
                    }
                }

                if (hasFacultyRole) {
                    subjectsCombo.set_enabled(true);
                    subjectsCombo.get_element().style.opacity = '1';
                    subjectsCombo.get_element().classList.remove('username-dependent-disabled'); // NEW
                    console.log('Subjects dropdown enabled - Faculty role detected');
                } else {
                    subjectsCombo.set_enabled(false);
                    subjectsCombo.get_element().style.opacity = '0.5';
                    subjectsCombo.clearSelection();
                    subjectsCombo.get_element().classList.add('username-dependent-disabled'); // NEW
                    console.log('Subjects dropdown disabled - No Faculty role detected');
                }
            }
        }

        
        document.addEventListener('click', function (event) {
            var modal = document.getElementById('userModal');
            if (event.target === modal) {
                closeUserModal();
            }
        });

        
        document.addEventListener('keydown', function (event) {
            if (event.key === 'Escape') {
                closeUserModal();
            }
        });

        var usernameRoleAccessInitialized = false;
        var usernameHandlerAttached = false;

        function getUsernameRawValue() {
            var rad = $find('<%= rtUserName.ClientID %>');
            if (rad && typeof rad.get_value === 'function') {
                return rad.get_value() || '';
            }
            // Fallbacks (should rarely execute)
            var wrapper = document.getElementById('<%= rtUserName.ClientID %>');
            if (wrapper) {
                if (wrapper.tagName === 'INPUT') return wrapper.value;
                var inner = wrapper.querySelector('input[type="text"]');
                if (inner) return inner.value;
            }
            return '';
        }

        function togglePrimaryRoleValidator(hasUsername) {
            var validator = document.getElementById('<%= rfvPrimaryRole.ClientID %>');
            if (validator && typeof ValidatorEnable === 'function') {
                ValidatorEnable(validator, hasUsername); // Only require primary role when username exists
            }
        }

        function applyComboEnabledState(comboObj, enabled) {
            if (!comboObj) return;
            comboObj.set_enabled(enabled);
            var el = comboObj.get_element();
            if (el) {
                if (enabled) {
                    el.classList.remove('username-dependent-disabled');
                    el.style.opacity = '1';
                } else {
                    el.classList.add('username-dependent-disabled');
                    el.style.opacity = '0.5';
                }
            }
        }

        function clearIfDisabled(comboObj) {
            if (!comboObj) return;
            comboObj.clearSelection();
            // For multi-select (CheckBoxes) ensure items unchecked
            if (comboObj.get_items) {
                var items = comboObj.get_items();
                for (var i = 0; i < items.get_count(); i++) {
                    var it = items.getItem(i);
                    if (it.set_checked) it.set_checked(false);
                }
            }
        }

        function updatePasswordFieldVisibility() {
            var hasUsername = getUsernameRawValue().trim().length > 0;
            var passwordRow = document.getElementById('passwordRow');

            if (passwordRow) {
                if (hasUsername) {
                    passwordRow.classList.remove('password-field-hidden');
                    passwordRow.classList.add('password-field-visible');
                    passwordRow.style.display = 'block';

                    var passwordTextBox = $find('<%= rtPassword.ClientID %>');
                    if (passwordTextBox) {
                        var currentValue = passwordTextBox.get_value();
                        if (!currentValue || currentValue.trim() === '') {
                            console.log('Password field shown but empty - may need server-side generation');
                        }
                    }
                } else {
                    passwordRow.classList.remove('password-field-visible');
                    passwordRow.classList.add('password-field-hidden');
                    passwordRow.style.display = 'none';
                }
            }

            setTimeout(function () {
                ensureResendCredentialsVisible();
            }, 50);
        }

        function updateRoleDropdownAccess() {
            var hasUsername = getUsernameRawValue().trim().length > 0;

            var primaryRoleCombo = $find('<%= rcbRoles.ClientID %>');
            var additionalRolesCombo = $find('<%= rcbAdditionalRoles.ClientID %>');
            var subjectsCombo = $find('<%= rcbUserSubjects.ClientID %>');
            // FIXED: Don't control college roles here - they should always be accessible
            // var collegeRolesCombo     = $find('<%= rcbCollegeRoles.ClientID %>');

            // Primary role depends on username
            applyComboEnabledState(primaryRoleCombo, hasUsername);
    
            // Additional roles depend on primary role selection
            if (!hasUsername) {
                applyComboEnabledState(additionalRolesCombo, false);
                clearIfDisabled(additionalRolesCombo);
            } else {
                // Check if primary role is selected to determine additional roles access
                var hasPrimaryRole = false;
                if (primaryRoleCombo && primaryRoleCombo.get_selectedItem()) {
                    var selectedValue = primaryRoleCombo.get_selectedItem().get_value();
                    hasPrimaryRole = selectedValue && selectedValue !== '' && selectedValue !== '0';
                }
                applyComboEnabledState(additionalRolesCombo, hasPrimaryRole);
            }
    
            // Clear fields when username is removed, but don't affect college roles
            if (!hasUsername) {
                clearIfDisabled(primaryRoleCombo);
                clearIfDisabled(additionalRolesCombo);
                clearIfDisabled(subjectsCombo);
                applyComboEnabledState(subjectsCombo, false);
            } else {
                initializeSubjectsDropdown();
            }

            // Validator depends on username
            togglePrimaryRoleValidator(hasUsername);
    
            // Password field depends on username
            updatePasswordFieldVisibility();

            // FIXED: College roles should ALWAYS remain accessible and unaffected
            var collegeRolesCombo = $find('<%= rcbCollegeRoles.ClientID %>');
            if (collegeRolesCombo) {
                collegeRolesCombo.set_enabled(true);
                var collegeRolesElement = collegeRolesCombo.get_element();
                if (collegeRolesElement) {
                    collegeRolesElement.classList.remove('username-dependent-disabled');
                    collegeRolesElement.style.opacity = '1';
                }
            }

            // Email should always be accessible
            var emailRow = document.querySelector('#<%= rtbEmail.ClientID %>').closest('.row');
            if (emailRow) {
                emailRow.style.display = 'block';
                emailRow.style.visibility = 'visible';
                var emailTextBox = $find('<%= rtbEmail.ClientID %>');
                if (emailTextBox) {
                    emailTextBox.set_enabled(true);
                }
            }

            // FIXED: Ensure Resend Credentials button is handled independently
            setTimeout(function () {
                ensureResendCredentialsVisible();
            }, 100);
        }

        function attachUsernameHandler() {
            if (usernameHandlerAttached) return;

            var rad = $find('<%= rtUserName.ClientID %>');
            if (!rad) return;

            var inputEl = rad.get_inputElement ? rad.get_inputElement() : null;
            if (inputEl) {
                ['input', 'keyup', 'change', 'paste', 'blur'].forEach(function (evt) {
                    inputEl.addEventListener(evt, updateRoleDropdownAccess);
                });
            }

            // Telerik client-side event (safe-guard)
            try {
                if (rad.add_valueChanged) {
                    rad.add_valueChanged(updateRoleDropdownAccess);
                }
            } catch (e) {
                // ignore if not supported
            }

            // Final safety polling (handles programmatic value set with no events)
            var lastVal = getUsernameRawValue();
            setInterval(function () {
                var current = getUsernameRawValue();
                if (current !== lastVal) {
                    lastVal = current;
                    updateRoleDropdownAccess();
                }
            }, 700);

            usernameHandlerAttached = true;
        }


        function initUsernameRoleAccess() {
            attachUsernameHandler();
            // Run after short delay to ensure RadComboBox objects exist
            setTimeout(function () {
                // FIXED: Always ensure college roles are enabled first
                var collegeRolesCombo = $find('<%= rcbCollegeRoles.ClientID %>');
                if (collegeRolesCombo) {
                    collegeRolesCombo.set_enabled(true);
                    var collegeRolesElement = collegeRolesCombo.get_element();
                    if (collegeRolesElement) {
                        collegeRolesElement.classList.remove('username-dependent-disabled');
                        collegeRolesElement.style.opacity = '1';
                    }
                }

                // Then run the role dropdown access logic
                updateRoleDropdownAccess();
                updatePasswordFieldVisibility();

                var additionalRolesCombo = $find('<%= rcbAdditionalRoles.ClientID %>');
                var primaryRoleCombo = $find('<%= rcbRoles.ClientID %>');

                if (additionalRolesCombo && primaryRoleCombo) {
                    var hasPrimaryRole = false;
                    if (primaryRoleCombo.get_selectedItem()) {
                        var selectedValue = primaryRoleCombo.get_selectedItem().get_value();
                        hasPrimaryRole = selectedValue && selectedValue !== '' && selectedValue !== '0';
                    }

                    if (!hasPrimaryRole) {
                        applyComboEnabledState(additionalRolesCombo, false);
                        clearIfDisabled(additionalRolesCombo);
                    }
                }

                // FIXED: Always ensure resend credentials button is properly handled
                ensureResendCredentialsVisible();
            }, 50);
        }

        if (window.Sys && Sys.Application) {
            Sys.Application.add_load(function() {
                initUsernameRoleAccess();
            });
        } else {
            document.addEventListener('DOMContentLoaded', function() {
                initUsernameRoleAccess();
            });
        }

        $(document).ready(function () {
            $(".alert").fadeOut(3000);
            $('#searchUsers').on('input', filterContacts);
    
            // Restore active tab after postback
            var activeTab = sessionStorage.getItem('activeTab');
            if (activeTab && activeTab === 'contactlog') {
                console.log('Restoring contact log tab...');
                switchToContactLogTab();
            }

            setInterval(function () {
                var pagerSelects = document.querySelectorAll('#<%= rgUsers.ClientID %> .rgPager select option[value="999999"]');
                pagerSelects.forEach(function (option) {
                    if (option.text !== 'All') {
                        option.text = 'All';
                        option.innerHTML = 'All';
                    }
                });
            }, 1000); // Check every second
        });
    </script>
</asp:Content>
