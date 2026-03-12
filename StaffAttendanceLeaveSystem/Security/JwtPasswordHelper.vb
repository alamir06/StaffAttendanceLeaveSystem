Imports System.IdentityModel.Tokens.Jwt
Imports Microsoft.IdentityModel.Tokens
Imports System.Security.Claims
Imports System.Security.Cryptography
Imports System.Text
Imports System.Linq

Namespace Security
    Public Class JwtPasswordHelper
        Private ReadOnly _secretKey As Byte()
        Private ReadOnly _tokenHandler As New JwtSecurityTokenHandler()
        Private ReadOnly _validationParameters As TokenValidationParameters

        Public Sub New(secret As String)
            If String.IsNullOrWhiteSpace(secret) Then
                Throw New ArgumentException("JWT secret cannot be empty.", NameOf(secret))
            End If

            _secretKey = Encoding.UTF8.GetBytes(secret)
            _validationParameters = New TokenValidationParameters With {
                .ValidateIssuer = False,
                .ValidateAudience = False,
                .ValidateLifetime = False,
                .ValidateIssuerSigningKey = True,
                .IssuerSigningKey = New SymmetricSecurityKey(_secretKey),
                .ClockSkew = TimeSpan.Zero
            }
        End Sub

        Public Function CreatePasswordToken(plainPassword As String) As String
            If String.IsNullOrWhiteSpace(plainPassword) Then
                Throw New ArgumentException("Password cannot be empty.", NameOf(plainPassword))
            End If

            Dim hashedPassword = ComputeSha256(plainPassword)
            Dim claims = New Claim() {New Claim("pwdHash", hashedPassword)}
            Dim creds = New SigningCredentials(New SymmetricSecurityKey(_secretKey), SecurityAlgorithms.HmacSha256)
            Dim jwt = New JwtSecurityToken(claims:=claims, signingCredentials:=creds)
            Return _tokenHandler.WriteToken(jwt)
        End Function

        Public Function VerifyPassword(plainPassword As String, storedToken As String) As Boolean
            If String.IsNullOrWhiteSpace(plainPassword) OrElse String.IsNullOrWhiteSpace(storedToken) Then
                Return False
            End If

            Try
                Dim validatedToken As SecurityToken = Nothing
                Dim principal = _tokenHandler.ValidateToken(storedToken, _validationParameters, validatedToken)
                Dim storedHash = principal.Claims.FirstOrDefault(Function(c) c.Type = "pwdHash")?.Value
                If String.IsNullOrEmpty(storedHash) Then
                    Return False
                End If

                Dim incomingHash = ComputeSha256(plainPassword)
                Return String.Equals(storedHash, incomingHash, StringComparison.OrdinalIgnoreCase)
            Catch
                Return False
            End Try
        End Function

        Private Shared Function ComputeSha256(value As String) As String
            Using sha = SHA256.Create()
                Dim bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(value))
                Dim builder As New StringBuilder(bytes.Length * 2)
                For Each b In bytes
                    builder.Append(b.ToString("x2"))
                Next
                Return builder.ToString()
            End Using
        End Function
    End Class
End Namespace