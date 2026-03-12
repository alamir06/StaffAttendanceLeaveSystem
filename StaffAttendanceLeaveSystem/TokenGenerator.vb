Imports StaffAttendanceLeaveSystem.Security

Module TokenGenerator
    Sub Main()
        Dim helper = New JwtPasswordHelper("A9F3D7K2M8Q4Z6X1B5C7E9H2J4L6P8R0")
        Dim token = helper.CreatePasswordToken("admin@123")
        Console.WriteLine(token)
        Console.ReadLine()
    End Sub
End Module