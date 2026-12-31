// Export PDF Form Data to XFDF
//
// Demonstrates how to bind a PDF containing form fields using Aspose.Pdf.Facades.Form and export
// the form data to an XFDF file.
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
        const string xfdfPath = "FormF_form.xfdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {pdfPath}");
            return;
        }

        // Form implements IDisposable; wrap it in a using block for deterministic cleanup
        using (Form form = new Form())
        {
            // Bind the PDF that contains the form fields
            form.BindPdf(pdfPath);

            // Export the form data to XFDF format – ExportXfdf expects a Stream, not a file path
            using (FileStream xfdfStream = new FileStream(xfdfPath, FileMode.Create, FileAccess.Write))
            {
                form.ExportXfdf(xfdfStream);
            }
        }

        Console.WriteLine($"XFDF exported to '{xfdfPath}'.");
    }
}
