Public Class Form1
    Private Async Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Await WebView21.EnsureCoreWebView2Async(Nothing)
        WebView21.CoreWebView2.Navigate("https://www.google.com")
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        If WebView21.CanGoBack Then WebView21.GoBack()
    End Sub

    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
        If WebView21.CanGoForward Then WebView21.GoForward()
    End Sub

    Private Sub ToolStripButton3_Click(sender As Object, e As EventArgs) Handles ToolStripButton3.Click
        WebView21.Reload()
    End Sub

    Private Sub ToolStripButton4_Click(sender As Object, e As EventArgs) Handles ToolStripButton4.Click
        WebView21.CoreWebView2.Navigate("https://www.google.com")
    End Sub

    Private Sub ToolStripButton5_Click(sender As Object, e As EventArgs) Handles ToolStripButton5.Click
        Dim url As String = ToolStripTextBox1.Text.Trim()
        If Not String.IsNullOrEmpty(url) Then
            If Not url.StartsWith("http") Then
                url = "https://" & url
            End If
            WebView21.CoreWebView2.Navigate(url)
        End If
    End Sub
End Class


