// Extract Numeric Form Field Values to CSV
//
// Loads a PDF, iterates over all form fields, selects those whose value contains numeric
// characters, and writes the field names and values to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "numeric_fields.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Prepare a StringBuilder to accumulate CSV lines
            StringBuilder csvBuilder = new StringBuilder();
            // Write CSV header
            csvBuilder.AppendLine("FieldName,FieldValue");

            // Iterate over all form fields in the document – use the concrete collection
            foreach (var field in pdfDoc.Form.Fields)
            {
                // Resolve the textual representation of the field's value depending on its concrete type
                string value = string.Empty;
                switch (field)
                {
                    // NumberField derives from TextBoxField, so it must be checked *before* TextBoxField
                    case NumberField nf:
                        value = nf.Value?.ToString() ?? string.Empty;
                        break;
                    case TextBoxField tb:
                        value = tb.Value?.ToString() ?? string.Empty;
                        break;
                    case ComboBoxField cbx:
                        value = cbx.Value?.ToString() ?? string.Empty;
                        break;
                    case ListBoxField lbx:
                        // ListBox can have multiple selected items – join them with a semicolon
                        value = lbx.SelectedItems != null ? string.Join(";", lbx.SelectedItems) : string.Empty;
                        break;
                    case CheckboxField chk:
                        value = chk.Checked ? "true" : "false";
                        break;
                    case RadioButtonField rbf:
                        // RadioButton stores the selected option index (1‑based). Convert to string.
                        value = rbf.Selected > 0 ? rbf.Selected.ToString() : string.Empty;
                        break;
                    // Add other concrete field types here if needed
                    default:
                        // For any other field types attempt a generic Value property via dynamic (most have it)
                        try
                        {
                            dynamic dyn = field;
                            value = dyn.Value?.ToString() ?? string.Empty;
                        }
                        catch { /* ignore – leave value empty */ }
                        break;
                }

                // Check if the value contains any numeric characters (0‑9)
                if (Regex.IsMatch(value, @"\d"))
                {
                    // Escape double quotes in the value and enclose it in quotes if needed
                    string escapedValue = value.Replace("\"", "\"\"");
                    if (escapedValue.Contains(",") || escapedValue.Contains("\""))
                        escapedValue = $"\"{escapedValue}\"";

                    // Append a CSV line with field full name and its value
                    csvBuilder.AppendLine($"{field.FullName},{escapedValue}");
                }
            }

            // Write the CSV content to the output file
            File.WriteAllText(outputCsvPath, csvBuilder.ToString(), Encoding.UTF8);
        }

        Console.WriteLine($"CSV file created: {outputCsvPath}");
    }
}
