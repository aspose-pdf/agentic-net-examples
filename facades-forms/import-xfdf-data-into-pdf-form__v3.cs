// Import XFDF Data into PDF Form using Aspose.Pdf.Facades.Form
//
// Demonstrates how to bind a PDF document, import form field values from an XFDF file, and save the
// populated PDF using the Aspose.Pdf.Facades.Form class.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";   // source PDF with form fields
        const string xfdfPath = "data.xfdf"; // XFDF file containing form data
        const string outputPath = "filled_output.pdf";

        // Verify input files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(xfdfPath))
        {
            Console.Error.WriteLine($"XFDF not found: {xfdfPath}");
            return;
        }

        try
        {
            // Form is a Facades class; it does NOT implement IDisposable, so no using block is required for it.
            var form = new Aspose.Pdf.Facades.Form();

            // Bind the PDF document directly via the file path (simpler overload).
            form.BindPdf(pdfPath);

            // Import form field values from the XFDF file – the overload expects a Stream, so open the file.
            using (FileStream xfdfStream = new FileStream(xfdfPath, FileMode.Open, FileAccess.Read))
            {
                form.ImportXfdf(xfdfStream);
            }

            // Save the resulting PDF with populated form fields.
            form.Save(outputPath);

            Console.WriteLine($"Form data imported and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
