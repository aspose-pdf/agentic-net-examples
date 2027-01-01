// Create JavaScript Calculation Link with Rectangle in PDF
//
// Demonstrates loading a PDF, drawing a visible rectangle, attaching a JavaScript action that sums
// two form fields, and saving the modified document using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.12.0 example (Facades javascript), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfContentEditor works with System.Drawing types, not Aspose.Pdf types.
        var editor = new PdfContentEditor();
        editor.BindPdf(inputPath);

        // System.Drawing.Rectangle(x, y, width, height)
        // Width = upper‑right X - lower‑left X, Height = upper‑right Y - lower‑left Y
        var rect = new System.Drawing.Rectangle(100, 500, 200, 100);

        string js = "var f1 = this.getField('Field1').value; " +
                    "var f2 = this.getField('Field2').value; " +
                    "var sum = Number(f1) + Number(f2); " +
                    "this.getField('Result').value = sum;";

        // Optional: draw a visible rectangle so the link area is obvious.
        // CreateSquareCircle(rect, contents, color, square, page, borderWidth)
        editor.CreateSquareCircle(rect, "Calc", System.Drawing.Color.Black, true, 1, 2);

        // Attach the JavaScript action.
        // Signature: CreateJavaScriptLink(string code, System.Drawing.Rectangle rect, int page, System.Drawing.Color color)
        editor.CreateJavaScriptLink(js, rect, 1, System.Drawing.Color.Black);

        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
