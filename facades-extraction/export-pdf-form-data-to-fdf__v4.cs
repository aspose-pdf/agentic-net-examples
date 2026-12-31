// Export PDF Form to FDF using Aspose.Pdf.Facades
//
// Demonstrates how to bind a PDF containing form fields with Aspose.Pdf.Facades.Form and export the
// form data to an FDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormB.pdf";
        const string fdfPath = "FormB_form.fdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Form implements IDisposable, so wrap it in a using block.
        using (var form = new Form())
        {
            // Bind the PDF that contains the form fields.
            form.BindPdf(pdfPath);

            // ExportFdf expects a Stream, not a file path.
            using (var fdfStream = new FileStream(fdfPath, FileMode.Create, FileAccess.Write))
            {
                form.ExportFdf(fdfStream);
            }
        }

        Console.WriteLine($"FDF exported to '{fdfPath}'.");
    }
}
