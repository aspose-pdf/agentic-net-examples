// Export PDF Form Data to FDF using Aspose.Pdf.Facades.Form
//
// Demonstrates how to bind a PDF containing interactive form fields and export its data to an FDF
// file using the Aspose.Pdf.Facades.Form class.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormF.pdf";
        const string fdfPath = "FormF_form.fdf";

        // Verify the source PDF exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Form implements IDisposable, use a using block and fully qualify to avoid ambiguity
        using (Aspose.Pdf.Facades.Form form = new Aspose.Pdf.Facades.Form())
        {
            // Bind the PDF that contains the interactive form fields
            form.BindPdf(pdfPath);

            // Export the form data to an FDF file – ExportFdf expects a Stream, not a file path
            using (FileStream fdfStream = new FileStream(fdfPath, FileMode.Create, FileAccess.Write))
            {
                form.ExportFdf(fdfStream);
            }
        }

        Console.WriteLine($"FDF file generated at: {fdfPath}");
    }
}
