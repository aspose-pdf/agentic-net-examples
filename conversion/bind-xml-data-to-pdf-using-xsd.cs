// Bind XML Data to PDF Template and Save
//
// Demonstrates loading a PDF template, binding XML data using an XSD schema, and saving the
// resulting PDF document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths to the PDF template, XML data, XML schema, and the output PDF
        const string pdfTemplatePath = "template.pdf";
        const string xmlPath = "data.xml";
        const string xsdPath = "schema.xsd";
        const string outputPath = "output.pdf";

        // Verify that all required files exist before proceeding
        if (!File.Exists(pdfTemplatePath))
        {
            Console.Error.WriteLine($"Template PDF not found: {pdfTemplatePath}");
            return;
        }
        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }
        if (!File.Exists(xsdPath))
        {
            Console.Error.WriteLine($"XSD file not found: {xsdPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(pdfTemplatePath))
            {
                // Bind the XML data to the PDF using the provided XML schema
                // NOTE: The correct method name is BindXml (case‑sensitive), not BindXML.
                pdfDoc.BindXml(xmlPath, xsdPath);

                // Save the resulting PDF to the specified output path
                pdfDoc.Save(outputPath);
            }

            Console.WriteLine($"PDF successfully saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
