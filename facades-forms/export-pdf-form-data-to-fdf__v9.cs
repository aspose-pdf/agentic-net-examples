// Export PDF Form Data to FDF using Aspose.Pdf.Facades
//
// Shows how to bind a PDF that contains a form and export its field values to an FDF file using the
// Form class from Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";   // PDF containing a form
        const string outputFdfPath = "formData.fdf"; // Destination FDF file

        // Verify input file exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Form class implements IDisposable, so wrap it in a using block for deterministic cleanup
        using (Aspose.Pdf.Facades.Form form = new Aspose.Pdf.Facades.Form())
        {
            // Bind the PDF document that contains the form fields (expects a Stream)
            using (FileStream pdfStream = File.OpenRead(inputPdfPath))
            {
                form.BindPdf(pdfStream);
            }

            // Export the current form data to an FDF file (expects a Stream)
            using (FileStream fdfStream = File.Create(outputFdfPath))
            {
                form.ExportFdf(fdfStream);
            }
        }

        Console.WriteLine($"Form data exported to '{outputFdfPath}'.");
    }
}
