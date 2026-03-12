Imports System.Data.SqlClient
Imports StaffAttendanceLeaveSystem.DataAccess
Imports StaffAttendanceLeaveSystem.Security

Public Class AddEmployeeForm
    Private ReadOnly _repository As EmployeeRepository
    Private ReadOnly _passwordHelper As JwtPasswordHelper
    Private ReadOnly _employeeId As Integer?
    Public Event EmployeeSaved As EventHandler

    Public Sub New(repository As EmployeeRepository, passwordHelper As JwtPasswordHelper, Optional employeeId As Integer? = Nothing)
        InitializeComponent()
        _repository = repository
        _passwordHelper = passwordHelper
        _employeeId = employeeId
    End Sub

    Private Async Sub AddEmployeeForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbRole.Items.Clear()
        cmbRole.Items.AddRange(New Object() {"Admin", "Employee"})
        txtEmployeeCode.ReadOnly = True
        txtEmployeeCode.TabStop = False
        txtPassword.UseSystemPasswordChar = True
        dtpHireDate.Value = Date.Today
        chkIsActive.Checked = True
        numSalary.Maximum = 10000000D
        numSalary.DecimalPlaces = 2

        If _employeeId.HasValue Then
            lblTitle.Text = "Edit Employee"
            Await LoadEmployeeAsync(_employeeId.Value)
        Else
            lblTitle.Text = "Add Employee"
            Await PrepareForNewEmployeeAsync()
        End If
    End Sub

    Private Async Function LoadEmployeeAsync(employeeId As Integer) As Task
        Try
            Dim employee = Await _repository.GetEmployeeByIdAsync(employeeId)
            If employee Is Nothing Then
                MessageBox.Show("Selected employee could not be found.", "Employee", MessageBoxButtons.OK, MessageBoxIcon.Information)
                DialogResult = DialogResult.Cancel
                Close()
                Return
            End If

            txtEmployeeCode.Text = employee.EmployeeCode
            txtFirstName.Text = employee.FirstName
            txtLastName.Text = employee.LastName
            txtEmail.Text = employee.Email
            txtPhone.Text = employee.Phone
            txtDepartment.Text = employee.Department
            txtPosition.Text = employee.Position
            dtpHireDate.Value = employee.HireDate
            numSalary.Value = Math.Min(numSalary.Maximum, If(employee.Salary.HasValue, employee.Salary.Value, 0D))
            txtUsername.Text = employee.Username
            cmbRole.SelectedItem = employee.Role
            chkIsActive.Checked = employee.IsActive
            txtPassword.Clear()
        Catch ex As Exception
            MessageBox.Show($"Unable to load employee.{Environment.NewLine}{ex.Message}", "Employee", MessageBoxButtons.OK, MessageBoxIcon.Error)
            DialogResult = DialogResult.Cancel
            Close()
        End Try
    End Function

    Private Async Function PrepareForNewEmployeeAsync() As Task
        txtEmployeeCode.Text = Await _repository.GenerateEmployeeCodeAsync().ConfigureAwait(True)
        txtFirstName.Clear()
        txtLastName.Clear()
        txtEmail.Clear()
        txtPhone.Clear()
        txtDepartment.Clear()
        txtPosition.Clear()
        dtpHireDate.Value = Date.Today
        numSalary.Value = 0D
        txtUsername.Clear()
        txtPassword.Clear()
        chkIsActive.Checked = True

        Dim defaultRoleIndex = cmbRole.Items.IndexOf("Employee")
        cmbRole.SelectedIndex = If(defaultRoleIndex >= 0, defaultRoleIndex, If(cmbRole.Items.Count > 0, 0, -1))
    End Function

    Private Async Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        If _employeeId.HasValue Then
            Await LoadEmployeeAsync(_employeeId.Value)
        Else
            Await PrepareForNewEmployeeAsync()
        End If
    End Sub

    Private Async Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not ValidateInputs() Then
            Return
        End If

        btnSave.Enabled = False
        Cursor = Cursors.WaitCursor

        Try
            Dim model As New EmployeeDetails With {
                .EmployeeID = _employeeId,
                .EmployeeCode = txtEmployeeCode.Text.Trim(),
                .FirstName = txtFirstName.Text.Trim(),
                .LastName = txtLastName.Text.Trim(),
                .Email = txtEmail.Text.Trim(),
                .Phone = txtPhone.Text.Trim(),
                .Department = txtDepartment.Text.Trim(),
                .Position = txtPosition.Text.Trim(),
                .HireDate = dtpHireDate.Value.Date,
                .Salary = If(numSalary.Value = 0, CType(Nothing, Decimal?), numSalary.Value),
                .Username = txtUsername.Text.Trim(),
                .Role = cmbRole.SelectedItem.ToString(),
                .IsActive = chkIsActive.Checked
            }

            Dim passwordValue = txtPassword.Text.Trim()
            model.PasswordToken = If(_employeeId.HasValue AndAlso String.IsNullOrWhiteSpace(passwordValue),
                                     Nothing,
                                     _passwordHelper.CreatePasswordToken(passwordValue))

            If _employeeId.HasValue Then
                Await _repository.UpdateEmployeeAsync(model)
            Else
                Await _repository.InsertEmployeeAsync(model)
            End If

            RaiseEvent EmployeeSaved(Me, EventArgs.Empty)
            DialogResult = DialogResult.OK
            Close()
        Catch ex As SqlException When ex.Number = 2627 OrElse ex.Number = 2601
            MessageBox.Show("Username, employee code, or e-mail already exists. Please choose a different value.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show($"Unable to save employee.{Environment.NewLine}{ex.Message}", "Employee", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            btnSave.Enabled = True
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Function ValidateInputs() As Boolean
        If String.IsNullOrWhiteSpace(txtEmployeeCode.Text) Then Return ShowValidation("Employee code is required.", txtEmployeeCode)
        If String.IsNullOrWhiteSpace(txtFirstName.Text) Then Return ShowValidation("First name is required.", txtFirstName)
        If String.IsNullOrWhiteSpace(txtLastName.Text) Then Return ShowValidation("Last name is required.", txtLastName)
        If String.IsNullOrWhiteSpace(txtEmail.Text) Then Return ShowValidation("E-mail address is required.", txtEmail)
        If String.IsNullOrWhiteSpace(txtUsername.Text) Then Return ShowValidation("Username is required.", txtUsername)
        If Not _employeeId.HasValue AndAlso String.IsNullOrWhiteSpace(txtPassword.Text) Then Return ShowValidation("Password is required for new employees.", txtPassword)
        If cmbRole.SelectedItem Is Nothing Then Return ShowValidation("Please choose a role.", cmbRole)
        Return True
    End Function

    Private Function ShowValidation(message As String, control As Control) As Boolean
        MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        control.Focus()
        Return False
    End Function
End Class