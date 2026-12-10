// Import AcroForm Data from XML into PDF
//
// Demonstrates loading an XML file, mapping its field values to matching AcroForm fields in a PDF,
// and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string xmlData = "data.xml";
        const string outputPdf = "imported_xml.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(xmlData))
        {
            Console.Error.WriteLine($"XML data file not found: {xmlData}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // -----------------------------------------------------------------
                // Import AcroForm field values from the XML file.
                // Expected XML format:
                //   <fields>
                //       <field name="FieldName"><value>Some value</value></field>
                //       ...
                //   </fields>
                // -----------------------------------------------------------------
                XDocument xdoc = XDocument.Load(xmlData);
                foreach (var fieldElem in xdoc.Descendants("field"))
                {
                    var nameAttr = fieldElem.Attribute("name");
                    if (nameAttr == null) continue; // skip malformed entries
                    string fieldName = nameAttr.Value;
                    string value = fieldElem.Element("value")?.Value ?? string.Empty;

                    if (!doc.Form.HasField(fieldName)) continue;

                    var field = doc.Form[fieldName];
                    switch (field)
                    {
                        case TextBoxField txt:
                            txt.Value = value;
                            break;
                        case CheckboxField chk:
                            chk.Checked = value.Equals("true", StringComparison.OrdinalIgnoreCase) || value == "1";
                            break;
                        case RadioButtonField rad:
                            // Find the option whose export value or display name matches the supplied value
                            foreach (Option opt in rad.Options)
                            {
                                if (opt.Name == value || opt.Value == value)
                                {
                                    rad.Selected = opt.Index; // 1‑based index
                                    break;
                                }
                            }
                            break;
                        case ListBoxField list:
                            // Value can be a single 1‑based index or a comma‑separated list for multi‑select
                            if (!string.IsNullOrEmpty(value))
                            {
                                var parts = value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                                int[] selected = new int[parts.Length];
                                for (int i = 0; i < parts.Length; i++)
                                {
                                    if (int.TryParse(parts[i].Trim(), out int idx))
                                        selected[i] = idx; // keep 1‑based index
                                }
                                list.SelectedItems = selected;
                            }
                            break;
                        case ComboBoxField combo:
                            // ComboBox also uses SelectedItems (int[]). If the XML supplies an index, use it; otherwise set the display value.
                            if (int.TryParse(value, out int comboIdx))
                                combo.SelectedItems = new[] { comboIdx };
                            else
                                combo.Value = value;
                            break;
                        // Add handling for other field types as required.
                    }
                }

                // Save the modified PDF
                doc.Save(outputPdf);
            }

            Console.WriteLine($"AcroForm data imported and saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
