// Load FormB.pdf, enumerate Document.Form fields, and export all field data to FormB_fields.xml.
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
        const string pdfPath = "FormB.pdf";
        const string xmlPath = "FormB_fields.xml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(pdfPath))
            {
                // Create root XML element for all fields
                XElement root = new XElement("FormFields");

                // Enumerate each form field in the PDF
                foreach (Field field in doc.Form)
                {
                    string fieldName = field.FullName ?? field.Name;
                    string fieldType = field.GetType().Name;
                    string fieldValue = GetFieldValue(field, doc) ?? string.Empty;

                    XElement fieldElement = new XElement("Field",
                        new XAttribute("Name", fieldName),
                        new XAttribute("Type", fieldType),
                        new XAttribute("Value", fieldValue));

                    root.Add(fieldElement);
                }

                // Save the collected data as XML
                XDocument xmlDoc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
                xmlDoc.Save(xmlPath);
                Console.WriteLine($"Form field data exported to '{xmlPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    // Extracts the value from known field types
    static string? GetFieldValue(Field field, Document doc)
    {
        switch (field)
        {
            case TextBoxField txt:
                return txt.Value;
            case CheckboxField chk:
                return chk.Checked ? "true" : "false";
            case RadioButtonOptionField opt:
                // RadioButtonOptionField itself has no Checked property.
                // Retrieve the parent RadioButtonField (the group) via the form collection.
                // The group's name is the same as the option's FullName.
                if (doc.Form[opt.FullName] is RadioButtonField group && group.Selected > 0)
                {
                    // Options are 1‑based indexed via Selected.
                    var selectedOption = group.Options[group.Selected - 1];
                    return selectedOption?.Name ?? string.Empty;
                }
                return string.Empty;
            case ListBoxField list:
                return string.Join(",", list.SelectedItems);
            case ComboBoxField combo:
                // ComboBoxField uses Selected (1‑based) to indicate the chosen option.
                if (combo.Selected > 0 && combo.Options.Count >= combo.Selected)
                {
                    var sel = combo.Options[combo.Selected - 1];
                    return sel?.Name ?? string.Empty;
                }
                return combo.Value ?? string.Empty;
            case SignatureField sig:
                return sig.Signature != null ? "Signed" : "Unsigned";
            default:
                return null;
        }
    }
}
