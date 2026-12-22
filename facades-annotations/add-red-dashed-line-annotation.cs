// Add Red Dashed Line Annotation to PDF Page
//
// Demonstrates loading a PDF with PdfContentEditor, creating a red dashed line annotation on page
// 2, and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations;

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

        // Bind the PDF with PdfContentEditor.
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(inputPath);

        // Get the target page (pages are 1‑based).
        Page page2 = editor.Document.Pages[2];

        // Define the annotation rectangle (llx, lly, urx, ury).
        Rectangle rect = new Rectangle(100, 500, 300, 500);

        // Create the line annotation. The constructor needs the page, rectangle,
        // and the start/end points.
        LineAnnotation line = new LineAnnotation(
            page2,
            rect,
            new Point(100, 500),   // start point
            new Point(300, 500)    // end point
        );

        // Set visual appearance – red colour, 2 pt thickness, dashed pattern.
        line.Color = Aspose.Pdf.Color.Red;
        line.Border = new Border(line)
        {
            Width = 2,
            Style = BorderStyle.Dashed // use BorderStyle instead of non‑existent Dash class
        };

        // Add the annotation to page 2 via the editor's underlying Document.
        editor.Document.Pages[2].Annotations.Add(line);

        // Save and close.
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Line annotation added and saved to '{outputPath}'.");
    }
}
