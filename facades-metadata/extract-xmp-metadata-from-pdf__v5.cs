using System;
using System.IO;
using System.Text;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string metadataPath = "metadata.xmp";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Create the XMP metadata facade and bind the PDF
            using (PdfXmpMetadata xmp = new PdfXmpMetadata())
            {
                xmp.BindPdf(pdfPath);

                // GetXmpMetadata returns a byte[]; convert it to a UTF‑8 string
                byte[] xmpBytes = xmp.GetXmpMetadata();
                string xmpData = Encoding.UTF8.GetString(xmpBytes);

                // Write the XMP data to a separate metadata file
                File.WriteAllText(metadataPath, xmpData);
            }

            Console.WriteLine($"XMP metadata saved to '{metadataPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
