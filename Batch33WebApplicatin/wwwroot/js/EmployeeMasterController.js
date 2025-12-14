$(document).ready(function () {

    /*Create New Employee Start */
    $('#btnSave').click(function (e) {
        debugger;
        e.preventDefault();
        var $empform = $(this).closest('form');

        if (!$empform.valid()) return;


        // Normalize BirthDate to ISO (yyyy-MM-dd) so ASP.NET model binder can parse reliably
        var rawBirth = $('#BirthDate').val();
        var birthIso = '';
        if (rawBirth) {
            if (window.moment) {
                var m = moment(rawBirth, ['DD-MM-YYYY', 'DD/MM/YYYY', 'YYYY-MM-DD', moment.ISO_8601], true);
                if (!m.isValid()) m = moment(rawBirth); // permissive fallback
                if (m.isValid()) birthIso = m.format('YYYY-MM-DD');
                else birthIso = rawBirth; // let server try to parse if unknown format
            } else {
                // simple dd-MM-yyyy or dd/MM/yyyy -> yyyy-MM-dd
                var match = rawBirth.match(/^\s*(\d{1,2})[\/-](\d{1,2})[\/-](\d{4})\s*$/);
                if (match) {
                    birthIso = match[3] + '-' + match[2].padStart(2, '0') + '-' + match[1].padStart(2, '0');
                } else {
                    birthIso = rawBirth;
                }
            }
        }

        var employee = {
            EmployeeId: 0,
            FirstName: $('#FirstName').val(),           
            LastName: $('#LastName').val(),
            EmailId: $('#EmailId').val(),
            EmpAddress: $('#EmpAddress').val(),
            EmpCity: $('#EmpCity').val(),
            EmpStatus: $('#EmpStatus').is(':checked'),
            EmpQualification: $('#EmpQualification').val(),
            BirthDate: birthIso,           
            EmpGrade: $('#EmpGrade').val(),            
            EmpSalary: parseFloat($('#EmpSalary').val()) || 0,           
            DepartmentId: parseInt($('#DepartmentId').val(), 10) || 0,
            DesignationId: parseInt($('#DesignationId').val(), 10) || 0
        };

        var token = $empform.find('input[name="__RequestVerificationToken"]').val();

        $.ajax({
            url: '/EmployeeMasterADO/Create',
            type: 'POST',           
            data: employee, // use standard form data for [FromForm] binding
            headers: token ? { 'RequestVerificationToken': token } : {},
            success: function (result) {
                if (result && result.success) {
                    Swal.fire('Saved', result.message || 'Saved', 'success').then(function () {
                        if (result.redirectTo) window.location.href = result.redirectTo;
                    });
                } else {
                    Swal.fire('Error', (result && (result.message || result.ErrorMessage)) || 'Failed to create employee.', 'error');
                }
            },
            error: function (xhr) {
                var msg = 'Server error.';
                try { msg = (xhr.responseJSON || JSON.parse(xhr.responseText)).message || msg; } catch { }
                Swal.fire('Error', msg, 'error');
            }
        });
    });
    /*Create New Employee End */


    // Edit employee — mirrors #btnSubmit behavior but sends EmpId and targets Edit endpoint
    $('#btnUpdate').click(function (e) {
        debugger;
        e.preventDefault();

        var $empform = $(this).closest('form');
        if (!$empform.valid()) return;

        var $btn = $(this);

        // Normalize BirthDate to ISO (yyyy-MM-dd) so ASP.NET model binder can parse reliably
        var rawBirth = $('#BirthDate').val();
        var birthIso = '';
        if (rawBirth) {
            if (window.moment) {
                var m = moment(rawBirth, ['DD-MM-YYYY', 'DD/MM/YYYY', 'YYYY-MM-DD', moment.ISO_8601], true);
                if (!m.isValid()) m = moment(rawBirth); // permissive fallback
                if (m.isValid()) birthIso = m.format('YYYY-MM-DD');
                else birthIso = rawBirth;
            } else {
                var match = rawBirth.match(/^\s*(\d{1,2})[\/-](\d{1,2})[\/-](\d{4})\s*$/);
                if (match) {
                    birthIso = match[3] + '-' + match[2].padStart(2, '0') + '-' + match[1].padStart(2, '0');
                } else {
                    birthIso = rawBirth;
                }
            }
        }

        var employee = {
            EmployeeId: parseInt($('#EmployeeId').val(), 10) || 0,
            FirstName: $('#FirstName').val(),
            LastName: $('#LastName').val(),
            EmailId: $('#EmailId').val(),
            EmpAddress: $('#EmpAddress').val(),
            EmpCity: $('#EmpCity').val(),
            EmpStatus: $('#EmpStatus').is(':checked'),
            EmpQualification: $('#EmpQualification').val(),
            BirthDate: birthIso,
            EmpGrade: $('#EmpGrade').val(),
            EmpSalary: parseFloat($('#EmpSalary').val()) || 0,
            DepartmentId: parseInt($('#DepartmentId').val(), 10) || 0,
            DesignationId: parseInt($('#DesignationId').val(), 10) || 0
        };

        var token = $empform.find('input[name="__RequestVerificationToken"]').val();

        $btn.prop('disabled', true);

        $.ajax({
            url: '/EmployeeMasterADO/Edit',
            type: 'POST',           
            data: employee, // form-encoded data for model binding
            headers: token ? { 'RequestVerificationToken': token } : {},
            success: function (result) {
                if (result && result.success) {
                    Swal.fire('Updated', result.message || 'Updated', 'success').then(function () {
                        if (result.redirectTo) window.location.href = result.redirectTo;
                        else window.location.reload();
                    });
                } else {
                    Swal.fire('Error', (result && (result.message || result.ErrorMessage)) || 'Failed to update employee.', 'error');
                }
            },
            error: function (xhr) {
                var msg = 'Server error.';
                try { msg = (xhr.responseJSON || JSON.parse(xhr.responseText)).message || msg; } catch { }
                Swal.fire('Error', msg, 'error');
            },
            complete: function () {
                $btn.prop('disabled', false);
            }
        });
    });


    ///Delete Employee Start ///

    $('#btnDelete').on('click', function (e) {
        e.preventDefault();
        debugger;
        var $btn = $(this);
        var empId = $('#EmployeeId').val();

        if (!empId) {
            console.warn('No empId found on delete button.');
            return;
        }

        Swal.fire({
            title: 'Are you sure?',
            text: 'This action will permanently delete the employee.',
            icon: 'alert',
            showCancelButton: true,
            confirmButtonText: 'Delete',
            cancelButtonText: 'Cancel'
        }).then(function (result) {
            if (!result.isConfirmed) return;
            debugger;
            // Anti-forgery token   
            var token = $('input[name="__RequestVerificationToken"]').val();

            $btn.prop('disabled', true);

            $.ajax({
                url: '/EmployeeMasterADO/Delete',
                type: 'POST',
                headers: token ? { 'RequestVerificationToken': token } : {},
                data: { employeeId: empId },
                success: function (resp) {
                    if (resp && resp.success) {
                        Swal.fire('Deleted', resp.message || 'Employee deleted.', 'success')
                            .then(function () {
                                if ($.fn.DataTable && $('#jqtblEmployee').length) {
                                    $('#jqtblEmployee').DataTable().ajax.reload(null, false);
                                } else {
                                    $btn.closest('tr').fadeOut(200, function () { $(this).remove(); });
                                }
                                if (resp.redirectTo) {
                                    window.location.href = resp.redirectTo;
                                }
                            });
                    } else {
                        Swal.fire('Error', (resp && (resp.ErrorMessage || resp.message)) || 'Failed to delete', 'error');
                    }
                },
                error: function (xhr) {
                    var err = 'An error occurred while deleting the employee.';
                    try {
                        var j = xhr.responseJSON || JSON.parse(xhr.responseText);
                        if (j && (j.message || j.ErrorMessage)) err = j.message || j.ErrorMessage;
                    } catch (ex) { }
                    Swal.fire('Error', err, 'error');
                },
                complete: function () {
                    $btn.prop('disabled', false);
                }
            });
        });
    });
});