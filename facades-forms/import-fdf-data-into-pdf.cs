// Import FDF Data into PDF Using Aspose.Pdf.Facades.Form
//
// Shows how to bind a PDF document, import form field values from an FDF file, and save the updated
// PDF using the Aspose.Pdf.Facades.Form class.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";   // PDF with form fields
        const string fdfPath = "data.fdf";    // FDF containing form data
        const string outputPath = "output.pdf"; // Resulting PDF with populated fields

        // Verify input files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(fdfPath))
        {
            Console.Error.WriteLine($"FDF not found: {fdfPath}");
            return;
        }

        // Form implements IDisposable, so use a using block.
        using (Form form = new Form())
        {
            try
            {
                // Bind the PDF document to the Form object (stream overload)
                using (FileStream pdfStream = File.OpenRead(pdfPath))
                {
                    form.BindPdf(pdfStream);
                }

                // Import form data from the FDF file (stream overload)
                using (FileStream fdfStream = File.OpenRead(fdfPath))
                {
                    form.ImportFdf(fdfStream);
                }

                // Save the updated PDF
                form.Save(outputPath);

                Console.WriteLine($"Form data imported and saved to '{outputPath}'.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
