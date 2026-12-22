// Load FormE.pdf, enumerate Document.Form fields, and export all field data to FormE_fields.xml.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormE.pdf";
        const string xmlPath = "FormE_fields.xml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Ensure the document contains a form with at least one field
            if (doc.Form == null || doc.Form.Fields == null || !doc.Form.Fields.Any())
            {
                Console.WriteLine("No form fields found in the document.");
                return;
            }

            // Create the root element for the XML output
            XDocument xmlDoc = new XDocument(new XElement("Fields"));

            // Enumerate all form fields
            foreach (Field field in doc.Form.Fields)
            {
                // Field name (PartialName is the identifier used by Aspose)
                string fieldName = field?.PartialName ?? string.Empty;

                // Retrieve a textual representation of the field value.
                // Not all concrete field types expose a "Value" property, so we use reflection as a fallback.
                string fieldValue = string.Empty;
                var valueProp = field?.GetType().GetProperty("Value");
                if (valueProp != null)
                {
                    var val = valueProp.GetValue(field);
                    fieldValue = val?.ToString() ?? string.Empty;
                }
                else if (field is CheckboxField cb)
                {
                    fieldValue = cb.Checked ? "True" : "False";
                }
                else if (field is RadioButtonField rb)
                {
                    fieldValue = rb.Selected > 0 ? rb.Selected.ToString() : string.Empty;
                }
                // Add more concrete type handling here if needed.

                // Add a <Field> element with Name and Value attributes
                XElement fieldElement = new XElement("Field",
                    new XAttribute("Name", fieldName),
                    new XAttribute("Value", fieldValue));

                xmlDoc.Root.Add(fieldElement);
            }

            // Save the XML document to the specified path
            xmlDoc.Save(xmlPath);
            Console.WriteLine($"Form field data exported to '{xmlPath}'.");
        }
    }
}
