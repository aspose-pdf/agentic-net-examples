// Load FormF.pdf, enumerate Document.Form fields, and export all field data to FormF_fields.xml.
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
        const string pdfPath = "FormF.pdf";
        const string xmlPath = "FormF_fields.xml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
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
                // Retrieve a readable name for the field
                string fieldName = field.FullName ?? field.PartialName ?? string.Empty;
                string fieldValue = string.Empty;

                // Extract the field value based on its concrete type
                switch (field)
                {
                    case TextBoxField txt:
                        fieldValue = txt.Value;
                        break;
                    case CheckboxField chk:
                        fieldValue = chk.Checked ? "true" : "false";
                        break;
                    case RadioButtonField rad:
                        // RadioButtonField stores the selected option as a 1‑based index.
                        // Convert it to the option name if a selection exists.
                        if (rad.Selected > 0 && rad.Options != null && rad.Options.Count >= rad.Selected)
                        {
                            fieldValue = rad.Options[rad.Selected - 1].Name ?? string.Empty;
                        }
                        else
                        {
                            fieldValue = string.Empty;
                        }
                        break;
                    case ListBoxField list:
                        // SelectedItems returns an array of 1‑based indices.
                        if (list.SelectedItems != null && list.Options != null)
                        {
                            var selectedNames = new System.Collections.Generic.List<string>();
                            foreach (int idx in list.SelectedItems)
                            {
                                // idx is 1‑based
                                if (idx > 0 && idx <= list.Options.Count)
                                    selectedNames.Add(list.Options[idx - 1].Name ?? idx.ToString());
                            }
                            fieldValue = string.Join(",", selectedNames);
                        }
                        else
                        {
                            fieldValue = string.Empty;
                        }
                        break;
                    case ComboBoxField combo:
                        // ComboBoxField.Selected is a 1‑based index similar to ListBoxField.
                        if (combo.Selected > 0 && combo.Options != null && combo.Options.Count >= combo.Selected)
                        {
                            fieldValue = combo.Options[combo.Selected - 1].Name ?? string.Empty;
                        }
                        else
                        {
                            fieldValue = string.Empty;
                        }
                        break;
                    case SignatureField sig:
                        fieldValue = sig.Signature?.ToString() ?? string.Empty;
                        break;
                    default:
                        // Fallback for any other field types
                        fieldValue = field.ToString();
                        break;
                }

                // Create an XML element representing the field
                XElement fieldElement = new XElement("Field",
                    new XAttribute("Name", fieldName),
                    new XAttribute("Type", field.GetType().Name),
                    new XAttribute("Value", fieldValue));

                root.Add(fieldElement);
            }

            // Save the collected field data to an XML file
            XDocument xmlDoc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
            xmlDoc.Save(xmlPath);
        }

        Console.WriteLine($"Form field data exported to '{xmlPath}'.");
    }
}
