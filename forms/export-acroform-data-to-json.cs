// Export AcroForm Data from PDF to JSON
//
// Shows how to read AcroForm fields from a PDF with Aspose.Pdf and write the collected values to a
// formatted JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Forms; // Required for form field types

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "exported.json";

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
                var formData = new Dictionary<string, object>();

                // Iterate over all AcroForm fields
                foreach (var field in doc.Form.Fields)
                {
                    string name = field.FullName ?? field.Name;

                    switch (field)
                    {
                        case CheckboxField cb:
                            formData[name] = cb.Checked;
                            break;
                        case RadioButtonField rb:
                            // RadioButtonField stores the selected option index (1‑based).
                            // Convert it to the option's export value if a selection exists.
                            if (rb.Selected > 0 && rb.Options != null && rb.Selected <= rb.Options.Count)
                                formData[name] = rb.Options[rb.Selected - 1].Value;
                            else
                                formData[name] = null;
                            break;
                        case ListBoxField lb:
                            var selectedList = new List<string>();
                            if (lb.SelectedItems != null)
                            {
                                foreach (int idx in lb.SelectedItems)
                                {
                                    // SelectedItems are 1‑based indices into the Options collection
                                    if (idx > 0 && idx <= lb.Options.Count)
                                    {
                                        var opt = lb.Options[idx - 1];
                                        selectedList.Add(opt.Value);
                                    }
                                }
                            }
                            formData[name] = selectedList;
                            break;
                        case ComboBoxField cbx:
                            // The currently selected value is exposed via the Value property
                            formData[name] = cbx.Value;
                            break;
                        case TextBoxField tb:
                            formData[name] = tb.Value;
                            break;
                        case SignatureField sf:
                            formData[name] = sf.Signature?.ToString();
                            break;
                        default:
                            // Fallback for any other field types
                            formData[name] = field.Value?.ToString();
                            break;
                    }
                }

                // Serialize the dictionary to pretty‑printed JSON
                string json = JsonSerializer.Serialize(formData, new JsonSerializerOptions { WriteIndented = true });

                // Write JSON to the output file
                File.WriteAllText(outputPath, json);
                Console.WriteLine($"Form data exported to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
