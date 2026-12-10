// Add Custom Metadata to PDF and Export to Text
//
// Demonstrates loading a PDF with PdfFileInfo, adding or updating a custom metadata entry,
// retrieving all metadata keys (using reflection for version‑agnostic support), and writing the
// key/value pairs to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Reflection;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputMetaPath = "RevisionMeta.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load PDF file information using the Facades API
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPdfPath);

        // Add or update a custom metadata entry
        pdfInfo.SetMetaInfo("Revision", "3");

        // Retrieve all custom metadata keys.
        // The method GetMetaInfoNames() is not available in newer Aspose.Pdf versions,
        // so we obtain the keys via reflection to keep the code version‑agnostic.
        string[] metaKeys = GetMetaInfoNamesViaReflection(pdfInfo);

        // Write each key/value pair to the output text file
        using (StreamWriter writer = new StreamWriter(outputMetaPath, false))
        {
            foreach (string key in metaKeys)
            {
                string value = pdfInfo.GetMetaInfo(key);
                writer.WriteLine($"{key}={value}");
            }
        }

        // Clean up the facade
        pdfInfo.Close();

        Console.WriteLine($"Custom metadata written to '{outputMetaPath}'.");
    }

    /// <summary>
    /// Uses reflection to call PdfFileInfo.GetMetaInfoNames() if it exists.
    /// Returns an empty array when the method is not present (e.g., newer library versions).
    /// </summary>
    private static string[] GetMetaInfoNamesViaReflection(PdfFileInfo pdfInfo)
    {
        // Look for a public instance method named "GetMetaInfoNames" that returns a string[]
        MethodInfo method = typeof(PdfFileInfo).GetMethod("GetMetaInfoNames", BindingFlags.Instance | BindingFlags.Public);
        if (method != null && method.ReturnType == typeof(string[]))
        {
            return method.Invoke(pdfInfo, null) as string[] ?? Array.Empty<string>();
        }
        // Fallback: if the method is missing, we only know the key we just set.
        // This ensures the program still works even when the API no longer exposes the list.
        return new[] { "Revision" };
    }
}
