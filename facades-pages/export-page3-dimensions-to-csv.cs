// Export Page 3 Dimensions to CSV using PdfPageEditor
//
// Demonstrates loading a PDF with PdfPageEditor, retrieving the size of page 3, and writing the
// width and height (in points) to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf; // for PageSize

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "page3_dimensions.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // PdfPageEditor may implement IDisposable in newer versions.
        PdfPageEditor pageEditor = new PdfPageEditor();

        try
        {
            // Load the PDF document.
            pageEditor.BindPdf(inputPdfPath);

            // GetPageSize returns Aspose.Pdf.PageSize, not System.Drawing.SizeF.
            PageSize pageSize = pageEditor.GetPageSize(3); // width & height are in points

            // Export width and height to a CSV file.
            using (StreamWriter writer = new StreamWriter(outputCsvPath, false))
            {
                writer.WriteLine("PageNumber,WidthPoints,HeightPoints");
                writer.WriteLine($"3,{pageSize.Width},{pageSize.Height}");
            }

            Console.WriteLine($"Page 3 dimensions saved to '{outputCsvPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            // Safely dispose if the type implements IDisposable.
            if (pageEditor is IDisposable disposable)
                disposable.Dispose();
        }
    }
}