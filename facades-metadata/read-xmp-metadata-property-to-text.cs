using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "ReportA.pdf";
        const string txtPath = "ReportA_Meta.txt";
        const string xmpProp = "dc:creator"; // example XMP property

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Bind the PDF with XMP metadata handler
            using (PdfXmpMetadata xmp = new PdfXmpMetadata())
            {
                xmp.BindPdf(pdfPath);

                // Retrieve the desired XMP property value using TryGetValue
                string propValue = string.Empty;
                if (xmp.TryGetValue(xmpProp, out XmpValue xmpValue))
                {
                    // Convert the XmpValue to its string representation
                    propValue = xmpValue.ToStringValue();
                }

                // Write the value to a text file
                File.WriteAllText(txtPath, propValue);
            }

            Console.WriteLine($"XMP property '{xmpProp}' saved to '{txtPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
