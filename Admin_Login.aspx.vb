Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Data

Partial Class Admin_Login
    Inherits System.Web.UI.Page

    ' ✅ NO class-level connection objects!

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ' ✅ NO CONNECTION HERE! Just check if already logged in
        If Not IsPostBack Then
            If Session("admin_name") IsNot Nothing Then
                Response.Redirect("Admin_Welcome.aspx")
            End If
        End If
    End Sub

    Protected Sub btnadmin_login_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnadmin_login.Click
        ' ✅ Get connection string from web.config
        Dim connStr As String = ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString

        ' ✅ Using statement - auto-closes connection
        Using con As New SqlConnection(connStr)
            Try
                con.Open()

                ' ✅ FIXED: Parameterized query (SQL injection prevention)
                Dim query As String = "SELECT * FROM Admin_login WHERE admin_name=@name AND admin_pwd=@pwd"

                Using cmd As New SqlCommand(query, con)
                    ' Add parameters
                    cmd.Parameters.AddWithValue("@name", txtadmin_name.Text.Trim())
                    cmd.Parameters.AddWithValue("@pwd", txtadmin_pwd.Text.Trim())

                    Dim dr As SqlDataReader = cmd.ExecuteReader()

                    If dr.HasRows Then
                        ' Login successful
                        Session("admin_name") = txtadmin_name.Text
                        Response.Redirect("Admin_Welcome.aspx")
                    Else
                        ' Login failed
                        lbladmin_msg.Visible = True
                        lbladmin_msg.Text = "Invalid Username and Password !!!"
                    End If

                    dr.Close()
                End Using

            Catch ex As Exception
                ' Show user-friendly error
                lbladmin_msg.Visible = True
                lbladmin_msg.Text = "Error: " & ex.Message
            Finally
                ' Ensure connection is closed
                If con.State = ConnectionState.Open Then
                    con.Close()
                End If
            End Try
        End Using
    End Sub
End Class