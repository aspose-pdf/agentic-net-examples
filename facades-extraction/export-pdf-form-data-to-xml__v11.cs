// Export PDF Form Data to XML
//
// Demonstrates how to bind a PDF containing form fields using Aspose.Pdf.Facades.Form and export
// the form data to an XML file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormD.pdf";
        const string xmlPath = "FormD_form.xml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Form implements IDisposable; using ensures proper resource release
        using (Form form = new Form())
        {
            // Load the PDF that contains the form fields
            form.BindPdf(pdfPath);

            // Export the form data to an XML file via a stream (ExportXml expects Stream)
            using (FileStream xmlStream = new FileStream(xmlPath, FileMode.Create, FileAccess.Write))
            {
                form.ExportXml(xmlStream);
            }
        }

        Console.WriteLine($"Form data exported to '{xmlPath}'.");
    }
}
