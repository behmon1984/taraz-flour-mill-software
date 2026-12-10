Public Module PublicTypes
    ''' <summary>
    ''' Clear Enum for Clear procedures on forms.
    ''' </summary>
    Public Enum ClearMode As Byte
        ''' <summary>
        ''' Clear all editable controls value to its default.
        ''' </summary>
        ''' <remarks>Used example: OnLoad event.</remarks>
        ClearAll
        ''' <summary>
        ''' Clear common editable control value to its default and other controls has contain same valuse remain unchanged.
        ''' </summary>
        ''' <remarks>Used example: After execute Insert query.</remarks>
        ClearPartialy
    End Enum
End Module
