// Extract Trim Box Dimensions from PDF Page
//
// Demonstrates how to load a PDF with PdfPageEditor, retrieve the Trim box size of the first page,
// and write the width and height to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string csvPath = "trim_box_dimensions.csv";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // PdfPageEditor implements IDisposable, so wrap it in a using block.
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            // Load the PDF document.
            editor.BindPdf(pdfPath);

            // Retrieve the Trim box of page 1.
            // GetPageBoxSize(int page, string pageBoxName) returns a System.Drawing.Rectangle.
            Rectangle trimBox = editor.GetPageBoxSize(1, "trim");

            // Calculate width and height.
            double width  = trimBox.Width;   // or trimBox.Right - trimBox.Left
            double height = trimBox.Height;  // or trimBox.Bottom - trimBox.Top

            // Write dimensions to a CSV file.
            // CSV format: PageNumber,BoxType,Width,Height
            using (StreamWriter writer = new StreamWriter(csvPath, false))
            {
                writer.WriteLine("PageNumber,BoxType,Width,Height");
                writer.WriteLine($"1,Trim,{width},{height}");
            }

            Console.WriteLine($"Trim box dimensions written to '{csvPath}'.");
        }
    }
}
