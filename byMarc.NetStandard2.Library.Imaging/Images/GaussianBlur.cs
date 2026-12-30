
namespace byMarc.NetStandard2.Library.Imaging
{
  public class GaussianBlur
  {
    // Public Module GaussianBlur
    // Private Sub GenerateGaussianKernel(N As Integer, S As Single, ByRef Weight As Integer)

    // Dim Sigma As Single = S
    // Dim pi As Single
    // pi = CSng(Math.PI)
    // Dim i As Integer, j As Integer
    // Dim SizeofKernel As Integer = N

    // Dim Kernel As Single(,) = New Single(N - 1, N - 1) {}
    // GaussianKernel = New Integer(N - 1, N - 1) {}
    // Dim OP As Single(,) = New Single(N - 1, N - 1) {}
    // Dim D1 As Single, D2 As Single


    // D1 = 1 / (2 * pi * Sigma * Sigma)
    // D2 = 2 * Sigma * Sigma

    // Dim min As Single = 1000

    // For i = -SizeofKernel \ 2 To SizeofKernel \ 2
    // For j = -SizeofKernel \ 2 To SizeofKernel \ 2
    // Kernel(SizeofKernel \ 2 + i, SizeofKernel \ 2 + j) = ((1 / D1) * CSng(Math.Exp(-(i * i + j * j) / D2)))
    // If Kernel(SizeofKernel \ 2 + i, SizeofKernel \ 2 + j) < min Then
    // min = Kernel(SizeofKernel \ 2 + i, SizeofKernel \ 2 + j)

    // End If
    // Next
    // Next
    // Dim mult As Integer = CInt(Math.Truncate(1 / min))
    // Dim sum As Integer = 0
    // If (min > 0) AndAlso (min < 1) Then

    // For i = -SizeofKernel \ 2 To SizeofKernel \ 2
    // For j = -SizeofKernel \ 2 To SizeofKernel \ 2
    // Kernel(SizeofKernel \ 2 + i, SizeofKernel \ 2 + j) = CSng(Math.Round(Kernel(SizeofKernel \ 2 + i, SizeofKernel \ 2 + j) * mult, 0))
    // GaussianKernel(SizeofKernel \ 2 + i, SizeofKernel \ 2 + j) = CInt(Math.Truncate(Kernel(SizeofKernel \ 2 + i, SizeofKernel \ 2 + j)))
    // sum = sum + GaussianKernel(SizeofKernel \ 2 + i, SizeofKernel \ 2 + j)

    // Next

    // Next
    // Else
    // sum = 0
    // For i = -SizeofKernel \ 2 To SizeofKernel \ 2
    // For j = -SizeofKernel \ 2 To SizeofKernel \ 2
    // Kernel(SizeofKernel \ 2 + i, SizeofKernel \ 2 + j) = CSng(Math.Round(Kernel(SizeofKernel \ 2 + i, SizeofKernel \ 2 + j), 0))
    // GaussianKernel(SizeofKernel \ 2 + i, SizeofKernel \ 2 + j) = CInt(Math.Truncate(Kernel(SizeofKernel \ 2 + i, SizeofKernel \ 2 + j)))
    // sum = sum + GaussianKernel(SizeofKernel \ 2 + i, SizeofKernel \ 2 + j)

    // Next

    // Next
    // End If
    // 'Normalizing kernel Weight
    // Weight = sum

    // Return
    // End Sub
    // Private Function GaussianFilter(Data As Integer(,)) As Integer(,)
    // GenerateGaussianKernel(KernelSize, Sigma, KernelWeight)

    // Dim Output As Integer(,) = New Integer(Width - 1, Height - 1) {}
    // Dim i As Integer, j As Integer, k As Integer, l As Integer
    // Dim Limit As Integer = KernelSize / 2

    // Dim Sum As Single = 0


    // Output = Data
    // ' Removes Unwanted Data Omission due to kernel bias while convolution

    // For i = Limit To ((Width - 1) - Limit)
    // For j = Limit To ((Height - 1) - Limit)
    // Sum = 0
    // For k = -Limit To Limit

    // For l = -Limit To Limit

    // Sum = Sum + (CSng(Data(i + k, j + l)) * GaussianKernel(Limit + k, Limit + l))
    // Next
    // Next
    // Output(i, j) = CInt(Math.Round(Sum / CSng(KernelWeight)))

