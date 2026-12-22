// Add Line Annotation to PDF Using PdfContentEditor
//
// Shows how to load a PDF with PdfContentEditor, create a default line annotation on the first
// page, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Facades; // <-- PdfContentEditor lives in this namespace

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

        // PdfContentEditor implements IDisposable, so wrap it in a using block.
        using (PdfContentEditor editor = new PdfContentEditor())
        {
            // Bind the source PDF document.
            editor.BindPdf(inputPath);

            // Get the first page from the underlying Document.
            Page page = editor.Document.Pages[1];

            // Define a rectangle that will contain the line annotation (coordinates in points).
            // The rectangle should enclose the line; here we use the same points as the line ends.
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 700);

            // Create a line annotation. The constructor requires the page, the rectangle,
            // and the start/end points of the line.
            LineAnnotation line = new LineAnnotation(
                page,
                rect,
                new Aspose.Pdf.Point(100, 500),   // start point
                new Aspose.Pdf.Point(300, 700)    // end point
            );

            // Add the annotation to the page's annotation collection.
            page.Annotations.Add(line);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Line annotation added and saved to '{outputPath}'.");
    }
}
