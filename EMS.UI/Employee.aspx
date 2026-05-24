<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Employee.aspx.cs" Inherits="EMS.UI.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="head1" runat="server">
    <title>Employee Management</title>
    <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
</head>
<body>
    
    <h3>Add Employee</h3>
    <hr />

    <h2>Search Employee By ID</h2>

    <input type="number" id="txtSearchEmployeeId" />

    <button type="button" id="btnGetEmployee">
        Get Employee
    </button>

    <hr />
    <table>
        <tr>
            <td>First Name</td>
            <td>
                <input type="text" id="txtFirstName" />
            </td>
        </tr>
        <tr>
            <td>Last Name</td>
            <td>
                <input type="text" id="txtLastName" />
            </td>
        </tr>
        <tr>
            <td>Email</td>
            <td>
                <input type="email" id="txtEmail" />
            </td>
        </tr>

        <tr>
            <td>Phone Number</td>
            <td>
                <input type="text" id="txtPhoneNumber" />
            </td>
        </tr>

        <tr>
            <td>Salary</td>
            <td>
                <input type="number" id="txtSalary" />
            </td>
        </tr>
        <tr>
            <td>Gender</td>
            <td>
                <select id="ddlGender">
                    <option value=""></option>
                    <option value="Male">Male</option>
                    <option value="Female">Female</option>
                </select>
            </td>
        </tr>
        <tr>
            <td>Date Of Birth</td>
            <td>
                <input type="date" id="txtDOB" />
            </td>
        </tr>

        <tr>
            <td>Department Id</td>
            <td>
                <input type="number" id="txtDepartmentId" />
            </td>
        </tr>

        <tr>
            <td>Role Id</td>
            <td>
                <input type="number" id="txtRoleId" />
            </td>
        </tr>
        <tr>
            <td></td>
            <td>
                <button type="button" id="btnSave">Save Employee</button>
            </td>
        </tr>

    </table>
    <script src="Scripts/js/JavaScript.js"></script>
</body>
</html>
