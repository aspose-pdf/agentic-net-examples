// Convert FDF Files to XML While Preserving Folder Hierarchy
//
// Demonstrates how to recursively locate FDF files, convert each to XML using Aspose.Pdf's
// FormDataConverter, and recreate the original directory structure in the output folder.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Root folder containing the source FDF files (may have nested subfolders)
        const string inputRoot = @"input_fdf";

        // Root folder where the resulting XML files will be placed,
        // mirroring the folder hierarchy of the input tree
        const string outputRoot = @"output_xml";

        if (!Directory.Exists(inputRoot))
        {
            Console.Error.WriteLine($"Input directory not found: {inputRoot}");
            return;
        }

        // Retrieve all *.fdf files recursively
        string[] fdfFiles = Directory.GetFiles(inputRoot, "*.fdf", SearchOption.AllDirectories);

        foreach (string fdfPath in fdfFiles)
        {
            // Compute the path of the file relative to the input root
            string relativePath = Path.GetRelativePath(inputRoot, fdfPath);

            // Replace the .fdf extension with .xml for the output file
            string xmlRelativePath = Path.ChangeExtension(relativePath, ".xml");

            // Build the full output path under the output root
            string xmlPath = Path.Combine(outputRoot, xmlRelativePath);

            // Ensure the target directory exists
            string? xmlDir = Path.GetDirectoryName(xmlPath);
            if (!string.IsNullOrEmpty(xmlDir) && !Directory.Exists(xmlDir))
                Directory.CreateDirectory(xmlDir);

            try
            {
                // Convert using streams because ConvertFdfToXml expects Stream arguments.
                // The method is static, so call it on the type directly.
                using (FileStream fdfStream = File.OpenRead(fdfPath))
                using (FileStream xmlStream = File.Create(xmlPath))
                {
                    FormDataConverter.ConvertFdfToXml(fdfStream, xmlStream);
                }

                Console.WriteLine($"Converted: {fdfPath} -> {xmlPath}");
            }
            catch (Exception ex)
            {
                // Log any conversion errors but continue processing other files
                Console.Error.WriteLine($"Error converting '{fdfPath}': {ex.Message}");
            }
        }
    }
}
