// Convert XML Form Data to FDF Using Form Facade
//
// Demonstrates how to load a PDF form, import XML form data into it, and export the populated data
// as an FDF file using Aspose.Pdf's Form facade.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "template.pdf"; // PDF form template required for conversion
        const string xmlPath = "formdata.xml";
        const string fdfPath = "output.fdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF template not found: {pdfPath}");
            return;
        }
        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        try
        {
            // Load the PDF document that contains the form fields.
            Document pdfDoc = new Document(pdfPath);

            // The Form facade works with a Document (or a stream) and provides XML/FDF import/export.
            using (Form formFacade = new Form(pdfDoc))
            {
                // Import the XML data into the PDF form.
                using (FileStream xmlStream = File.OpenRead(xmlPath))
                {
                    formFacade.ImportXml(xmlStream);
                }

                // Export the populated form data to an FDF file.
                using (FileStream fdfStream = File.Create(fdfPath))
                {
                    formFacade.ExportFdf(fdfStream);
                }
            }

            Console.WriteLine($"FDF file successfully created at '{fdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
