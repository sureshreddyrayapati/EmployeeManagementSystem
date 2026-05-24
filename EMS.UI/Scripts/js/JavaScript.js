$(document).ready(function ()
{
    alert("JS Loaded");

    function formatWcfDateForInput(value) {
        if (!value) {
            return "";
        }

        var match = /\/Date\((\d+)\)\//.exec(value);
        if (!match) {
            return "";
        }

        return new Date(parseInt(match[1], 10)).toISOString().slice(0, 10);
    }
    $("#btnSave").click(function () {
        var dob = $("#txtDOB").val();
        var formattedDob = dob ? "/Date(" + new Date(dob).getTime() + ")/" : null;

        var employee = {
            FirstName: $("#txtFirstName").val(),
            LastName: $("#txtLastName").val(),
            Email: $("#txtEmail").val(),
            PhoneNumber: $("#txtPhoneNumber").val(),
            Salary: parseFloat($("#txtSalary").val()),
            Gender: $("#ddlGender").val(),
            DateOfBirth: formattedDob,
            DepartmentId: parseInt($("#txtDepartmentId").val(), 10),
            RoleId: parseInt($("#txtRoleId").val(), 10)
        };
        $.ajax({
            url: 'http://localhost:56056/Service1.svc/AddEmployee',
            type: 'POST',
            data: JSON.stringify(employee),
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (res) {
                if (res === true || res.AddEmployeeResult === true) {

                    alert("Employee Added Successfully");
                }
                else {

                    alert("Failed to add employee");
                }
            },
            error: function (res, status, error) {

                console.log(res.responseText);

                console.log(status);

                console.log(error);

                alert("Error occurred while saving employee");
            }
        });
    });


    $("#btnGetEmployee").click(function () {

        var employeeId = $("#txtSearchEmployeeId").val();
        if (!employeeId) {
            alert("Please enter Employee Id");
            return;
        }

        $.ajax({

            url: "http://localhost:56056/Service1.svc/GetEmployeeById/" + employeeId,

            type: "GET",

            contentType: "application/json; charset=utf-8",

            dataType: "json",

            success: function (employee) {

                console.log(employee);
                if (!employee) {
                    alert("Employee not found");
                    return;
                }

                $("#txtFirstName").val(employee.FirstName);

                $("#txtLastName").val(employee.LastName);

                $("#txtEmail").val(employee.Email);

                $("#txtPhoneNumber").val(employee.PhoneNumber);

                $("#txtSalary").val(employee.Salary);

                $("#ddlGender").val(employee.Gender);

                $("#txtDOB").val(formatWcfDateForInput(employee.DateOfBirth));

                $("#txtDepartmentId").val(employee.DepartmentId);

                $("#txtRoleId").val(employee.RoleId);
            },

            error: function (xhr) {

                console.log(xhr.responseText);

                alert("Error while getting employee. Status: " + xhr.status);
            }

        });

    });
});


