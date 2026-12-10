// Update PDF Expiry Date JavaScript
//
// Demonstrates loading a PDF with Aspose.Pdf, locating document‑level JavaScript, replacing an
// expiry‑date value with a new future date, and saving the updated file.
//
// Aspose.PDF for .NET 26.11.0 example (Javascript), compile-tested before publishing.

using System;
using System.IO;
using System.Text.RegularExpressions;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Compute a new expiry date (one year from now) in ISO format.
        string newExpiryDate = DateTime.UtcNow.AddYears(1).ToString("yyyy-MM-dd");

        // Load the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Retrieve existing document‑level JavaScript collection (if any).
            if (doc.JavaScript != null && doc.JavaScript.Keys.Count > 0)
            {
                // Pattern matches: expiryDate = '2023-01-01' or expiry-date='2023-01-01'
                string pattern = @"(expiry[-]?date\s*=\s*')[^']*(')";
                string replacement = $"$1{newExpiryDate}$2";

                // Iterate over the keys and replace the date in each script.
                foreach (string key in doc.JavaScript.Keys)
                {
                    string script = doc.JavaScript[key];
                    if (!string.IsNullOrEmpty(script))
                    {
                        string updatedScript = Regex.Replace(script, pattern, replacement, RegexOptions.IgnoreCase);
                        // Update the script back into the collection.
                        doc.JavaScript[key] = updatedScript;
                    }
                }
            }

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated expiry date to '{outputPath}'.");
    }
}
