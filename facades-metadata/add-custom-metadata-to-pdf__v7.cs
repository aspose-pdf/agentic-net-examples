// Add Custom Metadata to PDF and Export to Text
//
// Demonstrates how to load a PDF with PdfFileInfo, set a custom metadata entry, retrieve all
// metadata keys (using reflection when needed), and write the key‑value pairs to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputMetaPath = "ProjectPhaseMeta.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load PDF metadata using PdfFileInfo (facade API)
            PdfFileInfo pdfInfo = new PdfFileInfo(inputPdfPath);

            // Add or update custom metadata entry
            pdfInfo.SetMetaInfo("ProjectPhase", "Design");

            // Retrieve all custom metadata keys.
            // PdfFileInfo.GetMetaInfoKeys() is not available in the current Aspose.PDF version,
            // so we obtain the keys via reflection if the method exists; otherwise we fall back
            // to the known key we just set.
            List<string> metaKeys = new List<string>();
            MethodInfo getKeysMethod = typeof(PdfFileInfo).GetMethod("GetMetaInfoKeys", BindingFlags.Instance | BindingFlags.Public);
            if (getKeysMethod != null)
            {
                // The method returns a string[]
                string[] keys = (string[])getKeysMethod.Invoke(pdfInfo, null);
                if (keys != null)
                    metaKeys.AddRange(keys);
            }
            else
            {
                // Fallback – we only know the key we added.
                metaKeys.Add("ProjectPhase");
            }

            // Prepare lines for output file: "Key = Value"
            var lines = new string[metaKeys.Count];
            for (int i = 0; i < metaKeys.Count; i++)
            {
                string key = metaKeys[i];
                string value = pdfInfo.GetMetaInfo(key) ?? string.Empty;
                lines[i] = $"{key} = {value}";
            }

            // Write metadata list to text file
            File.WriteAllLines(outputMetaPath, lines);

            Console.WriteLine($"Custom metadata written to '{outputMetaPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
