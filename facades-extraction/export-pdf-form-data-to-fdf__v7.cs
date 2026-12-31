// Export PDF Form Data to FDF using Aspose.Pdf.Facades.Form
//
// Demonstrates how to bind an interactive PDF form and export its data to an FDF file using the
// Aspose.Pdf.Facades.Form class.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormE.pdf";
        const string fdfPath = "FormE_form.fdf";

        // Verify the source PDF exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Form implements IDisposable – use a using block for deterministic cleanup
        using (var form = new Form())
        {
            // Bind the PDF that contains the interactive form
            form.BindPdf(pdfPath);

            // Export the form data to an FDF file – ExportFdf expects a Stream, not a file path
            using (FileStream fdfStream = new FileStream(fdfPath, FileMode.Create, FileAccess.Write))
            {
                form.ExportFdf(fdfStream);
            }

            Console.WriteLine($"FDF file generated at '{fdfPath}'.");
        }
    }
}
