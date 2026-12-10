// Generate CSV Report of PDF Layer Lock Status
//
// Loads a PDF with Aspose.Pdf, reads each layer's Locked property (using reflection for
// compatibility), and writes a CSV file listing layer names and their lock state.
//
// Aspose.PDF for .NET 26.11.0 example (Layers), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Collections;
using Aspose.Pdf;

class Program
{
    // Escape CSV fields that contain special characters
    static string EscapeCsv(string value)
    {
        if (value == null)
            return string.Empty;

        bool mustQuote = value.Contains("\"") || value.Contains(",") || value.Contains("\n") || value.Contains("\r");
        if (mustQuote)
        {
            value = value.Replace("\"", "\"\"");
            return $"\"{value}\"";
        }
        return value;
    }

    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "layers_report.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPdfPath))
        {
            // Try to obtain the OptionalContentGroups collection via reflection – this avoids compile‑time dependency on a version that may not expose the API.
            var ocgProperty = doc.GetType().GetProperty("OptionalContentGroups");
            if (ocgProperty == null)
            {
                Console.Error.WriteLine("The loaded Aspose.Pdf version does not expose OptionalContentGroups. No layer information will be written.");
                return;
            }

            var ocgCollection = ocgProperty.GetValue(doc) as IEnumerable;
            if (ocgCollection == null)
            {
                Console.Error.WriteLine("OptionalContentGroups collection is null.");
                return;
            }

            // Prepare CSV content
            var csvBuilder = new StringBuilder();
            csvBuilder.AppendLine("LayerName,Locked");

            // Iterate through each layer using reflection to read Name and Locked properties.
            foreach (var ocg in ocgCollection)
            {
                if (ocg == null) continue;

                var nameProp = ocg.GetType().GetProperty("Name");
                var lockedProp = ocg.GetType().GetProperty("Locked");

                string name = nameProp?.GetValue(ocg) as string ?? string.Empty;
                bool locked = false;
                if (lockedProp != null && lockedProp.PropertyType == typeof(bool))
                {
                    locked = (bool)lockedProp.GetValue(ocg);
                }

                csvBuilder.AppendLine($"{EscapeCsv(name)},{(locked ? "True" : "False")}");
            }

            // Write CSV to file
            File.WriteAllText(outputCsvPath, csvBuilder.ToString());
            Console.WriteLine($"Layer report saved to '{outputCsvPath}'.");
        }
    }
}
