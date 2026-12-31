// Export PDF Form Data to XML using Aspose.Pdf.Facades.Form
//
// Demonstrates how to bind a PDF containing form fields with Aspose.Pdf.Facades.Form and export the
// form data to an XML file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "FormC.pdf";
        const string outputXml = "FormC_form.xml";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Use a using‑statement to ensure the Form object is disposed correctly.
        using (Form form = new Form())
        {
            // Bind the PDF that contains the form fields.
            form.BindPdf(inputPdf);

            // ExportXml expects a Stream, not a file path.
            using (FileStream xmlStream = File.Create(outputXml))
            {
                form.ExportXml(xmlStream);
            }

            // Explicit Close is optional because Dispose will be called, but kept for clarity.
            form.Close();
        }

        Console.WriteLine($"Form data exported to '{outputXml}'.");
    }
}
