// Write PDF Subject and XMP Category to Text File
//
// The example loads a PDF, reads the document's Subject from the Info dictionary and a custom XMP
// property (myNs:category) from the Metadata dictionary, then writes both values to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // XmpValue resides directly in this namespace

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "CombinedSubjectCategory.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Retrieve the document subject from the Info dictionary
            string subject = doc.Info.Subject ?? string.Empty;

            // Retrieve the custom XMP property myNs:category using the native Metadata dictionary
            string category = string.Empty;
            try
            {
                if (doc.Metadata != null && doc.Metadata.TryGetValue("myNs:category", out XmpValue catValue))
                {
                    category = catValue?.ToString() ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                // If XMP handling fails, log but continue with empty category
                Console.Error.WriteLine($"XMP read error: {ex.Message}");
            }

            // Combine the two values
            string combined = $"Subject: {subject}{Environment.NewLine}Category: {category}";

            // Write the combined string to the output text file
            File.WriteAllText(outputTxtPath, combined);
        }

        Console.WriteLine($"Combined subject and category written to '{outputTxtPath}'.");
    }
}