    // Next
    // Next


    // Return Output
    // End Function
    // Private Function Differentiate(Data As Integer(,), Filter As Integer(,)) As Single(,)
    // Dim i As Integer, j As Integer, k As Integer, l As Integer, Fh As Integer, Fw As Integer

    // Fw = Filter.GetLength(0)
    // Fh = Filter.GetLength(1)
    // Dim sum As Single = 0
    // Dim Output As Single(,) = New Single(Width - 1, Height - 1) {}

    // For i = Fw \ 2 To (Width - Fw \ 2) - 1
    // For j = Fh \ 2 To (Height - Fh \ 2) - 1
    // sum = 0
    // For k = -Fw \ 2 To Fw \ 2
    // For l = -Fh \ 2 To Fh \ 2


    // sum = sum + Data(i + k, j + l) * Filter(Fw \ 2 + k, Fh \ 2 + l)
    // Next
    // Next

    // Output(i, j) = sum

    // Next
    // Next
    // Return Output

    // End Function
    // Private Sub unknown()
    // ' Perform Non maximum suppression:
    // ' NonMax = Gradient;

    // For i = 0 To (Width - 1)
    // For j = 0 To (Height - 1)
    // NonMax(i, j) = Gradient(i, j)
    // Next
    // Next

    // Dim Limit As Integer = KernelSize / 2
    // Dim r As Integer, c As Integer
    // Dim Tangent As Single


    // For i = Limit To (Width - Limit) - 1
    // For j = Limit To (Height - Limit) - 1

    // If DerivativeX(i, j) = 0 Then
    // Tangent = 90.0F
    // Else
    // Tangent = CSng(Math.Atan(DerivativeY(i, j) / DerivativeX(i, j)) * 180 / Math.PI)
    // End If
    // 'rad to degree


    // 'Horizontal Edge
    // If ((-22.5 < Tangent) AndAlso (Tangent <= 22.5)) OrElse ((157.5 < Tangent) AndAlso (Tangent <= -157.5)) Then
    // If (Gradient(i, j) < Gradient(i, j + 1)) OrElse (Gradient(i, j) < Gradient(i, j - 1)) Then
    // NonMax(i, j) = 0
    // End If
    // End If


    // 'Vertical Edge
    // If ((-112.5 < Tangent) AndAlso (Tangent <= -67.5)) OrElse ((67.5 < Tangent) AndAlso (Tangent <= 112.5)) Then
    // If (Gradient(i, j) < Gradient(i + 1, j)) OrElse (Gradient(i, j) < Gradient(i - 1, j)) Then
    // NonMax(i, j) = 0
    // End If
    // End If

    // '+45 Degree Edge
    // If ((-67.5 < Tangent) AndAlso (Tangent <= -22.5)) OrElse ((112.5 < Tangent) AndAlso (Tangent <= 157.5)) Then
    // If (Gradient(i, j) < Gradient(i + 1, j - 1)) OrElse (Gradient(i, j) < Gradient(i - 1, j + 1)) Then
    // NonMax(i, j) = 0
    // End If
    // End If

    // '-45 Degree Edge
    // If ((-157.5 < Tangent) AndAlso (Tangent <= -112.5)) OrElse ((67.5 < Tangent) AndAlso (Tangent <= 22.5)) Then
    // If (Gradient(i, j) < Gradient(i + 1, j + 1)) OrElse (Gradient(i, j) < Gradient(i - 1, j - 1)) Then
    // NonMax(i, j) = 0
    // End If

    // End If
    // Next
    // Next
    // End Sub
    // Private Sub HysterisisThresholding(Edges As Integer(,))

    // Dim i As Integer, j As Integer
    // Dim Limit As Integer = KernelSize / 2


    // For i = Limit To (Width - 1) - Limit
    // For j = Limit To (Height - 1) - Limit
    // If Edges(i, j) = 1 Then

    // EdgeMap(i, j) = 1

    // End If
    // Next
    // Next

    // For i = Limit To (Width - 1) - Limit
    // For j = Limit To (Height - 1) - Limit
    // If Edges(i, j) = 1 Then
    // EdgeMap(i, j) = 1
    // Travers(i, j)
    // VisitedMap(i, j) = 1
    // End If
    // Next
    // Next




    // Return
    // End Sub


    // End Module

  }
}