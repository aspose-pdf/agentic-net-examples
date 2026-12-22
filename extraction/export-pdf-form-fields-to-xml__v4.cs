// Load FormC.pdf, enumerate Document.Form fields, and export all field data to FormC_fields.xml.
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
        const string inputPath = "FormC.pdf";
        const string outputPath = "FormC_fields.xml";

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
                // Create the root XML element
                XElement root = new XElement("FormFields");

                // Enumerate all form fields in the document
                foreach (Field field in doc.Form)
                {
                    // Identify the concrete field type
                    string fieldType = field.GetType().Name;

                    // Common identifier for the field
                    string name = field.PartialName ?? string.Empty;

                    // Extract the field's value based on its specific type
                    string value = string.Empty;
                    switch (field)
                    {
                        case TextBoxField txt:
                            value = txt.Value;
                            break;
                        case CheckboxField chk:
                            value = chk.Checked ? "true" : "false";
                            break;
                        case RadioButtonField rbf:
                            // RadioButtonField stores the selected option index (1‑based)
                            if (rbf.Selected > 0 && rbf.Options != null && rbf.Options.Count >= rbf.Selected)
                            {
                                var opt = rbf.Options[rbf.Selected - 1];
                                // Option.Name holds the export value; fallback to empty string
                                value = opt?.Name ?? string.Empty;
                            }
                            else
                            {
                                value = string.Empty;
                            }
                            break;
                        case ListBoxField lst:
                            // SelectedItems returns an array of selected indices (1‑based)
                            if (lst.SelectedItems != null && lst.SelectedItems.Length > 0)
                            {
                                // Convert each selected index to the corresponding option's name
                                var selectedNames = lst.SelectedItems
                                    .Select(idx => (idx > 0 && lst.Options != null && lst.Options.Count >= idx) ? lst.Options[idx - 1].Name : string.Empty)
                                    .Where(n => !string.IsNullOrEmpty(n));
                                value = string.Join(",", selectedNames);
                            }
                            break;
                        case ComboBoxField cmb:
                            value = cmb.Value;
                            break;
                        case SignatureField sig:
                            value = sig.Signature != null ? "Signed" : "Unsigned";
                            break;
                        default:
                            // Fallback: try to read a generic 'Value' property if it exists
                            var prop = field.GetType().GetProperty("Value");
                            if (prop != null)
                                value = prop.GetValue(field)?.ToString() ?? string.Empty;
                            break;
                    }

                    // Build an XML element for the current field
                    XElement fieldElement = new XElement("Field",
                        new XAttribute("Name", name),
                        new XAttribute("Type", fieldType),
                        new XAttribute("Value", value));

                    root.Add(fieldElement);
                }

                // Save the collected field data to an XML file
                XDocument xmlDoc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
                xmlDoc.Save(outputPath);
            }

            Console.WriteLine($"Form field data exported to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
