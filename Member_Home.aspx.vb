Imports System.Data.SqlClient
Imports System.Configuration

Partial Class _Member_Home
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ' ✅ NO CONNECTION HERE!
        If Not IsPostBack Then
            If Session("member_id") IsNot Nothing Then
                Response.Redirect("Member_Welcome.aspx")
            End If
        End If
    End Sub

    Protected Sub btnmember_newAC_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnmember_newAC.Click
        Response.Redirect("Member_Create.aspx")
    End Sub

    Protected Sub btnmember_submit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnmember_submit.Click
        Dim connStr As String = ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString

        Using con As New SqlConnection(connStr)
            Try
                con.Open()

                Dim query As String = "SELECT * FROM Members WHERE mem_id=@id AND mem_name=@name AND password=@pwd"

                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@id", txtmem_id.Text.Trim())
                    cmd.Parameters.AddWithValue("@name", txtmem_name.Text.Trim())
                    cmd.Parameters.AddWithValue("@pwd", txtmem_pwd.Text.Trim())

                    Dim dr As SqlDataReader = cmd.ExecuteReader()

                    If dr.HasRows Then
                        Session("member_id") = txtmem_id.Text
                        Session("member_name") = txtmem_name.Text
                        Response.Redirect("Member_Welcome.aspx")
                    Else
                        lblmember.Visible = True
                        lblmember.Text = "Invalid UserName and Password !!!"
                    End If

                    dr.Close()
                End Using

            Catch ex As Exception
                lblmember.Visible = True
                lblmember.Text = "Error: " & ex.Message
            End Try
        End Using
    End Sub
End Class