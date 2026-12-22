// Export PDF Form Fields to XML
//
// Loads a PDF document, iterates through its form fields, and writes each field's FullName and
// Value into an XML file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms; // <-- required for Field and concrete form types

class Program
{
    static void Main()
    {
        // Input PDF containing form fields
        const string inputPdfPath = "input.pdf";
        // Output XML file that will hold FullName and Value of each field
        const string outputXmlPath = "form_fields.xml";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Prepare the root element for the XML document
            XElement root = new XElement("FormFields");

            // Get the collection of form fields. If the document has no form, use an empty array.
            // pdfDoc.Form may be null, and Form.Fields may also be null, so we guard both.
            Field[] fields = pdfDoc.Form?.Fields ?? new Field[0];

            // Iterate over each form field and add its FullName and Value to the XML
            foreach (Field field in fields)
            {
                // Some fields may have a null Value; handle gracefully
                string value = field.Value?.ToString() ?? string.Empty;

                // Create an XML element representing the field
                XElement fieldElement = new XElement("Field",
                    new XAttribute("FullName", field.FullName),
                    new XAttribute("Value", value));

                root.Add(fieldElement);
            }

            // Build the XDocument and save it to the specified path
            XDocument xmlDoc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
            xmlDoc.Save(outputXmlPath);
        }

        Console.WriteLine($"Form field data exported to '{outputXmlPath}'.");
    }
}
