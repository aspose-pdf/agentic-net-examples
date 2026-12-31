// Convert Nested XML Files to FDF While Preserving Folder Structure
//
// Demonstrates how to recursively convert XML files to FDF using Aspose.Pdf's FormDataConverter
// while maintaining the original directory hierarchy in a parallel output tree.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input root directory containing nested XML files
        const string inputRoot = @"C:\InputXml";
        // Output root directory where the parallel FDF tree will be created
        const string outputRoot = @"C:\OutputFdf";

        if (!Directory.Exists(inputRoot))
        {
            Console.Error.WriteLine($"Input directory does not exist: {inputRoot}");
            return;
        }

        // Ensure the output root exists
        Directory.CreateDirectory(outputRoot);

        // Enumerate all XML files recursively
        foreach (string xmlPath in Directory.EnumerateFiles(inputRoot, "*.xml", SearchOption.AllDirectories))
        {
            try
            {
                // Compute the relative path of the XML file with respect to the input root
                string relativePath = Path.GetRelativePath(inputRoot, xmlPath);
                // Change the extension to .fdf
                string fdfRelativePath = Path.ChangeExtension(relativePath, ".fdf");
                // Build the full output path preserving the folder hierarchy
                string fdfPath = Path.Combine(outputRoot, fdfRelativePath);

                // Ensure the target directory exists (Path.GetDirectoryName can return null for root paths)
                string? targetDir = Path.GetDirectoryName(fdfPath);
                if (string.IsNullOrEmpty(targetDir))
                {
                    targetDir = outputRoot;
                }
                Directory.CreateDirectory(targetDir);

                // Convert the XML file to FDF using the static method overloads
                using (FileStream xmlStream = File.OpenRead(xmlPath))
                using (FileStream fdfStream = File.Create(fdfPath))
                {
                    FormDataConverter.ConvertXmlToFdf(xmlStream, fdfStream);
                }

                Console.WriteLine($"Converted: {xmlPath} -> {fdfPath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing '{xmlPath}': {ex.Message}");
            }
        }

        Console.WriteLine("Conversion completed.");
    }
}
