// Export PDF Form Fields to XML
//
// Loads a PDF document, enumerates all form fields, and writes each field's name, type, and value
// to an XML file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "FormH.pdf";
        const string outputXml = "FormH_fields.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                var form = doc.Form;
                if (form == null || form.Fields == null)
                {
                    Console.WriteLine("No form fields found in the document.");
                }
                else
                {
                    // Enumerate all form fields and output basic info to the console
                    foreach (Field field in form.Fields)
                    {
                        string name = field.FullName ?? field.Name;
                        string value = field.Value?.ToString() ?? string.Empty;
                        Console.WriteLine($"Field Name: {name}, Type: {field.GetType().Name}, Value: {value}");
                    }

                    // Manually build an XML representation of the form fields
                    var root = new XElement("Fields");
                    foreach (Field field in form.Fields)
                    {
                        var fieldElement = new XElement("Field",
                            new XAttribute("Name", field.FullName ?? field.Name),
                            new XAttribute("Type", field.GetType().Name),
                            new XElement("Value", field.Value?.ToString() ?? string.Empty)
                        );
                        root.Add(fieldElement);
                    }

                    var xmlDocument = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
                    xmlDocument.Save(outputXml);
                    Console.WriteLine($"Form fields exported to '{outputXml}'.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
