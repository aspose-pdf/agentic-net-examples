// Convert FDF to XML and Archive the Result
//
// Shows how to use Aspose.Pdf's FormDataConverter to transform an FDF file into XML and then move
// the generated XML file into an archive folder.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string fdfPath = "input.fdf";
        const string xmlPath = "output.xml";
        const string archiveFolder = "Archive";

        // Verify the FDF file exists
        if (!File.Exists(fdfPath))
        {
            Console.Error.WriteLine($"FDF file not found: {fdfPath}");
            return;
        }

        // Ensure the archive directory exists
        if (!Directory.Exists(archiveFolder))
        {
            Directory.CreateDirectory(archiveFolder);
        }

        try
        {
            // Convert the FDF file to XML – the method is static, so call it on the type
            using (FileStream fdfStream = new FileStream(fdfPath, FileMode.Open, FileAccess.Read))
            using (FileStream xmlStream = new FileStream(xmlPath, FileMode.Create, FileAccess.Write))
            {
                FormDataConverter.ConvertFdfToXml(fdfStream, xmlStream);
            }

            // Build the destination path inside the archive folder
            string destPath = Path.Combine(archiveFolder, Path.GetFileName(xmlPath));

            // If a file with the same name already exists in the archive, replace it
            if (File.Exists(destPath))
            {
                File.Delete(destPath);
            }

            // Move the generated XML file to the archive folder
            File.Move(xmlPath, destPath);

            Console.WriteLine($"FDF successfully converted to XML and archived at: {destPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
