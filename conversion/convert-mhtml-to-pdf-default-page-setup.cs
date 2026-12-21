// Convert MHTML to PDF with Default Page Setup
//
// Demonstrates loading an MHTML file using MhtLoadOptions and saving it as a PDF with Aspose.Pdf's
// default page configuration.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // All SaveOptions and load options are in this namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "input.mht";
        const string outputPath = "Result.pdf";

        // Verify the source MHTML file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the MHTML using default page setup via MhtLoadOptions
            MhtLoadOptions loadOptions = new MhtLoadOptions();   // defaults are sufficient for this task

            // Wrap Document in a using block for deterministic disposal (rule: document-disposal-with-using)
            using (Document doc = new Document(inputPath, loadOptions))
            {
                // Save as PDF; Document.Save(string) writes PDF when the extension is .pdf
                doc.Save(outputPath);
            }

            Console.WriteLine($"MHTML successfully converted to PDF: {outputPath}");
        }
        // HTML/MHTML conversion relies on GDI+; on non‑Windows platforms this may throw TypeInitializationException
        catch (TypeInitializationException)
        {
            Console.Error.WriteLine("MHTML to PDF conversion requires GDI+ and is only supported on Windows.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}