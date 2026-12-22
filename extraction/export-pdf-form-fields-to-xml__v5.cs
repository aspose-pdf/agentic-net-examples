// Export PDF Form Fields to XML
//
// Loads a PDF document, iterates through all form fields, and writes each field's name and value
// into an XML file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using System.Xml.Linq;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormD.pdf";
        const string xmlPath = "FormD_fields.xml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Create the root element for the XML output
            XElement root = new XElement("FormFields");

            // Enumerate all form fields in the document
            foreach (Field field in doc.Form)
            {
                // Retrieve the field's full name and its current value
                string fieldName = field.FullName;
                string fieldValue = field.Value?.ToString() ?? string.Empty;

                // Create an XML element representing this field
                XElement fieldElement = new XElement("Field",
                    new XAttribute("Name", fieldName),
                    new XAttribute("Value", fieldValue));

                root.Add(fieldElement);
            }

            // Build the XDocument and save it to the specified XML file
            XDocument xmlDoc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
            xmlDoc.Save(xmlPath);
        }

        Console.WriteLine($"Form field data exported to '{xmlPath}'.");
    }
}