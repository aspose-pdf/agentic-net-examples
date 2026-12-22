// Export PDF Form Fields to XML
//
// Loads a PDF document, iterates through all form fields, and writes each field's name, type, and
// value into an XML file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms; // required for Field and concrete form field types

class Program
{
    static void Main()
    {
        const string pdfPath = "FormG.pdf";
        const string xmlPath = "FormG_fields.xml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(pdfPath))
            {
                // Create the root element for the XML document
                XDocument xmlDoc = new XDocument(new XElement("FormFields"));

                // Enumerate all form fields in the PDF
                foreach (Field field in doc.Form)
                {
                    // Retrieve basic information about the field
                    string fieldName = field.Name ?? string.Empty;
                    string fieldType = field.GetType().Name;
                    // Most concrete field types expose a Value property; use ToString() safely
                    string fieldValue = field.Value?.ToString() ?? string.Empty;

                    // Build an XML element for the current field
                    XElement fieldElement = new XElement("Field",
                        new XAttribute("name", fieldName),
                        new XAttribute("type", fieldType),
                        fieldValue);

                    // Add the field element to the root
                    xmlDoc.Root.Add(fieldElement);
                }

                // Save the XML document to the specified path
                xmlDoc.Save(xmlPath);
                Console.WriteLine($"Form field data exported to '{xmlPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
