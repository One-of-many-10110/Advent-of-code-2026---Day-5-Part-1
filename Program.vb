Imports System

Module Program
    Dim _TempStorage as integer

    Sub Main(Args As String())
        Dim TheList as new Dictionary(Of Integer, Integer) From {{0,0}}, Counter as integer, Total as integer
        Recurse(TheList, Counter, GetButtons(), 0)
        For each Value as integer in TheList.Keys
            Total += Value
        Next
        Console.writeline($"The total of all possibles is {Total}")
    End Sub

    Sub Recurse(Byref TheList as Dictionary(Of Integer, Integer), Counter as integer, Buttons as List(Of String), CurrentNum as integer)
        If Counter <= 2
            For each Button in Buttons
                _TempStorage = IdentifyButton(Button, CurrentNum)
                If Not TheList.Keys.Contains(_TempStorage)
                    TheList.Add(_TempStorage, Counter)
                    Recurse(TheList, Counter + 1, Buttons, _TempStorage)
                ElseIf TheList(_TempStorage) > Counter
                    TheList(_Tempstorage) = Counter
                    Recurse(TheList, Counter + 1, Buttons, _TempStorage)
                End If
            Next
        End If
    End Sub

    Function IdentifyButton(Button as string, CurrentNum as integer) as integer
        Try
            If Button(0) = "*"
                Return CurrentNum * CType(CType(Button(1), String), Integer)
            ElseIf Button(0) = "/"
                Return CurrentNum \ CType(CType(Button(1), String), Integer)
            ElseIf Button(1) = "-"
                Return ReplaceNumber(CType(CurrentNum, String), Button)
            ElseIf Button(0) = "o"
                Return Octal(CurrentNum)
            ElseIf Button(0) = "b"
                Return Backspace(CurrentNum)
            End If
        Catch Ex as Exception
            Return AddNum(CurrentNum, Button)
        End Try
        Return 0
    End Function

    Function AddNum(Num as String, Button as string) as integer
        If Num = "0"
            return Ctype(Button, Integer)
        Else
            Return Ctype(Num & Button, Integer)
        End If
    End Function

    Function Backspace(Num as String) as integer
        If Num.Length = 1
            Return 0
        Else
            Return CType(Num.Remove(Num.Length - 1), Integer)
        End If
    End Function

    Function Octal(CurrentNum as integer) as Integer
        Dim NewNum as String = CType(CurrentNum Mod 8, String), Counter as integer = 1
        Do Until CurrentNum \ (8 ^ Counter) = 0
            If CurrentNum \ (8 ^ Counter) >= 8
                NewNum = NewNum.Insert(0, Ctype((CurrentNum \ (8 ^ Counter)) - ((Currentnum \ (8 ^ (Counter + 1))) * 8), String))
            Else
                NewNum = newNum.Insert(0, Ctype(CurrentNum \ (8 ^ Counter), String))
            End If
            Counter += 1
        Loop
        Return Ctype(NewNum, Integer)
    End Function

    Function ReplaceNumber(CurrentNum as String, Button as string) as Integer
        Dim NewNum as String
        For each Character as Char in CurrentNum
            If Character = Button(0)
                NewNum += Button(3)
            Else
                newNum += Character
            End If
        Next
        Return Ctype(NewNum, Integer)
    End Function

    Function GetButtons() as List(Of String)
        Dim Inp as new List(Of String)
        For Each Button in Io.File.Readalltext(IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory + "../../../", "Input.txt")).Replace("]", "").Replace(" ", "").Substring(1).Split("[")
            Inp.Add(Button)
        Next
        Return Inp
    End Function
End Module
