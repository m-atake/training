Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button33.Click, TextBox1.DoubleClick
        If Not (RadioButton1.Checked Or RadioButton2.Checked) Then
            MessageBox.Show("項目を選択してください。", "未選択エラー", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            Return ' 処理を中断
        End If
        If RadioButton1.Checked = True Then
            ' RadioButton1（焼く）が選択されている場合
            TextBox1.Text = "焼肉"
        ElseIf RadioButton2.Checked = True Then
            ' RadioButton2（焼かない）が選択されている場合
            TextBox1.Text = "生肉"
        End If

    End Sub



    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        TextBox2.Text = True '焼く
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        TextBox2.Text = False '焼かない
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        ' 1. 遷移先のフォームをインスタンス化
        Dim nextForm As New Form2()

        ' 2. 2つ目の画面を表示する
        nextForm.Show()

        ' 3. (オプション) 元の画面をどうするか選択
        ' 自分自身を隠す場合： 
        Me.Hide()

        ' 注意: Me.Close() を使うとプログラム全体が終了してしまう場合があるため、
        ' 基本は Hide() を使うか、メイン画面として出しっぱなしにします。
    End Sub
End Class
