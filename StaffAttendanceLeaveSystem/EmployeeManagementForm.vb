Imports System.Configuration
Imports StaffAttendanceLeaveSystem.DataAccess
Imports StaffAttendanceLeaveSystem.Security

Public Class EmployeeManagementForm
    Private ReadOnly _repository As EmployeeRepository
    Private ReadOnly _passwordHelper As JwtPasswordHelper
    Private ReadOnly _bindingSource As New BindingSource()

    Public Sub New()
        InitializeComponent()

        _repository = EmployeeRepository.CreateFromConfiguration()
        Dim secret = ConfigurationManager.AppSettings("JwtSecret")
        If String.IsNullOrWhiteSpace(secret) Then
            Throw New ConfigurationErrorsException("JwtSecret appSetting is required.")
        End If
        _passwordHelper = New JwtPasswordHelper(secret)

        ConfigureGrid()
        dgvEmployees.DataSource = _bindingSource
    End Sub

    Private Sub ConfigureGrid()
        dgvEmployees.AutoGenerateColumns = False
        dgvEmployees.Columns.Clear()

        dgvEmployees.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colEmployeeID",
            .DataPropertyName = "EmployeeID",
            .Visible = False
        })

        dgvEmployees.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colCode",
            .HeaderText = "Code",
            .DataPropertyName = "EmployeeCode",
            .FillWeight = 80
        })

        dgvEmployees.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colName",
            .HeaderText = "Name",
            .DataPropertyName = "FullName",
            .FillWeight = 150
        })

        dgvEmployees.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colEmail",
            .HeaderText = "Email",
            .DataPropertyName = "Email",
            .FillWeight = 150
        })

        dgvEmployees.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colDepartment",
            .HeaderText = "Department",
            .DataPropertyName = "Department",
            .FillWeight = 100
        })

        dgvEmployees.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colPosition",
            .HeaderText = "Position",
            .DataPropertyName = "Position",
            .FillWeight = 100
        })

        dgvEmployees.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colHireDate",
            .HeaderText = "Hire Date",
            .DataPropertyName = "HireDate",
            .DefaultCellStyle = New DataGridViewCellStyle With {.Format = "d"},
            .FillWeight = 90
        })

        dgvEmployees.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colRole",
            .HeaderText = "Role",
            .DataPropertyName = "Role",
            .FillWeight = 60
        })

        dgvEmployees.Columns.Add(New DataGridViewCheckBoxColumn With {
            .Name = "colIsActive",
            .HeaderText = "Active",
            .DataPropertyName = "IsActive",
            .FillWeight = 50
        })

        dgvEmployees.Columns.Add(New DataGridViewButtonColumn With {
            .Name = "colEdit",
            .HeaderText = "",
            .Text = "Edit",
            .UseColumnTextForButtonValue = True,
            .Width = 70
        })

        dgvEmployees.Columns.Add(New DataGridViewButtonColumn With {
            .Name = "colDelete",
            .HeaderText = "",
            .Text = "Delete",
            .UseColumnTextForButtonValue = True,
            .Width = 80
        })
    End Sub

    Private Async Sub EmployeeManagementForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Await LoadEmployeesAsync()
    End Sub

    Private Async Function LoadEmployeesAsync(Optional searchTerm As String = Nothing) As Task
        Try
            Dim table = Await _repository.GetEmployeesAsync(searchTerm)
            _bindingSource.DataSource = table
            lblRecords.Text = $"{table.Rows.Count} employee(s)"
        Catch ex As Exception
            MessageBox.Show($"Unable to load employees.{Environment.NewLine}{ex.Message}", "Employees", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Async Sub btnAddEmployee_Click(sender As Object, e As EventArgs) Handles btnAddEmployee.Click
        Using dlg As New AddEmployeeForm(_repository, _passwordHelper)
            AddHandler dlg.EmployeeSaved, Async Sub() Await LoadEmployeesAsync(txtSearch.Text.Trim())
            dlg.ShowDialog(Me)
            RemoveHandler dlg.EmployeeSaved, Nothing
        End Using
    End Sub

    Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtSearch.Clear()
        Await LoadEmployeesAsync()
    End Sub

    Private Async Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Await LoadEmployeesAsync(txtSearch.Text)
    End Sub

    Private Async Sub btnClearSearch_Click(sender As Object, e As EventArgs) Handles btnClearSearch.Click
        txtSearch.Clear()
        Await LoadEmployeesAsync()
    End Sub

    Private Async Sub dgvEmployees_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEmployees.CellContentClick
        If e.RowIndex < 0 Then
            Return
        End If

        Dim id = Convert.ToInt32(dgvEmployees.Rows(e.RowIndex).Cells("colEmployeeID").Value)

        If dgvEmployees.Columns(e.ColumnIndex).Name = "colEdit" Then
            Using dlg As New AddEmployeeForm(_repository, _passwordHelper, id)
                AddHandler dlg.EmployeeSaved, Async Sub() Await LoadEmployeesAsync(txtSearch.Text.Trim())
                dlg.ShowDialog(Me)
                RemoveHandler dlg.EmployeeSaved, Nothing
            End Using
        ElseIf dgvEmployees.Columns(e.ColumnIndex).Name = "colDelete" Then
            If MessageBox.Show("Delete this employee?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Try
                    Await _repository.DeleteEmployeeAsync(id)
                    Await LoadEmployeesAsync(txtSearch.Text.Trim())
                Catch ex As Exception
                    MessageBox.Show($"Unable to delete employee.{Environment.NewLine}{ex.Message}", "Employees", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End If
    End Sub
End Class