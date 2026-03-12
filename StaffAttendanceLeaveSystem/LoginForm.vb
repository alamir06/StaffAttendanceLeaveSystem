Imports System.Configuration
Imports StaffAttendanceLeaveSystem.DataAccess
Imports StaffAttendanceLeaveSystem.Security

Public Class LoginForm
    Private ReadOnly employeeRepository As EmployeeRepository
    Private ReadOnly passwordHelper As JwtPasswordHelper

    Public Sub New()
        InitializeComponent()

        'AppDomain.CurrentDomain.SetData("DataDirectory", Application.StartupPath)

        Dim jwtSecret = ConfigurationManager.AppSettings("JwtSecret")
        If String.IsNullOrWhiteSpace(jwtSecret) Then
            Throw New ConfigurationErrorsException("AppSetting 'JwtSecret' is missing or empty.")
        End If

        employeeRepository = EmployeeRepository.CreateFromConfiguration()
        passwordHelper = New JwtPasswordHelper(jwtSecret)
    End Sub

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox2.UseSystemPasswordChar = True
        TextBox2.PasswordChar = "*"c
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
    End Sub

    Private Sub checkBtn_CheckedChanged(sender As Object, e As EventArgs) Handles checkBtn.CheckedChanged
        Dim showPassword = checkBtn.Checked
        TextBox2.UseSystemPasswordChar = Not showPassword
        TextBox2.PasswordChar = If(showPassword, ControlChars.NullChar, "*"c)
    End Sub

    Private Async Sub loginBtn_Click(sender As Object, e As EventArgs) Handles loginBtn.Click
        Dim username = txtUsername.Text.Trim()
        Dim password = TextBox2.Text

        If String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrWhiteSpace(password) Then
            ShowLoginError("Both username and password are required.")
            Return
        End If

        loginBtn.Enabled = False
        Cursor = Cursors.WaitCursor

        Try
            Dim employee = Await employeeRepository.GetEmployeeByUsernameAsync(username)

            If employee Is Nothing OrElse Not employee.IsActive Then
                ShowLoginError("Invalid credentials.")
                Return
            End If

            If Not passwordHelper.VerifyPassword(password, employee.PasswordToken) Then
                ShowLoginError("Invalid credentials.")
                Return
            End If

            Dim dashboard As Form
            If String.Equals(employee.Role, "Admin", StringComparison.OrdinalIgnoreCase) Then
                dashboard = New AdminDashboard() With {
                    .CurrentUser = employee
                }
            Else
                dashboard = New EmployeeDashboard() With {
                    .CurrentUser = employee
                }
            End If

            AddHandler dashboard.FormClosed,
                Sub()
                    Me.Show()
                    Me.BringToFront()
                    txtUsername.Focus()
                    TextBox2.Clear()
                End Sub

            dashboard.Show()
            Me.Hide()
            TextBox2.Clear()
        Catch ex As Exception
            MessageBox.Show($"Unable to complete login.{Environment.NewLine}{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            loginBtn.Enabled = True
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub ShowLoginError(message As String)
        MessageBox.Show(message, "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        TextBox2.SelectAll()
        TextBox2.Focus()
    End Sub
End Class
