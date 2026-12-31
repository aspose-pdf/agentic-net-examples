// Export PDF Form Data to XML (XDP)
//
// Demonstrates extracting form data from a PDF and saving it as an XML (XDP) file using
// Aspose.Pdf's Form facade, creating a subdirectory and writing with FileMode.Create.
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
        const string inputPdfPath = "input.pdf";
        const string outputDirectory = "FormDataXml";
        const string outputFileName = "formdata.xml";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Ensure the destination sub‑directory exists
        Directory.CreateDirectory(outputDirectory);
        string outputPath = Path.Combine(outputDirectory, outputFileName);

        // Open a FileStream with FileMode.Create for the destination XML
        using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // The modern API uses the Form facade for XML (XDP) export.
            // It can be bound directly to a PDF file path.
            using (Form formFacade = new Form())
            {
                formFacade.BindPdf(inputPdfPath);          // bind source PDF
                formFacade.ExportXml(outputStream);        // export form data as XML (XDP)
                formFacade.Close();                        // release resources (optional, Dispose will also close)
            }
        }

        Console.WriteLine($"Form data XML saved to '{outputPath}'.");
    }
}
