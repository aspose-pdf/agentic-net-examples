// Export PDF Form Fields to XML
//
// Loads a PDF document, iterates through all form fields, extracts each field's name, type and
// value, and writes the collected data to an XML file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using System.Xml.Linq;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormA.pdf";
        const string xmlPath = "FormA_fields.xml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Root element for the output XML
            XElement root = new XElement("FormFields");

            // Enumerate all form fields in the document
            foreach (Field field in doc.Form)
            {
                // Field name (fallback to PartialName if FullName is null)
                string fieldName = field.FullName ?? field.PartialName ?? string.Empty;

                // Retrieve the field's value in a type‑specific way
                string fieldValue = GetFieldValue(field) ?? string.Empty;

                // Create an XML element representing the field
                XElement fieldElement = new XElement("Field",
                    new XAttribute("Name", fieldName),
                    new XAttribute("Type", field.GetType().Name),
                    new XAttribute("Value", fieldValue));

                root.Add(fieldElement);
            }

            // Save the XML document
            XDocument xmlDoc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
            xmlDoc.Save(xmlPath);
        }

        Console.WriteLine($"Form fields exported to '{xmlPath}'.");
    }

    // Helper method to extract the value from different field types
    static string GetFieldValue(Field field)
    {
        switch (field)
        {
            case TextBoxField txt:
                return txt.Value;
            case CheckboxField chk:
                return chk.Checked ? "true" : "false";
            case RadioButtonField rad:
                // Selected is an int (1‑based). Return the value only when something is selected.
                return rad.Selected > 0 ? rad.Value : string.Empty;
            case ListBoxField list:
                // SelectedItems is an int[]; convert each index to string.
                return list.SelectedItems != null
                    ? string.Join(",", list.SelectedItems.Select(i => i.ToString()))
                    : string.Empty;
            case ComboBoxField combo:
                return combo.Value;
            case SignatureField sig:
                return sig.Value?.ToString();
            default:
                // Generic fallback for fields that expose a Value property
                return field.Value?.ToString();
        }
    }
}
