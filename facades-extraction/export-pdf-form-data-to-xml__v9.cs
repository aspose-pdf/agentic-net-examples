// Export PDF Form Data to XML
//
// Shows how to bind a PDF that contains an interactive form and export the form fields to an XML
// file using Aspose.Pdf.Facades.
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
        const string xmlPath = "FormB_form.xml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Form implements IDisposable, so wrap it in a using block.
            using (Form form = new Form())
            {
                // Bind the PDF that contains the interactive form.
                form.BindPdf(pdfPath);

                // ExportXml expects a Stream, not a file path.
                // Create a FileStream for the output XML file and pass it to ExportXml.
                using (FileStream xmlStream = new FileStream(xmlPath, FileMode.Create, FileAccess.Write))
                {
                    form.ExportXml(xmlStream);
                }
            }

            Console.WriteLine($"Form data exported to '{xmlPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
