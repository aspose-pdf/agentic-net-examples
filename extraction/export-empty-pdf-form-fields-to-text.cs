// Export Empty PDF Form Fields to Text File
//
// Loads a PDF, scans all form fields, collects those whose Value is empty or null, and writes the
// field names to a TXT file for review.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "empty_fields.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                List<string> emptyFieldNames = new List<string>();

                // Iterate over all form fields in the document
                foreach (Field field in doc.Form)
                {
                    // Some fields may have null Value; treat null as empty string
                    string value = field.Value?.ToString() ?? string.Empty;

                    if (string.IsNullOrEmpty(value))
                    {
                        // Use field.Name as identifier; FullName may be null for some field types
                        emptyFieldNames.Add(field.Name);
                    }
                }

                // Write the list of empty field names to a text file
                File.WriteAllLines(outputPath, emptyFieldNames);
            }

            Console.WriteLine($"Empty fields exported to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}