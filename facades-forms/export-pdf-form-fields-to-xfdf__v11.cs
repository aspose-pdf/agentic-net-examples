// Export PDF Form Fields to XFDF
//
// Demonstrates how to bind a PDF containing form fields using Aspose.Pdf.Facades.Form and export
// those fields to an XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "XFDFSample.pdf";
        const string xfdfPath = "DataExport.xfdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Form implements IDisposable; using ensures proper cleanup
        using (Form form = new Form())
        {
            // Bind the PDF document containing the form fields
            form.BindPdf(pdfPath);

            // Export all form fields to an XFDF file – ExportXfdf expects a Stream
            using (FileStream fs = new FileStream(xfdfPath, FileMode.Create, FileAccess.Write))
            {
                form.ExportXfdf(fs);
            }
            // No explicit Close() needed; Dispose() is called by the using block
        }

        Console.WriteLine($"Form fields exported to '{xfdfPath}'.");
    }
}
