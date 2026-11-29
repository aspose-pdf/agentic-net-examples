using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "ReportB.pdf";
        const string outputPath = "ReportB_Meta.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind XMP metadata to the PDF and retrieve a property
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(pdfPath);

            // Retrieve the title (dc:title) using TryGetValue
            string title = string.Empty;
            if (xmp.TryGetValue("dc:title", out XmpValue value))
            {
                title = value.ToStringValue();
            }

            // Write the retrieved value to a text file
            File.WriteAllText(outputPath, title);
        }

        Console.WriteLine($"Metadata written to '{outputPath}'.");
    }
}
