// Export PDF Form Fields to XML
//
// Demonstrates how to bind a PDF containing form fields using Aspose.Pdf.Facades.Form and export
// those fields to an XML file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormA.pdf";
        const string xmlPath = "FormA_form.xml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Form implements IDisposable, so wrap it in a using block
        using (Form form = new Form())
        {
            // Bind the PDF that contains the form fields
            form.BindPdf(pdfPath);

            // Export the form fields to an XML file – ExportXml expects a Stream
            using (FileStream xmlStream = File.Create(xmlPath))
            {
                form.ExportXml(xmlStream);
            }
        }

        Console.WriteLine($"Form exported to XML: {xmlPath}");
    }
}
