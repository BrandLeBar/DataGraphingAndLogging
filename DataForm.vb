Option Strict On
Option Explicit On
Public Class DataForm
    Dim DataBuffer As New Queue(Of Integer)

    'Program Logic ------------------------------------------------------------
    Function GetRandomNumberAround(thisNumber%, Optional within% = 10) As Integer
        Dim result%
        result = thisNumber - within
        result += GetRandomNumber(within) + GetRandomNumber(within)
        Return result
    End Function

    Function GetRandomNumber(max%) As Integer
        Randomize()
        Return CInt(System.Math.Floor((Rnd() * (max + 1))))
    End Function

    Sub LogData(currentSample%)
        Dim filePath$ = $"..\..\data_{DateTime.Now.ToString("yyMMddhh")}.log"

        FileOpen(1, filePath, OpenMode.Append)

        Write(1, "$$")
        Write(1, $"{DateTime.Now.ToString("yy/MM/dd hh:mm:ss:ff")}")
        WriteLine(1, currentSample)

        FileClose(0)
    End Sub

    Sub LoadData()
        Dim choice As DialogResult
        Dim fileNumber% = FreeFile()
        Dim currentRecord$
        Dim temp() As String
        OpenFileDialog1.FileName = ""
        OpenFileDialog1.Filter = "log file (*.log)|*.log"
        choice = OpenFileDialog1.ShowDialog()
        If choice = DialogResult.OK Then
            Try
                FileOpen(fileNumber, OpenFileDialog1.FileName, OpenMode.Input)
                Me.DataBuffer.Clear()

                Do Until EOF(fileNumber)
                    currentRecord = LineInput(fileNumber)
                    temp = Split(currentRecord, ",")
                    Me.DataBuffer.Enqueue(CInt(temp(temp.GetUpperBound(0))))
                Loop
                FileClose(fileNumber)
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        Else

        End If
        GraphData()
    End Sub

    Sub GetData()
        Dim _last%
        Dim sample%
        If Me.DataBuffer.Count > 0 Then
            _last = Me.DataBuffer.Last
        Else
            _last = GetRandomNumberAround(50, 50)
        End If

        If DataBuffer.Count >= 100 Then 'keep the queue trimmed to graph x length
            Me.DataBuffer.Dequeue()
        End If
        sample = GetRandomNumberAround(_last, 5)
        Me.DataBuffer.Enqueue(sample)
        LogData(sample)
    End Sub

    Sub GraphData()
        Dim g As Graphics = GraphPictureBox.CreateGraphics
        Dim pen As New Pen(Color.Lime)
        Dim eraser As New Pen(GraphPictureBox.BackColor)
        Dim scaleX! = CSng(GraphPictureBox.Width / Me.DataBuffer.Count)
        Dim scaleY! = CSng((GraphPictureBox.Height / 100) * -1)

        'g.Clear(Color.Black)
        g.TranslateTransform(0, GraphPictureBox.Height) 'move origin to bottom left
        g.ScaleTransform(scaleX, scaleY) 'scale to 100 x 100 units
        pen.Width = 0.25 'fix pen so it is not too thick

        Dim oldY% = 0 ' GetRandomNumberAround(50, 50)
        Dim x = -1
        For Each y In Me.DataBuffer.Reverse
            x += 1
            g.DrawLine(eraser, x, 0, x, GraphPictureBox.Height)
            g.DrawLine(pen, x - 1, oldY, x, y)
            oldY = y
        Next

        g.Dispose()
        pen.Dispose()
        eraser.Dispose()
    End Sub

    'Event Handlers -----------------------------------------------------------
    Private Sub ExitButton_Click(sender As Object, e As EventArgs) Handles ExitButton.Click
        Me.Close()
    End Sub

    Private Sub GraphButton_Click(sender As Object, e As EventArgs) Handles GraphButton.Click
        GetData()
        GraphData()
    End Sub

    Private Sub OpenToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OpenToolStripMenuItem.Click
        LoadData()
    End Sub

    Private Sub OpenToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles OpenToolStripMenuItem1.Click
        LoadData()
    End Sub

End Class
