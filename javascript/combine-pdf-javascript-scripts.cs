using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Retrieve existing scripts; treat missing scripts as empty strings
            string scriptA = doc.JavaScript["ScriptA"] ?? string.Empty;
            string scriptB = doc.JavaScript["ScriptB"] ?? string.Empty;

            // Concatenate the scripts with a newline separator
            string combined = scriptA + Environment.NewLine + scriptB;

            // Store the concatenated script under a new key
            doc.JavaScript["Combined"] = combined;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with combined script to '{outputPath}'.");
    }
}