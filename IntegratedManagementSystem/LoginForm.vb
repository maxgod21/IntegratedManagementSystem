Public Class LoginForm

    '=========================================
    ' Login Button - Handles user authentication
    '=========================================
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        'Check if username or password fields are empty
        If txtUsername.Text = "" Or txtPassword.Text = "" Then
            MessageBox.Show("Please enter Username and Password")
            Exit Sub
        End If

        'Validate user credentials (hardcoded as per system requirement)
        If txtUsername.Text = "admin" And txtPassword.Text = "level300" Then

            'Open Dashboard form if login is successful
            Dashboard.Show()

            'Hide the login form
            Me.Hide()

        Else
            'Display error message if login fails
            MessageBox.Show("Invalid Login Credentials")
        End If

    End Sub


    '=========================================
    ' Form Load Event - Runs when form starts
    '=========================================
    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'Set focus to username textbox when form loads
        txtUsername.Focus()

    End Sub

End Class