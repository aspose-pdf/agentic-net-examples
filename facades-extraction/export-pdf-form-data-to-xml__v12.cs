// Export PDF Form Data to XML using Aspose.Pdf Form Facade
//
// Demonstrates how to bind a PDF containing AcroForm fields with Aspose.Pdf.Facades.Form and export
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
        const string inputPdf = "FormE.pdf";
        const string outputXml = "FormE_form.xml";

        // Verify the source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Source file not found: {inputPdf}");
            return;
        }

        // Form facade handles AcroForm operations. It implements IDisposable.
        using (Form form = new Form())
        {
            // Bind the PDF containing the form fields
            form.BindPdf(inputPdf);

            // Export the form data to an XML file – ExportXml expects a Stream.
            using (FileStream xmlStream = File.Create(outputXml))
            {
                form.ExportXml(xmlStream);
            }
        }

        Console.WriteLine($"Form data exported successfully to '{outputXml}'.");
    }
}
