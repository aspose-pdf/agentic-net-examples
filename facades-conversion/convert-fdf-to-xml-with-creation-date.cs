// Convert FDF to XML and Rename with Creation Date
//
// Shows how to use Aspose.Pdf's FormDataConverter to transform an FDF file into XML and then rename
// the generated XML file to include the original FDF's creation date.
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
        const string tempXmlPath = "output.xml";

        if (!File.Exists(fdfPath))
        {
            Console.Error.WriteLine($"FDF file not found: {fdfPath}");
            return;
        }

        try
        {
            // Convert FDF to XML using the static FormDataConverter method.
            // The instance API (BindFdf / SaveXml) does not exist; use ConvertFdfToXml with streams.
            using (FileStream fdfStream = File.OpenRead(fdfPath))
            using (FileStream xmlStream = File.Create(tempXmlPath))
            {
                FormDataConverter.ConvertFdfToXml(fdfStream, xmlStream);
            }

            // Retrieve the original creation date of the FDF file
            DateTime creationDate = File.GetCreationTime(fdfPath);
            string dateSuffix = creationDate.ToString("yyyyMMdd");

            // Build new filename that includes the creation date
            string directory = Path.GetDirectoryName(Path.GetFullPath(tempXmlPath)) ?? string.Empty;
            string baseName = Path.GetFileNameWithoutExtension(tempXmlPath);
            string newFileName = $"{baseName}_{dateSuffix}.xml";
            string newPath = Path.Combine(directory, newFileName);

            // Rename the XML file (replace if it already exists)
            if (File.Exists(newPath))
                File.Delete(newPath);

            File.Move(tempXmlPath, newPath);

            Console.WriteLine($"XML file created and renamed to: {newPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
